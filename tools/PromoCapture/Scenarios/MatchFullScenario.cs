using System.Text.Json;
using System.Diagnostics;
using FlaUI.Core.Definitions;

namespace PromoCapture.Scenarios;

/// <summary>Prepares and records the exact Wolves–Gr match state approved for the promo.</summary>
internal static class MatchFullScenario
{
    public static void Run(int pid,string contextRoot,string output)
    {
        output=Path.GetFullPath(output);
        var baseOutput=output+"-BASE.mkv";
        var frontOutput=output+"-FRONT.mkv";
        BridgeClient.Call(contextRoot,"prepare","MAIN-FULL");

        using var ui=new UiSession(pid);
        if(!NativeInput.Windows(pid).Any(window=>window.Title=="BP 主窗口"))BridgeClient.Call(contextRoot,"show-bp");
        ui.FormatBo3();
        ui.RequireBuiltInLayoutActive();
        var front=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.Title=="BP 主窗口"),"BP front window",10000);
        var backendHandle=ui.Root.Properties.NativeWindowHandle.Value;
        var frontHandle=new IntPtr(front.Handle);
        using var stage=new CaptureStage(backendHandle,frontHandle);
        NativeInput.Activate(backendHandle);

        using var recording=new Recording(baseOutput);
        using var frontRecording=new Recording(frontOutput,"ffv1","gfxcapture",[frontHandle.ToInt64()]);
        var initial=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
        try
        {
            Validate(initial.RootElement.GetProperty("result"));
            var setup=new{takeId=Path.GetFileNameWithoutExtension(output),shotIds=new[]{"S14","S15","S24"},state=initial.RootElement.Clone(),baseCapture="WGC HWND with native size",frontCapture="native-size WGC HWND with alpha"};
            recording.Mark("match-state-verified",setup);
            frontRecording.Mark("match-state-verified",setup);
            Thread.Sleep(1800);

            var timerStart=ui.Root.FindAllDescendants(cf=>cf.ByName("开始").And(cf.ByControlType(ControlType.Button)))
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

    private static void Validate(JsonElement state)
    {
        Require(state.GetProperty("progress").GetString()=="Game2SecondHalf","progress=Game2SecondHalf");
        Require(state.GetProperty("home").GetString()=="Wolves" && state.GetProperty("away").GetString()=="Gr","teams Wolves vs Gr");
        var survivors=state.GetProperty("survivors");
        var members=new[]{"Wolves_487","Wolves_Jelly","Wolves_XMX","Wolves_DKing"};
        var characters=new[]{"杂技演员","空军","大副","气象学家"};
        for(var i=0;i<members.Length;i++)
            Require(survivors[i].GetProperty("member").GetString()==members[i] && survivors[i].GetProperty("character").GetString()==characters[i],$"Survivor slot {i}={members[i]} / {characters[i]}");
        Require(state.GetProperty("hunter").GetProperty("character").GetString()=="歌剧演员","hunter=歌剧演员");
        Require(First(state,"surBans").SequenceEqual(new[]{"先知","古董商","幸运儿","病患"}),"current survivor bans");
        Require(First(state,"hunBans").SequenceEqual(new[]{"跛脚羊"}),"current hunter ban");
        Require(First(state,"surGlobalBans").SequenceEqual(new[]{"咒术师","教授","逃脱大师","魔术师"}),"global survivor bans");
        Require(First(state,"hunGlobalBans").SequenceEqual(new[]{"喧嚣"}),"global hunter ban");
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
