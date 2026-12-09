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
        using(var ui=new UiSession(pid))
        {
            ui.FormatBo3();
            ui.RequireBuiltInLayoutActive();
            ui.Navigate("前台管理");
            var tab=ui.Root.FindAllDescendants(cf=>cf.ByControlType(FlaUI.Core.Definitions.ControlType.Text))
                .Single(element=>element.Name.Trim()=="前台窗口");
            ui.Click(tab);
            ui.Click(ui.Find(ui.Root,"OpenFrontedDesignerButton",FlaUI.Core.Definitions.ControlType.Button));
        }
        var designer=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.Title=="前台编辑器"),"v3 front designer window",15000);
        Run(pid,designer.Handle,output);
        CloseAndDiscard(pid,designer.Handle);
    }

    public static void Run(int pid,long hwnd,string output)
    {
        var target=new IntPtr(hwnd);NativeInput.MovePreservingSize(target,Point.Empty);NativeInput.Activate(target);
        Point P(double x,double y)=>NativeInput.ScaleWindowPoint(target,x,y,1280,720);
        using var recording=new Recording(output,"h264_nvenc",windows:[hwnd]);
        recording.Mark("scenario",new{takeId=Path.GetFileNameWithoutExtension(output),shotIds=new[]{"S26","S28","S31","S32"},window="FrontedDesignerWindow",action="drag a real survivor layer, then apply its matching player-image binding"});
        Thread.Sleep(1500);
        var dragStart=P(315,505);var dragEnd=P(350,490);
        NativeInput.Move(dragStart,500);Thread.Sleep(500);
        recording.Mark("drag-start",new{windowRelative=new{x=315,y=505},screen=new{x=dragStart.X,y=dragStart.Y}});
        NativeInput.Drag([dragStart,P(322,503),P(334,498),dragEnd],1400);
        recording.Mark("drag-end",new{windowRelative=new{x=350,y=490},screen=new{x=dragEnd.X,y=dragEnd.Y}});
        NativeInput.Move(P(1100,680),500);Thread.Sleep(2000);
        ApplyDataBinding(hwnd);
        recording.Mark("data-binding-applied",new{layer="SurPick0",binding="CurrentGame.SurPlayerList[0].PictureShown"});
        Thread.Sleep(1000);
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
        NativeInput.Activate(handle);
        var bounds=NativeInput.WindowBounds(handle);
        NativeInput.Click(new Point(bounds.Right-18,bounds.Top+17),120,60,120);
        var prompt=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.Title=="未保存的修改")
            ??(NativeInput.Windows(pid).All(window=>window.Handle!=hwnd)?new NativeInput.WindowInfo(0,pid,"__closed__",""):null),"Designer close response",5000);
        if(prompt.Title=="__closed__")return;
        using var automation=new UIA3Automation();
        var root=automation.FromHandle(new IntPtr(prompt.Handle));
        var discard=root.FindAllDescendants(cf=>cf.ByName("放弃修改").And(cf.ByControlType(ControlType.Button))).Single();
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
