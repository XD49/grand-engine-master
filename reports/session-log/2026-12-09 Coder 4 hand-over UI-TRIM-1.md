# Coder 4 hand-over: UI-TRIM-1 (lean HUD), Wed 9 Dec ~15:40

The job is the Lead's message "UI-TRIM-1": 16 items, all behind one new knob `ring1_hud_lean` (ships 0).
- Branch `coder4/ui-trim-1` off the trunk 45c6a7b0. Bring `GrandEngine/Assets/_Game/Editor/UiTrimHost.cs` (+ .meta) from `coder4/ui-trim-0` d5297866.
- No Unity (batch or editor) until the Lead says the director's play has ended. After that: compile, suite, re-take the same 10 stills with the knob on.
- Nothing is started yet.

## Where things are drawn (full list with file:line)

`reports/playtest/2026-12-09_ui_trim/README.md` on coder4/ui-trim-0. The key files:

- **Sack.cs:**
  - :133 SACK text
  - :141 health bar, :153 warmth bar, :162 countdown
- **HudWindows.cs:**
  - :524 hotbar row 1, :565 row 2, :638 held line
  - :336 pack + MAKE
  - :372-426 tabs, search, checkbox, tiles; :148 tooltip
- **HudV1.cs:**
  - :238 prompt band (text set in Hud.cs:118-127)
  - :147 objective/hint
- **Prompt strings:**
  - Ring1Gather.cs:95 (gather)
  - Ring1Hold.cs:80 (repair/relight)
  - Ring1Save.cs:57 ("Not while they are out there", sleep)
  - the chest "Store what this chest accepts" (grep it)
- **Other:**
  - Ring1SleepFade.cs:43-47 sleep lines
  - HudFight.cs:145-162 health/ammo plate (the `r1` skip is not working: the stills show the cells and "DOWN")
  - Hud.cs:131 build-view key line
  - HudSurges.cs:19 spill counts
  - HudAlt.cs:117 state icons

## Rules

- **Knobs:** knobs.csv keeps LF in git, has no duplicate keys, and 0 CR in the blob. The working file is CRLF: edit it with python bytes, never `sed -i`.
- **Commits:**
  - Never commit TimeManager.asset or UniversalRenderPipelineGlobalSettings.asset.
  - Push with `git push origin <branch>`.
  - Commit messages end with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- **Tests:** add a "ring1_hud_lean ships 0" test and tests for the prompt strings.

## How the stills were taken (re-take recipe)

Setup:
1. Set tonight's knobs in the knobs.csv working copy: `scratchpad/knobset.py 0`, then add `ring1_hud_lean 1`.
2. Start `Unity.exe -batchmode -projectPath <wt>/GrandEngine -executeMethod GrandEngine.UiTrimHost.Run -logFile x.log` in the background. Wait for the "UITRIM playing" log line.
3. State: `unity command script eval --project-path <wt>/GrandEngine --code '<C#>'`. Capture: `unity command capture game_view --project-path ... --width 1920 --height 1080 --source screen --output-path <png>`. The first screen capture can come out black (the game view had not rendered yet), so take it again.
4. The host moves the save to Logs/; the real save is never touched. To stop it: `touch GrandEngine/Logs/uitrim_done`, then restore knobs.csv with `git checkout`.

Per shot:
- **01:** teleport to ~29 m out (disable the CharacterController, set the position, re-enable it). Set `Weather.T = Weather.DayS*0.5f`.
- **02:** `Storm.Force(0.5f)`, then `Players.Get(0).warm = 14`.
- **04:** teleport 1.4 m from the nearest Snag (`Gather.Spots`, kind Snag). Then `In.FakeHeld.Add(K.Interact)` and capture after 1.5 s.
- **03:** `en.Add(OreType.Wood)` x4 and Scrap x3. Set `Hud.InvOpen = true`. Set `craftTab` to 0 by reflection on Hud.
- **06:** teleport to `Ring1.WakePos + (1.5, 0, -2.5)`. `In.FakePress(K.Build)`, then remove it.
- **05:** start the raid with `Ring1Visits.PlayT = 5000` plus `site.t = 99999`. Later raiders leave at once if no building is standing, so:
  1. give a Campfire and set it down with `Cmds.Apply(SetDown)` on a `Grid.Free` tile;
  2. `Ring1Enemy.Spawn(2, pos 12 m ahead, 4, side)`;
  3. `FakePress(K.Fight)`;
  4. after 0.25 s, set `Fight.Yaw` toward `Raider.All[0].pos` (Fight.Yaw drives the camera) and call `en.Hurt(25)`;
  5. `Time.timeScale = 0`, then capture.

  Aim down sights is impossible in batch (`In.RightHeld` reads the real mouse).
- **07:**
  1. Set timeScale back to 1.
  2. Remove the raiders: invoke `Raider.Remove` by reflection.
  3. `Weather.T = DayS + NightS*0.4f`, then teleport to `Ring1.BunkPos`.
  4. Capture the prompt.
  5. `FakePress(K.Interact)`: the sleep happens at once. Capture at once for the wake line.
