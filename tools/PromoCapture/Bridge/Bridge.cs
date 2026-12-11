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
using neo_bpsys_wpf.Core.Enums;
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

internal sealed class BridgeWorker(ISharedDataService shared,IGameGuidanceService guidance,ICharacterSelectionService selection,IMatchScoreService score,IFrontedLayoutPackageImporter packageImporter,IFrontedLayoutPackageManager packageManager,IFrontedWindowService frontedWindows,IWindowCaptureService windowCapture,SmartBpModuleManager smartBp) : BackgroundService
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
                var matchScore=shared.CurrentGame.MatchScore;
                var talentVm=Application.Current.Windows.Cast<Window>().SelectMany(window=>new DependencyObject[]{window}.Concat(Descendants(window))).OfType<FrameworkElement>().Select(element=>element.DataContext).FirstOrDefault(dataContext=>dataContext?.GetType().Name=="TalentPageViewModel");
                var selectedTrait=talentVm?.GetType().GetProperty("SelectedTrait")?.GetValue(talentVm)?.ToString();
                return new { progress=shared.CurrentGame.GameProgress.ToString(), shared.IsBo3Mode, home=shared.HomeTeam.Name,away=shared.AwayTeam.Name,homeColor=shared.HomeTeam.ColorHex,awayColor=shared.AwayTeam.ColorHex,homeSurOnField=shared.HomeTeam.SurMemberList.Where(member=>member.IsOnField).Select(member=>member.Name).ToArray(),awaySurOnField=shared.AwayTeam.SurMemberList.Where(member=>member.IsOnField).Select(member=>member.Name).ToArray(),homeHunOnField=shared.HomeTeam.HunMemberList.Where(member=>member.IsOnField).Select(member=>member.Name).ToArray(),awayHunOnField=shared.AwayTeam.HunMemberList.Where(member=>member.IsOnField).Select(member=>member.Name).ToArray(),survivors=shared.CurrentGame.SurPlayerList.Select(x=>new{member=x.Member?.Name,gameId=x.Member?.GameId,character=x.Character?.Name,talent=new{ x.Talent.FlywheelEffect,x.Talent.KneeJerkReflex,x.Talent.BorrowedTime,x.Talent.TideTurner }}).ToArray(),hunter=new{member=shared.CurrentGame.HunPlayer.Member?.Name,gameId=shared.CurrentGame.HunPlayer.Member?.GameId,character=shared.CurrentGame.HunPlayer.Character?.Name,talent=new{shared.CurrentGame.HunPlayer.Talent.ConfinedSpace,shared.CurrentGame.HunPlayer.Talent.Insolence,shared.CurrentGame.HunPlayer.Talent.TrumpCard,shared.CurrentGame.HunPlayer.Talent.Detention}},selectedTrait,surBans=shared.CurrentGame.CurrentSurBannedList.Select(x=>x?.Name).ToArray(),hunBans=shared.CurrentGame.CurrentHunBannedList.Select(x=>x?.Name).ToArray(),surGlobalBans=shared.HomeTeam.GlobalBannedSurList.Select(x=>x?.Name).ToArray(),hunGlobalBans=shared.AwayTeam.GlobalBannedHunList.Select(x=>x?.Name).ToArray(),map=shared.CurrentGame.PickedMap?.ToString(),mapV2=shared.CurrentGame.MapV2Dictionary.Select(pair=>new{map=pair.Key,picked=pair.Value.IsPicked,banned=pair.Value.IsBanned,globallyDisabled=pair.Value.IsGloballyDisabled,operationTeam=pair.Value.OperationTeam?.Name}).ToArray(),score=new{homeMajor=matchScore.HomeMajorText,awayMajor=matchScore.AwayMajorText,homeCurrentMinor=matchScore.HomeCurrentMinorScoreText,awayCurrentMinor=matchScore.AwayCurrentMinorScoreText,homeMinorTotal=matchScore.HomeTotalMinorScore,awayMinorTotal=matchScore.AwayTotalMinorScore,currentHalf=score.CurrentHalf?.Result?.ToString()},guidance=guidance.IsGuidanceStarted,stepIndex=runtime.CurrentStepIndex,action=runtime.CurrentAction?.ToString(),remaining=shared.RemainingSeconds };
            case "prepare": await MainPreparation.Prepare(arg!,shared,guidance,selection,score);return new{prepared=arg};
            case "prepare-postgame-demo":
                await MainPreparation.Prepare("MAIN-TEAM",shared,guidance,selection,score);
                // Runtime dictionaries are keyed by the software's canonical IDs
                // (English), independent of the currently displayed locale.
                var postSurvivorNames=new[]{"Doctor","Embalmer","Mercenary","Puppeteer"};
                var assignedSurvivors=new List<string>();
                for(var i=0;i<postSurvivorNames.Length;i++)
                    if(shared.SurCharaDict.TryGetValue(postSurvivorNames[i],out var character)){shared.CurrentGame.SurPlayerList[i].Character=character;assignedSurvivors.Add(postSurvivorNames[i]);}
                var assignedHunter=shared.HunCharaDict.TryGetValue("Soul Weaver",out var hunter);if(assignedHunter)shared.CurrentGame.HunPlayer.Character=hunter;
                return new{prepared="independent postgame OCR sample",assignedSurvivors,assignedHunter};
            case "character-catalog":
                return new{survivors=shared.SurCharaDict.Keys.ToArray(),hunters=shared.HunCharaDict.Keys.ToArray()};
            case "show-game-data":
                frontedWindows.ShowWindow("GameDataWindow");return new{window="GameDataWindow",visible=true};
            case "hide-game-data":
                frontedWindows.HideWindow("GameDataWindow");return new{window="GameDataWindow",visible=false};
            case "prepare-map-demo":
                await MainPreparation.Prepare(arg=="MRC"?"MAIN-MRC-PRE":"MAIN-PRE",shared,guidance,selection,score);
                shared.CurrentGame.ResetMapBp();shared.CurrentGame.PickedMap=null;
                return new{prepared="MAIN-PRE with empty map BP"};
            case "prepare-talent-demo":
                await MainPreparation.Prepare(arg??"MAIN-FULL",shared,guidance,selection,score);
                var talentPlayers=shared.CurrentGame.SurPlayerList;
                talentPlayers[0].Talent.KneeJerkReflex=false;talentPlayers[0].Talent.BorrowedTime=false;
                talentPlayers[1].Talent.TideTurner=true;talentPlayers[1].Talent.BorrowedTime=true;
                talentPlayers[2].Talent.TideTurner=true;talentPlayers[2].Talent.BorrowedTime=true;
                talentPlayers[3].Talent.KneeJerkReflex=true;talentPlayers[3].Talent.BorrowedTime=true;
                shared.CurrentGame.HunPlayer.Talent.Detention=true;shared.CurrentGame.HunPlayer.Talent.TrumpCard=true;
                return new{prepared="MAIN-FULL with demo talents"};
            case "prepare-mrc-transition":
                await MainPreparation.Prepare("MAIN-MRC-SCORE-PRE",shared,guidance,selection,score);
                return new{prepared="MRC D11-end / D14-start state; 0-0"};
            case "clear-mrc-sur0":
                await selection.SelectSurvivorAsync(0,null,false,false);
                shared.CurrentGame.SurPlayerList[0].Member.ImageUri=null;
                return new{prepared="Only SurPick0 character artwork cleared for native clean plates"};
            case "prepare-smartbp":
                await MainPreparation.Prepare("MAIN-PRE",shared,guidance,selection,score);
                var sourceSurvivorIds=new[]{"IHiganbanal","夜风之缚","磁兮小狗","叶落摘星"};
                for(var i=0;i<sourceSurvivorIds.Length;i++)
                {
                    shared.HomeTeam.SurMemberList[i].GameId=sourceSurvivorIds[i];
                    if(shared.CurrentGame.SurPlayerList[i].Member is { } member)member.GameId=sourceSurvivorIds[i];
                }
                var sourceHunter=shared.AwayTeam.HunMemberList.Single(member=>member.Name=="Gr_mlx");
                sourceHunter.GameId="导播PLFJY";
                if(shared.CurrentGame.HunPlayer.Member is { } hunterMember)hunterMember.GameId=sourceHunter.GameId;
                shared.IsBo3Mode=false;
                return new{prepared="SMART-PRE",format="BO5",progress=shared.CurrentGame.GameProgress.ToString(),home=shared.HomeTeam.Name,away=shared.AwayTeam.Name,sourcePlayerIds=sourceSurvivorIds.Append(sourceHunter.GameId).ToArray()};
            case "smartbp-replay-apply-bp-state":
            {
                if(!guidance.IsGuidanceStarted)
                {
                    await guidance.StartGuidance(false);
                    if(!guidance.IsGuidanceStarted)throw new InvalidOperationException("Could not start the native game guidance service for replay");
                    shared.HomeTeam.GlobalBannedSurList[0]=CharacterByImage(shared.SurCharaDict,"咒术师.png");
                    shared.HomeTeam.GlobalBannedSurList[1]=CharacterByImage(shared.SurCharaDict,"教授.png");
                    shared.HomeTeam.GlobalBannedSurList[2]=CharacterByImage(shared.SurCharaDict,"逃脱大师.png");
                    shared.HomeTeam.GlobalBannedSurList[3]=CharacterByImage(shared.SurCharaDict,"魔术师.png");
                    shared.AwayTeam.GlobalBannedHunList[0]=CharacterByImage(shared.HunCharaDict,"喧嚣.png");
                }
                using var replay=JsonDocument.Parse(arg??throw new ArgumentNullException(nameof(arg)));
                var payload=replay.RootElement;
                var survivorBans=payload.GetProperty("survivorBans").EnumerateArray().Select(item=>item.GetString()!).ToArray();
                var hunterBans=payload.GetProperty("hunterBans").EnumerateArray().Select(item=>item.GetString()!).ToArray();
                var survivorPicks=payload.GetProperty("survivorPicks").EnumerateArray().Select(item=>item.GetString()!).ToArray();
                if(survivorBans.Length!=4||hunterBans.Length!=1||survivorPicks.Length!=4)throw new InvalidDataException("Reference BP snapshot must contain 4/1 bans and four survivor picks");
                for(var index=0;index<survivorBans.Length;index++)await selection.BanCharacterAsync(Camp.Sur,index,CharacterByImage(shared.SurCharaDict,survivorBans[index]),true);
                await selection.BanCharacterAsync(Camp.Hun,0,CharacterByImage(shared.HunCharaDict,hunterBans[0]),true);
                for(var index=0;index<survivorPicks.Length;index++)await selection.SelectSurvivorAsync(index,CharacterByImage(shared.SurCharaDict,survivorPicks[index]),true,false);
                var targetStep=payload.GetProperty("guidanceStep").GetInt32();
                await guidance.MoveToStepAsync(targetStep,false);
                var snapshot=guidance.GetRuntimeSnapshot();
                if(snapshot.CurrentStepIndex!=targetStep)throw new InvalidOperationException($"Native guidance replay landed on step {snapshot.CurrentStepIndex}, expected {targetStep}");
                return new{eventId=payload.GetProperty("id").GetString(),referenceTakeId="T-SMART-WGC-21",appliedBy="ICharacterSelectionService + IGameGuidanceService",state=new{step=snapshot.CurrentStepIndex,action=snapshot.CurrentAction?.ToString(),survivorBans=shared.CurrentGame.CurrentSurBannedList.Select(character=>character?.ImageFileName).ToArray(),hunterBans=shared.CurrentGame.CurrentHunBannedList.Select(character=>character?.ImageFileName).ToArray(),survivorPicks=shared.CurrentGame.SurPlayerList.Select(player=>player.Character?.ImageFileName).ToArray()}};
            }
            case "smartbp-replay-move-guidance":
            {
                var targetStep=int.Parse(arg??throw new ArgumentNullException(nameof(arg)),System.Globalization.CultureInfo.InvariantCulture);
                if(!guidance.IsGuidanceStarted)
                {
                    await guidance.StartGuidance(false);
                    if(!guidance.IsGuidanceStarted)throw new InvalidOperationException("Native guidance could not resume during replay");
                    shared.HomeTeam.GlobalBannedSurList[0]=CharacterByImage(shared.SurCharaDict,"咒术师.png");
                    shared.HomeTeam.GlobalBannedSurList[1]=CharacterByImage(shared.SurCharaDict,"教授.png");
                    shared.HomeTeam.GlobalBannedSurList[2]=CharacterByImage(shared.SurCharaDict,"逃脱大师.png");
                    shared.HomeTeam.GlobalBannedSurList[3]=CharacterByImage(shared.SurCharaDict,"魔术师.png");
                    shared.AwayTeam.GlobalBannedHunList[0]=CharacterByImage(shared.HunCharaDict,"喧嚣.png");
                }
                await guidance.MoveToStepAsync(targetStep,false);
                var snapshot=guidance.GetRuntimeSnapshot();
                if(snapshot.CurrentStepIndex!=targetStep)throw new InvalidOperationException($"Native guidance replay landed on step {snapshot.CurrentStepIndex}, expected {targetStep}");
                return new{step=snapshot.CurrentStepIndex,action=snapshot.CurrentAction?.ToString()};
            }
            case "smartbp-replay-pick-hunter":
            {
                var payload=JsonDocument.Parse(arg??throw new ArgumentNullException(nameof(arg))).RootElement;
                var asset=payload.GetProperty("hunterPick").GetString()!;
                await selection.SelectHunterAsync(CharacterByImage(shared.HunCharaDict,asset),true,false);
                return new{eventId=payload.GetProperty("id").GetString(),hunter=shared.CurrentGame.HunPlayer.Character?.ImageFileName};
            }
            case "ui":
                return Application.Current.Windows.Cast<Window>().Select(w=>new {title=w.Title,controls=Descendants(w).OfType<ComboBox>().Select(c=>new {c.Name,c.Text,selectedItem=Describe(c.SelectedItem),selectedValue=Describe(c.SelectedValue),dataContext=c.DataContext?.GetType().FullName,vmSelected=Describe(c.DataContext?.GetType().GetProperty("SelectedChara")?.GetValue(c.DataContext))}).ToArray()}).ToArray();
            case "windows":return Application.Current.Windows.Cast<Window>().Select(w=>new {w.Title,w.IsVisible,w.Visibility,w.Opacity,w.IsEnabled,w.WindowState,w.Left,w.Top,w.ActualWidth,w.ActualHeight}).ToArray();
            case "capture-windows":return windowCapture.ListActiveWindows().Select(w=>new{hwnd=w.Hwnd.ToInt64(),w.Title,w.ProcessName,w.ProcessId}).ToArray();
            case "capture-status":return new{isCapturing=windowCapture.IsCapturing,windows=windowCapture.ListActiveWindows().Select(w=>new{hwnd=w.Hwnd.ToInt64(),w.Title,w.ProcessName,w.ProcessId}).ToArray()};
            case "smartbp-status":
                var smartVm=Application.Current.Windows.Cast<Window>().SelectMany(window=>new DependencyObject[]{window}.Concat(Descendants(window))).OfType<FrameworkElement>()
                    .Select(element=>element.DataContext).FirstOrDefault(dataContext=>dataContext?.GetType().Name=="SmartBpModuleContentViewModel");
                if(smartVm is null)return new{viewModelFound=false,isCapturing=windowCapture.IsCapturing};
                object? Read(string property)=>smartVm.GetType().GetProperty(property)?.GetValue(smartVm);
                return new{viewModelFound=true,isCapturing=windowCapture.IsCapturing,isPreviewLoopRunning=Read("IsPreviewLoopRunning"),isRecognizing=Read("IsRecognizing"),isDebugLogEnabled=Read("IsDebugLogEnabled"),enableAutoApply=Read("EnableAutoApplyRecognition"),enableGuidanceSync=Read("EnableAutoGuidanceSync"),lastError=Read("LastError"),debugLog=Read("DebugLogText"),recognitionLog=Read("RecognitionDebugLogText"),selectedWindow=Read("SelectedWindow")?.ToString(),captureMethod=Read("SelectedCaptureMethod")?.ToString()};
            case "postgame-status":
                var postVm=Application.Current.Windows.Cast<Window>().SelectMany(window=>new DependencyObject[]{window}.Concat(Descendants(window))).OfType<FrameworkElement>()
                    .Select(element=>element.DataContext).FirstOrDefault(dataContext=>dataContext?.GetType().Name=="SmartBpModuleContentViewModel");
                if(postVm is null)return new{viewModelFound=false};
                object? PostRead(string property)=>postVm.GetType().GetProperty(property)?.GetValue(postVm);
                var rows=PostRead("GameDataRecognitionDebugRows") as System.Collections.IEnumerable;
                var rowValues=rows?.Cast<object>().ToArray();
                return new{viewModelFound=true,lineCount=PostRead("GameDataRecognitionOcrLineCountText")?.ToString(),rowCount=rowValues?.Length,rows=rowValues,diagnostics=PostRead("GameDataRecognitionDiagnosticsText")?.ToString()};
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
            case "show-cutscene":
                frontedWindows.ShowWindow(neo_bpsys_wpf.Core.Enums.FrontedWindowType.CutSceneWindow);return new{window="CutSceneWindow",frontedCount=frontedWindows.FrontedWindows.Count};
            case "show-mapv2":
                frontedWindows.ShowWindow(neo_bpsys_wpf.Core.Enums.FrontedWindowType.MapV2Window);return new{window="MapV2Window",frontedCount=frontedWindows.FrontedWindows.Count};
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

    private static neo_bpsys_wpf.Core.Models.Character CharacterByImage(IReadOnlyDictionary<string,neo_bpsys_wpf.Core.Models.Character> dictionary,string imageFileName)
    {
        var matches=dictionary.Values.Where(character=>StringComparer.OrdinalIgnoreCase.Equals(character.ImageFileName,imageFileName)).ToArray();
        return matches.Length==1?matches[0]:throw new KeyNotFoundException($"Expected one character for stable image asset id '{imageFileName}', found {matches.Length}");
    }
}
