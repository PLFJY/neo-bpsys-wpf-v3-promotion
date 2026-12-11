using System.Text.Json;

namespace PromoCapture.Scenarios;

/// <summary>Captures the genuine Classic Backend Shell over the approved MRC/Gr state.</summary>
internal static class MrcClassicScenario
{
    public static void Run(int pid,string contextRoot,string output)
    {
        var language=UiSession.ReadLanguage(contextRoot);
        BridgeClient.Call(contextRoot,"prepare","MAIN-MRC");
        var shell=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.Title is "Classic Backend Shell" or "经典导播台" or "クラシック導播台"),"Classic Backend Shell",10000);
        var hwnd=new IntPtr(shell.Handle);
        NativeInput.Activate(hwnd);
        using var recording=new Recording(output,"ffv1","gfxcapture",[hwnd.ToInt64()]);
        using var state=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
        var result=state.RootElement.GetProperty("result");
        if(result.GetProperty("home").GetString()!="MRC"||result.GetProperty("away").GetString()!="Gr")
            throw new InvalidOperationException("Classic-shell capture is not showing the approved MRC vs Gr state");
        recording.Mark("classic-mrc-state-verified",new{takeId=Path.GetFileNameWithoutExtension(output),locale=language,home="MRC",away="Gr",progress=result.GetProperty("progress").GetString(),score=result.GetProperty("score").Clone(),window=shell.Title,capture="native classic HWND WGC"});
        Thread.Sleep(6500);
        recording.Mark("scenario-complete");
    }
}
