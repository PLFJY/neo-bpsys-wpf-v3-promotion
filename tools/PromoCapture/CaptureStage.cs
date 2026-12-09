namespace PromoCapture;

/// <summary>Opaque capture backing behind the transparent output, scoped to a take.</summary>
internal sealed class CaptureStage : IDisposable
{
    private readonly IntPtr backend,front;
    private readonly bool backendTopmost,frontTopmost;
    private readonly Thread? thread;
    private Form? matte;
    private bool staged;
    private readonly ManualResetEventSlim ready=new();
    public CaptureStage(IntPtr backend,IntPtr front,Rectangle? frontBounds=null)
    {
        this.backend=backend;this.front=front;
        if(Environment.GetEnvironmentVariable("PROMOCAPTURE_TRACE_ONLY")=="1")return;
        backendTopmost=NativeInput.IsTopmost(backend);frontTopmost=NativeInput.IsTopmost(front);
        thread=new Thread(()=> {
            matte=new Form{Text="PromoCapture opaque backing",FormBorderStyle=FormBorderStyle.None,BackColor=Color.Black,ShowInTaskbar=false,TopMost=true,StartPosition=FormStartPosition.Manual,Bounds=new Rectangle(1200,0,720,1080)};
            matte.Shown+=(_,_)=>ready.Set();
            System.Windows.Forms.Application.Run(matte);
        }){IsBackground=true};
        thread.SetApartmentState(ApartmentState.STA);thread.Start();
        if(!ready.Wait(5000))throw new TimeoutException("Capture backing did not appear");
        NativeInput.Place(backend,new Rectangle(0,0,1200,1080));NativeInput.Place(front,frontBounds??new Rectangle(1200,0,720,405));
        NativeInput.Topmost(front,true);NativeInput.Topmost(backend,true);
        NativeInput.Activate(backend);
        staged=true;
    }
    public void Dispose()
    {
        if(!staged)return;
        NativeInput.Topmost(backend,backendTopmost);NativeInput.Topmost(front,frontTopmost);
        if(matte is {IsDisposed:false})matte.Invoke(new Action(()=>matte.Close()));
        thread!.Join(2000);ready.Dispose();
    }
}
