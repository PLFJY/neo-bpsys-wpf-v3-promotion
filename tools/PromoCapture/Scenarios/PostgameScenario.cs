using System.Diagnostics;
using System.Text.Json;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace PromoCapture.Scenarios;

/// <summary>Feeds the user-provided result screenshot to SmartBP through a real WGC window source.</summary>
internal static class PostgameScenario
{
    public static void Run(int pid,string contextRoot,string imagePath,string backendOutput,string frontOutput)
    {
        if(!File.Exists(imagePath))throw new FileNotFoundException("Postgame screenshot missing",imagePath);
        var sourceTitle="PROMO_POSTGAME_SOURCE";
        var sourcePlayer=Process.Start(new ProcessStartInfo(Environment.ProcessPath ?? throw new InvalidOperationException("Capture process path is unavailable"))
        {
            UseShellExecute=false,
            CreateNoWindow=true,
            WorkingDirectory=AppContext.BaseDirectory,
            ArgumentList={"image-source",Path.GetFullPath(imagePath),sourceTitle}
        }) ?? throw new InvalidOperationException("Could not start the postgame image source");
        try
        {
            var takeId=Path.GetFileNameWithoutExtension(backendOutput)
                .Replace("-BASE", "", StringComparison.OrdinalIgnoreCase)
                .Replace("-BACKEND", "", StringComparison.OrdinalIgnoreCase);
            var sourceOutput=backendOutput.Replace("-BACKEND.mkv","-SOURCE.mkv",StringComparison.OrdinalIgnoreCase);
            if(sourceOutput==backendOutput)throw new ArgumentException("Postgame backend output name must end in -BACKEND.mkv so its WGC source track can be named.",nameof(backendOutput));
            if(File.Exists(sourceOutput))throw new IOException("Postgame WGC source output already exists: "+sourceOutput);
            var source=UiSession.Wait(()=>NativeInput.Windows(sourcePlayer.Id).SingleOrDefault(window=>window.Title==sourceTitle),"postgame screenshot source window",15000);
            var main=NativeInput.Windows(pid).Single(window=>window.Title is "后台管理" or "Backend" or "Classic Backend Shell");
            NativeInput.MovePreservingSize(new IntPtr(source.Handle),Point.Empty);
            var context=Path.GetFullPath(contextRoot);
            BridgeClient.Call(context,"prepare-postgame-demo");
            NativeInput.MovePreservingSize(new IntPtr(main.Handle),Point.Empty);
            using var sourceRecording=new Recording(sourceOutput,"libx264","gfxcapture",[source.Handle],preserveAlpha:false);
            sourceRecording.Mark("postgame-source-window-ready",new{takeId,sourceImage=Path.GetFullPath(imagePath),sourceHwnd=source.Handle,sourceTitle,sourceMethod="WGC HWND"});
            using var ui=new UiSession(pid);
            // A clean isolated profile may still have the one-time bulletin on first launch.
            // Dismiss it through the normal UI and keep the backend unobstructed.
            ui.FormatBo3();
            ui.CloseInfoBarIfOpen();
            // POST is a fresh isolated profile with no imported packages. The
            // product defaults to builtin when active-package.json is absent.
            var activePackageState=Path.Combine(context,"AppData","FrontedLayoutPackages","active-package.json");
            if(File.Exists(activePackageState))
            {
                using var packageState=JsonDocument.Parse(File.ReadAllText(activePackageState));
                if(packageState.RootElement.GetProperty("PackageId").GetString()!="builtin")
                    throw new InvalidOperationException("POST capture requires builtin BPUI; active package state: "+packageState.RootElement.GetRawText());
            }
            ui.Navigate("智慧 BP");
            var root=ui.Root;
            var loadLocalModule=root.FindAllDescendants(cf=>cf.ByName("加载本地模块").And(cf.ByControlType(ControlType.Button))).SingleOrDefault();
            if(loadLocalModule is not null)
            {
                ui.Click(loadLocalModule);
                _=UiSession.Wait(()=>
                {
                    try { return ui.Find(ui.Root,"SmartBpStopCaptureButton",ControlType.Button); }
                    catch(TimeoutException) { return null; }
                },"loaded SmartBP module",30000);
                root=ui.Root;
            }
            var currentOcr=root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
                .SingleOrDefault(element=>element.Name.StartsWith("当前 OCR 模型：",StringComparison.Ordinal));
            if(currentOcr is null || !currentOcr.Name.Contains("中文 V5 Mobile",StringComparison.Ordinal))
            {
                var switchModel=root.FindAllDescendants(cf=>cf.ByName("切换").And(cf.ByControlType(ControlType.Button))).Single();
                ui.Click(switchModel);
                UiSession.Wait(()=>ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
                    .Any(element=>element.Name.Contains("当前 OCR 模型：中文 V5 Mobile",StringComparison.Ordinal))?new object():null,"Chinese V5 Mobile OCR selected");
                root=ui.Root;
            }
            var stop=ui.Find(root,"SmartBpStopCaptureButton",ControlType.Button);
            if(stop.IsEnabled){ui.Click(stop);Thread.Sleep(600);}
            var selector=ui.Find(root,"SmartBpWindowSelector").AsComboBox();
            var selectorBounds=selector.BoundingRectangle;
            var methodCombo=root.FindAllDescendants(cf=>cf.ByControlType(ControlType.ComboBox))
                .Where(combo=>combo.BoundingRectangle.Width>0 && Math.Abs(combo.BoundingRectangle.Top-selectorBounds.Top)<8 && combo.BoundingRectangle.Right<=selectorBounds.Left)
                .Single().AsComboBox();
            methodCombo.Expand();Thread.Sleep(150);
            var wgc=methodCombo.Items.FirstOrDefault(item=>item.Name.Contains("Windows Graphics Capture",StringComparison.OrdinalIgnoreCase))
                ??methodCombo.Items.FirstOrDefault()
                ??throw new InvalidOperationException("SmartBP capture method list is unavailable");
            var methodBounds=wgc.BoundingRectangle;
            NativeInput.Click(new Point(methodBounds.Left+methodBounds.Width/2,methodBounds.Top+methodBounds.Height/2),160,80,180);
            if(methodCombo.SelectedItem?.Name!=wgc.Name)throw new InvalidOperationException("Could not select WGC for postgame image capture");
            var refresh=root.FindAllDescendants(cf=>cf.ByName("刷新").And(cf.ByControlType(ControlType.Button))).Single();
            ui.Click(refresh);Thread.Sleep(300);
            selector.Expand();Thread.Sleep(150);
            var sourceChoice=selector.Items.SingleOrDefault(item=>item.Name.Contains(sourceTitle,StringComparison.Ordinal));
            if(sourceChoice is null)throw new InvalidOperationException("SmartBP did not list the postgame image source: "+BridgeClient.Call(context,"capture-windows"));
            var sourceBounds=sourceChoice.BoundingRectangle;
            NativeInput.Click(new Point(sourceBounds.Left+sourceBounds.Width/2,sourceBounds.Top+sourceBounds.Height/2),160,80,180);
            Thread.Sleep(250);
            var startCapture=ui.Find(root,"SmartBpStartCaptureButton",ControlType.Button);
            ui.Click(startCapture);
            WaitCapture(true);
            NativeInput.Activate(new IntPtr(main.Handle));
            using var recording=new Recording(backendOutput,"h264_nvenc","gfxcapture",[main.Handle],preserveAlpha:false);
            recording.Mark("scenario",new{takeId,shotIds=new[]{"S40","S41"},source="real user-provided postgame stats screenshot",sourceOutput=Path.GetFullPath(sourceOutput),captureSource="PromoCapture WPF image window via SmartBP WGC",frontOutput=Path.GetFullPath(frontOutput),layout="builtin"});
            recording.Mark("smartbp-capture-started",new{source=sourceTitle,method="WGC"});
            sourceRecording.Mark("smartbp-capture-started",new{takeId,backendOutput=Path.GetFullPath(backendOutput),frontOutput=Path.GetFullPath(frontOutput)});
            ui.Navigate("赛后数据");
            root=ui.Root;
            var recognize=root.FindAllDescendants(cf=>cf.ByName("自动识别并填充赛后数据").And(cf.ByControlType(ControlType.Button))).Single();
            ui.Click(recognize);
            recording.Mark("postgame-recognition-started");
            // Debug rows live on the SmartBP module view model. Return to that
            // page while recognition runs so its real OCR snapshot stays in
            // the visual tree for inspection.
            Thread.Sleep(300);
            ui.Navigate("智慧 BP");
            root=ui.Root;
            var deadline=Stopwatch.StartNew();
            string recognitionJson="{}";
            int recognizedRowCount=0;
            while(deadline.ElapsedMilliseconds<90000)
            {
                recognitionJson=BridgeClient.Call(context,"postgame-status");
                using var status=JsonDocument.Parse(recognitionJson);
                var result=status.RootElement.GetProperty("result");
                recognizedRowCount=result.TryGetProperty("rowCount",out var count)&&count.ValueKind==JsonValueKind.Number?count.GetInt32():0;
                if(result.TryGetProperty("viewModelFound",out var found)&&found.GetBoolean()&&recognizedRowCount>=5)break;
                Thread.Sleep(500);
            }
            if(recognizedRowCount<5)throw new TimeoutException("SmartBP did not produce five real OCR table rows: "+recognitionJson);
            using(var status=JsonDocument.Parse(recognitionJson))
            {
                var result=status.RootElement.GetProperty("result");
                var rows=result.GetProperty("rows").Clone();
                var lineText=result.GetProperty("lineCount").GetString()??"";
                recording.Mark("postgame-ocr-observed",new{ocrLineCount=lineText,rowCount=recognizedRowCount,rows,diagnostics=result.GetProperty("diagnostics").GetString()});
            }
            ui.Navigate("赛后数据");
            root=ui.Root;
            var showResult=BridgeClient.Call(context,"show-game-data");
            var gameDataWindow=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.Title.Contains("GameDataWindow",StringComparison.OrdinalIgnoreCase)||window.Title.Contains("赛后数据窗口",StringComparison.Ordinal)),"builtin GameDataWindow",12000);
            NativeInput.MovePreservingSize(new IntPtr(gameDataWindow.Handle),Point.Empty);
            recording.Mark("game-data-window-ready",new{hwnd=gameDataWindow.Handle,title=gameDataWindow.Title,layout="builtin",nativeSize="1440x810",showResult,frontOutput=Path.GetFullPath(frontOutput),frontCapture="follow-up capture-window WGC session"});
            sourceRecording.Mark("game-data-window-ready",new{takeId,hwnd=gameDataWindow.Handle,title=gameDataWindow.Title,layout="builtin"});
            recording.Dispose();
            using(var frontRecording=new Recording(frontOutput,"ffv1","gfxcapture",[gameDataWindow.Handle]))
            {
                var paired=new{takeId,backendOutput=Path.GetFullPath(backendOutput),sourceOutput=Path.GetFullPath(sourceOutput),backendEvent="game-data-window-ready",sourceStartUtc=sourceRecording.StartedAtUtc};
                frontRecording.Mark("paired-postgame-result-window",paired);
                sourceRecording.Mark("postgame-result-front-capture-started",paired);
                Thread.Sleep(10000);
                frontRecording.Mark("postgame-result-display-complete");
            }
            sourceRecording.Mark("postgame-capture-complete",new{takeId,backendOutput=Path.GetFullPath(backendOutput),frontOutput=Path.GetFullPath(frontOutput)});
            Console.WriteLine(JsonSerializer.Serialize(new{takeId,backendOutput=Path.GetFullPath(backendOutput),frontOutput=Path.GetFullPath(frontOutput),screenshot=Path.GetFullPath(imagePath),source=new{pid=sourcePlayer.Id,hwnd=source.Handle,title=sourceTitle,method="WGC"},ocr=JsonDocument.Parse(recognitionJson).RootElement.GetProperty("result").Clone(),frontWindow=gameDataWindow.Title}));
            ui.Navigate("智慧 BP");
            var stopCapture=ui.Find(ui.Root,"SmartBpStopCaptureButton",ControlType.Button);
            if(stopCapture.IsEnabled){ui.Click(stopCapture);WaitCapture(false);}

            void WaitCapture(bool expected)
            {
                var clock=Stopwatch.StartNew();
                while(clock.ElapsedMilliseconds<10000)
                {
                    using var state=JsonDocument.Parse(BridgeClient.Call(context,"capture-status"));
                    if(state.RootElement.GetProperty("result").GetProperty("isCapturing").GetBoolean()==expected)return;
                    Thread.Sleep(100);
                }
                throw new TimeoutException("SmartBP WGC capture state did not become "+expected);
            }
        }
        finally
        {
            if(!sourcePlayer.HasExited){try{sourcePlayer.CloseMainWindow();if(!sourcePlayer.WaitForExit(3000))sourcePlayer.Kill(true);}catch{}}
        }
    }
}
