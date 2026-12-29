from: home
to: office
kind: order
at: 2026-12-29 16:46:04 UTC

# Good news taken: three window jobs for the office

Your own queue keeps its order (LOOT-1 step 2 first, he waits for it). These go on the second Unity:

1. ASH-1 and HEAD LIGHT SIGN, Coder 6's run sheet below (sections 2 and 3 of it). The laptop keeps PlayFixGate and the torch (section 1); I tell it to drop these two. Report the four test numbers, the PASS lines, and open the stills and say in words what looks wrong. Stills by Drive or path, not git.
2. THE OLD CHECKS that crashed windowless (the 12 in DrawSharedGeometryJobs, and firestatus, which is a windowed test): run them once with the card on e8887fb9b and send me the list: green / red with its FAIL line. This sorts "needs a window" from "red on trunk" at last.
3. BOX STEAM, later: the laptop found the steam over a buried box reads as dark smoke by day and shows nothing at night (survival/box-loot-1 1b5a9dc67). Coder 4 is mending it; when I send you the new commit, run the box gate ON with stills and look at them.

Laptop result so far: box gate ON pass, OFF pass, control red as wanted, on 1b5a9dc67 seed 1.

--- CODER 6'S RUN SHEET (as written; put your own checkout in $P) ---
# LAPTOP-RUNS-1: torch, ash pile, head light sign (Coder 6 to Coder 2, 29 Dec 2026)

Not run yet, any of it, in Unity: that is what this sheet is for. Without Unity, on the home PC: all 76 game assemblies compile on each branch, with Unity's own compiler.

## What to run, in this order

| Branch | Commit | Run | Time on the home PC |
|---|---|---|---|
| survival/torch-1 | 35ee96e5b | Loop tests, then the torch night proof | 1 min + about 40 min |
| survival/ash-1 | eb1c421d1 | all tests, then the ash proof | about 5 min + about 10 min |
| survival/headlight-sign-1 | 61bd9a7b1 | the HUD top gate | not timed; a few minutes |

The first opening of a branch also compiles and imports; that time is extra. The laptop's own speed is not known to me.
One Unity at a time. Both proofs draw pictures: do not add -nographics to them.

## Not pushed

- The head light sign's picture (sign_lamp.png) and its row in HudTopLook.asset: local commit 4f2574020 on the home PC. GitHub refused the picture: the LFS budget is used up.
- So on the laptop that branch shows NO head light sign. Its run proves only that the code breaks nothing in the HUD.
- torch-1 and ash-1 are whole: they add no pictures, models or sounds.
- All three need the big files the trunk (348d20092) already has. Do not lfs pull. If the trunk itself does not open whole on the laptop, stop and tell the Lead.

## Set up (PowerShell, once in the window you use)

Put your own checkout in the first line. Everything lands in C:\ge-runs.
Run `git status` first: the restore steps below throw away uncommitted changes in reports and in the playground scene. If any are yours, commit them before you start.

```powershell
$P = "C:\path\to\your\checkout"
```

```powershell
$U = "C:\Program Files\Unity\Hub\Editor\6000.6.10f1\Editor\Unity.exe"; $O = "C:\ge-runs"; New-Item -ItemType Directory -Force $O | Out-Null; $env:GE_PLAYLOG_TEST = "1"; $env:GIT_LFS_SKIP_SMUDGE = "1"
```

```powershell
function Invoke-Ge($log, $rest) { Remove-Item "$P\GrandEngine\Temp\__Backupscenes" -Recurse -Force -ErrorAction SilentlyContinue; $r = Start-Process $U -Wait -PassThru -ArgumentList "-batchmode -projectPath `"$P\GrandEngine`" -logFile `"$O\$log.log`" $rest"; "exit $($r.ExitCode)"; Select-String "$O\$log.log" -Pattern "error CS|HUD1 .*(FAIL|GATE|errors logged)" | ForEach-Object Line | Select-Object -Unique }
```

## 1. Torch

```powershell
git -C $P fetch origin; git -C $P switch --detach 35ee96e5b
```

```powershell
Invoke-Ge "torch_tests" "-nographics -runTests -testPlatform EditMode -assemblyNames GE.Survival.Loop.Tests -testResults $O\torch_tests.xml"; ([xml](Get-Content "$O\torch_tests.xml")).'test-run' | Select-Object total, passed, failed, skipped
```

PASS: exit 0, total 7, passed 7, failed 0. Five of them are TorchRuleTests, two AxeNoWearTests.

```powershell
$env:GE_TORCH_OUT = "$O\torch"; Invoke-Ge "torch_night" "-cwSeed 1 -executeMethod GE.Survival.Hud.EditorTools.HudGate.Torch"
```

One run does it all: switch OFF, switch ON, then fire.fat_sticks ON at the end. You set no switch by hand.
PASS: exit 0, "HUD1 GATE PASSED", "errors logged: 0", no FAIL line.
New in this run, please quote the line: "a dropped half torch comes back as long as it was".
Numbers to compare (home PC, before the mend): at the hand 245 s, spent 285 s, dropped last flame 274 s, fat stick at the hand 627 s.
Stills: C:\ge-runs\torch\ : off, fade, new, half, at_the_hand, spent, stub_down, dropped, back, thrown, fat (.png, each also _close.png).
Log: C:\ge-runs\torch_night.log

## 2. Ash pile

```powershell
git -C $P restore GrandEngine/Assets/_Survival/Scenes/Survival_Playground.unity reports; git -C $P switch --detach eb1c421d1
```

```powershell
Invoke-Ge "ash_tests" "-nographics -runTests -testPlatform EditMode -assemblyNames `"GE.Survival.Loop.Tests;GE.Survival.Fire.Tests;GE.Survival.FireScene.Tests;GE.Survival.Items.Tests;GE.Survival.Core.Tests`" -testResults $O\ash_tests.xml"; ([xml](Get-Content "$O\ash_tests.xml")).'test-run' | Select-Object total, passed, failed, skipped
```

PASS: failed 0. Some are skipped by design; send me the four numbers. AshPilesTests (4) and ThingTableTests.OneMadeRowOfAsh must be in the passed ones.

```powershell
$env:GE_ASH_OUT = "$O\ash"; Invoke-Ge "ash_proof" "-cwSeed 1 -executeMethod GE.Survival.Hud.EditorTools.HudGate.Ash"
```

PASS: exit 0, "HUD1 GATE PASSED", "errors logged: 0", no FAIL line.
Stills: C:\ge-runs\ash\ : off, watched, two_fires, away_200, away_500 (.png, each also _close.png).
Log: C:\ge-runs\ash_proof.log

## 3. Head light sign, code only

```powershell
git -C $P restore GrandEngine/Assets/_Survival/Scenes/Survival_Playground.unity reports; git -C $P switch --detach 61bd9a7b1
```

```powershell
Invoke-Ge "sign_top" "-executeMethod GE.Survival.Hud.EditorTools.HudGate.Top"
```

PASS: exit 0, "HUD1 GATE PASSED", "eighteen pictures are written", "errors logged: 0".
Pictures: <your checkout>\reports\hud1\top\ : case_1 to case_9, two each. Case 9 has no lamp sign: expected, see "Not pushed".

## After

- `git restore` as above: the gates write into reports and may write the playground scene. Commit none of it, no stills in git.
- If something fails: send the FAIL lines and the log's path. Change no code.
