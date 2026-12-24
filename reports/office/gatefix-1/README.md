# OFFICE-GATEFIX-1: cw24 and cw28 gates repaired, cw25 seed 7 traced

- **Branch:** `office/gatefix-1`.
- **Base:** `4888fba5c` (`office/trace-1`). Not merged with or rebased onto `survival/sleeper-1`.
- **Test code only:** `CwProbeGaze.cs` (cw24), `CwProbeRocks.cs` (cw28), `CwProbeCalls.cs` (cw25). No game code was changed.
- **Runs:** Unity 6000.6.10f1 with graphics (Renderer: NVIDIA GeForce RTX 3070), batch probe `CwProbe.RunAndQuit`.

**Commits:** the gate fixes are kept apart from the trace printing.

| commit | what |
|---|---|
| 1/3 `48c626827` | takes the TRACE-1 read-outs out, back to the probe files of `923aeb373` |
| 2/3 `077df4601` | **the gate fixes alone**: Coder 3 can take this one |
| 3/3 `6dbcb65b8` | puts the TRACE-1 read-outs back, so the tip is exactly the probe that ran |
| 4 | this report and the trimmed logs |

On 2026-12-24 `survival/sleeper-1` was at `70c76666c`. Its three probe files are byte-for-byte the files 2/3 was made on, so `git cherry-pick 077df4601` applies cleanly (checked with `git merge-tree`, no conflicts). The gate-only commit also ran green on seed 1 for cw24, cw25 and cw28 (`runlogs/*gateonly*`).

## Weak points (read these first)

1. **The quick-relock case was only shown with a forced test object.**
   - No seed meets it now: seed 13's new run misses the dead tree.
   - I showed it with a thin test pole (r 0.35 m, a CapsuleCollider, not committed) set 2.5 m toward the eye from his path, 6 m into the sprint on seed 1.
   - Result: lost "something solid came between", relocked 0.27 s later, locks 1 -> 1, wanted 69.8 -> 69.3 (no +10). Then he sprinted again for a clean loss and the full path passed (`runlogs/cw24_pole_seed1`, as `cw24pole_seed1_gfx.log`).
   - That run used the probe before the last path-rule change (steepness and room). The sprint loop it tests did not change after it.
2. **The pole found a gap that I fixed with a choice of mine.**
   - Before the fix, he stopped the moment he was lost, so he stood in the pole's shadow. The gate then went red "where he stopped ... NOT: 1.6 m: 'GFPOLE ...' 2.5 m from him", when the ruling calls this case the same lock.
   - Now, when the loss is "something solid came between" (not "he left the pool"), he keeps running for up to 1 s, as a man running past a trunk does, before the quick-relock rule is applied.
   - If he is still hidden after that, the stop check still fails.
   - This compares against the game's text "he left the pool" (GazeRig.cs:147, read). If that wording changes, every loss gets the 1 s run-on; every loss is still checked.
3. **The both-points sight test is a copy of the game's rays.**
   - `GfPointFree` copies `GazeRig.SightFree` (GazeRig.cs:105-112, read): the points, the 400.4 m ray with mask ~0 and triggers ignored, the 0.4 m / MeshCollider rule, the 12 m back line and the far land.
   - It is a copy because `SightFree` returns true at the first free point, so it cannot say "both free". If the game's check changes, this copy must change too.
   - The real stop is checked with both the copy and `g.SightFree`.
4. **The path rules have limits I chose.**
   - Every metre of the 100 m run must have:
     - both points free;
     - room for his body: a capsule 0.1-1.95 m high, 0.35 m wide, ground chunks and the hold's "body keep-out" left out;
     - no step up or down over 0.58 m (tan 30°). The walker allows 45° and a 0.3 m step (PlayerRigSettings.asset, read). 30° leaves room for edges between the 1 m samples.
   - Something thinner than 1 m that falls between two samples can still be missed. The check at his real stop and the 1 s run-on are the guard.
5. **Every chosen run now goes downhill or nearly flat** (it drops 0.4 to 8.7 m over the first 60 m), because the flattest-or-downhill way is preferred.
   - The gate no longer tests a sprint uphill.
   - TRACE-1 measured an uphill sprint on seed 7 at 1.81 m/s, slower than the light's 2.3 m/s. That is a question for the director, not something this gate tests.
6. **Seed 2's sprint is close to the light's speed:** 2.34 m/s against 2.3, and it took 23.4 s to leave the light. Under 2.3 m/s he would never leave it, and the gate would correctly go red ("NO clean loss").
7. **The search time limit is 11 s**, `searchReachM / searchMs + relockS` = 80 / 10 + 3.
   - It assumes the search goes out once across its reach at its own speed and then needs 3 s in the open.
   - The longest measured search was 7.4 s (seed 13).
   - Because the flash timing now uses the measured search time, the timing check alone can't catch a slow search. Only this limit can.
8. **cw25's wait limit uses the game's fade rate of 2 a second.** That rate is a literal at GazeRig.cs:179 (read), not a setting.
9. **cw28 CoverRock_Low_A on seeds 3 and 7 has no safe standing place** (0 of 5 and 0 of 4 hidden standing cells keep all their neighbours hidden).
   - The standing case is **not tested** on that rock there. It is reported as its own result, and the run is crouching (forced) only.
   - Low_A was never a "big" rock, so it has no standing gate check, as before.
10. **Bad cases 1 and the cw28 bad case ran before the last two probe changes** (the 1 s run-on and the path rules). The code paths they test (no second lock, the cw28 settle check) did not change after. **Bad case 2 was rerun on the final probe** (`runlogs/cw24bad2final_seed7_gfx.log`): it is still red at the stop check, with the same message.
11. **My first cw28 bad-case attempt had a bug in my temporary line**: it commented out the `gotS` assignment. That gave 4 false reds on rocks A-D. It was fixed and rerun, and only the correct run is kept.

## Reds left

**None.** Seed 1 stayed green on all three gates in every run. No red was the game's fault, so nothing goes to Coder 3.

## Rules changed: old rule, new rule, why

| gate | check | old rule | new rule | why |
|---|---|---|---|---|
| cw24 | open place and run | `SightFree` (one free point is enough) every 5 m to 60 m, and a 0.5 m sphere at 1.2 m height | **both** points free at **every metre** to 100 m, room for his body, no metre steeper than 0.58 m, flattest-or-downhill chosen; at the place itself both points checked again after he is put there | seed 7 stopped behind CoverRock_B with both points shut; seed 13 (at 1 m sampling) ran into a 0.85 m bank and stuck at 0.27 m/s |
| cw24 | where he stops | not checked | after a clean loss, both points must be free where he really stopped; if not, one FAIL naming what shuts each point, and the later checks are marked NOT TESTED | brief |
| cw24 | sprint | one sprint; the check needed `lost` +1 and state Lost | up to 3 sprints; a "something came between" loss gets up to 1 s of running on; a stuck sprint names where he stopped, what is in front of him and the ground ahead | quick relock and a clean loss in the same run |
| cw24 | quick relock | counted as the second lock (needed `Locks == 2`), so seed 13 failed | its own check: relock ≤ 1 s after the loss, `Locks` unchanged, wanted ≤ +1 ("the same lock"); then he sprints again | ruling |
| cw24 | second lock | measured wherever the light was, the wandering light included (1153 m on seed 7) | if no new lock (`Locks == locks at the clean loss + 1`): one FAIL "NO SECOND LOCK" with the state, locks, wanted and what blocks each point; second-lock place, flash and flash relock print NOT TESTED | brief |
| cw24 | +10 | `Locks == 2` and wanted rose by more than lockAdds - 9 | the same rise, with the new lock counted from the clean loss | the quick relock does not count |
| cw24 | second lock place | distance < 0.5 m (the state only printed) | distance < 0.5 m **and** state Locked | it could pass while not locked |
| cw24 | flash relock time | \|t - (blindS + lostStayS + relockS)\| < 1 s (18 s) | \|t - (blindS + lostStayS + measured search)\| < 1 s, and search ≤ searchReachM/searchMs + relockS = 11 s | ruling (seed 2: 19.5 s) |
| cw28 | hidden place | the hidden cell nearest the middle, tested at the grid's ground height | only hidden cells whose 8 neighbours (0.5 m) are hidden too, or have no room to stand; he is placed there, settles 1 s, and `g.SightFree` is checked at his real feet; the next safe cell is tried, up to 6 | seed 3 Low_B: an edge cell, his head showed |
| cw28 | "a standing man has a hidden place" (big rocks) | any hidden cell | a safe cell (all neighbours hidden) | the same |
| cw28 | no such place | "nobody is hidden" | "NO SAFE HIDDEN PLACE" / "NO SAFE STANDING PLACE ... not tested (its own result, not a pass)"; after the settle check, a FAIL "NO SAFE HIDDEN PLACE once he stands there" | brief |
| cw28 | 4 m out to the side | locks within 30 s | unchanged | kept |
| cw25 | pale back to 1 | measured at the first frame of Wandering | wait until the share is within 0.01 of 1, at most (1 - blindPale)/2 + 0.1 = 0.43 s, then **the same check and the same 0.01 tolerance** | trace below |

### The new checks still fail (deliberate bad cases, not committed)

| case | what was forced | result and message |
|---|---|---|
| cw24 bad 1, seed 7 | after the stop check passed, he is moved behind CoverRock_B | `FAIL NO SECOND LOCK: 45.0 s after the loss the state is Wandering (locks 1 -> 1, wanted 0.0); the view to him: 1.6 m: 'CoverRock_B' 1.3 m from him toward the eye; 0.9 m: 'CoverRock_B' 1.7 m ...`, then NOT TESTED; **1 FAILED** |
| cw24 bad 2, seed 7 (rerun on the final probe) | moved behind CoverRock_B before the stop check | `FAIL where he stopped, both of the gaze's points (1.6 and 0.9 m) are free: NOT: 1.6 m: 'CoverRock_B' 1.3 m ...; 0.9 m: 'CoverRock_B' 1.7 m ...`, then NOT TESTED; **1 FAILED** |
| cw28 bad, seed 3 | Low_B given the old nearest-the-middle cell (no margin) | `FAIL CoverRock_Low_B, standing: NO SAFE HIDDEN PLACE once he stands there: in 1 safe cells the game's check sees him where his feet settle`; the other rocks ok; **1 FAILED** |
| cw24 pole, before the run-on fix | a thin pole on the path | `FAIL where he stopped ... NOT: 1.6 m: 'GFPOLE thin trunk (test only)' 2.5 m ...` (the gap in weak point 2). **The full log of this run was not kept** (the later pole run overwrote it); the evidence is line 31 of my run summary, quoted below |
| cw24, seed 13 with the old path rule | no step limit | `FAIL a sprint (0.27 m a second ...) ...; NO clean loss (state Locked; he stopped 38.8 m along the run, ...; the ground 1 m ahead +0.85 m from his feet)` (the "in front of him: body keep-out" in that log is the hold's capsule that follows him, now left out) |

The red pole run, before the run-on fix (line 31 of my run summary `office-runs/gatefix1/summary.txt`, not in this commit; the run's full log was not kept):
```
CWPROBE   FAIL where he stopped, both of the gaze's points (1.6 and 0.9 m) are free: NOT: 1.6 m: 'GFPOLE thin trunk (test only)' 2.5 m from him toward the eye; 0.9 m: 'GFPOLE thin trunk (test only)' 2.5 m from him toward the eye;
```

**cw28: safe places tried per rock.** cw28 now prints, for every rock, how many safe places it tried (at most 6), how many showed him where his feet settled, and which one hid him. On seed 1 on the final probe (`runlogs/cw28count_seed1_gfx.log`, PASS), every rock was hidden at the first place tried, with 0 shown. Rocks B, Low_B, C, E, Low_A, A and D had 11, 4, 16, 15, 6, 29 and 15 safe places on the grid. The line reads "the 1th hid him", clumsy wording in a test line. I left it so the code matches the log.

## Results per gate and seed (final probe, graphics on)

| seed | cw24 | cw25 | cw28 |
|---|---|---|---|
| 1 | **PASS** (149 s) | **PASS** (118 s) | **PASS** (194 s) |
| 2 | **PASS** (171 s) | **PASS** (120 s) | **PASS** (192 s) |
| 3 | **PASS** (159 s) | **PASS** (72 s) | **PASS** (rerun with the final probe; first run 188 s) |
| 7 | **PASS** (155 s) | **PASS** (74 s) | **PASS** (rerun with the final probe; first run 183 s) |
| 13 | **PASS** (171 s) | **PASS** (74 s) | **PASS** (206 s) |

The times are wall time per Unity run. The cw28 reruns on seeds 3 and 7 added only the "NO SAFE STANDING PLACE" print line, and their times were not recorded.

**cw24 in-game numbers:**

| seed | ground over the first 60 m | sprint | left the light after | quick relock | relock after the loss | search | flash relock (expected) |
|---|---|---|---|---|---|---|---|
| 1 | falls 8.7 m | 2.98 m/s | 8.8 s | - | 8.0 s, locks 1 -> 2, +10 | 3.0 s | 18.0 s (18.0) |
| 2 | falls 8.0 m | 2.34 m/s | 23.4 s | - | 8.0 s, locks 1 -> 2, +10 | 4.5 s | 19.5 s (19.5) |
| 3 | falls 2.2 m | 2.83 m/s | 11.3 s | - | 8.0 s, locks 1 -> 2, +10 | 3.0 s | 18.0 s (18.0) |
| 7 | falls 2.7 m | 2.83 m/s | 11.4 s | - | 8.0 s, locks 1 -> 2, +10 | 6.2 s | 21.3 s (21.2) |
| 13 | falls 0.4 m | 2.63 m/s | 18.0 s | - | 8.0 s, locks 1 -> 2, +10 | 7.4 s | 22.4 s (22.4) |
| 1, pole | falls 8.7 m | 2.94 m/s | 9.0 s | 0.27 s, locks 1 -> 1, no +10 | 8.0 s, locks 1 -> 2, +10 | 3.0 s | 18.0 s (18.0) |

The second lock lands 0.00 m from his feet on every seed.

**cw25:** the pale share is back at 1.00 on every seed. The wait was 0.07 s on seed 7, 0.01-0.02 s on the others, against a limit of 0.43 s.

**cw28:** every rock is hidden at its safe place after the settle (by the game's check) and does not lock. It locks 4 m out to the side after 2.7 s.
- Safe standing cells per seed, CoverRock_Low_B: 4/13, 17/29, 20/33, 2/12, 85/130.
- CoverRock_Low_A: no safe standing cell on seeds 3 and 7 (crouching run).
- Counts for every rock are in each log ("hidden cells with all neighbours hidden too").

## cw25 seed 7 trace: why 0.96 and not 1.00

Each statement is marked **read** (read in code or a log) or **guessed**.

1. **Read** (GATES-2 log, seed 7):
   - `WATCHGAZE Blind -> Returning at 49.25 s`, then `Returning -> Wandering at 49.55 s`: the turn home took **0.30 s**.
   - The check ran on the first frame of Wandering and printed `1.00 -> 0.35 ... back at 0.96`.
2. **Read** (GazeRig.cs:179): `pale = MoveTowards(pale, Blind ? blindPale : 1, dt * 2)`.
   - Outside Blind it climbs to 1 at 2 a second.
   - `blindPale` = 0.35 (WatchGazeSettings.cs, read), the same as the 0.35 the check measured.
3. **Computed from 1 and 2:** from 0.35 to 1.00 at 2 a second takes 0.325 s. After 0.30 s the share is 0.35 + 0.60 = 0.95.
   - The logged 0.96 is that value. I **guess** the last 0.01 is frame timing: the first frame after Blind and the frame of the check.
4. **Read** (GATES-2 logs, the other seeds): their turn home took 0.66-1.97 s, longer than 0.325 s, so they show 1.00. Seed 7 alone ended the turn before the fade did.
5. **Guessed, not traced:** why seed 7's turn home is so short. Probably the wander heading was already near where the light was.
6. **Read** (this run, seed 7):
   - `Blind -> Returning at 49.74 s`, then `-> Wandering at 49.98 s` (0.24 s).
   - The gate then waited **0.07 s** and read 1.00. That is 0.31 s after Blind, matching the 0.325 s fade within a frame or two.

**Conclusion:** the idea was right: the check measured a moment early. The fix is the wait (bounded by the fade time from the game's own `blindPale`). The 0.01 tolerance is unchanged. This is not a game fault.

## Relock rule, Lead ruling 12-25: the gate follows the game

**Ruling:** a relock at any time within the whole wait on the lost spot (`S.lostStayS`, 5 s now, read from the setting) is the same lock: no new count, no +10. A clean loss means the wait ran out and it began to search. Test code only (`CwProbeGaze.cs`); no game change.

| check | old rule | new rule |
|---|---|---|
| quick relock | relock <= 1 s after the loss is the same lock | relock at any time <= `S.lostStayS` after the loss is the same lock: `Locks` unchanged, wanted <= +1; then he sprints again |
| clean loss | state Lost right after the 1 s run-on | the wait ran out: state Searching, `S.lostStayS` after the loss (checked +-0.3 s against the setting) |
| sprints | up to 3, back to back | up to 4; before each new sprint he stands in the light until his stamina is back to 95% (at most 30 s), and every other sprint runs back the way he came, over his packed track |
| the full path | second lock, +10, flash, flash relock | unchanged, still run after the clean loss |
| **come-back case (new)** | none | after the flash relock: he sprints out of the light, stands until 1.2 s after the loss, then walks back to where it lost him. It must lock again between 1 s and `S.lostStayS` after the loss, with `Locks` unchanged and no +10. Up to 3 tries; if it never gets a loss he can walk back from, one FAIL "NOT TESTED: the come-back case" |

Why the come-back case runs at the end: placed straight after the first loss (first version), seed 1's open run was used up by the walk back, and the later sprints kept clipping something solid (relocks at 0.75, 0.76, 1.01 s, all the same lock, correctly). The clean loss and the full path were never reached. At the end of the gate the full path is already done, so the come-back case cannot take it away.

**Red checks** (`-gfBad 3` and `-gfBad 4`, test switches only, as before): one lock count, or +10, added to the come-back reading. Both go red, seed 1:

```
CWPROBE       GFBAD 3: one lock count added to the come-back reading
CWPROBE   FAIL he came back into the light 1.55 s after the loss (he left the pool; the wait on the lost spot is 5.0 s): locked, the same lock, no new count (locks 3 -> 4), no +10 (wanted 58.5 -> 55.4)
CWPROBE       GFBAD 4: +10 added to the come-back reading
CWPROBE   FAIL he came back into the light 1.56 s after the loss (he left the pool; the wait on the lost spot is 5.0 s): locked, the same lock, no new count (locks 3 -> 3), no +10 (wanted 58.5 -> 65.4)
```

**cw24, graphics on, all PASS:**

| seed | clean loss (wait on the spot) | second lock, +10, flash, flash relock | come-back | locks | wanted |
|---|---|---|---|---|---|
| 1 | 5.0 s, then search | ok (flash relock 18.0 s, expected 18.0) | 1.55 s | 3 -> 3 | 58.5 -> 55.4 |
| 2 | 5.0 s | ok | 1.54 s | 3 -> 3 | 61.9 -> 58.8 |
| 3 | 5.0 s | ok | 1.46 s | 3 -> 3 | 60.5 -> 57.6 |
| 7 | 5.0 s | ok | 1.49 s | 3 -> 3 | 59.6 -> 56.6 |
| 13 | 5.0 s | ok | 1.44 s | 3 -> 3 | 55.9 -> 53.0 |

Logs: `runlogs/cw24relock_seed{1,2,3,7,13}_gfx.log`, `runlogs/cw24bad3_seed1_gfx.log`, `runlogs/cw24bad4_seed1_gfx.log`. The come-back lands at about 1.5 s on every seed: he turns at 1.2 s and is back in the pool a few tenths later. The probe does not test a come-back near the 5 s end of the wait.

## The three gates on eb6c80a9f with the relock commit (Lead 12-25)

- **Build:** survival/sleeper-1 @ eb6c80a9f, with the relock commit office/relock-1 @ 1ab6ccb21 on top. The gates are the ones on this page.
- **The set ran on eb6c80a9f, not on e8fe272f2.** Coder 3 pushed e8fe272f2 while the set was running; the Lead ruled to finish on the build it started on. The relock commit merges cleanly into e8fe272f2.
- **Result: 15 of 15 PASS**, windowed with graphics, real keys and mouse only. No failed checks, no exceptions, no crash in any log.

| seed | cw24 | cw25 | cw28 |
|---|---|---|---|
| 1 | PASS, 166 s | PASS, 119 s | PASS, 193 s |
| 2 | PASS, 178 s | PASS, 120 s | PASS, 192 s |
| 3 | PASS, 174 s | PASS, 73 s | PASS, 186 s |
| 7 | PASS, 167 s | PASS, 75 s | PASS, 184 s |
| 13 | PASS, 179 s | PASS, 76 s | PASS, 204 s |

Times are wall time per run. **Weak point:** the late come-back (a relock about 4 s after the loss, inside the 5 s wait) is still not a case of its own. The Lead said to build it only after the snow fix, if there is time.

## Files

- `runlogs/`: trimmed and scrubbed (CWPROBE, WATCHGAZE changes, errors, the renderer line; user paths replaced with `<user>`).
  - **Final:** `cw24|cw25|cw28_seed{1,2,3,7,13}_gfx.log`.
  - **Gate-only commit:** `*gateonly_seed1_gfx.log`.
  - **Bad cases:** `cw24bad1_seed7`, `cw24bad2_seed7`, `cw28bad_seed3`.
  - **Forced quick relock:** `cw24pole_seed1`.
  - **Relock rule 12-25:** `cw24relock_seed*`, `cw24bad3_seed1`, `cw24bad4_seed1`.
  - **eb6c80a9f + relock, 15 runs:** `eb6_cw24|cw25|cw28_seed{1,2,3,7,13}_gfx.log`.
  - **Seed 13 diagnosis:** `cw24noroom_seed13`. This was the probe with the room check turned off and before the step limit, which is why it stuck.
