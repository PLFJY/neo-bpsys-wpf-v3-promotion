using System.Text.Json;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace PromoCapture.Scenarios;

/// <summary>Records the approved MRC score state while the manager activates builtin, IGL, and ACS2SP.</summary>
internal static class MrcLayoutTrioScenario
{
    private const string Builtin="builtin";

    public static void Run(int pid,string contextRoot,string output)
    {
        var language=UiSession.ReadLanguage(contextRoot);
        BridgeClient.Call(contextRoot,"prepare","MAIN-MRC");
        using var ui=new UiSession(pid);
        ui.FormatBo3();
        ui.RequireBuiltInLayoutActive(contextRoot);
        ui.NavigateSidebar(11,language switch{"en_US"=>"Frontend Management","ja_JP"=>"フロントエンド管理",_=>"前台管理"});
        var frontTab=FindText("前台窗口","Frontend Windows","フロントウィンドウ","全てのフロントエンド画面");
        ui.Click(frontTab);
        var packageTab=FindText("布局包","Layout Packages","レイアウトパッケージ");
        ui.Click(packageTab);Thread.Sleep(400);ui.RefreshRoot();
        var manager=ui.Root.Properties.NativeWindowHandle.Value;
        if(!NativeInput.Windows(pid).Any(window=>IsBpTitle(window.Title)))BridgeClient.Call(contextRoot,"show-bp");
        var frontInfo=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>IsBpTitle(window.Title)),"MRC BP frontend",10000);
        var front=new IntPtr(frontInfo.Handle);
        using var stage=new CaptureStage(manager,front);
        var managerRecording=new Recording(output+"-MANAGER.mkv","ffv1","gfxcapture",[manager.ToInt64()]);
        var frontRecording=new Recording(output+"-FRONT.mkv","ffv1","gfxcapture",[front.ToInt64()]);
        using var snapshot=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
        var setup=new{takeId=Path.GetFileName(output),locale=language,state=snapshot.RootElement.Clone(),home="MRC",away="Gr",gameScore="3–1",majorScore="W0 D0 / W1 D0",capture="independent WGC manager and transparent frontend HWNDs"};
        try
        {
            managerRecording.Mark("scenario-start",setup);frontRecording.Mark("scenario-start",setup);
            Thread.Sleep(900);
            Activate(Builtin,"builtin");
            Activate("igal_3_bpui","IGL");
            Activate("acs2sp_ui_1.0","ACS2SP");
            NativeInput.Move(new Point(1140,680),250);Thread.Sleep(800);
            managerRecording.Mark("scenario-complete");frontRecording.Mark("scenario-complete");
        }
        finally{frontRecording.Dispose();managerRecording.Dispose();}
        RestoreBuiltin();

        void Activate(string packageId,string state)
        {
            NativeInput.Activate(manager);
            var row=UiSession.Wait(()=>ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.ListItem))
                .SingleOrDefault(item=>item.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
                    .Any(text=>text.Name.Contains(packageId,StringComparison.OrdinalIgnoreCase))),"layout package row "+packageId,10000);
            ui.Click(row);Thread.Sleep(250);
            var active=ActiveText();
            if(state=="builtin")
            {
                if(!active.Contains("(builtin)",StringComparison.OrdinalIgnoreCase))
                {
                    ui.Click(ui.Find(ui.Root,"ActivateLayoutPackageButton",ControlType.Button));Confirm();
                    _=UiSession.Wait(()=>ActiveText().Contains("(builtin)",StringComparison.OrdinalIgnoreCase)?new object():null,"builtin layout active",10000);
                }
            }
            else
            {
                ui.Click(ui.Find(ui.Root,"ActivateLayoutPackageButton",ControlType.Button));Confirm();
                _=UiSession.Wait(()=>ActiveText().Contains(packageId,StringComparison.OrdinalIgnoreCase)?new object():null,packageId+" active",10000);
            }
            var detail=new{package=packageId,layout=state,active=ActiveText(),visibleResponse=state!="builtin-restored"};
            managerRecording.Mark("layout-activated",detail);frontRecording.Mark("layout-activated",detail);
            Thread.Sleep(1300);
        }

        void RestoreBuiltin()
        {
            NativeInput.Activate(manager);
            var row=UiSession.Wait(()=>ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.ListItem))
                .SingleOrDefault(item=>item.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
                    .Any(text=>text.Name.Contains(Builtin,StringComparison.OrdinalIgnoreCase))),"builtin layout row",10000);
            ui.Click(row);
            if(!ActiveText().Contains("(builtin)",StringComparison.OrdinalIgnoreCase))
            {
                ui.Click(ui.Find(ui.Root,"ActivateLayoutPackageButton",ControlType.Button));Confirm();
                _=UiSession.Wait(()=>ActiveText().Contains("(builtin)",StringComparison.OrdinalIgnoreCase)?new object():null,"builtin restored after capture",10000);
            }
        }

        string ActiveText()=>ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
            .Single(text=>(text.Name.StartsWith("活动包",StringComparison.OrdinalIgnoreCase)
                ||text.Name.StartsWith("Active Package",StringComparison.OrdinalIgnoreCase)
                ||text.Name.StartsWith("有効なパッケージ",StringComparison.OrdinalIgnoreCase))&&text.Name.Contains(':')).Name;
        AutomationElement FindText(params string[] names)=>UiSession.Wait(()=>ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
            .Where(element=>names.Contains(element.Name.Trim(),StringComparer.OrdinalIgnoreCase)&&element.BoundingRectangle.Width>0)
            .OrderBy(element=>element.BoundingRectangle.Left).FirstOrDefault(),"manager tab "+string.Join("/",names));
        void Confirm()
        {
            var warning=UiSession.Wait(()=>NativeInput.Windows(pid).FirstOrDefault(window=>window.Title is "提示" or "Tips" or "警告" or "確認" or "お知らせ" or "ヒント"),"layout activation confirmation",5000);
            using var automation=new FlaUI.UIA3.UIA3Automation();var dialog=automation.FromHandle(new IntPtr(warning.Handle));
            var buttonName=language switch{"en_US"=>"Confirm","ja_JP"=>"確認",_=>"确认"};
            var button=UiSession.Wait(()=>dialog.FindAllDescendants(cf=>cf.ByName(buttonName).And(cf.ByControlType(ControlType.Button))).SingleOrDefault(),"confirm package activation",5000);
            var bounds=button.BoundingRectangle;NativeInput.Activate(new IntPtr(warning.Handle));
            NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),140,70,160);
            Thread.Sleep(250);
        }
    }

    private static bool IsBpTitle(string title)=>title is "BP 主窗口" or "BP Main Window" or "BP メインウィンドウ" or "BPメインウィンドウ";
}
