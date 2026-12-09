namespace PromoCapture;

/// <summary>Hides unrelated desktop applications behind a black WGC monitor underlay.</summary>
internal sealed class StartupMatte : IDisposable
{
    private readonly Thread thread;
    private readonly ManualResetEventSlim ready=new();
    private Form? form;

    public StartupMatte()
    {
        var bounds=Screen.AllScreens.First().Bounds;
        thread=new Thread(()=>
        {
            form=new Form
            {
                Text="PromoCapture startup matte",
                FormBorderStyle=FormBorderStyle.None,
                BackColor=Color.Black,
                ShowInTaskbar=false,
                TopMost=true,
                StartPosition=FormStartPosition.Manual,
                Bounds=bounds
            };
            form.Shown+=(_,_)=>ready.Set();
            Application.Run(form);
        }){IsBackground=true};
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        if(!ready.Wait(5000))throw new TimeoutException("Startup WGC matte did not appear");
    }

    public Rectangle Bounds=>form?.Bounds??Rectangle.Empty;

    public void Dispose()
    {
        if(form is {IsDisposed:false})form.Invoke(new Action(()=>form.Close()));
        thread.Join(2000);
        ready.Dispose();
    }
}
