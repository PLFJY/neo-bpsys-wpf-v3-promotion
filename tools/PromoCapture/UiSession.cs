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
    public AutomationElement Root => Automation.FromHandle(new IntPtr(NativeInput.Windows(ProcessId).Single(x=>x.Title is "后台管理" or "Backend").Handle));

    public AutomationElement Find(AutomationElement root,string id,ControlType? type=null)
    {
        return Wait(()=> {
            var found=root.FindAllDescendants(cf=>type is null?cf.ByAutomationId(id):cf.ByAutomationId(id).And(cf.ByControlType(type.Value)));
            if(found.Length>1)throw new InvalidOperationException("Ambiguous AutomationId: "+id);
            return found.SingleOrDefault();
        },"UIA control "+id);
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
        if((element.Properties.IsEnabled.IsSupported && !element.IsEnabled) || element.Properties.IsOffscreen.ValueOrDefault || rect.Width<=0 || !SystemInformation.VirtualScreen.IntersectsWith(rect))throw new InvalidOperationException("Control not clickable");
        NativeInput.RequireForeground(ProcessId);
        NativeInput.Click(new Point(rect.Left+rect.Width/2,rect.Top+rect.Height/2));
    }

    public void Navigate(string text)
    {
        var root=Root;NativeInput.Activate(root.Properties.NativeWindowHandle.Value);
        var target=Wait(()=>root.FindAllDescendants(cf=>cf.ByName(text).And(cf.ByControlType(ControlType.Text))).SingleOrDefault(),"navigation "+text);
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
        Navigate("前台管理");
        var row=Root.FindAllDescendants(cf=>cf.ByControlType(ControlType.DataItem))
            .Single(x=>x.Properties.Name.ValueOrDefault?.EndsWith("FrontedWindowManageItem")==true && x.FindFirstDescendant(cf=>cf.ByName(label).And(cf.ByControlType(ControlType.Text))) is not null);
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
        NativeInput.Activate(Root.Properties.NativeWindowHandle.Value);
        var later=Root.FindAllDescendants(cf=>cf.ByName("稍后阅读").And(cf.ByControlType(ControlType.Button)));
        if(later.Length==1)Click(later[0]);
        Click(Root.FindAllDescendants(cf=>cf.ByName("BO3").And(cf.ByControlType(ControlType.RadioButton))).Single());
    }
    public void ChooseCharacter(string hostId,int index,string pinyin,string character)
    {
        var host=Find(Root,hostId);
        var combos=host.FindAllDescendants(cf=>cf.ByControlType(ControlType.ComboBox));
        if(index<0 || index>=combos.Length)throw new InvalidOperationException("Selector index is not present");
        var edit=Find(combos[index],"PART_EditableTextBox",ControlType.Edit);
        Click(edit);NativeInput.Chord(0x11,0x41);NativeInput.Text(pinyin);NativeInput.Chord(0x20);
        Wait(()=>edit.AsTextBox().Text==character?new object():null,"resolved "+character);
        Thread.Sleep(400);NativeInput.RequireForeground(ProcessId);NativeInput.Chord(0x09);Thread.Sleep(700);
    }

    public void Dispose()=>Automation.Dispose();
}
