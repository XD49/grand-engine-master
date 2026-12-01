# Mechanist: Playtest 1, engine scale, bar mechanism, kill reward (items 13, 14, 19)
Grand Mechanist, 2026-12-01. Source: `reports/Playtest 1 - director 2026-12-01.md`. GM leads, Art helps. Drafts for the director.

## 1. Engine scale (item 13: "looks small; should look like a factory; maybe 2× bigger")
- Today: plinth 29 m, towers 13 m. The Driver is 1.8 m; a drill is about 2–3 m; a belt is 1 m.
- Study: the pyramid (P2 iron frame, or the director's pick from eng-throne-pyramid) at **1×, 1.5×, 2×**, next to the Driver, a drill and a belt line, from the factory camera and the 3rd-person camera.
| | 1× (today) | **1.5×** (recommended to test first) | 2× |
|---|---|---|---|
| Plinth | 29 m | 44 m | 58 m |
| Apex (P2 crown) | ~27 m | ~40 m | ~54 m |
| Reads as | A big machine | **A factory hall**: the engine fills the screen at factory zoom | A landmark; at factory zoom you only see part of it |
| Knock-ons | none | Ore patches and the first belt move out (also asked in item 15); camera zoom out a little | Base layout, camera and raid paths all change; walking round it takes longer (lever boxes far apart) |
- GM pick: **1.5×** first, because it gets most of the "factory" feel without making the four lever boxes a long walk apart. 2× stays if the director wants it after seeing it. Systems and Coder must check walking times and ore distances.

## 2. The bar mechanism (item 14: "likes the bar being thrown; needs a real mechanism; later collect bars automatically")
Today the bars just pop out of the south face and tumble. Three mechanisms, each with lore, function and look:
| | **M1. The Casting Wheel** (recommended) | M2. The Kicker Press | M3. The Bar Cannon |
|---|---|---|---|
| Look | A big wheel of moulds beside the south face, turned by the flywheel. A glowing spout pours metal into each mould; at the top the mould tips and the bar is **flipped out** in an arc onto a stone ramp | A drop hammer stamps each bar flat, then a kicker arm swings and **kicks** it out onto a pile | A short barrel on the engine's face **shoots** bars in a high arc onto a heap |
| Engine-true | Yes: real copper refineries cast on a turning casting wheel | Yes: forge presses and ejector arms | Loosely |
| Lore | The Offering Wheel: the Ancients laid each bar out as an offering, one per turn, in firing order | The Anvil Rite | – |
| Keeps "the throw" | Yes (the flip arc) | Yes (the kick) | Yes, the biggest throw |
| Its speed shows | The wheel turns faster when the engine runs hot (reads the smelting speed) | Hammer rhythm | Fire rate |
- **Automatic collection (later, a tech):** the ramp ends in a **bar tray**. Tier 0: you pick bars from the tray by hand (as today). Tech "Bar chute" (tier 0–1): the ramp gets a chute into a tray that an inserter can take from, so a belt carries bars away. This matches what the bot already does ("output inserter + chest for bars").
- Pick: **M1**. One more mechanism on the engine that moves in step with the burn, keeps the throw, and gives automation a clear place to plug in.

## 3. The kill reward (item 19: keep the explosion pillar and the burst, explain it, not coins)
In code today: a dead Siphon spills its loot (the ore it stole), sometimes 2–4 extra; rarely (1 in 40, Knocker 1 in 10) a **hoard**: a light column and 6–12 ore pieces.
| | **K1. Tank burst** (recommended) | K2. Scrap shower | K3. Ember return |
|---|---|---|---|
| What happens | Every Siphon carries a tank of **stolen fuel** on its back (the siphon). Kill it and the tank bursts: the fuel catches in a **pillar of flame**, and the ore it stole sprays out as **glowing nuggets** | Siphons are built of scrap; killed, they **break apart** into bolts, gears and plates that you collect | The stolen fire leaves the body as an **ember** that streaks back to your engine; a big one makes a pillar at the engine |
| The objects | **Ore nuggets** in the ore's colour (raw lumps, still hot), not coins | Bolts and gears (they could feed Old Parts later) | Embers (the existing currency word) |
| Rare big one | **"Gusher!"**: a Siphon with a full tank: a tall pillar and a fountain of nuggets (today's hoard) | "Jackpot" of gears: too casino | "Flare" at the engine |
| Fits the lore | Yes: they steal your fuel and ore; killing them gives it back, with a bang | Yes, but loses the "fuel" story | Yes, but the reward is far from the kill |
- Pick: **K1 Tank burst**, with the rare **Gusher**. It explains both the pillar (burning fuel) and the burst (your ore coming back), and it stays loud. Knockers carry a bigger tank: a bigger burst, and a Gusher more often.
- On screen: "GUSHER!   a Siphon's full tank" replaces "A Gleaner's hoard!".

## 4. Brief for Art (pictures for the card or cards)
1. **Scale strip:** the chosen pyramid (P2 unless the director picks another) at 1×, 1.5×, 2×, side by side, each next to the Driver, a drill and a 10 m belt line; the factory camera and one 3rd-person shot at 1.5×.
2. **Casting wheel grey box (M1):** a 6–8 m wheel of moulds on the south face, a pour spout, one bar mid-flip in an arc, a stone ramp into a tray; a second frame with the chute + inserter + belt (automatic). Small thumbnails of M2 (kicker press) and M3 (cannon) are enough.
3. **Kill reward (K1):** a Siphon grey box with a tank on its back; a 3-frame strip: tank bursts → flame pillar → nuggets spray (ore colours). One frame of the Gusher (taller pillar, fountain) and one Knocker burst.
Grey box or paint-over (method 2). Files: `ArtSource/Concept/Playtest1/`; board sheets `reports/board/img/Art - P1 scale.png`, `Art - P1 casting wheel.png`, `Art - P1 tank burst.png`.

## 5. Cards
Three small cards (one decision each): `eng-scale` (1×/1.5×/2×), `eng-bar-mechanism` (M1/M2/M3), `gm-kill-reward` (K1/K2/K3).

## 3b. v2 (#33): does K1 weaken enemies? No
- Tank = armoured, no weak spot, bursts only at death; chain blast off. Systems agrees (a chain blast would undo the hp rise).
- Systems proposed (not locked): Siphon 3->5 hp, 0.9->1.3 m; Knocker 12->24 hp, x1.5; raid scale 2.2->1.8 (~35% more gun time).
- Later (track 3, proposed): Knocker tank = weak spot x2 only.
- Card gm-kill-reward revised.
