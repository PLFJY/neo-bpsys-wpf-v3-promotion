using System.Text.Json;

namespace PromoCapture.Scenarios;

internal static class GuidanceScenario
{
    public static void Run(int pid,string output,string contextRoot)
    {
        BridgeClient.Call(contextRoot,"prepare","MAIN-PRE");
        using var ui=new UiSession(pid);ui.FormatBo3();
        if(!NativeInput.Windows(pid).Any(w=>w.Title=="BP 主窗口"))ui.OpenFront("BP 主窗口");
        var front=NativeInput.Windows(pid).Single(w=>w.Title=="BP 主窗口");
        using var stage=new CaptureStage(ui.Root.Properties.NativeWindowHandle.Value,new IntPtr(front.Handle));
        using var recording=new Recording(output);
        recording.Mark("scenario",new{takeId="T-MANUAL-BP",assetIds=new[]{"A10","A12","A26"},shotIds=new[]{"S09","S10"},purpose="guidance-validation"});
        Thread.Sleep(3000);
        ui.Click(ui.Find(ui.Root,"StartGameGuidanceButton"));
        Check("BanSur",0);
        ui.ChooseCharacter("FirstBanSurvivorSelectorHost",0,"xianzhi","先知");
        ui.ChooseCharacter("FirstBanSurvivorSelectorHost",1,"gudongshang","古董商");
        using(var before=State())
        {
            var bans=before.RootElement.GetProperty("result").GetProperty("surBans");
            if(bans[0].GetString()!="先知" || bans[1].GetString()!="古董商")throw new InvalidOperationException("Survivor bans not committed");
        }
        ui.Click(ui.Find(ui.Root,"NextGuidanceStepButton"));Check("BanHun",1);
        ui.ChooseCharacter("FirstBanHunterSelectorHost",0,"bojiaoyang","跛脚羊");
        using(var before=State())if(before.RootElement.GetProperty("result").GetProperty("hunBans")[0].GetString()!="跛脚羊")throw new InvalidOperationException("Hunter ban not committed");
        recording.Mark("next-to-pick-click");
        ui.Click(ui.Find(ui.Root,"NextGuidanceStepButton"));Check("PickSur",2);
        NativeInput.Move(new Point(1100,1000),500);Thread.Sleep(6000);
        recording.Mark("scenario-complete",BridgeClient.Call(contextRoot,"snapshot"));
        JsonDocument State()=>JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
        void Check(string action,int index)
        {
            using var state=State();var current=state.RootElement.GetProperty("result");
            if(current.GetProperty("action").GetString()!=action || current.GetProperty("stepIndex").GetInt32()!=index)throw new InvalidOperationException("Guidance did not reach "+action);
            recording.Mark("guidance-state",state.RootElement.Clone());
        }
    }
}
