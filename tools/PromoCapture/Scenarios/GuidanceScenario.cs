using System.Text.Json;
using System.Diagnostics;

namespace PromoCapture.Scenarios;

internal static class GuidanceScenario
{
    public static void Run(int pid,string output,string contextRoot)
    {
        var profileName=Path.GetFileName(contextRoot.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar));
        var isMrc=profileName.StartsWith("MAIN-MRC",StringComparison.OrdinalIgnoreCase);
        var language=UiSession.ReadLanguage(contextRoot);
        var preState=isMrc?"MAIN-MRC-PRE":"MAIN-PRE";
        output=Path.GetFullPath(output);
        var backendOutput=output+"-BASE.mkv";
        var frontOutput=output+"-FRONT.mkv";
        BridgeClient.Call(contextRoot,"prepare",preState);
        using var ui=new UiSession(pid);ui.FormatBo3();ui.RequireBuiltInLayoutActive(contextRoot);
        if(!NativeInput.Windows(pid).Any(w=>IsBpTitle(w.Title)))BridgeClient.Call(contextRoot,"show-bp");
        // Leave package management before the promo take so the community
        // example packs in the MAIN profile never appear in guidance footage.
        ui.NavigateAny("禁用求生者","Ban Survivor","サバイバーBAN");
        var front=NativeInput.Windows(pid).Single(w=>IsBpTitle(w.Title));
        var backendHandle=ui.Root.Properties.NativeWindowHandle.Value;
        var frontHandle=new IntPtr(front.Handle);
        // Keep an opaque black matte under the transparent output. The base
        // is only a timing/reference layer; the separately captured WGC front
        // retains alpha for the actual composite.
        using var stage=new CaptureStage(backendHandle,frontHandle);
        using var recording=new Recording(backendOutput,"h264_nvenc","gfxcapture",[backendHandle.ToInt64()],false);
        using var frontRecording=new Recording(frontOutput,"ffv1","gfxcapture",[frontHandle.ToInt64()]);
        var setup=new{takeId=Path.GetFileName(output),assetIds=new[]{"A10","A12","A26"},shotIds=new[]{"S09","S10"},purpose="guidance-validation",capture="WGC HWND backend plus independent alpha-preserving WGC HWND front",baseOutput=backendOutput,frontOutput};
        recording.Mark("scenario",setup);frontRecording.Mark("scenario",setup);
        // Recreate the approved state while the recorders are live so the
        // product's own NewGame InfoBar entrance animation is captured.
        BridgeClient.Call(contextRoot,"prepare",preState);
        ui.WaitForInfoBarCloseButton();
        var infoMessage=language switch{"en_US"=>"New game created","ja_JP"=>"新しい試合を作成しました",_=>"新对局已创建"};
        recording.Mark("new-game-infobar-open",new{message=infoMessage,closeButton="CloseButton"});
        frontRecording.Mark("new-game-infobar-open",new{message=infoMessage});
        // Keep the native InfoBar readable long enough to register before
        // moving to its close button and preserving the exit animation.
        Thread.Sleep(1200);
        if(!ui.CloseInfoBarIfOpen())throw new InvalidOperationException("New-game InfoBar was not closed after its dedicated shot");
        recording.Mark("new-game-infobar-closed");
        frontRecording.Mark("new-game-infobar-closed");
        using(var prepared=State())
        {
            var result=prepared.RootElement.GetProperty("result");
            if(result.GetProperty("progress").GetString()!="Game2SecondHalf")throw new InvalidOperationException("Game progress changed while the InfoBar was shown");
            recording.Mark("prepared-state-confirmed",new{progress="Game2SecondHalf"});
        }
        ui.Click(ui.Find(ui.Root,"StartGameGuidanceButton"));
        Check("BanSur",0);
        var firstBan=language switch{"en_US"=>new[]{"Seer","Antiquarian"},"ja_JP"=>new[]{"占い師","骨董商"},_=>new[]{"xianzhi","gudongshang"}};
        ui.ChooseCharacter("FirstBanSurvivorSelectorHost",0,firstBan[0],language=="zh_Hans"?"先知":firstBan[0]);
        ui.ChooseCharacter("FirstBanSurvivorSelectorHost",1,firstBan[1],language=="zh_Hans"?"古董商":firstBan[1]);
        using(var before=State())
        {
            var bans=before.RootElement.GetProperty("result").GetProperty("surBans");
            var expected=language switch{"en_US"=>new[]{"Seer","Antiquarian"},"ja_JP"=>new[]{"占い師","骨董商"},_=>new[]{"先知","古董商"}};
            if(bans[0].GetString()!=expected[0] || bans[1].GetString()!=expected[1])throw new InvalidOperationException("Survivor bans not committed");
        }
        ui.Click(ui.Find(ui.Root,"NextGuidanceStepButton"));Check("BanHun",1);
        var goatman=language switch{"en_US"=>"Goatman","ja_JP"=>"「足萎えの羊」",_=>"跛脚羊"};
        ui.ChooseCharacter("FirstBanHunterSelectorHost",0,language=="zh_Hans"?"bojiaoyang":goatman,goatman);
        using(var before=State())if(before.RootElement.GetProperty("result").GetProperty("hunBans")[0].GetString()!=goatman)throw new InvalidOperationException("Hunter ban not committed");
        recording.Mark("next-to-pick-click");
        frontRecording.Mark("next-to-pick-click");
        ui.Click(ui.Find(ui.Root,"NextGuidanceStepButton"));Check("PickSur",2);
        NativeInput.Move(new Point(1100,1000),500);Thread.Sleep(6000);
        recording.Mark("scenario-complete",BridgeClient.Call(contextRoot,"snapshot"));
        frontRecording.Mark("scenario-complete");
        JsonDocument State()=>JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
        void Check(string action,int index)
        {
            var clock=Stopwatch.StartNew();
            string? last=null;
            while(clock.Elapsed<TimeSpan.FromSeconds(5))
            {
                using var state=State();last=state.RootElement.GetRawText();var current=state.RootElement.GetProperty("result");
                if(current.GetProperty("action").GetString()==action && current.GetProperty("stepIndex").GetInt32()==index)
                {
                    recording.Mark("guidance-state",state.RootElement.Clone());
                    frontRecording.Mark("guidance-state",new{action,index});
                    return;
                }
                Thread.Sleep(100);
            }
            throw new InvalidOperationException($"Guidance did not reach {action}; latest snapshot: {last}");
        }
    }

    private static bool IsBpTitle(string title)=>title is "BP 主窗口" or "BP Main Window" or "BP メインウィンドウ" or "BPメインウィンドウ";
}
