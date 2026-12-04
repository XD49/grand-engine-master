# Office Coder - state note 2026-12-04 evening (office brief 12e item 5)

Written 10:30 UTC (17:30 +07). The golden check on the stack ran at 10:05-10:25 UTC, early, because items 1-3 were done and 12e allows no other work.

## Shas

**coder1/recode-signoff** (cut from coder1/third-person 34777f4d, which holds the sim-split code):
- e58fba1d: item 1, the co-op-ready audit. Fixes in my files, plus the audit doc `reports/handover/Office Coder - recode audit 2026-12-04.md`.
- 08cb6a59: item 2, the command-replay editor test (`ReplayTests`).
- 51e57872: item 3, the stable-ID test (`SimTests.Ids_NeverReused_ThroughRemoveAndRebuild`).
- (this note)

**coder1/m1-greybox** (brief 12c/12d, now parked by 12e): 11ada7f4, adec6479, e000dad2, fbb0f8d2, 1bd0a814, 48c60ec8, 5029cc35, 82c11008 (step 14, ladder B), 2600585d (fight-check flake fix, In.cs). Steps 15-17 (m1_pack_v01 preset, M1-T/R ON, M1-W/S/D) are paused, not started.

Parked: coder1/turntable-a. The Knocker's files are untouched. Nothing was merged into night or main.

## Golden check on the stack (recode-signoff at 51e57872)

| check | result | golden |
|---|---|---|
| compile | clean | clean |
| editor tests | 49 passed + 1 skipped | 47+1, plus 2 new = 49+1 |
| bench A / B / C / D | 162 / 3.237 / 331 / 3.235 | 162 / 3.237 / 331 / 3.235 |
| tutorial | done=True, steps 1..12 | done=True |
| bot 20 (3 runs) | ships 10 / 11 / 12, flameouts 0, meltdowns 0, research 3/26, place fails 0 | ships 11-13, flameouts 0-1, meltdowns 0 |
| fight | modes as expected (B / the fight key / ToEngine) | pass |
| third | Third default, Build toggle, belt placed (24 -> 23) | pass |
| views | 29 views registered, all machines running | as before ("thawed frozen True" is in all 16 past runs too) |
| stress | 0.159 ms per step (p95 0.197), 3.19 ms per game second, GC 0 | earlier runs 0.136-0.147 ms. About +10%, likely Craft/Tech now ticking inside Sim.Step; well inside budget |

Bot ships 10 came once, just under the band. The two reruns gave 11 and 12, so it was noise. Earlier runs on other branches gave 11-14.
One earlier bench/tutorial/bot run was invalid: I edited scripts mid-run and it recompiled. It is not reported, and its 15-54 tutorial files are not committed.

## Still not a command

Full table with file:line in the audit doc. In short:
- **Omen accept/refuse and the stage gift** (Hud, BotPlayer): these modals pause `Time.timeScale`, so `Sim.Step` and the Cmd queue stop. This needs a host pause rule first.
- **Restart** (F10/F11, Shift.Restart): it has the same pause problem and should be host-only.
- **Tutorial `Unlocks()` / `Give()`:** these write Tech/Stock from the HUD's Update.
- **`Time.timeScale` for modals, the F9 note and hit-stop:** pausing should be host-only, and hit-stop view-only.
- **The sim calling Sfx** (Place, engine cues): these should be view reactions to OnResult.
- **Player hp, down (carry spill) and respawn:** these are host-owned player state and need the per-player engineer map.
- **Spill piles:** they have no sim id (PickUp finds them by position), and mining surges spawn locally.
- **Coder 2's files** (listed only): Fight shoot (`g.Hit`, `n.Hit`), ammo/reload, fight mode, the StrikeCall stroke, and BotPlayer BotFire/Call. A `Shoot` and a `Strike` Cmd are suggested.
- **Raid sim outside Sim.Step:** Fight.Update (Director, waves, spawns), Gleaner AI and Ruin.Update run at frame rate. This is not input, but it is sim work outside the step.

## Open

- A host pause rule decides how the omen/gift/restart Cmds can work. This is a design question for Home.
- Coder 2's `Shoot` / `Strike` are for Coder 2's branch.
- M1 steps 15-17 resume when Home says so.
