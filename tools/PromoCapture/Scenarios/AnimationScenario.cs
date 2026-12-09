using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;

namespace PromoCapture.Scenarios;

/// <summary>Records editing and previewing an existing real Designer v3 graph.</summary>
internal static class AnimationScenario
{
    public static void RunFromUi(int pid,string contextRoot,string output)
    {
        BridgeClient.Call(contextRoot,"prepare","MAIN-FULL");
        using(var ui=new UiSession(pid))
        {
            ui.FormatBo3();ui.RequireBuiltInLayoutActive();
            if(!NativeInput.Windows(pid).Any(window=>window.Title=="前台编辑器"))
            {
                ui.Navigate("前台管理");
                ui.Click(ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text)).Single(element=>element.Name.Trim()=="前台窗口"));
                ui.Click(ui.Find(ui.Root,"OpenFrontedDesignerButton",ControlType.Button));
            }
        }
        var designer=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.Title=="前台编辑器"),"v3 front designer window",15000);
        Exception? scenarioError=null;
        try
        {
            Thread.Sleep(10000); // The Designer title is created before its large WPF visual tree is UIA-ready.
            NativeInput.MovePreservingSize(new IntPtr(designer.Handle),Point.Empty);
            Thread.Sleep(1200);
            var graph=OpenAnimationEditor(pid,new IntPtr(designer.Handle));
            Run(pid,graph.Handle,output,builtinLayoutVerified:true);
        }
        catch(Exception exception)
        {
            scenarioError=exception;
            throw;
        }
        finally
        {
            if(NativeInput.Windows(pid).Any(window=>window.Handle==designer.Handle))
            {
                try { DesignerScenario.CloseAndDiscard(pid,designer.Handle); }
                catch(Exception cleanupException)
                {
                    if(scenarioError is null)throw;
                    Console.Error.WriteLine("Designer cleanup also failed: "+cleanupException.Message);
                }
            }
        }
    }

    private static NativeInput.WindowInfo OpenAnimationEditor(int pid,IntPtr designerHandle)
    {
        using var automation=new UIA3Automation();
        Console.WriteLine("T-ANIMATION-AUTO: connecting to Designer UIA");
        var root=Root();
        AutomationElement Find(string id)=>root.FindFirstDescendant(cf=>cf.ByAutomationId(id))??throw new InvalidOperationException("Designer control missing: "+id);
        if(root.FindFirstDescendant(cf=>cf.ByAutomationId("LayerPanelScrollViewer")) is null)ClickTab("布局");
        AutomationElement Layer()
        {
            var viewport=Find("LayerPanelScrollViewer").BoundingRectangle;
            return root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
                .Single(text=>text.Name=="SurPick0"&&text.BoundingRectangle.Left>=viewport.Left&&text.BoundingRectangle.Left<viewport.Right);
        }
        var layer=Layer();var layerViewport=Find("LayerPanelScrollViewer");
        Console.WriteLine("T-ANIMATION-AUTO: scrolling SurPick0 into view");
        for(var attempt=0;attempt<40;attempt++)
        {
            var viewport=layerViewport.BoundingRectangle;var bounds=layer.BoundingRectangle;
            if(!layer.IsOffscreen&&bounds.Top>=viewport.Top&&bounds.Bottom<=viewport.Bottom)break;
            if(!layerViewport.Patterns.Scroll.IsSupported)throw new NotSupportedException("Designer layer list has no ScrollPattern");
            layerViewport.Patterns.Scroll.Pattern.Scroll(ScrollAmount.NoAmount,bounds.Top<viewport.Top?ScrollAmount.LargeDecrement:ScrollAmount.LargeIncrement);
            Thread.Sleep(120);root=Root();layer=Layer();layerViewport=Find("LayerPanelScrollViewer");
        }
        var visibleBounds=layer.BoundingRectangle;var visibleViewport=layerViewport.BoundingRectangle;
        if(layer.IsOffscreen||visibleBounds.Top<visibleViewport.Top||visibleBounds.Bottom>visibleViewport.Bottom)
            throw new TimeoutException("SurPick0 did not scroll into the visible layer list");
        NativeInput.Activate(designerHandle);Click(layer);
        Console.WriteLine("T-ANIMATION-AUTO: selected SurPick0; opening Edit tab");
        root=Root();
        ClickTab("编辑");
        root=Root();
        var propertyScroll=Find("PropertyPanelScrollViewer");
        ScrollToEnd(propertyScroll,"Designer property panel");
        root=Root();
        var behaviorExpander=Find("BehaviorExpander");
        if(behaviorExpander.Patterns.ExpandCollapse.IsSupported&&behaviorExpander.Patterns.ExpandCollapse.Pattern.ExpandCollapseState!=ExpandCollapseState.Expanded)
            behaviorExpander.Patterns.ExpandCollapse.Pattern.Expand();
        else if(behaviorExpander.Patterns.ExpandCollapse.IsSupported==false)
            Click(behaviorExpander);
        Thread.Sleep(250);
        root=Root();
        behaviorExpander=Find("BehaviorExpander");
        ScrollToEnd(Find("PropertyPanelScrollViewer"),"Designer behavior panel");
        root=Root();
        if(Environment.GetEnvironmentVariable("PROMOCAPTURE_DIAGNOSTICS")=="1")
        {
            var debugDirectory=Path.GetFullPath(".capture");Directory.CreateDirectory(debugDirectory);
            var debugSuffix=DateTimeOffset.Now.ToString("yyyyMMddHHmmssfff",System.Globalization.CultureInfo.InvariantCulture);
            NativeInput.SaveWgcScreenshot(designerHandle,Path.Combine(debugDirectory,"animation-auto-"+debugSuffix+".png"));
            File.WriteAllText(Path.Combine(debugDirectory,"animation-auto-"+debugSuffix+"-uia.json"),System.Text.Json.JsonSerializer.Serialize(root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Custom).Or(cf.ByControlType(ControlType.Text)).Or(cf.ByControlType(ControlType.Group)).Or(cf.ByControlType(ControlType.Button)).Or(cf.ByControlType(ControlType.Pane)))
                .Where(element=>!string.IsNullOrWhiteSpace(element.Name)).Select(element=>new{name=element.Name,controlType=element.ControlType.ToString(),automationId=element.AutomationId,className=element.ClassName,bounds=element.BoundingRectangle,offscreen=element.IsOffscreen,expandCollapse=element.Patterns.ExpandCollapse.IsSupported}).ToArray(),new System.Text.Json.JsonSerializerOptions{WriteIndented=true}));
        }
        var behavior=root.FindAllDescendants(cf=>cf.ByName("CharacterSwapAsSource"))
            .FirstOrDefault(element=>element.BoundingRectangle.Width>0&&!element.IsOffscreen);
        Console.WriteLine("T-ANIMATION-AUTO: expanding CharacterSwapAsSource");
        if(behavior is null)
        {
            // WPF's behavior-item template is visible but omitted from the UIA tree on this build.
            // Click the real card header at its measured position in the native 1280x720 Designer.
            NativeInput.Activate(designerHandle);
            NativeInput.Click(NativeInput.ScaleWindowPoint(designerHandle,1084,254,1280,720),120,70,120);
        }
        else
        {
            AutomationElement? behaviorCard=behavior;
            while(behaviorCard is not null&&!behaviorCard.Patterns.ExpandCollapse.IsSupported)
                behaviorCard=behaviorCard.Parent;
            if(behaviorCard is not null&&behaviorCard.Patterns.ExpandCollapse.Pattern.ExpandCollapseState!=ExpandCollapseState.Expanded)
                behaviorCard.Patterns.ExpandCollapse.Pattern.Expand();
            else Click(behavior);
        }
        root=Root();
        Thread.Sleep(350);
        ScrollToEnd(Find("PropertyPanelScrollViewer"),"Designer animation command");
        root=Root();
        if(Environment.GetEnvironmentVariable("PROMOCAPTURE_DIAGNOSTICS")=="1")
        {
            var debugDirectory=Path.GetFullPath(".capture");Directory.CreateDirectory(debugDirectory);
            var debugSuffix=DateTimeOffset.Now.ToString("yyyyMMddHHmmssfff",System.Globalization.CultureInfo.InvariantCulture);
            NativeInput.SaveWgcScreenshot(designerHandle,Path.Combine(debugDirectory,"animation-auto-expanded-"+debugSuffix+".png"));
            File.WriteAllText(Path.Combine(debugDirectory,"animation-auto-expanded-"+debugSuffix+"-uia.json"),System.Text.Json.JsonSerializer.Serialize(root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Custom).Or(cf.ByControlType(ControlType.Text)).Or(cf.ByControlType(ControlType.Group)).Or(cf.ByControlType(ControlType.Button)).Or(cf.ByControlType(ControlType.Pane)))
                .Where(element=>!string.IsNullOrWhiteSpace(element.Name)).Select(element=>new{name=element.Name,controlType=element.ControlType.ToString(),automationId=element.AutomationId,className=element.ClassName,bounds=element.BoundingRectangle,offscreen=element.IsOffscreen,expandCollapse=element.Patterns.ExpandCollapse.IsSupported}).ToArray(),new System.Text.Json.JsonSerializerOptions{WriteIndented=true}));
        }
        var openButton=TryFind(()=>root.FindFirstDescendant(cf=>cf.ByAutomationId("BehaviorActionEditor"))
            ??root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Button)).FirstOrDefault(button=>button.Name.Contains("动画",StringComparison.Ordinal)&&button.Name.Contains("编辑",StringComparison.Ordinal)),3000);
        Console.WriteLine("T-ANIMATION-AUTO: invoking real animation editor command");
        NativeInput.Activate(designerHandle);
        if(openButton is not null)
        {
            if(openButton.Patterns.Invoke.IsSupported)UiSession.Invoke(openButton);else Click(openButton);
        }
        else
        {
            // The visible button inside this WPF DataTemplate is omitted from UIA on this build.
            NativeInput.Click(NativeInput.ScaleWindowPoint(designerHandle,1008,247,1280,720),120,70,120);
        }
        return UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.Title=="CharacterSwapAsSource"||window.Title.Contains("动画编辑器",StringComparison.Ordinal)),"animation graph editor window",10000);

        void Click(AutomationElement element)
        {
            var bounds=element.BoundingRectangle;var window=NativeInput.WindowBounds(designerHandle);
            var center=new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2);
            if(bounds.Width<=0||bounds.Height<=0||element.IsOffscreen||!window.Contains(center))
                throw new InvalidOperationException("Designer click target is outside the visible window: "+element.Name+" "+bounds);
            NativeInput.Click(center,120,60,120);
        }
        void ClickTab(string name)
        {
            root=Root();var window=NativeInput.WindowBounds(designerHandle);
            var tab=root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text)).Where(text=>text.Name.Trim()==name)
                .Where(text=>text.BoundingRectangle.Top>=window.Top&&text.BoundingRectangle.Top<window.Top+110)
                .OrderBy(text=>text.BoundingRectangle.Left).FirstOrDefault()
                ??throw new InvalidOperationException("Designer tab text is not accessible: "+name);
            NativeInput.Activate(designerHandle);Click(tab);
        }
        void ScrollToEnd(AutomationElement scrollViewer,string description)
        {
            if(!scrollViewer.Patterns.Scroll.IsSupported)throw new NotSupportedException(description+" has no UIA ScrollPattern");
            for(var attempt=0;attempt<30;attempt++)
            {
                var pattern=scrollViewer.Patterns.Scroll.Pattern;
                if(pattern.VerticalScrollPercent>=100)break;
                pattern.Scroll(ScrollAmount.NoAmount,ScrollAmount.LargeIncrement);
                Thread.Sleep(100);
                root=Root();
                scrollViewer=Find("PropertyPanelScrollViewer");
            }
        }
        AutomationElement Root()
        {
            Exception? last=null;
            for(var attempt=0;attempt<10;attempt++)
            {
                try { return automation.FromHandle(designerHandle); }
                catch(Exception exception) { last=exception;Thread.Sleep(350); }
            }
            throw new TimeoutException("Could not attach to the Designer UIA tree",last);
        }
        static T? TryFind<T>(Func<T?> read,int timeoutMs) where T:class
        {
            var clock=System.Diagnostics.Stopwatch.StartNew();
            while(clock.ElapsedMilliseconds<timeoutMs){var value=read();if(value is not null)return value;Thread.Sleep(100);}
            return null;
        }
    }

    public static void Run(int pid, long hwnd, string output,bool builtinLayoutVerified=false)
    {
        if(!builtinLayoutVerified)
            using(var ui=new UiSession(pid))ui.RequireBuiltInLayoutActive();
        var target = new IntPtr(hwnd);
        // The native animation editor window is currently 1280x760. Its responsive
        // WPF regions do not scale uniformly from the old 1920x1080 reference.
        Point P(double x,double y)=>NativeInput.ScaleWindowPoint(target,x,y,1280,760);

        try
        {
        NativeInput.MovePreservingSize(target,Point.Empty);
        NativeInput.Activate(target);
        using var recording = new Recording(output,"h264_nvenc",windows:[hwnd]);
        recording.Mark("scenario", new { takeId = Path.GetFileNameWithoutExtension(output), shotIds = new[] { "S29", "S30", "S31", "S32" }, window = "FrontedBehaviorAnimationEditorWindow", action = "show the built-in graph, drag a Delay node onto the canvas, connect a real flow port, then run the native animation preview" });
        Thread.Sleep(1200);

        // The graph opens with the Delay catalog item in the third row.
        var delayCatalogItem = P(118, 365);
        var nodeDrop = P(740, 280);
        NativeInput.Move(delayCatalogItem, 600);
        Thread.Sleep(300);
        recording.Mark("node-drag-start", new { catalogItem = "延迟" });
        NativeInput.Drag([delayCatalogItem,P(310,391),P(560,398),P(820,403),nodeDrop],1600);
        recording.Mark("node-drag-end", new { canvas = new { x = nodeDrop.X, y = nodeDrop.Y } });
        Thread.Sleep(500);
        if(Environment.GetEnvironmentVariable("PROMOCAPTURE_DIAGNOSTICS")=="1")
        {
            var debugDirectory=Path.GetFullPath(".capture");Directory.CreateDirectory(debugDirectory);
            NativeInput.SaveWgcScreenshot(target,Path.Combine(debugDirectory,"animation-node-drop-"+DateTimeOffset.Now.ToString("yyyyMMddHHmmssfff",System.Globalization.CultureInfo.InvariantCulture)+".png"));
        }

        // Connect Parallel.Branch2 to the newly placed Delay.In port.
        var outputPort = P(614, 197);
        var inputPort = P(657, 319);
        NativeInput.Move(outputPort, 600);
        Thread.Sleep(350);
        recording.Mark("connection-drag-start", new { source = "Parallel.Branch2" });
        NativeInput.Drag([outputPort,P(710,253),P(815,320),P(922,382),inputPort],1600);
        recording.Mark("connection-drag-end", new { target = "Delay.In" });
        Thread.Sleep(700);

        NativeInput.Click(P(363,111),450,160,500); // Run Preview
        recording.Mark("preview-start", new { command = "PreviewStartCommand" });
        Thread.Sleep(4500);
        NativeInput.Click(P(449,111),300,100,250); // Stop Preview
        recording.Mark("preview-stop", new { command = "PreviewStopCommand" });
        NativeInput.Move(new Point(1160, 1000), 500);
        Thread.Sleep(1200);
        }
        finally
        {
            if(NativeInput.Windows(pid).Any(window=>window.Handle==hwnd))
                CloseAnimationEditor(pid,target);
            var designer=NativeInput.Windows(pid).SingleOrDefault(window=>window.Title=="前台编辑器");
            if(designer is not null)DesignerScenario.CloseAndDiscard(pid,designer.Handle);
        }
    }

    private static void CloseAnimationEditor(int pid,IntPtr hwnd)
    {
        using(var automation=new UIA3Automation())
        {
            var root=automation.FromHandle(hwnd);
            var close=root.FindFirstDescendant(cf=>cf.ByAutomationId("ExitButton").And(cf.ByControlType(ControlType.Button)))
                ??throw new InvalidOperationException("Animation editor close button is inaccessible");
            if(close.Patterns.Invoke.IsSupported)UiSession.Invoke(close);
            else
            {
                var bounds=close.BoundingRectangle;NativeInput.Activate(hwnd);
                NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),150,80,150);
            }
        }
        var prompt=UiSession.Wait(()=>
        {
            var windows=NativeInput.Windows(pid);
            if(windows.All(window=>window.Handle!=hwnd.ToInt64()))return new NativeInput.WindowInfo(0,pid,"__closed__","");
            return windows.SingleOrDefault(window=>window.Title is "动画编辑器" or "未保存的修改");
        },"animation editor close response",5000);
        if(prompt.Title=="__closed__")return;
        using(var automation=new UIA3Automation())
        {
            var root=automation.FromHandle(new IntPtr(prompt.Handle));
            var discard=root.FindFirstDescendant(cf=>cf.ByName("放弃修改").And(cf.ByControlType(ControlType.Button)))
                ??throw new InvalidOperationException("Animation editor discard button is inaccessible");
            if(discard.Patterns.Invoke.IsSupported)UiSession.Invoke(discard);
            else
            {
                var bounds=discard.BoundingRectangle;NativeInput.Activate(new IntPtr(prompt.Handle));
                NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),150,80,150);
            }
        }
        UiSession.Wait(()=>NativeInput.Windows(pid).All(window=>window.Handle!=hwnd.ToInt64()&&window.Handle!=prompt.Handle)?new object():null,"animation graph edits discarded",5000);
    }
}
