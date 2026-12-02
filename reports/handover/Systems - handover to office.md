# Systems: handover to the office PC (2026-12-02)

**Read first:**
- `reports/Team - how we work.md` (rules; rule 9 = report to the Lead only)
- `reports/session-log/Systems - handover.md` (the long history and key docs)
- `reports/Studio - Locked.md` and `reports/Studio - Work list.md`

**Rules:** don't commit, push or switch branches; the Lead commits. Edit only Systems files. Update the `systems` line in `reports/board/status.json` every turn.

## 1. Open Systems tasks

| # | Task | Status | Files | Done when |
|---|---|---|---|---|
| new (fight feel, track 3) | Fight numbers from the Helldivers research | **Waiting on the director's yes.** Coder 2 will turn the Fight.cs consts into `fight_*` knobs. | `reports/Systems - Fight numbers from Helldivers research.md`; chart `ArtSource/Board/Fight/fight_ttk.png` (`make_fight_ttk.py`) | The director says yes. The knobs go into knobs.csv. A bot fight pass shows about 1 down per 4 raids and a first raid (10 Siphons + 3 hunters) that is survivable; if it is too hard, set `siphon_aggro_m` 8 → 5 first. Then the retune is written up. |
| new | Bar drop from 3 face mouths + VFX-only fountain | **Spec done.** Coder 2's status says it is built (grey box v08 has the 3 mouths). | `reports/Systems - Bar shoot-out landing options.md` (top section; A/B/C below are out) | Check the build: each bar drops from its zone's mouth onto its own zone, and the sparks die in the air. |
| ask from the GM | "~1.6 s ship-to-beam beat" for the REV camera view (the GM's status line is waiting on Systems) | **Not started.** | GM's REV view v2 report; `Systems - Call-downs and crater fuel.md` | One line to the Lead: the time from ship (lever) to beam that fits the shift and spool rules (spool 0.6 s, no pause after a shift). Check that 1.6 s doesn't block the gas or the next shift. |
| #3 / R3 | R3 smoke fronts: verdict on the clean reruns | **Waiting on the PC1 logs** (`reports/playtest/`). `front_holes_max` 3 is a csv change only. | `reports/Systems - R3 smoke fronts numbers.md` (loss targets) | Undefended runs wreck 3–10 buildings, defended runs hold, raids come at the planned rate. Retune or sign off. |
| first-10 | First-10 retune list | First-tech costs are in (4ea8bb0). The rest waits on the director's play. | The "First-10 retune list" section in `reports/session-log/Systems - handover.md` | After the director plays: apply the list, and raise the carry-cap question (no cap today; the bot held 1045 ore) through the Lead. |
| B (locked) | Growing surges (`surge_ramp` 0.05, max 0.5) | On paper. Check it on the next raid bot run. | `reports/Systems - Build A retune 3.md` | The Strain bands hold, and late tier 1 has about 1 down per 4 raids. |
| #34 | Wall v3 (wall_hp 60) | Built. Check it on a bot run with walls. | `reports/Systems - Wall v3.md` | Raiders break in as planned, and the camera fade works. |
| #10 | Bot test plans R11–R13 (slow builder, fast builder, never ships; 60 min each) | Next, after R3 is clean. | `reports/Systems - decision log.md` (R10–R16) | The runs are asked for through the Lead and the logs are read. |

## 2. Numbers and decisions not yet in a report
- **Regen:** the live values are `regen_delay` 4 / `regen_rate` 8 from knobs.csv. The 7 / 4 in Fight.cs:17–18 are unused fallbacks; keep 4 / 8 when the consts become knobs. (Now also noted in the fight doc.)
- **Today's fight, for comparison:**
  - Gun: 5/s, 35 m, perfect hitscan.
  - Health and hits: Siphon 3 hp / 5 per 1 s; hunter 8 hp / pounce 12 (4 m), bite 6/s; Knocker 12 hp / 15 per 1.4 s, charge 12.
  - `biter_every` 0, so Siphons never attack the Driver today. The fight proposal adds `siphon_aggro_m` for this.
- **Fight model behind the chart:** expected time to kill = (hp / (damage × hit chance) − 1) / rate.
  - Hit chance = (target half-width / (range × tan(spread)))², capped at 1. Half-widths: Siphon 0.35, hunter 0.40, Knocker 0.60 m.
  - Damage is 1 up to 12 m, then falls linearly to 0.25 at 25 m.
- **Bar drop timing:** a forge tick is `GameState.BarTime` 1.0 s divided by the burn speed, so late burns reach about 14 bars/s (about 5 per mouth). Keep the 40 on-screen cap.
- **The Helldivers research has unverified gaps:** enemy speeds in m/s, melee swing rates and the Trooper's range. Our speeds stay at today's values.

## 3. What stays on the home PC
- **Nothing in Systems needs Blender or Unity.** Systems works in markdown plus small Python scripts that write HTML, rendered to PNG with Edge headless. Any Windows PC with Python and Edge can do this; the render command is in each `make_*.py` header (use absolute `file:///` paths).
- **Bot runs happen on Playtester PC1**, which pushes logs to `reports/playtest/`. Read them after `git pull --rebase --autostash`, and ask for new runs through the Lead.
- **Unity and the Unity editor belong to the Coder.** Systems sends the Coder knob tables through the Lead and never edits `GrandEngine/Assets` (except knobs.csv rows, and only when the Lead says so).
- **Board cards live in an Artifact database** that the Lead manages on the home PC. Systems only supplies the doc and the pictures.
