using System.Text.Json;
using System.Globalization;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace PromoCapture.Scenarios;

/// <summary>Runs the full team import, theme color, and field-status flow.</summary>
internal static class TeamScenario
{
    private static readonly string[] WolvesSurvivors=["Wolves_487","Wolves_Jelly","Wolves_XMX","Wolves_DKing"];

    public static void Run(int pid,string repositoryRoot,string output,string? isolatedContextRoot=null)
    {
        var contextRoot=isolatedContextRoot is null
            ?Path.Combine(Path.GetFullPath(repositoryRoot),".capture","environments","MAIN")
            :Path.GetFullPath(isolatedContextRoot);
        if(!File.Exists(Path.Combine(contextRoot,"AppData","Config.json")))
            throw new DirectoryNotFoundException("Isolated T-TEAM profile is missing AppData/Config.json: "+contextRoot);
        BridgeClient.Call(contextRoot,"prepare","MAIN-EMPTY");
        using var ui=new UiSession(pid);
        if(NativeInput.Windows(pid).Any(x=>x.ClassName=="#32770"))throw new InvalidOperationException("Close the pending modal before starting a fresh team workflow");
        ui.FormatBo3();
        ui.RequireBuiltInLayoutActive();
        if(!NativeInput.Windows(pid).Any(IsBpWindow))BridgeClient.Call(contextRoot,"show-bp");
        var language=ReadLanguage(contextRoot);
        var (onFieldLabel,offFieldLabel)=FieldLabels(language);
        ui.Navigate(language switch
        {
            "en_US"=>"Team Information",
            "ja_JP"=>"チーム情報",
            _=>"队伍信息"
        });
        var backendHandle=ui.Root.Properties.NativeWindowHandle.Value;
        var front=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(IsBpWindow),"BP front window",10000);
        var frontHandle=new IntPtr(front.Handle);
        using var stage=new CaptureStage(backendHandle,frontHandle);
        // Record the actual backend HWND. A monitor capture would include unrelated
        // windows and the absolute path shown by the OS file picker.
        using var record=new Recording(output+"-BACKEND.mkv","ffv1","gfxcapture",[backendHandle.ToInt64()]);
        using var frontRecord=new Recording(output+"-FRONT.mkv","ffv1","gfxcapture",[frontHandle.ToInt64()]);
        record.Mark("scenario",new{takeId=Path.GetFileNameWithoutExtension(output),assetIds=new[]{"A05","A08"},shotIds=new[]{"S02","S03","S04","S05"},workflow="JSON import, imported theme colors, field on/off"});
        frontRecord.Mark("scenario",new{takeId=Path.GetFileNameWithoutExtension(output),window=front.Title});
        Thread.Sleep(1200);

        foreach(var (side,file,name) in new[]{("Home","队伍信息导入示例-Wolves.json","Wolves"),("Away","队伍信息导入示例-GR.json","Gr")})
        {
            NativeInput.Activate(backendHandle);
            if(side=="Away")ScrollPage(-720);
            record.Mark("import-click",new{side,file});frontRecord.Mark("import-click",new{side});
            var importButton=ui.Find(ui.Root,side+"TeamJsonImportButton");EnsureVisible(importButton);
            ui.Click(importButton);
            // Use a short neutral path that is safe to appear in a captured file picker.
            var demoDirectory=@"C:\Temp\neo-bpsys-team-demo";
            Directory.CreateDirectory(demoDirectory);
            var sourcePath=Path.GetFullPath(Path.Combine(repositoryRoot,"../neo-bpsys-wpf/neo-bpsys-wpf/Resources/Examples",file));
            var demoPath=Path.Combine(demoDirectory,file);
            File.Copy(sourcePath,demoPath,true);
            var dialog=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.ClassName=="#32770"),"team JSON file picker");
            using(var dialogRecord=new Recording(output+"-"+side+"-DIALOG.mkv","ffv1","gfxcapture",[dialog.Handle]))
            {
                dialogRecord.Mark("team-json-picker",new{side,file,displayPath=demoPath,locale=language});
                ui.CompleteOpenFile(demoPath);
            }
            ui.ExpectValue(side+"TeamNameInput",name);
            record.Mark("import-visible",new{side,name});frontRecord.Mark("import-visible",new{side,name});
            Thread.Sleep(900);
        }
        using(var imported=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot")))
        {
            var result=imported.RootElement.GetProperty("result");
            Require(result.GetProperty("home").GetString()=="Wolves"&&result.GetProperty("away").GetString()=="Gr","both JSON teams imported");
            Require(!string.IsNullOrWhiteSpace(result.GetProperty("homeColor").GetString())&&!string.IsNullOrWhiteSpace(result.GetProperty("awayColor").GetString()),"both JSON theme colors imported");
            record.Mark("json-teams-and-colors-verified",imported.RootElement.Clone());frontRecord.Mark("json-teams-and-colors-verified");
        }

        // Apply a visible color change through the real color hex field and its Enter handler.
        const string homeColor="#FF4892A1";
        NativeInput.Activate(backendHandle);
        var colorEdit=UiSession.Wait(()=>ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Edit))
            .Where(edit=>edit.Patterns.Value.IsSupported&&edit.Patterns.Value.Pattern.Value.Value.StartsWith("#",StringComparison.Ordinal)&&edit.BoundingRectangle.Left<1000)
            .OrderBy(edit=>edit.BoundingRectangle.Top).FirstOrDefault(),"home theme color field");
        EnsureVisible(colorEdit);
        ui.Click(colorEdit);NativeInput.Chord(0x11,0x41);NativeInput.Text(homeColor);NativeInput.Chord(0x0D);
        UiSession.Wait(()=>Snapshot(contextRoot).GetProperty("homeColor").GetString()==homeColor?new object():null,"applied home theme color");
        record.Mark("home-theme-color-applied",new{color=homeColor});frontRecord.Mark("home-theme-color-applied",new{color=homeColor});

        foreach(var member in WolvesSurvivors)SetField(member,true);
        SetField("Gr_mlx",true);
        SetField("Wolves_DKing",false);
        SetField("Gr_mlx",false);
        SetField("Gr_Jin",true);
        SetField("Gr_Jin",false);
        SetField("Gr_mlx",true);
        using(var fields=JsonDocument.Parse(BridgeClient.Call(contextRoot,"snapshot")))
        {
            var result=fields.RootElement.GetProperty("result");
            var homeOn=result.GetProperty("homeSurOnField").EnumerateArray().Select(value=>value.GetString()).ToHashSet();
            var awayHunOn=result.GetProperty("awayHunOnField").EnumerateArray().Select(value=>value.GetString()).ToHashSet();
            Require(WolvesSurvivors.Take(3).All(homeOn.Contains)&&!homeOn.Contains("Wolves_DKing"),"survivor on-field and substitution/off-field state");
            Require(awayHunOn.Contains("Gr_mlx"),"Gr hunter on field");
            record.Mark("field-status-verified",fields.RootElement.Clone());frontRecord.Mark("field-status-verified");
        }

        NativeInput.Move(new Point(1160,1000),250);Thread.Sleep(1800);
        record.Mark("scenario-complete");frontRecord.Mark("scenario-complete");

        void SetField(string member,bool onField)
        {
            NativeInput.Activate(backendHandle);
            AutomationElement Row()=>ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.DataItem))
                .Single(row=>row.FindFirstDescendant(cf=>cf.ByControlType(ControlType.Text).And(cf.ByName(onFieldLabel).Or(cf.ByName(offFieldLabel)))) is not null
                    &&row.FindAllDescendants(cf=>cf.ByControlType(ControlType.Edit)).Any(edit=>edit.Patterns.Value.IsSupported&&edit.Patterns.Value.Pattern.Value.Value==member));
            var row=UiSession.Wait(()=>Row(),"team row "+member);
            EnsureVisible(row);
            row=Row();
                var isOnField=row.FindFirstDescendant(cf=>cf.ByName(offFieldLabel).And(cf.ByControlType(ControlType.Text))) is not null;
            if(isOnField==onField)return;
            var action=onField?onFieldLabel:offFieldLabel;
            ui.Click(row.FindAllDescendants(cf=>cf.ByName(action).And(cf.ByControlType(ControlType.Text))).Single());
            UiSession.Wait(()=>
            {
                var updated=Row();var nowOnField=updated.FindFirstDescendant(cf=>cf.ByName(offFieldLabel).And(cf.ByControlType(ControlType.Text))) is not null;
                return nowOnField==onField?new object():null;
            },member+(onField?" on":" off")+" field");
            record.Mark(onField?"member-on-field":"member-off-field",new{member});frontRecord.Mark(onField?"member-on-field":"member-off-field",new{member});
        }

        void EnsureVisible(AutomationElement element)
        {
            var viewport=ui.Find(ui.Root,"RootNavigation").BoundingRectangle;
            for(var attempt=0;attempt<40;attempt++)
            {
                var bounds=element.BoundingRectangle;
                var center=new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2);
                var visible=center.X>=viewport.Left&&center.X<viewport.Right&&center.Y>=viewport.Top&&center.Y<viewport.Bottom;
                if(!element.Properties.IsOffscreen.ValueOrDefault&&visible)return;
                ScrollPage(center.Y<viewport.Top?720:center.Y>=viewport.Bottom?-720:0);Thread.Sleep(180);
            }
            throw new TimeoutException("Unable to scroll team control into its content viewport: "+element.Properties.AutomationId.ValueOrDefault+" "+element.BoundingRectangle+" viewport="+viewport);
        }

        void ScrollPage(int delta)
        {
            NativeInput.Activate(backendHandle);
            var viewport=ui.Find(ui.Root,"RootNavigation").BoundingRectangle;
            var scrollPoint=new Point(viewport.Left+viewport.Width/2,viewport.Top+viewport.Height/2);
            NativeInput.Move(scrollPoint,120);NativeInput.Scroll(delta);Thread.Sleep(250);
        }

        JsonElement Snapshot(string root)
        {
            using var doc=JsonDocument.Parse(BridgeClient.Call(root,"snapshot"));
            return doc.RootElement.GetProperty("result").Clone();
        }
    }

    private static string ReadLanguage(string contextRoot)
    {
        using var config=JsonDocument.Parse(File.ReadAllText(Path.Combine(contextRoot,"AppData","Config.json")));
        var configured=config.RootElement.TryGetProperty("Language",out var value)?value.GetString():null;
        return configured switch
        {
            "en_US"=>"en_US",
            "ja_JP"=>"ja_JP",
            "zh_Hans"=>"zh_Hans",
            _=>CultureInfo.CurrentUICulture.Name switch
            {
                "en-US"=>"en_US",
                "ja-JP"=>"ja_JP",
                _=>"zh_Hans"
            }
        };
    }

    private static bool IsBpWindow(NativeInput.WindowInfo window)=>window.Title is "BP 主窗口" or "BP Main Window" or "BPメインウィンドウ" or "BP メインウィンドウ";

    private static (string OnField,string OffField) FieldLabels(string language)=>language switch
    {
        "en_US"=>("Enter","Exit"),
        "ja_JP"=>("入場","退場"),
        _=>("上场","下场")
    };

    private static void Require(bool condition,string expected)
    {
        if(!condition)throw new InvalidOperationException("Team workflow mismatch: "+expected);
    }
}
