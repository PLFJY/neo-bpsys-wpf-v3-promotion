using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using System.Text.RegularExpressions;

namespace PromoCapture.Scenarios;

/// <summary>
/// Records real package-manager operations using a copy exported from builtin.
/// The copy is never used for a gameplay output window; builtin is restored and
/// verified before the scenario ends. User-provided example BPUI packs are not
/// selected, activated, imported, or recorded.
/// </summary>
internal static class PackageScenario
{
    private const string BuiltInMarker="(builtin)";

    public static void Run(int pid,string contextRoot,string output)
    {
        using var ui=new UiSession(pid);
        DismissAnnouncements(ui);
        ui.FormatBo3();
        if(ui.Root.FindFirstDescendant(cf=>cf.ByAutomationId("LayoutPackageList")) is null)
        {
            var packageNavigation=ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
                .FirstOrDefault(element=>element.Name.Trim() is "前台管理" or "Frontend Management" or "フロントエンド管理")
                ??throw new InvalidOperationException("Frontend Management navigation item was not found");
            ui.Navigate(packageNavigation.Name.Trim());
            var packageTab=FindText("布局包","Layout Packages","レイアウトパッケージ");ui.Click(packageTab);Thread.Sleep(500);ui.RefreshRoot();
        }
        var backend=ui.Root.Properties.NativeWindowHandle.Value;
        NativeInput.MovePreservingSize(backend,new Point(48,0));
        Thread.Sleep(300);ui.RefreshRoot();

        var builtinRow=FindBuiltinRow();
        ui.Click(builtinRow);
        RequirePackageListIsClean();
        var activeText=ActivePackageText();
        if(!activeText.Contains(BuiltInMarker,StringComparison.Ordinal))
        {
            ui.Click(ui.Find(ui.Root,"ActivateLayoutPackageButton",ControlType.Button));
            ConfirmDialog(pid);
            ui.RefreshRoot();
            WaitForBuiltinActive();
            activeText=ActivePackageText();
        }

        var outputPath=Path.GetFullPath(Path.ChangeExtension(output,".bpui"));
        if(File.Exists(outputPath))throw new IOException("Refusing to overwrite package export: "+outputPath);
        using var record=new Recording(Path.GetFullPath(output),"ffv1","gfxcapture",[backend.ToInt64()]);
        record.Mark("scenario",new{takeId=Path.GetFileNameWithoutExtension(output),workflow="duplicate builtin, export and re-import the builtin-derived package, cancel activation, and finish with builtin active",excludedPackages=new[]{"acs2sp_ui_1.0","igal_3_bpui"}});
        record.Mark("builtin-active-confirmed",new{activeText=ActivePackageText()});

        var packageIdsBefore=PackageIds();
        ui.Click(FindButton("创建副本","Create Copy","複製を作成"));
        Thread.Sleep(500);ui.RefreshRoot();
        var copyId=UiSession.Wait(()=>
        {
            var match=Regex.Match(ActivePackageText(),@"\(user-layout-scheme-[^)]+\)",RegexOptions.IgnoreCase);
            if(!match.Success)return null;
            var id=match.Value.Trim('(',')');
            return packageIdsBefore.Contains(id,StringComparer.OrdinalIgnoreCase)?null:id;
        },"new builtin-derived active package id",10000);
        record.Mark("builtin-copy-created",new{package=copyId,active=ActivePackageText()});

        // Switching is shown only in the manager. No front-output window is
        // recorded while the temporary copy is active.
        var activeBuiltin=FindBuiltinRow();ui.Click(activeBuiltin);
        ui.Click(ui.Find(ui.Root,"ActivateLayoutPackageButton",ControlType.Button));
        ConfirmDialog(pid);
        ui.RefreshRoot();
        WaitForBuiltinActive();
        record.Mark("switched-back-to-builtin",new{active=ActivePackageText()});

        var copyRow=FindPackageRow(copyId)??throw new InvalidOperationException("Builtin-derived package disappeared: "+copyId);
        ui.Click(copyRow);
        Thread.Sleep(350);ui.RefreshRoot();
        WaitForSelectedPackage(copyId);
        ui.Click(FindButton("导出包","Export Package","パッケージをエクスポート"));
        var exportWindow=UiSession.Wait(()=>NativeInput.Windows(pid).SingleOrDefault(window=>window.Title.Contains("导出",StringComparison.Ordinal)||window.Title.Contains("Export",StringComparison.OrdinalIgnoreCase)||window.Title.Contains("エクスポート",StringComparison.Ordinal)),"package export dialog",10000);
        ConfigureExport(exportWindow.Handle,outputPath);
        ConfirmWindowButton(pid,exportWindow.Handle,true);
        UiSession.Wait(()=>File.Exists(outputPath)?new FileInfo(outputPath):null,"builtin-derived package file",20000);
        record.Mark("builtin-derived-package-exported",new{path=outputPath,bytes=new FileInfo(outputPath).Length});

        ui.Click(ui.Find(ui.Root,"ImportLayoutPackageButton",ControlType.Button));
        ui.CompleteOpenFile(outputPath);
        var replace=WaitDialog(pid);
        record.Mark("import-duplicate-confirmation",new{title=replace.Title});
        InvokeDialogButton(pid,replace,true);
        WaitDialog(pid); // import success asks whether to activate the package
        InvokeDialogButton(pid,WaitDialog(pid),false);
        ui.RefreshRoot();
        var imported=UiSession.Wait(()=>FindPackageRow(copyId),"re-imported builtin-derived package",15000);
        record.Mark("builtin-derived-package-imported",new{package=RowText(imported).ToArray(),active=ActivePackageText()});

        builtinRow=FindBuiltinRow();ui.Click(builtinRow);
        if(!ActivePackageText().Contains(BuiltInMarker,StringComparison.Ordinal))
        {
            ui.Click(ui.Find(ui.Root,"ActivateLayoutPackageButton",ControlType.Button));
            ConfirmDialog(pid);
        }
        WaitForBuiltinActive();
        record.Mark("builtin-restored-and-verified",new{active=ActivePackageText()});
        NativeInput.Move(new Point(1150,680),350);Thread.Sleep(700);
        NativeInput.Move(new Point(1100,680),250);Thread.Sleep(700);
        record.Mark("scenario-complete");

        AutomationElement FindText(params string[] names)=>UiSession.Wait(()=>ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
            .Where(element=>names.Contains(element.Name.Trim(),StringComparer.OrdinalIgnoreCase)&&!element.IsOffscreen&&element.BoundingRectangle.Width>0).OrderBy(element=>element.BoundingRectangle.Left).FirstOrDefault(),"visible text "+string.Join("/",names));
        AutomationElement FindButton(params string[] names)=>UiSession.Wait(()=>ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Button))
            .SingleOrDefault(element=>names.Contains(element.Name.Trim(),StringComparer.OrdinalIgnoreCase)),"button "+string.Join("/",names));
        AutomationElement FindBuiltinRow()
        {
            var list=ui.Find(ui.Root,"LayoutPackageList");
            if(list.Patterns.Scroll.IsSupported)for(var i=0;i<12;i++)list.Patterns.Scroll.Pattern.Scroll(ScrollAmount.NoAmount,ScrollAmount.LargeDecrement);
            return UiSession.Wait(()=>ui.Find(ui.Root,"LayoutPackageList").FindAllDescendants(cf=>cf.ByControlType(ControlType.ListItem))
                .SingleOrDefault(item=>RowText(item).Any(text=>text.Contains("(builtin)",StringComparison.OrdinalIgnoreCase)||text.Equals("builtin",StringComparison.OrdinalIgnoreCase))),"builtin package row",10000);
        }
        string[] PackageIds()=>ui.Find(ui.Root,"LayoutPackageList").FindAllDescendants(cf=>cf.ByControlType(ControlType.ListItem))
            .SelectMany(RowText).Where(text=>text.Contains("user-layout-scheme-",StringComparison.OrdinalIgnoreCase)).ToArray();
        AutomationElement? FindPackageRow(string id)
        {
            var list=ui.Find(ui.Root,"LayoutPackageList");
            for(var i=0;i<20;i++)
            {
                var row=list.FindAllDescendants(cf=>cf.ByControlType(ControlType.ListItem))
                    .SingleOrDefault(item=>RowText(item).Any(text=>text.Equals(id,StringComparison.OrdinalIgnoreCase)));
                if(row is not null&&!row.IsOffscreen&&row.BoundingRectangle.Top>=list.BoundingRectangle.Top&&row.BoundingRectangle.Bottom<=list.BoundingRectangle.Bottom)return row;
                if(!list.Patterns.Scroll.IsSupported)return null;
                list.Patterns.Scroll.Pattern.Scroll(ScrollAmount.NoAmount,ScrollAmount.LargeIncrement);
                Thread.Sleep(100);
                ui.RefreshRoot();list=ui.Find(ui.Root,"LayoutPackageList");
            }
            return null;
        }
        void WaitForSelectedPackage(string id)=>_ = UiSession.Wait(()=>
        {
            var listBounds=ui.Find(ui.Root,"LayoutPackageList").BoundingRectangle;
            return ui.Root.FindAllDescendants(cf=>cf.ByName(id).And(cf.ByControlType(ControlType.Text)))
                .Any(text=>text.BoundingRectangle.Left>=listBounds.Right)?new object():null;
        },"selected package details "+id,10000);
        void RequirePackageListIsClean()
        {
            var labels=ui.Find(ui.Root,"LayoutPackageList").FindAllDescendants(cf=>cf.ByControlType(ControlType.Text)).Select(item=>item.Name).ToArray();
            var excluded=labels.Where(label=>label.Contains("acs2sp_ui",StringComparison.OrdinalIgnoreCase)||label.Contains("igal_3",StringComparison.OrdinalIgnoreCase)).ToArray();
            if(excluded.Length>0)throw new InvalidOperationException("Use a clean isolated package profile; excluded example packages are visible: "+string.Join(",",excluded));
        }
        string[] RowText(AutomationElement row)=>row.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text)).Select(item=>item.Name).Where(name=>!string.IsNullOrWhiteSpace(name)).ToArray();
        string ActivePackageText()=>ui.Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text)).Single(text=>text.Name.StartsWith("活动包 :",StringComparison.Ordinal)||text.Name.StartsWith("Active Package :",StringComparison.Ordinal)||text.Name.StartsWith("有効なパッケージ :",StringComparison.Ordinal)).Name;
        void WaitForBuiltinActive(){_ = UiSession.Wait(()=>ActivePackageText().Contains(BuiltInMarker,StringComparison.Ordinal)?new object():null,"builtin restored",15000);}
    }

    private static void ConfigureExport(long hwnd,string path)
    {
        using var automation=new FlaUI.UIA3.UIA3Automation();
        var root=automation.FromHandle(new IntPtr(hwnd));
        var edits=UiSession.Wait(()=>root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Edit)),"package export fields",10000);
        if(edits.Length<6)throw new InvalidOperationException("Expected package export fields and output path; found "+edits.Length);
        var output=edits[^1];
        if(!output.Patterns.Value.IsSupported)throw new InvalidOperationException("Export path does not expose UIA ValuePattern");
        output.Patterns.Value.Pattern.SetValue(path);
        if(output.Patterns.Value.Pattern.Value.Value!=path)throw new InvalidOperationException("Export path was not accepted by the real dialog");
    }

    private static void ConfirmDialog(int pid)=>InvokeDialogButton(pid,WaitDialog(pid),true);

    private static NativeInput.WindowInfo WaitDialog(int pid)=>UiSession.Wait(()=>NativeInput.Windows(pid)
        .Where(window=>window.Title is "提示" or "Tips" or "Package already exists" or "布局包已存在" or "確認" or "お知らせ" or "ヒント" or "パッケージは既に存在します"
            || window.Title.Contains("パッケージをインポートしました",StringComparison.Ordinal))
        .OrderByDescending(window=>window.Handle)
        .FirstOrDefault(),"package confirmation dialog",15000);

    private static void InvokeDialogButton(int pid,NativeInput.WindowInfo dialog,bool confirm)
    {
        using var automation=new FlaUI.UIA3.UIA3Automation();
        var root=automation.FromHandle(new IntPtr(dialog.Handle));
        var labels=confirm?new[]{"确认","确定","Confirm","Yes","確認","はい"}:new[]{"取消","Cancel","No","キャンセル","いいえ"};
        var button=UiSession.Wait(()=>root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Button)).SingleOrDefault(item=>labels.Contains(item.Name,StringComparer.OrdinalIgnoreCase)),"dialog button "+string.Join("/",labels),10000);
        if(button.Patterns.Invoke.IsSupported)UiSession.Invoke(button);
        else
        {
            var rect=button.BoundingRectangle;NativeInput.Activate(new IntPtr(dialog.Handle));
            NativeInput.Click(new Point(rect.Left+rect.Width/2,rect.Top+rect.Height/2),150,80,180);
        }
        UiSession.Wait(()=>NativeInput.Windows(pid).All(window=>window.Handle!=dialog.Handle)?new object():null,"dialog closed",10000);
    }

    private static void ConfirmWindowButton(int pid,long hwnd,bool confirm)
    {
        using var automation=new FlaUI.UIA3.UIA3Automation();
        var root=automation.FromHandle(new IntPtr(hwnd));
        var labels=confirm?new[]{"确认","确定","Confirm","Yes","確認","はい"}:new[]{"取消","Cancel","No","キャンセル","いいえ"};
        var button=UiSession.Wait(()=>root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Button)).SingleOrDefault(item=>labels.Contains(item.Name,StringComparer.OrdinalIgnoreCase)),"window button "+string.Join("/",labels),10000);
        if(button.Patterns.Invoke.IsSupported)UiSession.Invoke(button);
        else
        {
            var bounds=button.BoundingRectangle;NativeInput.Activate(new IntPtr(hwnd));
            NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),150,80,180);
        }
        UiSession.Wait(()=>NativeInput.Windows(pid).All(window=>window.Handle!=hwnd)?new object():null,"export dialog closed",10000);
    }

    private static void DismissAnnouncements(UiSession ui)
    {
        var root=ui.Root;
        var button=root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Button))
            .FirstOrDefault(item=>item.Name.Trim() is "稍后阅读" or "Read later" or "あとで読む");
        if(button is not null)ui.Click(button);
    }
}
