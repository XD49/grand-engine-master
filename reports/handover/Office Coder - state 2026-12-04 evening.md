# Office Coder - state 2026-12-04 (brief 12)

Written 2026-12-04 08:45 +07, on coder1/m1-greybox. Unity is closed. Items 1-3 are done; item 4 (stretch) is not started; this note is item 5.

## Branches and shas
| Item | Branch | Sha | State |
|---|---|---|---|
| 1 trial merge of sim-split into night | office/merge-trial | b665acc3 (merge) + 51156f25 (checks) | done, no conflicts, night not pushed |
| 2 third person part 2 | coder1/third-person | 34777f4d | done |
| 3 M1 grey boxes + Wall v3 | coder1/m1-greybox (from 34777f4d) | be213e70 + this note | done |
| 4 Siphon / Glowplug rigs | none | none | not started |
| parked | coder1/turntable-a | unchanged | not touched |

Base: night/engine-draft1-unity 4e1ae53 (brief 12); sim-split bf39910f.

## Coder 2 line list (Fight.cs, option a)
- Item 2 (coder1/third-person 34777f4d), Fight.cs:
  - 160: Make sets `IsoCamera.Mode = ViewMode.Third`.
  - 179-180: the fight key toggles the gun only. Drawing in Build goes to Third.
  - 187: the raid swoop is Third plus the gun.
  - 190: mouse look in Third, but not under the REV view.
  - 657: ToEngine holsters and the view stays.
  - 660-666: new `Holster()`.
- Item 3 (coder1/m1-greybox be213e70), Fight.cs WallView:
  - 962-968: `Put("Wall")`, the Whole / Damaged / Wreck groups, Ruin hidden, WallFade on the model.
  - 970: `shownState = -1`.
  - 972-983: the fields, `DrawsOwnWreck`, and Draw picking state 0/1/2. This replaces the empty Draw.
- Item 3, outside Fight.cs: WallFade.cs:22 (from #34 wall v3). The cache now rebuilds a destroyed material. If WallFade.cs is Coder 2's file, this is their line.
- Item 4: none.

## Checks (each item, before commit)
- **Item 1:** compile clean; tests 47 + 1; bench A 162 / B 3.237 / C 331 / D 3.235; tutorial PASS; bot 20: ships 12, flameouts 0, meltdowns 0.
- **Item 2:** the same golden set, plus FIGHT PASS and THIRD PASS.
  - bot 20 runs: ships 11 and 12, flameouts 0, meltdowns 0.
  - The shipped totals sit under the old golden band; this is flagged.
  - File: `reports/playtest/office-brief12-third-person-part2-checks.txt`.
- **Item 3:** golden set the same; bot 20: ships 12 and 11, flameouts 0, meltdowns 0; GREYBOX PASS, 14 of 14 buildings draw Art's model.
  - Stress: frame time +0.04 ms at x1, no new GC, belt items still drawn instanced.
  - File: `reports/playtest/office-brief12-m1-greybox-checks.txt`.
  - Pictures: `2026-12-04_08-36_greybox_*_iso.png` and `_eye.png`.

## Half done / not done
- **Item 4 is not started.** Reason: the token cap (keep it lean) and the XD49 09:00-12:00 window (compiles and tests only). Plan for whoever takes it:
  - **Import:** office/art a717a9e9 `PH_Siphon_s0_v02.fbx` and `PH_Glowplug_s0_v02.fbx`, as Legacy animation. Use one bone per part (Root, Body, Leg_*, Tube, Stalk) and the clips Run, Attack, Hit, Death.
  - **Hook:** copy the `Gleaner.AttachKnockerA` / `PlayAnim` / `LateUpdate` pattern for the Siphon and Glowplug. Map Run to walk (speed from ground speed), Attack to the bite or wind-up, Hit to damage, Death to the corpse.
  - **Code that needs a new home:** `g.head`, the Lantern renderer, the Eyes, and Tell's glow all use the code shapes, so each needs a model part or a kept code shape.
  - **Death:** the corpse needs a short-lived holder, so the death clip can play after the Gleaner goes.
  - **Leave the Knocker untouched.** Gleaner.cs is a raider file (Coder 2's, so option a: list the lines).
- **Item 3 leftovers:**
  - Builds need `Resources/Buildings`; today the models load only through AssetDatabase in the editor.
  - The code shapes stay as colliders with their renderers off. That's 2x the renderers, but they're cheap.
  - The Wall Plinth is not hidden on the Gasket row (Q8).

## Open questions (all mailed to home)
- **Q3:** hotkeys 1-0 do nothing in Third. Should they switch to Build?
- **Q4:** there's no ghost-off key in Build now (B leaves Build). That blocks clearing ruins.
- **Q5:** the tutorial never says "B to build".
- **Q6:** building is locked until the first light. This is the existing rule; keep it?
- **Q7:** axes. Bake Axis Conversion ON (Art's doc) swaps front and back. OFF (used here, as with all other Art FBXs) keeps the fronts at +Z, but mirrors left and right against the code (Splitter Filter at +0.5 vs code -0.5). Should Art mirror X, or which lane is "left"?
- **Q8:** may WallView get a Gasket-row test to hide the Plinth?

## Unity / GPU log (UTC, 2026-12-04)
- **GE-merge-trial:** Unity 00:36:57 - 00:43:52.
- **GE-third-office:** Unity about 00:44:30 - 01:14:20.
- **GE-greybox-office:** Unity 01:14:32 - 01:44:45. Play-mode runs ended by 01:42, before 02:00 (09:00 +07). Nothing ran over 20 min (the longest was bot 20, about 4 min).
- Only one editor at a time. No ComfyUI, no Blender, no other GPU use.
