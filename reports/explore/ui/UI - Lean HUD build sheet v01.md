# UI Designer: Lean HUD build sheet v01 (for Coder 1, roadmap M1-10)
Locks this follows:
- **lead-hud-less-info:** the director approved the lean HUD on 6 Dec, with ring colours normal yellow, bonus red and cold ice.
- **systems-cold-shrink** and **systems-warm-ring-v01:** the cold drain and the full freeze.

Everything is drawn on the real 6 Dec captures, in today's flat look. Script: `tools/ui-mockups/hud_build_v01.py`.

## Files (`reports/explore/ui/`, names start `UI - Lean HUD build sheet v01`)
- **The annotated picture:** `.png`. It has 4 frames: A lit walking, B raid, C crank, D full freeze.
- **Clean frames:** `- normal`, `- bonus`, `- cold`, `- full freeze`, `- full freeze flash`, `- raid`, `- crank`.
- `- ring states.png`: normal / bonus / cold / frozen / coal low / coal out.
- **Textures:** `ArtSource/UI/HUD/` (you import them; nothing was written into Assets).

## Elements (px at 2048x960; scale by height; anchor = nearest corner or edge)
| Element | Anchor | Rect / centre | % of screen | Driven by |
|---|---|---|---|---|
| Objective | top-left | tick 20,40-24,62; "Stage N" 26 px bold at x 36, y 51; bar 160x8 at text end + 16; target 24 px | x 0.8 %, y 3.8-6.9 % | current stage, bars toward the stage goal (fraction), the stage goal number |
| Engine ring | top-right | centre (1930,102), r 76; arc 6 px at r 69; noise dots 4 px x 24 at r 85 | (94.2 %, 10.6 %), r 7.9 % H | engine state (table below), hot time, warm-area fraction, Noise |
| Starving icon | on the ring | centre (cx - 0.78 r, cy + 0.78 r), badge R 20, pulse rings R 22-36 | | coal or ore in the chamber: low = amber, out = red |
| Freeze steps | top-right, under the ring | 1760,198-2036,276, 3 cells | x 85.9-99.4 %, y 20.6-28.8 % | frozen only: coal in the chamber /8, crank done, ship done |
| Hotbar | bottom centre | 686,886-1362,958 (unchanged, ui-hotbar-icons-m1 A) | x 33.5-66.5 %, y 92.3-99.8 % | inventory |
| Fight plate | bottom-left | 22,868-330,930; 10 cells 14x30 every 19 px from x 36; ammo 32 px + "/carried" 20 px at x 236 | x 1.1-16.1 %, y 90.4-96.9 % | health (10 cells), ammo in the clip / carried |
| Small ring (raid) | top-right | centre (1966,76), r 48 | | the same as the ring |
| Spin bar | centre | panel 764,582-1284,644; bar 774-1274 x 14 px at y 594; 6 pips of 14 px at y 620-634 | x 37.3-62.7 %, y 60.6-67.1 % | crank spin fraction, taps landed |
| Prompt | bottom centre | key cap 44x36 + verb 28 px, panel y 812-860, centred | x 50 %, y 84.6-89.6 % | the context action (C4: key + one verb) |
| Flash | centre | 52 px bold at (1024,282), 2 words, drop shadow 3 px | (50 %, 29.4 %) | "ENGINE STALLED" / "ENGINE FROZEN"; 2.5 s, then fades in 0.3 s |

## Ring states (priority: bonus > frozen > cold > normal; the starving icon sits on top of any)
| State | When | Look | Content |
|---|---|---|---|
| Normal | lit and running | arc #F2B226 on track #3C3428 | hot time (#F0C878, 40 px) + arc = hot time left / full |
| Bonus | final-push bonus phase | arc and text #DC3C2D, track #3C1E1C | bonus time left + arc |
| Cold | the engine has gone cold; the warm ring is shrinking | white #F0F6FF frost rim 3 px, ice arc #78B4EB on #243242 | "COLD" (32 px, ice) + arc = **warm area left** (R now / R before cold). It drains to zero in 5 min (warm-ring-v01) |
| Frozen | the warm ring reached zero | the whole disc is ice white #CEDEEE with frost spikes and a dark snowflake; no number | the freeze steps appear under it; the flash "ENGINE FROZEN" once; frost on the screen edges |

## Full freeze: what the player sees at a glance (3-4 things, no sentences)
1. The **white frozen ring**: the Engine is frozen.
2. The **3 steps**:
   - **coal**, with 8 pips (the coal in the chamber, 8 needed);
   - **crank**;
   - **ship**.

   The current step has an ice outline (#78B4EB), a done step gets a white tick, and a future step is grey #6E747E.
3. **Frost on the screen edges** (a 60 px blurred white edge at about 60 %). It never covers the centre.
4. The hotbar stays. The objective goes quiet (alpha 150).

The flash "ENGINE FROZEN" shows once when the freeze starts. Integrity 0 takes the same dark path (Lead call), so it uses the same look.

## What is hidden when
| Situation | Shown | Hidden |
|---|---|---|
| Walking, lit | objective, ring, hotbar | trays plate (Alt or the engine window), the carry number (auto-hide) |
| Raid | crosshair, fight plate, small ring | objective, the big ring, the key hint after the 1st raid |
| Stall / crank | flash (once), spin bar, prompt, ring (cold) | the trays plate, POWER x0.5 (a once-hint instead) |
| Frozen | frozen ring, steps, edge frost, hotbar | the spin bar until step 2; the prompt only near the crank |
| Revving screen | the rev screen build sheet v01 | the whole lean HUD, hotbar too (as in the v04 frames; the gauges do the ring's job) |

## Update rates
- **Ring time and arc:** 4 Hz.
- **Starving pulse:** 1.2 s per cycle.
- **Cold arc:** every frame.
- **Freeze steps:** on change.
- **Cells and ammo:** on change.
- **Spin bar:** every frame.

## Code or texture
**Drawn in code:**
- the arcs, ring text, objective text and bar;
- the cell tint;
- the pip and step states;
- the flash text;
- the pulses.

The font is Arial Bold for now; the PS2 pixel-font pass is office lock of-art-ps2-pixel, not applied yet.

**Textures** in `ArtSource/UI/HUD/`, flat placeholders that Art may replace at the same size:

| File | Use |
|---|---|
| `hud_ring_plate_192.png` | ring disc + noise dots (centre 96,96, r 76) |
| `hud_ring_frost_rim_192.png` | the white rim for the cold state |
| `hud_ring_frozen_192.png` | the frozen ring face |
| `hud_icon_coal_64.png`, `hud_icon_ore_64.png` | starving icon and freeze step 1 |
| `hud_icon_crank_64.png`, `hud_icon_ship_64.png` | freeze steps 2 and 3 (white; tint them) |
| `hud_alert_badge_64.png` | the starving badge (tint amber or red) |
| `hud_panel_9slice_b10.png` | every dark panel (#22252C, alpha 215) |
| `hud_keycap_9slice_b10.png` | the prompt key cap |
| `hud_cell_16x32.png` | a health cell (white; tint full #ECE4CE, empty #46484E) |
| `hud_frost_vignette_512x256.png` | the frozen screen-edge frost; stretch it to the screen |

## Checked against locks (`reports/Studio - Locked.md`)
**Kept:**
- **lead-hud-less-info:** ring colours, priority, the starving icon, the short objective, fight plate cells + ammo, the crank pips.
- **ui-hud-v1 A:** four corners, with the hotbar as low as possible.
- **ui-carry-autohide.**
- **C4:** a key + one verb.
- **#41:** no raid banner.
- **systems-cold-shrink / warm-ring-v01:** the drain to zero in 5 min; the full freeze needs 8 coal + crank + ship.
- **No casino words.**
- **Red only for danger and the bonus phase.**

**New, for the director:**
- The freeze steps panel.
- The cold arc now means "warm area left" (it was the word only).
- The frozen screen-edge frost.

These follow the locked freeze rules but are new screen parts.

**Stand-in:** frame D uses the cold walking capture, because there is no capture of a frozen world. Only the HUD is new; the world picture is not invented.
