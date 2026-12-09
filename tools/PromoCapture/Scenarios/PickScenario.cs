namespace PromoCapture.Scenarios;

/// <summary>Records an actual UI selection beside the actual BP output.</summary>
internal static class PickScenario
{
    public static void Run(int pid,string output)
    {
        using var ui=new UiSession(pid);
        ui.FormatBo3();
        var front=NativeInput.Windows(pid).Single(x=>x.Title=="BP 主窗口");
        using var stage=new CaptureStage(ui.Root.Properties.NativeWindowHandle.Value,new IntPtr(front.Handle));
        ui.Navigate("选择角色");
        using var record=new Recording(output);
        record.Mark("scenario",new {takeId=Path.GetFileNameWithoutExtension(output),assetIds=new[]{"A10","A12"},shotIds=new[]{"S11","S12"},purpose="validation",layout="native-size backend and BP output on separate WGC HWND tracks"});
        Thread.Sleep(3000);
        record.Mark("pinyin-start");
        ui.PickSurvivor(0,"zajiyanyuan","杂技演员");
        var state=BridgeClient.Call(".capture/environments/MAIN","snapshot");
        using var snapshot=System.Text.Json.JsonDocument.Parse(state);
        if(snapshot.RootElement.GetProperty("result").GetProperty("survivors")[0].GetProperty("character").GetString()!="杂技演员")throw new InvalidOperationException("Selection did not commit");
        record.Mark("selection-tab-confirmed",new {slot=0,character="杂技演员",proof=state});
        NativeInput.Move(new Point(1100,1000),500);
        Thread.Sleep(5000);
        record.Mark("scenario-complete");
    }
}
