using IndieKit.Examples;
using System.Numerics;

int checks = 0;
void Check(bool value, string label)
{
    if (!value) throw new InvalidOperationException(label);
    checks++;
}

var hive = new Hive();
Check(hive.Start("clover", 1) && hive.Collect(1) == null, "not ready today");
Check(!hive.Start("berry", 7) && hive.Collect(7) == "clover", "no overwrite or spoilage");
Check(hive.Collect(7) == null, "one payout per batch");

var pantry = new Pantry(3);
var shop = new Branch();
Check(pantry.Hold("hall:23") && pantry.Hold("roof:24") && pantry.Hold("delivery:25"), "shared stock");
Check(!pantry.SendOne(shop), "delivery cannot be diverted");
Check(pantry.Close("hall:23", false) && pantry.SendOne(shop), "cancel releases exactly one");
Check(!pantry.Hold("hall:23") && !pantry.Close("hall:23", true), "stale order");
Check(pantry.Close("roof:24", true) && pantry.Stock == 1 && pantry.Available == 0, "one sale");
Check(!shop.Finish(1, 4, true, true, true) && shop.Stock == 1, "invalid attempt");
Check(shop.Finish(1, 3, true, true, true) && shop.LastScore == 100, "perfect entry");
Check(pantry.Close("delivery:25", false) && pantry.SendOne(shop), "restock");
Check(!shop.Finish(1, 0, false, false, false) && shop.Stock == 1, "no repeat entry");
Check(shop.Finish(2, 0, false, false, false) && shop.LastScore == 46, "next day");
Check(Fishing.Needed([230, 170, 100, 90], 560) == 160, "replace the lightest");
Check(Fishing.Needed([230, 170], 560) == 160, "empty third place");
Check(Fishing.Needed([230, 170, 160], 560) == 0, "tie favors player");
Check(Floor.CanServe(["E....", ".CTC.", "....."], 2), "two accessible seats");
Check(!Floor.CanServe(["E....", ".CT#.", "....."], 2), "missing seat");
Check(!Floor.CanServe(["E....", "..#..", ".CTC.", "..#..", "....."], 2), "no serving side");
Check(!Floor.CanServe(["E....", "##...", "#CTC.", "##..."], 2), "trapped chair");

var rng = new Random(42);
pantry = new Pantry(250);
shop = new Branch();
for (int i = 0; i < 5000; i++)
{
    var ticket = $"table:{rng.Next(350)}";
    switch (rng.Next(4))
    {
        case 0: pantry.Hold(ticket); break;
        case 1: pantry.Close(ticket, rng.Next(2) == 0); break;
        case 2: pantry.SendOne(shop); break;
        default: shop.Finish(i / 20 + 1, rng.Next(4), false, true, false); break;
    }
    Check(pantry.Available >= 0 && shop.Stock is >= 0 and <= 3
        && pantry.Sent == shop.Entries + shop.Stock
        && pantry.Stock + pantry.Served + shop.Stock + shop.Entries == 250, "stock conservation");
}
Console.WriteLine($"GAMEPLAY_OK {checks}");

var right = VoiceMix.At(new Vector2(4,0), Vector2.Zero, Vector2.UnitX);
var left = VoiceMix.At(new Vector2(4,0), Vector2.Zero, -Vector2.UnitX);
Check(right.Gain == left.Gain && right.Pan > 0 && left.Pan == -right.Pan, "orbit");
Check(VoiceMix.At(Vector2.Zero, Vector2.Zero, Vector2.UnitX) == new VoiceMix(1,0), "near");
Check(VoiceMix.At(new Vector2(14,0), Vector2.Zero, Vector2.UnitX).Gain == 0, "far");
var halfway = right.Approach(left, .05f);
Check(halfway.Pan > left.Pan && halfway.Pan < right.Pan, "smooth");
Check(VoiceMix.MouthAt([0,255,0], .0125) == .5f, "interpolate");
Check(VoiceMix.MouthAt([0,255,0], .050) == 0, "closed");
Console.WriteLine("VOICE_MIX_OK 6");
