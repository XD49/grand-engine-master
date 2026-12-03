# World-scale rules check v01: GM/World Book vs brief 10

**Grand Mechanist, 2026-12-04.** For the OL (brief 10, `inbox:msgs/20261203-234350-home-to-office-brief.md`). Flags only; nothing in the World Book is changed.

## 1. What I understand (5 lines)
1. The factory is data on a 20 Hz tick; only what's near a player gets a view. No object per item; idle costs nothing.
2. Far away there are no GameObjects: far raids are sim rules (zone pressure, damage roll, a report). Real enemies only near players.
3. The world runs only while the game runs. Co-op 2–4 ready: nothing assumes one player, one camera or a global pause.
4. Third person is the main view; iso is build mode only. Distance is real (3 km ≈ 11 min), so travel or outposts come early.
5. Flat ground, cliff/water/fog edges; about one thing per ~200 m per ring, no dense far content promised.

## 2. Designs that break a rule
| # | Design (where) | Rule | Fix that keeps the feel | Lock |
|---|---|---|---|---|
| 1 | **Deadblock nest / expedition raid** at 2–2.5 km (ch5 §5b, three-meeting arc) | 4, 5 | The nest exists as a zone record (pressure, hp, loot). The Deadblock and its raiders spawn only when a player gets within view range; if nobody goes, its pressure feeds home raids as a sim roll. The arc beats stay | **Needs the director** (arc DECIDED 12-03). Deadblock is PARKED for M1 anyway |
| 2 | **Noise raids** on far outposts (ch5, Noise meter) | 4 | Noise stays the meter. Far outposts get a zone damage roll and a report ("East shaft hit, 2 walls lost"); real raiders only where a player is | GM ok (rule mechanics are Systems) |
| 3 | **Smoke fronts** (R3) crossing the map | 4 | A front is a moving zone field (cold/visibility value per 64 m zone); the visible smoke draws only near players | GM ok |
| 4 | **"You are the Grand Engine Master"**, "the Master throws the lever" (ch1, ch3, Rebuild v03) | 6 | Lore: "the Master" is a title any player holds; co-op = a crew of Masters. On screen: the lever player gets the REV game and camera; others keep their own view and see the beam | GM ok (wording only, no locked line changes) |
| 5 | **Rebuild sequence**: "the camera takes over", "no raid spawns", first time never skippable (Rebuild v03 §1, lines 81–85) | 6 | Camera move only for players who opt in (first time: forced for the lever player only). The sim keeps running; "no raid spawns" becomes "raid timer held ~15 s for that zone", not a global freeze | **Needs the director** ("don't cut to fixed", first time not skippable) |
| 6 | **Points of interest / rings** (ch4 §3b DRAFT, region list) | 10 | Keep §3b to one landmark or event per ~200 m per ring; far rings get reused kits (ruin stumps, shafts, wrecks), not hand-made sets | GM ok (DRAFT) |
| 7 | **Bars come out one per forge tick onto the shelf** (ch3) | 2 | The shelf is a count; the view draws up to 9×2 bar meshes from the count. The look is the same | GM ok |
| 8 | **Siphon grabs from belts, chests and the shelf** (ch5) | 2 | Steal = subtract a count from the line/chest; the Siphon carries a "load" number and a prop on its back | GM ok |
| 9 | **Outposts keep producing while you're away** (World size DECIDED) | 3, 5 | Fine as written if "away" = elsewhere in a running game, computed on return/by event, not per tick. Must not mean offline progress | Confirm wording with the Lead |
| 10 | **Trains tier 5+, shafts tier 4** | 8 | Distance needs travel earlier than tier 5: add an early walk-speed fix (a handcar or a short rail at tier 2–3) or close outposts | **Needs the director** (tier plan) |
| 11 | **Hands / Settlement crew** (side 3) | 1, 4 | Crew are counts per outpost; figures draw only near a player | GM ok (side 3 PARKED) |
| 12 | **Frost roll-out / first-fire world events** | 4 | A radial zone field from the engine; fine as is, the view draws near players | No break |
| 13 | **Gasket wall at 49 m, ruin, engine look** | 7 | All checked in iso; needs a third-person pass (eye height 1.6 m: the engine scale, the gate read, the Inspection Port view) | Art/GM, after rebuild |

## Notes
- The **tension director** and nest raid rules are Systems'; GM only flags rows 1, 2 and 5 as lore that depends on them.
- M1 (240 m map) breaks none of these except rows 4, 5 and 7; rows 1, 3, 6, 9–11 wait for the 3–5 km world.
