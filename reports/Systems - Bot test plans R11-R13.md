# Systems: bot test plans R11–R13 (slow builder, fast builder, never ships)

Systems Designer, 2026-12-01. These runs check the locked rule: **raid rate comes from shipping, and slow builders must not get a calmer game** (Studio - Locked, 2026-12-01). They replace the setups in `Systems - Tension director.md` §6 and use the B pass bands from `Systems - Build A retune 3.md`.

**Go (2026-12-01, after R1c):** run them once the Coder fixes the bot freeze (stuck in "burning" after two downs); they can share a batch with the R1b re-run on retune 5. The R11/R12 Strain, held and downs bands are retune 5's.

## Common setup
- Build: **retune 5** knobs (`Systems - Build A retune 5.md`), **`bot_hold_side` 1** in all three runs. Speed 8, same as R1b.
- Seeds: the same 2 seeds as R1b, so R11 and R12 compare on the same maps.
- Length: 60 min of game time each.
- The bot's speed knob is its think time (`bot_think_lo` / `bot_think_hi`, today 2 / 4 s).
- Logs to read: `STRAIN` (every 10 s), `MOOD`, `DIRECTOR`, `burn N: shipped`, `nest_*`, `stroke_*`, and Haul at each raid.

| Run | Think time | Other change |
|---|---|---|
| **R11 slow builder** | 6 / 8 s | none |
| **R12 fast builder** | 1 / 2 s | none |
| **R13 never ships** | 2 / 4 s | the bot builds and mines but never presses ship. **Needs one bot-only knob, `bot_no_ship` (1 = never ship).** Burns that would ship flame out instead. |

## Pass bands
**R11 and R12, each:**
- In raids: Strain over 50 for at least 40% of the Peak time, and over 90 less than 10%.
- Between raids: Strain under 10 for at least 70% of the time.
- Raid peaks rise over the first 6 raids, on average (`surge_ramp`).
- Downs: none in the first 3 raids, then about 1 per 4 raids. Raids held 60–85%.
- R11: at least one raid every 12 min after the first (with B, raids come about every 8 min for a steady shipper).
- R12: raids no closer than 4 min apart (relax 120 s plus three waves).

**R11 vs R12 (same seeds):**
- Raids per hour within 30% of each other. **This is the check for the locked rule.**
- Points per raid follow Haul: R12's raids are bigger because it has shipped more, not because they come more often.
- Peak Strain per raid within 15 points of each other. A slow builder fights as hard; it just has a smaller factory.

**R13 never ships:**
- No raid before about 50 min. The floor (2 Noise/min, no calm boost, no strays in B) is the only source, so this is expected and matches "raids come from shipping".
- One floor raid lands by 55 min, at the smallest size (base points only).
- Nothing breaks: no stuck director, no Strain stuck above 0 with no enemies, nests still spawn and can be found.
- Flag only, not a fail: if the director thinks 50 min of calm is too long for a stalling player, the fix is the floor rate, not shipping.

## If a band fails
- R11 has far fewer raids than R12 (over 30% apart): the slow builder ships less often but with bigger ships. Check `noise_per_ship` scaling (each ship should count about the same, whatever its size). If ships are scaled but still too few, raise `noise_floor_per_min` from 2 to 3–4, so time fills part of the gap.
- R12 has raids closer than 4 min: raise `relax_s` or lower `noise_per_ship` to 6.
- Downs too high in either: lower `surge_ramp` to 0.03 before touching raid size.

## Asks
- **Coder:** add `bot_no_ship` (bot-only knob), then run R11, R12, R13 on the R1b seeds and drop the logs in `GrandEngine/PlaytestLogs/`. About 3 × 2 runs of 60 min at speed 8.
- **Systems:** reads the logs and retunes.
