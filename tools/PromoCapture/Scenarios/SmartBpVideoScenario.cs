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
        var appLanguage="en_US";
        var configPath=Path.Combine(Path.GetFullPath(contextRoot),"AppData","Config.json");
        if(File.Exists(configPath))
        {
            using var config=JsonDocument.Parse(File.ReadAllText(configPath));
            if(config.RootElement.TryGetProperty("Language",out var language)&&language.ValueKind==JsonValueKind.String)appLanguage=language.GetString()??appLanguage;
        }
        var smartBpNavigation=appLanguage switch { "ja_JP"=>"スマートBP", "zh_Hans"=>"智慧 BP", _=>"Smart BP" };
        var stopRecognition=appLanguage switch { "ja_JP"=>"スマートBP の認識を停止", "zh_Hans"=>"停止智慧 BP 识别", _=>"Stop SmartBP recognition" };
        var autoApply=appLanguage switch { "ja_JP"=>"認識結果を自動適用", "zh_Hans"=>"自动应用识别结果", _=>"Automatically apply recognition results" };
        var debugLog=appLanguage switch { "ja_JP"=>"デバッグログを有効にする", "zh_Hans"=>"启用调试日志", _=>"Enable debug log" };
        var recognitionReplay=appLanguage is "en_US" or "ja_JP";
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
            var main=NativeInput.Windows(pid).Single(w=>UiSession.IsBackendTitle(w.Title));
            var mainHwnd=new IntPtr(main.Handle);
            // Keep the real game input, backend and transparent front as
            // independent WGC layers; never flatten them through the desktop.
            NativeInput.MovePreservingSize(mainHwnd,Point.Empty);
            var sourceHwnd=new IntPtr(source.Handle);
            NativeInput.MovePreservingSize(sourceHwnd,Point.Empty);

            var bridgeContext=Path.GetFullPath(contextRoot);
            JsonElement[] replayEvents=[];
            if(recognitionReplay)
            {
                var replayPath=Path.GetFullPath(Path.Combine(bridgeContext,"..","..","..","data","smartbp-recognition-replay.json"));
                using var replayDocument=JsonDocument.Parse(File.ReadAllText(replayPath));
                var replayRoot=replayDocument.RootElement;
                if(replayRoot.GetProperty("referenceTakeId").GetString()!="T-SMART-WGC-21")throw new InvalidDataException("SmartBP replay reference take is not the reviewed Chinese take");
                replayEvents=replayRoot.GetProperty("events").EnumerateArray().Select(element=>element.Clone()).ToArray();
            }
            var prepared=BridgeClient.Call(bridgeContext,"prepare-smartbp");
            var windows=NativeInput.Windows(pid);
            var front=windows.SingleOrDefault(w=>IsFrontTitle(w.Title));
            if(front is null)
            {
                BridgeClient.Call(bridgeContext,"show-bp");
                front=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(w=>IsFrontTitle(w.Title)),"BP front window",10000);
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
                recognitionMode=recognitionReplay?"recognition-replay":"live-ocr",
                referenceTakeId=recognitionReplay?"T-SMART-WGC-21":null,
                replayDataPath=recognitionReplay?Path.Combine("data","smartbp-recognition-replay.json"):null,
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
            ui.Navigate(smartBpNavigation);
            ui.RefreshRoot();
            NativeInput.Activate(mainHwnd);
            var root=ui.Root;
            var stopFlow=root.FindAllDescendants(cf=>cf.ByName(stopRecognition).And(cf.ByControlType(ControlType.Button))).SingleOrDefault();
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

            var refreshName=appLanguage switch { "ja_JP"=>"更新", "zh_Hans"=>"刷新", _=>"Refresh" };
            var refresh=root.FindAllDescendants(cf=>cf.ByName(refreshName).And(cf.ByControlType(ControlType.Button))).Single();
            ui.Click(refresh);Thread.Sleep(350);
            selector.Expand();Thread.Sleep(180);
            var sourceChoice=selector.Items.SingleOrDefault(item=>item.Name.Contains("PROMO_SMARTBP_GAME_SOURCE",StringComparison.Ordinal));
            if(sourceChoice is null)throw new InvalidOperationException("SmartBP did not list the virtual video window. Service: "+BridgeClient.Call(bridgeContext,"capture-windows")+". UI: "+string.Join(" | ",selector.Items.Select(item=>item.Name))+". Window status: "+System.Text.Json.JsonSerializer.Serialize(NativeInput.CaptureWindowStatus(source.Handle)));
            var sourceChoiceBounds=sourceChoice.BoundingRectangle;
            NativeInput.Click(new Point(sourceChoiceBounds.Left+sourceChoiceBounds.Width/2,sourceChoiceBounds.Top+sourceChoiceBounds.Height/2),180,90,220);
            Thread.Sleep(350);
            if(selector.SelectedItem?.Name!=sourceChoice.Name)throw new InvalidOperationException("SmartBP did not retain the virtual video source selection");

            SetToggle(autoApply,true);
            SetToggle(debugLog,!recognitionReplay);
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
            var expectedConfirmTitle=appLanguage switch { "ja_JP"=>"自動認識を開始", "zh_Hans"=>"启动自动识别", _=>"Start automatic recognition" };
            var confirmWindow=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(w=>w.Title==expectedConfirmTitle),"SmartBP start confirmation",10000);
            recording.Mark("start-confirmation-opened",new{window=confirmWindow.Title,hwnd=confirmWindow.Handle});
            gameRecording.Mark("start-confirmation-opened",new{window=confirmWindow.Title,hwnd=confirmWindow.Handle});
            frontRecording.Mark("start-confirmation-opened",new{window=confirmWindow.Title,hwnd=confirmWindow.Handle});
            var confirmRoot=ui.Automation.FromHandle(new IntPtr(confirmWindow.Handle));
            var confirmName=appLanguage switch { "ja_JP"=>"確認", "zh_Hans"=>"确认", _=>"Confirm" };
            var confirmButton=confirmRoot.FindAllDescendants(cf=>cf.ByName(confirmName).And(cf.ByControlType(ControlType.Button))).Single();
            var confirmBounds=confirmButton.BoundingRectangle;
            NativeInput.Activate(new IntPtr(confirmWindow.Handle));
            NativeInput.Click(new Point(confirmBounds.Left+confirmBounds.Width/2,confirmBounds.Top+confirmBounds.Height/2),180,100,220);
            UiSession.Wait(()=>
            {
                using var status=JsonDocument.Parse(BridgeClient.Call(bridgeContext,"smartbp-status"));
                return status.RootElement.GetProperty("result").GetProperty("isRecognizing").GetBoolean()?new object():null;
            },"SmartBP recognition service start",15000);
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
            var appliedReplayEvents=new HashSet<string>(StringComparer.Ordinal);
            while(playbackClock.Elapsed<TimeSpan.FromSeconds(durationSeconds))
            {
                var nextReplayEventElapsed=recognitionReplay
                    ? replayEvents.Where(element=>!appliedReplayEvents.Contains(element.GetProperty("id").GetString()!))
                        .Select(element=>TimeSpan.FromSeconds(element.GetProperty("sourceSeconds").GetDouble()-startSeconds))
                        .DefaultIfEmpty(TimeSpan.MaxValue).Min()
                    : TimeSpan.MaxValue;
                var nextDeadline=Math.Min(nextProgressSnapshot.TotalMilliseconds,nextReplayEventElapsed.TotalMilliseconds);
                var untilNext=Math.Min(nextDeadline-playbackClock.Elapsed.TotalMilliseconds,TimeSpan.FromSeconds(durationSeconds).TotalMilliseconds-playbackClock.Elapsed.TotalMilliseconds);
                Thread.Sleep((int)Math.Clamp(Math.Ceiling(untilNext),50,1000));
                var progressDue=playbackClock.Elapsed>=nextProgressSnapshot;
                var replayEventDue=recognitionReplay&&playbackClock.Elapsed>=nextReplayEventElapsed;
                if(!progressDue&&!replayEventDue)continue;

                JsonElement? sourcePosition=null;
                try
                {
                    using var sourceState=JsonDocument.Parse(File.ReadAllText(playerMarker+".state"));
                    sourcePosition=sourceState.RootElement.Clone();
                }
                catch(IOException) { }
                catch(JsonException) { }
                if(recognitionReplay)
                {
                    var expectedSourceSeconds=startSeconds+playbackClock.Elapsed.TotalSeconds;
                    foreach(var replayEvent in replayEvents.Where(element=>playbackClock.Elapsed>=TimeSpan.FromSeconds(element.GetProperty("sourceSeconds").GetDouble()-startSeconds)))
                    {
                        var eventId=replayEvent.GetProperty("id").GetString()!;
                        if(!appliedReplayEvents.Add(eventId))continue;
                        var eventKind=replayEvent.GetProperty("kind").GetString();
                        var result=eventKind switch
                        {
                            "apply-bp-state"=>BridgeClient.Call(bridgeContext,"smartbp-replay-apply-bp-state",replayEvent.GetRawText()),
                            "guidance-step"=>BridgeClient.Call(bridgeContext,"smartbp-replay-move-guidance",replayEvent.GetProperty("guidanceStep").GetInt32().ToString(System.Globalization.CultureInfo.InvariantCulture)),
                            "hunter-pick"=>BridgeClient.Call(bridgeContext,"smartbp-replay-pick-hunter",replayEvent.GetRawText()),
                            _=>throw new InvalidDataException("Unknown SmartBP replay event kind: "+eventKind)
                        };
                        double? observedSourceSeconds=sourcePosition is { } position&&position.TryGetProperty("positionSeconds",out var positionValue)?positionValue.GetDouble():null;
                        var detail=new{eventId,kind=eventKind,referenceTakeId="T-SMART-WGC-21",referenceSourceSeconds=replayEvent.GetProperty("sourceSeconds").GetDouble(),scheduledSourceSeconds=expectedSourceSeconds,observedSourceSeconds,sourceClockDeltaSeconds=observedSourceSeconds is { } observed?observed-expectedSourceSeconds:(double?)null,clockBasis="playback-elapsed-from-source-release",recordedCaptureSeconds=replayEvent.GetProperty("referenceCaptureSeconds").GetDouble(),businessResult=JsonDocument.Parse(result).RootElement.Clone()};
                        recording.Mark("smartbp-recognition-replay-event-applied",detail);
                        gameRecording.Mark("smartbp-recognition-replay-event-applied",detail);
                        frontRecording.Mark("smartbp-recognition-replay-event-applied",detail);
                    }
                }
                if(!progressDue)continue;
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
            if(recognitionReplay&&appliedReplayEvents.Count!=replayEvents.Length)throw new InvalidOperationException($"SmartBP replay applied {appliedReplayEvents.Count}/{replayEvents.Length} reference events");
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

    private static bool IsFrontTitle(string title)=>title is "BP 主窗口" or "BP Main Window" or "BP メインウィンドウ";
}
