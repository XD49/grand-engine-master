# Art - Grey-box colour plan v0 (DRAFT, Milestone 1 task #6)

Art Director, 2026-12-01. **Draft** until the director answers the board card `art-colours`. Built on the palette card's recommended "lift all" (also not locked yet).
Scope follows Systems' loop page (`reports/Systems - Loop v1.md`): Siphons (was Gleaner), Brutes, breach waves, kill drops and the bounty, mending by walking past. Lantern-bearers and armour levels are not in Milestone 1; their colours are reserved and marked "later". The player is the Driver.

Pictures: `ArtSource/Board/Colours/` (generator `tools/blender/make_colour_plan.py`). "Now" uses the exact `Color()` values from the C# code; "draft" uses this plan; same scene, same light.

## The rule: one colour, one job
- **Value first.** The world (ground, rocks, steel) sits in the middle values with low colour. Only actors, states and pickups are saturated, and only **glows** are bright. Squint test: `colours_raid_draft_grey_v01.png`.
- **Hue = meaning.** A hue is never used for two jobs. Shape tells the kind of building or enemy; colour tells whose it is and what state it is in.

| Job | Colour | Hex | Where |
|---|---|---|---|
| You and yours | signal yellow (glow on rings) | `#F2B226` | the Driver's torso, the Driver's ring in fight mode, thin bands on your buildings and walls, the ring round your dropped ore |
| Enemy body | rust red | `#6A2E28` (Brute `#7A3A2E`) | every enemy; warm red family = hostile |
| Siphon (thief) | orange lantern | `#FF7040` | small, many, goes for ore |
| Siphon with stolen ore | the ore on its back in the ore's colour | ore colours | shows what it took; stop it before it gets home (today: a white cube) |
| Breach Siphon | danger-red lantern + back stripe | `#FF3B2E` | comes for you and the seal |
| Brute | red eye bar | `#FF3B2E` | the strike target |
| Lantern-bearer (later) | white lantern + halo on a tall pole | `#FFF1C0` | tallest light on screen: kill it first (SD-008) |
| Armour plates (later) | pale plates | `#C9B99A` | pale = armour, aim for the red (SD-007) |
| Building body | steel | `#6B6E78` | machines and drills; kind by shape |
| Belt | neutral steel | `#55575C` | so the items on it carry the colour (today: teal `#336B75`) |
| OK / repair | green glow | `#5ED16A` | working lamp, the repair ring round a wreck, the scan bands while repairing |
| Critical damage | hot cracks + smoke | `#FF5A2E` | below 1/3 health |
| Damaged | soot patches | `#4E4943` | below 2/3 health |
| Wrecked | slag, squashed, never black | `#5E4E44` | today: charred `#171414` (near-black) |
| Power field | field blue glow | `#73B3FF` | the engine's field edge |
| Rare pickup | violet glow | `#B47CFF` | charges, lenses |
| Kill drops, bounty | gold | `#FFD94D` | drops from kills and the raid-held bounty |
| Ground | dust checker | `#7A6C5A` / `#736654` | today: `#333638` (near-black) |

## What changes from today (for the Coder, after approval)
1. Ground `#333638` to dust; the ancient crater `0.11` and charred wrecks `0.09` lift to slag. (Bootstrap.cs, Grid.cs `Wreck`)
2. Siphon bodies `(0.13, 0.11, 0.15)` to rust red; Brute to `#7A3A2E`. Lantern colours by type; the stolen-ore sack takes the ore's colour. (Gleaner.cs `Make`)
3. Belts teal to neutral steel. (Machines2.cs, Deposit.cs)
4. New: damaged and critical looks (today a building is either whole or wrecked), the green repair ring, the Driver's yellow ring in fight mode, the yellow band on owned buildings.
5. Coal `0.13` lifts to `#4A4A4E` so it doesn't read as a hole.

## Open
- Systems' direct answers (asked through the Lead) may add details, e.g. how many damage steps. The plan has room: new enemy types get a lantern or eye colour from the red family, or a shape, never yellow, green or blue.
- Turrets are not in the build; if they come, they get steel bodies, yellow bands and a field-blue muzzle light.
