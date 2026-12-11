using System.Diagnostics;
using System.Text.Json;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace PromoCapture.Scenarios;

/// <summary>Records real current-ban and pinyin role selection UI for the approved lineup.</summary>
internal static class RosterBpScenario
{
    private static readonly (string Pinyin,string Character)[] SurvivorBans=
    [
        ("xianzhi","先知"),("gudongshang","古董商"),("xingyuner","幸运儿"),("binghuan","病患")
    ];

    private static readonly (string Pinyin,string Character)[] WolvesSurvivorPicks=
    [
        ("zajiyanyuan","杂技演员"),("kongjun","空军"),("dafu","大副"),("qixiangxuejia","气象学家")
    ];

    public static void Run(int pid,string contextRoot,string output)
    {
        var profileName=Path.GetFileName(contextRoot.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar));
        var isMrc=profileName.StartsWith("MAIN-MRC",StringComparison.OrdinalIgnoreCase);
        var survivorPicks=isMrc
            ?new[]{("jxs","机械师"),("kj","空军"),("dafu","大副"),("qixiangxuejia","气象学家")}
            :WolvesSurvivorPicks;
        output=Path.GetFullPath(output);
        var baseOutput=output+"-BACKEND.mkv";
        var frontOutput=output+"-FRONT.mkv";
        BridgeClient.Call(contextRoot,"prepare",isMrc?"MAIN-MRC-PRE":"MAIN-PRE");
        using var ui=new UiSession(pid);
        if(!NativeInput.Windows(pid).Any(window=>window.Title=="BP 主窗口"))BridgeClient.Call(contextRoot,"show-bp");
        ui.FormatBo3();
        ui.RequireBuiltInLayoutActive();
        var front=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.Title=="BP 主窗口"),"BP front window",10000);
        var backendHandle=ui.Root.Properties.NativeWindowHandle.Value;
        var frontHandle=new IntPtr(front.Handle);
        using var stage=new CaptureStage(backendHandle,frontHandle);
        using var recording=new Recording(baseOutput,"ffv1","gfxcapture",[backendHandle.ToInt64()]);
        using var frontRecording=new Recording(frontOutput,"ffv1","gfxcapture",[frontHandle.ToInt64()]);
        var initial=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
        try
        {
            VerifyInitial(initial.RootElement.GetProperty("result"),isMrc);
            var setup=new{takeId=Path.GetFileNameWithoutExtension(output),shotIds=new[]{"S09","S10","S11","S12","S14","S16"},state=initial.RootElement.Clone(),capture="WGC HWND backend plus alpha-preserving WGC HWND front"};
            recording.Mark("main-pre-state-verified",setup);frontRecording.Mark("main-pre-state-verified",new{home="Wolves",away="Gr",map="MoonlitRiverPark"});
            Thread.Sleep(1800);

            NavigatePage("禁用求生者");
            for(var i=0;i<SurvivorBans.Length;i++)
            {
                ui.ChooseCharacter("FirstBanSurvivorSelectorHost",i,SurvivorBans[i].Pinyin,SurvivorBans[i].Character);
                recording.Mark("survivor-ban-committed",new{slot=i,character=SurvivorBans[i].Character});
                frontRecording.Mark("survivor-ban-committed",new{slot=i,character=SurvivorBans[i].Character});
            }
            NavigatePage("禁用监管者");
            ui.ChooseCharacter("FirstBanHunterSelectorHost",0,"bojiaoyang","跛脚羊");
            using(var bans=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot")))
            {
                VerifyBans(bans.RootElement.GetProperty("result"));
                recording.Mark("all-current-bans-verified",bans.RootElement.Clone());frontRecording.Mark("all-current-bans-verified");
            }

            NavigatePage("选择角色");
            for(var index=0;index<survivorPicks.Length;index++)
            {
                var (pinyin,character)=survivorPicks[index];
                ui.ChooseCharacter("FirstSurvivorPickSelectorHost",index,pinyin,character);
                recording.Mark("survivor-pick-committed",new{pinyin,character});
                frontRecording.Mark("survivor-pick-committed",new{character});
            }
            var hunterHeading=ui.Root.FindAllDescendants(cf=>cf.ByName("选择监管者").And(cf.ByControlType(ControlType.Text))).Single();
            var hunterHeadingBounds=hunterHeading.BoundingRectangle;
            var hunterCombo=ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.ComboBox))
                .Where(combo=>Math.Abs(combo.BoundingRectangle.Left-hunterHeadingBounds.Left)<20&&combo.BoundingRectangle.Top>=hunterHeadingBounds.Bottom&&combo.BoundingRectangle.Top<hunterHeadingBounds.Bottom+120)
                .Single();
            ui.ChooseCharacter(hunterCombo,"gejuyanyuan","歌剧演员");
            using(var selected=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot")))
            {
                VerifyFinal(selected.RootElement.GetProperty("result"),isMrc,survivorPicks);
                recording.Mark("approved-lineup-verified",selected.RootElement.Clone());frontRecording.Mark("approved-lineup-verified");
            }

            var timer=ui.Root.FindAllDescendants(cf=>cf.ByName("开始").And(cf.ByControlType(FlaUI.Core.Definitions.ControlType.Button))).Single();
            ui.Click(timer);
            var clock=Stopwatch.StartNew();string? remaining=null;
            while(clock.Elapsed<TimeSpan.FromSeconds(3))
            {
                using var current=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
                remaining=current.RootElement.GetProperty("result").GetProperty("remaining").GetString();
                if(int.TryParse(remaining,out var seconds)&&seconds is >0 and <30)break;
                Thread.Sleep(100);
            }
            if(!int.TryParse(remaining,out var value)||value is <=0 or >=30)throw new InvalidOperationException("Approved lineup shot timer did not start");
            recording.Mark("front-countdown-started",new{seconds=value});frontRecording.Mark("front-countdown-started",new{seconds=value});
            NativeInput.Move(new Point(1160,1000),350);Thread.Sleep(7000);
            recording.Mark("scenario-complete");frontRecording.Mark("scenario-complete");

            void NavigatePage(string text)
            {
                NativeInput.Activate(backendHandle);
                var navViewport=ui.Find(ui.Root,"MenuItemsScrollViewer").BoundingRectangle;
                var item=ui.Root.FindAllDescendants(cf=>cf.ByName(text).And(cf.ByControlType(FlaUI.Core.Definitions.ControlType.Text)))
                    .Single(element=>
                    {
                        var bounds=element.BoundingRectangle;
                        var center=new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2);
                        return center.X>=navViewport.Left&&center.X<navViewport.Right&&center.Y>=navViewport.Top&&center.Y<navViewport.Bottom;
                    });
                ui.Click(item);
            }
        }
        finally{initial.Dispose();}
    }

    private static void VerifyInitial(JsonElement state,bool isMrc)
    {
        Require(state.GetProperty("home").GetString()==(isMrc?"MRC":"Wolves")&&state.GetProperty("away").GetString()=="Gr","home team vs Gr");
        Require(state.GetProperty("progress").GetString()=="Game2SecondHalf","Game 2 second half");
        Require(state.GetProperty("map").GetString()=="MoonlitRiverPark","Moonlit River Park");
    }

    private static void VerifyBans(JsonElement state)
    {
        Require(First(state,"surBans").SequenceEqual(new[]{"先知","古董商","幸运儿","病患"}),"all four current survivor bans");
        Require(First(state,"hunBans").SequenceEqual(new[]{"跛脚羊"}),"current hunter ban");
        Require(First(state,"surGlobalBans").SequenceEqual(new[]{"咒术师","教授","逃脱大师","魔术师"}),"four global survivor bans");
        Require(First(state,"hunGlobalBans").SequenceEqual(new[]{"喧嚣"}),"global hunter ban");
    }

    private static void VerifyFinal(JsonElement state,bool isMrc,(string Pinyin,string Character)[] survivorPicks)
    {
        VerifyBans(state);
        var players=state.GetProperty("survivors");
        var members=isMrc?new[]{"MRC_XiaoD","MRC_HuaC","MRC_Nanako","MRC_XiaoX"}:new[]{"Wolves_487","Wolves_Jelly","Wolves_XMX","Wolves_DKing"};
        for(var i=0;i<survivorPicks.Length;i++)
            Require(players[i].GetProperty("member").GetString()==members[i]&&players[i].GetProperty("character").GetString()==survivorPicks[i].Character,$"survivor slot {i} committed to {survivorPicks[i].Character}");
        Require(state.GetProperty("hunter").GetProperty("character").GetString()=="歌剧演员","hunter committed to 歌剧演员");
    }

    private static IEnumerable<string> First(JsonElement state,string property)=>state.GetProperty(property).EnumerateArray().TakeWhile(value=>value.ValueKind!=JsonValueKind.Null&&value.GetString() is {Length:>0}).Select(value=>value.GetString()!);
    private static void Require(bool condition,string expected)
    {
        if(!condition)throw new InvalidOperationException("Roster BP state mismatch: "+expected);
    }
}
