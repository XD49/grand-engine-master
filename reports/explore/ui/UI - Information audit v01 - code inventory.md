# Information audit v01: what the current code draws, per state (6 Dec)
This is the source list behind `UI - Information audit v01.md`. It was read from `GrandEngine/Assets/_Game/Scripts` (Hud*.cs, Tutorial.cs, RevGauge.cs, Engineer.cs and others) on main, 6 Dec. The whole HUD is IMGUI (OnGUI); there is no uGUI or TextMeshPro. `{x}` marks a value filled in at run time.

## Important: the walking HUD is hidden once the engine runs
`EngineCore.Running` is `Burning || Spooling` (EngineCore.cs:40). The continuous smelter is on by default (`smelt_on=1`), so after the first light the engine counts as running even while you walk away. The code then hides these while you walk:
- the prompt band (Hud.cs:116)
- the hotbar (HudV1.cs:43)
- the carry plate (HudV1.cs:226)
- the craft queue (HudWindows.cs:284)
- the objective line, which the burn hint replaces (HudV1.cs:111)

On top of that, RevGauge shows whenever the engine runs, not only at the lever (RevGauge.cs:35). **This is very likely a bug since smelter v02 (12-05), not a design choice. It should go to Coder 1.**

## 1. Walking (third person)
**Always on:**
- **Objective line**, top left, with a brass tick. It dims to 55% in fight. Its text is one of:
  - "Get to the {side} seal" (+ bar)
  - "Hold the {side} seal" (+ bar)
  - "The engine is dark: hand-feed it parts, then ship to mend it"
  - the tutorial line
  - "Wake engine stage {n}: smelt {quota} bars"
- **Research line:** "Researching {name}" + bar + "{p}%".
- **Hint line:** the tutorial hint or a one-off hint.
- **Engine ring**, top right: "LIT" / "{m}:{ss}" / "COLD", with the sub word "burning" / "until cold" / "coal {n}". A ring of 24 Noise dots sits round it.
- **Trays plate**, top right: "FUEL {n}/{cap}", "ORE {n}/{hopper}", "BARS {n}", "STAGE {n} {shipped}". A floating "+{N}" rises beside it.
- **SmeltLine**, centre of the screen (y 0.62 H, 840 px wide), on whenever the smelter has ever been lit:
  - one of "BONUS {p}% {m:ss}", "BASE {p}% {m:ss}", "COLD: crank it   tap F at the lever ({n} taps)";
  - then "~{n} bars/min   {n} ore in the trays   coal {n}", or "NOTHING TO SMELT   feed ore into the trays", or "NO COAL   smelting paused", or "NO REVS {n}s".

**When the engine is not running:**
- **Prompt band**, bottom centre. Its text comes from Engineer.Hint, about 40 strings, for example:
  - "Hold E: gather the spill ({n} {ore})"
  - "Hold E: load coal (fuel) and ore (smelts into bars x the multiplier when you ship)   Hold F: ignite"
  - "Belts can't feed machines or the engine: put an inserter ({key}) between.   Hold E: take ore"
- **Hotbar:** 10 slots of 68 px. The tooltip reads "{name}: {n} in stock  (craft more: TAB)\nRight-click clears the slot."
- **Carry/power plate** (auto-hides): "CARRY {n}" / "FULL", "POWER x{lvl}" / "BLACKOUT {n}s".
- **Craft queue:** "CRAFTING  +{n}".
- **Centre pop:**
  - "{BAR} x{m}!" / "ENGINE LEVEL {n}"
  - "{n} smelted this run: each now scores {N}   next x{m*2} at {n}"
  - "+1 engine point: press G to spend it"

**Flash banners** (centre, about 2.6 s), about 30 kinds. Examples:
- "THE ENGINE WENT COLD   machines at half speed: ignite it to wake the factory"
- "BATCH DONE   ignite within {n}s to keep the engine hot"
- "SURGE!   {where}   (hold E to gather it)"
- "DEEP SURGE!!!"
- "RESEARCHED: {N}"
- "MILESTONE   {BAR} x{m}"

**World and hover:**
- hover tooltips;
- state icons over buildings;
- Alt labels (iso only);
- spill counts over spills.

**Modals:**
- **Engine dark:** "THE ENGINE GOES DARK", about 40 words, and the button "Wake it again (ENTER)".
- **Black Box** after a burn: "BLACK BOX - SHIPPED / MELTDOWN / REDLINE SHIP", the graph labels "red zone starts" and "the real limit this run", and about 70 words of maths. It ends with "Press any key to continue".

## 2. Building (iso)
- **Cursor label:** "{stock} {name}   R rotate".
- **Errors** (red, 1.5 s): 12 kinds, for example:
  - "Tile is taken"
  - "Too far: walk closer"
  - "Drills go on an ore vein"
  - "Only low parts around the bar shelf: belts, inserters, splitters, chests, walls"
- **Cold errors** (blue + frost icon): "Too cold. Light the engine first" / "Too cold here. Build in the heat".
- **Selected hotbar slot:** raised 6 px with a brass border.
- **Alt labels:** iso only.
- There is no build-mode panel; the rest is as in walking.

## 3. Revving (seated at the lever)
- **RevGauge** (Lab tach, R = 0.115 H, beside the player towards the centre, glides):
  - a 270 deg arc;
  - a red band from 0.95 to 1, a green window with a perfect core, and the accent needle;
  - rpm numbers;
  - the gear number with "x100 rpm . gear" under it;
  - 10 shift LEDs: green x6, then yellow, blue in the window, white/blue blink on perfect, all red when over.
- **BurnUI panel**, top centre:
  - "RATIO x{m}"
  - "FORGES IF SHIPPED NOW {n} bars / {n} ore +{v} score"
  - "PERFECT STREAK {n} / {TIER} +{p}% bars / {n} in a row: fire"
  - "COAL LEFT {n} / dry in {n}s"
  - firing dots 1-4, then a grade tag "SHORT/CLEAN/PERFECT/OVER-REV/RHYTHM BROKEN"
  - the heat half-dial, captioned "HEAT: nothing melts below the red" or "IN THE RED: pays x2. How far can it go?"
  - "SHIFT: hold Q, press E when the needle is in the green"
  - the key line "HOLD Q rev, E shift    HOLD F ship    V vent"
  - a tier pop "HEATING UP / ON FIRE / BLAZING / WHITE HEAT"
- **SmeltLine row 2:** "SHIP NOW: no bonus   rev past half charge (Q + E)" / "SHIP NOW: BONUS {p}% for {m:ss}   hold F".
- **Flashes**, for example:
  - "IN THE RED: PAYS DOUBLE. HOW FAR WILL IT GO?"
  - "SECOND WIND   the streak holds"
  - "SHIPPED   BONUS {p}% for {m:ss}   then base {p}%"
  - "BONUS SPENT ..."
  - "MELTDOWN   the hot load is lost   the engine cracks -{n}%   no revs for {n}s"
- **The lever box in the world (LeverStand.cs):** a HEAT needle, 7 shift lamps, 4 firing lamps, a fuel glass, and ratio and bars drums. None of it can be seen from the REV view.

## 4. Stall / hand crank
- The SmeltLine cold mode: "COLD: crank it   tap F at the lever ({n} taps)", with a blue spin bar.
- The engine ring shows "COLD".
- The prompt is "Tap F: crank the engine (tap with the chuff for more spin)".
- Flashes:
  - "THE ENGINE STALLED ..."
  - "THE ENGINE WENT COLD   smelting stopped (fuel and ore kept): crank it at the lever"
  - "SPUTTER   keep cranking"
  - "IT CAUGHT   the engine runs: base smelting"
- There is no crank gauge of its own.

## 5. Fight
- The crosshair and the hit marker.
- **Health plate:** "HEALTH {hp}", 10 cells, "carry {n}". The ammo reads "{ammo} / {carried}  +{clips}", or "RELOADING", or "WRENCH (J: clip)". When down it shows "DOWN   the pod is on its way".
- **Power Stroke:**
  - a plate with pips;
  - a centre gauge while you hold Q: "POWER STROKE   press E in the window (let go of Q to cancel)".
- Edge arrows "SEAL" / "BREAK-IN"; Gleaner stars.
- One-time hints:
  - "WASD move   SHIFT run   LEFT fire   RIGHT aim   H holster   B build view"
  - "If you go down while the seal is open, it fails."
- About 15 flashes, for example:
  - "BREAK-IN at the {side} wall"
  - "Quiet again."
  - "GUSHER!   a {Knocker}'s full tank"
  - "POWER STROKE: PERFECT   {dmg} damage, {r} m ({n} left)"
- The raid banner was removed (#41).

## 6. On the wall
No code and no capture.

## 7. Windows
- **TAB inventory + crafting:**
  - header "INVENTORY  {n} carried  embers {n}";
  - tabs Parts / Logistics / Production;
  - long tooltips, and footers with about 25 words each.
- **Tech tree (T):** the header "TECH TREE  paid from labs, then what you carry  speed x{n}  embers {n}  researched {n}/{m}  now: {x} {p}%" and a footer of about 45 words.
- **Engine tree (G):** "RUN TREE / RELICS ({n} cores)".
- **Recipe book.**
- **Building windows:** chest, engine, drill, inserter and lab. The drill window shows the odds line: "Every strike can surge.  Twin: {1 in N}  SURGE ...: {1 in N} ... (odds per strike ...)".
- There is no separate MAKE screen; the MAKE locks (C4 v04) are not built yet.

## 8. Map
No code.

## 9. Tutorial
- **Goal line** (top left), 12 steps from tutorial.csv, for example "Gather the spilled coal and ore ({n}/{goal})" and "Shift gears ({n}/{goal})".
- **12 hints** from hints.csv, for example:
  - "Hold Q, press E when the needle is in the green"
  - "Strike in time for a twin"
  - "Mix two ores for a combo"
  - "Too hot: shift sooner, or feed less coal."

## Debug only (not counted)
- F12 block and strips (XP, Floor, Fight).
- F1 test maps, F2 tuning, F4 Fight Gym panel + fps meter, F9 MarkUp.

## Casino-sounding words that reach the player
| Word | Where it appears |
|---|---|
| score | "+{v} score", "each now scores" |
| streak | "PERFECT STREAK", "FIRE STREAK", "SECOND WIND the streak holds", "Best perfect streak" |
| bonus | "BONUS {p}%", "SHIP NOW: BONUS", "BONUS SPENT", "THE RUNNING BONUS IS LONGER", "combo bonus" |
| odds | the drill window, "1 in N" |
| multiplier | "x the multiplier when you ship" |
| combo | "COMBOS", "Mix two ores for a combo", "FIRE THE COMBO ARM" |
| pays | "pays x2", "PAYS DOUBLE. HOW FAR WILL IT GO?", "more pay" |
| other loud | "GUSHER!", "SURGE!", "DEEP SURGE!!!", "RESONANCE x{m}", "the limit hid at" |

Not found: jackpot, spin, bet, lucky.
