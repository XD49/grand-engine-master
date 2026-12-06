# UI Designer: Revving screen v02 (6 Dec, director REVISE on lead-rev-gauge-place)
**The brief, in short:**
- The screen is the dial, with lots of information.
- The UI may cover the Master, but never the engine.
- Two quarter gauges poke in from the bottom corners.
- An instrument band runs along the bottom edge (floor only).
- Big reactions to rev and heat, and a reward for the perfect shift.

Drawn on the real clean REV plate (`2026-12-06_02-52_rev_view_clean.png`) in today's flat look. Script: `tools/ui-mockups/rev_screen_v02.py`.

## Files (`reports/explore/ui/`, `UI - Revving screen v02 - ...`)
- **Base frame:** `base (step 1).png`
- **Bottom band:** `band options sheet.png`, plus one full frame per option (`B1 sound wave.png` ... `B4 cylinder meters.png`)
- **Rev / heat reaction:** `reaction options sheet.png` (each option at low rev + mid heat and at high rev + top heat), plus `X1` ... `X3` full frames
- **Perfect-shift reward:** `perfect reward options sheet.png`, plus `P1` ... `P3` full frames

## The two corner gauges (the same in every option; the Lead's lean)
**Right: REV** (quarter gauge, R 470 px)
- Carries:
  - the 0-8 scale;
  - the green shift window;
  - the red zone from RedStart;
  - the needle (no smoothing, as the Lab);
  - the big gear number in the hub;
  - the 10 shift lights round the rim: green, then amber, then red.
- It covers the Master, which is allowed now.

**Left: HEAT** (quarter gauge, R 250 px)
- The heat arc runs from ice white/blue through yellow to red.
- It has a needle and a flame mark, and no word.
- It is smaller because the engine housing starts at x 255.

The lever box needle stays heat (lock kept); this on-screen heat gauge mirrors it.

## Bottom band options (y 902-960, floor only, between the gauges)
| | Option | Why it is cool |
|---|---|---|
| B1 | Sound wave (the director's example) | You see what you hear: every chuff is a peak, so the beat you shift to is on screen |
| B2 | Firing order 1-3-4-2 | A running light like a drum machine: the engine's own rhythm, and it teaches the firing order |
| B3 | Rev trace | A chart recorder of your last 20 s: every shift leaves a mark, green when it hit the window. Your record as Master |
| B4 | Cylinder meters | Four level meters, one per cylinder, kicking with each stroke: a race-car console |

## Rev / heat reaction options (effects are masked off the engine box)
| | Option | What it does |
|---|---|---|
| X1 | Flame rim | Flames lick off both gauge rims and the band. They grow taller with rev and change colour with heat: yellow, then orange, then **blue** at the top (his "fire turning blue") |
| X2 | Heat glow | The screen edges and gauge faces glow from within: warm, then blue. Calmer and big |
| X3 | Embers | Sparks stream up from the console: more with rev, blue sparks at the top heat |

## Perfect-shift reward options (the 0.4 s after a shift lands in the green)
| | Option | What it does |
|---|---|---|
| P1 | Shock ring | A white-blue ring bursts out of the rev hub and the new gear flashes white |
| P2 | Blue breath | Every flame breathes blue-white for 0.4 s and the shift lights turn blue: the engine burns clean |
| P3 | Stamp + streak | The new gear slams in big over the Master with a brass ring. A streak pip counts perfect shifts in a row |

**UI pick:**
- **B1 sound wave:** his own example, and it ties the eye to the chuff we shift on.
- **X1 flame rim:** it is literally "fire burning, fire turning blue".
- **P1 shock ring:** it reads differently from X1, so the reward never gets lost in the fire.

P3's streak pips could be added to any pick.

## Checked against locks
- **Never on the engine:** effects are masked off the engine box. The left gauge stops before the housing. The band sits on floor only; it touches the flywheel's foot at y 902-915, and I flag that for the director.
- **gm-rev-camera R1 v2:** the REV section view is unchanged; I drew on the real plate.
- **rev-gauge-hud:** on screen only, no picture-in-picture. **Lever box needle = heat:** kept.
- **Accent #F2B226:** kept.
- **Red:** used only for the red zone, the last shift lights and the heat top, all of which mean danger.
- **Engine-world words only:** there are no words on screen at all, only numbers.
- **The Master is covered** on purpose (his new rule).

## Bonus phase on this screen (`bonus phase.png`)
This matches his HUD note that the bonus phase reads red:
- both gauge rims and the band edge turn red;
- the band wave turns red;
- the flames burn orange-red;
- the bonus time left is a red arc round the gear hub, which empties as it runs out.

There are no words. Outside the bonus phase it goes back to the normal look.

**Open:**
- The real flywheel overlap at the band, to be checked on an in-game capture once built.
