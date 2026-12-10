# Coder 3 hand-over, 2026-12-10, before S0-SNOW-MERGE step 2 (born drifted)

## Done and merged (nothing open)
- ANIM-FIX-1 (Y torso calm) and TEX-2 part 2 (K density row): survival/anim2 @ b9249c48, merged (trunk e72a0ddb).
  - The Tune1Tests static was fixed: DropFrame reset in SetUp.
- SNOW-UI-1 (Snow HUD, display only): survival/snowui @ 901f0140, merged (trunk f5680018).
- Reports: reports/session-log/2026-12-10 Coder 3 - {ANIM-FIX-1, TEX-2, SNOW-UI-1}.md.
- The GE-raider worktree is on survival/snowui (= merged). Nothing in it is uncommitted that is mine.
  - Leave alone: ArtSource/Anim/ and reports/playtest/2026-12-09_start1b/ are untracked, and not mine.
  - Leave alone: the raw TEX-2 PNGs (reports/playtest/2026-12-10_tex2/raw, 63 MB) are deliberately not committed.

## Next job (not started): S0-SNOW-MERGE STEP 2, born drifted
- The brief is `D:/Game Dev/Dopamine Factory/reports/Lead - S0-SNOW-MERGE brief.md` (origin/main 4ebe73af, read only). The Lead's message adds:
  - a pure function in Core (no scene, no MonoBehaviour);
  - input: a height grid, the wind direction and strength, and a snow amount;
  - output: the starting snow depth per cell;
  - scoured on windward faces and crests, piled in the lee of ridges and walls;
  - total snow conserved and the slope limit respected;
  - reuse the drift rules, so that a born-drifted field is close to a fixed point of the live drift (test that);
  - it runs once at generation; report the cost on the 1 km valley;
  - show it on Survival_World's terrain with a key that flips flat snow / born drifted, plus stills from a ridge;
  - Coder 4's cell layout (study branch survival/snowmerge-study) is the target when it appears; until then use a plain float[,] at 0.5 m;
  - branch survival/borndrift off the trunk f5680018; it must not depend on step 1 landing.
- **Where the drift rules are:** `Assets/_Survival/Snow/DriftSim.cs` (150 lines, pure). It has:
  - shelter as the horizon angle upwind;
  - carry = carryPerMs3 x (wind - threshold)^3;
  - an upwind-to-downwind sweep for pickup and drop;
  - an angle-of-repose slide;
  - snowfall held on slopes under fallHoldDeg.
  - Its settings are DriftSettings in `Snow/SnowTestSettings.cs`.
- **Watch out:** DriftSim is in the GE.Survival.Snow assembly, and Core cannot reference Snow. To put the function in Core and still share the rules, move the per-cell rule math into Core (for example `Core/DriftRules.cs`, pure statics) and have DriftSim call it.
  - Then the fixed-point test can run the live DriftSim on the born field and check that the change is small.
  - DriftSim's behaviour must not change: the Snow tests and SnowSceneTools' drift numbers must stay the same.
- Ideas for a quick start:
  - A cheap first pass: run the same sweep to steady state with no snowfall, starting from an even snow cover, then relax the slopes.
  - Or a closed form: shelter angle → deposit weight, exposure → scour weight, normalised so the total is conserved. Then a few live DriftSim steps to polish.
  - Either way, measure the ms on the 1 km grid at 0.5 m (about 2000x2000 = 4M cells), and do it once.

## How I work in GE-raider (gotchas)
- The open GUI editor holds the project. Drive it with the `unity command --project-path "D:/Game Dev/GE-raider/GrandEngine" ...` CLI:
  - script recompile, then poll recompile_status;
  - script eval "...;";
  - test run --mode editor --async-tests true, then poll test status.
- Check `editor status` shows playMode stopped before a recompile or a branch switch.
- Domain reload is off, so statics persist. Before the final full run, force a reload:
  - `script eval "UnityEditor.EditorUtility.RequestScriptReload(); return 1;"`, sleep 25 s, then `unity status --until-ready`.
- The Check tools (AnimCheck, SnowSceneTools.CheckHud) run inside the open editor. Done() stops Play and only quits in batch mode.
- The C# files are CRLF. Editing through bash heredoc + python mangles `\t`, `\n` and `\u` escapes inside C# strings.
  - Use the Edit tool for lines with escapes or unicode.
  - Use python only for plain-ASCII replacements.
- Run `git checkout GrandEngine/ProjectSettings/TimeManager.asset` before each commit.
- LFS pushes are fine.
- The Lead merges; never push to the trunk. Send the Lead the sha on push or at the first blocker.
