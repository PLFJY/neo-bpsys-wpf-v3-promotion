using System.Diagnostics;
using System.Text.Json;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace PromoCapture.Scenarios;

/// <summary>Prepares the demo talent state and physically clicks the in-game-style left/right icons.</summary>
internal static class TalentScenario
{
    public static void Run(int pid,string contextRoot,string output)
    {
        var profileName=Path.GetFileName(contextRoot.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar));
        var isMrc=profileName.StartsWith("MAIN-MRC",StringComparison.OrdinalIgnoreCase);
        output=Path.GetFullPath(output);
        var baseOutput=output+"-BASE.mkv";
        BridgeClient.Call(contextRoot,"prepare-talent-demo",isMrc?"MAIN-MRC-SCORE-PRE":null);
        using var ui=new UiSession(pid);
        if(!NativeInput.Windows(pid).Any(window=>window.Title is "BP 主窗口" or "BP Main Window" or "BP メインウィンドウ" or "カットシーンウィンドウ"))BridgeClient.Call(contextRoot,"show-bp");
        ui.FormatBo3();
        if(!isMrc)ui.RequireBuiltInLayoutActive();
        if(isMrc)BridgeClient.Call(contextRoot,"show-cutscene");
        var front=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>isMrc
            ?window.Title is "过场窗口" or "CutScene Window" or "Cut Scene Window" or "カットシーンウィンドウ"
            :window.Title=="BP 主窗口"),isMrc?"CutScene front window":"BP front window",10000);
        var backendHandle=ui.Root.Properties.NativeWindowHandle.Value;
        var frontHandle=new IntPtr(front.Handle);
        using var stage=new CaptureStage(backendHandle,frontHandle);
        NativeInput.Activate(backendHandle);
        using var recording=isMrc?new Recording(baseOutput,"ffv1","gfxcapture",[backendHandle.ToInt64()]):new Recording(baseOutput);
        using var frontRecording=new Recording(output+"-FRONT.mkv","ffv1","gfxcapture",[frontHandle.ToInt64()]);

        var initial=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
        try
        {
            VerifyMatch(initial.RootElement.GetProperty("result"),isMrc);
            VerifyTalentPreset(initial.RootElement.GetProperty("result"),false);
            var setup=new{takeId=Path.GetFileNameWithoutExtension(output),shotIds=new[]{"S13","S49"},match=initial.RootElement.Clone(),capture="WGC HWND; cursor-free video and sidecar pointer track"};
            recording.Mark("exact-match-state-verified",setup);
            frontRecording.Mark("exact-match-state-verified",new{state=initial.RootElement.GetProperty("result").Clone(),window=front.Title});
            Thread.Sleep(1600);

            ui.NavigateAny("天赋特质","Talent & Trait","人格と特質");
            Thread.Sleep(1000);
            var firstPlayerTalents=FindFirstPlayerTalentButtons(ui.Root,NativeInput.WindowBounds(backendHandle));
            recording.Mark("talent-icon-selection-started",new{player=isMrc?"MRC_XiaoD":"Wolves_487",character=isMrc?"机械师":"杂技演员",talents=new[]{"KneeJerkReflex","BorrowedTime"}});
            frontRecording.Mark("talent-icon-selection-started",new{player=isMrc?"MRC_XiaoD":"Wolves_487"});
            foreach(var button in new[]{firstPlayerTalents[1],firstPlayerTalents[2]})
            {
                var bounds=button.BoundingRectangle;
                NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),260,110,170);
                recording.Mark("talent-icon-clicked",new{position=new{x=bounds.Left+bounds.Width/2,y=bounds.Top+bounds.Height/2}});
                frontRecording.Mark("talent-icon-clicked");
            }

            using var final=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
            var chosen=final.RootElement.GetProperty("result").GetProperty("survivors")[0].GetProperty("talent");
            if(chosen.GetProperty("KneeJerkReflex").GetBoolean()!=true || chosen.GetProperty("BorrowedTime").GetBoolean()!=true || chosen.GetProperty("FlywheelEffect").GetBoolean() || chosen.GetProperty("TideTurner").GetBoolean())
                throw new InvalidOperationException("The two intended talent clicks did not produce the expected state");
            VerifyTalentPreset(final.RootElement.GetProperty("result"),true);
            recording.Mark("talent-state-verified",final.RootElement.Clone());
            frontRecording.Mark("talent-state-verified");
            NativeInput.Move(new Point(1150,1000),350);
            Thread.Sleep(4500);
            recording.Mark("scenario-complete");
            frontRecording.Mark("scenario-complete");
        }
        finally{initial.Dispose();}

    }

    private static AutomationElement[] FindFirstPlayerTalentButtons(AutomationElement root,Rectangle windowBounds)
    {
        var matches=root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Button))
            .Where(button=>button.BoundingRectangle.Left>=windowBounds.Left+200 && button.BoundingRectangle.Right<=windowBounds.Left+390
                && button.BoundingRectangle.Top>=windowBounds.Top+300 && button.BoundingRectangle.Bottom<=windowBounds.Top+550)
            .OrderBy(button=>button.BoundingRectangle.Top).ThenBy(button=>button.BoundingRectangle.Left).ToArray();
        if(matches.Length!=4)throw new InvalidOperationException("Expected four first-player talent toggles in the survivor talent card; found "+matches.Length+": "+string.Join(" | ",matches.Select(button=>button.Name+" @ "+button.BoundingRectangle)));
        return matches;
    }

    private static void VerifyMatch(JsonElement state,bool isMrc)
    {
        if(state.GetProperty("home").GetString() is not ("Wolves" or "MRC") || state.GetProperty("away").GetString()!="Gr" || state.GetProperty("progress").GetString()!="Game2SecondHalf")
            throw new InvalidOperationException("Talent demonstration is not on the approved MAIN Game 2 second half");
        if(!(new[]{"歌剧演员","Opera Singer","オペラ歌手"}).Contains(state.GetProperty("hunter").GetProperty("character").GetString()))
            throw new InvalidOperationException("Talent demonstration has the wrong hunter character");
        var score=state.GetProperty("score");
        var expectedHome=isMrc?"0":"3";var expectedAway=isMrc?"0":"1";
        if(score.GetProperty("homeCurrentMinor").GetString()!=expectedHome || score.GetProperty("awayCurrentMinor").GetString()!=expectedAway)
            throw new InvalidOperationException("Talent demonstration score does not match its independent prepared state");
    }

    private static void VerifyTalentPreset(JsonElement state,bool final)
    {
        var players=state.GetProperty("survivors");
        var values=new[]{
            new[]{false,false,false,false},
            new[]{false,false,true,true},
            new[]{false,false,true,true},
            new[]{false,true,true,false}
        };
        var props=new[]{"FlywheelEffect","KneeJerkReflex","BorrowedTime","TideTurner"};
        for(var i=0;i<4;i++)for(var j=0;j<4;j++)
        {
            var expected=values[i][j];
            if(i==0 && final && j==1)expected=true;
            if(i==0 && final && j==2)expected=true;
            if(players[i].GetProperty("talent").GetProperty(props[j]).GetBoolean()!=expected)
                throw new InvalidOperationException($"Talent preset mismatch for survivor {i}: {props[j]}");
        }
        var hunter=state.GetProperty("hunter").GetProperty("talent");
        if(!hunter.GetProperty("Detention").GetBoolean() || !hunter.GetProperty("TrumpCard").GetBoolean())
            throw new InvalidOperationException("Hunter talent preset is incomplete");
    }
}
