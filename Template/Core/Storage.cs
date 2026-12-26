using System;
using System.IO;
using System.Text.Json;

namespace IndieKit;

public record Preferences(int Effects = 70, int Music = 60, int Ambience = 50, bool Muted = false)
{
    public static Preferences Decode(string json)
    {
        var p = JsonSerializer.Deserialize<Preferences>(json);
        return p != null && p.Effects is >=0 and <=100 && p.Music is >=0 and <=100
            && p.Ambience is >=0 and <=100 ? p : throw new InvalidDataException("设置超出范围");
    }
}

public sealed class NewerSaveException() : IOException("此存档需要更高版本的游戏");

public enum Source { New, Current, Backup, Unreadable }

public sealed class Storage<T>(string directory, Func<string,T> decode, Func<T> fresh) where T : class
{
    public string PathFor(int slot) => slot is >=1 and <=3
        ? Path.Combine(directory, $"slot-{slot}.json") : throw new ArgumentOutOfRangeException(nameof(slot));

    private T Read(string file)
    {
        if (new FileInfo(file).Length > 4*1024*1024) throw new InvalidDataException("文件过大");
        return decode(File.ReadAllText(file));
    }

    public (T Value, Source From) Load(int slot)
    {
        string path = PathFor(slot);
        bool exists = false;
        foreach (var file in new[]{path,path+".bak"})
        {
            if (!File.Exists(file)) continue;
            exists = true;
            try { return (Read(file),file==path ? Source.Current : Source.Backup); }
            catch (NewerSaveException) { return (fresh(), Source.Unreadable); }
            catch (Exception e) when (e is JsonException or InvalidDataException) { }
        }
        return (fresh(),exists ? Source.Unreadable : Source.New);
    }

    public void Save(int slot,T value)
    {
        string path = PathFor(slot);
        var source = Load(slot).From;
        if (source == Source.Unreadable) throw new InvalidDataException("现有文件不可读，拒绝覆盖");
        Directory.CreateDirectory(directory);
        string temp = path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try
        {
            using (var output = new FileStream(temp,FileMode.CreateNew,FileAccess.Write))
            {
                JsonSerializer.Serialize(output,value);
                output.Flush(true);
            }
            Read(temp);
            if (source == Source.Current) File.Replace(temp,path,path+".bak");
            else File.Move(temp,path,true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
