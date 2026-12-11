using System.Diagnostics;
using System.Text.Json;
using System.Security.Cryptography;
using FlaUI.UIA3;
using FlaUI.Core.AutomationElements;

namespace PromoCapture;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if(args.Contains("--no-capture"))
        {
            Environment.SetEnvironmentVariable("PROMOCAPTURE_TRACE_ONLY","1");
            args=args.Where(argument=>argument!="--no-capture").ToArray();
        }
        if(args.Length>0 && args[0]=="video-source")return SmartBpVideoSourceWindow.Run(Path.GetFullPath(args[1]),args[2],args[3],args[4]);
        if(args.Length>0 && args[0]=="image-source")return SmartBpImageSourceWindow.Run(Path.GetFullPath(args[1]),args[2]);
        try
        {
            NativeInput.EnablePhysicalPixels();
            if (args.Length == 0) throw new ArgumentException("Commands: environment | launch <exe> <dataRoot> | startup-capture <exe> <dataRoot> <output.mkv> <seconds> | restart <pid> <exe> <dataRoot> | inspect <pid> | close <pid>");
            switch (args[0])
            {
                case "environment":
                    Print(new { capture = new { width = 1920, height = 1080, fps = 60 }, screens = Screen.AllScreens.Select(x => new { x.DeviceName, x.Bounds, x.Primary }) });
                    break;
                case "launch":
                    var exe = Path.GetFullPath(args[1]);
                    var root = Path.GetFullPath(args[2]);
                    Print(StartIsolated(exe,root));
                    break;
                case "startup-capture":
                    Print(CaptureStartup(Path.GetFullPath(args[1]),Path.GetFullPath(args[2]),Path.GetFullPath(args[3]),int.Parse(args[4])));
                    break;
                case "inspect":
                    using (var automation = new UIA3Automation())
                    {
                        var pid = int.Parse(args[1]);
                        var handle = new IntPtr(NativeInput.Windows(pid).Single(x=>x.Title is "后台管理" or "Backend" or "Classic Backend Shell").Handle);
                        Print(Inspect(automation.FromHandle(handle),0));
                    }
                    break;
                case "nav-texts":
                    using(var navUi=new UiSession(int.Parse(args[1])))
                    {
                        if(args.Length>3)navUi.Navigate(args[3]);
                        File.WriteAllText(Path.GetFullPath(args[2]),System.Text.Json.JsonSerializer.Serialize(navUi.Root.FindAllDescendants(cf=>cf.ByControlType(FlaUI.Core.Definitions.ControlType.Text))
                            .Where(element=>!string.IsNullOrWhiteSpace(element.Name)&&element.BoundingRectangle.Left<180)
                            .Select(element=>new{name=element.Name,bounds=element.BoundingRectangle}).ToArray()));
                    }
                    break;
                case "navigate":
                    using(var navigationUi=new UiSession(int.Parse(args[1])))navigationUi.Navigate(args[2]);
                    break;
                case "read-edits":
                    using(var automation=new UIA3Automation())
                    {
                        var editRoot=Window(automation,int.Parse(args[1]));
                        Print(editRoot.FindAllDescendants(cf=>cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).Select(element=>new
                        {
                            id=element.Properties.AutomationId.ValueOrDefault,
                            name=element.Name,
                            value=element.Patterns.Value.IsSupported?element.Patterns.Value.Pattern.Value.Value:null,
                            bounds=element.BoundingRectangle,
                            enabled=element.IsEnabled
                        }).ToArray());
                    }
                    break;
                case "read-edits-window":
                    using(var editWindowAutomation=new UIA3Automation())
                    {
                        var editWindow=editWindowAutomation.FromHandle(new IntPtr(long.Parse(args[2])));
                        Print(editWindow.FindAllDescendants(cf=>cf.ByControlType(FlaUI.Core.Definitions.ControlType.Edit)).Select(element=>new
                        {
                            id=element.Properties.AutomationId.ValueOrDefault,
                            name=element.Name,
                            value=element.Patterns.Value.IsSupported?element.Patterns.Value.Pattern.Value.Value:null,
                            bounds=element.BoundingRectangle,
                            enabled=element.IsEnabled
                        }).ToArray());
                    }
                    break;
                case "find-text":
                    using(var automation=new UIA3Automation())
                    {
                        var textRoot=Window(automation,int.Parse(args[1]));
                        Print(textRoot.FindAllDescendants(cf=>cf.ByControlType(FlaUI.Core.Definitions.ControlType.Text))
                            .Where(element=>element.Name.Contains(args[2],StringComparison.Ordinal))
                            .Select(element=>new{name=element.Name,bounds=element.BoundingRectangle,offscreen=element.Properties.IsOffscreen.ValueOrDefault}).ToArray());
                    }
                    break;
                case "radios":
                    using(var automation=new UIA3Automation())
                    {
                        var radioRoot=Window(automation,int.Parse(args[1]));
                        Print(radioRoot.FindAllDescendants(cf=>cf.ByControlType(FlaUI.Core.Definitions.ControlType.RadioButton)).Select(element=>new{id=element.Properties.AutomationId.ValueOrDefault,name=element.Name,bounds=element.BoundingRectangle,selected=element.Patterns.SelectionItem.IsSupported?element.Patterns.SelectionItem.Pattern.IsSelected:false}).ToArray());
                    }
                    break;
                case "control-info":
                    using(var controlUi=new UiSession(int.Parse(args[1])))
                    {
                        var control=controlUi.Find(controlUi.Root,args[2]);
                        File.WriteAllText(Path.GetFullPath(args[3]),System.Text.Json.JsonSerializer.Serialize(new{id=control.Properties.AutomationId.ValueOrDefault,name=control.Name,bounds=control.BoundingRectangle,enabled=control.IsEnabled,offscreenSupported=control.Properties.IsOffscreen.IsSupported,offscreen=control.Properties.IsOffscreen.ValueOrDefault}));
                    }
                    break;
                case "windows": Print(NativeInput.Windows(int.Parse(args[1])));break;
                case "foreground": Print(NativeInput.Foreground());break;
                case "activate":
                    NativeInput.Activate(new IntPtr(NativeInput.Windows(int.Parse(args[1])).Single(window=>window.Title is "后台管理" or "Backend" or "Classic Backend Shell").Handle));
                    break;
                case "activate-window":
                    NativeInput.Activate(new IntPtr(long.Parse(args[1])));
                    break;
                case "bridge":
                    var bridgeRoot=Path.GetFullPath(args[1]);
                    var bridgeArgument=args.Length>3?args[3]:null;
                    if(args[2]=="load-smartbp"&&bridgeArgument is not null)bridgeArgument=Path.GetFullPath(bridgeArgument);
                    Console.WriteLine(BridgeClient.Call(bridgeRoot,args[2],bridgeArgument));
                    break;
                case "open-file":
                    using(var ui=new UiSession(int.Parse(args[1])))ui.CompleteOpenFile(args[2]);
                    break;
                case "prepare-roster":
                    using(var ui=new UiSession(int.Parse(args[1])))
                    {
                        ui.Navigate("队伍信息");
                        foreach(var member in new[]{"Wolves_487","Wolves_Jelly","Wolves_XMX","Wolves_DKing","Gr_mlx"})ui.OnField(member);
                        ui.Navigate("选择角色");
                    }
                    break;
                case "open-front":
                    using(var ui=new UiSession(int.Parse(args[1])))ui.OpenFront(args[2]);
                    break;
                case "progress-items":
                    using(var ui=new UiSession(int.Parse(args[1])))
                    {
                        NativeInput.Activate(ui.Root.Properties.NativeWindowHandle.Value);
                        ui.Click(ui.Root.FindAllDescendants(cf=>cf.ByName("BO3").And(cf.ByControlType(FlaUI.Core.Definitions.ControlType.RadioButton))).Single());
                        var combo=ui.Find(ui.Root,"GameProgressComboBox").AsComboBox();
                        ui.Click(combo);Thread.Sleep(300);
                        Print(combo.Items.Select(item=>item.Name).ToArray());
                    }
                    break;
                case "select-progress":
                    using(var ui=new UiSession(int.Parse(args[1])))
                    {
                        NativeInput.Activate(ui.Root.Properties.NativeWindowHandle.Value);
                        var combo=ui.Find(ui.Root,"GameProgressComboBox").AsComboBox();
                        ui.Click(combo);Thread.Sleep(250);
                        ui.Click(combo.Items.Single(item=>item.Name==args[2]));
                    }
                    break;
                case "pick-sur":
                    using(var ui=new UiSession(int.Parse(args[1])))ui.PickSurvivor(int.Parse(args[2]),args[3],args[4]);
                    break;
                case "scenario":
                    if(args[1]=="T-STARTUP")Print(CaptureStartup(Path.GetFullPath(args[2]),Path.GetFullPath(args[3]),Path.GetFullPath(args[4]),int.Parse(args[5])));
                    else if(args[1]=="T-TEAM")Scenarios.TeamScenario.Run(int.Parse(args[2]),Path.GetFullPath(args[3]),args[4],args.Length>5?Path.GetFullPath(args[5]):null,args.Length>6&&args[6]=="color-only");
                    else if(args[1]=="T-MANUAL-BP")Scenarios.PickScenario.Run(int.Parse(args[2]),args[3]);
                    else if(args[1]=="T-GUIDANCE")Scenarios.GuidanceScenario.Run(int.Parse(args[2]),args[3],args.Length>4?args[4]:".capture/environments/MAIN");
                    else if(args[1]=="T-DESIGN")Scenarios.DesignerScenario.Run(int.Parse(args[2]),long.Parse(args[3]),args[4]);
                    else if(args[1]=="T-DESIGN-AUTO")Scenarios.DesignerScenario.RunFromUi(int.Parse(args[2]),Path.GetFullPath(args[3]),args[4]);
                    else if(args[1]=="T-ANIMATION")Scenarios.AnimationScenario.Run(int.Parse(args[2]),long.Parse(args[3]),args[4]);
                    else if(args[1]=="T-ANIMATION-AUTO")Scenarios.AnimationScenario.RunFromUi(int.Parse(args[2]),Path.GetFullPath(args[3]),args[4]);
                    else if(args[1]=="T-SMART")Scenarios.SmartBpVideoScenario.Run(int.Parse(args[2]),args[3],Path.GetFullPath(args[4]),double.Parse(args[5],System.Globalization.CultureInfo.InvariantCulture),int.Parse(args[6]),args[7]);
                    else if(args[1]=="T-MATCH-FULL")Scenarios.MatchFullScenario.Run(int.Parse(args[2]),args[3],args[4]);
                    else if(args[1]=="T-TALENT")Scenarios.TalentScenario.Run(int.Parse(args[2]),args[3],args[4]);
                    else if(args[1]=="T-SCORE")Scenarios.ScoreScenario.Run(int.Parse(args[2]),args[3],args[4]);
                    else if(args[1]=="T-BP")Scenarios.RosterBpScenario.Run(int.Parse(args[2]),args[3],args[4]);
                    else if(args[1]=="T-MAP")Scenarios.MapBpScenario.Run(int.Parse(args[2]),args[3],args[4]);
                    else if(args[1]=="T-PACKAGE")Scenarios.PackageScenario.Run(int.Parse(args[2]),args[3],args[4]);
                    else if(args[1]=="T-MRC-LAYOUT-TRIO")Scenarios.MrcLayoutTrioScenario.Run(int.Parse(args[2]),args[3],args[4]);
                    else if(args[1]=="T-MRC-CLASSIC")Scenarios.MrcClassicScenario.Run(int.Parse(args[2]),args[3],Path.GetFullPath(args[4]+".mkv"));
                    else if(args[1]=="T-POST")Scenarios.PostgameScenario.Run(int.Parse(args[2]),args[3],Path.GetFullPath(args[4]),args[5],args[6]);
                    else throw new ArgumentException("Scenario not implemented: "+args[1]);
                    break;
                case "inspect-window":
                    using(var automation=new UIA3Automation())
                    {
                        var window=NativeInput.Windows(int.Parse(args[1])).Single(x=>x.Handle==long.Parse(args[2]));
                        Print(Inspect(automation.FromHandle(new IntPtr(window.Handle)),0));
                    }
                    break;
                case "click":
                    using (var automation = new UIA3Automation())
                    {
                        var window = Window(automation,int.Parse(args[1]));
                        NativeInput.Activate(window.Properties.NativeWindowHandle.Value);
                        var target = WaitElement(window,args[2],args[3]);
                        var bounds=target.BoundingRectangle;
                        if(bounds.Width<=0 || bounds.Height<=0 || target.IsOffscreen) throw new InvalidOperationException("Target is not visible");
                        NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),twice:args.Length>4&&args[4]=="double");
                    }
                    break;
                case "click-window":
                    using(var automation=new UIA3Automation())
                    {
                        var targetWindow=automation.FromHandle(new IntPtr(long.Parse(args[2])));
                        NativeInput.Activate(targetWindow.Properties.NativeWindowHandle.Value);
                        var target=WaitElement(targetWindow,args[3],args[4]);
                        var bounds=target.BoundingRectangle;
                        if(bounds.Width<=0 || bounds.Height<=0 || target.IsOffscreen)throw new InvalidOperationException("Target is not visible");
                        NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),twice:args.Length>5&&args[5]=="double");
                    }
                    break;
                case "invoke-window":
                    using(var automation=new UIA3Automation())
                    {
                        var targetWindow=automation.FromHandle(new IntPtr(long.Parse(args[2])));
                        NativeInput.Activate(targetWindow.Properties.NativeWindowHandle.Value);
                        var target=WaitElement(targetWindow,args[3],args[4]);
                        if(!target.Patterns.Invoke.IsSupported)throw new NotSupportedException("Target does not expose UIA InvokePattern");
                        UiSession.Invoke(target);
                    }
                    break;
                case "select-combo":
                    using(var automation=new UIA3Automation())
                    {
                        var targetWindow=automation.FromHandle(new IntPtr(long.Parse(args[2])));
                        NativeInput.Activate(targetWindow.Properties.NativeWindowHandle.Value);
                        var combo=WaitElement(targetWindow,"id",args[3]).AsComboBox();
                        combo.Expand();Thread.Sleep(150);
                        var item=combo.Items.Single(x=>x.Name==args[4]);
                        if(item.Patterns.SelectionItem.IsSupported)item.Patterns.SelectionItem.Pattern.Select();
                        else
                        {
                            var bounds=item.BoundingRectangle;
                            NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),180,80,180);
                        }
                    }
                    break;
                case "combo-items":
                    using(var automation=new UIA3Automation())
                    {
                        var targetWindow=automation.FromHandle(new IntPtr(long.Parse(args[2])));
                        var combo=WaitElement(targetWindow,"id",args[3]).AsComboBox();
                        Print(new{selected=combo.SelectedItem?.Name,items=combo.Items.Select(x=>new{name=x.Name,type=x.Properties.ControlType.ValueOrDefault.ToString(),bounds=x.BoundingRectangle}).ToArray()});
                    }
                    break;
                case "combo-items-index":
                    using(var automation=new UIA3Automation())
                    {
                        var targetWindow=automation.FromHandle(new IntPtr(long.Parse(args[2])));
                        var combos=targetWindow.FindAllDescendants(cf=>cf.ByControlType(FlaUI.Core.Definitions.ControlType.ComboBox));
                        var combo=combos[int.Parse(args[3])].AsComboBox();
                        Print(new{selected=combo.SelectedItem?.Name,items=combo.Items.Select(x=>new{name=x.Name,type=x.Properties.ControlType.ValueOrDefault.ToString(),bounds=x.BoundingRectangle}).ToArray()});
                    }
                    break;
                case "scroll-window":
                    using(var automation=new UIA3Automation())
                    {
                        var targetWindow=automation.FromHandle(new IntPtr(long.Parse(args[2])));
                        var container=WaitElement(targetWindow,"id",args[3]);
                        if(!container.Patterns.Scroll.IsSupported)throw new NotSupportedException("Target does not expose UIA ScrollPattern");
                        var direction=int.Parse(args[4]);
                        container.Patterns.Scroll.Pattern.Scroll(FlaUI.Core.Definitions.ScrollAmount.NoAmount,direction>0?FlaUI.Core.Definitions.ScrollAmount.LargeIncrement:FlaUI.Core.Definitions.ScrollAmount.LargeDecrement);
                    }
                    break;
                case "place":
                    using (var automation = new UIA3Automation())
                        NativeInput.Place(Window(automation,int.Parse(args[1])).Properties.NativeWindowHandle.Value,new Rectangle(int.Parse(args[2]),int.Parse(args[3]),int.Parse(args[4]),int.Parse(args[5])));
                    break;
                case "place-window":
                    NativeInput.Place(new IntPtr(long.Parse(args[1])),new Rectangle(int.Parse(args[2]),int.Parse(args[3]),int.Parse(args[4]),int.Parse(args[5])));
                    break;
                case "pointer": NativeInput.Move(new Point(int.Parse(args[1]),int.Parse(args[2])),int.Parse(args[3]),args.Length>4?args[4]:"smooth"); break;
                case "click-point": NativeInput.Click(new Point(int.Parse(args[1]),int.Parse(args[2]))); break;
                case "double-click-point": NativeInput.Click(new Point(int.Parse(args[1]),int.Parse(args[2])),twice:true); break;
                case "drag":
                    NativeInput.Drag(args.Skip(2).Select(x=>x.Split(',')).Select(x=>new Point(int.Parse(x[0]),int.Parse(x[1]))).ToArray(),int.Parse(args[1]));
                    break;
                case "text": NativeInput.Text(args[1]); break;
                case "key": NativeInput.Chord(args.Skip(1).Select(ushort.Parse).ToArray()); break;
                case "scroll": NativeInput.Scroll(int.Parse(args[1])); break;
                case "capture-check":
                    using (var automation = new UIA3Automation())
                    {
                        var w=Window(automation,int.Parse(args[1]));
                        var hwnd=w.Properties.NativeWindowHandle.Value;
                        NativeInput.Activate(hwnd);
                        Thread.Sleep(500);
                        using(var recording=new Recording(args[3],args.Length>4?args[4]:"h264_nvenc"))
                        {
                            recording.Mark("capture-check-window",new {pid=int.Parse(args[1]),title=w.Name});
                            NativeInput.Move(new Point(1100,700),700);
                            Thread.Sleep(int.Parse(args[2])*1000);
                        }
                    }
                    break;
                case "capture-window":
                    NativeInput.Activate(new IntPtr(long.Parse(args[2])));
                    Thread.Sleep(300);
                    using(var rec=new Recording(args[4],"ffv1","gfxcapture",[long.Parse(args[2])]))
                    {
                        rec.Mark("wgc-window",new{pid=int.Parse(args[1]),hwnd=long.Parse(args[2]),durationSeconds=int.Parse(args[3])});
                        Thread.Sleep(int.Parse(args[3])*1000);
                    }
                    break;
                case "screenshot":
                    using(var automation=new UIA3Automation())
                    {
                        var w=Window(automation,int.Parse(args[1]));
                        var hwnd=w.Properties.NativeWindowHandle.Value;
                        NativeInput.Activate(hwnd);
                        NativeInput.SaveWgcScreenshot(hwnd,args[2]);
                    }
                    break;
                case "screenshot-window":
                    var screenshotHwnd=new IntPtr(long.Parse(args[2]));
                    NativeInput.Activate(screenshotHwnd);
                    NativeInput.SaveWgcScreenshot(screenshotHwnd,args[3]);
                    break;
                case "close":
                    CloseSoftware(int.Parse(args[1]));
                    break;
                case "restart":
                    var restartPid=int.Parse(args[1]);
                    var restartExe=Path.GetFullPath(args[2]);
                    var restartRoot=Path.GetFullPath(args[3]);
                    CloseSoftware(restartPid);
                    Print(StartIsolated(restartExe,restartRoot));
                    break;
                default: throw new ArgumentException("Unknown command: " + args[0]);
            }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }

    private static object StartIsolated(string exe,string root)
    {
        var process=StartIsolatedProcess(exe,root);
        return new{process.Id,exe,dataRoot=root};
    }

    private static object CaptureStartup(string exe,string root,string output,int seconds)
    {
        if(seconds<1||seconds>90)throw new ArgumentOutOfRangeException(nameof(seconds),"Startup capture duration must be 1–90 seconds");
        var running=FindRunningRuntimeProcessIds(exe);
        if(running.Length>0)throw new InvalidOperationException("Startup capture requires a fresh process; close existing isolated runtime PID(s) first: "+string.Join(", ",running));
        Process? process=null;
        try
        {
            using var matte=new StartupMatte();
            using var recording=new Recording(output);
            recording.Mark("startup-matte-ready",new{bounds=matte.Bounds,capture="FFmpeg Windows Graphics Capture monitor source",cursorIncluded=false});
            var clock=Stopwatch.StartNew();
            process=StartIsolatedProcess(exe,root);
            recording.Mark("scenario",new{takeId=Path.GetFileNameWithoutExtension(output),pid=process.Id,exe,dataRoot=root,action="launch original software with its default window size and native startup animation",cursorIncluded=false});
            NativeInput.WindowInfo? mainWindow=null;
            var originalTopmost=false;
            while(clock.ElapsedMilliseconds<20000&&!process.HasExited)
            {
                mainWindow=NativeInput.Windows(process.Id).FirstOrDefault(window=>window.Title is "后台管理" or "Backend" or "Classic Backend Shell");
                if(mainWindow is not null)
                {
                    var hwnd=new IntPtr(mainWindow.Handle);
                    originalTopmost=NativeInput.IsTopmost(hwnd);
                    NativeInput.Topmost(hwnd,true);
                    NativeInput.Activate(hwnd);
                    break;
                }
                Thread.Sleep(100);
            }
            if(mainWindow is not null)
                recording.Mark("default-startup-window-visible",new{mainWindow.Title,mainWindow.Handle,bounds=NativeInput.WindowBounds(new IntPtr(mainWindow.Handle)),originalTopmost,temporaryTopmost=true});
            else recording.Mark("main-window-not-observed-before-timeout",new{pid=process.Id,processExited=process.HasExited});
            var remaining=seconds*1000-(int)clock.ElapsedMilliseconds;
            if(remaining>0)Thread.Sleep(remaining);
            if(mainWindow is not null)NativeInput.Topmost(new IntPtr(mainWindow.Handle),originalTopmost);
            recording.Mark("startup-capture-complete",new{durationSeconds=seconds});
            return new{process.Id,exe,dataRoot=root,output,durationSeconds=seconds,defaultWindowSizePreserved=true,cursorIncluded=false,capture="WGC monitor with black matte until HWND exists, then original app HWND raised without resizing",launchedProcessClosedAfterCapture=true};
        }
        finally
        {
            if(process is not null&&!process.HasExited)CloseSoftware(process.Id);
            process?.Dispose();
        }
    }

    private static int[] FindRunningRuntimeProcessIds(string exe)
    {
        var expected=Path.GetFullPath(exe);
        var ids=new List<int>();
        foreach(var candidate in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(expected)))
        {
            using(candidate)
            {
                try
                {
                    var path=candidate.MainModule?.FileName;
                    if(path is not null&&string.Equals(Path.GetFullPath(path),expected,StringComparison.OrdinalIgnoreCase))ids.Add(candidate.Id);
                }
                catch(InvalidOperationException) { }
                catch(System.ComponentModel.Win32Exception) { }
            }
        }
        return ids.ToArray();
    }

    private static Process StartIsolatedProcess(string exe,string root)
    {
        if (!File.Exists(exe)) throw new FileNotFoundException("Capture build missing", exe);
        var runtimeDirectory=Path.GetDirectoryName(exe)!;
        var corePath=Path.Combine(runtimeDirectory,"neo-bpsys-wpf.Core.dll");
        if (!File.Exists(corePath)) throw new InvalidOperationException("Not a software runtime directory");
        using var marker=JsonDocument.Parse(File.ReadAllText(Path.Combine(runtimeDirectory,"promo-runtime.json")));
        var coreHash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(corePath)));
        if (!marker.RootElement.GetProperty("isolatedPaths").GetBoolean() || coreHash != marker.RootElement.GetProperty("coreSha256").GetString())
            throw new InvalidOperationException("Capture runtime identity/hash mismatch; rebuild isolation overlay");
        Directory.CreateDirectory(root);
        if(File.Exists(Path.Combine(runtimeDirectory,"Plugins","promo.capture.bridge","PromoBridge.dll")))
        {
            var statusPath=Path.Combine(root,"AppData","PluginStatus.json");
            Directory.CreateDirectory(Path.GetDirectoryName(statusPath)!);
            var status=File.Exists(statusPath)?System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(statusPath))!:new System.Text.Json.Nodes.JsonObject();
            status["PluginEnabledStatus"]??=new System.Text.Json.Nodes.JsonObject();
            status["PluginEnabledStatus"]!["promo.capture.bridge"]=true;
            File.WriteAllText(statusPath,status.ToJsonString());
        }
        var info=new ProcessStartInfo(exe){UseShellExecute=false,WorkingDirectory=runtimeDirectory};
        info.Environment["NEO_PROMO_DATA_ROOT"]=root;
        var process=Process.Start(info)??throw new InvalidOperationException("Launch returned no process");
        return process;
    }

    private static void CloseSoftware(int pid)
    {
        using var process=Process.GetProcessById(pid);
        var closeRequested=process.CloseMainWindow();
        if(process.HasExited)return;
        if(!closeRequested&&!NativeInput.Windows(pid).Any(window=>window.Title is "Warning" or "警告"))
            throw new InvalidOperationException("Process has no closeable main window");
        var clock=Stopwatch.StartNew();
        var confirmed=false;
        while(!process.HasExited&&clock.ElapsedMilliseconds<15000)
        {
            var prompt=NativeInput.Windows(pid).FirstOrDefault(window=>window.Title is "Warning" or "警告");
            if(prompt is not null)
            {
                using var automation=new UIA3Automation();
                var dialog=automation.FromHandle(new IntPtr(prompt.Handle));
                if(dialog.Name is not ("是否确认退出" or "Are you sure you want to exit?" or "終了してもよろしいですか？"))
                    throw new InvalidOperationException("Refusing to answer an unrelated modal while closing: "+dialog.Name);
                if(!confirmed)
                {
                    var buttonName=dialog.Name switch{"是否确认退出"=>"确认","終了してもよろしいですか？"=>"確認",_=>"Confirm"};
                    var button=dialog.FindAllDescendants(cf=>cf.ByName(buttonName).And(cf.ByControlType(FlaUI.Core.Definitions.ControlType.Button))).Single();
                    var bounds=button.BoundingRectangle;
                    NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),120,80,120);
                    confirmed=true;
                }
            }
            if(process.WaitForExit(100))break;
        }
        if(!process.HasExited)throw new TimeoutException("Software is still running; inspect any remaining save dialog before retrying");
    }

    private static object Inspect(AutomationElement element, int depth)
    {
        try
        {
            return new { id = element.Properties.AutomationId.ValueOrDefault, name = element.Properties.Name.ValueOrDefault, type = element.Properties.ControlType.ValueOrDefault.ToString(), hwnd = element.Properties.NativeWindowHandle.ValueOrDefault.ToInt64(), bounds = element.Properties.BoundingRectangle.ValueOrDefault, enabled = element.Properties.IsEnabled.ValueOrDefault, children = depth < 12 ? element.FindAllChildren().Select(x => Inspect(x, depth + 1)).ToArray() : [] };
        }
        catch (Exception error) { return new { error = error.Message }; }
    }

    private static void Print(object value) => Console.WriteLine(JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true,Encoder=System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }));

    private static AutomationElement Window(UIA3Automation automation,int pid)
    {
        var handle=new IntPtr(NativeInput.Windows(pid).Single(x=>UiSession.IsBackendTitle(x.Title)).Handle);
        return automation.FromHandle(handle);
    }

    private static AutomationElement WaitElement(AutomationElement root,string selector,string value)
    {
        var clock=Stopwatch.StartNew();
        while(clock.ElapsedMilliseconds<10000)
        {
            var matches=root.FindAllDescendants(cf=>selector switch { "id"=>cf.ByAutomationId(value),"name"=>cf.ByName(value),"content"=>cf.ByName(value).And(cf.ByControlType(FlaUI.Core.Definitions.ControlType.Text)),"button"=>cf.ByName(value).And(cf.ByControlType(FlaUI.Core.Definitions.ControlType.Button)),_=>throw new ArgumentException("Selector must be id, name, content or button") });
            if(matches.Length>1) throw new InvalidOperationException("Selector is ambiguous: "+value);
            if(matches.Length==1 && matches[0].IsEnabled) return matches[0];
            Thread.Sleep(100);
        }
        throw new TimeoutException("Control not found/enabled: "+value);
    }
}
