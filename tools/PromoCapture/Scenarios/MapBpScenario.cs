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
        output=Path.GetFullPath(output);
        BridgeClient.Call(contextRoot,"prepare-map-demo");
        BridgeClient.Call(contextRoot,"show-mapv2");
        using var ui=new UiSession(pid);
        ui.FormatBo3();
        ui.RequireBuiltInLayoutActive();
        ui.Navigate("地图禁选");
        var front=UiSession.Wait(()=>NativeInput.Windows(pid).Where(window=>window.Handle!=ui.Root.Properties.NativeWindowHandle.Value.ToInt64())
            .SingleOrDefault(window=>window.Title.Contains("MapV2",StringComparison.OrdinalIgnoreCase)||window.Title.Contains("地图",StringComparison.OrdinalIgnoreCase)),"MapV2 front window",10000);
        var backendHandle=ui.Root.Properties.NativeWindowHandle.Value;
        var frontHandle=new IntPtr(front.Handle);
        // MapV2Window's shipped canvas is 1905x255 with a 1270x170 window;
        // preserve that ultra-wide ratio instead of forcing the generic 16:9 BP bounds.
        using var stage=new CaptureStage(backendHandle,frontHandle,new Rectangle(650,0,1270,170));
        using var recording=new Recording(output+"-BASE.mkv",true,"h264_nvenc","ddagrab");
        using var frontRecording=new Recording(output+"-FRONT.mkv",true,"ffv1","gfxcapture",[frontHandle.ToInt64()]);
        using var initial=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot"));
        recording.Mark("scenario-start",new{takeId="T-MAP-01",shotIds=new[]{"S06","S07","S08","S15","S17"},state=initial.RootElement.Clone()});
        frontRecording.Mark("scenario-start",new{map="none",layout="MapV2Window"});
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

        NativeInput.Activate(backendHandle);
        NativeInput.Move(new Point(950,920),250);NativeInput.Scroll(-790);
        Thread.Sleep(450);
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

    private static bool MapState(JsonElement state,string key,string property)=>state.GetProperty("mapV2").EnumerateArray().Any(map=>map.GetProperty("map").GetString()==key&&map.GetProperty(property).GetBoolean());
    private static void Require(bool condition,string expected)
    {
        if(!condition)throw new InvalidOperationException("Map BP state mismatch: "+expected);
    }
}
