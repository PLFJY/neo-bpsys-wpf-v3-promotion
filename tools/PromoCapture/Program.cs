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
        try
        {
            NativeInput.EnablePhysicalPixels();
            if (args.Length == 0) throw new ArgumentException("Commands: environment | launch <exe> <dataRoot> | inspect <pid> | close <pid>");
            switch (args[0])
            {
                case "environment":
                    Print(new { capture = new { width = 1920, height = 1080, fps = 60 }, screens = Screen.AllScreens.Select(x => new { x.DeviceName, x.Bounds, x.Primary }) });
                    break;
                case "launch":
                    var exe = Path.GetFullPath(args[1]);
                    var root = Path.GetFullPath(args[2]);
                    if (!File.Exists(exe)) throw new FileNotFoundException("Capture build missing", exe);
                    if (!File.Exists(Path.Combine(Path.GetDirectoryName(exe)!, "neo-bpsys-wpf.Core.dll"))) throw new InvalidOperationException("Not a software runtime directory");
                    var marker = JsonDocument.Parse(File.ReadAllText(Path.Combine(Path.GetDirectoryName(exe)!, "promo-runtime.json"))).RootElement;
                    var coreHash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(exe)!, "neo-bpsys-wpf.Core.dll"))));
                    if (!marker.GetProperty("isolatedPaths").GetBoolean() || coreHash != marker.GetProperty("coreSha256").GetString()) throw new InvalidOperationException("Capture runtime identity/hash mismatch; rebuild isolation overlay");
                    Directory.CreateDirectory(root);
                    if(File.Exists(Path.Combine(Path.GetDirectoryName(exe)!,"Plugins","promo.capture.bridge","PromoBridge.dll")))
                    {
                        var statusPath=Path.Combine(root,"AppData","PluginStatus.json");Directory.CreateDirectory(Path.GetDirectoryName(statusPath)!);
                        var status=File.Exists(statusPath)?System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(statusPath))!:new System.Text.Json.Nodes.JsonObject();
                        status["PluginEnabledStatus"]??=new System.Text.Json.Nodes.JsonObject();
                        status["PluginEnabledStatus"]!["promo.capture.bridge"]=true;
                        File.WriteAllText(statusPath,status.ToJsonString());
                    }
                    var info = new ProcessStartInfo(exe) { UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(exe)! };
                    info.Environment["NEO_PROMO_DATA_ROOT"] = root;
                    var proc = Process.Start(info) ?? throw new InvalidOperationException("Launch returned no process");
                    Print(new { proc.Id, exe, dataRoot = root });
                    break;
                case "inspect":
                    using (var automation = new UIA3Automation())
                    {
                        var pid = int.Parse(args[1]);
                        var handle = new IntPtr(NativeInput.Windows(pid).Single(x=>x.Title is "后台管理" or "Backend").Handle);
                        Print(Inspect(automation.FromHandle(handle),0));
                    }
                    break;
                case "windows": Print(NativeInput.Windows(int.Parse(args[1])));break;
                case "foreground": Print(NativeInput.Foreground());break;
                case "layout-packages": Print(LayoutCatalog.Read(args.Length>1?args[1]:"data/layout-packages.json"));break;
                case "bridge": Console.WriteLine(BridgeClient.Call(args[1],args[2],args.Length>3?args[3]:null));break;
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
                    if(args[1]=="T-TEAM")Scenarios.TeamScenario.Run(int.Parse(args[2]),Path.GetFullPath(args[3]),args[4]);
                    else if(args[1]=="T-MANUAL-BP")Scenarios.PickScenario.Run(int.Parse(args[2]),args[3]);
                    else if(args[1]=="T-GUIDANCE")Scenarios.GuidanceScenario.Run(int.Parse(args[2]),args[3],args.Length>4?args[4]:".capture/environments/MAIN");
                    else if(args[1]=="T-DESIGN")Scenarios.DesignerScenario.Run(int.Parse(args[2]),long.Parse(args[3]),args[4]);
                    else if(args[1]=="T-ANIMATION")Scenarios.AnimationScenario.Run(int.Parse(args[2]),long.Parse(args[3]),args[4]);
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
                        NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2));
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
                        NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2));
                    }
                    break;
                case "invoke-window":
                    using(var automation=new UIA3Automation())
                    {
                        var targetWindow=automation.FromHandle(new IntPtr(long.Parse(args[2])));
                        NativeInput.Activate(targetWindow.Properties.NativeWindowHandle.Value);
                        var target=WaitElement(targetWindow,args[3],args[4]);
                        if(!target.Patterns.Invoke.IsSupported)throw new NotSupportedException("Target does not expose UIA InvokePattern");
                        target.Patterns.Invoke.Pattern.Invoke();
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
                        NativeInput.Activate(hwnd);NativeInput.Place(hwnd,new Rectangle(0,0,1920,1080));
                        Thread.Sleep(500);
                        using(var recording=new Recording(args[3],true,args.Length>4?args[4]:"h264_nvenc"))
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
                    using(var rec=new Recording(args[4],true,"ffv1","gfxcapture",[long.Parse(args[2])]))
                    {
                        rec.Mark("wgc-window",new{pid=int.Parse(args[1]),hwnd=long.Parse(args[2]),durationSeconds=int.Parse(args[3])});
                        Thread.Sleep(int.Parse(args[3])*1000);
                    }
                    break;
                case "screenshot":
                    using(var automation=new UIA3Automation())
                    {
                        var w=Window(automation,int.Parse(args[1]));
                        NativeInput.Activate(w.Properties.NativeWindowHandle.Value);Thread.Sleep(250);
                        var rect=w.BoundingRectangle;
                        using var bitmap=new Bitmap(rect.Width,rect.Height);
                        using var graphics=Graphics.FromImage(bitmap);
                        graphics.CopyFromScreen(rect.Location,Point.Empty,rect.Size);
                        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(args[2]))!);
                        bitmap.Save(args[2],System.Drawing.Imaging.ImageFormat.Png);
                    }
                    break;
                case "close":
                    var closing = Process.GetProcessById(int.Parse(args[1]));
                    if (!closing.CloseMainWindow()) throw new InvalidOperationException("Process has no closeable main window");
                    if (!closing.WaitForExit(10000)) throw new TimeoutException("Software is still running; inspect any save dialog before retrying");
                    break;
                default: throw new ArgumentException("Unknown command: " + args[0]);
            }
            return 0;
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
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
        var handle=new IntPtr(NativeInput.Windows(pid).Single(x=>x.Title is "后台管理" or "Backend").Handle);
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
