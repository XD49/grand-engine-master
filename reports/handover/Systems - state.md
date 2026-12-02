# Systems: running state

**Owner:** office-Systems (office PC, since 2026-12-02). **Last update:** 2026-12-02, first stretch on the office PC.
Either PC can pick Systems up from this file. Older history: `reports/handover/Systems - handover to office.md` and `reports/session-log/Systems - handover.md`.

## How Systems works on the office PC
- Branch `office-systems` in the worktree `D:\Game Dev\Grand Engine Master\wt-systems`, pushed as `office/systems`. The Home Lead merges it into `night/engine-draft1-unity`.
- Before each commit: `git pull --rebase --autostash origin night/engine-draft1-unity`; `git add` only Systems files.
- Report to the Office Lead only. Bot runs happen on PC1 at home: Systems writes the bot plan, the Office Lead relays it.
- Not on this PC: Blender, ComfyUI, GPU work, anything in `GrandEngine/Assets` (knobs.csv rows only when a Lead says so).

## Open tasks

| # | Task | Status | Files | Done when |
|---|---|---|---|---|
| fight (track 3) | Fight numbers from the Helldivers research | **Locked** (sys-fight-numbers-v1, director yes on the board). The `fight_*` knobs are already in knobs.csv. **Waiting on a PC1 bot fight pass on the first raid**, then the director plays. | `reports/Systems - Fight numbers from Helldivers research.md`; chart `ArtSource/Board/Fight/fight_ttk.png` | Bot pass shows about 1 down per 4 raids and a survivable first raid (10 Siphons + 3 hunters). Too hard: `fight_siphon_aggro_m` 8 → 5 first. Retune written up. |
| bar drop | Bar drop from 3 face mouths + VFX-only fountain | Spec done, locked (sys-bar-landing). Coder 2 says built (grey box v08). **Check the build.** | `reports/Systems - Bar shoot-out landing options.md`; PC1 folder `reports/playtest/greybox-v08-bardrop-2026-12-02` | Each bar drops from its zone's mouth onto its own zone; sparks die in the air. |
| GM ask | "~1.6 s ship-to-beam beat" for the REV view | **Not started.** The 1.6 s is already in the lock (gm-rev-camera-v1/v2: glide to B2 1.2 s, beam ~1.6 s); Systems checks it against the shift/spool rules. | GM REV view v2 report; `reports/Systems - Call-downs and crater fuel.md` | One line to the Lead: does 1.6 s fit spool 0.6 s and no pause after a shift, and not block the gas or the next shift. |
| #3 / R3 | R3 smoke fronts verdict | **Waiting on PC1 logs.** The a03e855 sequence was cut off: 4 runs, "the other five R3 passes did not run". | `reports/Systems - R3 smoke fronts numbers.md`; `reports/playtest/PC1_report_2026-12-02.md` | Undefended runs wreck 3–10 buildings, defended hold, raids at the planned rate. `front_holes_max` 3 is a csv change only. |
| first-10 | First-10 retune list | First-tech costs in (4ea8bb0). Rest waits on the director's play. | "First-10 retune list" in `reports/session-log/Systems - handover.md` | After the director plays: apply the list; raise the carry-cap question (no cap; the bot held 1045 ore). |
| B (locked) | Growing surges | On paper. Check on the next raid bot run. | `reports/Systems - Build A retune 3.md` | Strain bands hold; late tier 1 ≈ 1 down per 4 raids. |
| #34 | Wall v3 (`wall_hp` 60) | Built. Check on a bot run with walls. | `reports/Systems - Wall v3.md` | Raiders break in as planned; camera fade works. |
| #10 | Bot test plans R11–R13 (slow builder, fast builder, never ships; 60 min each) | Next, after R3 is clean. | `reports/Systems - Bot test plans R11-R13.md`, `reports/Systems - decision log.md` | Runs asked for through the Lead; logs read. |

Work-list rows also marked office-Systems: #20 wall redesign (superseded by wall v3, locked), #30 Factorio first-30 study (file exists), #36 first raid fight (card up), #42 symmetric trays (Z2 and trays A locked). Ask the Lead whether #20/#30/#42 can be marked done.

## Numbers and decisions not yet in a report
- **Surge ramp mismatch:** knobs.csv has `surge_ramp` 0.03 / `surge_ramp_max` 0.25; Build A retune 3 says 0.05 / 0.5. The csv value is the live one. Decide which to test on the next raid bot run.
- **Regen:** live values `regen_delay` 4 / `regen_rate` 8 (knobs.csv). The 7 / 4 in Fight.cs:17–18 are unused fallbacks.
- **Fight model behind the chart:** time to kill = (hp / (damage × hit chance) − 1) / rate. Hit chance = (half-width / (range × tan(spread)))², capped at 1. Half-widths: Siphon 0.35, hunter 0.40, Knocker 0.60 m. Damage 1 up to 12 m, then linear to 0.25 at 25 m.
- **Bar drop timing:** a forge tick is `GameState.BarTime` 1.0 s ÷ burn speed; late burns ≈ 14 bars/s (≈ 5 per mouth). Keep the 40 on-screen cap.
- **Helldivers research gaps (unverified):** enemy speeds in m/s, melee swing rates, the Trooper's range. Our speeds stay at today's values.
- **Rev playtest lock (rev-playtest-1):** bars only from the P2 shelf, never by hand; no walking during a rev. Check the bar-drop spec still fits.

## Next step
Waiting for the Office Lead's go on the plan sent 2026-12-02.
