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
        output=Path.GetFullPath(output);
        var baseOutput=output+"-BASE.mkv";
        BridgeClient.Call(contextRoot,"prepare-talent-demo");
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

        var initial=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
        try
        {
            VerifyMatch(initial.RootElement.GetProperty("result"));
            VerifyTalentPreset(initial.RootElement.GetProperty("result"),false);
            var setup=new{takeId="T-TALENT",shotIds=new[]{"S13","S49"},match=initial.RootElement.Clone(),capture="WGC monitor with full-screen black matte; cursor-free video and sidecar pointer track"};
            recording.Mark("exact-match-state-verified",setup);
            Thread.Sleep(1600);

            ui.Navigate("天赋特质");
            Thread.Sleep(1000);
            var firstPlayerTalents=FindFirstPlayerTalentButtons(ui.Root,NativeInput.WindowBounds(backendHandle));
            recording.Mark("talent-icon-selection-started",new{player="Wolves_487",character="杂技演员",talents=new[]{"KneeJerkReflex","BorrowedTime"}});
            foreach(var button in new[]{firstPlayerTalents[1],firstPlayerTalents[2]})
            {
                var bounds=button.BoundingRectangle;
                NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),260,110,170);
                recording.Mark("talent-icon-clicked",new{position=new{x=bounds.Left+bounds.Width/2,y=bounds.Top+bounds.Height/2}});
            }

            using var final=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
            var chosen=final.RootElement.GetProperty("result").GetProperty("survivors")[0].GetProperty("talent");
            if(chosen.GetProperty("KneeJerkReflex").GetBoolean()!=true || chosen.GetProperty("BorrowedTime").GetBoolean()!=true || chosen.GetProperty("FlywheelEffect").GetBoolean() || chosen.GetProperty("TideTurner").GetBoolean())
                throw new InvalidOperationException("The two intended talent clicks did not produce the expected state");
            VerifyTalentPreset(final.RootElement.GetProperty("result"),true);
            recording.Mark("talent-state-verified",final.RootElement.Clone());
            NativeInput.Move(new Point(1150,1000),350);
            Thread.Sleep(4500);
            recording.Mark("scenario-complete");
        }
        finally{initial.Dispose();}

    }

    private static AutomationElement[] FindFirstPlayerTalentButtons(AutomationElement root,Rectangle windowBounds)
    {
        var matches=root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Button))
            .Where(button=>button.BoundingRectangle.Left>=windowBounds.Left+200 && button.BoundingRectangle.Right<=windowBounds.Left+390
                && button.BoundingRectangle.Top>=windowBounds.Top+350 && button.BoundingRectangle.Bottom<=windowBounds.Top+550)
            .OrderBy(button=>button.BoundingRectangle.Top).ThenBy(button=>button.BoundingRectangle.Left).ToArray();
        if(matches.Length!=4)throw new InvalidOperationException("Expected four first-player talent toggles in the survivor talent card; found "+matches.Length+": "+string.Join(" | ",matches.Select(button=>button.Name+" @ "+button.BoundingRectangle)));
        return matches;
    }

    private static void VerifyMatch(JsonElement state)
    {
        if(state.GetProperty("home").GetString()!="Wolves" || state.GetProperty("away").GetString()!="Gr" || state.GetProperty("progress").GetString()!="Game2SecondHalf")
            throw new InvalidOperationException("Talent demonstration is not on the approved Wolves–Gr Game 2 second half");
        if(state.GetProperty("hunter").GetProperty("character").GetString()!="歌剧演员")
            throw new InvalidOperationException("Talent demonstration has the wrong hunter character");
        var score=state.GetProperty("score");
        if(score.GetProperty("homeCurrentMinor").GetString()!="3" || score.GetProperty("awayCurrentMinor").GetString()!="1")
            throw new InvalidOperationException("Talent demonstration score is not Wolves 3–1 Gr");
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
