using Godot;
using System;
using System.IO;
using IndieKit;

namespace Workshop;

public partial class Main : Node3D
{
    Level level;
    Progress state;
    Preferences options;
    Storage<Progress> saves;
    Storage<Preferences> prefs;
    Sound sound;
    Island island;
    Label heading, goal, hint, banner;
    int slot = 1;
    bool paused;
    float time, remaining;
    string message = "";
    bool Done => state.Completed.Contains(level.Goal);
    Vector2 Position2 => new(state.X,state.Z);
    static readonly Rect2 Bounds = new(-6,-3.5f,12,7);
    static Vector2 At(Spot p) => new(p.X,p.Z);

    public override void _Ready()
    {
        string mode = OS.HasFeature("editor") ? "Development" : "Profiles";
#if DEBUG
        checking=Array.Exists(OS.GetCmdlineUserArgs(),a=>a=="--verify");
        if(checking) mode="Checks/"+Guid.NewGuid().ToString("N");
#endif
        string dir=ProjectSettings.GlobalizePath("user://"+mode);
        saves=new(Path.Combine(dir,"Saves"),Progress.Decode,()=>new Progress());
        prefs=new(Path.Combine(dir,"Settings"),Preferences.Decode,()=>new Preferences());
        options=prefs.Load(1).Value;
        level=Level.Parse(Godot.FileAccess.GetFileAsString("res://Content/level.json"));
        Controls.Bind();
        sound=new Sound(this); sound.Apply(options);
        island=new Island(this); island.Build(level);
        MakeHud();
        LoadSlot();
        Refresh(Vector2.Zero);
        GD.Print("INDIE_READY ",mode);
    }

    void MakeHud()
    {
        var ui=new CanvasLayer(); AddChild(ui);
        var font=new FontFile{Data=Godot.FileAccess.GetFileAsBytes("res://Assets/Font.bytes")};
        Label Text(string text,Control.LayoutPreset anchor,Vector2 offset,Vector2 size,int px,string ink,bool center=false)
        {
            var label=new Label{Text=text,HorizontalAlignment=center?HorizontalAlignment.Center:HorizontalAlignment.Left,
                VerticalAlignment=VerticalAlignment.Center};
            ui.AddChild(label); label.SetAnchorsAndOffsetsPreset(anchor);
            label.Size=size; label.Position+=offset;
            label.AddThemeFontOverride("font",font);
            label.AddThemeFontSizeOverride("font_size",px);
            label.AddThemeColorOverride("font_color",new Color(ink));
            label.AddThemeStyleboxOverride("normal",new StyleBoxFlat{BgColor=new("112f40ed"),
                CornerRadiusBottomLeft=14,CornerRadiusBottomRight=14,CornerRadiusTopRight=14,CornerRadiusTopLeft=14,
                ContentMarginLeft=20,ContentMarginRight=20});
            return label;
        }
        heading=Text((string)ProjectSettings.GetSetting("application/config/name"),Control.LayoutPreset.TopLeft,new(32,27),new(180,58),26,"ffdf90");
        goal=Text("",Control.LayoutPreset.TopRight,new(-422,27),new(390,58),21,"fff4d8",true);
        hint=Text("",Control.LayoutPreset.CenterBottom,new(-480,-83),new(960,54),19,"f9f4e6",true);
        banner=Text("",Control.LayoutPreset.Center,new(-310,-45),new(620,90),24,"ffdf90",true);
    }

    void Notify(string msg) { message=msg; remaining=1.7f; }
    void LoadSlot()
    {
        var loaded=saves.Load(slot); state=loaded.Value;
        if (loaded.From==Source.Backup) Notify("主档损坏，已读取备份");
        if (loaded.From==Source.Unreadable) Notify("存档不可读，已保护原文件，请切换槽位");
    }

    bool Store(Action write)
    {
        try { write(); return true; }
        catch (Exception e) when(e is IOException or UnauthorizedAccessException or InvalidDataException) {
            Notify("写入失败 · "+e.Message); return false;
        }
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if(e.IsActionPressed("pause")) paused=!paused;
        else if(e.IsActionPressed("mute")) {
            options=options with{Muted=!options.Muted};
            sound.Apply(options);
            Store(()=>prefs.Save(1,options));
        }
        else if(e.IsActionPressed("save")) { if(Store(()=>saves.Save(slot,state))) Notify("进度已保存"); }
        else if(e.IsActionPressed("load")) { Notify("已读取进度"); LoadSlot(); }
        else if(e is InputEventKey {Pressed:true,Echo:false,Keycode:Key.Tab}) {
            if (Store(()=>saves.Save(slot,state))) { slot=slot%3+1; LoadSlot(); }
            else if(saves.Load(slot).From==Source.Unreadable) {slot=slot%3+1;LoadSlot();}
        }
        else if(!paused && e.IsActionPressed("use")) Interact();
    }

    Spot Nearby()
    {
        foreach(var p in level.Points)
            if(!state.Collected.Contains(p.Id) && Position2.DistanceTo(At(p))<=1.25f) return p;
        return Position2.DistanceTo(At(level.Target))<=1.65f ? level.Target : null;
    }
    void Interact()
    {
        var p=Nearby();
        if(p==null || Done) return;
        bool delivery=p==level.Target;
        bool changed=delivery ? state.Complete(level.Goal,level.Item,level.Points.Length,level.Reward)
                              : state.Collect(p.Id,level.Item);
        if(!changed) { Notify("还需要找到其余灯芯"); return; }
        sound.Click(delivery);
        Store(()=>saves.Save(slot,state));
    }
    void Refresh(Vector2 dir)
    {
        island.Update(state,Done,dir,time);
        var p=Nearby();
        string objective=Done ? "灯塔已点亮  ·  徽章 +1" :
            p!=null && p!=level.Target ? "E 拾取灯芯" :
            state.Count(level.Item)>=level.Points.Length ? "到灯塔前按 E 点亮" :
            $"收集灯芯   {state.Count(level.Item)} / {level.Points.Length}";
        goal.Text=$"存档 {slot}    /    {objective}";
        hint.Text=$"WASD 移动      E 互动      F5 保存      F9 读取      Tab 换档      M {(options.Muted?"开声音":"静音")}      Esc 暂停";
        banner.Visible=paused||remaining>0;
        banner.Text=paused?"已暂停    ·    按 Esc 继续":message;
    }
    public override void _Process(double delta)
    {
        float dt=(float)delta;
        var dir=paused?Vector2.Zero:Input.GetVector("left","right","up","down");
        if(!paused) {
            time+=dt; remaining-=dt;
            var next=Controls.Move(Position2,dir,4.1f,Math.Min(dt,.1f),Bounds);
            // Keep the character outside the tower base.
            var away=next-At(level.Target);
            if(away.Length()<1) next=At(level.Target)+(away.IsZeroApprox()?Vector2.Down:away.Normalized());
            next=next.Clamp(Bounds.Position,Bounds.End);
            state.X=next.X; state.Z=next.Y;
        }
        Refresh(dir);
#if DEBUG
        if(checking) CheckFrame();
#endif
    }
}
