using System.Diagnostics;
using System.Text.Json;
using FlaUI.Core.Definitions;

namespace PromoCapture.Scenarios;

/// <summary>Records a real ScoreV2 half-result selection and verifies its derived scores.</summary>
internal static class ScoreScenario
{
    public static void Run(int pid,string contextRoot,string output)
    {
        var profileName=Path.GetFileName(contextRoot.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar));
        var isMrc=profileName.StartsWith("MAIN-MRC",StringComparison.OrdinalIgnoreCase);
        var language=UiSession.ReadLanguage(contextRoot);
        output=Path.GetFullPath(output);
        var baseOutput=output+"-BASE.mkv";
        var frontOutput=output+"-FRONT.mkv";
        BridgeClient.Call(contextRoot,"prepare",isMrc?"MAIN-MRC-SCORE-PRE":"MAIN-SCORE-PRE");
        using var ui=new UiSession(pid);
        if(!NativeInput.Windows(pid).Any(window=>IsBpTitle(window.Title)))BridgeClient.Call(contextRoot,"show-bp");
        ui.FormatBo3();
        if(!isMrc)ui.RequireBuiltInLayoutActive();
        var scoreHeading=language switch{"en_US"=>"Score Control","ja_JP"=>"スコア制御",_=>"比分控制"};
        if(!ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text)).Any(element=>element.Name.Trim()==scoreHeading))
            ui.NavigateSidebar(7,scoreHeading);
        var front=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>IsBpTitle(window.Title)),"BP front window",10000);
        var backendHandle=ui.Root.Properties.NativeWindowHandle.Value;
        var frontHandle=new IntPtr(front.Handle);
        using var stage=new CaptureStage(backendHandle,frontHandle);
        using var recording=new Recording(baseOutput);
        using var frontRecording=new Recording(frontOutput,"ffv1","gfxcapture",[frontHandle.ToInt64()]);
        var state=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
        try
        {
            VerifyPre(state.RootElement.GetProperty("result"),isMrc);
            var setup=new{takeId=Path.GetFileNameWithoutExtension(output),shotIds=new[]{"S38","S39","S50"},state=state.RootElement.Clone(),capture="WGC HWND backend plus alpha-preserving WGC HWND front"};
            recording.Mark("score-v2-pre-state-verified",setup);
            frontRecording.Mark("score-v2-pre-state-verified",new{teams=isMrc?"MRC vs Gr":"Wolves vs Gr",progress="Game 2 second half"});
            Thread.Sleep(1600);
            NativeInput.Activate(backendHandle);
            var backendBounds=NativeInput.WindowBounds(backendHandle);
            var resultRadios=ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.RadioButton))
                .Where(element=>string.IsNullOrWhiteSpace(element.Name)
                    &&element.BoundingRectangle.Left>backendBounds.Left+150
                    &&element.BoundingRectangle.Top>=backendBounds.Top+250
                    &&element.BoundingRectangle.Top<backendBounds.Top+600).ToArray();
            if(resultRadios.Length<5)throw new InvalidOperationException($"Expected the five ScoreV2 result controls; found {resultRadios.Length} inside {backendBounds}. Candidates: "+string.Join(";",ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.RadioButton)).Select(element=>$"{element.Name}@{element.BoundingRectangle}")));
            var firstColumn=resultRadios.Min(element=>element.BoundingRectangle.Left);
            var threeEscapes=resultRadios.Where(element=>Math.Abs(element.BoundingRectangle.Left-firstColumn)<2)
                .OrderBy(element=>element.BoundingRectangle.Top).Skip(1).First();
            ui.Click(threeEscapes);
            using(var updated=UiSession.Wait(()=>
            {
                var current=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
                if(current.RootElement.GetProperty("result").GetProperty("score").GetProperty("currentHalf").GetString()=="Escape3")return current;
                current.Dispose();return null;
            },"ScoreV2 three-escape result",5000))
            {
                VerifyFinal(updated.RootElement.GetProperty("result"),isMrc);
                recording.Mark("score-v2-result-selected",new{team=isMrc?"MRC":"Wolves",snapshot=updated.RootElement.Clone()});
                frontRecording.Mark("score-v2-result-selected",new{home="3",away="1",homeMajor="W0 D0",awayMajor="W1 D0"});
            }
            var timer=ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Button)).Single(element=>new[]{"开始","Start","開始"}.Contains(element.Name.Trim(),StringComparer.OrdinalIgnoreCase));
            ui.Click(timer);
            var clock=Stopwatch.StartNew();string? remaining=null;
            while(clock.Elapsed<TimeSpan.FromSeconds(3))
            {
                using var current=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
                remaining=current.RootElement.GetProperty("result").GetProperty("remaining").GetString();
                if(int.TryParse(remaining,out var seconds)&&seconds is >0 and <30)break;
                Thread.Sleep(100);
            }
            if(!int.TryParse(remaining,out var value)||value is <=0 or >=30)throw new InvalidOperationException("Score shot timer did not start");
            recording.Mark("score-front-animation-started",new{seconds=value});frontRecording.Mark("score-front-animation-started",new{seconds=value});
            NativeInput.Move(new Point(1160,1000),350);
            Thread.Sleep(7000);
            recording.Mark("scenario-complete");frontRecording.Mark("scenario-complete");
        }
        finally{state.Dispose();}
    }

    private static bool IsBpTitle(string title)=>title is "BP 主窗口" or "BP Main Window" or "BP メインウィンドウ" or "BPメインウィンドウ";

    private static void VerifyPre(JsonElement state,bool isMrc)
    {
        var score=state.GetProperty("score");
        Require(state.GetProperty("home").GetString()==(isMrc?"MRC":"Wolves")&&state.GetProperty("away").GetString()=="Gr","home vs Gr");
        Require(state.GetProperty("progress").GetString()=="Game2SecondHalf","Game 2 second half");
        Require(score.GetProperty("currentHalf").ValueKind==JsonValueKind.Null,"current half is not recorded yet");
        Require(score.GetProperty("homeMajor").GetString()=="W0  D0"&&score.GetProperty("awayMajor").GetString()=="W1  D0","major score 0–1");
        Require(score.GetProperty("homeCurrentMinor").GetString()=="0"&&score.GetProperty("awayCurrentMinor").GetString()=="0","current half begins at 0–0");
    }

    private static void VerifyFinal(JsonElement state,bool isMrc)
    {
        var score=state.GetProperty("score");
        Require(score.GetProperty("currentHalf").GetString()=="Escape3","result is 3 escapes");
        Require(score.GetProperty("homeCurrentMinor").GetString()=="3"&&score.GetProperty("awayCurrentMinor").GetString()=="1","minor score 3–1");
        Require(score.GetProperty("homeMajor").GetString()=="W0  D0"&&score.GetProperty("awayMajor").GetString()=="W1  D0","major score remains Wolves 0–1 Gr");
    }

    private static void Require(bool condition,string expected)
    {
        if(!condition)throw new InvalidOperationException("ScoreV2 state mismatch: "+expected);
    }
}
