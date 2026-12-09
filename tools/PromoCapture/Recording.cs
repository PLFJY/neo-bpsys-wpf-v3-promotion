using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PromoCapture;

/// <summary>Uses FFmpeg Windows Graphics Capture for window and monitor video sources.</summary>
internal sealed class Recording : IDisposable
{
    private static readonly Regex FirstShowInfoFrame=new(@"\bn:\s*0\s+pts:\s*-?\d+\s+pts_time:\s*(-?\d+(?:\.\d+)?(?:[eE][+-]?\d+)?)",RegexOptions.CultureInvariant);
    private readonly Process? process;
    private readonly Task logTask;
    private readonly TextWriter log;
    private readonly string output;
    private readonly DateTimeOffset started=DateTimeOffset.Now;
    private readonly Stopwatch clock=Stopwatch.StartNew();
    private readonly long clockStartTicks=Stopwatch.GetTimestamp();
    private readonly List<CaptureEvent> events=[];
    private readonly bool windowCapture;
    private readonly string captureSource;
    private readonly bool windowRefreshEnabled;
    private readonly bool traceOnly;
    private Task progressTask;
    private CursorTimeline? cursorTimeline;
    private long ffmpegStartTicks;
    private DateTimeOffset ffmpegStartedUtc;
    private long firstVideoFrameTicks;
    private long firstVideoFrameMediaMicroseconds;
    private long firstProgressTicks;
    private long firstProgressMediaMicroseconds;
    private CancellationTokenSource? refreshCancellation;
    private Task? refreshTask;
    private bool stopped;
    public DateTimeOffset StartedAtUtc=>started.ToUniversalTime();
    public Recording(string output,string encoder="h264_nvenc",string backend="gfxmonitor",long[]? windows=null,bool preserveAlpha=true,Rectangle? desktopCrop=null)
    {
        windowCapture=windows is {Length:1};
        captureSource=windowCapture?"wgc-window":backend=="gfxmonitor"?"wgc-monitor":backend;
        windowRefreshEnabled=windowCapture&&Environment.GetEnvironmentVariable("PROMOCAPTURE_DISABLE_REFRESH")!="1";
        traceOnly=Environment.GetEnvironmentVariable("PROMOCAPTURE_TRACE_ONLY")=="1";
        this.output=Path.GetFullPath(output);
        if(File.Exists(this.output)) throw new IOException("Recording output already exists: "+this.output);
        Directory.CreateDirectory(Path.GetDirectoryName(this.output)!);
        Mark("recording-mode",new{capture=traceOnly?"trace-only":"video"});
        if(traceOnly)
        {
            Mark("recording-disabled");
            process=null;logTask=Task.CompletedTask;progressTask=Task.CompletedTask;log=TextWriter.Null;
            return;
        }
        log=new StreamWriter(this.output+".ffmpeg.log");
        var info=new ProcessStartInfo("ffmpeg") { UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardError=true,RedirectStandardOutput=true };
        foreach(var arg in new[]{"-hide_banner","-nostats","-progress","pipe:1","-stats_period","0.05"})info.ArgumentList.Add(arg);
        if(windows is {Length:1})
        {
            // WGC isolates a window from other desktop content. Preserve BGRA
            // losslessly for transparent front windows; opaque backend captures
            // may use H.264 to avoid very large intermediate files.
            foreach(var arg in new[]{"-f","lavfi","-i",$"gfxcapture=hwnd={windows[0]}:max_framerate=60:capture_cursor=0:output_fmt=bgra"})info.ArgumentList.Add(arg);
            info.ArgumentList.Add("-vf");info.ArgumentList.Add(preserveAlpha
                ?"hwdownload,format=bgra,showinfo,tpad=stop_mode=clone:stop_duration=2"
                :"hwdownload,format=bgra,format=yuv420p,showinfo");
            if(preserveAlpha)encoder="ffv1";
        }
        else if(backend=="gfxmonitor")
        {
            foreach(var arg in new[]{"-f","lavfi","-i","gfxcapture=monitor_idx=0:max_framerate=60:capture_cursor=0:output_fmt=bgra"})info.ArgumentList.Add(arg);
            info.ArgumentList.Add("-vf");info.ArgumentList.Add(desktopCrop is { } crop
                ?$"hwdownload,format=bgra,crop={crop.Width}:{crop.Height}:{crop.X}:{crop.Y},format=yuv420p,showinfo"
                :"hwdownload,format=bgra,format=yuv420p,showinfo");
        }
        else throw new ArgumentException("Video capture must use a WGC window handle or gfxmonitor backend");
        foreach(var arg in new[]{"-an","-c:v",encoder})info.ArgumentList.Add(arg);
        if(encoder=="h264_nvenc") { info.ArgumentList.Add("-preset");info.ArgumentList.Add("p5");info.ArgumentList.Add("-cq");info.ArgumentList.Add("18"); }
        else if(encoder=="libx264") { info.ArgumentList.Add("-preset");info.ArgumentList.Add("veryfast");info.ArgumentList.Add("-crf");info.ArgumentList.Add("18"); }
        else if(encoder=="ffv1")
        {
            info.ArgumentList.Add("-level");info.ArgumentList.Add("3");
            info.ArgumentList.Add("-threads");info.ArgumentList.Add("16");
            // FFV1 frame threads parallelize across slices. The former 16-thread
            // setting still encoded a single slice, leaving CPU headroom unused
            // during simultaneous transparent WGC tracks.
            info.ArgumentList.Add("-slices");info.ArgumentList.Add("16");
            info.ArgumentList.Add("-coder");info.ArgumentList.Add("0");info.ArgumentList.Add("-context");info.ArgumentList.Add("0");info.ArgumentList.Add("-pix_fmt");info.ArgumentList.Add("bgra");
        }
        else throw new ArgumentException("Encoder must be h264_nvenc, libx264 or ffv1");
        info.ArgumentList.Add(this.output);
        process=Process.Start(info) ?? throw new InvalidOperationException("FFmpeg did not start");
        ffmpegStartTicks=Stopwatch.GetTimestamp();ffmpegStartedUtc=DateTimeOffset.UtcNow;
        logTask=Task.Run(ReadFfmpegLog);
        progressTask=Task.Run(ReadProgress);
        cursorTimeline=new CursorTimeline(this.output,ffmpegStartedUtc,ffmpegStartTicks,windowCapture?new IntPtr(windows![0]):IntPtr.Zero);
        Mark("recording-process-started");
        if(windows is {Length:1}&&windowRefreshEnabled)
        {
            var hwnd=new IntPtr(windows[0]);
            refreshCancellation=new CancellationTokenSource();
            var token=refreshCancellation.Token;
            refreshTask=Task.Run(() =>
            {
                while(!token.IsCancellationRequested)
                {
                    NativeInput.RefreshWindow(hwnd);
                }
            },token);
            Mark("wgc-window-refresh-started",new{hwnd=windows[0],cadence="DWM composition frames"});
        }
        else if(windowCapture)Mark("wgc-window-refresh-disabled",new{hwnd=windows![0],reason="PROMOCAPTURE_DISABLE_REFRESH=1; dynamic-window A/B capture"});
        Thread.Sleep(1500);
        if(process.HasExited) { Dispose();throw new InvalidOperationException("FFmpeg exited early; inspect "+this.output+".ffmpeg.log"); }
    }

    public void Mark(string action,object? detail=null) => events.Add(new(Stopwatch.GetTimestamp(),DateTimeOffset.UtcNow,action,detail));
    public void Dispose()
    {
        if(stopped)return;
        stopped=true;
        if(!traceOnly&&process is {HasExited:false})
        {
            process.StandardInput.WriteLine("q");process.StandardInput.Flush();
            if(!process.WaitForExit(60000)) { process.Kill();process.WaitForExit(); }
        }
        if(refreshCancellation is not null)
        {
            refreshCancellation.Cancel();
            try { refreshTask?.GetAwaiter().GetResult(); } catch(OperationCanceledException) { }
            refreshCancellation.Dispose();
        }
        logTask.GetAwaiter().GetResult();progressTask.GetAwaiter().GetResult();log.Dispose();
        cursorTimeline?.Dispose(firstVideoFrameTicks==0?null:firstVideoFrameTicks,firstVideoFrameTicks==0?null:firstVideoFrameMediaMicroseconds);
        var zeroTicks=firstVideoFrameTicks==0?ffmpegStartTicks:firstVideoFrameTicks;
        object capture=traceOnly?new{backend=(string?)null,nativeWindowSize=(bool?)null,cursorIncluded=false,mode="trace-only",windowRefresh=(bool?)null}:new{backend=(string?)captureSource,nativeWindowSize=(bool?)windowCapture,cursorIncluded=false,mode="video",windowRefresh=windowCapture?windowRefreshEnabled:(bool?)null};
        var eventRows=events.Select(item=>new
        {
            seconds=(item.Ticks-clockStartTicks)/(double)Stopwatch.Frequency,
            mediaSeconds=(item.Ticks-zeroTicks)/(double)Stopwatch.Frequency,
            at=item.AtUtc,
            action=item.Action,
            detail=item.Detail
        }).ToArray();
        File.WriteAllText(output+".events.json",JsonSerializer.Serialize(new
        {
            started,ended=DateTimeOffset.Now,output=traceOnly?null:output,exitCode=traceOnly?null:process?.ExitCode,
            masterCanvas=new{width=1920,height=1080,fps=60},capture,
            timebase=new{kind="wgc-first-video-frame-monotonic-clock",ffmpegStartedUtc,firstVideoFrameHostTicks=firstVideoFrameTicks==0?null:(long?)firstVideoFrameTicks,firstVideoFramePtsMicroseconds=firstVideoFrameTicks==0?null:(long?)firstVideoFrameMediaMicroseconds,timeToFirstVideoFrameMilliseconds=firstVideoFrameTicks==0?(double?)null:(firstVideoFrameTicks-ffmpegStartTicks)*1000d/Stopwatch.Frequency,firstProgressHostTicks=firstProgressTicks==0?null:(long?)firstProgressTicks,firstProgressMediaTimeMicroseconds=firstProgressTicks==0?null:(long?)firstProgressMediaMicroseconds,mediaZeroHostTicks=zeroTicks},events=eventRows
        },new JsonSerializerOptions{WriteIndented=true}));
        if(!traceOnly)process?.Dispose();
    }

    private async Task ReadProgress()
    {
        if(process is null)return;
        long pendingFrame=0,pendingTime=0;
        while(await process.StandardOutput.ReadLineAsync() is { } line)
        {
            if(line.StartsWith("frame=",StringComparison.Ordinal)&&long.TryParse(line.AsSpan(6).Trim(),out var frame))pendingFrame=frame;
            else if(line.StartsWith("out_time_us=",StringComparison.Ordinal)&&long.TryParse(line.AsSpan(12).Trim(),out var time))pendingTime=time;
            else if(line.StartsWith("progress=",StringComparison.Ordinal)&&pendingFrame>0&&firstProgressTicks==0)
            {
                firstProgressMediaMicroseconds=pendingTime>0?pendingTime:0;
                Interlocked.CompareExchange(ref firstProgressTicks,Stopwatch.GetTimestamp(),0);
            }
        }
    }

    private async Task ReadFfmpegLog()
    {
        if(process is null)return;
        while(await process.StandardError.ReadLineAsync() is { } line)
        {
            await log.WriteLineAsync(line);
            if(firstVideoFrameTicks!=0||!line.Contains("showinfo",StringComparison.Ordinal))continue;
            var match=FirstShowInfoFrame.Match(line);
            if(!match.Success||!double.TryParse(match.Groups[1].Value,NumberStyles.Float,CultureInfo.InvariantCulture,out var ptsSeconds))continue;
            firstVideoFrameMediaMicroseconds=(long)Math.Round(ptsSeconds*1_000_000);
            Interlocked.CompareExchange(ref firstVideoFrameTicks,Stopwatch.GetTimestamp(),0);
        }
    }

    private sealed record CaptureEvent(long Ticks,DateTimeOffset AtUtc,string Action,object? Detail);
}
