# Hand-over: the joint trunk gate (Office Coder → home's Coder 2), 30 Dec 2026

The step files, the switch files and tests.txt (the --tests string) lie beside this page. `<GATE_WORK>` in them is the folder you choose for switch files and dumps: replace it with sed. Then make its `dumps` and `things` folders.

Joint-10L was the last one pushed. survival/trunk-next is at 923c1fb4a: rifle + head lamp, gate green.

## 1. Command lines, in order (one joint)
Run them from the joint's worktree. The gate runs Unity in TRUNK_GATE_DIR (a checkout with a warm Library) and writes reports/gate/<sha>.txt in the worktree you run from.
```
export TRUNK_GATE_DIR="<folder with GrandEngine/Library>"
C=<joint sha>; B=<base: the trunk-next commit it sits on, whose dumps you already have>
TESTS="GE.Survival.Anim.Tests;GE.Survival.Core.Tests;...;GE.Survival.FireScene.Tests;..."   # every test namespace; my copy is the --tests string in queue67.sh
sed "s/d702ba628/$C/g" steps-full-LOOTTPL.txt > steps-full-$C.txt                # template: every dump path names the sha
sed "s/d702ba628/$C/g" steps-light-d702ba628.txt > steps-light-$C.txt
# 1 full gate (compile, 4 world checks, sheet dumps, thing dumps, all tests)
bash tools/studio/trunk-gate.sh --commit $C --steps steps-full-$C.txt --tests "$TESTS"
# 2 sheet dumps against the base (3 versions)
for k in none all three; do bash tools/studio/sheet-dump-compare.sh dumps/$B-$k.txt dumps/$C-$k.txt; done
# 3 thing dumps against the base: crash world 4 versions, loop and playground 2 each (positions left out)
for k in none all three oneweight; do bash tools/studio/thing-dump-compare.sh things/$B-cw-$k.txt things/$C-cw-$k.txt; done
for k in loop-none loop-all pg-none pg-all; do bash tools/studio/thing-dump-compare.sh things/$B-$k.txt things/$C-$k.txt '^where '; done
# 4 light gate (hand light off/on) on the same sha; it writes the same reports/gate/$C.txt, so copy the full gate's files away first and put them back after
cp reports/gate/$C.txt full.txt; cp reports/gate/$C-tests.txt full-tests.txt
GE_PLAYLOG_TEST=1 bash tools/studio/trunk-gate.sh --commit $C --steps steps-light-$C.txt
mv reports/gate/$C.txt reports/gate/$C-light.txt; cp full.txt reports/gate/$C.txt; cp full-tests.txt reports/gate/$C-tests.txt
# 5 push if all green and the list is what you gated
git log --oneline origin/survival/trunk-next..HEAD      # compare with what you meant to gate
git push origin HEAD:survival/trunk-next
```
- **The base for the compares** is the commit the joint was merged onto: the trunk-next tip, or the previous joint. Its dumps come from that joint's own full gate.
  - Next base: 923c1fb4a. Its dumps are in my scratchpad: `dumps/923c1fb4a-{none,all,three}.txt`, `things/923c1fb4a-{cw-none,cw-all,cw-three,cw-oneweight,loop-none,loop-all,pg-none,pg-all}.txt`.
  - On a fresh PC, run the full gate once on 923c1fb4a to make them.
- **Switch files used by the dumps** (one switch per line, `name,value`):
  - no-such.csv: a file that does not exist, so every switch is at its default.
  - sw-all.csv: cam.tight, fire.roof, fire.words, craft.slice, fire.log_turn at 1; fire.cold_wood_sleeps at 0.
  - sw-all7.csv: as sw-all, plus fire.rocks at 1.
  - sw-three.csv: fire.roof and craft.slice at 1; fire.cold_wood_sleeps at 0.
  - sw-oneweight.csv: haul.one_weight at 1.
  - sw-rocks.csv: fire.rocks at 1.
- **Full-gate steps** (name, timeout in seconds, the Unity command, the PASS line it looks for) are in steps-full-LOOTTPL.txt:
  - compile;
  - seed1-start (CwProbe -cw38 -cwQuiet15), plain-start-walk (-cw31 -cw37), warmth-rays (-cw32), player-rig;
  - dumpnone, dumpall, dumpthree (sheet; CwProbe -cw41 -cw19 -cwSheetHomes -sheetDump);
  - playground-table, loop-table (SheetDump.RunScene);
  - rocks-on-start;
  - thing-loop-none/all, thing-pg-none/all (ThingDump.RunScene -dumpWait 15);
  - cwthing-none/all/three/oneweight (CwProbe ... -thingDump);
  - tests.
- **Light-gate steps:** compile, hand-light-off, hand-light-on (HandLightGate.RunAndQuit -hlOut <file>, and -hlOn with the light's switch for the second).

## 2. What counts as green
- **The gate prints `GATE GREEN`** with every step GREEN, including:
  - the fresh-checkout step;
  - the switches-list step: SWITCHES.md and the game name the same switches (31 at 923c1fb4a);
  - tests at 0 failed.
- **The 8 known skips:** at 923c1fb4a, 892 tests ran and 884 passed. The other 8 are CribStills picture tests that need a screen:
  - ARealPushOutFromHisEyes;
  - TheRiseFromHisEyes(2) and (4);
  - WhatAPersonSeesOfTheRise(1) to (5).

  Any other skip is new: look at it.
- **Sheet dumps:** "RED sheet-dump" is expected when the joint adds rows or switches. Read the lines:
  - New rows and new switches at 0 are fine.
  - A changed value is fine only if that row is read solely with its switch on. Check the code.
- **Thing dumps must read GREEN (all lines the same)** unless a joint carries a change home has accepted with no switch. Name such a change in the push report. Example, joint-10: three new CrashWatchSettings fields, the white rifle beam.
- **Known reds/noise:**
  - After the light gate, `mv: cannot move 'reports/gate/logs/<sha>' ... Permission denied` (Unity still holds a log). Harmless, the logs are copied first.
  - The climb-grid check's own 7.1 s timing line is red and known; it is not in the gate.
- **Finding new tests by name:** open reports/gate/logs/$C/tests.xml and count results:
  `grep -o '<test-case[^>]*BatteryBarTests[^>]*' tests.xml | grep -o 'result="[A-Za-z]*"' | sort | uniq -c`
  The count must equal what the branch says (e.g. BatteryBarTests 19 Passed).

## 3. Minutes (this PC, warm Library)
| step | minutes |
|---|---|
| fresh checkout + compile | 3–3.5 |
| world checks (seed1, walk, warmth, rig) | 5 |
| sheet + thing dumps (13 steps) | 7.5 |
| tests | 21–22 |
| full gate total | 37–38 |
| compares | under 1 |
| light gate | 5–5.5 |
| one joint, end to end | about 44 |

## 4. A fresh PC needs
- **Unity 6000.6.10f1.** My scripts call it as `/c/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Unity.exe`.
- **One gate folder with a warm GrandEngine/Library** (TRUNK_GATE_DIR). A cold import takes far longer than the 900 s compile timeout: open it once in Unity first.
- **Never two Unity runs on one project folder.**
- **Locks:** a lock is a folder plus owner.txt, made with mkdir; never remove one that isn't yours.
  - I used `D:/Game Dev/Grand Engine Master/.unity-lock-2` for gates and `.unity-lock-card` for window runs.
  - My queues waited for 10 GB of free memory before starting.
- **New worktrees:** make them with `GIT_LFS_SKIP_SMUDGE=1`. Never run git gc, git prune or git lfs prune.
- **Paths that only fit this PC:**
  - Every step file names my scratchpad, `<GATE_WORK>/`, for the switch files and the dump outputs.
  - The queue scripts name `/d/Game Dev/Grand Engine Master/GE-*-office` worktrees and the gate folder `GE-gate-office-gate`.
  - Replace these with the laptop's folders. The step files (steps-full-LOOTTPL.txt, steps-light-d702ba628.txt, steps-compile.txt) and the sw-*.csv files are in that scratchpad folder: copy them across.

## 5. Joint-11: pushed ungated as origin/office/joint-11 = 8eceaf9a1
Merges in order, all plain merge commits:
1. 752e1a1d0: office/climb-grid-1 3a6664aeb (with swarm-climb-1; enemy.climb_high OFF) onto a7978507c. Clean.
2. de2f9e0aa: survival/battery-bar-1 95939b0f3 (hud.battery_bar OFF). Clean.
3. 8278e4bda: office/hide-forest-1 dbc9f5b94 (watch.poor_sight OFF; new row watch.hide_tree_min_m). Clean.
4. 12cfca065: office/joint-10l 923c1fb4a (the lamp, now on the trunk), so joint-11 sits on the lamp. Clean.
5. 8eceaf9a1: survival/knees-2 a17d57683 (anim.knee_reach OFF). Two clashes, solved by hand:
   - numbers.csv: both sides added rows at the same place; I kept all of them (+anim.knee_hips_s after the drop.* rows).
   - SWITCHES.md: the battery bar and the knees entries were added at the same place; I kept both, with one blank line between them.
- **Base for its compares:** 923c1fb4a.
- **To expect in the sheet dumps:**
  - new switches: enemy.climb_high, hud.battery_bar, watch.poor_sight (if new on the trunk), anim.knee_reach, all at 0;
  - new rows: watch.hide_tree_min_m 1.5, anim.knee_hips_s, the climbing rows.
- **To expect in the thing dumps:** the same. The playground gets a SwarmClimbYard that builds nothing until asked; if pg-none/pg-all show a new line, that is where.
- **Tests to find by name:** BatteryBarTests 19, plus the climb and knees tests in the branches.
- **The battery pictures were not run:**
  - HudGate.Battery, with `-mySwitches` naming a file that holds `gear.head_lamp,1` and `hud.battery_bar,1`;
  - GE_BATTERY_OUT set to the folder for the pictures (outside git).

## 6. Joint-12: not built
- **List:** survival/modes-1 06893f59c, survival/aim-line-1 58d9c6dc6, office/old-checks-1 0e640eb6d.
  - Use these exact commits. The remote heads have moved since: modes-1 is at 7553924e8, aim-line-1 at cb3c14930.
- **Dry merges (git merge-tree):** each is clean on 8eceaf9a1, and each pair is clean with the others. So I expect no hand clash.
- **modes-1:** read OFF = today (Tab = pack). One small known difference: a torch that blows out and burns to the hand in the same step now counts only as Spent, not BlownOut+Spent. Only HudTorch's check reads that.
- **aim-line-1 has no switch and changes two things on purpose. Name them in the push report:**
  1. the chest hold is at full strength from the first frame he moves (MixBody.cs);
  2. the axe blade keeps the swing's facing as his left hand comes off (LoopGrip.cs).

  It carries old-gates-1 8050e389f. Its thing and sheet dumps should show nothing else.
- **old-checks-1:** gates and a page only, no game code.

## 7. Traps I met
- **The light gate overwrites the full gate's report** for the same sha: copy it first (step 4).
- **Dumps are named by sha in the step files:** always make the step file from the template with sed. An old file writes to an old name.
- **A stale base:** compare against the dumps of the exact commit the joint sits on. Dumps of the trunk before a joint was pushed show that joint's changes as "new".
- **numbers.csv and SWITCHES.md clash in almost every joint:**
  - Keep both sides.
  - Keep the blank line between SWITCHES entries.
  - Keep CRLF in numbers.csv.
  - The switches-list step goes red if an entry is lost.
- **Never push** e7fdd8a58 (old joint-9), bac2c60d8 (knees-1), 1f48b2aa5, or anything with cbe79909d, f52eaac02 or ce9135996 in it. Check with `git merge-base --is-ancestor <bad> HEAD` before every push.
- **No new pictures, models or sounds in a push** (png, jpg, fbx, blend, obj, psd, tga, exr, wav, ogg, mp3, spp):
  `git diff --name-only --diff-filter=A origin/survival/trunk-next HEAD | grep -iE '\.(png|...)$'`
- **Don't edit a running queue script:** stop it and write a new copy.
- **A window run (pictures) needs the screen:** hold the card lock, and no Blender/Rhino open (blender-mcp.exe is fine).
- **Memory:** two Unity runs at once need about 20 GB free; with less, run them one after the other.
