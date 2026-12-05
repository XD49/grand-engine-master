# UI Designer: Information audit v01 (6 Dec)
**Director:** "Please check on each screen. What are the most important information since currently i felt it is too much text and information in normal playing UI."

**Order:** this audit comes first. The painted look (v04) waits until a LEAN layout is approved. There was no Codex and no painting, apart from the two revving gauge options he asked for.

**How it was made:**
- Every NOW picture is a **real game capture** from `reports/playtest/` (4 Dec build, 1920x888 editor game view).
- The LEAN picture uses the same capture: the old HUD is painted out with a smooth fill, the scene is greyed, and plain grey boxes show what stays. The style is the same on every screen.
- No camera was drawn or moved.

**Scripts:** `tools/ui-mockups/audit_v01.py` (screen sheets) and `tools/ui-mockups/rev_real_v01.py` (the revving gauges). The full list of every string per state is in `UI - Information audit v01 - code inventory.md`.

**Tiers:**
- **A:** must read at a glance in this state (at most 3).
- **B:** glance sometimes; small and quiet.
- **C:** only on demand: hover, hold Alt, or open a window.
- **D:** remove or merge.

## 1. Results per screen
Words are counted on the capture; the number in brackets also counts the parts the code adds in that state but the capture doesn't show.

| Screen (sheet) | The one thing to see | Elements now → LEAN | Words now → LEAN | A items |
|---|---|---|---|---|
| 1 Walking (`- 1 walking.png`) | Is the engine still hot, and for how long? | 4 (11) → 5 | 33 (93) → 33 | engine ring, hotbar, prompt (only near something) |
| 2 Building, iso (`- 2 building.png`) | Can I place it here? | 7 (9) → 5 | 108 (112) → 33 | cursor label/ghost, held-item line (C4), hotbar |
| 3 Revving (`- 3 revving grey-box.png`, `- revving sheet.png`) | Where is the needle against the green window, and is the heat near the red? | 11 (13) → 4 | 91 (109) → 24, then 13 once the key line hides | rev gauge, heat |
| 4 After a ship (`- 4 after a ship.png`) | It shipped: how many bars? | 6 → 4 | 106 → 19 | one 1.5 s stamp "SHIPPED 3 bars" |
| 5 Fight (`- 5 fight.png`) | Am I about to die, and how many rounds are left? | 4 (8) → 5 | 14 (39) → 7 | crosshair, health + ammo, threat edge arrow |
| 6 Tutorial step 1 (`- 6 tutorial.png`) | What do I press now? | 7 (8) → 4 | 40 (51) → 23 | goal line, prompt, the world count over the spill |

**Where the "too much text" is:**
1. **The Black Box report** (about 70 words, modal, "Press any key") pops over play after every ship, even in the build view. It is the largest single block. LEAN: it never blocks play. It becomes a C page ("last ship") in the engine window, and play shows a 1.5 s stamp "SHIPPED 3 bars".
2. **The burn panel at the lever** (about 60 words in 8 boxes): RATIO, FORGES IF SHIPPED, PERFECT STREAK, COAL LEFT, two help sentences and a heat caption. LEAN: two dials and two drums.
3. **The centre SmeltLine while walking** (about 14 words in the middle of the screen, always on once lit). LEAN: the hot time becomes the arc on the engine ring; the rest goes to C.
4. **Flash banners** (about 50 kinds, many with 8-15 words). LEAN: only danger flashes stay, at 4 words or fewer.
5. **The trays plate** (FUEL/ORE/BARS/STAGE, 4 bars and 8 numbers, top right in every state). LEAN: C (hold Alt, or the engine window). Its stage bar merges into the objective line.

**Bug found while auditing (to Coder 1, through the Lead):** since smelter v02 (12-05) the engine counts as "running" all the time once lit. As a result, while you **walk**:
- the hotbar, prompt band, carry plate, craft queue and objective line are hidden;
- the rev gauge shows away from the lever.

Code refs: EngineCore.cs:40, HudV1.cs:43/111, RevGauge.cs:35. Nothing from 12-05 or later was captured, so this is read from code only.

## 2. Gauges: every one there is, and when it matters
| Gauge | Where now | When it matters | LEAN |
|---|---|---|---|
| **Rev** (tach, green window, 10 shift lights, gear) | screen, near the player (RevGauge) | at the lever, every shift | **the hero** (A), only while seated at the lever |
| **Heat** | HUD half-dial in the burn panel + the lever box needle (world) | at the lever; near the red it is the danger | A at the lever: own dial or a sub-dial (see §3). The lever box needle stays heat (lock) |
| Strain / stress | data only (`EngineSmelter.Stress`), not drawn | (Systems: the face knock) | not drawn now. If Systems wants it, it goes inside the heat reading, not as a third dial |
| Hold / hot time (the "bonus" timer) | SmeltLine "BONUS 40% 2:10" | walking + lever: how long the engine stays hot | B: the arc on the engine ring + the HOT drum at the lever |
| Turnover / quota | objective "smelt 2,000 bars" + trays STAGE bar | now and then | B: the objective line with a thin bar |
| Rate | SmeltLine "~12 bars/min" | rarely | C |
| Shift steps / ratio | firing dots + RATIO box + gear number | at the lever | the gear drum + the shift lights on the rev gauge |
| Ship hold | a bar under the key line | while holding F | A while held: a ring round the rev gauge's hub |
| Coal / fuel | trays FUEL, COAL LEFT box, lever fuel glass | before it runs dry | a coal arc inside the heat dial (lever); trays → C |
| Ore / bars | trays ORE, BARS | at the engine | C; "bars if shipped" = BARS drum at the lever |
| Cold timer | engine ring "m:ss until cold" | always | **A while walking** (the one thing) |
| Noise | dots round the engine ring | always, quietly | B, unchanged |
| Crank spin | 4 px bar in the SmeltLine | at a stall | stall band with one pip per beat (push v02); needs a capture |
| Health + ammo | bottom-left plate | fight | A, merged on one plate |
| Power Stroke | pips (bottom right) + centre gauge while holding Q | fight | pips B; the gauge only while Q is held |
| Research, craft progress | top-left line; craft queue | while running | B |

## 3. The lever screen: two dials or one (the director's question)
Sheet: `UI - Information audit v01 - revving sheet.png`, with A and B side by side and 1:1 crops. Frames: `- revving A two dials.png`, `- revving B combined.png`, `- revving clear zones.png` (what may not be covered).

**This uses the real REV view** (locked: square to the section cut, 12 mm, Master at the right edge). The pistons and crank fill the left two thirds; the Master stands at the right edge.

**Placement (both options):** the rev gauge sits **above-right of the Master, on the dark sky**. Its centre is at (1650, 318) on the 1920x888 capture, with a 168 px glass and about 400 px of housing plus lights. It covers:
- no piston, no crank and not the Master;
- not the flywheel, which the NOW panel half covers.

It is still "near the player", as the lock says. It is the biggest, brightest thing on the screen, and the engine's diagonal leads the eye to it.

The painted D1 material (v04 kit) is used: steel housing, steel rivets (R1), glass. The lock's Lab reading is kept: 270 deg, green shift window with a perfect core, red over-rev band (danger), 10 shift lights (green x6, yellow, blue), and the gear number.

**A: two dials, one job each (my pick).** A small heat dial (about 190 px) sits up-left of the rev gauge, also on the sky.
- Pros:
  - Each dial answers one question.
  - Heat reads like the lever box needle (same half-dial, red from 80), so the player learns one heat picture.
  - It needs no new design language.
  - Two dials are what the director said is fine.
- Cons:
  - Two things to glance at; the eyes jump about 300 px.
- Cost: **small.** One extra painted piece; the Coder places two GL gauges (the heat dial already exists in HudBurn).

**B: one combined gauge.** Heat is a sub-dial inside the rev gauge's open bottom quarter (watch-style), and the gear drum moves above the pivot.
- Pros:
  - One object, the most "iconic".
  - Eyes never leave it.
  - Heat sits right where the needle sweeps, so you see both together.
- Cons:
  - The heat sub-dial is small (about 110 px), so "near the red" reads less well.
  - Reading rev and heat on one face takes learning.
  - The rev gauge's lower quarter is no longer free.
- Cost: **medium-large.** It is a new instrument nobody has designed, as the director said. It needs:
  - a Lab/Gym round to tune its reading (the lab-gym-game workflow);
  - a combined GL draw in RevGauge.cs;
  - a check that heat danger still reads in the corner of your eye.

**Text at the lever after LEAN:**
- the rev gauge numbers (0-20 by 4) and the gear;
- the drums: BARS (bars if shipped now) and HOT (hot time left);
- the key line "Lever: Q hold Rev, E Shift, F hold Ship, V Vent", which hides after the first 15 minutes (the C4 rule).

**Gone from the lever:**
- RATIO, FORGES IF SHIPPED, PERFECT STREAK, COAL LEFT;
- both help sentences and the heat caption;
- the trays plate and the LIT ring;
- "SHIP NOW: BONUS".

## 4. Captures I don't have (no picture drawn; please get them from the Coder)
1. **Stall / hand crank** (SmeltLine cold mode, crank prompt). Nothing captured.
2. **A real raid** (not the Fight Gym): health, ammo, Power Stroke, edge arrows, break-in flash. The fight sheet uses the 4 Dec gun-out capture; the Fight Gym captures are debug panels.
3. **On the wall:** there is no code for it, so there is nothing to capture yet.
4. **TAB inventory + crafting, the tech tree (T), and a building window** (the engine window above all, which is where the Black Box page would move to).
5. **Map:** no code yet.
6. **A fresh capture from today's build** (after smelter v02, 12-05) of walking with the engine lit, and of the REV view. I need these to confirm the bug in §1 and the current lever HUD.
7. **A HUD-off capture of the REV view** (F12 or a debug toggle), so the painted gauges sit on a clean picture instead of my paint-out. The smears at the old panel spots are my fill, not the game.

## 5. Checked against locks (`reports/Studio - Locked.md`)
**Kept:**
- **gm-rev-camera-v1 R1 / v2 and f-cam-any-view:** the camera is not moved or drawn; the real REV capture is the base.
- **rev-gauge-hud:** the gauge stays on screen, near the player, Lab-style: 270 deg, green window, shift lights, gear, needle redrawn every frame. There is no picture-in-picture and nothing on the lever box. The lever box needle stays heat.
- **ui-hud-v1 A (four corners, hotbar as low as possible):** the corners are kept (objective top left, engine ring top right, carry bottom left, craft queue bottom right), and the hotbar is at the bottom edge.
- **ui-hotbar-icons-m1 A:** the hotbar is unchanged.
- **ui-carry-autohide:** kept.
- **C4** (held-item line 3 s / first 15 min / Alt; MAKE in TAB; iso palette): kept and used in the build LEAN.
- **of-ui-wb-hud-items:** no attack flare is added. **#41:** no raid banner.
- **integrity-0 one line:** unchanged.
- **Red is for danger only:** only over-rev, the heat red zone and errors that are danger use red. Build errors move to bone + hatch (the 10A ghost lock).
- **Accent #F2B226:** kept.

**Changes the locks don't cover, flagged for a yes:**
1. **The trays plate leaves the always-on HUD** (HUD v1 spec content, top right) and goes to C: Alt or the engine window. Its STAGE bar merges into the objective line.
2. **The rev gauge position and size:** RevGauge.cs puts it at about (0.5 W, 0.6 H) with R = 0.115 H. LEAN puts it above-right of the Master at about R = 0.19 H. The lock text ("near the player") still holds, but it is a visible change.
3. **The rev gauge look** goes from the Lab dark theme to painted D1. This waits on the v04 look card, now on hold.
4. **The Black Box modal goes** from play to a page in the engine window.
5. **Word swaps:**
   - "BONUS" → "HOT";
   - "PERFECT STREAK" removed;
   - "score", "pays double" and "odds" removed.

   The names need the GM and Systems, since some are design terms.
6. **"Show the rev gauge only while seated":** the code shows it whenever the engine runs. This fits the lock's intent ("Shows while the engine burns") but changes the trigger.

**Withdrawn:** v03/v04 "at the lever" frames and the rev-on-the-box idea. They used a camera that does not exist, and they break rev-gauge-hud. The files stay as history; nothing should be built from them.
