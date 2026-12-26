using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace IndieKit;

public record Spot(string Id, float X, float Z);

public record Level(string Goal, string Item, string Reward, Spot[] Points, Spot Target)
{
    public static Level Parse(string json)
    {
        var l = JsonSerializer.Deserialize<Level>(json) ?? throw new InvalidDataException();
        if (l.Points == null || l.Points.Length == 0 || l.Target == null ||
            string.IsNullOrWhiteSpace(l.Goal) || string.IsNullOrWhiteSpace(l.Item) ||
            string.IsNullOrWhiteSpace(l.Reward) || l.Item == l.Reward)
            throw new InvalidDataException("任务配置不完整");
        var ids = new HashSet<string>();
        foreach (var p in l.Points.Append(l.Target))
            if (p == null || string.IsNullOrWhiteSpace(p.Id) || !ids.Add(p.Id) ||
                !float.IsFinite(p.X+p.Z) || Math.Abs(p.X)>6 || Math.Abs(p.Z)>3.5)
                throw new InvalidDataException("点位越界或 ID 重复");
        return l;
    }
}

public sealed class Progress
{
    public int Version { get; set; } = 1;
    public Dictionary<string,int> Bag { get; set; } = new();
    public HashSet<string> Collected { get; set; } = new();
    public HashSet<string> Completed { get; set; } = new();
    public float X { get; set; }
    public float Z { get; set; } = 2;

    public int Count(string id) => Bag.GetValueOrDefault(id);

    public bool Collect(string id, string item)
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(item) ||
            Count(item) == int.MaxValue || !Collected.Add(id)) return false;
        Bag[item] = Count(item) + 1;
        return true;
    }

    public bool Complete(string quest, string cost, int amount, string reward)
    {
        if (string.IsNullOrWhiteSpace(quest) || string.IsNullOrWhiteSpace(cost) ||
            string.IsNullOrWhiteSpace(reward) || amount <= 0 || Count(cost) < amount ||
            Count(reward) == int.MaxValue || !Completed.Add(quest)) return false;
        Bag[cost] -= amount;
        Bag[reward] = Count(reward) + 1;
        return true;
    }

    public bool Valid() => Version == 1 && Bag != null && Collected != null && Completed != null
        && Bag.All(pair => pair.Value >= 0 && !string.IsNullOrWhiteSpace(pair.Key))
        && !Collected.Any(string.IsNullOrWhiteSpace) && !Completed.Any(string.IsNullOrWhiteSpace)
        && float.IsFinite(X) && float.IsFinite(Z);

    public static Progress Decode(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("Version",out var v)
            || v.ValueKind != JsonValueKind.Number || !v.TryGetInt32(out int version)
            || version<0) throw new InvalidDataException("无法识别存档版本");
        if (version>1) throw new NewerSaveException();
        if (!root.TryGetProperty("Bag",out _) ||
            !root.TryGetProperty("Collected",out _) || !root.TryGetProperty("Completed",out _))
            throw new InvalidDataException("无法识别存档格式");
        var state = JsonSerializer.Deserialize<Progress>(json) ?? throw new InvalidDataException();
        // V0 did not store player position.
        if (version == 0) { state.Version = 1; state.X = 0; state.Z = 2; }
        if (!state.Valid()) throw new InvalidDataException("存档数据无效");
        return state;
    }
}
