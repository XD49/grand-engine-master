# Ring 1 from the player's seat: every action, and what we had missed (DRAFT)

Written by the Lead on Tue 8 Dec 2026. Asked for by the director: "go through the player's point of view for every single thing he has to do in the first loop, and see what we might have missed." It belongs to the week plan of 11 to 18 Dec and the mechanics sheet. Numbers are starting values.

"Code has a part" means a script with that name or word exists today; the Coder confirms how much of it is usable.

## The walk-through

| # | What the player does | What it needs | Was it designed? |
|---|---|---|---|
| 1 | Wakes on a bunk in a small warm base. Sees a heat source burning, a smelter, a scrap pile. | A start layout | Yes |
| 2 | Takes scrap, coal and a few rounds from the pile. | Pockets for small items | **Missed: pockets** |
| 3 | Opens a making menu and makes a pick and a sack by hand. | Making things by hand | **Missed: hand making** |
| 4 | Sees which things he can make and which he cannot yet. | How recipes appear | **Missed: recipes appear when you first hold the material** |
| 5 | Notices the heat source's fuel needle falling. | Home heat burns fuel | **Missed: fuel is the clock** |
| 6 | Wonders where ore is. | A pointer without a map | **Missed: a landmark over the field** |
| 7 | Walks out; the bar drains; the base glow fades behind. | Warmth, fog | Yes |
| 8 | Reaches the field, mines 10 ore, takes coal from a seam beside it. | Hand mining; coal at the field | **Missed: where coal comes from** |
| 9 | Walks home on the glow of the base. | A light to steer by | Yes |
| 10 | Empties the sack into the base. | A way in for ore | **Missed: the receiving hopper** |
| 11 | The hopper feeds the smelter; plates come out. | Hopper to belt to smelter | Partly (smelter exists) |
| 12 | Feeds coal to the heat source and the smelter. | Feeding by hand | Code has a part |
| 13 | Hears a far call. Two machines come for the home heat source. | Visits, the warning call | Yes |
| 14 | Shoots them with the pistol; takes scrap from the wrecks. | Gun; something to take from a kill | **Missed: wrecks give scrap** |
| 15 | Is hurt. Gets better. | Healing | **Missed: health comes back slowly while warm** |
| 16 | Comes home late: the heat source was drained and is out. | Relighting, repair | **Missed: relight and repair** |
| 17 | Dies in the cold. Wakes on the bunk. | Death and return; a base that cannot dead-end | Partly; **missed: the bunk's own small warm spot** |
| 18 | Makes the sledge, pulls it out. | The sledge | Yes |
| 19 | Loads fuel and rounds on the sledge for the field. | Carrying supplies out | **Missed: the sledge carries supplies out and ore back** |
| 20 | Places a field burner and later a turret, standing at the field. | Building away from the base | **Missed: how you build at the field** |
| 21 | Fills the sledge beside the burner, hauls it home, tips it into the hopper. | Sledge unloading | **Missed (same hopper, a ramp)** |
| 22 | Makes heater II. Walks past the field to look. | Cold upgrade | Yes |
| 23 | Makes drills and places several on the field. | Many drills | Exists |
| 24 | Fuels the drills. | Drill fuel at the field | **Missed: a coal drill feeds the ore drills** |
| 25 | Lays 80 tiles of belt across the cold to the hopper. | Laying belt outside any build area | **Missed: how a long belt is laid** |
| 26 | Holds the field as visits grow; reloads the turret. | Turret ammo by hand | Code has a part |
| 27 | Sees a recipe with a dark, nameless part. | The key part | Yes |
| 28 | Stops for the night and comes back tomorrow. | Saving | Code has a part; Coder confirms |

## What we had missed, with a first rule for each

### Needed for the loop to work at all

1. **The receiving hopper (the way in for ore).** One hopper at the edge of the base. Empty a sack into it by hand (1 s). Pull the sledge up a short ramp and it tips (5 s). Later the belt from the field ends in it. One way in for all three stages. Holds 200 ore; a belt leads from it to the smelter. Copied from: Factorio's train unloading, in small.
2. **Fuel is the clock.** The home heat source burns coal: 1 every 2 minutes. The scrap pile holds 8 coal, about 15 minutes. Nothing tells the player to go out; the falling needle does. Copied from: Don't Starve's fire.
3. **Coal at the field.** A small coal seam beside the ore. Without it there is no fuel for anything.
4. **Hand making and how recipes appear.** A small making menu for tools (pick, sack, heater, sledge). A recipe shows up the first time you hold one of its materials. Copied from: Minecraft's recipe book, Subnautica's blueprints.
5. **Pockets.** 8 slots for small things (coal, rounds, plates, parts). Ore only goes in the sack or the sledge.
6. **Supplies go out on the sledge.** The sledge takes fuel and rounds out and ore back. This is the outpost supply run in small.
7. **Building at the field.** A cheap field mast (5 plates). Within 15 m of a mast the build view works, as it does at the base. This is the agreed rule (build view only near a placed item) and the seed of the outpost kit.
8. **Laying the long belt.** Lead's proposal, our own: a belt spool. Carry a spool of 20 tiles; walk the line and the belt lays itself behind you. Four walks for the 80 m. It keeps the player on foot in the cold for the last big job. Fallback if it costs too much: the build view also works within 10 m of the end of any belt.
9. **Drill fuel.** One coal drill on the seam feeds the ore drills by a short belt. Copied from: Factorio's burner drills feeding each other.
10. **Relight and repair.** A drained heat source or burner is out: relight by holding for 3 s with 1 coal. A damaged machine is repaired by holding, at 1 plate for each quarter of its health.
11. **No dead end.** The bunk has a small warm spot that cannot be drained and gives no heat number. However bad it gets, the player wakes warm.

### Small, but a tester will ask on the first day

12. **Healing.** Health comes back slowly while the warmth bar is full.
13. **Wrecks give scrap.** A killed machine leaves 2 scrap. Defence pays a little, as the loop says.
14. **A landmark over the field.** One tall dead pylon with a weak lamp, seen from the base on a clear moment. No marker, no map.
15. **Saving.** The Coder confirms that a 90 minute sitting can be saved and resumed on the branch.

### Decided as "not in the test"

- Day and night: none. One fixed dusk.
- A lamp or torch: the heater's glow is the player's light.
- Research: none. Recipes appear by holding materials.
- A stockpile crate at the field, gates, weight: none.

## What the base factory is for in ring 1

A loop needs things that use up ore for ever, or the belt at the end has no purpose. In ring 1 they are:

- coal for heat (home, field burner, drills, smelter),
- rounds for the pistol and the turrets,
- belt tiles,
- plates for repair.

## The Lead's frank read

The first list had 13 mechanics. This walk-through adds 15. Eleven of them are needed or the loop cannot be played end to end. That is roughly 40% more work in pass 1 than the plan assumed, with the same tokens. I recommend keeping all eleven and paying for them from the cut list: the blizzard goes now, and the belt spool falls back to the simple rule unless pass 1 is ahead.
