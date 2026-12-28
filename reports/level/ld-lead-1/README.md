# LD-LEAD-1: leading him from the wake spot to the hull nose (Level Designer, 22 Dec 2026)

This is a proposal only. Nothing is built into the crash site or Unity. It uses the site from CrashSite_v02.

**The question:** on the first evening, with no UI marker and no text, how does the player get from where he wakes to the nose? The nose is the only roof, and his fire inside it is how he survives the first night.

## Sheets
- `LD-LEAD-1_option_A.png`, `_B.png` and `_C.png`. Each sheet has:
  - a top-down plan with the sight line from the wake spot;
  - an eye-level night still from the wake spot, looking at the nose;
  - what he sees first, what pulls him, what goes wrong if he walks the other way, the cost to build, and the cons.
- `LD-LEAD-1_compare.png`: the four stills side by side (now, A, B and C).
- `_raw/`: the raw stills and plans, plus `lead1.json` with the distances and line-of-sight results.
- Scripts, to rebuild everything:
  - `tools/blender/make_ld_lead1.py` (Eevee for the stills, Workbench for the plans)
  - `tools/level/ld_lead1_sheet.py`

## What the site does today (shared by all three options)
- **Distance:** 37 m from the wake spot to the torn end of the nose, 41 m to the bulkhead door inside it.
- **Sight line:** no hull blocks it (checked with a ray in Blender). One stand-in tree stood on the line 11 m out, and I removed it for the pictures.
- **Fog:** it reads to about 38 m, so at 41 m only a light can be seen. Without a lead, the nose is invisible and F7 is a speck (see the compare sheet).
- **He wakes facing the wrong way:** he faces east, towards F1 and the hold. The nose is 54 degrees to his left, outside the camera's view. All three options need the wake facing turned towards the nose; F1 then lights the snow at his right.
- **The hold competes as a shelter:** it is 8 m away, walk-in and lit by F1. Its far end has a 1.6 m way out, so it is open at both ends and the wind runs through it. The Coder's shelter check must treat it as exposed, or he will spend the night there.

## The three options
| | A: a cold lamp in the nose | B: an ember trail of crate wood | C: wind, drifts and a banging hatch |
|---|---|---|---|
| What he sees first | A cold white square of light, 41 m away | A broken line of small embers at his feet, going into the dark | Almost nothing; then he hears a hatch slam |
| What pulls him | The only light that is not fire (dread and hope) | The need: each ember is dry wood he can pick up | The sound, and the wind at his back |
| Other way | Warm but windy hold; fires leading south, no roof | The line stays in sight; the embers die in 15-20 min | Colder into the wind; deep snow over the drifts |
| Cost | Art: a lamp. Coder: one dying light | Art: 2-3 crate slats with a glow. Coder: a smoulder state on wood | Art: a hatch. LD: drifts. Sound: a slam and wind. Coder: wind in the cold, a 3D sound |

## My pick: B, the ember trail

**Cons first:**
1. **It can look like a breadcrumb line.** Spaced evenly, it reads as a game path. The pieces must lie as a scattered fan from the burst crates, not as a dotted line. That makes the lead weaker.
2. **Embers this long are a stretch.** In wet snow, embers lasting 15-20 minutes is longer than real life.
3. **It costs some lights.** Nine small lights; only the nearest three should cast light.
4. **It depends on the wood rules.** It needs crate slats to count as pick-up wood under the log/stick/kindling rules. I have not checked how the Coder built carrying.
5. **It is weaker than A at range.** The line fades about 25 m out. The last stretch relies on F7 and the pile.

**Why I still pick it:**
- **It uses the game's own need, not a sign.** Wood leads to fire, and fire to the roof: he follows the thing he needs.
- **It works in the dark because the guide is itself light.** That matches "light is the tool".
- **It teaches that fires die.** The line goes out, so he learns to move while he can still see.
- **The cost is small.** The crash-only wood is needed anyway.

**Fallback:** A, if the trail reads as breadcrumbs in play. A is the strongest pull, but the most "game beacon".

**Cheap extra layer for later:** C's banging hatch, as sound only. C's drifts do not work at night.

## Other notes
- **Watcher's beam:** it should stay out of this view (it sits far off to the south-west in the sheets). A second light in the dark would compete with the lead.
- **Guesses:** the numbers in the sheets are guesses, not tested: ember life 15-20 min, hatch every 4-8 s, lamp dying at 21:00.
