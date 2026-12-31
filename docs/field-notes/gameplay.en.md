# From one field to four branch shops

[IndieKit](../../README.en.md) · [简体中文](gameplay.md) · [Art and voice](craft.en.md) · [Hardware](hardware.en.md)

These notes cover *Tide Garden* V0.39–V0.64. The numbers are design choices from that game. The [C# examples](../../examples/gameplay/Rules.cs) and [executable checks](../../examples/gameplay/Program.cs) isolate a handful of decisions. Generating a project does not install the full shops, dinosaurs or aquarium.

## Three questions to ask first

Can the last tart go to a branch if two dining rooms and a delivery order already have claims on the fridge? Can a fish that has paid out cash move into a tank? Who awards the prize if a player skips the ceremony? Decide **who owns state, when the change becomes final and what can safely replay**.

```mermaid
flowchart TD
  A["Keys, menus, employees, navigation"] --> B["Request with target and operation IDs"]
  B --> C{"Position, time, stock and duplicate checks"}
  C -->|No| D["Explain failure and keep state"]
  C -->|Yes| E["Commit the rule once"]
  E --> F["Persistent inventory, dates and results"]
  E --> G["One-shot sound, action and notification"]
  F --> H["Save validation and migration"]
  F --> I["Rebuild scene and HUD"]
  H -->|Load| I
```

Trace [Main.Interact](../../Template/Game/Main.cs) through [Progress](../../Template/Core/Progress.cs) and [Storage](../../Template/Core/Storage.cs). The game separates domain rules from input, rendering, UI and sound. The diagram suggests a request flow for extensions. Give each order an identity and route every entry point through the same checks. Restoring the lit lamp should never replay a reward.

## 1. Choose the right clock

| Clock | Controls | Boundary to test |
| --- | --- | --- |
| In-game date and time | Tides, quotas, incubation, daily themes | Reading a guide never advances time. Explicit waiting does. Process each day boundary once. |
| Running simulation | Managers, contest timers, observing fish | A shop may run while the player travels. Closing the game earns no wall-clock revenue. |
| Action progress | Pickaxe impact, picking fruit, baking | Cancellation before commitment is free. Crossing a marker in one long frame triggers it once. |
| Presentation | Scale movement, applause, mouth motion | Skips and replays preserve the outcome. Restore the current pose on load. |

**Navigation is interruptible.** Keep the target and region IDs, then check existence, tide and vehicle again on arrival. At Shell Bay in V0.45, the tide recedes at 16:30 and returns at 06:00. Stop guidance if the tide turns en route. Manual input takes over without digging automatically. Save the mooring point for return trips from the island in V0.49.

## 2. Crops, breeding, hives and baking

1. **Plan before planting.** V0.44 previews empty cells in a 3×3 patch and totals watering and stamina costs. Revalidate on confirmation. Insufficient stamina leaves the entire patch untouched.
2. **Resolve inheritance at pollination.** In V0.54 the mother sets the crop species and each of four traits comes from either parent. Store the result on the mother so harvesting the pollen donor first is safe. Harvest grants three seeds from one batch. Selecting a seed is reversible until planting.
3. **Separate bee bonuses from breeding.** In V0.59 bees skip rain, snow, night, mature plants and already pollinated plants. They visit at most three plants per day. Apply the bonus once and leave parent choice to the player. Decorative flights do not award items.
4. **Snapshot the nectar source.** In V0.60 the hive records the flower and day when a batch starts. Harvesting the plant later is safe. Honey is ready the next day. An uncollected batch occupies the slot and never multiplies, even after a week. See `Hive`.
5. **Commit on the final input.** Three cooking beats end in one ingredient deduction. Keep market snacks separate from shop stock. Show which quality grade will be spent, especially for rare contest produce.

Regression route: cancel a seed choice → plant and pollinate → harvest the donor → save and reload → harvest the mother → start a batch and remove the flowers → wait two days → collect twice. Check batch identities and slot occupancy as well as item totals.

## 3. Discovery, ownership and display

- **Angling, V0.43 / V0.50.** Require release after casting. An early strike during a nibble allows a retry. Use both text and color to signal line tension. Bait crafting is reversible until confirmation. Moving a sold fish into a tank requires returning the proceeds. A fish held for the stall leaves its basket. Resolve the main and companion fish separately before closing the catch screen.
- **Museum, V0.46 / V0.47.** Existing catch records qualify for donations. Discovery, registration and reconstruction are distinct. Switch from pickaxe to brush after breaking the outer layer. Rebuild the exhibit from donated bone groups without registering them twice.
- **Aquarium, V0.51 / V0.52.** The window view and walkable hall share fish, feeding and ticket income. Museum donations are separate. Moving a tank moves its decor and residents, swapping occupied tanks together. The resident whale shark never fills a player slot or unlocks a catch. Diving feeds the main tank only.
- **Companions, V0.48 / V0.49.** Preserve partial excavations. An egg needs a night in the nest. Adulthood needs three growth points and head pats on two different days. Save growth, affinity and mileage. End temporary mounts on indoor entry, vehicle change or region transfer. Test takeoff, cruise, obstacle detection, landing, low bridges, swimming, cave entry and recall.

## 4. Shared stock and four destinations

V0.61 introduced a shop. V0.62 added furniture and made-to-order baking. In V0.63 each floor can hold one active order while sharing the fridge and a 16-table daily allowance. V0.64 lets four carts become walkable branches.

### A unit can only go to one destination

```text
dispatchable = on hand − hall holds − terrace holds − delivery holds
opening stock + production = main stock + branch stock + sales + deliveries + contest use
```

A reservation remains in physical stock. Dispatch changes location. With three tarts reserved for three orders, dispatch must fail. Cancel the hall order to release one, dispatch it, serve the terrace once and reject late confirmation. [Pantry and Branch](../../examples/gameplay/Rules.cs) model one product on one thread, count fulfilled tickets together as Served and omit currency. Persist holds and orders together, bound the lifetime of historical operation IDs and use server authority for multiplayer.

### Furniture needs routes

Flood-fill four-way walkable cells from the entrance. A table needs a reachable serving edge. Each adjacent chair must border a reachable aisle. The hall needs one chair and the terrace needs two. Decorative benches do not count. `Floor.CanServe` handles a single table. E means entrance, T table, C chair, # wall and a dot floor.

```text
Seats two       No serving edge     Left chair trapped
E....           E....               E....
.CTC.           ..#..               ##...
.....           .CTC.               #CTC.
                ..#..               ##...
                .....
```

For several tables, prevent double assignment of chairs. Protect the entrance, stairs, counter and player position. Let players experiment while editing, then check the whole layout when opening.

### Preserve cart history on upgrade

| Destination | Stars | Inspiration and specialty |
| --- | ---: | --- |
| Longwind Station | 3 | Pinwheel and wheat → crisp wheat roll |
| Cloud Station | 3 | Carp streamer and salt dew → sea salt jelly |
| Echo Cave | 4 | Lantern mushrooms and bells → crystal berry tart |
| Mistfeather Island | 5 | Flying fruit → amber cake |

Old carts with no room data remain carts. Carry stock and sales forward and start closed after upgrading. Keep recipe inspiration permanently and expire the fresh bonus at midnight. Research requires two hits out of three and costs no stock. Owner-operated tables take 20 seconds and close on departure. Managers take 16 seconds and continue while the simulation runs. After competing, reopening that day reduces the interval to 10 seconds. Each branch sells up to six portions daily. A pair can share one portion, so count visitors, sales and reputation separately.

## 5. Three contests, three commitments

| Activity | Commitment | Cost and ties |
| --- | --- | --- |
| Harvest festival, V0.55 | Lock the annual result at registration. Weighing can be skipped. | Return the exhibit. Player wins ties. Relative weight, quality, flavor and distinction cap at 30, 25, 25 and 20. |
| Fishing cup, V0.56.2 | Update the best three after each catch. Observing for 1.2 seconds costs clock time. | Player wins ties. A catch outside the top three can still be kept or sold. |
| Dessert contest, V0.64 | One entry per branch per day, final on the third beat. | Cancellation is free. Use one portion, award no sale or revenue. Rivals win ties. |

With 230, 170 and 100 grams against 560, the gap is 60. The next catch replaces 100, so the target is **160 grams**. With fewer than three catches, use the gap alone. See `Fishing.Needed`.

Dessert score starts at 46. Add 12 per hit, 8 for matching decor, 4 for a manager and 6 for same-day inspiration. Maximum 100. Store the result before playing the trophy animation. `Branch.Finish` models commitment and score. The caller must check eligibility, rank rivals and award prizes.

## Run the examples

After `python3 setup.py`, run `bash examples/check.sh` from the repository root. Expect `GAMEPLAY_OK 5020` from 20 named checks and 5,000 seeded inventory steps. Then look for `VOICE_MIX_OK 6` from six pan, gain and jaw checks and five Python tests. The examples leave the template and player saves alone.

For a stronger test, serialize and restore halfway through the random sequence. Compare available stock, attempts, visits and income. Exercise return-to-boat travel, missing legacy fields and repeated confirmation. Test code, client and save rollback separately. Read, write and restart on isolated copies. Stop writes on unknown future formats.
