#if DEBUG
using Godot;
using System;
using System.IO;
using IndieKit;

namespace Workshop;

public partial class Main
{
    bool checking;
    int frame;
    void CheckFrame()
    {
        void KeyDown(Key key) => _UnhandledInput(new InputEventKey{Keycode=key,Pressed=true});
        void Require(bool ok,string label) { if(!ok) throw new Exception(label); }
        void Capture(string name) {
            string output=OS.GetEnvironment("INDIE_CAPTURE");
            if(!string.IsNullOrEmpty(output) && DisplayServer.GetName()!="headless")
                Require(GetViewport().GetTexture().GetImage().SavePng(Path.Combine(output,name+".png"))==Error.Ok,"截图");
        }
        try {
            switch(++frame){
                case 4:
                    Capture("start");
                    Require(saves.Load(1).From==Source.New && !Done,"干净新档");
                    Input.ActionPress("right"); break;
                case 9:
                    Input.ActionRelease("right");
                    Require(state.X>0,"移动");
                    KeyDown(Key.Escape); Require(paused,"暂停");
                    KeyDown(Key.M); Require(AudioServer.IsBusMute(0) && prefs.Load(1).Value.Muted,"声音");
                    KeyDown(Key.M); KeyDown(Key.Escape);
                    foreach(var p in level.Points){
                        state.X=p.X;state.Z=p.Z; KeyDown(Key.E); KeyDown(Key.E);
                    }
                    Require(state.Count(level.Item)==level.Points.Length,"拾取");
                    state.X=level.Target.X;state.Z=level.Target.Z;KeyDown(Key.E);KeyDown(Key.E);
                    Require(Done && state.Count(level.Reward)==1,"提交");
                    KeyDown(Key.Tab);Require(!Done && slot==2,"槽位隔离");
                    KeyDown(Key.Tab);KeyDown(Key.Tab);
                    Require(Done && slot==1,"保存恢复");
                    break;
                case 37:
                    Capture("complete");
                    GD.Print("INDIE_SCENE_OK"); GetTree().Quit(); break;
            }
        } catch(Exception ex) { GD.PrintErr(ex); GetTree().Quit(1); }
    }
}
#endif
