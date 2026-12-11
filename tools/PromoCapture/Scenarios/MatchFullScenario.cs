using System.Text.Json;
using System.Diagnostics;
using FlaUI.Core.Definitions;

namespace PromoCapture.Scenarios;

/// <summary>Prepares and records the isolated Wolves–Gr or MRC–Gr match state for the promo.</summary>
internal static class MatchFullScenario
{
    public static void Run(int pid,string contextRoot,string output)
    {
        var profileName=Path.GetFileName(contextRoot.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar));
        var isMrc=profileName.StartsWith("MAIN-MRC",StringComparison.OrdinalIgnoreCase);
        output=Path.GetFullPath(output);
        var baseOutput=output+"-BASE.mkv";
        var frontOutput=output+"-FRONT.mkv";
        BridgeClient.Call(contextRoot,"prepare",isMrc?"MAIN-MRC":"MAIN-FULL");

        using var ui=new UiSession(pid);
        if(!NativeInput.Windows(pid).Any(window=>window.Title is "BP 主窗口" or "BP Main Window" or "BP メインウィンドウ" or "BPメインウィンドウ"))BridgeClient.Call(contextRoot,"show-bp");
        ui.FormatBo3();
        if(!isMrc)ui.RequireBuiltInLayoutActive();
        var front=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.Title is "BP 主窗口" or "BP Main Window" or "BP メインウィンドウ" or "BPメインウィンドウ"),"BP front window",10000);
        var backendHandle=ui.Root.Properties.NativeWindowHandle.Value;
        var frontHandle=new IntPtr(front.Handle);
        using var stage=new CaptureStage(backendHandle,frontHandle);
        NativeInput.Activate(backendHandle);

        using var recording=new Recording(baseOutput);
        using var frontRecording=new Recording(frontOutput,"ffv1","gfxcapture",[frontHandle.ToInt64()]);
        var initial=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
        try
        {
            Validate(initial.RootElement.GetProperty("result"),isMrc);
            var setup=new{takeId=Path.GetFileNameWithoutExtension(output),shotIds=new[]{"S14","S15","S24"},state=initial.RootElement.Clone(),baseCapture="WGC HWND with native size",frontCapture="native-size WGC HWND with alpha"};
            recording.Mark("match-state-verified",setup);
            frontRecording.Mark("match-state-verified",setup);
            Thread.Sleep(1800);

            var timerStart=ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Button))
                .Where(element=>element.Name.Trim() is "开始" or "Start" or "開始")
                .OrderBy(element=>element.BoundingRectangle.Top).First();
            ui.Click(timerStart);
            var running=Stopwatch.StartNew();
            string? remaining=null;
            while(running.Elapsed<TimeSpan.FromSeconds(3))
            {
                using var snapshot=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
                remaining=snapshot.RootElement.GetProperty("result").GetProperty("remaining").GetString();
                if(int.TryParse(remaining,out var seconds) && seconds is >0 and <30)break;
                Thread.Sleep(100);
            }
            if(!int.TryParse(remaining,out var currentSeconds) || currentSeconds is <=0 or >=30)
                throw new InvalidOperationException("The visible game timer did not start; current value="+remaining);
            recording.Mark("countdown-started",new{seconds=currentSeconds});
            frontRecording.Mark("countdown-started",new{seconds=currentSeconds});
            NativeInput.Move(new Point(1160,1000),350);
            Thread.Sleep(8000);
            recording.Mark("scenario-complete");
            frontRecording.Mark("scenario-complete");
        }
        finally{initial.Dispose();}
    }

    private static void Validate(JsonElement state,bool isMrc)
    {
        Require(state.GetProperty("progress").GetString()=="Game2SecondHalf","progress=Game2SecondHalf");
        Require(state.GetProperty("home").GetString()==(isMrc?"MRC":"Wolves") && state.GetProperty("away").GetString()=="Gr","teams MAIN vs Gr");
        var survivors=state.GetProperty("survivors");
        var members=isMrc?new[]{"MRC_XiaoD","MRC_HuaC","MRC_Nanako","MRC_XiaoX"}:new[]{"Wolves_487","Wolves_Jelly","Wolves_XMX","Wolves_DKing"};
        var characterNames=isMrc
            ?new[]{new[]{"机械师","Mechanic","機械技師"},new[]{"空军","Coordinator","空軍"},new[]{"大副","First Officer","一等航海士"},new[]{"气象学家","Meteorologist","気象学者"}}
            :new[]{new[]{"杂技演员"},new[]{"空军"},new[]{"大副"},new[]{"气象学家"}};
        for(var i=0;i<members.Length;i++)
            Require(survivors[i].GetProperty("member").GetString()==members[i] && characterNames[i].Contains(survivors[i].GetProperty("character").GetString()),$"Survivor slot {i}={members[i]} / localized role");
        Require((isMrc?new[]{"歌剧演员","Opera Singer","オペラ歌手"}:new[]{"歌剧演员"}).Contains(state.GetProperty("hunter").GetProperty("character").GetString()),"hunter=Opera Singer");
        if(isMrc)
        {
            Require(First(state,"surBans").Count()==4 && First(state,"hunBans").Count()==1 && First(state,"surGlobalBans").Count()==4 && First(state,"hunGlobalBans").Count()==1,"localized current/global ban counts");
        }
        else
        {
            Require(First(state,"surBans").SequenceEqual(new[]{"先知","古董商","幸运儿","病患"}),"current survivor bans");
            Require(First(state,"hunBans").SequenceEqual(new[]{"跛脚羊"}),"current hunter ban");
            Require(First(state,"surGlobalBans").SequenceEqual(new[]{"咒术师","教授","逃脱大师","魔术师"}),"global survivor bans");
            Require(First(state,"hunGlobalBans").SequenceEqual(new[]{"喧嚣"}),"global hunter ban");
        }
        Require(state.GetProperty("map").GetString()=="MoonlitRiverPark","map=MoonlitRiverPark");
        var score=state.GetProperty("score");
        Require(score.GetProperty("homeMajor").GetString()=="W0  D0" && score.GetProperty("awayMajor").GetString()=="W1  D0","major score Wolves W0 D0 / Gr W1 D0");
        Require(score.GetProperty("homeCurrentMinor").GetString()=="3" && score.GetProperty("awayCurrentMinor").GetString()=="1","current minor score Wolves 3 / Gr 1");
    }

    private static IEnumerable<string> First(JsonElement state,string property)=>state.GetProperty(property).EnumerateArray().TakeWhile(value=>value.ValueKind!=JsonValueKind.Null && value.GetString() is {Length:>0}).Select(value=>value.GetString()!);
    private static void Require(bool condition,string expected)
    {
        if(!condition)throw new InvalidOperationException("Prepared match did not match the approved data: "+expected);
    }
}
