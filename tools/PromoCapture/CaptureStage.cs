namespace PromoCapture;

/// <summary>Stages native-size windows over a black matte for optional WGC monitor references; visually verify the composite.</summary>
internal sealed class CaptureStage : IDisposable
{
    private readonly IntPtr backend,front;
    private readonly Rectangle backendOriginalBounds,frontOriginalBounds;
    private readonly bool backendTopmost,frontTopmost;
    private readonly Thread? thread;
    private Form? matte;
    private bool staged;
    private readonly ManualResetEventSlim ready=new();
    public CaptureStage(IntPtr backend,IntPtr front,Rectangle? frontBounds=null)
    {
        this.backend=backend;this.front=front;
        if(Environment.GetEnvironmentVariable("PROMOCAPTURE_TRACE_ONLY")=="1")return;
        backendOriginalBounds=NativeInput.WindowBounds(backend);
        frontOriginalBounds=NativeInput.WindowBounds(front);
        backendTopmost=NativeInput.IsTopmost(backend);frontTopmost=NativeInput.IsTopmost(front);
        thread=new Thread(()=> {
            matte=new Form{Text="PromoCapture WGC matte",FormBorderStyle=FormBorderStyle.None,BackColor=Color.Black,ShowInTaskbar=false,TopMost=true,StartPosition=FormStartPosition.Manual,Bounds=Screen.AllScreens.First().Bounds};
            matte.Shown+=(_,_)=>ready.Set();
            System.Windows.Forms.Application.Run(matte);
        }){IsBackground=true};
        thread.SetApartmentState(ApartmentState.STA);thread.Start();
        if(!ready.Wait(5000))throw new TimeoutException("Capture backing did not appear");
        NativeInput.MovePreservingSize(backend,Point.Empty);
        NativeInput.MovePreservingSize(front,frontBounds?.Location??new Point(1200,0));
        NativeInput.Topmost(front,true);NativeInput.Topmost(backend,true);
        NativeInput.Activate(backend);
        staged=true;
    }
    public void Dispose()
    {
        if(!staged)return;
        NativeInput.MovePreservingSize(front,frontOriginalBounds.Location);
        NativeInput.MovePreservingSize(backend,backendOriginalBounds.Location);
        NativeInput.Topmost(backend,backendTopmost);NativeInput.Topmost(front,frontTopmost);
        if(matte is {IsDisposed:false})matte.Invoke(new Action(()=>matte.Close()));
        thread!.Join(2000);ready.Dispose();
    }
}
