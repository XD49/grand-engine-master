# Coder: Build A, items 2, 4, 7 and retune 1

Status: built on `night/engine-draft1-unity`, **not committed**. It compiles with 0 console errors. Edit-mode tests: 28 pass, 1 skipped (the casino-words test, as before). The 4 new tests cover Noise from ships, raid points, the stroke charge and the nest.
Specs: `Systems - Tension director.md`, `Systems - Loop v3.md`, `Systems - Call-downs and crater fuel.md`, `Systems - Build A retune 1.md`.

## Knobs: one tunable place
- **All the new loop numbers are in `Resources/Data/knobs.csv`** (60 rows, each with what it does). The code reads them through `Knobs.Get(key, default)`.
- The code keeps its own default for each knob, so a missing row never breaks the game.
- The file is re-read at the start of every world. `Knobs.Set` changes a knob for one session (for tests and the bot).
- **Risk:** if knobs.csv is re-exported from the pacing sheet, these rows must be in the sheet, or the code defaults take over.

## What changed
| Item | What it does now | Where |
|---|---|---|
| 2 Tension director | **Noise** (the old Attention, 0–100) fills only from ships, comparing each ship with your last 5. It also fills by 2 per minute even if you never ship. At 100, a raid starts once any running burn has shipped (it waits at most 20 s). **Raid size** = (6 + 1.2 × √Haul) points; a Knocker counts 6 points. **Strain** (hidden) tracks raiders, missing health, wrecks and theft. **Moods:** Build-up (after 60 s of calm Noise fills ×1.5; after 90 s of calm 2–4 strays come with no tell), Peak (the raid comes in 3 waves 20 s apart; the next wave waits while Strain is above 80; if Strain stays above 90 for 10 s the last wave shrinks by 30%), Relax (60 s after a raid: Noise frozen, no strays). Drill surges no longer add Noise. The old timed raids are gone. | `Director.cs` (new), `Fight.StartRaid`, `WaveTick`, `SpawnStrays`; `EngineCore` passes the bars shipped (none on a flameout); `Surges` |
| 7 Nest | The first nest digs in 10 min after Automation, at the edge of an open side. The next one comes 15 min after a kill, one at a time. It is a scrap mound that grows, with a heat beam as its marker. **Health 45; guns do ×0.2; it regenerates 2/s after 8 s without a hit; while being hit it spits 3 Siphons that go for the Driver every 10 s.** The **herald Knocker** guards the first nest: it holds its spot and goes for the Driver within 18 m. While a nest stands, raids come from it, 20% bigger. **Killed:** a 12–24 ore bounty (×3 at 1 in 10), Noise −40, and a **warm crater**: a steaming glow that shows "THE HEAT RUNS DEEP. You need a way to tap it." when you come near. | `Nest.cs` (new: `Nest`, `WarmCrater`), `Gleaner.guardAt`, `Fight.Shoot` |
| 4 Power Stroke | Locked until the first nest is spotted (Driver within 35 m, or the first hit on it). Then "THE ENGINE LEARNS TO STRIKE", and **1 free stroke**. Ships fill the charge: an average ship gives 1/10, at most 2/10 for a big one; at most 2 strokes stored; 15 s floor between calls. **Controls:** in Fight mode hold Q to rev, press E to shift. Letting go of Q cancels, and reaching full revs is an over-rev. A stroke also hurts a nest in its radius. The HUD shows "Power Stroke 1/2 (charge 40%)". | `StrikeCall.cs`, `StrikeBolt.Impact`, `HudFight`, `Hud` controls line |
| Retune 1 | Siphon carry 8, Knocker charge hit 12, regen after 7 s at 4/s, 1 biter in 5, a raid held if at most 1/3 got away. **No Knockers before the first nest**: after it, one in every second raid from 10 min, then one in every raid from 30 min. The techs.csv costs follow the retune table. Automation now also needs belts and inserters. At most 4 labs count. The bot pauses 2–4 s before each build. | knobs.csv, techs.csv, `Tech.Speed`, `BotPlayer.ThinkPause` |
| Bot | It goes to look at a new nest. It attacks the nest with 2 strokes and the gun (or with 1 stroke after 15 min), and gives up after 180 s. It saves strokes for Knockers, or for a pack of 5 when it has 2 stored and no nest is up. The finish line now has a DIRECTOR line. | `BotPlayer` |

## Bot runs (speed 8)
**Run A: 40 min, normal world** (`bot_2026-12-01_14-22-13.txt`)
| | Build A first pass | **Now** |
|---|---|---|
| Raids, held/lost | 15, 6/9 | **6, 2/3** (the 6th was still running at the end) |
| When | every 2–3 min, Attention pinned at 90–100 | 9.5, 16.2, 21.8, 29.7, 34.5, 39.2 min |
| Raid size (points) | 12–14 + 2 Knockers | 13, 18, 24, 30, 35, 39 (haul 37 → 766) |
| Downs | 10 | 3 (one by strays at 4.4 min) |
| Ore stolen | 794 | 411 |
| Strays | n/a | 48 Siphons in 14 groups |
| Strain in the 35–65 band | n/a | **6% of the time** |
| Research | 17 by 32.7 min | **6 of 26; Automation at 36 min** (target 30) |

**Run B: nest test, 15 + 6 min, Automation given, nest timer 60 s, stroke_ships 3** (`bot_2026-12-01_14-25-45.txt`, then a 6-minute run in the same world with 2 strokes given)
- The nest dug in at 1.0 min with the herald Knocker guarding it.
- It was spotted at once and the stroke unlocked. The bot works near the south edge, so it was within 35 m.
- A raid came from the nest with 1 Knocker and an 8 s tell.
- **The bot's nest attack:** 2 clean strokes (11.2 each) plus the gun. The nest spat 4 groups of Siphons and **died in 35 s**: bounty 20 copper, Noise −40, the warm crater appeared.

## What Systems should look at (tuning, not code)
- **Raids grow faster than planned.** Haul reached 766 bars by 40 min, so the raids are already 39 points; Loop v3 has about 29 points at 0:27. `raid_size_scale`, or count Haul in different units.
- **Strain sits low** (6% in band). The raids end in about a minute: 3 waves 20 s apart, and the bot kills most raiders fast. The time between raids is calm, except for strays.
- **Strays are frequent:** after every 90 s of calm (as the spec says), so 48 Siphons in 40 min. The bot was downed by strays at 4.4 min. `stray_after_s` or `stray_max`.
- **Research is now slow:** Automation at 36 min, so the first nest would come at about 46 min. In a normal 40-minute run nothing from items 4 and 7 shows up. The 2:20 run (R1b) is the real test.
- **The nest is spotted at once** when it digs in near where the Driver works. `nest_spot_m` (35) could be about 20, so you have to go and look.
- **My calls, to confirm:** 1 free stroke when the stroke unlocks (so "first nest, first Knocker, first strike" can happen at once). Nest Siphons are biters, and they don't count as raiders. Strays don't count as raiders either.

## Notes
- Player words: Noise and Power Stroke appear in the HUD. "Gleaners", "Brute" and "breach charge" stay until the GM's task #7.
- Telemetry events: `raid`, `raid_end`, `mood`, `strain` (every 10 s), `strays`, `wave_held`, `wave_shrunk`, `nest_made`, `nest_spotted`, `nest_spawn`, `nest_stroke`, `nest_kill`, `stroke_unlock`, `strike_stored`, `strike_call`.
- `Nest.ResetAll` is not called `Reset`: Unity calls a MonoBehaviour's `Reset()` itself when the component is added in the editor.
