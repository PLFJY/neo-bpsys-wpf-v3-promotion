using System.Diagnostics;
using System.Text.Json;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace PromoCapture.Scenarios;

/// <summary>
/// Drives SmartBP from a real, isolated video-player window. The player is the
/// actual WGC input source; the backend and transparent front remain separate
/// WGC layers so neither alpha nor the SmartBP input frame is flattened.
/// </summary>
internal static class SmartBpVideoScenario
{
    public static void Run(int pid,string contextRoot,string video,double startSeconds,int durationSeconds,string output)
    {
        if(!File.Exists(video))throw new FileNotFoundException("SmartBP source video missing",video);
        if(startSeconds<0 || durationSeconds<10 || durationSeconds>600)throw new ArgumentOutOfRangeException(nameof(durationSeconds));
        output=Path.GetFullPath(output);
        var backendOutput=output+"-BACKEND.mkv";
        var frontOutput=output+"-FRONT.mkv";
        var gameOutput=output+"-GAME.mkv";
        if(File.Exists(gameOutput) || File.Exists(backendOutput) || File.Exists(frontOutput))throw new IOException("One or more WGC recording outputs already exist for: "+output);
        var playerMarker=backendOutput+".source.json";

        var captureHost=Path.Combine(AppContext.BaseDirectory,"PromoCapture.exe");
        if(!File.Exists(captureHost))captureHost=Environment.ProcessPath ?? throw new InvalidOperationException("Capture process path is unavailable");
        var playerStart=new ProcessStartInfo(captureHost)
        {
            UseShellExecute=false,
            CreateNoWindow=true,
            WorkingDirectory=AppContext.BaseDirectory,
        };
        if(Path.GetFileNameWithoutExtension(captureHost).Equals("dotnet",StringComparison.OrdinalIgnoreCase))
            playerStart.ArgumentList.Add(typeof(SmartBpVideoScenario).Assembly.Location);
        foreach(var argument in new[]{"video-source",video,startSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture),"PROMO_SMARTBP_GAME_SOURCE",playerMarker})
            playerStart.ArgumentList.Add(argument);
        var sourcePlayer=Process.Start(playerStart) ?? throw new InvalidOperationException("Could not start the SmartBP source window");

        try
        {
            var markerReady=Stopwatch.StartNew();
            while(markerReady.ElapsedMilliseconds<15000 && !File.Exists(playerMarker))Thread.Sleep(100);
            if(!File.Exists(playerMarker))throw new TimeoutException("The virtual video source did not report a media load result");
            using(var marker=JsonDocument.Parse(File.ReadAllText(playerMarker)))
                if(!marker.RootElement.GetProperty("opened").GetBoolean())throw new InvalidOperationException("The virtual video source could not open the input: "+marker.RootElement.GetProperty("error").GetString());
            var source=UiSession.Wait(()=>NativeInput.Windows(sourcePlayer.Id).SingleOrDefault(w=>w.Title.Contains("PROMO_SMARTBP_GAME_SOURCE",StringComparison.Ordinal)),"isolated SmartBP video source window",20000);
            var main=NativeInput.Windows(pid).Single(w=>w.Title is "后台管理" or "Backend" or "Classic Backend Shell");
            var mainHwnd=new IntPtr(main.Handle);
            // Keep the real game input, backend and transparent front as
            // independent WGC layers; never flatten them through the desktop.
            NativeInput.MovePreservingSize(mainHwnd,Point.Empty);
            var sourceHwnd=new IntPtr(source.Handle);
            NativeInput.MovePreservingSize(sourceHwnd,Point.Empty);

            var bridgeContext=Path.GetFullPath(contextRoot);
            var prepared=BridgeClient.Call(bridgeContext,"prepare-smartbp");
            var windows=NativeInput.Windows(pid);
            var front=windows.SingleOrDefault(w=>w.Title is "BP 主窗口" or "BP Main Window");
            if(front is null)
            {
                BridgeClient.Call(bridgeContext,"show-bp");
                front=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(w=>w.Title is "BP 主窗口" or "BP Main Window"),"BP front window",10000);
            }
            NativeInput.MovePreservingSize(new IntPtr(front.Handle),new Point(1200,0));
            NativeInput.Activate(mainHwnd);

            using var gameRecording=new Recording(gameOutput,"h264_nvenc","gfxcapture",[source.Handle],preserveAlpha:false);
            using var recording=new Recording(backendOutput,"ffv1","gfxcapture",[main.Handle]);
            using var frontRecording=new Recording(frontOutput,"ffv1","gfxcapture",[front.Handle]);
            var setup=new
            {
                takeId=Path.GetFileNameWithoutExtension(output),
                shotIds=new[]{"S20","S21","S22"},
                gameOutput,
                backendOutput,
                frontOutput,
                source=video,
                videoStartSeconds=startSeconds,
                durationSeconds,
                sourceWindow=new{pid=sourcePlayer.Id,hwnd=source.Handle,title=source.Title,method="SmartBP WGC"},
                backend=new{pid,hwnd=main.Handle,title=main.Title},
                frontWindow=new{hwnd=front.Handle,title=front.Title,captureMethod="FFmpeg WGC, alpha retained"},
                preparedState=JsonDocument.Parse(prepared).RootElement.Clone(),
                format="1920x1080 composition; native-size alpha-preserving WGC layers"
            };
            gameRecording.Mark("scenario-prepared",setup);
            recording.Mark("scenario-prepared",setup);
            frontRecording.Mark("paired-wgc-front",new{backend=backendOutput,gameOutput,gameSource=video,videoStartSeconds=startSeconds});

            using var ui=new UiSession(pid);
            ui.RequireBuiltInLayoutActive();
            ui.CloseInfoBarIfOpen();
            ui.Navigate("智慧 BP");
            ui.RefreshRoot();
            NativeInput.Activate(mainHwnd);
            var root=ui.Root;
            var stopFlow=root.FindAllDescendants(cf=>cf.ByName("停止智慧 BP 识别").And(cf.ByControlType(ControlType.Button))).SingleOrDefault();
            if(stopFlow is not null && stopFlow.IsEnabled) { ui.Click(stopFlow);Thread.Sleep(700); }
            var stopCapture=ui.Find(root,"SmartBpStopCaptureButton",ControlType.Button);
            if(stopCapture.IsEnabled) { ui.Click(stopCapture);Thread.Sleep(700); }
            var selector=ui.Find(root,"SmartBpWindowSelector").AsComboBox();
            var selectorBounds=selector.BoundingRectangle;
            var methodCombo=root.FindAllDescendants(cf=>cf.ByControlType(ControlType.ComboBox))
                .Where(combo=>combo.BoundingRectangle.Width>0 && Math.Abs(combo.BoundingRectangle.Top-selectorBounds.Top)<8 && combo.BoundingRectangle.Right<=selectorBounds.Left)
                .Single().AsComboBox();
            methodCombo.Expand();Thread.Sleep(180);
            if(methodCombo.Items.Length<2)throw new InvalidOperationException("SmartBP capture method list is unavailable");
            var wgc=methodCombo.Items[0];
            var methodBounds=wgc.BoundingRectangle;
            NativeInput.Click(new Point(methodBounds.Left+methodBounds.Width/2,methodBounds.Top+methodBounds.Height/2),160,80,180);
            Thread.Sleep(250);
            if(methodCombo.SelectedItem?.Name!=wgc.Name)throw new InvalidOperationException("Could not select the WGC capture method");

            var refresh=root.FindAllDescendants(cf=>cf.ByName("刷新").And(cf.ByControlType(ControlType.Button))).Single();
            ui.Click(refresh);Thread.Sleep(350);
            selector.Expand();Thread.Sleep(180);
            var sourceChoice=selector.Items.SingleOrDefault(item=>item.Name.Contains("PROMO_SMARTBP_GAME_SOURCE",StringComparison.Ordinal));
            if(sourceChoice is null)throw new InvalidOperationException("SmartBP did not list the virtual video window. Service: "+BridgeClient.Call(bridgeContext,"capture-windows")+". UI: "+string.Join(" | ",selector.Items.Select(item=>item.Name))+". Window status: "+System.Text.Json.JsonSerializer.Serialize(NativeInput.CaptureWindowStatus(source.Handle)));
            var sourceChoiceBounds=sourceChoice.BoundingRectangle;
            NativeInput.Click(new Point(sourceChoiceBounds.Left+sourceChoiceBounds.Width/2,sourceChoiceBounds.Top+sourceChoiceBounds.Height/2),180,90,220);
            Thread.Sleep(350);
            if(selector.SelectedItem?.Name!=sourceChoice.Name)throw new InvalidOperationException("SmartBP did not retain the virtual video source selection");

            SetToggle("自动应用识别结果",true);
            SetToggle("启用调试日志",true);
            var capture=ui.Find(root,"SmartBpStartCaptureButton",ControlType.Button);
            ui.Click(capture);Thread.Sleep(1500);
            var captureStatus=BridgeClient.Call(bridgeContext,"capture-status");
            using(var captureState=JsonDocument.Parse(captureStatus))
                if(!captureState.RootElement.GetProperty("result").GetProperty("isCapturing").GetBoolean())throw new InvalidOperationException("SmartBP did not start WGC capture: "+captureStatus);
            recording.Mark("wgc-source-capture-started",new{sourceTitle=source.Title,sourceHwnd=source.Handle});
            gameRecording.Mark("wgc-source-capture-started",new{sourceTitle=source.Title,sourceHwnd=source.Handle});
            frontRecording.Mark("smartbp-input-capture-started",new{sourceTitle=source.Title,sourceHwnd=source.Handle});
            NativeInput.Move(new Point(450,980),180);
            Thread.Sleep(1800);
            var start=ui.Find(root,"SmartBpStartFullBpFlowButton",ControlType.Button);
            ui.Click(start);
            var confirmWindow=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(w=>w.Title=="启动自动识别"),"SmartBP start confirmation",10000);
            recording.Mark("start-confirmation-opened",new{window=confirmWindow.Title,hwnd=confirmWindow.Handle});
            gameRecording.Mark("start-confirmation-opened",new{window=confirmWindow.Title,hwnd=confirmWindow.Handle});
            frontRecording.Mark("start-confirmation-opened",new{window=confirmWindow.Title,hwnd=confirmWindow.Handle});
            var confirmRoot=ui.Automation.FromHandle(new IntPtr(confirmWindow.Handle));
            var confirmButton=confirmRoot.FindAllDescendants(cf=>cf.ByName("确认").And(cf.ByControlType(ControlType.Button))).Single();
            var confirmBounds=confirmButton.BoundingRectangle;
            NativeInput.Activate(new IntPtr(confirmWindow.Handle));
            NativeInput.Click(new Point(confirmBounds.Left+confirmBounds.Width/2,confirmBounds.Top+confirmBounds.Height/2),180,100,220);
            UiSession.Wait(()=>root.FindAllDescendants(cf=>cf.ByName("停止智慧 BP 识别").And(cf.ByControlType(ControlType.Button))).SingleOrDefault(x=>x.IsEnabled),"SmartBP auto recognition start",10000);
            recording.Mark("full-flow-auto-recognition-started");
            gameRecording.Mark("full-flow-auto-recognition-started");
            frontRecording.Mark("full-flow-auto-recognition-started");
            var playbackClock=Stopwatch.StartNew();
            File.WriteAllText(playerMarker+".control","play");
            recording.Mark("game-video-playback-released",new{sourceMarker=playerMarker+".state",requestedOffsetSeconds=startSeconds});
            gameRecording.Mark("game-video-playback-released",new{sourceMarker=playerMarker+".state",requestedOffsetSeconds=startSeconds});
            frontRecording.Mark("game-video-playback-released",new{sourceMarker=playerMarker+".state",requestedOffsetSeconds=startSeconds});
            NativeInput.Activate(mainHwnd);
            NativeInput.Move(new Point(450,980),180);
            var nextProgressSnapshot=TimeSpan.FromSeconds(5);
            while(playbackClock.Elapsed<TimeSpan.FromSeconds(durationSeconds))
            {
                var untilNext=Math.Min(nextProgressSnapshot.TotalMilliseconds-playbackClock.Elapsed.TotalMilliseconds,TimeSpan.FromSeconds(durationSeconds).TotalMilliseconds-playbackClock.Elapsed.TotalMilliseconds);
                Thread.Sleep((int)Math.Clamp(Math.Ceiling(untilNext),50,1000));
                if(playbackClock.Elapsed<nextProgressSnapshot&&playbackClock.Elapsed<TimeSpan.FromSeconds(durationSeconds))continue;

                JsonElement? sourcePosition=null;
                try
                {
                    using var sourceState=JsonDocument.Parse(File.ReadAllText(playerMarker+".state"));
                    sourcePosition=sourceState.RootElement.Clone();
                }
                catch(IOException) { }
                catch(JsonException) { }
                var liveState=JsonDocument.Parse(BridgeClient.Call(bridgeContext,"snapshot")).RootElement.GetProperty("result").Clone();
                var progressSnapshot=new{elapsedSincePlaybackReleaseSeconds=playbackClock.Elapsed.TotalSeconds,sourcePosition,game=liveState};
                recording.Mark("smartbp-progress-snapshot",progressSnapshot);
                gameRecording.Mark("smartbp-progress-snapshot",progressSnapshot);
                frontRecording.Mark("smartbp-progress-snapshot",progressSnapshot);
                using var recognitionStatus=JsonDocument.Parse(BridgeClient.Call(bridgeContext,"smartbp-status"));
                var status=recognitionStatus.RootElement.GetProperty("result");
                static string Tail(JsonElement value,string property,int maxCharacters)
                {
                    if(!value.TryGetProperty(property,out var entry)||entry.ValueKind!=JsonValueKind.String)return "";
                    var text=entry.GetString()??"";
                    return text.Length<=maxCharacters?text:text[^maxCharacters..];
                }
                recording.Mark("smartbp-recognition-progress-snapshot",new
                {
                    elapsedSincePlaybackReleaseSeconds=playbackClock.Elapsed.TotalSeconds,
                    sourcePosition,
                    isCapturing=status.TryGetProperty("isCapturing",out var capturing)&&capturing.GetBoolean(),
                    isRecognizing=status.TryGetProperty("isRecognizing",out var recognizing)&&recognizing.GetBoolean(),
                    lastError=status.TryGetProperty("lastError",out var error)?error.GetString():null,
                    debugLogTail=Tail(status,"debugLog",12000),
                    recognitionDebugLogTail=Tail(status,"recognitionDebugLog",12000)
                });
                nextProgressSnapshot+=TimeSpan.FromSeconds(5);
            }
            var finalState=JsonDocument.Parse(BridgeClient.Call(bridgeContext,"snapshot")).RootElement.Clone();
            var smartBpState=JsonDocument.Parse(BridgeClient.Call(bridgeContext,"smartbp-status")).RootElement.Clone();
            recording.Mark("smartbp-state-after-playback",new{match=finalState,recognition=smartBpState});
            gameRecording.Mark("smartbp-state-after-playback",new{match=finalState,recognition=smartBpState});
            frontRecording.Mark("smartbp-state-after-playback",new{match=finalState,recognition=smartBpState});
            recording.Mark("scenario-complete");
            gameRecording.Mark("scenario-complete");
            frontRecording.Mark("scenario-complete");

            void SetToggle(string name,bool desired)
            {
                var toggle=root.FindAllDescendants(cf=>cf.ByName(name).And(cf.ByControlType(ControlType.Button))).Single();
                if(!toggle.Patterns.Toggle.IsSupported)throw new NotSupportedException("Toggle control has no UIA TogglePattern: "+name);
                var current=toggle.Patterns.Toggle.Pattern.ToggleState;
                var target=desired?ToggleState.On:ToggleState.Off;
                if(current!=target)ui.Click(toggle);
                var clock=Stopwatch.StartNew();
                while(clock.ElapsedMilliseconds<3000 && toggle.Patterns.Toggle.Pattern.ToggleState!=target)Thread.Sleep(50);
                if(toggle.Patterns.Toggle.Pattern.ToggleState!=target)throw new InvalidOperationException("Toggle state did not change: "+name);
            }
        }
        finally
        {
            if(!sourcePlayer.HasExited) { try { sourcePlayer.CloseMainWindow(); if(!sourcePlayer.WaitForExit(3000))sourcePlayer.Kill(true); } catch { } }
        }
    }
}
