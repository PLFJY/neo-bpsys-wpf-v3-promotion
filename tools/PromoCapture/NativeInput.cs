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
        Thread.Sleep(afterMs);
    }

    public static void Drag(IReadOnlyList<Point> path, int durationMs=1200)
    {
        if(path.Count<2) throw new ArgumentException("Drag needs at least two points");
        Move(path[0]); Thread.Sleep(180); Mouse(0x2);
        try { for(var i=1;i<path.Count;i++) Move(path[i], durationMs/(path.Count-1), "linear"); Thread.Sleep(120); }
        finally { Mouse(0x4); }
        Thread.Sleep(220);
    }

    public static void Scroll(int delta) => Mouse(0x800,unchecked((uint)delta));
    public static void Text(string text) { foreach(var c in text) { Key(0,c,4); Key(0,c,6); Thread.Sleep(25); } }
    public static void Chord(params ushort[] keys)
    {
        try { foreach(var key in keys) Key(key,0,0); Thread.Sleep(70); }
        finally { foreach(var key in keys.Reverse()) Key(key,0,2); }
    }
    private static void Mouse(uint flags,uint data=0) => Send(new Input { Type=0,Data=new InputData { Mouse=new MouseData { Flags=flags,Data=data } } });
    private static void Key(ushort key,ushort scan,uint flags) => Send(new Input { Type=1,Data=new InputData { Key=new KeyData { Key=key,Scan=scan,Flags=flags } } });
    private static void Send(Input input) { if(SendInput(1,[input],Marshal.SizeOf<Input>())!=1) throw new InvalidOperationException("SendInput failed: "+Marshal.GetLastWin32Error()); }
}
