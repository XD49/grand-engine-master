# Coder 3 hand-over (2026-12-10)

For a fresh Coder 3 chat. Read this first. Then read `reports/Team - how we work.md` and the older
`2026-12-09 Coder 3 - hand-over.md` (it says what Coder 3 owns and lists habits that are still true).

## The rules the Lead gave (still in force)

**Where to work**
- Coder 3 writes only in the worktree `D:/Game Dev/GE-raider`.
- Never write in `D:/Game Dev/GE-c5`: that is Coder 1's, and its Unity editor is open.
- In `D:/Game Dev/Dopamine Factory`, git read commands only.

**Unity**
- Batch mode only, launched hidden (see Tools). Never drive the Unity editor window (the GUI).
- No Unity from 16:30 until the director's evening play is over.
- Before a compile or run, check that no Unity is running on GE-raider. Never kill a Unity whose command line doesn't contain `GE-raider`.

**Git**
- Nothing goes to the trunk (`explore/frontier-ring1`) or to main; the Lead merges.
- No deletes, no force-push, no stash, no reset, no rebase of a pushed branch.
- Commit only your own files, on your own branch, then push.
- Report the tip to the Lead with SendMessage, to `local_02a763ff-6e6d-45ad-a30e-983ccab19d7e`. The first line is one self-contained sentence.
- Commits end with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- When a new trunk tip comes, MERGE it in, never rebase. Take the trunk's `knobs.csv` order and add your new rows after it.
  The Lead refuses a branch whose knob rows are only reordered (12-10).

**Scope**
- No new art, no refactors.
- Don't touch the HUD, Coder 1's turret files, or (minimal touches only) Engineer and IsoCamera.

**Reporting**
- English, plain words, frank.
- Say what you could not check by playing.
- Stills go in `reports/playtest/<date>_<job>_*`; the note goes in `reports/session-log/<date> <JOB>.md`.
- Give your context % with each hand-in.

## Where things stand (Thu 10 Dec, late afternoon)

| Job | Branch, tip | State |
|---|---|---|
| LOOK-1b | `coder3/look-1b` abb65213 | MERGED (trunk c44e0cdf). |
| WX-1 parts 1-2 | `coder3/wx-1` 837bb44c | MERGED (trunk b62c6e04). `ring1_weather_on` ships 0. |
| WX-1 part 3 (sleep passes the night) | `coder3/wx-1` b49bd02a | MERGED (trunk **8b36ef16**). `ring1_sleep_night` ships 0. |
| TERR-1 | `coder3/terr-1` cut from trunk 8b36ef16 (holds only this note); scratch work on `coder3/terr-1-scratch` f77ba672 (based on e32815c1) | NEXT JOB: port the scratch onto `coder3/terr-1`. Nothing ported yet. The worktree GE-raider has `coder3/terr-1` checked out. |
| Weather states (clear cold dawn, ice fog, deep-freeze night) | none | Director said "ok", but DON'T START until the Lead says (after he walks the first three tonight). |

### WX-1 part 3: what to know

- Merged into the trunk at 8b36ef16. It was trunk b62c6e04 + part 3 only, all additions:
  - `Scripts/WeatherSleep.cs`
  - `Editor/Tests/WeatherSleepTests.cs` (8 tests)
  - one line in `Ring1Save.ApplySleep`, before the save
  - the knob `ring1_sleep_night,0` at the end of `knobs.csv`
  - a part 3 section in `2026-12-10 WX-1.md`
- Full suite with it: 437/438, 1 skipped (the usual), 0 failed.
- **It does NOT use Coder 1's sleep event.** It hooks `ApplySleep` directly. `WeatherSleep.Slept(why, seconds)` is an event Coder 1's fade can listen to.
- It needed no hook from Coder 1, so the Lead merged it before PLAY-2.
  - When PLAY-2 merges, the Lead may see a one-line conflict in `ApplySleep`: keep both lines.
  - Later, check that Coder 1's fade (`ring1_sleep_fx`) fires on the same sleep and could read `WeatherSleep.LastWoke`.
- Not paid while you sleep: belts, drills and machines don't run in the skipped time. "Wake cold" only means the fire is out.

### WX-1: never checked by playing (the director's evening play is the first real look)

- A live day/night cycle at real speed, including the evening and dawn turns.
- A blizzard easing in and out live, and a raid during a blizzard.
- The wind sound level (`WeatherLook.WindSound` through `FeelSound.WindLevel`).
- Frame rate with the smoke plumes.
- The HUD on a white day: Coder 3 didn't touch it, and it may read badly on white.
- Sleep through the night (part 3): code and tests only.
- Not WX-1: a colour flash on the base's long-wall band and on the suit. It shows with the weather off too. The Lead gave it to Coder 1.

## Next job: TERR-1 port (the Lead's order, 12-10)

1. The branch `coder3/terr-1` is already cut from trunk 8b36ef16 and checked out in GE-raider. Merge in or cherry-pick
   `coder3/terr-1-scratch` (9e46d2fe, bc0baa49 = trunk merge, f77ba672).
   - Expect conflicts in `knobs.csv`: take the trunk's rows, then add the 4 `terrain_*` rows and `ring1_ground_on` at the end.
   - Expect conflicts in `Engineer.cs` if PLAY-2 has landed (move speed + stamina): keep Coder 1's code and re-add the one `Ground.Speed` line.
2. Keep everything behind `ring1_ground_on` (ships 0).
   - The single lines in shared files: Grid, Engineer, Gleaner, Sack (2 lines), Raider4Rig (a plain bug fix, not behind the knob).
   - They are listed in the scratch note `reports/session-log/2026-12-10 TERR-1.md` (on the scratch branch).
3. Run the full suite at knob 0. The scratch run was 423/424 then. The scratch note says to rerun after a test change.
4. Re-take the stills sheet with `GrandEngine.Explore.Ring1TerrainTools.Run` (batch Play mode). Make a sheet like `2026-12-10_wx1_sheet.png`.
   - Scene: `Assets/_Game/Scenes/Ring1_Terrain.unity`.
   - How-to-play: `reports/playtest/2026-12-10 terrain scene - how to play.md`.
5. Estimate given to the Lead: about 2.5 h (port and conflicts 1 h, suite 0.5 h, stills and sheet 0.5 h, note 0.5 h).
   - The things never felt by hand are in the scratch note's "frank" list: camera on slopes, feet, steep ground, rocks with no colliders, the gun over crests.

Later work (hours, from the WX-1 note): fade LookV2 pools by day (1), `enemy_min_lit` by day with Coder 1 (1), floor pattern and
hill-top band after TERR-1 (2), explore and terrain scenes with weather (2-3), weather picker and three new states (about 13).

## Tools (batch Unity in GE-raider, hidden)

The scratchpad that held these scripts can be wiped. Re-create them from here, in any scratch folder `$S`.

`hu.ps1`: start Unity hidden and wait.

```powershell
param([int]$TimeoutS)
$UArgs = $env:HU_ARGS -split '\|'
$u = 'C:\Program Files\Unity\Hub\Editor\6000.6.10f1\Editor\Unity.exe'
$quoted = $UArgs | ForEach-Object { if ($_ -match '\s') { '"' + $_ + '"' } else { $_ } }
$p = Start-Process -FilePath $u -ArgumentList $quoted -WindowStyle Hidden -PassThru
if (-not $p.WaitForExit($TimeoutS * 1000)) { $p.Kill(); Write-Output 'exit timeout'; exit 124 }
Write-Output "exit $($p.ExitCode)"; exit $p.ExitCode
```

`u.sh`: source it in Git Bash.

```bash
P="D:/Game Dev/GE-raider/GrandEngine"; S="<scratch folder>"
HU() { local t=$1; shift; local IFS='|'; MSYS2_ENV_CONV_EXCL="HU_ARGS" HU_ARGS="$*" powershell.exe -NoProfile -NonInteractive -ExecutionPolicy Bypass -File "$(cygpath -w "$S/hu.ps1")" -TimeoutS $t; }
```

`t7.sh`: `bash t7.sh all <name>` runs the full EditMode suite; `bash t7.sh GrandEngine.Tests.<Fixture> <name>` runs one fixture.

```bash
. "$S/u.sh"
F=${1:-GrandEngine.Tests.ExploreTests}; N=${2:-run}
if [ "$F" = all ]; then HU 590 -batchmode -projectPath "$P" -runTests -testPlatform EditMode -testResults "$P/Logs/$N.xml" -logFile "$P/Logs/$N.log" -job-worker-count 4
else HU 590 -batchmode -projectPath "$P" -runTests -testPlatform EditMode -testFilter "$F" -testResults "$P/Logs/$N.xml" -logFile "$P/Logs/$N.log" -job-worker-count 4; fi
grep "error CS" "$P/Logs/$N.log" | sort -u | head -5
grep -o '<test-run [^>]*' "$P/Logs/$N.xml" | cut -c1-140
grep -A4 'result="Failed"' "$P/Logs/$N.xml" | grep -o 'name="[^"]*" fullname\|CDATA.*'
```

- Run a method: `HU 900 -batchmode -projectPath "$P" -executeMethod <Class.Method> -logFile "$P/Logs/x.log" -job-worker-count 4`.
  The stills tools quit by themselves.
- Stills tools:
  - `GrandEngine.Look.Wx1Tools.*` for the WX-1 base stills (`-wx1off` = weather-off control).
  - `GrandEngine.Explore.Ring1TerrainTools.MakeScene` / `.Run` for TERR-1.
  - The older tools are listed in the 12-09 hand-over.
- A full suite takes about 6-8 minutes. Run it in the background or with a 600 s timeout.

## Habits learned this round

- Before every commit, restore Unity's auto-changed files:
  `git checkout -q -- GrandEngine/Assets/Settings/UniversalRenderPipelineGlobalSettings.asset GrandEngine/ProjectSettings/TimeManager.asset GrandEngine/ProjectSettings/DynamicsManager.asset`
- Before every push: `cut -d, -f1 GrandEngine/Assets/_Game/Resources/Data/knobs.csv | sort | uniq -d` must print nothing.
- `knobs.csv` is stored as LF in git and checked out as CRLF.
  - `git show <rev>:knobs.csv` gives LF.
  - To take the trunk's copy, use `git checkout <rev> -- <file>`, not `git show > file`.
- Edit files with Python, keeping each file's line endings. Never `sed -i` knobs.
- Tests that touch static state set aside or reset what other fixtures leave behind:
  - stray point lights (LOOK-1b);
  - `Weather.Roll`;
  - `Ring1Visits.Reset()`.
- Stoves are found through `Grid.all` (`Chest.All` doesn't hold them).
- `Ring1Visits.Tick` rebuilds the sites from the heat field, so tests set `Site.t` and check it rather than ticking.
- `HomeHeat` is not a UnityEngine.Object: test it with `!= null`.
- Batch stills: frozen time means no smoke and no fire. The WX-1 tool relights the fire and pre-simulates particles, and its first shot waits 200 frames.
