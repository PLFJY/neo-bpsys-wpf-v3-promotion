using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace PromoCapture;

/// <summary>Precise physical input with deterministic timing, without random jitter.</summary>
internal static class NativeInput
{
    [StructLayout(LayoutKind.Sequential)] private struct MouseData { public int X, Y; public uint Data, Flags, Time; public UIntPtr Extra; }
    [StructLayout(LayoutKind.Sequential)] private struct KeyData { public ushort Key, Scan; public uint Flags, Time; public UIntPtr Extra; }
    [StructLayout(LayoutKind.Explicit)] private struct InputData { [FieldOffset(0)] public MouseData Mouse; [FieldOffset(0)] public KeyData Key; }
    [StructLayout(LayoutKind.Sequential)] private struct Input { public uint Type; public InputData Data; }
    [DllImport("user32.dll", SetLastError=true)] private static extern uint SendInput(uint count, Input[] inputs, int size);
    [DllImport("user32.dll")] private static extern bool GetCursorPos(out Point point);
    [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int key);
    [StructLayout(LayoutKind.Sequential)] private struct CursorInfo { public int Size,Flags; public IntPtr Cursor; public Point Position; }
    [DllImport("user32.dll",SetLastError=true)] private static extern bool GetCursorInfo(ref CursorInfo info);
    [DllImport("user32.dll")] private static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool MoveWindow(IntPtr hwnd, int x, int y, int width, int height, bool repaint);
    [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hwnd, int command);
    [DllImport("user32.dll")] private static extern bool SetProcessDpiAwarenessContext(IntPtr context);
    private delegate bool EnumWindowCallback(IntPtr hwnd,IntPtr parameter);
    [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowCallback callback,IntPtr parameter);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] private static extern int GetWindowText(IntPtr hwnd,StringBuilder text,int capacity);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] private static extern int GetClassName(IntPtr hwnd,StringBuilder text,int capacity);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();
    [DllImport("user32.dll")] private static extern bool AttachThreadInput(uint from,uint to,bool attach);
    [StructLayout(LayoutKind.Sequential)] private struct NativeRect { public int Left,Top,Right,Bottom; }
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hwnd,out NativeRect rect);
    [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr hwnd,out NativeRect rect);
    [DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr hwnd,ref Point point);
    [DllImport("user32.dll")] private static extern uint GetDpiForWindow(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern uint GetDpiForSystem();
    [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hwnd,IntPtr insertAfter,int x,int y,int width,int height,uint flags);
    [DllImport("user32.dll")] private static extern IntPtr WindowFromPoint(Point point);
    [DllImport("user32.dll")] private static extern bool RedrawWindow(IntPtr hwnd,IntPtr updateRect,IntPtr updateRegion,uint flags);
    [DllImport("dwmapi.dll")] private static extern int DwmFlush();
    [DllImport("user32.dll")] private static extern IntPtr GetAncestor(IntPtr hwnd,uint flags);
    [DllImport("user32.dll",EntryPoint="GetWindowLongPtrW")] private static extern IntPtr GetWindowLongPtr(IntPtr hwnd,int index);
    public static bool IsTopmost(IntPtr hwnd)=>(GetWindowLongPtr(hwnd,-20).ToInt64()&8)!=0;
    public static void Topmost(IntPtr hwnd,bool value)=>SetWindowPos(hwnd,new IntPtr(value?-1:-2),0,0,0,0,0x1|0x2|0x10);
    public static object CaptureWindowStatus(long hwnd)
    {
        var handle=new IntPtr(hwnd);var style=(uint)GetWindowLongPtr(handle,-16).ToInt64();var exStyle=(uint)GetWindowLongPtr(handle,-20).ToInt64();
        GetWindowThreadProcessId(handle,out var owner);var title=new StringBuilder(1024);var cls=new StringBuilder(256);GetWindowText(handle,title,title.Capacity);GetClassName(handle,cls,cls.Capacity);
        return new{hwnd,title=title.ToString(),className=cls.ToString(),ownerPid=owner,visible=IsWindowVisible(handle),root=GetAncestor(handle,2).ToInt64(),style=$"0x{style:X8}",extendedStyle=$"0x{exStyle:X8}",disabled=(style&0x08000000)!=0,toolWindow=(exStyle&0x00000080)!=0};
    }

    public record WindowInfo(long Handle,int ProcessId,string Title,string ClassName);
    public static IReadOnlyList<WindowInfo> Windows(int pid)
    {
        var result=new List<WindowInfo>();
        EnumWindows((handle,_)=> {
            GetWindowThreadProcessId(handle,out var owner);
            if(owner==pid && IsWindowVisible(handle)) {
                var title=new StringBuilder(1024);var cls=new StringBuilder(256);
                GetWindowText(handle,title,title.Capacity);GetClassName(handle,cls,cls.Capacity);
                result.Add(new(handle.ToInt64(),pid,title.ToString(),cls.ToString()));
            }
            return true;
        },IntPtr.Zero);
        return result;
    }
    public static void RequireForeground(int pid)
    {
        GetWindowThreadProcessId(GetForegroundWindow(),out var owner);
        if(owner!=pid) throw new InvalidOperationException("Input focus belongs to another process");
    }
    public static WindowInfo Foreground()
    {
        var hwnd=GetForegroundWindow();GetWindowThreadProcessId(hwnd,out var pid);
        var title=new StringBuilder(1024);var cls=new StringBuilder(256);
        GetWindowText(hwnd,title,title.Capacity);GetClassName(hwnd,cls,cls.Capacity);
        return new(hwnd.ToInt64(),(int)pid,title.ToString(),cls.ToString());
    }

    public static void EnablePhysicalPixels() => SetProcessDpiAwarenessContext(new IntPtr(-4));
    public static void Activate(IntPtr hwnd)
    {
        ShowWindow(hwnd,9);
        if(GetForegroundWindow()==hwnd)return;
        SetForegroundWindow(hwnd);Thread.Sleep(100);
        if(GetForegroundWindow()==hwnd)return;
        // An explicit synthetic Alt press is the standard input path Windows
        // permits before a foreground switch; no registry/system policy change.
        Chord(0x12);SetForegroundWindow(hwnd);Thread.Sleep(100);
        if(GetForegroundWindow()==hwnd)return;
        var foregroundThread=GetWindowThreadProcessId(GetForegroundWindow(),out _);
        var currentThread=GetCurrentThreadId();
        var attached=AttachThreadInput(currentThread,foregroundThread,true);
        try { SetForegroundWindow(hwnd);Thread.Sleep(100); }
        finally { if(attached)AttachThreadInput(currentThread,foregroundThread,false); }
        if(GetForegroundWindow()!=hwnd)
        {
            // Physical activation fallback: only click a title-bar point after
            // the Win32 hit-test proves it belongs to this exact target.
            SetWindowPos(hwnd,IntPtr.Zero,0,0,0,0,0x1|0x2|0x10);
            if(GetWindowRect(hwnd,out var rect))
            {
                var point=new Point(rect.Left+(rect.Right-rect.Left)*2/5,rect.Top+15);
                if(GetAncestor(WindowFromPoint(point),2)==hwnd)Click(point,250,50,100);
            }
        }
        if(GetForegroundWindow()!=hwnd)throw new InvalidOperationException("Could not activate target window; input target was not acquired");
    }
    public static void Place(IntPtr hwnd, Rectangle bounds) { ShowWindow(hwnd,9);if (!MoveWindow(hwnd,bounds.X,bounds.Y,bounds.Width,bounds.Height,true)) throw new InvalidOperationException("MoveWindow failed"); }
    public static void MovePreservingSize(IntPtr hwnd,Point location)
    {
        ShowWindow(hwnd,9);
        if(!SetWindowPos(hwnd,IntPtr.Zero,location.X,location.Y,0,0,0x0001|0x0004|0x0010|0x0040))
            throw new InvalidOperationException("Could not move window without resizing it");
    }
    public static void RefreshWindow(IntPtr hwnd)
    {
        RedrawWindow(hwnd,IntPtr.Zero,IntPtr.Zero,0x0001|0x0080|0x0100);
        _=DwmFlush();
    }
    public static Rectangle WindowBounds(IntPtr hwnd)
    {
        if(!GetWindowRect(hwnd,out var rect))throw new InvalidOperationException("GetWindowRect failed");
        return Rectangle.FromLTRB(rect.Left,rect.Top,rect.Right,rect.Bottom);
    }
    public static Point ScaleWindowPoint(IntPtr hwnd,double referenceX,double referenceY,double referenceWidth,double referenceHeight)
    {
        if(referenceWidth<=0||referenceHeight<=0)throw new ArgumentOutOfRangeException(nameof(referenceWidth));
        var bounds=WindowBounds(hwnd);
        return new Point(bounds.Left+(int)Math.Round(referenceX*bounds.Width/referenceWidth),bounds.Top+(int)Math.Round(referenceY*bounds.Height/referenceHeight));
    }
    public static void SaveWgcScreenshot(IntPtr hwnd,string output)
    {
        output=Path.GetFullPath(output);
        if(File.Exists(output))throw new IOException("Screenshot output already exists: "+output);
        Directory.CreateDirectory(Path.GetDirectoryName(output)!);
        var start=new ProcessStartInfo("ffmpeg"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true};
        foreach(var arg in new[]{"-hide_banner","-loglevel","error","-f","lavfi","-i",$"gfxcapture=hwnd={hwnd.ToInt64()}:max_framerate=60:capture_cursor=0:output_fmt=bgra","-vf","hwdownload,format=bgra","-frames:v","1","-y",output})start.ArgumentList.Add(arg);
        using var process=Process.Start(start)??throw new InvalidOperationException("FFmpeg WGC screenshot did not start");
        var logTask=process.StandardError.ReadToEndAsync();
        using var cancellation=new CancellationTokenSource();
        var refresh=Task.Run(()=>{while(!cancellation.IsCancellationRequested)RefreshWindow(hwnd);},cancellation.Token);
        try
        {
            if(!process.WaitForExit(15000)){process.Kill();throw new TimeoutException("WGC screenshot did not receive a frame; HWND="+hwnd);}
            var log=logTask.GetAwaiter().GetResult();
            if(process.ExitCode!=0||!File.Exists(output)||new FileInfo(output).Length==0)throw new InvalidOperationException("WGC screenshot failed: "+log);
        }
        finally
        {
            cancellation.Cancel();
            try{refresh.GetAwaiter().GetResult();}catch(OperationCanceledException){}
        }
    }
    public static Rectangle ClientBoundsOnScreen(IntPtr hwnd)
    {
        if(!GetClientRect(hwnd,out var client))throw new InvalidOperationException("GetClientRect failed");
        var origin=new Point(client.Left,client.Top);
        if(!ClientToScreen(hwnd,ref origin))throw new InvalidOperationException("ClientToScreen failed");
        return new Rectangle(origin.X,origin.Y,client.Right-client.Left,client.Bottom-client.Top);
    }
    public static CursorSample ReadCursorSample(IntPtr targetWindow)
    {
        GetCursorPos(out var position);
        var info=new CursorInfo{Size=Marshal.SizeOf<CursorInfo>()};
        var cursor=GetCursorInfo(ref info)?info.Cursor:IntPtr.Zero;
        var buttons=(GetAsyncKeyState(0x01)<0?1:0)|(GetAsyncKeyState(0x02)<0?2:0)|(GetAsyncKeyState(0x04)<0?4:0);
        var bounds=targetWindow==IntPtr.Zero?Screen.AllScreens.FirstOrDefault()?.Bounds??Rectangle.Empty:ClientBoundsOnScreen(targetWindow);
        var foreground=GetForegroundWindow();
        var inside=bounds.Contains(position);
        return new(position.X,position.Y,buttons,cursor.ToInt64(),bounds.X,bounds.Y,bounds.Width,bounds.Height,inside,foreground.ToInt64());
    }
    public static uint DpiForWindow(IntPtr hwnd)=>hwnd==IntPtr.Zero?GetDpiForSystem():GetDpiForWindow(hwnd);
    public static event Action<PointerAction>? PointerActionRecorded;
    public static void ReportUiAction(string action,IntPtr targetWindow,AutomationTarget? target=null)=>ReportPointerAction(action,null,null,targetWindow,target);
    private static void ReportPointerAction(string action,string? button,int? delta,IntPtr? targetWindow=null,AutomationTarget? target=null)
    {
        GetCursorPos(out var position);
        var eventWindow=targetWindow??new IntPtr(Foreground().Handle);
        PointerActionRecorded?.Invoke(new(Stopwatch.GetTimestamp(),action,button,delta,position.X,position.Y,eventWindow.ToInt64(),target));
    }

    public static void Move(Point target, int milliseconds=500, string easing="smooth")
    {
        if (milliseconds < 0 || milliseconds > 60000) throw new ArgumentOutOfRangeException(nameof(milliseconds));
        if (easing is not ("smooth" or "linear" or "easeInOutCubic")) throw new ArgumentException("Unknown easing");
        GetCursorPos(out var from);
        var clock=Stopwatch.StartNew();
        while(clock.ElapsedMilliseconds < milliseconds)
        {
            var t=(double)clock.ElapsedMilliseconds/milliseconds;
            var k=easing switch { "linear"=>t, "easeInOutCubic"=>t<.5?4*t*t*t:1-Math.Pow(-2*t+2,3)/2, _=>t*t*(3-2*t) };
            SetCursorPos((int)Math.Round(from.X+(target.X-from.X)*k),(int)Math.Round(from.Y+(target.Y-from.Y)*k));
            Thread.Sleep(8);
        }
        if (!SetCursorPos(target.X,target.Y)) throw new InvalidOperationException("SetCursorPos failed");
    }

    public static void Click(Point point, int travelMs=500, int beforeMs=160, int afterMs=220, bool twice=false)
    {
        Move(point,travelMs); Thread.Sleep(beforeMs); Mouse(0x2); Thread.Sleep(65); Mouse(0x4);
        if(twice) { Thread.Sleep(90); Mouse(0x2); Thread.Sleep(65); Mouse(0x4); }
        ReportPointerAction(twice?"double-click":"click","left",null);
        Thread.Sleep(afterMs);
    }

    public static void Drag(IReadOnlyList<Point> path, int durationMs=1200)
    {
        if(path.Count<2) throw new ArgumentException("Drag needs at least two points");
        Move(path[0]); Thread.Sleep(180); Mouse(0x2);
        ReportPointerAction("drag-start","left",null);
        try { for(var i=1;i<path.Count;i++) Move(path[i], durationMs/(path.Count-1), "linear"); Thread.Sleep(120); }
        finally { Mouse(0x4);ReportPointerAction("drag-end","left",null); }
        Thread.Sleep(220);
    }

    public static void Scroll(int delta) { Mouse(0x800,unchecked((uint)delta));ReportPointerAction("wheel",null,delta); }
    public static void Text(string text) { foreach(var c in text) { Key(0,c,4); Key(0,c,6); Thread.Sleep(25); } }
    public static void Chord(params ushort[] keys)
    {
        try { foreach(var key in keys) Key(key,0,0); Thread.Sleep(70); }
        finally { foreach(var key in keys.Reverse()) Key(key,0,2); }
    }
    private static void Mouse(uint flags,uint data=0)
    {
        Send(new Input { Type=0,Data=new InputData { Mouse=new MouseData { Flags=flags,Data=data } } });
        var (action,button)=flags switch
        {
            0x2=>("button-down","left"),0x4=>("button-up","left"),
            0x8=>("button-down","right"),0x10=>("button-up","right"),
            0x20=>("button-down","middle"),0x40=>("button-up","middle"),
            _=>(string.Empty,(string?)null)
        };
        if(action.Length>0)ReportPointerAction(action,button,null);
    }
    private static void Key(ushort key,ushort scan,uint flags) => Send(new Input { Type=1,Data=new InputData { Key=new KeyData { Key=key,Scan=scan,Flags=flags } } });
    private static void Send(Input input) { if(SendInput(1,[input],Marshal.SizeOf<Input>())!=1) throw new InvalidOperationException("SendInput failed: "+Marshal.GetLastWin32Error()); }
}

internal sealed record CursorSample(int ScreenX,int ScreenY,int Buttons,long CursorHandle,int CaptureX,int CaptureY,int CaptureWidth,int CaptureHeight,bool InsideTarget,long ForegroundWindowHandle);
internal sealed record AutomationTarget(string? AutomationId,string? Name,string ControlType,string Bounds,int? Value);
internal sealed record PointerAction(long TimestampTicks,string Action,string? Button,int? Delta,int ScreenX,int ScreenY,long? TargetWindowHandle,AutomationTarget? Target);
