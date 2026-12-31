namespace IndieKit.Examples;

// One hive, one active batch. Snapshot the flower before the crop can disappear.
public sealed record Batch(string Flower, int StartedOn);
public sealed class Hive
{
    public Batch? Active { get; private set; }
    public bool Start(string flower, int day)
    {
        if (day < 1 || Active != null || string.IsNullOrWhiteSpace(flower)) return false;
        Active = new(flower, day);
        return true;
    }

    public string? Collect(int day)
    {
        if (Active is not { } batch || day <= batch.StartedOn) return null;
        Active = null;
        return batch.Flower;
    }
}

// Single-threaded simulation, one product. Tickets include a unique order number.
// All public decisions complete synchronously, without yielding to UI or timers.
public sealed class Pantry
{
    readonly HashSet<string> held = new();
    readonly HashSet<string> finished = new();
    public int Stock { get; private set; }
    public int Available => Stock - held.Count;
    public int Served { get; private set; }
    public int Sent { get; private set; }

    public Pantry(int initial)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(initial);
        Stock = initial;
    }

    public bool Hold(string ticket) => Available > 0 && !string.IsNullOrWhiteSpace(ticket)
        && !finished.Contains(ticket) && held.Add(ticket);

    public bool Close(string ticket, bool serve)
    {
        if (!held.Remove(ticket)) return false;
        finished.Add(ticket);
        if (serve) { Stock--; Served++; }
        return true;
    }

    public bool SendOne(Branch destination)
    {
        ArgumentNullException.ThrowIfNull(destination);
        if (Available == 0 || !destination.Receive()) return false;
        Stock--; Sent++;
        return true;
    }
}

public sealed class Branch
{
    public int Stock { get; private set; }
    public int Entries { get; private set; }
    public int LastEntryDay { get; private set; }
    public int LastScore { get; private set; }

    internal bool Receive()
    {
        if (Stock >= 3) return false;
        Stock++;
        return true;
    }

    // The caller verifies opening hours, seating and recipe. Cancel never calls Finish.
    public bool Finish(int day, int hits, bool theme, bool manager, bool fresh)
    {
        if (day <= LastEntryDay || Stock == 0 || hits is < 0 or > 3) return false;
        LastScore = 46 + 12 * hits + (theme ? 8 : 0) + (manager ? 4 : 0) + (fresh ? 6 : 0);
        LastEntryDay = day;
        Stock--; Entries++;
        return true;
    }
}

public static class Fishing
{
    // Integer grams. Current ties favor the player. Zero means already ahead or tied.
    public static long Needed(IEnumerable<int> catches, long rival)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rival);
        var best = catches.Where(g => g > 0).OrderDescending().Take(3).ToArray();
        long deficit = rival - best.Sum(g => (long)g);
        return deficit <= 0 ? 0 : deficit + (best.Length == 3 ? best[2] : 0);
    }
}

public static class Floor
{
    // '.' walkable, '#' wall, 'E' entrance, 'T' table, 'C' chair.
    // This example validates one table. A chair must border a reachable aisle.
    public static bool CanServe(string[] map, int seats)
    {
        if (map.Length == 0 || seats < 1 || map.Any(row => row.Length != map[0].Length))
            return false;
        int w = map[0].Length, h = map.Length;
        var grid = string.Concat(map);
        if (grid.Count(c => c == 'E') != 1 || grid.Count(c => c == 'T') != 1) return false;
        IEnumerable<int> Adjacent(int i)
        {
            if (i % w > 0) yield return i - 1;
            if (i % w + 1 < w) yield return i + 1;
            if (i >= w) yield return i - w;
            if (i + w < w * h) yield return i + w;
        }

        int start = grid.IndexOf('E');
        var open = new Queue<int>();
        var reached = new HashSet<int> { start };
        open.Enqueue(start);
        while (open.TryDequeue(out int cell))
            foreach (int n in Adjacent(cell))
                if (grid[n] == '.' && reached.Add(n)) open.Enqueue(n);

        var sides = Adjacent(grid.IndexOf('T')).ToArray();
        return sides.Any(reached.Contains)
            && sides.Count(i => grid[i] == 'C' && Adjacent(i).Any(reached.Contains)) >= seats;
    }
}
