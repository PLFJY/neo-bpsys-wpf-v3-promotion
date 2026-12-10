using System.Diagnostics;
using System.Text.Json;

namespace PromoCapture;

/// <summary>Samples real OS cursor state independently from cursor-free video.</summary>
internal sealed class CursorTimeline : IDisposable
{
    private readonly string path;
    private readonly string mediaPath;
    private readonly DateTimeOffset ffmpegStartedUtc;
    private readonly long ffmpegStartedTicks;
    private readonly IntPtr targetWindow;
    private readonly CancellationTokenSource cancellation=new();
    private readonly List<TimedSample> samples=[];
    private readonly List<TimedAction> actions=[];
    private readonly object gate=new();
    private readonly Task sampler;
    private Rectangle? lastKnownBounds;
    private string? samplingError;
    private bool disposed;

    public CursorTimeline(string mediaPath,DateTimeOffset ffmpegStartedUtc,long ffmpegStartedTicks,IntPtr targetWindow)
    {
        this.mediaPath=Path.GetFullPath(mediaPath);
        path=Path.ChangeExtension(this.mediaPath,".cursor.json");
        this.ffmpegStartedUtc=ffmpegStartedUtc;
        this.ffmpegStartedTicks=ffmpegStartedTicks;
        this.targetWindow=targetWindow;
        NativeInput.PointerActionRecorded+=OnPointerAction;
        sampler=Task.Run(SampleLoop,cancellation.Token);
    }

    private void OnPointerAction(PointerAction action)
    {
        try
        {
            var sample=NativeInput.ReadCursorSample(targetWindow);
            lock(gate)actions.Add(new(action,sample));
        }
        catch(Exception error)
        {
            lock(gate)samplingError??="pointer action sample: "+error.Message;
        }
    }

    private void SampleLoop()
    {
        var token=cancellation.Token;
        while(!token.IsCancellationRequested)
        {
            var now=Stopwatch.GetTimestamp();
            try
            {
                var sample=NativeInput.ReadCursorSample(targetWindow);
                lock(gate)
                {
                    samples.Add(new(now,sample));
                    if(sample.CaptureWidth>0&&sample.CaptureHeight>0)lastKnownBounds=new Rectangle(sample.CaptureX,sample.CaptureY,sample.CaptureWidth,sample.CaptureHeight);
                }
            }
            catch(Exception error)
            {
                lock(gate)samplingError??=error.Message;
                break;
            }
            Thread.Sleep(8);
        }
    }

    public void Dispose()=>Dispose(null,null);

    public void Dispose(long? firstVideoFrameHostTicks,long? firstVideoFramePtsMicroseconds)
    {
        if(disposed)return;
        disposed=true;
        NativeInput.PointerActionRecorded-=OnPointerAction;
        cancellation.Cancel();
        try{sampler.GetAwaiter().GetResult();}catch(OperationCanceledException){}catch(Exception error){samplingError??=error.Message;}
        cancellation.Dispose();
        // showinfo observes the first decoded WGC frame; progress reporting can
        // be delayed for static sources and must not define the media origin.
        var zeroTicks=firstVideoFrameHostTicks??ffmpegStartedTicks;
        TimedSample[] sampleCopy;TimedAction[] actionCopy;
        lock(gate){sampleCopy=samples.ToArray();actionCopy=actions.ToArray();}
        object? targetInfo=null;
        if(targetWindow!=IntPtr.Zero){try{targetInfo=NativeInput.CaptureWindowStatus(targetWindow.ToInt64());}catch(Exception error){samplingError??="window metadata: "+error.Message;}}
        Rectangle initialBounds;
        if(targetWindow==IntPtr.Zero)initialBounds=System.Windows.Forms.Screen.AllScreens.First().Bounds;
        else
        {
            try{initialBounds=NativeInput.ClientBoundsOnScreen(targetWindow);}
            catch(Exception error){samplingError??="final window bounds: "+error.Message;initialBounds=lastKnownBounds??System.Windows.Forms.Screen.AllScreens.First().Bounds;}
        }
        uint dpi;
        try{dpi=NativeInput.DpiForWindow(targetWindow);}catch{dpi=NativeInput.DpiForWindow(IntPtr.Zero);}
        var payload=new
        {
            schemaVersion=2,
            media=mediaPath,
            samplingError,
            timebase=new
            {
                kind="wgc-first-video-frame-monotonic-clock",
                ffmpegStartedUtc,
                ffmpegStartedMonotonicTicks=ffmpegStartedTicks,
                firstVideoFrameHostTicks,
                firstVideoFramePtsMicroseconds,
                mediaZeroHostTicks=zeroTicks,
                timeToFirstVideoFrameMilliseconds=firstVideoFrameHostTicks is null?(double?)null:(firstVideoFrameHostTicks.Value-ffmpegStartedTicks)*1000d/Stopwatch.Frequency
            },
            coordinateSpace=new
            {
                targetKind=targetWindow==IntPtr.Zero?"wgc-monitor":"wgc-window",
                targetWindowHandle=targetWindow==IntPtr.Zero?(long?)null:targetWindow.ToInt64(),
                targetInfo,
                initialBoundsScreenPixels=new{x=initialBounds.X,y=initialBounds.Y,width=initialBounds.Width,height=initialBounds.Height},
                outputWidth=initialBounds.Width,
                outputHeight=initialBounds.Height,
                dpi,
                coordinateTransform="capture-local = screen-position - current target content bounds origin; bounds recorded per sample"
            },
            samples=sampleCopy.Select(item=>new
            {
                hostSecondsSinceFfmpegStart=(item.Ticks-ffmpegStartedTicks)/(double)Stopwatch.Frequency,
                mediaSeconds=(item.Ticks-zeroTicks)/(double)Stopwatch.Frequency,
                screen=new{x=item.Sample.ScreenX,y=item.Sample.ScreenY},
                capture=new{x=item.Sample.ScreenX-item.Sample.CaptureX,y=item.Sample.ScreenY-item.Sample.CaptureY,width=item.Sample.CaptureWidth,height=item.Sample.CaptureHeight},
                buttons=item.Sample.Buttons,
                cursorHandle=$"0x{item.Sample.CursorHandle:X}",
                insideTarget=item.Sample.InsideTarget,
                targetBoundsScreenPixels=new{x=item.Sample.CaptureX,y=item.Sample.CaptureY,width=item.Sample.CaptureWidth,height=item.Sample.CaptureHeight},
                foregroundWindowHandle=item.Sample.ForegroundWindowHandle
            }).ToArray(),
            actions=actionCopy.Select(item=>new
            {
                hostSecondsSinceFfmpegStart=(item.Action.TimestampTicks-ffmpegStartedTicks)/(double)Stopwatch.Frequency,
                mediaSeconds=(item.Action.TimestampTicks-zeroTicks)/(double)Stopwatch.Frequency,
                action=item.Action.Action,
                button=item.Action.Button,
                delta=item.Action.Delta,
                screen=new{x=item.Action.ScreenX,y=item.Action.ScreenY},
                capture=new{x=item.Action.ScreenX-item.Sample.CaptureX,y=item.Action.ScreenY-item.Sample.CaptureY},
                targetWindowHandle=item.Action.TargetWindowHandle,
                target=item.Action.Target
            }).ToArray()
        };
        File.WriteAllText(path,JsonSerializer.Serialize(payload,new JsonSerializerOptions{WriteIndented=true}));
    }

    private sealed record TimedSample(long Ticks,CursorSample Sample);
    private sealed record TimedAction(PointerAction Action,CursorSample Sample);
}
