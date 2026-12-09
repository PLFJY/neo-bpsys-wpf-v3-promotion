using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfApplication = System.Windows.Application;
using WpfBrushes = System.Windows.Media.Brushes;

namespace PromoCapture;

internal static class SmartBpVideoSourceWindow
{
    [STAThread]
    public static int Run(string video,string seek,string title,string marker)
    {
        if(!File.Exists(video))throw new FileNotFoundException("Video source missing",video);
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(marker))!);
        var start=TimeSpan.FromSeconds(double.Parse(seek,System.Globalization.CultureInfo.InvariantCulture));
        var app=new WpfApplication{ShutdownMode=ShutdownMode.OnMainWindowClose};
        var media=new MediaElement
        {
            Source=new Uri(Path.GetFullPath(video)),
            LoadedBehavior=MediaState.Manual,
            UnloadedBehavior=MediaState.Stop,
            Stretch=Stretch.Uniform,
            Volume=0,
            ScrubbingEnabled=true,
        };
        var window=new Window
        {
            Title=title,
            // Preserve the source video at its native 1920×1080 size so the
            // SmartBP WGC region mapping sees the same geometry as the game.
            Width=1920,
            Height=1080,
            Left=0,
            Top=0,
            WindowStyle=WindowStyle.None,
            ResizeMode=ResizeMode.NoResize,
            ShowInTaskbar=true,
            ShowActivated=false,
            Background=WpfBrushes.Black,
            Content=media
        };
        media.MediaOpened+=(_,_)=>
        {
            media.Position=start;
            media.Play();
            File.WriteAllText(marker,System.Text.Json.JsonSerializer.Serialize(new{opened=true,duration=media.NaturalDuration.HasTimeSpan?(double?)media.NaturalDuration.TimeSpan.TotalSeconds:null,seek=start.TotalSeconds}));
        };
        media.MediaFailed+=(_,eventArgs)=>File.WriteAllText(marker,System.Text.Json.JsonSerializer.Serialize(new{opened=false,error=eventArgs.ErrorException?.ToString()}));
        window.Loaded+=(_,_)=>media.Play();
        window.Closed+=(_,_)=>media.Stop();
        app.Run(window);
        return 0;
    }
}
