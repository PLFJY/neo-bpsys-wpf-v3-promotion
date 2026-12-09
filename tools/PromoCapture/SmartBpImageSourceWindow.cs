using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WpfApplication = System.Windows.Application;
using WpfBrushes = System.Windows.Media.Brushes;

namespace PromoCapture;

internal static class SmartBpImageSourceWindow
{
    [STAThread]
    public static int Run(string imagePath,string title)
    {
        if(!File.Exists(imagePath))throw new FileNotFoundException("Image source missing",imagePath);
        var bitmap=new BitmapImage();
        bitmap.BeginInit();
        bitmap.UriSource=new Uri(Path.GetFullPath(imagePath));
        bitmap.CacheOption=BitmapCacheOption.OnLoad;
        bitmap.EndInit();
        bitmap.Freeze();
        var image=new System.Windows.Controls.Image{Source=bitmap,Stretch=Stretch.Uniform};
        var window=new Window
        {
            Title=title,
            Width=1920,
            Height=1080,
            Left=0,
            Top=0,
            WindowStyle=WindowStyle.None,
            ResizeMode=ResizeMode.NoResize,
            ShowInTaskbar=true,
            ShowActivated=false,
            Background=WpfBrushes.Black,
            Content=image
        };
        var app=new WpfApplication{ShutdownMode=ShutdownMode.OnMainWindowClose};
        app.Run(window);
        return 0;
    }
}
