# Systems: running state

**Owner:** office-Systems (office PC, since 2026-12-02). **Last update:** 2026-12-02, second stretch (beat check, bot plan, bar-drop check).
Either PC can pick Systems up from this file. Older history: `reports/handover/Systems - handover to office.md` and `reports/session-log/Systems - handover.md`.

## How Systems works on the office PC
- Branch `office-systems` in the worktree `D:\Game Dev\Grand Engine Master\wt-systems`, pushed as `office/systems`. The Home Lead merges it into `night/engine-draft1-unity`.
- Before each commit: `git pull --rebase --autostash origin night/engine-draft1-unity`; `git add` only Systems files.
- Report to the Office Lead only. Bot runs happen on PC1 at home: Systems writes the bot plan, the Office Lead relays it.
- Not on this PC: Blender, ComfyUI, GPU work, anything in `GrandEngine/Assets` (knobs.csv rows only when a Lead says so).

## Open tasks

| # | Task | Status | Files | Done when |
|---|---|---|---|---|
| fight (track 3) | Fight numbers from the Helldivers research | **Locked** (sys-fight-numbers-v1). `fight_*` knobs in knobs.csv. **Bot plan written** (`reports/Systems - Bot plan R3 fight surge.md`, batches 1–3), sent to the Office Lead for PC1. Waiting on logs. | `reports/Systems - Fight numbers from Helldivers research.md`; chart `ArtSource/Board/Fight/fight_ttk.png` | Bot pass shows about 1 down per 4 raids and a survivable first raid (10 Siphons + 3 hunters). Too hard: `fight_siphon_aggro_m` 8 → 5 first. Retune written up. |
| bar drop | Bar drop from 3 face mouths + VFX-only fountain | **Build checked (code read): pass.** Gap: lock rev-playtest-1 wants a lasting visible pile; bars vanish after 2.5 s. Fix proposed (needs the director's OK). Check written at the top of the spec. | `reports/Systems - Bar shoot-out landing options.md`; PC1 folder `reports/playtest/greybox-v08-bardrop-2026-12-02` | Each bar drops from its zone's mouth onto its own zone; sparks die in the air. |
| GM ask | "~1.6 s ship-to-beam beat" for the REV view | **Done:** keep `ship_beam_delay_s` 1.6 (range 1.4–2.0). Reported to the Office Lead. | `reports/Systems - Ship-to-beam beat.md` | Done. Watch: about 3.7 s of camera after each ship + the no-walk rule. |
| #3 / R3 | R3 smoke fronts verdict | **Waiting on PC1 logs.** The a03e855 set was cut off. All six passes are rerun in batch 1 of the bot plan. | `reports/Systems - R3 smoke fronts numbers.md`; `reports/playtest/PC1_report_2026-12-02.md` | Undefended runs wreck 3–10 buildings, defended hold, raids at the planned rate. `front_holes_max` 3 is a csv change only. |
| first-10 | First-10 retune list | First-tech costs in (4ea8bb0). Rest waits on the director's play. | "First-10 retune list" in `reports/session-log/Systems - handover.md` | After the director plays: apply the list; raise the carry-cap question (no cap; the bot held 1045 ore). |
| B (locked) | Growing surges | Two variants in bot plan batch 2: S1 live 0.03/0.25, S2 Retune 3's 0.05/0.5. The director picks from the logs (Office Lead, 2026-12-02). | `reports/Systems - Build A retune 3.md` | Strain bands hold; late tier 1 ≈ 1 down per 4 raids. |
| #34 | Wall v3 (`wall_hp` 60) | Built. Checked in bot plan runs 1b, 1e, 2a–2d; the camera fade goes on the director's play. | `reports/Systems - Wall v3.md` | Raiders break in as planned; camera fade works. |
| #10 | Bot test plans R11–R13 (slow builder, fast builder, never ships; 60 min each) | Next, after R3 is clean. | `reports/Systems - Bot test plans R11-R13.md`, `reports/Systems - decision log.md` | Runs asked for through the Lead; logs read. |

Work-list rows also marked office-Systems: #20 wall redesign (superseded by wall v3, locked), #30 Factorio first-30 study (file exists), #36 first raid fight (card up), #42 symmetric trays (Z2 and trays A locked). The Office Lead asked the Home Lead to close #20/#30/#42. Don't edit the work list.

## Numbers and decisions not yet in a report
- **Surge ramp:** knobs.csv has 0.03 / 0.25 (live); Build A retune 3 says 0.05 / 0.5. Both are in the bot plan; nothing is locked.
- **Regen:** live values `regen_delay` 4 / `regen_rate` 8 (knobs.csv). The 7 / 4 in Fight.cs:17–18 are unused fallbacks.
- **Fight model behind the chart:** time to kill = (hp / (damage × hit chance) − 1) / rate. Hit chance = (half-width / (range × tan(spread)))², capped at 1. Half-widths: Siphon 0.35, hunter 0.40, Knocker 0.60 m. Damage 1 up to 12 m, then linear to 0.25 at 25 m.
- **Bar drop timing:** a forge tick is `GameState.BarTime` 1.0 s ÷ burn speed; late burns ≈ 14 bars/s (≈ 5 per mouth). Keep the 40 on-screen cap.
- **Helldivers research gaps (unverified):** enemy speeds in m/s, melee swing rates, the Trooper's range. Our speeds stay at today's values.
- **Rev playtest lock (rev-playtest-1):** bars only from the P2 shelf, never by hand; no walking during a rev. Check the bar-drop spec still fits.

## Next step
- The bot plan goes to PC1 after Coder 1's plans 4+5 land (Office Lead, 2026-12-02). The branch is with the Home Lead for merging.
- The bar pile question is with the director. If they want a card, the Office Lead may ask for a simple top-down sketch of the shelf zones (bars landing, cap 14, hidden extras).
Wait for the PC1 logs from the bot plan, then give the R3 verdict, the fight retune and the surge pick. Then R11–R13. Possible meanwhile: the lasting shelf pile, if the director says yes.
