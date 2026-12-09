using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace PromoCapture;

/// <summary>Uses FFmpeg WGC for isolated alpha windows and DXGI for opaque desktop captures.</summary>
internal sealed class Recording : IDisposable
{
    private readonly Process? process;
    private readonly Task logTask;
    private readonly TextWriter log;
    private readonly string output;
    private readonly DateTimeOffset started=DateTimeOffset.Now;
    private readonly Stopwatch clock=Stopwatch.StartNew();
    private readonly List<object> events=[];
    private readonly bool windowCapture;
    private readonly bool traceOnly;
    private CancellationTokenSource? refreshCancellation;
    private Task? refreshTask;
    private bool stopped;
    public Recording(string output,bool mouse=true,string encoder="h264_nvenc",string backend="ddagrab",long[]? windows=null,bool preserveAlpha=true,Rectangle? desktopCrop=null)
    {
        windowCapture=windows is {Length:1};
        traceOnly=Environment.GetEnvironmentVariable("PROMOCAPTURE_TRACE_ONLY")=="1";
        this.output=Path.GetFullPath(output);
        if(File.Exists(this.output)) throw new IOException("Recording output already exists: "+this.output);
        Directory.CreateDirectory(Path.GetDirectoryName(this.output)!);
        Mark("recording-mode",new{capture=traceOnly?"trace-only":"video"});
        if(traceOnly)
        {
            Mark("recording-disabled");
            process=null;logTask=Task.CompletedTask;log=TextWriter.Null;
            return;
        }
        log=new StreamWriter(this.output+".ffmpeg.log");
        var info=new ProcessStartInfo("ffmpeg") { UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardError=true };
        foreach(var arg in new[]{"-hide_banner","-nostats"})info.ArgumentList.Add(arg);
        if(windows is {Length:1})
        {
            // WGC isolates a window from other desktop content. Preserve BGRA
            // losslessly for transparent front windows; opaque backend captures
            // may use H.264 to avoid very large intermediate files.
            foreach(var arg in new[]{"-f","lavfi","-i",$"gfxcapture=hwnd={windows[0]}:max_framerate=60:capture_cursor={(mouse?1:0)}:output_fmt=bgra"})info.ArgumentList.Add(arg);
            info.ArgumentList.Add("-vf");info.ArgumentList.Add(preserveAlpha
                ?"hwdownload,format=bgra,tpad=stop_mode=clone:stop_duration=2"
                :"hwdownload,format=bgra,format=yuv420p");
            if(preserveAlpha)encoder="ffv1";
        }
        else if(backend=="ddagrab")
        {
            foreach(var arg in new[]{"-f","lavfi","-i",$"ddagrab=output_idx=0:framerate=60:draw_mouse={(mouse?1:0)}:video_size=1920x1080"})info.ArgumentList.Add(arg);
            if(desktopCrop is { } crop) { info.ArgumentList.Add("-vf");info.ArgumentList.Add($"crop={crop.Width}:{crop.Height}:{crop.X}:{crop.Y}"); }
            else if(encoder=="libx264")foreach(var arg in new[]{"-vf","hwdownload,format=bgra,format=yuv420p"})info.ArgumentList.Add(arg);
        }
        else if(backend=="gdigrab")foreach(var arg in new[]{"-f","gdigrab","-framerate","60","-draw_mouse",mouse?"1":"0","-offset_x","0","-offset_y","0","-video_size","1920x1080","-i","desktop"})info.ArgumentList.Add(arg);
        else throw new ArgumentException("Backend must be ddagrab or gdigrab");
        if(windows is {Length:1})foreach(var arg in new[]{"-r","60","-fps_mode","cfr"})info.ArgumentList.Add(arg);
        foreach(var arg in new[]{"-an","-c:v",encoder})info.ArgumentList.Add(arg);
        if(encoder=="h264_nvenc") { info.ArgumentList.Add("-preset");info.ArgumentList.Add("p5");info.ArgumentList.Add("-cq");info.ArgumentList.Add("18"); }
        else if(encoder=="libx264") { info.ArgumentList.Add("-preset");info.ArgumentList.Add("veryfast");info.ArgumentList.Add("-crf");info.ArgumentList.Add("18"); }
        else if(encoder=="ffv1") { info.ArgumentList.Add("-level");info.ArgumentList.Add("3");info.ArgumentList.Add("-threads");info.ArgumentList.Add("16");info.ArgumentList.Add("-coder");info.ArgumentList.Add("0");info.ArgumentList.Add("-context");info.ArgumentList.Add("0");info.ArgumentList.Add("-pix_fmt");info.ArgumentList.Add("bgra"); }
        else throw new ArgumentException("Encoder must be h264_nvenc, libx264 or ffv1");
        info.ArgumentList.Add(this.output);
        process=Process.Start(info) ?? throw new InvalidOperationException("FFmpeg did not start");
        logTask=Task.Run(async()=> { while(await process.StandardError.ReadLineAsync() is { } line) await log.WriteLineAsync(line); });
        Mark("recording-process-started");
        if(windows is {Length:1})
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
        Thread.Sleep(1500);
        if(process.HasExited) { Dispose();throw new InvalidOperationException("FFmpeg exited early; inspect "+this.output+".ffmpeg.log"); }
    }

    public void Mark(string action,object? detail=null) => events.Add(new { seconds=clock.Elapsed.TotalSeconds,at=DateTimeOffset.Now,action,detail });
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
        logTask.GetAwaiter().GetResult();log.Dispose();
        object capture=traceOnly?new{backend=(string?)null,nativeWindowSize=(bool?)null,mode="trace-only"}:new{backend=(string?)(windowCapture?"WGC":"desktop"),nativeWindowSize=(bool?)windowCapture,mode="video"};
        File.WriteAllText(output+".events.json",JsonSerializer.Serialize(new { started,ended=DateTimeOffset.Now,output=traceOnly?null:output,exitCode=traceOnly?null:process?.ExitCode,masterCanvas=new {width=1920,height=1080,fps=60},capture,events },new JsonSerializerOptions{WriteIndented=true}));
        if(!traceOnly)process?.Dispose();
    }
}
