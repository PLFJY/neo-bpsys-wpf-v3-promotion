using System.Diagnostics;
using System.Text.Json;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace PromoCapture.Scenarios;

/// <summary>Records real map selection and map ban operations.</summary>
internal static class MapBpScenario
{
    public static void Run(int pid,string contextRoot,string output)
    {
        var profileName=Path.GetFileName(contextRoot.TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar));
        var isMrc=profileName.StartsWith("MAIN-MRC",StringComparison.OrdinalIgnoreCase);
        var language=UiSession.ReadLanguage(contextRoot);
        output=Path.GetFullPath(output);
        BridgeClient.Call(contextRoot,"prepare-map-demo",isMrc?"MRC":null);
        BridgeClient.Call(contextRoot,"show-mapv2");
        using var ui=new UiSession(pid);
        ui.FormatBo3();
        ui.RequireBuiltInLayoutActive(contextRoot);
        var backendHandle=ui.Root.Properties.NativeWindowHandle.Value;
        ui.NavigateSidebar(2,language switch{"en_US"=>"Map BP","ja_JP"=>"マップBP",_=>"地图禁选"});
        _=UiSession.Wait(()=>ui.Root.FindAllDescendants(cf=>cf.ByAutomationId("PickMapCombobox")).SingleOrDefault(),"Map BP page controls",5000);
        var front=UiSession.Wait(()=>NativeInput.Windows(pid).Where(window=>window.Handle!=ui.Root.Properties.NativeWindowHandle.Value.ToInt64())
            .SingleOrDefault(window=>window.Title.Contains("MapV2",StringComparison.OrdinalIgnoreCase)
                ||window.Title.Contains("Map BP",StringComparison.OrdinalIgnoreCase)
                ||window.Title.Contains("地图",StringComparison.OrdinalIgnoreCase)
                ||window.Title.Contains("マップ",StringComparison.OrdinalIgnoreCase)),"MapV2 front window",10000);
        var frontHandle=new IntPtr(front.Handle);
        // MapV2Window's shipped canvas is 1905x255 with a 1270x170 window;
        // preserve that ultra-wide ratio instead of forcing the generic 16:9 BP bounds.
        using var stage=new CaptureStage(backendHandle,frontHandle,new Rectangle(650,0,1270,170));
        using var recording=new Recording(output+"-BACKEND.mkv","ffv1","gfxcapture",[backendHandle.ToInt64()]);
        using var frontRecording=new Recording(output+"-FRONT.mkv","ffv1","gfxcapture",[frontHandle.ToInt64()]);
        using var initial=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
        recording.Mark("scenario-start",new{takeId=Path.GetFileNameWithoutExtension(output),locale=language,team=isMrc?"MRC":"Wolves",shotIds=new[]{"S06","S07","S08","S15","S17"},state=initial.RootElement.Clone(),capture="WGC HWND backend plus alpha-preserving WGC HWND MapV2 front"});
        frontRecording.Mark("scenario-start",new{locale=language,team=isMrc?"MRC":"Wolves",map="none",layout="MapV2Window"});
        Thread.Sleep(1500);

        NativeInput.Activate(backendHandle);Thread.Sleep(350);
        var picker=ui.Find(ui.Root,"PickMapCombobox",ControlType.ComboBox);
        ui.Click(picker);
        Thread.Sleep(250);NativeInput.Chord(0x24);Thread.Sleep(100);for(var key=0;key<5;key++){NativeInput.Chord(0x28);Thread.Sleep(80);}NativeInput.Chord(0x0D);Thread.Sleep(400);
        using(var state=UiSession.Wait(()=>
        {
            var current=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
            if(current.RootElement.GetProperty("result").GetProperty("map").GetString()=="MoonlitRiverPark")return current;
            current.Dispose();return null;
        },"selected match map",5000))
        {
            recording.Mark("match-map-selected",new{map="MoonlitRiverPark",snapshot=state.RootElement.Clone()});
            frontRecording.Mark("match-map-selected",new{map="MoonlitRiverPark"});
        }

        ToggleMap(0,"ArmsFactory");
        using(var state=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot")))
        {
            Require(MapState(state.RootElement.GetProperty("result"),"ArmsFactory","banned"),"ArmsFactory banned through map BP UI");
            recording.Mark("map-ban-committed",new{map="ArmsFactory",operatorTeam="Gr",snapshot=state.RootElement.Clone()});
            frontRecording.Mark("map-ban-committed",new{map="ArmsFactory"});
        }

        ToggleMap(2,"SacredHeartHospital");
        using(var state=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot")))
        {
            Require(MapState(state.RootElement.GetProperty("result"),"SacredHeartHospital","banned"),"SacredHeartHospital banned through map BP UI");
            recording.Mark("second-map-ban-committed",new{map="SacredHeartHospital",snapshot=state.RootElement.Clone()});
            frontRecording.Mark("second-map-ban-committed",new{map="SacredHeartHospital"});
        }

        NativeInput.Move(new Point(1150,1000),300);
        Thread.Sleep(2500);
        recording.Mark("scenario-complete");frontRecording.Mark("scenario-complete");

        void ToggleMap(int index,string name)
        {
            NativeInput.Activate(backendHandle);
            AutomationElement[] MapTiles()=>ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Button))
                .Where(button=>button.BoundingRectangle.Left>190&&button.BoundingRectangle.Width>250&&button.BoundingRectangle.Height>65
                    &&button.FindAllDescendants(cf=>cf.ByControlType(ControlType.Image)).Length>0)
                .OrderBy(button=>button.BoundingRectangle.Top).ThenBy(button=>button.BoundingRectangle.Left).ToArray();
            var toggle=UiSession.Wait(()=>MapTiles().Length>index?MapTiles()[index]:null,"map BP tile "+name);
            ui.EnsureInContentViewport(toggle);
            ui.Click(toggle);Thread.Sleep(500);
        }
    }

    private static bool IsBpTitle(string title)=>title is "BP 主窗口" or "BP Main Window" or "BP メインウィンドウ" or "BPメインウィンドウ";

    private static bool MapState(JsonElement state,string key,string property)=>state.GetProperty("mapV2").EnumerateArray().Any(map=>map.GetProperty("map").GetString()==key&&map.GetProperty(property).GetBoolean());
    private static void Require(bool condition,string expected)
    {
        if(!condition)throw new InvalidOperationException("Map BP state mismatch: "+expected);
    }
}
