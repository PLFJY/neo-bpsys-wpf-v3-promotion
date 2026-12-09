using System.IO;
using System.IO.Pipes;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using neo_bpsys_wpf.Core.Abstractions;
using neo_bpsys_wpf.Core.Abstractions.Services;
using neo_bpsys_wpf.Services.SmartBpModule;

namespace PromoCapture.Bridge;

/// <summary>Development-only bridge activated exclusively by an isolated capture launch.</summary>
public sealed class Entry : PluginBase
{
    /// <summary>Registers the local pipe worker only when a capture root is present.</summary>
    public override void Initialize(HostBuilderContext context,IServiceCollection services)
    {
        if(Environment.GetEnvironmentVariable("NEO_PROMO_DATA_ROOT") is not null)
            services.AddHostedService<BridgeWorker>();
    }
}

internal sealed class BridgeWorker(ISharedDataService shared,IGameGuidanceService guidance,ICharacterSelectionService selection,IMatchScoreService score,IFrontedLayoutPackageImporter packageImporter,IFrontedLayoutPackageManager packageManager,IFrontedWindowService frontedWindows,SmartBpModuleManager smartBp) : BackgroundService
{
    private static readonly JsonSerializerOptions Json=new(){WriteIndented=false};
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var root=Path.GetFullPath(Environment.GetEnvironmentVariable("NEO_PROMO_DATA_ROOT")!);
        var pipeName="neo-promo-"+Guid.NewGuid().ToString("N");
        var token=Guid.NewGuid().ToString("N");
        Directory.CreateDirectory(root);
        await File.WriteAllTextAsync(Path.Combine(root,"bridge.json"),JsonSerializer.Serialize(new{pipeName,token,pid=Environment.ProcessId}),stoppingToken);
        while(!stoppingToken.IsCancellationRequested)
        {
            await using var pipe=new NamedPipeServerStream(pipeName,PipeDirection.InOut,1,PipeTransmissionMode.Byte,PipeOptions.Asynchronous|PipeOptions.CurrentUserOnly);
            await pipe.WaitForConnectionAsync(stoppingToken);
            using var reader=new StreamReader(pipe,leaveOpen:true);
            await using var writer=new StreamWriter(pipe,leaveOpen:true){AutoFlush=true};
            try
            {
                var line=await reader.ReadLineAsync(stoppingToken)??throw new IOException("Empty request");
                using var request=JsonDocument.Parse(line);
                if(request.RootElement.GetProperty("token").GetString()!=token)throw new UnauthorizedAccessException("Bridge token mismatch");
                var operation=request.RootElement.GetProperty("op").GetString();
                var arg=request.RootElement.TryGetProperty("arg",out var a)?a.GetString():null;
                var result=await Application.Current.Dispatcher.InvokeAsync(async()=>await Dispatch(operation,arg));
                await writer.WriteLineAsync(JsonSerializer.Serialize(new{ok=true,result=await result},Json));
            }
            catch(Exception error){await writer.WriteLineAsync(JsonSerializer.Serialize(new{ok=false,error=error.ToString()},Json));}
        }
    }

    private async Task<object> Dispatch(string? operation,string? arg)
    {
        switch(operation)
        {
            case "snapshot":
                var runtime=guidance.GetRuntimeSnapshot();
                return new { progress=shared.CurrentGame.GameProgress.ToString(), shared.IsBo3Mode, home=shared.HomeTeam.Name,away=shared.AwayTeam.Name,survivors=shared.CurrentGame.SurPlayerList.Select(x=>new{member=x.Member?.Name,character=x.Character?.Name}).ToArray(),hunter=shared.CurrentGame.HunPlayer.Character?.Name,surBans=shared.CurrentGame.CurrentSurBannedList.Select(x=>x?.Name).ToArray(),hunBans=shared.CurrentGame.CurrentHunBannedList.Select(x=>x?.Name).ToArray(),map=shared.CurrentGame.PickedMap?.ToString(),guidance=guidance.IsGuidanceStarted,stepIndex=runtime.CurrentStepIndex,action=runtime.CurrentAction?.ToString(),remaining=shared.RemainingSeconds };
            case "prepare": await MainPreparation.Prepare(arg!,shared,guidance,selection,score);return new{prepared=arg};
            case "prepare-smartbp":
                await MainPreparation.Prepare("MAIN-PRE",shared,guidance,selection,score);
                shared.IsBo3Mode=false;
                return new{prepared="SMART-PRE",format="BO5",progress=shared.CurrentGame.GameProgress.ToString(),home=shared.HomeTeam.Name,away=shared.AwayTeam.Name};
            case "ui":
                return Application.Current.Windows.Cast<Window>().Select(w=>new {title=w.Title,controls=Descendants(w).OfType<ComboBox>().Select(c=>new {c.Name,c.Text,selectedItem=Describe(c.SelectedItem),selectedValue=Describe(c.SelectedValue),dataContext=c.DataContext?.GetType().FullName,vmSelected=Describe(c.DataContext?.GetType().GetProperty("SelectedChara")?.GetValue(c.DataContext))}).ToArray()}).ToArray();
            case "windows":return Application.Current.Windows.Cast<Window>().Select(w=>new {w.Title,w.IsVisible,w.Visibility,w.Opacity,w.IsEnabled,w.WindowState,w.Left,w.Top,w.ActualWidth,w.ActualHeight}).ToArray();
            case "ui-buttons":return Application.Current.Windows.Cast<Window>().Select(w=>new{w.Title,buttons=Descendants(w).OfType<Button>().Where(b=>b.Name=="button").Select(b=>new{b.Name,b.IsEnabled,b.IsHitTestVisible,command=b.Command?.GetType().FullName,canExecute=b.Command?.CanExecute(b.CommandParameter),position=b.PointToScreen(new Point(0,0)),b.ActualWidth,b.ActualHeight,dataContext=b.DataContext?.GetType().FullName}).ToArray()}).ToArray();
            case "import": await shared.ImportGameAsync(Path.GetFullPath(arg!));return new{imported=arg};
            case "import-layout":
                var imported=await packageImporter.ImportAsync(new neo_bpsys_wpf.Core.Models.FrontedLayout.Packages.FrontedLayoutPackageImportRequest{PackagePath=Path.GetFullPath(arg!),ActivateAfterImport=true});
                if(!imported.Success)throw new InvalidOperationException(imported.ErrorMessage??"BPUI import failed");
                await frontedWindows.ReloadFrontedLayoutsAsync();
                return new{imported.PackageId,imported.InstalledPath,imported.LayoutCount,imported.ResourceCount};
            case "activate-layout":
                await packageManager.ActivatePackageAsync(arg!);await frontedWindows.ReloadFrontedLayoutsAsync();return new{activePackage=arg};
            case "load-smartbp":
                var loaded=await smartBp.LoadModuleFromDirectoryAsync(Path.GetFullPath(arg!),"PromoCapture");
                return new{loaded,smartBp.IsModuleLoaded,moduleRoot=smartBp.ModuleRoot};
            case "show-bp":
                frontedWindows.ShowWindow(neo_bpsys_wpf.Core.Enums.FrontedWindowType.BpWindow);return new{window="BpWindow",frontedCount=frontedWindows.FrontedWindows.Count};
            case "shutdown": _=Application.Current.Dispatcher.BeginInvoke(new Action(()=>Application.Current.Shutdown()));return new{shuttingDown=true};
            default:throw new ArgumentException("Unsupported bridge operation: "+operation);
        }
    }

    private static object? Describe(object? value)=>value is null?null:new{type=value.GetType().FullName,text=value.ToString(),name=value.GetType().GetProperty("Name")?.GetValue(value)?.ToString()};
    private static IEnumerable<DependencyObject> Descendants(DependencyObject root)
    {
        for(var i=0;i<VisualTreeHelper.GetChildrenCount(root);i++)
        {
            var child=VisualTreeHelper.GetChild(root,i);yield return child;
            foreach(var descendant in Descendants(child))yield return descendant;
        }
    }
}
