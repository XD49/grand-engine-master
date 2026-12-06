# Coder - Playtest A dead-end audit v01

Coder 1, Sun 6 Dec 2026. Read on the full trial merge `scratch/trial-a` 45815904:
- origin/main 797f9588;
- the HUD stack 6a04fa82, stage-end 85825aa4, crank-sounds 7d29715a, build-a-wavs 2567f7c0, bot-stairs, dead-save-audit, rev-screen-polish and build-a 0cd0f2cc;
- coder2/m1-05 12a88eeb.

Every branch merged clean. Dev keys are off, as in a Build A exe without `-dev`.

**Everything here is read only. Nothing was run** (no Unity on the home PC). "Sure" says how sure I am from reading the code: high means I traced it, medium means it depends on order or timing I could not see. Fix sizes:
- **1L**: a one-liner.
- **S**: small, under about 20 lines.
- **D**: a design call or a knob.

Paths are under `GrandEngine/Assets/_Game/Scripts/`. `Data/` means `Resources/Data/`.

No fixes are made. None of the one-liners is on a branch I own that is not already PC1-tested, so I listed them all for you to pick. The pause-screen fixes (A6, C3) are in my file `PauseScreen.cs` on coder1/build-a, and I can make them as soon as you say yes.

---

## A. Stuck: the player can't go on, or the line stops for good

| # | Where | What happens | Sure | Fix |
|---|---|---|---|---|
| A1 | `Hud.cs:122` (and the popup at `:154`) | The key prompt band shows only when `!e.Running`. With `smelt_on 1` the engine burns from the first ignite until it goes COLD. So from tutorial step 3 on, **every walking prompt is hidden**. Lost: "Hold E: mine coal", "Hold E: take iron bars", "F: step in to rev", "E: open the trays", "C: socket", "press T", the jammed-belt and lock texts, and the mining progress bar. "ENGINE LEVEL n / press G" never shows either. After the first ship, nothing ever says that F steps back in. The 12-06 move of the burn HUD to `AtLever` missed this line. **Biggest finding.** | high | 1L: `!e.AtLever` (same for `:154`) |
| A2 | `Tutorial.cs:168-171, :197`; `Data/tutorial.csv` rows 2-3 | **The tutorial line can stop forever on "Wake the engine: hold F".** A player can ignite during step 1: 8 pile items, ore included, meet `LoadNeed`, and the engine offers "Hold F: ignite". Then step 3 opens with `baseN = N(ignite) = 1`. Ignite happens only once per world (a crank start logs `jump_start`, not `ignite`), so step 3 never counts and steps 4-12 never show. | high (logic), medium (how likely) | S: step 3 done when `e.EverLit`, or count `jump_start` too |
| A3 | `Engineer.cs:201, :216, :219`; `Fight.cs` EndRaid | **Gun still out after a raid means no crank.** A raid draws the gun (`Fight.On`), and EndRaid never puts it away. The crank (`:201`) and the step-in (`:216`) both need `!Fight.On`. F at the cold lever does nothing, but still flashes "COLD: TAP F TO CRANK IT". FreezeSteps and the crank bar are hidden in Fight. H (put the gun away) is never named. A raid during the freeze can end in a full freeze with no visible way out. | high (checked by me) | S: holster on EndRaid, or allow the crank in Fight; and flash "H: put the gun away" |
| A4 | `EngineSmelter.cs:290`; `CmdEngine.cs:38` | **A frozen crank with `ZeroNeed > 0` is refused with no message.** The smelt line and the hint still say crank. IgniteBlock is skipped because `cranked` is set. | high | S: flash the need ("load 8 coal first") |
| A5 | `Tutorial.cs:213-214` | Hand mining opens only on the first ship or a flame-out (or when a mining step is up). A player who stalls over and over before their first ship logs `smelt_cold` but may never open hand mining, so they can't get coal. One reader saw this as a possible hard lock, the other said a mining step opens it. **Worth a PC1 bot check.** | medium | 1L: also open on `smelt_cold` |
| A6 | `Fight.cs:275-278` (Coder 2) + `PauseScreen.cs:30` (mine) | **The Quit button can't be clicked.** In third person (the default) the cursor is locked and hidden. `look` does not check `PauseScreen.On`, so Fight locks it again every frame. Mouse-look still turns the camera while paused. The only way out is Tab/T (a window frees the cursor) or alt-tab. | high (checked by me) | 1L in Fight.cs: `&& !PauseScreen.On` in `look`; plus 2 lines in PauseScreen to free the cursor |
| A7 | `Data/tutorial.csv` row 8; `Progress.cs:292`; `Data/knobs.csv:156,161` | **Step 8 "Place a drill on coal" can't usually be done yet.** The drill unlocks at `unlock_mine_n 20`, but step 6 asks for only 15 coal. A drill costs 3 gears + 3 bars = 9 iron bars, while the pile holds 6 iron ore (`start_ore_pile 6`, 1 bar per ore). No line says "mine iron" or "Tab to craft". The player sees "Locked: mine 20 ore by hand (15/20)", then "missing parts". | high | D: `unlock_mine_n` 15, the pile 9 or more, or a "Mine iron ore" step |
| A8 | `Data/knobs.csv:157 vs :163` | The inserter unlocks after `unlock_belt_n 20` belts are placed, but the player is given `start_belts 14`. Step 10 needs 6 more crafted belts (9 iron) or re-placing belts, and no line says so. | high | 1L: `unlock_belt_n 14` (D if you want it) |
| A9 | `Tutorial.cs:216` (`unlock_carry_n 30`) | Belts (step 9) need 30 hand-fed items. The chamber holds 12 coal. By step 9 a player has fed about 20-25. The line never says "hand-feed ore", only the lock text does. | medium | D |
| A10 | `CmdItems.cs:166-169`; `Engineer.cs:244`; `Data/hints.csv` `sockets` | About 40% of tutorial runs find a charge (1 in 40 per hand strike). The flash says "C at the engine". `CanSocket` needs the engine `Idle`, and the lit smelter is never Idle until COLD, so **C does nothing, with no message**. | high | S: allow while lit, or say "when it is cold" |
| A11 | `Engineer.cs:357` | A coal vein with a drill on it can't be hand-mined, even with the drill frozen. Coal for a restart can run short. | medium | S |
| A12 | `Engineer.cs:22` | The respawn after a down (PodPos, Half+4.5) is outside the ember zone, so the cold hurts at once on the walk back. | medium | 1L or D |

## B. Wrong, stale or missing lines

| # | Where | What happens | Sure | Fix |
|---|---|---|---|---|
| B1 | `HudV1.cs:163` | `else if (Tutorial.Active)` wins for the whole game. The tutorial never turns off, and after step 12 its line is "". **A tutorial player never sees "Stage N", the bar or the quota.** The only other stage readout is the Alt trays plate, and nothing teaches Alt. | high (checked by me) | 1L: fall through when `Line` and `Shown13` are both "" |
| B2 | `HudV1.cs:153`; `HudTutLines.cs:54`; `Hud.cs:113` | At the lever, `Objective()` shows only `BurnHint` (`oneHint`), not the tutorial line. Steps 3-5 ("Shift gears n/3", "Ship the burn") are done seated and can't be seen there. In the REV view (`RevScreen.On`), BurnUI and the hint pill are hidden too, so **there are no key hints at all**: how to ship and how to step out are never shown. The "band" hint (Hold Q, press E) fires on step 4 while seated and times out unseen. | high | S: a key line in RevScreen, or `BurnHint` also shows `HintNow` / `Line` |
| B3 | `TutorialCold.cs:55-58` | C1 "Crank the Engine awake" ends only on `ring_ship`. After "IT CAUGHT", the line keeps saying crank until the player revs and ships. C4 "Bring coal to the fire" stays up after the 8 coal are in. | high | S: end C1 on `jump_start`; give C4 a second line |
| B4 | `Engineer.cs:219` | IgniteBlock gives the wrong reason in several states (with the gun out, with ZeroNeed, see A3/A4). | high | S (with A3) |
| B5 | `HudV1.cs:162`; `EngineSmelter.cs:190`; `Shift.cs:73` | The dark-engine line says "hand-feed it parts, then ship to mend it". The smelter says "crank it at the lever to relight it", and the crank catch sets integrity 10, so the two contradict. `Shift.cs:73` still says "No jump start yet". | high | 1L each |
| B6 | `Data/tutorial.csv` row 7 | "Feed it again before it cools" counts a `ship`, not feeding. If it already went COLD, the player has to crank first, and the line doesn't say so. | high | 1L text |
| B7 | `Engineer.cs:396` | `Tech.AnyAffordable()` is true from spawn (column-0 techs cost 0), so the opening prompt can be "Build a lab… press T" while the Lab is tutorial-locked until step 11. | medium | 1L: hide while the Lab is locked |
| B8 | `Progress.cs:172/185`; `HudWindows.cs:101` | Clicking a tech with no lab flashes a green "RESEARCHING: X" and step 12 completes, but nothing moves. The amber "BUILD A LAB" shows only for queued techs. | high | 1L |
| B9 | `Engineer.cs:380` | "Hold F" leaves out that you have to be at the lever. | high | 1L text |
| B10 | `Data/hints.csv:6` | "Mix two ores for a combo", but combos are off (`GameState.Combos = false`). | high | 1L |
| B11 | `Data/hints.csv:8` | "Dash to the side: [Space]". Space dashes only with the gun out (`Engineer.cs:180`). | medium | 1L wording or trigger |
| B12 | `Data/hints.csv:13` | "Fit it to the engine at the lever." It names no key (C), and C is in the hidden prompt (A1). | medium | 1L |
| B13 | `HudV1.cs:56` | ColdPrompt says "at the Pulpit". Every other player text says "the lever". | medium | 1L |
| B14 | Stale smelter texts: `Data/hints.csv` `meltdown` ("…or feed less coal"); `Engineer.cs:380-381` ("bars x the multiplier", "ignite and ship to smelt it"); `HudBuilding.cs:161-163` ("yield x0.3 per ore", "Ignite again now") | Old burn-model wording. The engine window lines may not be reachable in the lean windows. | medium | 1L each |
| B15 | `HudWindows.cs:186-187`; `Hud.cs:253` | Stoking rack: "becomes cards in your hand". Combo arm: "Q fires it", but it fires with right-click, and Q is the gas. Shows only if a Rack or Arm is in stock. | high (text), low (seen) | 1L each |
| B16 | `HudV1.cs:431`; `HudBurn.cs:377`; `Data/hints.csv:4` | The rev keys are named three different ways: "Q + E: charge", "Hold Q to rev, press E", "Hold Q, press E when the needle is in the green". | high | 1L |
| B17 | `Shift.cs:67` vs `HudV1.cs:263` | The stage-end flash says "STAGE {index+2}", and the Alt plate says "STAGE {index+1}". | high | 1L |
| B18 | `Tutorial.cs:299` vs `EngineCore.cs:653` | Step 2's `fill` needs 8 coal, but ignite needs coal + ore ≥ 8, so the line can lag. It clears itself on ignite. | high, low impact | 1L |
| B19 | `Tutorial.cs:168` | Steps 8-11 count from the moment they open. A drill, belt or combo made earlier has to be done again, and nothing says so. | high, low impact | S |
| B20 | `Power.cs:159-174` | After a jump start, the ring stays at 0 until a ship, so the turrets stay off. Nothing says why. | medium | D or 1L catch text |

## C. Input lost or doing the wrong thing

| # | Where | What happens | Sure | Fix |
|---|---|---|---|---|
| C1 | `PauseScreen.cs:23` (mine) | **Pause stops only the time scale.** While paused, the gameplay scripts still read keys and the mouse. F at the engine seats you. Tab/T/G open windows behind the dim layer. H, B, Y, Z/X, 1-0 still work. L/Space/V queue commands that run on resume. Build-view clicks open windows and queue placements. One shot or swing gets through. HUD buttons under the dim layer still take clicks. Then one Esc both resumes and steps out (or closes the window). | high | S: `In.Down` returns false while paused (except Esc), plus early returns in the mouse paths |
| C2 | `PauseScreen.cs:30` (mine) | Sound is not paused: loops and voices keep playing over PAUSED. Unscaled hint timers keep running, so the fight-controls hint can run out while paused. | medium | 1L: `AudioListener.pause = on` |
| C3 | `PauseScreen.cs:18`; `HudV1.cs:59`; `HudWindows.cs:74` | The hotbar is hidden during a fight and at the lever. With an item in hand (1-0), the first Esc only empties the hand, and nothing is seen to happen. | medium | S |
| C4 | `HudWindows.cs:74` vs `Engineer.cs:198` | Seated with an item in hand, one Esc may step out **and** empty the hand. It depends on script order. | medium | S |
| C5 | `Hud.cs:63-66` | Old burn model only (`smelt_on 0`): Esc on the Report box both closes it and pauses. This doesn't happen in Build A. | high (logic), low (seen) | 1L |
| C6 | `Fight.cs:298` (Coder 2) | **J is a test key and is not gated by `BuildStamp.Dev`.** Each press turns 1 iron bar into a clip without a word, which can eat the scarce tutorial iron (see A7). J is also never shown in the hints or HudFight. The first down drops 50% of the clips (the comment at `Fight.cs:848-863` is stale). | high (checked by me) | 1L: gate on `BuildStamp.Dev`, or teach it |
| C7 | `Fight.cs:335` | A stuck raider keeps the raid live (the age-out is 150 s). | low | S |
| C8 | `Data/` / `Engineer.cs` | Space is both dash and report-close. | low | D |

## D. Keys a first-timer needs that are never on screen

The pause screen shows only "Esc: back to the game" and Quit. The comment at `HudWindows.cs:479` says the help line moved "to the Esc / help page", but that page doesn't exist. Never on screen in Build A:
- V (vent);
- Y (burn camera);
- Z/X (camera turn);
- R (reload, which also starts on its own);
- L (lamp: `HudWinLean.cs:177-188`);
- H (draw or put away the gun);
- J (clip);
- B (build view).

B is the worst gap: the game starts in third person, where Builder returns early (`Builder.cs:60`). So step 8's "drill [5] here" and "Click the chest" do nothing until the player finds B. B appears only in the fight hint (`HudV1.cs:84`), which also leaves out Space and R.

- **D1:** a key list on the pause screen (my file) would cover most of this. **S**, layout is a UI call.
- **D2:** add "B: build view" to step 8 or its prompt. **1L**.

## E. Needs a dev key?

**No.** Every Build A path I read can be played with dev keys off:
- F1, F2, F6, F10/F11 and F12 check `BuildStamp.Dev`; F7/F8/F9 are gated in `In.Down`.
- The lamp relights without dev keys.
- Coal veins can always be mined for a restart (veins freeze only behind sealed faces).
- The crank from zero needs 8 coal, and the chamber holds 12.

The one ungated test key that should be gated is **J** (C6). F4 (FightGym) is ungated, but it exists only in test maps.

## F. Checked and fine

- **Esc order:** a window, then the lever, then the hand, then pause, each using one Esc, because `busy` comes from the last frame's LateUpdate. The REV view stays busy for 0.25 s after a ship.
- **Resume:** it restores the time scale. The sim takes no steps at dt 0, and there's no double toggle.
- **Raids:** they end and age out at 150 s.
- **Stages:** 1-3 form a ladder (`tech:automation`, then `sides:2`, then `sides:3`). `CheckStageEnd` fires on bar score (2,000 / 6,000 / 18,000), and play goes on with no modal.
- **Player text:** key names in it match `In.cs`. No casino words. Raider names are Siphon, Kindler, Knocker and Swarf.
- **Dead check:** `Shift.Modal` is never true (`Shift.over` is never set), so its term in PauseScreen.Busy and the "ENGINE GOES DARK" panel at `Hud.cs:180` are dead. This is a note only.
- **`-dev` only:** a restart, or an F9 note while paused, can leave PAUSED up with time running (`Shift.cs:88`, `Bootstrap.cs:25`, `MarkUp.cs:81`). This doesn't happen in a player build.

## My pick order, if you want one

1. A1, then B1 and B2 (the prompt band, the stage line, the lever hint): three one-liners or near, and they unblock the whole tutorial.
2. A2 (the tutorial lock), then A3 and A4 (crank refused with the gun out or at zero need).
3. A6 + C1 + C2 (pause: the cursor, input, sound): 2 lines in Fight.cs, the rest in my PauseScreen.cs.
4. A7 / A8 knobs (drill and inserter unlocks): a GM/Systems call.
5. C6 (gate J), D2 (teach B).
6. The rest of B as one text pass.
