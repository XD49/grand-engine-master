# Dead spot D1: three small fillers (Systems, explore)
office-Systems, 2026-12-03. **PROPOSED.** From the first-hour pacing sheet (card of-sys-first-hour). Minutes ~16–24 (to ~35 if Automation is slow) bring no new threat while research waits on parts.

The three fillers below use only what already exists, with **no new art**:
- raids and Siphons with ore sacks;
- the heat curve and the frost look;
- spills (`Spill`, which the bot already gathers);
- the Lectern needle and sounds.

Each fires **once**, in order, about 4 min apart, so the gap gets one new thing every ~4 min.

---

## 1. The Snatch (a raid variant), ~16 min
- **What happens:** one small raid (6–8 Siphons, no Glowplugs) comes from **an unopened side**, off the usual line (`group_offline_share` already does this). It goes straight for **the bar shelf**, not the buildings. Each Siphon grabs bars and runs for the fog with an orange sack.
- **The twist:** the ones that get away leave a **trail of 3–4 Spill piles** (each one a count of bars, brief 11 A5) into the fog, toward where the first nest will dig in. Following it is optional. It hints at the nest before the nest exists, and you get some bars back.
- **What the player feels:** "They're after my bars now, and they came from somewhere new."
- **Rules held:** the raid still comes from Noise (it replaces one normal raid, no extra). The warm edge doesn't move.
- **Knobs:**
  - `snatch_at_min` 12–22, 16 (0 = off)
  - `snatch_size` 4–10, 7
  - `snatch_target` shelf
  - `snatch_trail_drop` 0–1, 0.5 (share of stolen bars dropped on the way)
  - `snatch_trail_toward_nest` 0/1, 1
  - `snatch_trail_piles` 3–4, 4 (the dropped share is split evenly across the piles; each pile is one Spill count, picked up with E)

## 2. The Cold Snap (an engine event), ~20 min
- **What happens:** the night bites. For 120 s the engine **cools 2× faster** (heat carry-over runs double speed in Running and Cooling). The frost look creeps in at the edge, **as a look only** (GM's rule: the warm ground you earned is never lost). The Lectern needle drops visibly. Sound: wind rises, the idle sags.
- **The answer:** keep shipping. Each ship during the snap adds **a little Power Stroke charge** (`snap_ship_charge` 0.05, on top of the usual ~0.1), so fighting the cold pays.
- **What the player feels:** "The cold is pushing back; I have to keep the god fed."
- **Lore (GM):** it fits "the god breathes / gone cold" and the director's "fighting the cold". Engine words only.
- **Rules held:** no build-area change, no power-area change, no new failure state. A1 cold (half speed) still applies only if heat actually reaches 0.
- **Knobs:**
  - `snap_at_min` 16–26, 20 (0 = off)
  - `snap_s` 60–180, 120
  - `snap_cool_mult` 1.5–3, 2
  - `snap_ship_charge` 0–0.1, 0.05
  - `snap_frost_look` 0/1, 1
  - `snap_pause_in_raid` 0/1, 1

## 3. The Spilled Hauler (a find), ~24 min
- **What happens:** a big **spill** (the same pile object as the opening spills) appears just **past the warm edge**, 15–25 m out in the fog. It's marked by a short metal-groan sound and the compass ping we already use for spills. It holds **gears and copper bars**, which are exactly what research is waiting on in this gap.
- **The catch:** it's outside the warm ground. Gathering takes ~20 s of hand pickup, and **strays** are drawn to anyone out there (the existing stray rule, sooner: `hauler_stray_s` 30).
- **What the player feels:** "That's the gears I need, but it's out in the cold."
- **Lore (GM):** a broken scavenger haul; the Siphons dropped it. No luck or treasure words on screen; the HUD just says "Spill".
- **Knobs:**
  - `hauler_at_min` 20–30, 24 (0 = off)
  - `hauler_dist_m` 10–30, 20
  - `hauler_gears` 0–20, 8
  - `hauler_copper_bars` 0–40, 20
  - `hauler_stray_s` 15–90, 30

**Why these amounts:** 8 gears and 20 copper bars cover most of the gap between one 180 s research (smelt1, labs, logistics: Gear 15, Copper bar 25) and what a mid-game factory has.

---

## Timing in the gap
| Min | Event | What's new |
|---|---|---|
| ~16 | The Snatch | a new raid target, a trail toward the future nest |
| ~20 | The Cold Snap | the cold fights back, ship to hold heat |
| ~24 | The Spilled Hauler | a find outside the warm ground that unblocks research |
| ~25 | Automation (as now) | — |

**If Automation is slow (~36):** each event moves by the minutes measured. Fire them at 40%, 60% and 80% of the way from the first raid to Automation, instead of fixed minutes (`d1_scale_to_tier` 0/1, 1). Then the gap always gets three beats.

**Alternative (not picked): a Lectern moment.** At ~20 min the Lectern needle twitches on its own and the engine "speaks" (a deep chuff, the codex gets a line). It's lovely lore, but it's not gameplay, so it fills the gap less. GM may want it alongside the Cold Snap's needle drop.

## Bot check (home, with P1)
Log the three events.

**Pass:**
- no event lands within 3 min of a raid's tell;
- bars lost to the Snatch ≤ 20% of the shelf;
- the bot gathers the hauler ≥ 3 of 4 seeds;
- no cold reached during the Snap for a bot that ships normally.

## Systems' pick
All three, in this order. Each one is small, uses parts we already have, and teaches something the next hour needs: the nest's direction, keeping the god fed, and going out past the edge.

---

## Fit with nest heat and heat carry-over A1 (checked 12-03)
**Verdict: no clash.** Three rules make sure of it.

| Check | Finding | Rule |
|---|---|---|
| Nest strays while Hot (nest raids "heat") | The fillers fire before Automation, and the first nest digs in after it (5–10 min later). So **no nest stands during D1**, and no heat strays can stack with the fillers | Fillers always fire before the first nest. With `d1_scale_to_tier`, the last one (80%) still lands before Automation |
| Cold Snap vs A1's curve | A1 has three parts: Hot (half-life 15 s, the factory bonus), Running (a timed hold to `cool_start_s` 190 s), Cooling (`cool_fade_s` 20 s) | **The Snap speeds up only the Running hold and Cooling** (190 → ~95 s, 20 → 10 s). It **never touches the half-life**, so the after-ship factory bonus and the economy stay the same |
| Does the Snap force cold? | Cold comes ~105 s after a ship during the Snap, not ~210 s. A player shipping every 1–2 min stays warm; one away 3+ min goes cold → half speed (A1, mild) | That's the intended pressure. Cooling still pauses in raids (`cool_pause_in_raid`), and the Snap pauses too (`snap_pause_in_raid` 1) |
| The slider (`heat_time_scale`) | The Snap multiplies on top of the slider | Clamp: during the Snap, the Running hold is never under 60 s (`snap_min_hold_s` 60) |
| Overheat | Faster cooling means a re-ignite starts lower (`carry_frac` × less heat), so the overheat risk goes **down**, not up | — |
| Upgrades (Water jackets, Banked fire) | The tree opens after Automation, so none exist in D1. If the Snap is ever reused later, Banked fire still helps (it lengthens what the Snap halves) | — |
| Snatch and the stray rule | The Snatch replaces one Noise raid. Following its trail into the fog can draw normal strays (the existing calm rule), not nest strays | — |
| Hauler and the Snap | 4 min apart (the Snap ends at ~22, the Hauler is at ~24), so the trip out isn't also a cold squeeze | Guard: the Hauler never spawns within 120 s after the Snap ends (`hauler_after_snap_s` 120) |
| Later in the game | If the Snap were repeated while a nest stands, lower heat means **fewer** heat strays: it helps the player, so it doesn't stack | In hour 1, it fires once only |

New knobs from this check:
- `snap_min_hold_s` 30–120, 60
- `hauler_after_snap_s` 0–240, 120

## World-rules fix 12-04 (brief 11 A5)
- **Rule 2:** the trail is **3–4 Spill piles**, each a single count (bars = stolen × `snatch_trail_drop` ÷ `snatch_trail_piles`), laid 10–15 m apart toward the future nest. No bar is ever its own object. The piles use the same Spill record and view as the D1 scavenger haul.
