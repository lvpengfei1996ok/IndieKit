using Godot;
using System;

namespace IndieKit;

public sealed class Sound
{
    readonly AudioStreamPlayer effect = new(){Bus="Effects",MaxPolyphony=3};
    public Sound(Node owner)
    {
        foreach (string bus in new[]{"Music","Ambience","Effects"})
            if (AudioServer.GetBusIndex(bus)<0) {
                AudioServer.AddBus();
                AudioServer.SetBusName(AudioServer.BusCount-1,bus);
            }
        owner.AddChild(effect);
    }
    public void Apply(Preferences p)
    {
        AudioServer.SetBusMute(0,p.Muted);
        Volume("Music",p.Music); Volume("Ambience",p.Ambience); Volume("Effects",p.Effects);
    }
    static void Volume(string name,int value)
        => AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex(name),Mathf.LinearToDb(Math.Max(0.0001f,value/100f)));

    // Short, non-musical feedback. Replace the stream with an authored clip as needed.
    public void Click(bool success)
    {
        int n = success ? 8400 : 3400;
        byte[] data = new byte[n*2];
        for(int i=0;i<n;i++){
            double t = i/24000.0;
            short s=(short)(10000*Math.Sin(t*(success ? 3600 : 6300)+t*t*9300)*Math.Exp(-t*32));
            data[2*i]=(byte)s; data[2*i+1]=(byte)(s>>8);
        }
        effect.Stream = new AudioStreamWav {Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=24000,Data=data};
        effect.Play();
    }
}
