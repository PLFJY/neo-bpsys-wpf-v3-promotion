using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using neo_bpsys_wpf.Core.Abstractions.Services;
using neo_bpsys_wpf.Core.Enums;
using neo_bpsys_wpf.Core.Models;
using neo_bpsys_wpf.Core.Models.ScoreSystem;

namespace PromoCapture.Bridge;

internal static class MainPreparation
{
    public static async Task Prepare(string state,ISharedDataService shared,IGameGuidanceService guidance,ICharacterSelectionService selection,IMatchScoreService score)
    {
        var allowed=new[]{"MAIN-EMPTY","MAIN-TEAM","MAIN-MAP","MAIN-PRE","MAIN-FULL","MAIN-SCORE-PRE","MAIN-SCORE"};
        if(!allowed.Contains(state))throw new ArgumentException("Unknown MAIN state "+state);
        if(guidance.IsGuidanceStarted)guidance.StopGuidance();
        shared.TimerStop();
        if(shared.CurrentGame.SurTeam!=shared.HomeTeam)shared.CurrentGame.Swap();
        shared.IsBo3Mode=true;
        shared.NewGame();
        shared.CurrentGame.MatchScore.Games=MatchScoreState.CreateDefault().Games;
        shared.CurrentGame.GameProgress=GameProgress.Game2SecondHalf;
        var options=new JsonSerializerOptions{Converters={new JsonStringEnumConverter()}};
        using var metadata=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"promo-runtime.json")));
        var software=metadata.RootElement.GetProperty("sourceRoot").GetString()!;
        var examples=Path.Combine(software,"neo-bpsys-wpf","Resources","Examples");
        var teams=new[]{shared.HomeTeam,shared.AwayTeam};
        for(var i=0;i<2;i++)
        {
            var imported=state=="MAIN-EMPTY"?new Team(i==0?Camp.Sur:Camp.Hun,i==0?TeamType.HomeTeam:TeamType.AwayTeam):JsonSerializer.Deserialize<Team>(File.ReadAllText(Path.Combine(examples,i==0?"队伍信息导入示例-Wolves.json":"队伍信息导入示例-GR.json")),options)!;
            teams[i].ImportTeamInfo(imported);teams[i].ClearGlobalBanRecords();
        }
        shared.CurrentGame.ResetMapBp();
        shared.SetBanCount(BanListName.CanCurrentSurBanned,4);shared.SetBanCount(BanListName.CanCurrentHunBanned,1);
        shared.SetBanCount(BanListName.CanGlobalSurBanned,4);shared.SetBanCount(BanListName.CanGlobalHunBanned,1);
        if(state=="MAIN-EMPTY")return;
        foreach(var member in shared.HomeTeam.SurMemberList.Take(4))shared.HomeTeam.MemberOnField(member);
        shared.AwayTeam.MemberOnField(shared.AwayTeam.HunMemberList.Single(x=>x.Name=="Gr_mlx"));
        if(state=="MAIN-TEAM")return;
        shared.CurrentGame.PickMap(Map.MoonlitRiverPark,shared.HomeTeam);
        // PickMap updates MapV2 selection state; the legacy picked-map field
        // used by the BP output is normally synchronized by the UI command.
        shared.CurrentGame.PickedMap=Map.MoonlitRiverPark;
        if(state=="MAIN-MAP")return;
        var surGlobals=new[]{("咒术师","Enchantress"),("教授","Professor"),("逃脱大师","Escapologist"),("魔术师","Magician")};
        for(var i=0;i<surGlobals.Length;i++)shared.HomeTeam.GlobalBannedSurList[i]=shared.SurCharaDict[CharacterKey(shared.SurCharaDict,surGlobals[i].Item1,surGlobals[i].Item2)];
        shared.AwayTeam.GlobalBannedHunList[0]=shared.HunCharaDict[CharacterKey(shared.HunCharaDict,"喧嚣","Hullabaloo")];
        if(state=="MAIN-PRE")return;
        var bans=new[]{("先知","Seer"),("古董商","Antiquarian"),("幸运儿","Lucky Guy"),("病患","Patient")};var picks=new[]{("杂技演员","Acrobat"),("空军","Coordinator"),("大副","First Officer"),("气象学家","Meteorologist")};
        for(var i=0;i<4;i++)
        {
            await selection.BanCharacterAsync(Camp.Sur,i,shared.SurCharaDict[CharacterKey(shared.SurCharaDict,bans[i].Item1,bans[i].Item2)],false);
            await selection.SelectSurvivorAsync(i,shared.SurCharaDict[CharacterKey(shared.SurCharaDict,picks[i].Item1,picks[i].Item2)],false,false);
        }
        await selection.BanCharacterAsync(Camp.Hun,0,shared.HunCharaDict[CharacterKey(shared.HunCharaDict,"跛脚羊","Goatman")],false);
        await selection.SelectHunterAsync(shared.HunCharaDict[CharacterKey(shared.HunCharaDict,"歌剧演员","Opera Singer")],false,false);
        // Existing score service owns half/camp mapping and all derivation.
        shared.CurrentGame.GameProgress=GameProgress.Game1FirstHalf;score.SetCurrentHalfResult(GameResult.Out3);
        shared.CurrentGame.Swap();shared.CurrentGame.GameProgress=GameProgress.Game1SecondHalf;score.SetCurrentHalfResult(GameResult.Tie);
        shared.CurrentGame.Swap();shared.CurrentGame.GameProgress=GameProgress.Game2SecondHalf;
        if(state!="MAIN-SCORE-PRE")score.SetCurrentHalfResult(GameResult.Escape3);
    }

    private static string CharacterKey<T>(IReadOnlyDictionary<string,T> dictionary,string simplifiedChinese,string english)
    {
        if(dictionary.ContainsKey(simplifiedChinese))return simplifiedChinese;
        if(dictionary.ContainsKey(english))return english;
        throw new KeyNotFoundException($"Character is absent from the current locale catalog: {simplifiedChinese} / {english}");
    }
}
