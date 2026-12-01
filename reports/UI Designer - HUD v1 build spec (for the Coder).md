# UI Designer: HUD v1 build spec (for the Coder)

UI Designer, 2026-12-02. The director locked card **ui-hud-v1 = A (four corners)** with one change: **"please make the hot bar as close to the bottom as possible."** This is the build spec for that final A.

Picture: `reports/board/img/UI Designer - HUD v1 final A build mode.png` (build mode, hotbar on the bottom edge, Art's fixes in, the bottom stack measured on the right).
Background: `reports/UI Designer - UI audit and HUD v1.md` (the audit, the burn and fight layouts, the text hierarchy, the moments list).

## 0. Ground rules
- **Pixel values** are at 1080p. Multiply each one by `s = Screen.height / 1080`, as `Hud.cs` already does.
  - `y` values are from the top of the screen.
  - `B-n` means `H - n*s`, measured from the bottom edge.
- **Words** are the GM's (Lexicon 21a6283): ratio, rhythm ("RHYTHM BROKEN"), loads (not cards), bars (not score), and "H  To arms".
  - No casino words.
  - No wave text, except in the F12 debug block.
- **Colours** come from the Style Guide:

  | Name | Hex |
  |---|---|
  | brass | #D8A24A |
  | bone | #E6DDC8 |
  | haze | #3A3F46 |
  | steel_lo | #4C4F57 |
  | steel_hi | #8E9199 |
  | white-heat | #FFD98A |
  | cold | #9CC8F0 |
  | danger | #E8553C |

  Art's fixes apply:
  - Nothing near black: no fills darker than haze.
  - Red is used for danger only.
- **Fonts:** keep today's font. Art's pick (Barlow Condensed and Big Shoulders Display) is not downloaded yet; swapping it in later is a separate job.
- **One prompt at a time.** Each slot shows one message; a new message replaces the old one and never stacks under it.

## 1. The bottom stack (the director's change)

| Piece | Top `y` | Bottom `y` | Height | From the bottom edge |
|---|---|---|---|---|
| **Hotbar slots** | 1004 | **1072** | 68 | **8 px margin** (`B-8`) |
| Selected slot (lifts 6 px) | 998 | 1066 | 68 | 14 |
| Unlock glow (4 px halo) | 994 | 1076 | — | 4 |
| Item name (18 px, L3) | 970 | 992 | 22 | 88 |
| *(clear gap)* | 958 | 970 | 12 | — |
| **Prompt band** (26 px text with a key cap, L2b) | **918** | **958** | 40 | 122 |
| *(clear gap above the prompt)* | 898 | 918 | 20 | — |

- **The hotbar margin is 8 px at 1080p** (`H - 76*s` for the slot tops).
  - 8 px is as close to the edge as is safe. It leaves room for the selected slot's lift and the 4 px unlock glow, and it keeps a border visible on TVs that crop the edge.
  - Do not go below 6 px.
- **The prompt band is fixed at `y` 918–958 in every mode.**
  - This includes build, fight and hand mining.
  - "H  To arms", "E  Pour 18 ore into the tray", "Hold E  Pry open the east seal" and the ruin hover all use this one band.
  - The band never moves when the hotbar hides, so the player's eye never has to hunt for it.
- **Clearance check: passes.**
  - Prompt bottom 958 vs item name top 970: 12 px clear.
  - Item name bottom 992 vs the selected slot's lift top 998: 6 px clear.
  - The glow at 994 is a soft halo and can touch the name line.
- **Fight mode** hides the hotbar, as today.
  - The prompt band stays at 918–958.
  - The health plate (bottom left) and the Power Stroke bars (bottom right) sit at `y` 960–1048, outside the band's x range (see section 4).
- **Burn mode** hides the hotbar and the prompt band. The burn instrument owns the bottom centre, as in the v1 burn picture.

### Hotbar geometry
- Ten slots, each 68 × 68, with 8 px gaps: 752 px wide.
  - Centred: `x` 584–1336 at 1920.
  - The code today uses 72 px slots with 6 px gaps inside a panel. Drop the panel.
- **No panel behind the hotbar.** Each slot is its own plate:
  - Fill: steel_lo #4C4F57 at 90% (Art fix 1; not #2D2F35).
  - Border: 2 px steel_hi at 40%.
  - Corner radius: 6.
- **Selected slot:** 3 px brass border, lifted 6 px.
- **Locked slot:** haze #3A3F46 at 80%, with only the key number. Tooltip: "Locked: research …".
- **Empty stock:** the icon at 40%. The count shows "0".
- **Key number:** 13 px, top left, in steel_hi.
- **Count:** 18 px bold, bottom right, in bone.
- **Unlock glow:** keep today's `Tutorial.Glow` pulse; colour white-heat.
- **Remove the help line** under the quickbar ("Quickbar: 1-0 picks. TAB inventory..."). It moves to the Esc / help page.
- **Item name:** shows the item's name (from `GameState.BNames`) for 1.5 s after a pick, then fades over 0.3 s.

### Moves forced by the new stack (today's code → v1)

| Today | Where it is | v1 |
|---|---|---|
| `en.Hint` at `H-110*s` (`Hud.cs:149`) | under the hotbar's new top | **the prompt band** at 918–958, with a key cap: the first word if it is a key (E, H, Hold E) becomes the cap |
| Mine progress bar at `H-124*s` (`Hud.cs:148`) | inside the hotbar | **a 3 px brass underline under the prompt text** (`y` 956), the width of the prompt text, filling left to right |
| Ship-hold bar at `H-80*s` (`Hud.cs:150`) | on the hotbar | the same underline under "Hold E  Ship", but ember #FF7A26 |
| Controls line at `H-70*s` (`Hud.cs:151–156`) | on the hotbar | **removed** from the HUD. Keys show in the prompt band when needed and on the Esc / help page. Fight keys show for the first 2 fights only, as a hint |
| Build line `BUILD: … facing N` at `H-282*s` (`Hud.cs:146`) | mid-bottom | **at the cursor** (the ghost label): "8 belts   R rotate", 18 px. `b.Status` errors such as "blocked" replace the label in danger red for 1.5 s |
| Ruin hover at `H-282*s` (`Hud.cs:145`) | mid-bottom | **the prompt band** |
| Quickbar panel at `H-250*s` (`HudWindows.cs:281`) | 830 | slots at `y` 1004 (`H-76*s`) |
| Craft queue (`HudWindows.cs:261`) | — | **bottom right**, right edge at `x` 1896, bottom at 1072. Up to 4 small icons (44 px) with a progress ring each. Only while something is crafting |

## 2. Build mode, the four corners

| # | Piece | Anchor and box (1080p) | Level and size | Reads | Shows when |
|---|---|---|---|---|---|
| 1 | **Objective line** | top left, `x` 40, `y` 36; width up to 760 | L1 30 px semibold, bone; brass tick mark; the count in white-heat | `Tutorial.Line` (and its count) | always, while there is an objective |
| 1b | Research line | under the objective, `x` 70, `y` 82 | L3 18 px: "Researching **Inserters**", a 120 × 8 bar in top_blue, then "62%" | `Tech.Active`, `Tech.ActiveProgress` | only while research runs |
| 1c | Hint (tutorial) | under 1 / 1b, `x` 70, `y` 112, width 640 | L4 18 px, at most 2 lines | the tutorial hint | timing rule: 1.5 s + 0.3 s per word, at least 3 s. Today's 0.24H centre hint moves here |
| 2 | **Engine gauge** | top right: the circle's centre at (`W-132`, 116), radius 90 | L2 40 px time ("0:42") + L3 16 px "until cold" | `e.Count` / burn time (as today's top-right panel) | always |
| 2b | Noise ring | the gauge's outer dashed ring, 5 px | no number | `Fight.Attention` | always (faint); glows at full (Blow-by far beat) |
| 3 | **Trays + stage goal** plate | left of the gauge: `x` W-580 … W-242, `y` 38, width 338 | rows: L3 18 px name, a 150 × 12 bar, a 20 px bold value | fuel `GameState.Hopper` (or the fuel tray), ore `e.ForgeIn` / `GameState.Capacity`, bars `e.output.Count` / `Tune.TrayCap`, stage `sh.shipped` / `sh.quota` | always |
| 4 | **Prompt band + hotbar** | bottom centre (section 1) | L2b 26 px + key cap; slots 68 | `en.Hint`, `Quick.Slot`, `GameState.Stock`, `Tutorial.Glow` | prompt: while you stand at something; hotbar: build mode, not `e.Running`, not `Fight.On` |
| 5 | **Carry + Power** plate | bottom left: `x` 24, bottom at 1072 (`B-8`), width 300 | L3 15 px caps label + 22 px bold value | `en.carry.Count` / its cap; `Power.Level`, `Power.Blackout` | Carry auto-hides (section 8B); the Power row only when `Power.Level < 1` or `Power.Blackout` (then the bar and number turn danger red with "BLACKOUT") |
| 6 | Craft queue | bottom right (section 1) | icons | the craft queue | only while crafting |

### Tray rows and the symmetric layout
The layout now has 2 intake trays and 3 output trays (Y2). The plate keeps **three rows**:
- **fuel:** both intake fuel plates summed.
- **ore:** the intake ore.
- **bars:** all 3 output trays summed, against 3 × `Tune.TrayCap`.

Row behaviour:
- **Bars row when any one output tray is full:** brass border and a "FULL" value in white-heat. The world shows Art's FULL stamp decal on *that* tray (`ArtSource/UI/Decals/DECAL_full_stamp_v01.png`, 2 × 1 m, fade in 0.3 s; Art fix 5).
- **Fuel row below 25%:** cold-blue bar. The world shows Art's frost ring decal under the fuel tray (`DECAL_frost_ring_v01.png`, 3 × 3 m, which grows as the fuel drops and melts back when fuel arrives).
- **No FULL tag and no blue ellipse on the HUD layer.** Those are world decals now.

### Fills (Art fix 1)
- **Plates:** haze #3A3F46 at 85–90%, a 2 px steel_hi border at 33%, corner radius 6.
- **The dial's inner disc:** haze #3A3F46 at 90% (not #2E3238 or #2D2F35).
- **Empty bar tracks:** steel_lo #4C4F57.
- **Hotbar slots:** steel_lo, as in section 1.

### What leaves the screen
Behind **F12**, as one `Hud.Debug` bool that the existing labels check (cheapest first: no layout work):
- the integrity number
- the omen line
- field m
- the factory value/min, yield and variety
- the milestones table
- the floor strip (Surge odds, Swell, spills)
- the layout test tag
- the Noise number and "sides open"
- the XP strip

The F12 block:
- Position and size: top left, 14 px mono, green #9FE8A0 on black at 66%.
- Default: off.
- While it is on, it sits **under** the objective line, starting at `y` 150.

## 3. Mode switches (unchanged from v1)
- **Build → fight (H):**
  1. The hotbar slides down 76 px and fades (0.25 s).
  2. The tray rows fold into the gauge.
  3. The objective dims to 55%.
  4. Health (bottom left) and the Power Stroke bars (bottom right) slide up in their place.
- **Fight → build:** the reverse.
- **Build → burn (F):**
  1. The hotbar sinks (0.35 s, with the camera glide).
  2. The prompt band hides.
  3. The burn instrument rises.
- Nothing pops in without a fade.

## 4. Fight mode, the bottom (checked against the prompt band)

| Piece | Box (1080p) | Notes |
|---|---|---|
| Health segments + dash pips | bottom left, `x` 24 … 324, `y` 960 … 1048 | as in the v1 fight picture |
| **Power Stroke charges** | bottom right, `x` 1616 … 1896, `y` 990 … 1048 | **short rounded bars, not diamonds** (Art fix 2). Lit bars are brass; empty bars are steel_lo; the one charging fills left to right. **No ammo counter in M1** (Systems) |
| Prompt band | `x` centred, at most 900 wide (510 … 1410), `y` 918 … 958 | "H  To arms" (Blow-by near beat), "Hold E  Pry open the east seal" |
| Crosshair | centre | — |
| Enemy markers | over raiders / at the screen edge | **spiked**: a 4-point star in danger red (Art fix 2), not diamonds |

- The prompt band never overlaps the corner pieces: 510 > 324 and 1410 < 1616.
- **4:3 check (1440 × 1080):** the band's half-width is 450, so it spans 270–1170. Cap the band at `W - 2*340*s` wide so it stays clear of the health plate (it ends at 324) on narrow screens.
- **5:4 check (1280 × 1024), build mode:** the hotbar (half 376·s) would touch the carry plate. When `W/2 - 376*s < 340*s`, lift the carry plate's bottom to `y` 990 (above the slot row).

## 5. Work list #41: the "wave 1/3" breach text

Locked rule (sys-first-raid, raid addendum A): **no wave text on screen.** The breach shows "wave" in four places. Fix them as follows. The GM owns the final words; these follow the Lexicon so far.

| Where | Today | v1 |
|---|---|---|
| `HudFight.cs:41` (banner, the countdown before the breach) | `BREACH in 20s   the east side` | **No top banner.** The objective line (L1, top left, full strength in fight mode while breaching) reads **"Get to the east seal"**, and a thin brass bar under it drains over the 20 s. No number |
| `HudFight.cs:42` (banner, during the breach) | `BREACH   wave 1/3   12 left   stay up!` | The objective line reads **"Hold the east seal"**, with **one seal bar** under it (300 × 10, brass): fill = breach raiders killed / `Fight.BreachTotal`. **No notches, no "1/3", no "left" count.** The raiders' spiked markers show where they are |
| `Fight.cs:473` (flash at the start) | `BREACH in 20s: the east side. Get in place!` | **no flash** (the objective line above carries it) |
| `Fight.cs:490` (flash, group 1) | `THE SEAL CRACKS   hold the line: 3 waves` | L0 moment **"SEAL CRACKS"** (2 words, 0.9 s), keeping today's Kick 0.45 and boom. No subline |
| `Fight.cs:491` (flash, groups 2 and 3) | `BREACH WAVE 2/3` | **no word.** A small Kick (0.15) and the seal bar's jump say it |
| `Engineer.cs:307` (the prompt at a sealed side) | `Hold E: BREACH the east side   (3 waves; if you go down, it fails)` | prompt band: **"Hold E  Pry open the east seal"**. The "if you go down, it fails" warning becomes a one-time L4 hint under the objective, the first time only |
| `HudFight.cs:23` (the fight strip) | `BREACH at the east: wave 1/3, 12 left` | → **F12 debug only.** Debug may say "wave"; code and telemetry keep "wave" too, as Fight.cs:164 says |

The win (`WinBreach`) stays as it is in M1. "A side opens" is not an M1 moment (Systems): the breach comes after M1, so #41 is a text fix only for now.

## 6. Moments that touch the HUD in M1 (from Systems)
- **Add:**
  - **Hand twin:** M size; "TWIN" over the vein.
  - **Hand surge:** a 5-ore burst, M-L; "SURGE!" as an L0 word.
  - **"Quiet again":** M size; an L2 line at the objective slot for 3 s, "Quiet again. Lost: …" (raid addendum A).
  - **Building destroyed:** loss S; a grey crack and a ruin outline in the world, no word.
- **Drop for M1:** Deep Surge and "a side opens".
- **Blow-by beats** (knobs `front_tell_far_s` 30, `front_tell_far_s_t2` 20, `front_tell_near_s` 10):

  | Beat | HUD |
  |---|---|
  | Far | the Noise ring glows; thin haze on that screen edge |
  | Near | thicker haze; "H  To arms" in the prompt band |
  | Here | spiked red markers |

  No text other than the prompt.

## 7. Order of work (cheapest first)
1. The `Hud.Debug` F12 flag (cuts most of the clutter at once).
2. #41 text changes (strings only, plus the seal bar).
3. The bottom stack: move the hotbar to `B-8`, add the prompt band, remove the controls line and help line, add the progress underline.
4. The four corners: objective + research, the engine gauge + tray plate, carry/power.
5. Fills and markers (Art fixes 1, 2 and 4); hook up the world decals (fix 5) with Art.

## 8. Amendment 2026-12-02: two director-locked additions
The director said yes to both on the board (cards ui-alt-labels A and ui-carry-autohide A). Pictures: `reports/board/img/UI Designer - Proposal Alt labels.png` and `... - Proposal Carry auto-hide.png`. Build them after section 7, steps 1-4.

### 8A. Hold Alt: world labels (ui-alt-labels A)
- **Input:** a **hold**, not a toggle. Labels show while Alt is down and fade out over 0.15 s on release. A "toggle" option in settings is allowed later; the default is hold.
- **What gets a label:** every tray, basin, drill buffer and machine on screen.
  - It shows the item name and `count / cap`, e.g. "ore 14 / 24".
  - An inserter shows its route instead, e.g. "ore → tray".
  - Use the counts the buildings already have; no new data.
- **Look:**
  - 20 px at 1080p (× `s`), name in bone at 67%, value bold.
  - Haze plate `#3A3F46` at 90%, 2 px border in the value colour at 60%, radius 4.
  - A 2 px stem, 16 px long, down to the building. Anchor 1.2 m above the building's top, centred.
- **Value colours:** as the tray rows. Full = white-heat `#FFD98A`. Starving or no fuel = cold `#9CC8F0`. Otherwise bone.
- **Building state icon:** if a state icon is showing (hotbar icon set v1, section 3), it rides at the front of the label at 24 px.
- **Rules:**
  - Only buildings on screen.
  - Off in fight mode: Alt does nothing there.
  - A label never covers the player or the prompt band (918-958). If it would, hide that label.
  - Overlapping labels: keep the nearest one to the camera and drop the farther one.
- **Prompt band:** while Alt is held and nothing else uses the band, show `[Alt]  held: what is inside everything` for the first 3 times only (tutorial hint), then never.

### 8B. Carry auto-hide (ui-carry-autohide A)
This replaces "Carry always" in section 2, corner 5. The plate keeps its size and position; only its visibility changes.
- **Hidden by default.** The plate shows (alpha 1) while any of these is true:
  1. **Change:** for 3 s after `en.carry.Count` changes, with the change after the value in white-heat 18 px ("+6", "−4"). Each new change restarts the 3 s and replaces the number.
  2. **Near the cap:** count ≥ 80% of the cap. The value turns amber `#D8A24A`. At the cap it reads **FULL** in white-heat.
  3. **Power:** `Power.Level < 1` or `Power.Blackout` (the Power row is unchanged).
  4. **At a tray or basin** with the E prompt showing.
  5. **TAB is open.**
  6. **Tutorial steps 1-3:** always shown.
  7. **Settings:** "Always show carry" is on (default off).
- **When none is true:** fade to 0 over 0.3 s. When one becomes true: fade in over 0.1 s.
- **One timer and two thresholds in one place.** Show-time 3 s and the near-cap fraction 0.8 go in `knobs.csv` so Systems can tune them.
- **5:4 lift (section 4) still applies** when the plate is shown.


Questions → the UI Designer (via the Lead).
