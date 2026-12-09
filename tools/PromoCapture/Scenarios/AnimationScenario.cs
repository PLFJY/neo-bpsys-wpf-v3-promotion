using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;

namespace PromoCapture.Scenarios;

/// <summary>Records editing and previewing an existing real Designer v3 graph.</summary>
internal static class AnimationScenario
{
    public static void Run(int pid, long hwnd, string output)
    {
        using(var ui=new UiSession(pid))ui.RequireBuiltInLayoutActive();
        var target = new IntPtr(hwnd);
        NativeInput.Place(target, new Rectangle(0, 0, 1920, 1080));
        NativeInput.Activate(target);

        try
        {
        using var recording = new Recording(output, true, "h264_nvenc", "ddagrab", [hwnd]);
        recording.Mark("scenario", new { takeId = "T-ANIMATION", shotIds = new[] { "S29", "S30", "S31", "S32" }, window = "FrontedBehaviorAnimationEditorWindow", action = "show the built-in graph, drag a Delay node onto the canvas, connect a real flow port, then run the native animation preview" });
        Thread.Sleep(1200);

        // The graph opens with the Delay catalog item in the third row.
        var delayCatalogItem = new Point(118, 387);
        var nodeDrop = new Point(1120, 405);
        NativeInput.Move(delayCatalogItem, 600);
        Thread.Sleep(300);
        recording.Mark("node-drag-start", new { catalogItem = "延迟" });
        NativeInput.Drag([delayCatalogItem, new Point(310, 391), new Point(560, 398), new Point(820, 403), nodeDrop], 1600);
        recording.Mark("node-drag-end", new { canvas = new { x = nodeDrop.X, y = nodeDrop.Y } });
        Thread.Sleep(500);

        // Connect Parallel.Branch2 to the newly placed Delay.In port.
        var outputPort = new Point(614, 197);
        var inputPort = new Point(1037, 444);
        NativeInput.Move(outputPort, 600);
        Thread.Sleep(350);
        recording.Mark("connection-drag-start", new { source = "Parallel.Branch2" });
        NativeInput.Drag([outputPort, new Point(710, 253), new Point(815, 320), new Point(922, 382), inputPort], 1600);
        recording.Mark("connection-drag-end", new { target = "Delay.In" });
        Thread.Sleep(700);

        NativeInput.Click(new Point(363, 113), 450, 160, 500); // Run Preview
        recording.Mark("preview-start", new { command = "PreviewStartCommand" });
        Thread.Sleep(4500);
        NativeInput.Click(new Point(449, 113), 300, 100, 250); // Stop Preview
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
            if(close.Patterns.Invoke.IsSupported)close.Patterns.Invoke.Pattern.Invoke();
            else
            {
                var bounds=close.BoundingRectangle;NativeInput.Activate(hwnd);
                NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),150,80,150);
            }
        }
        var prompt=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.Title=="动画编辑器"),"animation editor close prompt",5000);
        using(var automation=new UIA3Automation())
        {
            var root=automation.FromHandle(new IntPtr(prompt.Handle));
            var discard=root.FindFirstDescendant(cf=>cf.ByName("放弃修改").And(cf.ByControlType(ControlType.Button)))
                ??throw new InvalidOperationException("Animation editor discard button is inaccessible");
            if(discard.Patterns.Invoke.IsSupported)discard.Patterns.Invoke.Pattern.Invoke();
            else
            {
                var bounds=discard.BoundingRectangle;NativeInput.Activate(new IntPtr(prompt.Handle));
                NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),150,80,150);
            }
        }
        UiSession.Wait(()=>NativeInput.Windows(pid).All(window=>window.Handle!=hwnd.ToInt64()&&window.Handle!=prompt.Handle)?new object():null,"animation graph edits discarded",5000);
    }
}
