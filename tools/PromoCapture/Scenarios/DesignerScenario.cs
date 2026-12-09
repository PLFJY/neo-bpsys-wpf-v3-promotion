namespace PromoCapture.Scenarios;

/// <summary>Records one real canvas selection and geometry drag in Designer v3.</summary>
internal static class DesignerScenario
{
    public static void Run(int pid,long hwnd,string output)
    {
        var target=new IntPtr(hwnd);NativeInput.Place(target,new Rectangle(0,0,1280,720));NativeInput.Activate(target);
        using var recording=new Recording(output,true,"h264_nvenc","ddagrab",[hwnd]);
        recording.Mark("scenario",new{takeId="T-DESIGN",shotIds=new[]{"S31","S32"},window="FrontedDesignerWindow",action="drag bottom survivor card on design surface"});
        Thread.Sleep(1500);
        NativeInput.Move(new Point(315,505),500);Thread.Sleep(500);
        recording.Mark("drag-start",new{x=315,y=505});
        NativeInput.Drag([new Point(315,505),new Point(322,503),new Point(334,498),new Point(350,490)],1400);
        recording.Mark("drag-end",new{x=350,y=490});
        NativeInput.Move(new Point(1100,680),500);Thread.Sleep(2000);
    }
}
