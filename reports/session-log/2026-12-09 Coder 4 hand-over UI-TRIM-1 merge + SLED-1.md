# Coder 4 hand-over: UI-TRIM-1 merge + SLED-1 (2026-12-09, late)

Worktree: D:/Game Dev/Dopamine Factory/.claude/worktrees/coder4-tur-1-77b5c4 (branch coder4/ui-trim-1, tip = this hand-over commit on top of 9535dc25). No editor is running.

## 1. First job: merge the trunk into coder4/ui-trim-1
1. `git fetch origin`, then `git merge a19d5873` (the trunk with TUNE-1 in). Two files conflict:
   - **HudSurges.cs** (PileLabels). Keep BOTH guards:
     ```
     var cam = Camera.main; if (!cam || Storm.HudBlind) return; // TUNE-1: none in a blizzard
     if (HudLean.On && HudLean.Fighting) return; // UI-TRIM-1 item 10: no spill counts in a fight
     ```
   - **knobs.csv**. An add/add conflict: keep every line from both sides (TUNE-1 added ring1_auto_take, ring1_warm_drain_k, ring1_take_leave_m, ring1_drop_ahead_m, ring1_blizzard_hud_blind and changed ring1_warm_heater_s to 135; UI-TRIM-1 added ring1_hud_lean). Then check for no duplicate keys (`cut -d, -f1 knobs.csv | sort | uniq -d` is empty) and 0 CR in the staged blob (see gotchas).
2. Also check the other TUNE-1 blizzard hides against the lean HUD: HudAlt.cs (StateIconPass, AltLabels) and HudFight.cs (edge arrow, Gleaner markers) merged cleanly, but read them once to make sure both conditions are still there.
3. Compile, run the full suite (expect ~562+ passed, 0 failed, 1 skipped), push `coder4/ui-trim-1`, and tell the Lead the sha.

## 2. SLED-1 brief (Lead, word for word)
SLED-1 — the sledge gets a window (director's design). Branch coder4/sled-1 off the trunk, knob ring1_sled_window (ships 0).
1. E on the sledge opens SACK + SLEDGE side by side. The sledge panel shows its capacity as slots (stacks like the sack), so you see how much fits.
2. Whenever the sledge is hooked to you or parked within ~3 m (knob) and ANY container window opens (chest, hopper, smelter, burner, bench, stove...), the sledge panel opens with it, below or beside. Three panels at most: sack, the building, the sledge.
3. Moving: Shift + left click moves the stack to the "other side" (building <-> sledge when both are open, else sack <-> the open one); Ctrl + left click moves every stack of that item type. Plain click keeps today's behaviour.
4. With the knob on, the E-press sledge transfers from TUNE-1 (Load sledge / tip into hopper) stay as the quick path; nothing automatic.
5. Works with INV-1 on and off; big machines stay sledge-only as INV-1 says. Lean HUD style when ring1_hud_lean is 1 (icon + count tiles, no sentences).
Tests: capacity, shift and ctrl moves in each pairing, panel opens/closes with range and hook. Stills: sledge alone, sledge + chest, sledge + smelter. Report short as usual.

Code pointers:
- Sledge.cs: Fill and Tip are gated by Ring1Take.Go; public helpers OreIn, AnyFits, TipReady(h), ReachM; SledgeView.Update handles the G drop.
- Ring1Take.cs: the E-press offers; "E: Load sledge" is the quick path.
- Engineer.cs ~374-445: the take offer, then openB -> Hud.OpenWindow(openB); Hud.ClosedByE guards a double E.
- The HUD is IMGUI, partial class Hud (Hud.WindowOpen, Hud.InvOpen, craftTab); HudLean.On.
- Inventory: Inv1 (Stack, IdOf), Quick.HeldItem / HeldN, en.Add / en.Take.
- Tests: Editor/Tests. FreshStatics sets Ring1Take.AutoForTest = 1 for old tests; Tune1Tests is the model for E-press tests.

## 3. Batch compile, suite and stills (this worktree)
The scratchpad scripts may be wiped; here is what they do.
- **Suite:** start Unity hidden and batch:
  `Unity.exe -batchmode -projectPath <wt>/GrandEngine -runTests -testPlatform EditMode -testResults <wt>/GrandEngine/Logs/<name>.xml -logFile <wt>/GrandEngine/Logs/<name>.log`
  - Add `-testFilter GrandEngine.Tests.<Fixture>` for one fixture.
  - The full suite takes 8-11 min; run it in the background and wait for the xml.
  - Compile errors show as `error CS` in the log.
  - List failures by parsing the xml (test-case result="Failed", failure/message).
  - Unity 6000.6.10f1. I start it hidden through a PowerShell `Start-Process -WindowStyle Hidden`.
- **Stills:**
  1. Set the knobs in the working knobs.csv: ring1_gather_on, campfire_on, weather_on, look_v2, sleep_night, sleep_factory = 1; inv_slots, storm_on, turret_on, art_base, ground_on = 0; hud_lean as needed.
  2. Start `Unity.exe -batchmode -projectPath <wt>/GrandEngine -executeMethod GrandEngine.UiTrimHost.Run -logFile <wt>/GrandEngine/Logs/uitrim.log` and wait for "UITRIM playing". The save is moved to Logs/.
  3. Set state with `unity command script eval --project-path <wt>/GrandEngine --code 'using GrandEngine; using UnityEngine; ... return "x";'`.
  4. Capture with `unity command capture game_view --project-path <wt>/GrandEngine --width 1920 --height 1080 --source screen --output-path <png>`. The first capture can come out black: take it twice.
  5. Stop with `touch GrandEngine/Logs/uitrim_done`, then `git checkout -- .../knobs.csv`.
  - The full per-shot recipe is in "2026-12-09 Coder 4 hand-over UI-TRIM-1.md" (branch coder4/ui-trim-0).
  - Teleport: disable the CharacterController, set the position, re-enable it.

## 4. Gotchas
- Never touch the GE-c5 editor. Check that Play mode is off before any recompile.
- Before every commit: `git checkout -- TimeManager.asset UniversalRenderPipelineGlobalSettings.asset DynamicsManager.asset` (the batch runs change them).
- knobs.csv must be LF in git, with 0 CR and no duplicate keys. If git stages a CRLF whole-file diff, write an LF copy, then `git hash-object -w --no-filters lf.csv` and `git update-index --cacheinfo 100644,<sha>,<path>`. When editing CRLF C# files with a script, never put "\r\n" in the new text (it becomes \r\r\n).
- Don't edit Scripts/Explore, Scripts/MasterBody or Scripts/Feel (Coder 3).
- The Explore bench reads ring1_warm_s on its own: keep it 90 (TUNE-1 uses ring1_warm_drain_k instead).
- Old tests rely on walk-near transfers: FreshStatics sets Ring1Take.AutoForTest = 1; new E-press tests set 0.
- G is both the drop key (ring 1, ore item in hand, no window) and the engine tree key.
- Batch eval traps:
  - `Grid` is ambiguous; write GrandEngine.Grid.
  - Raider.Remove is an instance method (reflection).
  - Engineer.Respawn is private.
  - The bunk needs E HELD (In.FakeHeld) for ring1_sleep_s, not FakePress, and E must be let go first.
  - Holster the gun (FakePress K.Fight) before the sleep shots.
- The report pngs are git LFS: to read old ones use `git show <ref>:<path> | git lfs smudge > file`.
- Commit messages end with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
