# Turntable rules v02: fixed spin, Factorio-referenced rates (Systems, explore)
office-Systems, 2026-12-04. **PROPOSED.** v01 is kept: its footprint, gear-sync, drops, filters and swap-cost list still hold except where this page changes them.

**Director (12-04):**
- "Lets try to use factorio as reference for numbers for now."
- The ring turns at a **fixed speed**. Tiers come **only from adding tongs**.

## 1. Factorio reference (vanilla, chest to chest, hand size 1)
| Factorio | Items/s, Lead's figures (1.1-era wiki) | Items/s, wiki 2.0 table | **Turntable match** |
|---|---|---|---|
| Burner | 0.6 | 0.79 | **1 tong: 0.4** |
| Inserter | 0.83 | 0.86 | **2 tongs: 0.8** |
| Long-handed | 1.2 | 1.25 | **3 tongs: 1.2** |
| Fast | 2.31 | 2.5 | **6 tongs: 2.4** |
| Bulk | 2.31 swings × hand 2→12 | 5 → 30 (the wiki's prose says 27.7 at hand 12) | see §4 |

- **Belts:** yellow 15/s, red 30/s, blue 45/s, all for both lanes. **Our belt is one lane at ~6.5/s** (2.2 tiles/s ÷ 0.34 gap), close to **one yellow lane (7.5/s)**.
- So the ratio that matters, one mover's share of a belt lane, comes out near Factorio's:
  - 2 tongs fill **12%** of our belt; a Factorio inserter fills 11% of a yellow lane.
  - 6 tongs fill **37%**; a fast inserter fills 31%.
- **The Lead's sketch holds: 2.5 s per turn (0.4 rev/s).** The 2.0 table is ~5% faster across the board, so it doesn't change the ratios.

## 2. Tiers (fixed 2.5 s turn)
**Rate:** items per second = tongs × 0.4. A tong grabs as it passes the back station.

| Tier | How you get it | Tongs (sockets) | Items/s | Seconds per item | Today |
|---|---|---|---|---|---|
| **Crude** | start (hand-made) | **1** (0) | 0.4 | 2.5 | crude 1.8 s |
| **Second tong** | node `inserters` (60) | 2 (0, 3) | 0.8 | 1.25 | 0.9 s |
| **Third tong** | new node (~400, needs Automation) | 3 (0, 2, 4) | 1.2 | 0.83 | none |
| **Full ring** | node `fasthands` (1200) | 6 (all) | 2.4 | 0.42 | 0.64 s |

- **The 1-tong crude tier works.** GM's rule bans 4 arms, not 1, and the closed ring still reads as the Turntable. GM's look call: does 1 tong read as lopsided?
- **Rename for GM:** "Oiled bearings" was a speed node, so it no longer fits a fixed spin. The placeholder is **"Second tong"**.
- **Fast hands** keeps the combo arm's ×1.4. Only the turntable part becomes "Full ring".
- **No speed research at all:** the speed knobs are fixed (`InserterMult` and `Crude` go away for the turntable).

## 3. What the fixed spin does
**The first hour: no bottleneck change.** The turntable is still faster than whatever feeds it or takes from it.

| Feed or use | Rate | Turntable tier that keeps up |
|---|---|---|
| Crude drill (half speed: 1 ore per 4 s) | 0.25/s | crude 1 tong (0.4) ✔ |
| Basic drill (1 ore per 2 s) | 0.5/s | 2 tongs (0.8) ✔ |
| Smelter (1.6 s) | 0.625/s | 2 tongs (0.8) ✔ |
| A burn eating fuel (`burn_eat_s` 2.5) | 0.4/s, plus pushes | 2 tongs ✔; crude 1 tong only just |
| Big drill (×3) | 1.5/s | 3 tongs ≈ (1.2), 6 tongs ✔ |

- **⚠ Flag F1:** the second tong drops from today's 1.11/s to 0.8/s (−28%), and the crude tier from 0.56/s to 0.4/s.
  - On paper nothing starves.
  - But with **crude 1 tong feeding the engine during a burn**, fuel only just keeps up, so a push (1 + k/2 items) can flame out.
  - **Fix if the bot shows it:** the second tong comes earlier (it's the 60-cost first research anyway). Or tutorial step 10 hands out the engine-feed turntable with 2 tongs.
- **A big drill wants 2 turntables or the full ring.** That fits Factorio, where you also need more than one inserter or a fast one.

**90° drops:**
- **The rate is the same as 180°**, because grabs come every turn ÷ tongs whatever the drop side.
- Only how long one item rides changes: 180° = 1.25 s; 90° = 0.625 s or 1.875 s, depending on which way that tile turns.

**A blocked tong** can't stop the ring. It carries its item round and tries again at the next pass, and it can't grab while full. The ring never stops. In the sim the turntable still sleeps (as today); only the view spins from the global clock.

## 4. A bulk equivalent: "Wide tongs", one step later
- **Factorio:** a normal hand goes 1 → 3 with research, and the bulk hand 2 → 12.
- **Ours:** one research node, **"Wide tongs"**, at **T6 (throughput, side 2)**. Each tong carries **up to 2 of the same item** from chests, machine outputs and belts.
  - The full ring then moves **4.8/s, 74% of a belt**.
  - It needs **no new building and no new look** beyond a wider jaw (Art).
- **Belt cap:** `turntable_rate_cap` = belt lane rate (6.5/s). It still doesn't bind.
- **No hand 3+ for now.** Above 2, one turntable could fill a belt, and the belt becomes the only limit. Leave that for side 3 or 4, if ever.

## 5. Same-direction rings (the director's second mock-up)
**Setup:** all rings turn the same way. The rim stays in its tile, and the fingers reach out only at the stations.

**Result: the tongs collide at the size v01 uses.**
- Two neighbouring tongs move in **opposite directions** where the rings face each other (one going down, the other going up).
- Whatever the phase, each pair crosses the shared edge at mirror angles. The gap is then 1 − 2r·cos(s), and s is always within ±15° of the edge with 6 sockets.
- At v01's tong tip radius of 0.45–0.5 m, the gap falls to **0.03–0.13 m**, less than a 0.25 m tong head.
- **A phase offset can't fix it:** every offset gives a crossing near the edge.

**Minimal fix: a smaller ring, not a gap rule.**
- Keep the **tong tips at radius ≤ 0.39 m** (rim ~0.35 m). Neighbouring tongs then always pass ≥ 0.25 m apart.
- Rings sit side by side as **separate discs that never touch** (no meshing teeth).
- The fingers still reach the full 1 m at the stations, and no sync is needed.
- A gap rule (no two side by side) would work, but kills belt rows, so **no**.

| | Meshing (v01) | Same direction |
|---|---|---|
| Rim / tong tip | 0.45 / ~0.5 m | **~0.35 / ≤ 0.39 m** |
| Sync | global clock, checkerboard direction, 30° odd offset | global clock only (or none) |
| Neighbour gap | tongs interleave (~0.26–0.28 m) | ≥ 0.25 m, no contact |
| Read | a works floor turning together, like gears | a row of identical spinners |
| Rule cost | none | none |

**Systems' pick stays meshing** (the engine-works look, and the bigger ring reads better at third-person distance). Both are legal, so it's the director's call on the mock-ups.

## Knobs (v01 → v02)
- **New:** `turntable_turn_s` **2.5** (fixed; was 1.8 plus the crude 3.6) · `turntable_tongs` **1/2/3/6** (was 2/3/6) · `turntable_hand` 1 → 2 (Wide tongs, T6)
- **Same-direction only:** `turntable_mesh` 1 = meshing (rim 0.45), 0 = same direction (rim 0.35, tips ≤ 0.39)
- **Removed:** `turntable_crude_turn_s` · the turntable's part of `Tech.InserterMult`
- **Unchanged:** sockets 6, finger reach 1 tile, drop side, rate cap, filters

**For the director:**
1. Fixed spin of 2.5 s with 1/2/3/6 tongs = 0.4/0.8/1.2/2.4 per second (Factorio's burner/inserter/long/fast)? **Systems' pick: yes.** It's a bit slower early than today (F1), with a bot check.
2. "Wide tongs" (hand 2) at T6 as the bulk step? **Systems' pick: yes.**
3. Meshing or same direction? **Systems' pick: meshing.** Same direction needs the smaller ring.
