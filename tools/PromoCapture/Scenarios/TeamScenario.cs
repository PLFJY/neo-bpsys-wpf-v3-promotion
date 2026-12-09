namespace PromoCapture.Scenarios;

/// <summary>Real JSON import through native file pickers, recorded as T-TEAM.</summary>
internal static class TeamScenario
{
    public static void Run(int pid,string repositoryRoot,string output)
    {
        using var ui=new UiSession(pid);
        if(NativeInput.Windows(pid).Any(x=>x.ClassName=="#32770"))throw new InvalidOperationException("Close the pending modal before starting a fresh T-TEAM take");
        ui.Navigate("队伍信息");
        using var record=new Recording(output);
        record.Mark("scenario",new {takeId="T-TEAM",assetIds=new[]{"A05","A08"},shotIds=new[]{"S02","S03"}});
        Thread.Sleep(3000);
        foreach(var (side,file,name) in new[]{("Home","队伍信息导入示例-Wolves.json","Wolves"),("Away","队伍信息导入示例-GR.json","Gr")})
        {
            record.Mark("import-click",new{side,file});
            ui.Click(ui.Find(ui.Root,side+"TeamJsonImportButton"));
            ui.CompleteOpenFile(Path.Combine(repositoryRoot,"../neo-bpsys-wpf/neo-bpsys-wpf/Resources/Examples",file));
            ui.ExpectValue(side+"TeamNameInput",name);
            record.Mark("import-visible",new{side,name});
            Thread.Sleep(2000);
        }
        NativeInput.Move(new Point(1850,180),600);
        Thread.Sleep(5000);
        record.Mark("scenario-complete");
    }
}
