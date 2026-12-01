# Art - Grey-box colour plan v0 (DRAFT, Milestone 1 task #6)

Art Director, 2026-12-01. **Draft** until the director answers the board card `art-colours`. Built on the palette card's recommended "lift all" (also not locked yet).
Scope follows Systems' answers for Art (end of `reports/Systems - Loop v1.md`): two enemies, **Siphon** and **Knocker**; ore-only pickups; 3 damage looks plus "being mended"; the engine wall shows integrity as cracks. The player is the **Driver**. The Blowlamp comes later; its colour is reserved.

Pictures: `ArtSource/Board/Colours/*_v03.png` (generator `tools/blender/make_colour_plan.py`; v01 and v02 kept; v03 fixes the "now" sack). "Now" uses the exact `Color()` values from the C# code; "draft" uses this plan; same scene, same light.

## What must pop in a raid (Systems' top 3) and how
1. **Which side the raid comes from:** the tell is orange light pillars on the horizon on that side for 5–8 s before the swoop. Orange = enemy light.
2. **The Knocker:** the only thing in danger red (wide eye bar + a red ring on the ground). Spot it first; save the Power Stroke for it.
3. **A Siphon carrying ore:** its sack is the stolen ore's own colour. The build already does this (Gleaner.cs `ShowSack`); the lighter rust-red body makes it read.

## The rule: one colour, one job
- **Value first.** The world (ground, rocks, steel) sits in the middle values with low colour. Only actors, states and lights are saturated, and only **glows** are bright. Squint test: `colours_raid_draft_grey_v03.png`.
- **Hue = meaning.** A hue is never used for two jobs. Shape tells the kind of building or enemy; colour tells whose it is and what state it is in.

| Job | Colour | Hex | Where |
|---|---|---|---|
| You and yours | signal yellow (glow on rings) | `#F2B226` | the Driver's torso, the Driver's ring in fight mode, thin bands on your buildings and walls |
| Enemy body | rust red | `#6A2E28` (Knocker `#7A3A2E`) | every enemy; warm red family = hostile |
| Enemy light / the tell | orange | `#FF7040` | Siphon lanterns; the light pillars on the raid's side before the swoop |
| Siphon with stolen ore | the ore on its back in the ore's colour | ore colours | a full sack means it flees: stop it before it gets home |
| Knocker | danger red eye bar + ground ring | `#FF3B2E` | the only danger-red thing on screen |
| Blowlamp (later) | white lantern + halo on a tall pole | `#FFF1C0` | reserved, not in M1 |
| Building body | steel | `#6B6E78` | machines and drills; kind by shape |
| Belt | neutral steel | `#55575C` | so the items on it carry the colour (today: teal `#336B75`) |
| OK / being mended | green glow | `#5ED16A` | working lamp; glow bands and sparks while the Driver mends; the ring round a wreck |
| Damaged | soot + hot cracks + thin smoke | `#4E4943`, `#FF5A2E` | under half health |
| Engine integrity | hot cracks on the engine wall | `#FF5A2E` | where Siphons bite |
| Wrecked | slag, squashed, never black | `#5E4E44` | today: charred `#171414` (near-black) |
| Power field | field blue glow | `#73B3FF` | the engine's field edge |
| Pickups | ore piles | ore colours | kill drops and the raid bounty, the same as the factory's own spills |
| Ground | dust checker | `#7A6C5A` / `#736654` | today: `#333638` (near-black) |

## What changes from today (for the Coder, after approval)
1. Ground `#333638` to dust; the ancient crater `0.11` and charred wrecks `0.09` lift to slag. (Bootstrap.cs, Grid.cs `Wreck`)
2. Siphon bodies `(0.13, 0.11, 0.15)` to rust red; the Knocker to `#7A3A2E` with a wider eye bar and a danger-red ground ring. The sack already takes the ore's colour; keep it. (Gleaner.cs `Make`)
3. Belts teal to neutral steel. (Machines2.cs, Deposit.cs)
4. New: the damaged look (today a building is either whole or wrecked), the green mending glow and sparks, the Driver's yellow ring in fight mode, the yellow band on owned buildings, cracks on the engine wall by integrity.
5. New: the tell pillars on the raid's side (with the tell Systems asks to wire).
6. Coal `0.13` lifts to `#4A4A4E` so it doesn't read as a hole.

## Open
- New enemy types get a lantern or eye colour from the red/orange family, or a shape, never yellow, green or blue. Danger red stays for the one big threat.
- Turrets are not in M1; if they come, they get steel bodies, yellow bands and a field-blue muzzle light.
