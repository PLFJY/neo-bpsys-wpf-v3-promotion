using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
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
        var control=Path.GetFullPath(marker)+".control";
        var statePath=Path.GetFullPath(marker)+".state";
        var isPlaying=false;
        DateTimeOffset? playbackStartedAtUtc=null;
        void PublishState()
        {
            var temporaryPath=statePath+".tmp";
            var duration=media.NaturalDuration.HasTimeSpan?(double?)media.NaturalDuration.TimeSpan.TotalSeconds:null;
            File.WriteAllText(temporaryPath,System.Text.Json.JsonSerializer.Serialize(new
            {
                state=isPlaying?"playing":"paused",
                playbackStartedAtUtc,
                observedAtUtc=DateTimeOffset.UtcNow,
                positionSeconds=media.Position.TotalSeconds,
                durationSeconds=duration
            }));
            File.Move(temporaryPath,statePath,true);
        }
        var playTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(50)};
        playTimer.Tick+=(_,_)=>
        {
            if(!File.Exists(control))return;
            var command=File.ReadAllText(control).Trim();
            if(command=="play")
            {
                File.Delete(control);
                media.Play();
                isPlaying=true;
                playbackStartedAtUtc=DateTimeOffset.UtcNow;
                PublishState();
            }
            else if(command=="pause"){media.Pause();isPlaying=false;PublishState();}
        };
        var stateTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(250)};
        stateTimer.Tick+=(_,_)=>PublishState();
        playTimer.Start();
        media.MediaOpened+=(_,_)=>
        {
            media.Position=start;
            media.Pause();
            isPlaying=false;
            File.WriteAllText(marker,System.Text.Json.JsonSerializer.Serialize(new{opened=true,duration=media.NaturalDuration.HasTimeSpan?(double?)media.NaturalDuration.TimeSpan.TotalSeconds:null,seek=start.TotalSeconds}));
            PublishState();
            stateTimer.Start();
        };
        media.MediaFailed+=(_,eventArgs)=>File.WriteAllText(marker,System.Text.Json.JsonSerializer.Serialize(new{opened=false,error=eventArgs.ErrorException?.ToString()}));
        window.Loaded+=(_,_)=>media.Play();
        media.MediaEnded+=(_,_)=>
        {
            isPlaying=false;
            PublishState();
        };
        window.Closed+=(_,_)=>{playTimer.Stop();stateTimer.Stop();media.Stop();};
        app.Run(window);
        return 0;
    }
}
