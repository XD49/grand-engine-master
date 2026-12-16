# LOOP-C — first loop, step C (Coder 2, 2026-12-17)

Branch `survival/loop-c`. All new code in `_Survival/Loop/`. FireScene touched once only: `WoodAxe.Standing.Burnt` (dd444055, own commit).

## What it does
- **Hands only.** Loop's own NightSettings copy (`Loop/Settings/LoopNight.asset`): start kit empty, 0 matches, 0 wake matches. While the kit has no axe, the dig rig takes no input and its tools are hidden. The rig stays on, because the valley's R restart and the cold body wait for it to bind.
- **Break a burnt tree by hand.** Hold the left mouse on a `Burnt` tree in reach (1.4 m, within 30° of the view). There is one strike every `swingS` 1.6 s, each costs `staminaPerStrike` 4, and `strikesToFell` is 12. The body's own swing holds the stamina refill during the strike. The tools' swingCost (9) is not used. On the 12th strike the axe's own fall brings the tree down, then it breaks by itself into pieces of up to 0.7 m (`pieceLenM`). A thin dead snag or anything bigger says "too strong for bare hands": no strike, no stamina.
- **Run over.** The same test as NightScene's CampDead: CampKw ≤ 0.05 and no hot unheld piece within 1.6 m of the camp, so embers still count as alive. It shows a grey screen with "The fire is dead. The run is over." and "R start again". R is OneRig's own restart, which lays the dying fire again. Easier-mode switch `runEndsWhenFireDies` is on by default. There is a 3 s grace period after each start.
- **Death** is Night1's own: you wake by the fire, the clock runs on, and what you carried is dropped where you fell.
- **Test scene** `Loop/Scenes/Survival_LoopC.unity` (menu Survival > Loop): Night1's rigs plus LoopRig.
  - The burnt patch: 7 trees, 9 cm butt / 4 cm top / 3.5 m, 7–26 m upwind ±80°, near-black bark.
  - The thin snags are moved out to 31/36/43/50 m.
  - The live tunables are in `Loop/Settings/LoopSettings.asset`.

## Gate (batch Play, `LoopTools.Gate`): PASSED, 0 errors
| beat | result |
|---|---|
| 1 start | dying fire 4.2 kW, kit empty, 0 matches, no tool; 7 burnt trees 12–25 m out, 26 other trees |
| refuse | a 15 cm snag: no strike, no stamina |
| 2 break | 12 strikes in 19.2 s, stamina 100 → 52; 9 pieces 0.48–0.88 m, scattered |
| 3 feed | 4 burnt pieces on the embers: 5.0 → 23.6 kW after 25 s |
| 4 fire dies | the camp burnt to ash (the gate does this; the real burn-down takes minutes): run over; R: new start, the fire laid again |
| 5 cold death | killed 20 m out: woke 2.0 m from the fire, health 100, warmth 100; the run goes on |

Stills: `01_start_dying_fire`, `02_breaking_burnt_tree`, `03_burnt_tree_broken`, `04_fire_fed`, `05_fire_dead_run_over`, `06_woke_by_fire` (notes in `stills.txt`). The grey run-over screen is drawn with OnGUI, so camera stills don't show it. See it in the editor.

## Fixes after the Lead's check (12-17)
1. **Key hints.** LoopRig writes the help line every frame, after the fire rig and One, which rewrite it on H and on R. It leaves out the "C match" key when there are no matches, the tool keys (1-4 and the dig line) and the axe and tool-bar lines when there is no axe, and adds "hold left mouse: break a burnt tree". The gate reads the text actually shown, in the short and full help, at the start and after R: none of those keys appear. One/ is not touched.
2. **Hood still.** This was the gate's own camera placement: still 04 put the camera 0.2 m behind his head. The still now looks from the side. The play camera was measured too: standing 1.3 m from the fire, facing it and with his back to it, at 12 angles round it, the nearest it came to his head was 1.94 m, with no cast hit, because loose wood is see-through to the camera. The play camera can still pull in close if he backs into something solid, such as a tree or a wall; that is the same in Night1 and lives in Core/FollowCamera.
3. **Scatter.** A felled tree now breaks into uneven lengths and each piece is turned and pushed off the line. The live numbers are `pieceLenJitter` 0.3, `scatterDeg` 30 and `scatterM` 0.25. Gate run: 9 pieces of 0.48-0.88 m, up to 57° off the line.

## Known / for the Lead
- The hands readout still shows "matches 0" when the hands are empty. It's the fire rig's count, not a key hint.
- Coder 4's real camp placer sets `standing.Burnt = true` after adding the tree to `axe.Trees`. LoopRig then gives those trees the burnt look and the hand strike. Set `burntCount 0` in LoopSettings when someone else places them.
