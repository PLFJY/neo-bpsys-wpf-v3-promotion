using System.Diagnostics;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;

namespace PromoCapture;

/// <summary>Small, process-scoped UI operations for the capture scenarios.</summary>
internal sealed class UiSession(int pid) : IDisposable
{
    public int ProcessId { get; }=pid;
    public UIA3Automation Automation { get; }=new();
    private AutomationElement? _root;
    private long _rootHandle;
    public AutomationElement Root
    {
        get
        {
            var window=NativeInput.Windows(ProcessId).SingleOrDefault(x=>IsBackendTitle(x.Title));
            if(window is null)return Wait<AutomationElement>(()=>null,"backend window",15000);
            if(_root is not null&&_rootHandle==window.Handle)return _root;
            _root=Wait(() =>
            {
                try { return Automation.FromHandle(new IntPtr(window.Handle)); }
                catch(Exception) { return null; }
            },"backend UIA root",15000);
            _rootHandle=window.Handle;
            return _root;
        }
    }

    public static string ReadLanguage(string contextRoot)
    {
        using var config=System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(contextRoot,"AppData","Config.json")));
        return config.RootElement.TryGetProperty("Language",out var value)?value.GetString()??"zh_Hans":"zh_Hans";
    }

    public static bool IsBackendTitle(string title)=>title is "后台管理" or "Backend" or "Classic Backend Shell" or "バックエンド管理" or "クラシック導播台";

    public void RefreshRoot()
    {
        _root=null;
        _rootHandle=0;
        _=Root;
    }

    public AutomationElement Find(AutomationElement root,string id,ControlType? type=null)
    {
        return Wait(()=> {
            var found=root.FindAllDescendants(cf=>type is null?cf.ByAutomationId(id):cf.ByAutomationId(id).And(cf.ByControlType(type.Value)));
            if(found.Length>1)throw new InvalidOperationException("Ambiguous AutomationId: "+id);
            return found.SingleOrDefault();
        },"UIA control "+id);
    }

    public static void Invoke(AutomationElement target,string action="uia-invoke")
    {
        var bounds=target.BoundingRectangle;
        var descriptor=new AutomationTarget(
            target.Properties.AutomationId.ValueOrDefault,
            target.Properties.Name.ValueOrDefault,
            target.Properties.ControlType.ValueOrDefault.ToString(),
            $"{bounds.Left},{bounds.Top},{bounds.Width},{bounds.Height}",
            null);
        NativeInput.ReportUiAction(action,new IntPtr(NativeInput.Foreground().Handle),descriptor);
        target.Patterns.Invoke.Pattern.Invoke();
    }

    public static T Wait<T>(Func<T?> read,string description,int timeoutMs=15000) where T:class
    {
        var clock=Stopwatch.StartNew();
        while(clock.ElapsedMilliseconds<timeoutMs)
        {
            var value=read();if(value is not null)return value;
            Thread.Sleep(100);
        }
        throw new TimeoutException("Waiting for "+description);
    }

    public void Click(AutomationElement element)
    {
        var rect=element.BoundingRectangle;
        var screenBounds=Screen.AllScreens.Select(screen=>screen.Bounds).Aggregate(Rectangle.Union);
        var backend=NativeInput.Windows(ProcessId).Single(window=>IsBackendTitle(window.Title));
        var windowBounds=NativeInput.WindowBounds(new IntPtr(backend.Handle));
        var center=new Point(rect.Left+rect.Width/2,rect.Top+rect.Height/2);
        var centerPixel=new System.Drawing.Point((int)center.X,(int)center.Y);
        if((element.Properties.IsEnabled.IsSupported && !element.IsEnabled) || element.Properties.IsOffscreen.ValueOrDefault || rect.Width<=0 || !screenBounds.Contains(centerPixel) || !windowBounds.Contains(centerPixel))throw new InvalidOperationException($"Control not clickable: name={element.Name}; enabled={element.IsEnabled}; offscreen={element.Properties.IsOffscreen.ValueOrDefault}; bounds={rect}; screens={screenBounds}; window={windowBounds}");
        NativeInput.RequireForeground(ProcessId);
        NativeInput.Click(new Point(rect.Left+rect.Width/2,rect.Top+rect.Height/2));
    }

    public void Navigate(string text)=>NavigateAny(text);

    public void NavigateSidebar(int index,params string[] texts)
    {
        if(index<0)throw new ArgumentOutOfRangeException(nameof(index));
        var root=Root;var viewport=Find(root,"MenuItemsScrollViewer");
        AutomationElement? Target()=>root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
            .Where(element=>texts.Any(text=>element.Name.Trim().Equals(text.Trim(),StringComparison.OrdinalIgnoreCase)))
            .Where(element=>element.BoundingRectangle.Width>0&&element.BoundingRectangle.Height>0
                &&element.BoundingRectangle.Left<viewport.BoundingRectangle.Right)
            .OrderBy(element=>element.BoundingRectangle.Left).FirstOrDefault();
        NativeInput.Activate(root.Properties.NativeWindowHandle.Value);
        var target=Target();
        if(target is not null)
        {
            for(var attempt=0;attempt<24;attempt++)
            {
                var area=viewport.BoundingRectangle;var bounds=target.BoundingRectangle;
                var center=new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2);
                if(center.Y>=area.Top&&center.Y<area.Bottom)break;
                if(viewport.Patterns.Scroll.IsSupported)
                    viewport.Patterns.Scroll.Pattern.Scroll(ScrollAmount.NoAmount,center.Y<area.Top?ScrollAmount.LargeDecrement:ScrollAmount.LargeIncrement);
                else { NativeInput.Move(new Point(area.Right-20,area.Bottom-20),80);NativeInput.Scroll(center.Y<area.Top?720:-720); }
                Thread.Sleep(100);RefreshRoot();root=Root;viewport=Find(root,"MenuItemsScrollViewer");target=Target()
                    ??throw new InvalidOperationException("Sidebar item disappeared while scrolling: "+string.Join(" / ",texts));
            }
            Click(target);
            Thread.Sleep(450);RefreshRoot();
            return;
        }
        var viewportBounds=viewport.BoundingRectangle;
        NativeInput.Click(new Point(viewportBounds.Left+80,viewportBounds.Top+20+44*index),180,120,350);
        Thread.Sleep(450);RefreshRoot();
    }

    public void NavigateAny(params string[] texts)
    {
        var current=Root;
        var handle=current.Properties.NativeWindowHandle.Value;
        var root=Wait(() =>
        {
            try { return Automation.FromHandle(handle); }
            catch(Exception) { return null; }
        },"fresh navigation root");
        _root=root;_rootHandle=handle.ToInt64();
        NativeInput.Activate(handle);
        var scrollViewer=Find(root,"MenuItemsScrollViewer");
        AutomationElement Target()=>root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
            .Where(element=>texts.Any(text=>element.Name.Trim().Contains(text.Trim(),StringComparison.Ordinal)))
            .Where(element=>element.BoundingRectangle.Width>0&&element.BoundingRectangle.Height>0)
            .Where(element=>element.BoundingRectangle.Left<scrollViewer.BoundingRectangle.Right)
            .OrderBy(element=>element.BoundingRectangle.Left).FirstOrDefault()
            ??throw new InvalidOperationException("Navigation target is not present: "+string.Join(" / ",texts));
        var target=Wait(()=>Target(),"navigation "+string.Join(" / ",texts));
        for(var attempt=0;attempt<40;attempt++)
        {
            var viewport=scrollViewer.BoundingRectangle;
            var bounds=target.BoundingRectangle;
            var center=new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2);
            if(center.Y>=viewport.Top&&center.Y<viewport.Bottom)break;
            if(scrollViewer.Patterns.Scroll.IsSupported)
            {
                scrollViewer.Patterns.Scroll.Pattern.Scroll(ScrollAmount.NoAmount,center.Y<viewport.Top?ScrollAmount.LargeDecrement:ScrollAmount.LargeIncrement);
            }
            else
            {
                try { NativeInput.Move(new Point(viewport.Right-24,viewport.Bottom-24),80);NativeInput.Scroll(center.Y<viewport.Top?720:-720); }
                catch(InvalidOperationException exception) { throw new InvalidOperationException("Navigation menu is not scrollable through UIA and the pointer fallback failed",exception); }
            }
            Thread.Sleep(100);
            root=Automation.FromHandle(handle);_root=root;scrollViewer=Find(root,"MenuItemsScrollViewer");target=Target();
        }
        Click(target);
    }

    public void CompleteOpenFile(string path)
    {
        path=Path.GetFullPath(path);if(!File.Exists(path))throw new FileNotFoundException("Import file missing",path);
        var modal=Wait(()=>NativeInput.Windows(ProcessId).SingleOrDefault(x=>x.ClassName=="#32770"),"file picker");
        NativeInput.Activate(new IntPtr(modal.Handle));
        var root=Automation.FromHandle(new IntPtr(modal.Handle));
        var edit=Find(root,"1148",ControlType.Edit);
        Click(edit);NativeInput.RequireForeground(ProcessId);
        NativeInput.Chord(0x11,0x41);NativeInput.Text(path);
        Thread.Sleep(300);NativeInput.Chord(0x0D);
        Wait(()=>NativeInput.Windows(ProcessId).All(x=>x.Handle!=modal.Handle)?new object():null,"file picker closed");
        NativeInput.Activate(Root.Properties.NativeWindowHandle.Value);
    }

    public void ExpectValue(string id,string expected)
    {
        Wait(()=>Find(Root,id,ControlType.Edit).AsTextBox().Text==expected?new object():null,"value "+id+" = "+expected);
    }

    public void OnField(string member)
    {
        AutomationElement Row()=>Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.DataItem))
            .Single(row=>row.FindFirstDescendant(cf=>cf.ByControlType(ControlType.Text).And(cf.ByName("上场").Or(cf.ByName("下场")))) is not null
                && row.FindAllDescendants(cf=>cf.ByControlType(ControlType.Edit)).Any(edit=>edit.Patterns.Value.IsSupported && edit.Patterns.Value.Pattern.Value.Value==member));
        var row=Row();
        if(row.FindFirstDescendant(cf=>cf.ByName("下场").And(cf.ByControlType(ControlType.Text))) is not null)return;
        var label=row.FindAllDescendants(cf=>cf.ByName("上场").And(cf.ByControlType(ControlType.Text))).Single();
        Click(label);
        Wait(()=>Row().FindFirstDescendant(cf=>cf.ByName("下场").And(cf.ByControlType(ControlType.Text))),member+" on field");
    }

    public void OpenFront(string label)
    {
        NavigateAny("前台管理","Frontend Management","フロントエンド管理");
        var frontTab=Wait(()=>Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
            .SingleOrDefault(element=>element.Name.Trim() is "前台窗口" or "Frontend Windows" or "All frontend windows" or "フロントウィンドウ" or "全てのフロントエンド画面"),"frontend windows tab");
        Click(frontTab);
        var row=Wait(()=>Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.DataItem))
            .SingleOrDefault(x=>x.Properties.Name.ValueOrDefault?.EndsWith("FrontedWindowManageItem")==true && x.FindFirstDescendant(cf=>cf.ByName(label).And(cf.ByControlType(ControlType.Text))) is not null),"front window card "+label);
        var button=row.FindAllDescendants(cf=>cf.ByName("启动").And(cf.ByControlType(ControlType.Button))).Single();
        Click(button);
    }

    public void PickSurvivor(int index,string pinyin,string character)
    {
        Navigate("选择角色");
        var host=Find(Root,"FirstSurvivorPickSelectorHost");
        var combos=host.FindAllDescendants(cf=>cf.ByControlType(ControlType.ComboBox));
        if(combos.Length!=4)throw new InvalidOperationException("Expected exactly four survivor selectors");
        var edit=Find(combos[index],"PART_EditableTextBox",ControlType.Edit);
        Click(edit);NativeInput.Chord(0x11,0x41);NativeInput.Text(pinyin);NativeInput.Chord(0x20);
        Wait(()=>edit.AsTextBox().Text==character?new object():null,"pinyin resolved to "+character);
        Thread.Sleep(400);
        // Use the real confirm button. Search text alone is only a preview,
        // and not a proof of a committed character selection.
        NativeInput.RequireForeground(ProcessId);
        NativeInput.Chord(0x09); // CharacterSelector explicitly implements Tab confirmation.
        Thread.Sleep(1000);
    }
    public void FormatBo3()
    {
        CloseInfoBarIfOpen();
        DismissNotifications();
        NativeInput.Activate(Root.Properties.NativeWindowHandle.Value);
        var later=Root.FindAllDescendants(cf=>cf.ByName("稍后阅读").And(cf.ByControlType(ControlType.Button)));
        if(later.Length==1){Click(later[0]);_root=null;NativeInput.Activate(Root.Properties.NativeWindowHandle.Value);}
        var bo3=Wait(()=>Root.FindAllDescendants(cf=>cf.ByName("BO3").And(cf.ByControlType(ControlType.RadioButton))).SingleOrDefault(),"BO3 format control");
        Click(bo3);
    }

    /// <summary>Require the built-in BPUI before any demonstration output is recorded.</summary>
    public string RequireBuiltInLayoutActive(string? contextRoot=null)
    {
        // Isolated PromoCapture profiles use the same active-package.json that
        // FrontedLayoutPackageManager reads. Checking that source of truth avoids
        // a fragile UIA search for localized nested tabs while retaining the
        // UI fallback for callers without a profile path.
        if(!string.IsNullOrWhiteSpace(contextRoot))
        {
            var statePath=Path.Combine(Path.GetFullPath(contextRoot),"AppData","FrontedLayoutPackages","active-package.json");
            if(!File.Exists(statePath))return "builtin (profile state)";
            using var state=System.Text.Json.JsonDocument.Parse(File.ReadAllText(statePath));
            var packageId=state.RootElement.TryGetProperty("PackageId",out var value)?value.GetString():null;
            if(string.Equals(packageId,"builtin",StringComparison.OrdinalIgnoreCase))return "builtin (profile state)";
            throw new InvalidOperationException("Demo capture requires the built-in BPUI; active layout is: "+packageId);
        }
        DismissNotifications();
        var later=Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Button))
            .SingleOrDefault(element=>element.Name is "稍后阅读" or "Read later" or "後で読む");
        if(later is not null)
        {
            Click(later);
            Thread.Sleep(250);
        }
        NavigateAny("前台管理","Frontend Management","フロントエンド管理");
        Thread.Sleep(450);
        RefreshRoot();
        var active=Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
            .SingleOrDefault(element=>element.Name.Contains("(builtin)",StringComparison.Ordinal));
        if(active is not null)
        {
            if(!active.Name.Contains("(builtin)",StringComparison.Ordinal))
                throw new InvalidOperationException("Demo capture requires the built-in BPUI; active layout is: "+active.Name);
            return active.Name;
        }
        var frontTab=Wait(()=>Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
            .Where(element=>element.Name.Trim() is "前台窗口" or "Frontend Windows" or "All frontend windows" or "フロントウィンドウ" or "全てのフロントエンド画面")
            .Where(element=>element.BoundingRectangle.Width>0&&element.BoundingRectangle.Height>0).OrderBy(element=>element.BoundingRectangle.Top).FirstOrDefault(),"frontend windows tab",30000);
        NativeInput.Activate(Root.Properties.NativeWindowHandle.Value);
        Click(frontTab);
        Thread.Sleep(150);
        RefreshRoot();
        var packageTab=Wait(()=>Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
            .Where(element=>element.Name.Trim() is "布局包" or "Layout Packages" or "レイアウトパッケージ")
            .Where(element=>element.BoundingRectangle.Width>0&&element.BoundingRectangle.Height>0).OrderBy(element=>element.BoundingRectangle.Top).FirstOrDefault(),"layout packages tab",30000);
        NativeInput.Activate(Root.Properties.NativeWindowHandle.Value);
        Click(packageTab);
        Thread.Sleep(150);
        RefreshRoot();
        active=Wait(()=>Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.Text))
            .SingleOrDefault(element=>element.Name.Contains("(builtin)",StringComparison.Ordinal)),"active layout package label",30000);
        if(!active.Name.Contains("(builtin)",StringComparison.Ordinal))
            throw new InvalidOperationException("Demo capture requires the built-in BPUI; active layout is: "+active.Name);
        return active.Name;
    }

    public AutomationElement WaitForInfoBarCloseButton(int timeoutMs=5000)
    {
        return Wait(() =>
        {
            var window=NativeInput.Windows(ProcessId).Single(x=>IsBackendTitle(x.Title));
            var client=NativeInput.WindowBounds(new IntPtr(window.Handle));
            return VisibleInfoBarCloseButtons(Root,client).FirstOrDefault();
        },"InfoBar close button",timeoutMs);
    }

    public bool CloseInfoBarIfOpen()
    {
        var closedAny=false;
        for(var attempt=0;attempt<3;attempt++)
        {
            var root=Root;
            var window=NativeInput.Windows(ProcessId).Single(x=>IsBackendTitle(x.Title));
            var client=NativeInput.WindowBounds(new IntPtr(window.Handle));
            var matches=VisibleInfoBarCloseButtons(root,client);
            if(matches.Length==0)return closedAny;
            var close=matches[0];
            NativeInput.Activate(root.Properties.NativeWindowHandle.Value);
            var bounds=close.BoundingRectangle;
            NativeInput.Move(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),100);
            if(close.Patterns.Invoke.IsSupported)Invoke(close,"uia-invoke-infobar-close");
            Thread.Sleep(150);
            RefreshRoot();
            var afterInvoke=VisibleInfoBarCloseButtons(Root,client);
            if(afterInvoke.Length>=matches.Length)
            {
                close=afterInvoke[0];
                Click(close);
                Thread.Sleep(180);
                RefreshRoot();
                afterInvoke=VisibleInfoBarCloseButtons(Root,client);
            }
            if(afterInvoke.Length>=matches.Length)
                throw new TimeoutException("InfoBar close button remained visible after Invoke and physical click");
            closedAny=true;
        }
        if(VisibleInfoBarCloseButtons(Root,NativeInput.WindowBounds(Root.Properties.NativeWindowHandle.Value)).Length>0)
            throw new InvalidOperationException("More than three InfoBars remained visible after close attempts");
        return closedAny;
    }

    private static AutomationElement[] VisibleInfoBarCloseButtons(AutomationElement root,Rectangle client)
    {
        return root.FindAllDescendants(cf=>cf.ByAutomationId("CloseButton").And(cf.ByControlType(ControlType.Button)))
            .Where(button=>
            {
                var bounds=button.BoundingRectangle;
                return bounds.Width>0&&bounds.Height>0&&client.Contains(new System.Drawing.Point((int)(bounds.Left+bounds.Width/2),(int)(bounds.Top+bounds.Height/2)));
            }).ToArray();
    }
    private void DismissNotifications()
    {
        foreach(var notification in NativeInput.Windows(ProcessId).Where(window=>window.Title=="Notification"))
        {
            var handle=new IntPtr(notification.Handle);
            var root=Automation.FromHandle(handle);
            var cancel=root.FindAllDescendants(cf=>cf.ByName("Cancel").And(cf.ByControlType(ControlType.Button))).SingleOrDefault();
            if(cancel is null)continue;
            var bounds=cancel.BoundingRectangle;
            NativeInput.Activate(handle);
            NativeInput.Click(new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2),180,100,220);
            Wait(()=>NativeInput.Windows(ProcessId).All(window=>window.Handle!=notification.Handle)?new object():null,"notification closed",5000);
        }
    }
    public void ChooseCharacter(string hostId,int index,string pinyin,string character)
    {
        var host=Find(Root,hostId);
        var combos=host.FindAllDescendants(cf=>cf.ByControlType(ControlType.ComboBox));
        if(index<0 || index>=combos.Length)throw new InvalidOperationException("Selector index is not present");
        ChooseCharacter(combos[index],pinyin,character);
    }
    public void ChooseCharacter(AutomationElement combo,string pinyin,string character)
    {
        var edit=combo.FindFirstDescendant(cf=>cf.ByAutomationId("PART_EditableTextBox").And(cf.ByControlType(ControlType.Edit)))
            ??combo.FindFirstDescendant(cf=>cf.ByControlType(ControlType.Edit))
            ??throw new InvalidOperationException("Character selector has no editable search box");
        EnsureInContentViewport(edit);
        Click(edit);edit.Focus();Thread.Sleep(120);NativeInput.Chord(0x11,0x41);NativeInput.Text(pinyin);NativeInput.Chord(0x20);
        Wait(()=>edit.AsTextBox().Text==character?new object():null,"resolved "+character);
        Thread.Sleep(400);NativeInput.RequireForeground(ProcessId);NativeInput.Chord(0x09);Thread.Sleep(700);
    }
    public void EnsureInContentViewport(AutomationElement element)
    {
        var viewport=Find(Root,"RootNavigation").BoundingRectangle;
        for(var attempt=0;attempt<40;attempt++)
        {
            var bounds=element.BoundingRectangle;
            var center=new Point(bounds.Left+bounds.Width/2,bounds.Top+bounds.Height/2);
            if(center.X>=viewport.Left&&center.X<viewport.Right&&center.Y>=viewport.Top&&center.Y<viewport.Bottom)return;
            NativeInput.Activate(Root.Properties.NativeWindowHandle.Value);
            NativeInput.Move(new Point(viewport.Right-100,viewport.Bottom-40),80);
            NativeInput.Scroll(center.Y<viewport.Top?720:-720);Thread.Sleep(100);
        }
        throw new TimeoutException("Character selector remained outside the content viewport: "+element.BoundingRectangle);
    }

    public void Dispose()=>Automation.Dispose();
}
