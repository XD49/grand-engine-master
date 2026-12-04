# UI Designer: HUD v1 build spec (for the Coder)

UI Designer, 2026-12-02. The director locked card **ui-hud-v1 = A (four corners)** with one change: **"please make the hot bar as close to the bottom as possible."** This is the build spec for that final A.

Picture: `reports/board/img/UI Designer - HUD v1 final A build mode.png` (build mode, hotbar on the bottom edge, Art's fixes in, the bottom stack measured on the right).
Background: `reports/UI Designer - UI audit and HUD v1.md` (the audit, the burn and fight layouts, the text hierarchy, the moments list).

## 0. Ground rules
- **Pixel values** are at 1080p. Multiply each one by `s = Screen.height / 1080`, as `Hud.cs` already does.
  - `y` values are from the top of the screen.
  - `B-n` means `H - n*s`, measured from the bottom edge.
- **Words** are the GM's (Lexicon 21a6283): ratio, rhythm ("RHYTHM BROKEN"), bars (not score; "loads" is retired, see 10B), and "H  To arms".
  - No casino words.
  - No wave text, except in the F12 debug block.
- **Colours** come from the Style Guide:

  | Name | Hex |
  |---|---|
  | brass (the HUD accent; the name stays in code) | **#F2B226** (was #D8A24A; director 2026-12-02, card of-ui-hud-accent (b)) |
  | bronze (copied Ancient marks only) | #6E5236 |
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
- the Noise number and "faces open" (was "sides open", see 10B)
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
  2. **Near the cap:** count ≥ 80% of the cap. The value turns the accent `#F2B226`. At the cap it reads **FULL** in white-heat.
  3. **Power:** `Power.Level < 1` or `Power.Blackout` (the Power row is unchanged).
  4. **At a tray or basin** with the E prompt showing.
  5. **TAB is open.**
  6. **Tutorial steps 1-3:** always shown.
  7. **Settings:** "Always show carry" is on (default off).
- **When none is true:** fade to 0 over 0.3 s. When one becomes true: fade in over 0.1 s.
- **One timer and two thresholds in one place.** Show-time 3 s and the near-cap fraction 0.8 go in `knobs.csv` so Systems can tune them.
- **5:4 lift (section 4) still applies** when the plate is shown.


Questions → the UI Designer (via the Lead).

## 9. Amendment 2026-12-02 (late): fixes for the newer locks
Checked against `Studio - Locked.md` rows rev-gauge-hud, rev-playtest-1, sys-trays-out A, sys-plates-out P2, sys-bar-landing, and against Coder 1's 8a41521 (no card hand, shelf piles). Sections 1, 2, 3 and 8 are amended as follows. Where this section and an older line disagree, this section wins.

### 9A. Burn mode = the RevGauge (rev-gauge-hud)
- **The on-screen burn instrument is `RevGauge.cs`**, the copy of the Mechanic Lab's gauge, placed near the player. This replaces the "burn instrument rises at the bottom centre" in section 3 and the 560 px burn dial in `UI Designer - Pulpit instruments.md`. The Pulpit spec's dial face now applies to the **lever box only**, and its needle is **heat**.
- **The Lab look wins on this one widget.** Its dark panel (#1C2026) and Lab colours break Art's "nothing near black" rule, but the director asked for "same as the Mechanic Lab". Keep them. Don't restyle it to the HUD palette unless the director asks.
- **Shift lights:** the Lab's 10 lights on screen. The 1-3-4-2 firing row stays on the lever box lamps (art-leverbox-v01). The chained-shift spec's "shift log = 1-3-4-2 dot row" moves to the lever box. The other chained-shift rules still apply on screen (feedback ≤ 0.45 s, the newest shift wins, nothing covers the needle).
- **The Q-held mini dial in fights (Pulpit spec, proposal 5) is not locked.** Don't build it.

### 9B. Hotbar during a burn (no card hand, no movement during a rev)
- The card hand is gone. **Nothing replaces it at the bottom centre.**
- **The hotbar hides only while the rev locks the player** (from F until the payout ends; the same span as `RevGauge.Shown`). The code now hides it on `e.Running`. If the player is free while the engine still burns, the hotbar comes back and 1-6 pick slots as usual. If `Running` already equals the rev lock, there is nothing to change.
- **The prompt band** stays hidden during the rev lock, and comes back with the hotbar.
- The burn hint "Hold E: feed what you carry" uses the prompt band (key cap "Hold E", text "Feed what you carry").

### 9C. Tray plate rows (trays A + the P2 shelf)
The stale text in section 2 ("2 intake + 3 output, Y2") is replaced by this:
- **fuel:** the fuel half of all twin intake trays, summed, against their caps summed.
- **ore:** the ore half of all twin intake trays, summed, against their caps summed.
- **bars:** the number on the P2 shelf (`e.output.Count`), **with no bar and no cap.** The shelf never fills and never blocks (plan 5), so there is no FULL state for bars. Show the plain count in bone. It pulses white-heat once (0.3 s) when bars land.
- **The FULL stamp decal leaves the output side.** It is no longer needed for bars. Keep it only for an intake tray that is full, if the Coder has that state; otherwise drop it. The frost ring under a low fuel tray is unchanged.
- **Stage goal** row: unchanged.

### 9D. Prompts at the shelf
- Use the band's key cap and a short line: **"Hold E  Take iron bars · 6 here"** (or copper bars / bars). Today's string ("Hold E: take iron bars (6 here, 40 on the shelf)") is too long for the band. The shelf total is shown on the tray plate already.
- The "bar tray is full" hint is gone (8a41521 already dropped it).

### 9E. Section 8 updates
- **8A Alt labels:** shelf zones show the count with no cap ("iron bars 6"), as the code does now. They are never "full".
- **8B Carry:** rule 4 also covers **the P2 shelf while the Hold E prompt shows** (carry is what fills up as you take bars).

### 9F. Hotbar items
- **Locked (director, card ui-hotbar-icons-m1, 2026-12-02): the Rack and the Combo arm are OUT of the hotbar and the build menu in M1.** Slots are A, flat steel, as in section 1. The icons are 64 px PNGs in `tools/ui-mockups/export/hotbar-m1-64px/` (`ICON_hotbar_<Kind>_v01.png`, transparent; the HUD draws the slot). Show them at 44 px in the 68 px slot. The Rack only fed the burn card hand (gone), and the Combo arm is parked (`Combos = false`). That leaves 11 kinds for 10 slots. Icons: `UI Designer - Hotbar icon set v1.md` and the card picture `reports/board/img/UI Designer - Hotbar icons M1 card.png`.

## 10. Amendment 2026-12-02 (night): World Book items
### 10A. The "can't build here" ghost (director, card of-ui-wb-hud-items = "wait", note: "Ghost dim and grey with hatch is better.")
- **Locked:** past the frost line (= the build line, heat rule 12-02) a building ghost is **dim steel grey with hatching**: fill steel_hi `#8E9199` at about 33% alpha, 45° hatch stripes 6 px on / 8 px off, a dashed outline in steel_lo `#4C4F57`, 4 px. **Never red** (red is danger only), and not cold blue (the director chose grey).
- **Walls on the Gasket footing** are always buildable (Locked 12-02), so a wall ghost on the footing keeps the normal buildable look even past the frost line.
- Picture: `reports/board/img/UI Designer - WB HUD items card.png`, column 1, option B (that picture draws the outline darker; use the values above).
- **PROPOSED (Office Lead OK as a proposal, 2026-12-02; not locked):** section 1 (the bottom-stack table, build line row) says `b.Status` errors such as "blocked" show **in danger red** for 1.5 s. A frost block isn't danger. Proposal: a frost block shows only the grey ghost, and the label reads "Too cold to build" in bone `#E6DDC8`. Other errors keep today's rule until a card decides.
- **The Glowplug hints and the marker flare are NOT in M1.** Hints wait for the first playtest; the flare is dropped (the director: attack tells live on the creature and in sound, see `reports/UI Designer - How Helldivers warns you of an attack.md`).

### 10B. Words (GM names card, decided "both", 2026-12-02)
- **face** = one of the engine's four building faces; **side** = only a direction ("East side open.", "the east seal"); **arm** = lore only, never on screen; the Gasket's 25 m openings are **gates**; "port" means only the Inspection Port.
- The F12 debug line "sides open" (section 2) becomes "faces open".
- Section 0 used to say "loads (not cards)": **"loads" is retired** (ore cards are gone). The objective reads "Wake the next stage" (GM confirmed, ch 11 G3).

### 10C. Two hands in colour (DECIDED 2026-12-02: card of-ui-hud-accent, (b))
- **The HUD accent is the Master's yellow #F2B226.** It covers the objective tick, the tray bars, the heat arc, the seal bar, the hotbar selection, the Power Stroke charges and the carry "near cap" value. One colour, one job: #F2B226 means "yours", and the HUD is the Master's tool.
- **The Coder makes one change:** `HudV1.cs:11` `CBrass = Hex(0xD8A24A)` → `Hex(0xF2B226)`. Every use of `CBrass` follows, and no other code changes.
  - **Flag (PROPOSED):** `HudFight.cs:87–88` also draws the **fleeing Siphon's** marker in `CBrass`. With (b) that would put the Master's yellow on an enemy. Proposal: the fleeing thief marker uses white-heat #FFD98A (still not danger red). That needs a `CHeat` (#FFD98A) there in place of `CBrass`. Office Lead OK 2026-12-03: it follows the (b) rule, the Master's yellow never goes on an enemy. Still PROPOSED until the director sees it; the Home Lead gets this line with `HudV1.cs:11`.
- **The Ancients' hand is stone and iron, then dark bronze** (Art ch7 §3: #6E5236 / #5A4230, worn #86673F). Brass #B08A48 / #D8A24A appears only in the world (lever grips, the Lectern, rubbed edges) and never on the HUD.
- **Copied Ancient instruments** use dark bronze #6E5236 (the gauge's 16-tick ring, codex marks, the engine square on the big map).
- World-book ch 9 §1, §2 and §6 say the same.

### 10D. Hour 3: the second pry bar (DECIDED 2026-12-02: card of-ui-hour3-seal, (a))
- **The line:** "A second pry bar. The north seal will give." It goes in the hint slot (1c), once, and never shows in a fight or a rev.
- **The big map (M)** marks each seal as open, can open or shut. The seal glows in the world. **The compass stays Blow-by only.** Nothing new is added to the HUD.
- **At the seal:** the prompt reads "Hold E  Pry open the north seal". The win line is "North side open."
- **Still open (Systems):** show the line when the bar can be used, not when it is earned (see the R2 hold). If it shows when earned, the prompt reads "The seal won't give yet." with no timer.

## 11. Amendment 2026-12-03: tutorial words (GM, Systems flag S1)
Source: GM `reports/explore/GM - Tutorial step 7 reword.md` (office/gm). UI owns the on-screen text and where it shows. The two lines below are PROPOSED until the director's card answers them.

### 11A. Step 7: the new objective line
- **Old:** "Feed it again before it cools". With heat carry-over, it tells a new player to hurry into an instant re-ignite, which starts near the red.
- **New:** **"Feed it again. Keep the needle out of the red."**
  - It is the objective line (piece 1, L1).
  - There's no count, no "!" and no number.
  - "Needle" and "red" are the Lectern's Locked dial words.

### 11B. The cold line (shown once per save)
- **Text:** **"Keep it fed. A cold engine runs your machines at half speed."** (the A1 rule: half-speed factory when cold).
- **Where:** the tutorial hint slot (piece 1c), under the objective. Timing: 1.5 s + 0.3 s per word, at least 3 s, which comes to about 5 s. It appears nowhere else: not in the prompt band, not as a flash, and not in the middle of the screen.
- **When:** the first time the engine enters **Cooling** (Systems' 20 s warning state).
  - Key it to the engine state, not to the time-left strip, because the strip is still PROPOSED (heat carry-over note).
  - If the player reaches the end of drill step 11 without the engine ever cooling, show it then, at step 11's hint, so every player sees it once.
  - After that, set a save flag and never show it again.
- **Not during a raid or a rev:** if `Fight.On` or `RevGauge.Shown` is true when it triggers, wait until both are false.
- **Words:** the engine "goes cold"; it is never "the Stall" (the cracked, mythic word).

### 11C. Gap (not fixed): step 2 says "basins"
- Tutorial step 2 reads "Fill the fuel and ore basins", but the Locked on-screen word is **"tray"** (ch3 card 1, "On screen: tray"). "The Intake Basins" is still on a names card waiting for the director.
- **For the Coder:** don't change step 2 yet. When that names card is answered, step 2 uses the decided word, for example "Fill the fuel and ore trays" if it stays "tray".
- Section 8B item 4 ("At a tray or basin") has the same gap, and gets the same fix.

## 12. Amendment 2026-12-03: D1 filler lines (Systems card of-sys-d1-fillers, PROPOSED)
These are PROPOSED: build them only once the director has answered that card. GM checked the words on 2026-12-03. Full note: `reports/explore/UI - D1 filler words.md`.
- **All three lines use the hint slot (piece 1c) once each.** They follow the §11B rules: they wait while `Fight.On` or `RevGauge.Shown` is true, they also go into the codex log, and they set a save flag so they never repeat.
- **Snatch:** "Siphons took bars. Their trail leads into the smoke." Show it when the raid ends, and only if at least 1 bar was dropped on the trail.
- **Cold Snap:** "The cold bites. Keep it fed." Show it at the start of the Snap. If a raid is on, show it after the raid, but only while the Snap is still running.
- **Spilled Hauler:** "A spill, out in the frost. Gears and copper." Show it when the hauler spawns. The world label stays "Spill".

## 13. Amendment 2026-12-03: D1 Cast plate look and its rivets
- **The UI art direction is D1 Cast plate. The director's final answer was given on of-ui-codex-mix.** Clean, solid plates with light edge wear. The lettering voice stays H2 (ch9).
- **Rivets: steel, DECIDED (director, D1 rivets card, R1).** This applies to the HUD plates (objective, trays, carry/power, prompt band), the gauge ring and the Log frame.
  - **Size:** 5 × 5 px on the 960 × 540 grid (10 × 10 at 1080p).
  - **Pixels:** a 1 px ink ring #15171A, a 3 × 3 head #8E9199, the top-left pixel lit #B4B7BE, and the bottom-right three pixels in shade #4C4F57.
  - **Placement:** one rivet in each plate corner, inset 3 px. The gauge ring gets four, at 12/3/6/9 o'clock.
  - **Never brass.** World brass is the Ancients'.
  - **Never #F2B226.** The HUD yellow stays on bars and selection.
  - Picture: `reports/board/img/UI Designer - D1 rivet colour check v01.png`.
- **D1 clean-up: DECIDED (director, D1 clean-up card, 2026-12-03).** Picture: `reports/board/img/UI Designer - D1 clean-up v01.png`.
  - **Dark bronze** for the Log edge inlays and divider, the Build corner caps, the Build inner border and the Build divider: shade #5A4230, base #6E5236, wear #8E7352. This is the only bronze on the HUD.
  - **No brass rub** anywhere on the HUD. The gauge cap stays as it is.
  - **Field labels** (WANTS/TELL/BREAKS/COMES, COST/SIZE/HEAT): bone dim #B0A896.
  - **Log top-right corner:** frame iron, no red. Red is for danger only.
  - **#F2B226 stays** on the bars, the gauge's heat arc, the selected tab, tile and list frame, the objective pip, and icon accents. Nowhere else.
