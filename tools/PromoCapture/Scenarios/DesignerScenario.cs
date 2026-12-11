using System.Diagnostics;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;

namespace PromoCapture.Scenarios;

/// <summary>Records one real canvas selection and geometry drag in Designer v3.</summary>
internal static class DesignerScenario
{
    public static void RunFromUi(int pid,string contextRoot,string output)
    {
        BridgeClient.Call(contextRoot,"prepare","MAIN-FULL");
        var language=UiSession.ReadLanguage(contextRoot);
        var outputStem=Path.GetFullPath(output);
        var backendHandle=IntPtr.Zero;
        long designerHandle=0;
        Recording? parentRecording=null;
        using(var ui=new UiSession(pid))
        {
            ui.FormatBo3();
            ui.RequireBuiltInLayoutActive(contextRoot);
            ui.NavigateSidebar(11,language switch{"en_US"=>"Frontend Management","ja_JP"=>"フロントエンド管理",_=>"前台管理"});
            Thread.Sleep(400);ui.RefreshRoot();
            var tab=ui.Root.FindAllDescendants(cf=>cf.ByControlType(FlaUI.Core.Definitions.ControlType.Text))
                .Single(element=>new[]{"前台窗口","Frontend Windows","フロントウィンドウ"}.Contains(element.Name.Trim(),StringComparer.OrdinalIgnoreCase));
            ui.Click(tab);
            Thread.Sleep(400);ui.RefreshRoot();
            backendHandle=ui.Root.Properties.NativeWindowHandle.Value;
            parentRecording=new Recording(outputStem+"-PARENT-OPEN.mkv","ffv1","gfxcapture",[backendHandle.ToInt64()]);
            parentRecording.Mark("designer-open-parent-ready",new{locale=language,action="real click on Open v3 Designer in the native parent window",cursorIncluded=false});
            ui.Click(ui.Find(ui.Root,"OpenFrontedDesignerButton",FlaUI.Core.Definitions.ControlType.Button));
            parentRecording.Mark("open-v3-designer-clicked",new{controlAutomationId="OpenFrontedDesignerButton",input="SendInput mouse click"});
        }
        try
        {
            var designer=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>IsDesignerTitle(window.Title)),"v3 front designer window",15000);
            designerHandle=designer.Handle;
            parentRecording!.Mark("native-designer-window-opened",new{designer.Title,designer.Handle,windowBounds=NativeInput.WindowBounds(new IntPtr(designer.Handle))});
            using(var opening=new Recording(outputStem+"-DESIGNER-OPEN.mkv","ffv1","gfxcapture",[designer.Handle]))
            {
                opening.Mark("native-designer-window-visible",new{designer.Title,designer.Handle,locale=language,cursorIncluded=false});
                Thread.Sleep(1800);opening.Mark("designer-open-stable");
            }
            Run(pid,designer.Handle,outputStem+"-D21-DRAG.mkv");
            CaptureTypography(pid,designer.Handle,outputStem+"-D22-FONT.mkv",language);
            CloseAndDiscard(pid,designer.Handle);
        }
        finally
        {
            if(designerHandle!=0&&NativeInput.Windows(pid).Any(window=>window.Handle==designerHandle))
            {
                try{CloseAndDiscard(pid,designerHandle);}
                catch(Exception cleanupError){Console.Error.WriteLine("Designer cleanup failed: "+cleanupError.Message);}
            }
            parentRecording?.Dispose();
        }
    }

    private static bool IsDesignerTitle(string title)=>title is "前台编辑器" or "Frontend Designer" or "フロントエンドデザイナー";

    private static void CaptureTypography(int pid,long hwnd,string output,string language)
    {
        var target=new IntPtr(hwnd);
        var tabName=language switch{"en_US"=>"Edit","ja_JP"=>"編集",_=>"编辑"};
        var fontSizeName=language switch{"en_US"=>"Font Size","ja_JP"=>"フォントサイズ",_=>"字体大小"};
        using var automation=new UIA3Automation();
        AutomationElement Root()=>automation.FromHandle(target);
        AutomationElement Find(string id)=>Root().FindFirstDescendant(cf=>cf.ByAutomationId(id))??throw new InvalidOperationException("Designer control missing: "+id);
        NativeInput.MovePreservingSize(target,Point.Empty);NativeInput.Activate(target);
        using var recording=new Recording(output,"ffv1","gfxcapture",[hwnd]);
        recording.Mark("d22-typography-edit-started",new{locale=language,control="Timer",cursorIncluded=false});
        var root=Root();var layerViewport=Find("LayerPanelScrollViewer");
        AutomationElement Layer()
        {
            var viewport=Find("LayerPanelScrollViewer").BoundingRectangle;
            return Root().FindAllDescendants(cf=>cf.ByControlType(ControlType.Text)).Single(text=>text.Name=="Timer"&&text.BoundingRectangle.Left>=viewport.Left&&text.BoundingRectangle.Right<=viewport.Right);
        }
        var layer=Layer();
        for(var attempt=0;attempt<30;attempt++)
        {
            var viewport=layerViewport.BoundingRectangle;var bounds=layer.BoundingRectangle;
            if(!layer.IsOffscreen&&bounds.Top>=viewport.Top&&bounds.Bottom<=viewport.Bottom)break;
            layerViewport.Patterns.Scroll.Pattern.Scroll(ScrollAmount.NoAmount,bounds.Top<viewport.Top?ScrollAmount.LargeDecrement:ScrollAmount.LargeIncrement);
            Thread.Sleep(100);root=Root();layerViewport=Find("LayerPanelScrollViewer");layer=Layer();
        }
        var layerBounds=layer.BoundingRectangle;
        NativeInput.Click(new Point(layerBounds.Left+layerBounds.Width/2,layerBounds.Top+layerBounds.Height/2),150,70,130);
        recording.Mark("visible-text-control-selected",new{control="Timer",source="real layer-list mouse click"});
        root=Root();
        var editTab=root.FindAllDescendants(cf=>cf.ByControlType(ControlType.MenuItem)).Single(item=>item.Name.Trim()==tabName);
        var editBounds=editTab.BoundingRectangle;
        NativeInput.Click(new Point(editBounds.Left+editBounds.Width/2,editBounds.Top+editBounds.Height/2),150,70,130);
        Thread.Sleep(250);root=Root();
        var propertyViewport=Find("PropertyPanelScrollViewer");
        AutomationElement? FontItem()=>Root().FindAllDescendants(cf=>cf.ByControlType(ControlType.DataItem))
            .SingleOrDefault(candidate=>candidate.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text)).Any(text=>text.Name.Trim().Contains(fontSizeName,StringComparison.OrdinalIgnoreCase)));
        var item=FontItem();AutomationElement? editor=null;
        for(var attempt=0;attempt<30;attempt++)
        {
            if(item is not null)
            {
                editor=item.FindFirstDescendant(cf=>cf.ByAutomationId("FirstEditablePropertyEditor").And(cf.ByControlType(ControlType.Edit)));
                if(editor is not null)
                {
                    var viewport=propertyViewport.BoundingRectangle;var bounds=editor.BoundingRectangle;
                    if(bounds.Top>=viewport.Top&&bounds.Bottom<=viewport.Bottom)break;
                }
            }
            propertyViewport.Patterns.Scroll.Pattern.Scroll(ScrollAmount.NoAmount,item is null?ScrollAmount.LargeIncrement:
                editor!.BoundingRectangle.Top<propertyViewport.BoundingRectangle.Top?ScrollAmount.LargeDecrement:ScrollAmount.LargeIncrement);
            Thread.Sleep(100);root=Root();propertyViewport=Find("PropertyPanelScrollViewer");item=FontItem();
        }
        if(item is null)throw new InvalidOperationException("Font-size property not found in the selected text control");
        editor??=item.FindFirstDescendant(cf=>cf.ByAutomationId("FirstEditablePropertyEditor").And(cf.ByControlType(ControlType.Edit)));
        if(editor is null)throw new InvalidOperationException("Font-size property editor not available");
        if(!editor.Patterns.Value.IsSupported||!double.TryParse(editor.Patterns.Value.Pattern.Value.Value,out var before))
            throw new InvalidOperationException("Visible font-size editor does not expose its current numeric value");
        var after=before+10;
        var editorBounds=editor.BoundingRectangle;
        NativeInput.Click(new Point(editorBounds.Left+editorBounds.Width/2,editorBounds.Top+editorBounds.Height/2),150,70,130);
        NativeInput.Chord(0x11,0x41);NativeInput.Text(after.ToString(System.Globalization.CultureInfo.InvariantCulture));
        recording.Mark("font-size-property-focused",new{before,after,property=fontSizeName});
        var apply=item.FindFirstDescendant(cf=>cf.ByAutomationId("PropertyApplyButton").And(cf.ByControlType(ControlType.Button)))
            ??throw new InvalidOperationException("Font-size apply button missing");
        var applyBounds=apply.BoundingRectangle;
        NativeInput.Click(new Point(applyBounds.Left+applyBounds.Width/2,applyBounds.Top+applyBounds.Height/2),150,70,130);
        var deadline=Stopwatch.StartNew();
        while(deadline.ElapsedMilliseconds<4000)
        {
            root=Root();item=FontItem();editor=item?.FindFirstDescendant(cf=>cf.ByAutomationId("FirstEditablePropertyEditor").And(cf.ByControlType(ControlType.Edit)));
            if(editor is not null&&editor.Patterns.Value.IsSupported&&double.TryParse(editor.Patterns.Value.Pattern.Value.Value,out var value)&&Math.Abs(value-after)<0.001)break;
            Thread.Sleep(100);
        }
        Thread.Sleep(800);
        recording.Mark("font-size-applied-visible-on-canvas",new{control="Timer",before,after,property=fontSizeName,visible=true});
        Thread.Sleep(900);
    }

    public static void Run(int pid,long hwnd,string output)
    {
        var target=new IntPtr(hwnd);NativeInput.MovePreservingSize(target,Point.Empty);NativeInput.Activate(target);
        Point P(double x,double y)=>NativeInput.ScaleWindowPoint(target,x,y,1280,720);
        using var recording=new Recording(output,"h264_nvenc",windows:[hwnd]);
        recording.Mark("scenario",new{takeId=Path.GetFileNameWithoutExtension(output),shotIds=new[]{"S26","S28","S31","S32"},window="FrontedDesignerWindow",action="real diagonal canvas drag followed by a resize-handle drag"});
        Thread.Sleep(1500);
        var dragStart=P(315,505);var dragEnd=P(350,490);
        NativeInput.Move(dragStart,500);Thread.Sleep(500);
        recording.Mark("drag-start",new{windowRelative=new{x=315,y=505},screen=new{x=dragStart.X,y=dragStart.Y}});
        NativeInput.Drag([dragStart,P(322,503),P(334,498),dragEnd],1400);
        recording.Mark("drag-end",new{windowRelative=new{x=350,y=490},screen=new{x=dragEnd.X,y=dragEnd.Y}});
        // The diagonal move leaves SurPick0 selected. Its native bottom-right
        // resize grip is visible at this stable built-in-layout canvas point.
        var resizeStart=P(383,532);var resizeEnd=P(410,552);
        NativeInput.Move(resizeStart,300);Thread.Sleep(350);
        recording.Mark("resize-handle-drag-start",new{windowRelative=new{x=383,y=532},screen=new{x=resizeStart.X,y=resizeStart.Y},handle="selected-control bottom-right"});
        NativeInput.Drag([resizeStart,P(392,539),resizeEnd],1100);
        recording.Mark("resize-handle-drag-end",new{windowRelative=new{x=410,y=552},screen=new{x=resizeEnd.X,y=resizeEnd.Y}});
        NativeInput.Move(P(1100,680),500);Thread.Sleep(1500);
    }

    private static void ApplyDataBinding(long hwnd)
    {
        using var automation=new UIA3Automation();
        var root=automation.FromHandle(new IntPtr(hwnd));
        AutomationElement Find(string id)=>root.FindFirstDescendant(cf=>cf.ByAutomationId(id))??throw new InvalidOperationException("Designer control missing: "+id);
        AutomationElement[] FindAll(ControlType type)=>root.FindAllDescendants(cf=>cf.ByControlType(type));
        AutomationElement LayerLabel()=>FindAll(ControlType.Text).Single(text=>text.Name=="SurPick0"&&text.BoundingRectangle.Left<280);
        var layer=LayerLabel();
        for(var i=0;i<24;i++)
        {
            var viewport=Find("LayerPanelScrollViewer").BoundingRectangle;
            var bounds=layer.BoundingRectangle;
            if(bounds.Top>=viewport.Top && bounds.Bottom<=viewport.Bottom)break;
            Find("LayerPanelScrollViewer").Patterns.Scroll.Pattern.Scroll(ScrollAmount.NoAmount,bounds.Top<viewport.Top?ScrollAmount.LargeDecrement:ScrollAmount.LargeIncrement);
            Thread.Sleep(100);root=automation.FromHandle(new IntPtr(hwnd));layer=LayerLabel();
        }
        Click(layer);
        var splitter=Find("PropertyPanelSplitter");
        var splitterBounds=splitter.BoundingRectangle;
        // Widen the real properties pane so the complete binding path fits
        // before the camera holds on the field.
        NativeInput.Drag([
            new Point(splitterBounds.Left+splitterBounds.Width/2,splitterBounds.Top+splitterBounds.Height/2),
            new Point(splitterBounds.Left-230,splitterBounds.Top+splitterBounds.Height/2)
        ],900);
        Thread.Sleep(500);
        AutomationElement BindingItem()=>FindAll(ControlType.DataItem).SingleOrDefault(item=>item.FindFirstDescendant(cf=>cf.ByName("绑定路径").And(cf.ByControlType(ControlType.Text))) is not null)
            ??throw new InvalidOperationException("Designer data binding property is unavailable");
        var bindingItem=BindingItem();
        AutomationElement Editor()=>bindingItem.FindFirstDescendant(cf=>cf.ByAutomationId("FirstEditablePropertyEditor").And(cf.ByControlType(ControlType.Edit)))
            ??throw new InvalidOperationException("Designer binding path editor is unavailable");
        var editor=Editor();
        for(var i=0;i<24;i++)
        {
            var viewport=Find("PropertyPanelScrollViewer").BoundingRectangle;
            var bounds=editor.BoundingRectangle;
            if(bounds.Top>=viewport.Top && bounds.Bottom<=viewport.Bottom)break;
            Find("PropertyPanelScrollViewer").Patterns.Scroll.Pattern.Scroll(ScrollAmount.NoAmount,bounds.Top<viewport.Top?ScrollAmount.LargeDecrement:ScrollAmount.LargeIncrement);
            Thread.Sleep(100);root=automation.FromHandle(new IntPtr(hwnd));bindingItem=BindingItem();editor=Editor();
        }
        // SurPick0 is the first survivor slot in the built-in BPUI resource;
        // keep the real layer-to-player mapping correct in every demo state.
        const string desired="CurrentGame.SurPlayerList[0].PictureShown";
        Click(editor);editor.Focus();NativeInput.Chord(0x11,0x41);NativeInput.Text(desired);
        var apply=bindingItem.FindFirstDescendant(cf=>cf.ByAutomationId("PropertyApplyButton").And(cf.ByControlType(ControlType.Button)))
            ??throw new InvalidOperationException("Designer binding apply button is unavailable");
        Click(apply);
        WaitItem(()=>Editor().Patterns.Value.IsSupported&&Editor().Patterns.Value.Pattern.Value.Value==desired?bindingItem:null,"applied Designer score binding");
        // The binding editor keeps its horizontal caret position after Apply.
        // Return to the prefix so the real path is legible in the recording.
        var verifiedEditor=Editor();
        Click(verifiedEditor);verifiedEditor.Focus();NativeInput.Chord(0x24);Thread.Sleep(500);

        void Click(AutomationElement element)
        {
            var bounds=element.BoundingRectangle;
            var windowBounds=NativeInput.WindowBounds(new IntPtr(hwnd));
            var center=new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2);
            if(bounds.Width<=0||bounds.Height<=0||!windowBounds.Contains(new System.Drawing.Point((int)center.X,(int)center.Y)))throw new InvalidOperationException("Designer element outside visible window: "+element.Name+" "+bounds);
            NativeInput.Activate(new IntPtr(hwnd));NativeInput.Click(center,150,70,130);
        }

        static T WaitItem<T>(Func<T?> read,string description) where T:class
        {
            var clock=Stopwatch.StartNew();
            while(clock.ElapsedMilliseconds<8000){var item=read();if(item is not null)return item;Thread.Sleep(100);}
            throw new TimeoutException("Waiting for "+description);
        }
    }

    internal static void CloseAndDiscard(int pid,long hwnd)
    {
        var handle=new IntPtr(hwnd);
        var prompt=NativeInput.Windows(pid).FirstOrDefault(window=>window.Title is "未保存的修改" or "Unsaved changes" or "未保存の変更");
        if(prompt is null)
        {
            NativeInput.Activate(handle);
            var bounds=NativeInput.WindowBounds(handle);
            NativeInput.Click(new Point(bounds.Right-18,bounds.Top+17),120,60,120);
            prompt=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.Title is "未保存的修改" or "Unsaved changes" or "未保存の変更")
                ??(NativeInput.Windows(pid).All(window=>window.Handle!=hwnd)?new NativeInput.WindowInfo(0,pid,"__closed__",""):null),"Designer close response",5000);
        }
        if(prompt.Title=="__closed__")return;
        using var automation=new UIA3Automation();
        var root=automation.FromHandle(new IntPtr(prompt.Handle));
        var discard=root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Button))
            .Single(button=>new[]{"放弃修改","Discard changes","変更を破棄"}.Contains(button.Name.Trim(),StringComparer.OrdinalIgnoreCase));
        if(discard.Patterns.Invoke.IsSupported)UiSession.Invoke(discard);
        else
        {
            var button=discard.BoundingRectangle;
            NativeInput.Activate(new IntPtr(prompt.Handle));
            NativeInput.Click(new Point(button.Left+button.Width/2,button.Top+button.Height/2),150,80,150);
        }
        UiSession.Wait(()=>NativeInput.Windows(pid).All(window=>window.Handle!=hwnd&&window.Handle!=prompt.Handle)?new object():null,"Designer discarded and closed",5000);
    }
}
