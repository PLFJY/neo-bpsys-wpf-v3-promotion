namespace PromoCapture.Scenarios;

/// <summary>Records editing and previewing an existing real Designer v3 graph.</summary>
internal static class AnimationScenario
{
    public static void Run(int pid, long hwnd, string output)
    {
        var target = new IntPtr(hwnd);
        NativeInput.Place(target, new Rectangle(0, 0, 1920, 1080));
        NativeInput.Activate(target);

        using var recording = new Recording(output, true, "h264_nvenc", "ddagrab", [hwnd]);
        recording.Mark("scenario", new { takeId = "T-ANIMATION", shotIds = new[] { "S33", "S34" }, window = "FrontedBehaviorAnimationEditorWindow", action = "drag a Delay node onto the canvas, connect a real flow port, then run the native animation preview" });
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
}
