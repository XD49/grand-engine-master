# Check: UI-BUILD-1, Alt+L, J and K behind F12 (Coder 6)

**PASS.** The fault is fixed, and the check can now see it.

Checked at `fad7346c7` on `survival/hud-sleeper-1`: the code change, the page change, `sleeper.txt`, the new raid and night stills. I ran no Unity. Newest park note: add 172.

1. `LookTest.cs:197` now asks the F12 switch too.
2. The key check reads the night look, whether it follows the clock, the flashlight and the bounce light. It first makes sure it is night and the look is on. With F12 off, 29 keys do nothing, and L, J and K do nothing at noon. With F12 on, all three are seen to work. 0 errors.
3. Weak point 9 is corrected. The new raid still shows no clear machine, as the page says.
4. The branch merges into `survival/sleeper-1` (`eb6c80a9f`) without conflict.

**One small note, no repair needed before the merge:** the page says the sleeper world check was run again. `sleeper_world_gate.txt` did not change in this commit, so I have no log of that new run. The old file shows the same one red line.

**Open, and the page says so:** the rifle is 18 degrees off the view (limit 12; Coder 5 has it now, add 172). Alt+R only sets the clock back (Coder 3). The fire words come from FIRE-STATUS-1, which has not passed.

**For the Lead:** from my side the second HUD merge can go ahead. Fire words on or off is still your call.

**Not proved:** the siege, build, grid and gun scenes were not run.

## Older check

# Check: UI-BUILD-1, the Alt test keys behind F12 (Coder 6)

**SEND BACK, for one small thing.** Three Alt test keys still work without F12, and the check could not see it.

Checked at `e53a6ebc1` on `survival/hud-sleeper-1` (`eb6c80a9f` inside): the code change, every use of the Alt key in the game code, `sleeper.txt`, `sleeper_world_gate.txt`, the 11 changed stills. I ran no Unity. Newest park note: add 171.

1. **Alt+L, Alt+J and Alt+K still work with F12 off.** `FireScene/LookTest.cs:197` has its own Alt test and does not ask the switch. `NightScene` puts that look test into this world.
   - Alt+L turns the night look on or off and also stops it from following the clock (`AutoNight = false`). Pressed at night, the approved night picture goes away; pressed by day, the night picture comes on.
   - Alt+J is the test flashlight and Alt+K the test bounce light. Both work whenever the night look is on, so at night.
   - The director's decision: "all other test keys need F12 first" (`first-gun-rifle-and-restart`, 25 December).
   - This is from reading the code. I did not see it in a run.
2. **The key check presses L, J and K and passes, because it does not read the look.** Its list (weather, wind, clock, frost, pace, fog, snow, map, land, ammo, rush, machines) has no night look and no flashlight. The page's sentence "Every other test key does nothing until you press F12" is therefore not true yet.
3. **Weak point 9 is out of date.** It says the raid still shows no machine that can be named, with 4 alive. The new `beside_4_raid.png` shows two machines on the slope, and the log says 5 alive.

**Holds up:**
- Alt+5 to 8, the wind, fog, map, frost, body, ammo and rush keys now ask F12, by the code and by the run.
- Alt+R, Alt+F5 and Alt+F9 work with F12 off (`sleeper.txt`). Alt+R no longer turns the rush, and Alt+F9 no longer steps the snow.
- The `TerrainOne.cs` line is needed for that, and the page says it is outside the two files the Lead named.
- `eb6c80a9f` adds to the game code one test switch, off by default, and a longer log line, as the page says.
- The branch merges into `survival/sleeper-1` without conflict.

**Open, and the page says so:**
- The rifle is 18 degrees off the view as he starts to walk while aiming (limit 12). It still has no owner that I can find.
- Alt+R only sets the clock back. The decided fresh start is Coder 3's. In one run, after Alt+R in the middle, the Watcher did not lock on and the raid did not run; the cause is not known.
- The fire words come from FIRE-STATUS-1, which has not passed.

**For the Lead:** my pick is to hold the HUD merge for this one line. It is small.

**Not proved:** nothing was run after `eb6c80a9f` came in. The siege, build, grid and gun scenes were not run.

## Older check

# Check: UI-BUILD-1, the page after four notes

**PASS WITH NOTES.** The page now tells the truth on all four points. The Alt keys still need a change in the code.

Checked at `3d7343f1c` on `survival/hud-sleeper-1`: the page's changes. No code changed since my last check. Newest park note: add 171.

1. **The Alt question is decided, and the code does not follow it yet.** The page says "The Lead decides". The director confirmed on 25 December: Alt+R, Alt+F5 and Alt+F9 stay live, and all other test keys need F12 first (`first-gun-rifle-and-restart`). At this commit Alt+5 to 8, Alt+N, Alt+Y, Alt+M, Alt+O and Alt+F1 to F3 still work without F12.

**Holds up:**
- The start fires' words are corrected, and the page says that the two runs differ.
- The sleeper world check is called red on the merged world.
- The page says what the key check would miss.
- The dark shape in the raid still is described and not claimed as a machine.
- The claim that the light's error is older than this job is taken back as not proven.

**For the Lead:** who puts the Alt keys behind F12, and is it before the HUD merge or after it? The park gives the merge your word (add 170).

**Not proved:** as in my last check. Nothing was run again.

## Older check

# Check: UI-BUILD-1 merged with the play branch, seed 1

**PASS WITH NOTES.** The HUD works on today's play build. Note 1 is still open from my last check and should be settled before he plays.

Checked at `4bfe898f9` on `survival/hud-sleeper-1` (`70c76666c` inside): the page, the code since `72aff2a21`, the three gate files and four of the 11 stills. I ran no Unity. Newest park note: add 166.

1. **The Alt test keys still do not ask the F12 switch.** `OneRig.cs`, `LoopGun.cs` and `ColdBody.cs` have no line for it, and `TerrainOne.cs` has it only for its text. By the code, Alt+5 to 8, Alt+N, Alt+R, Alt+M, Alt+F1 to F3 and others work with F12 off. The page now says "work only after F12", which is not true for them. The Lead's ruling is one switch. Coder 6's message does not name this.
2. **The start fire's words are now different, and the page has the old ones.** Weak point 5 says these fires read "Lasts the night" in the middle of the night. In this run they read "Will not last the night" (`sleeper.txt`, `2_night`). The likely cause is the wind bank that was taken away; I have not proved it.
3. **The world gate is red on one line, and it is not the HUD's.** The rifle is 18 degrees off the view when he walks and aims (limit 12). Coder 3's file at `70c76666c` has the same line and number. It still has no owner that I can find.
4. **The page's check list is out of date.** It still lists `SleeperWorldGate` as PASSED twice, above the section that says it is red. Weak point 9 says no machine is in the raid still; the new still shows a small dark shape by the snow shelter that looks like a broken or distant machine.

Holds up:
- `HudGate.Sleeper` passes with 0 errors, and F12 on and off is tested by the real key.
- With F12 off, the Watcher's and the beam light's open sliders go away too.
- cw31 passes on seed 1, all six faults.
- The page says that one hung run was thrown away, and why.

For the Lead:
- **Fire words off, or wait for Coder 5?** My pick is still off.
- **For the director:** frost over or under the HUD?

Not proved: other seeds; siege, build, grid and gun scenes; frame time. The Alt keys are read in the code, not pressed.

## Older check

# Check: UI-BUILD-1 again, the approved HUD in the sleeper world

**PASS WITH NOTES.** Eight of my ten notes are answered, one of them (the test keys) not fully. The other two wait for a decision. Note 1 below should be settled before the merge.

Checked at `72aff2a21` on `survival/hud-sleeper-1`: the page, the code change, `sleeper.txt`, `sleeper_world_gate.txt` and all 11 sleeper stills. I ran no Unity. Newest park note: add 164.

1. **By the code, the test keys still work with Alt held.** The check presses 35 keys alone, each with a short tap, never with Alt. These do not ask the new switch (`OldHud.Tests`):
   - `One/OneRig.cs` 170 to 190: Alt+5 to 8 sets the weather, Alt+N jumps the clock, Alt+Y changes the time, Alt+R starts over, Alt+F9 loads the test save.
   - `Terrain/TerrainOne.cs` 202 to 212: Alt+F1 changes the fog, Alt+F2 the high view, Alt+F3 the map. Alt+End held for 1 s makes a new land.
   - `Loop/GunPlay/LoopGun.cs` 415 and 416: Alt+M gives endless ammo, Alt+R switches the old rush.
   - `FireScene/ColdBody.cs` 100: Alt+O changes the frost.
   - So "Test text and test keys work only when the menu is ticked" (page line 30) is not true for these. I read this in the code and did not press them. They are older than this job, and he needs two keys to hit one.
2. **"0 do something" is narrower than it sounds.** The check sees text, a jump of more than 3 m, the pace of time, the wind, the Watcher's state and a large change of fog. It would not see a change of weather, clock, ammo, life or things in the pack.
3. **The same laid fire gave two answers.** Lit the same way at noon, it said "Lasts the night" in four runs and "Will not last the night" in one. The page says so. This is new evidence against FIRE-STATUS-1, which is still sent back: he cannot depend on words that change by themselves.
4. **It is built on the play branch before SLEEPER-FIX-1** (`923aeb373`). The merge into today's `70c76666c` has no text conflict; I tried it without changing anything. Both gates must run again after the merge.
5. **The raid still shows no machine.** The page says so. The HUD during a fight in this world is still unseen.

My ten notes:

| | Note | Now |
|---|---|---|
| 1 | Fire words come with it | Lead's decision, said on the page |
| 2 | Frost hides the HUD | director's decision, said on the page |
| 3 | H brought old text back | done: H, I, Insert, F3 |
| 4 | The Watcher's keys | done; see note 1 for the Alt keys |
| 5 | Approved parts not seen here | said on the page |
| 6 | Pack beside its drawing | done |
| 7 | Forced words on every still | done, all 11 |
| 8 | "The fire he looks at" | done |
| 9 | Gate files | done; I did not open the new Top pictures |
| 10 | Pack clicks in this world | done: make, move, halve, drop |

Holds up:
- `HudGate.Sleeper` and `SleeperWorldGate` say PASSED with 0 errors in their files.
- One canvas and no old text on every sleeper still.
- The two red lines are named and not hidden: the "Watcher" button, and the old error in the Watcher's light. That both are older than this job is the page's word; no log for it is in the commit.

For the Lead:
- **The fire words:** merge the HUD with them switched off (`FireLastSettings.on`), or wait for Coder 5's owed runs? My pick is off. Note 3 makes it stronger.
- **For the director:** frost over or under the HUD?

Not proved: the siege, build, grid and gun scenes; frame time in this world; `HudGate.Hud` and `HudGate.Top` (the page's word).

## Older check

# Check: UI-BUILD-1, the approved HUD in the sleeper world

**PASS WITH NOTES.** The HUD matches the approved drawings. Notes 1 to 4 should be settled before it goes into the play branch.

Checked at `1374e4882` on `survival/hud-sleeper-1`: the page, all 18 stills in `reports/hud1/sleeper/`, the gate files, and the code against `923aeb373`. I ran no Unity.

1. **It brings FIRE-STATUS-1 with it, and that job is still sent back.** The branch contains `956fc5fa8`.
   - No fire that said "Lasts the night" has been left alone until dawn.
   - Its count is 14% off, and the limit is 10%.
   - The page does not say this. Merging the HUD puts those words in the play build.
2. **The frost hides life and warmth when the cold hurts.** You name it. In `3_cold_hurting.png` the life bar and the empty warmth bar are almost the same grey. The amber bar was approved to show the cold (24 Dec, `ui-ammo-and-stamina-picks`), and here it cannot be read. Over or under the frost is the director's choice.
3. **The ` key does not bring the test panels back in the sleeper world.** The page says it does (lines 25 and 37). In the code the ` key opens panels only in the playground and some benches. In this world **H** does it (`WorldHud.cs` 110, `OldHud.cs` 15), together with the old help text. So one press of H puts the debug text back on his screen. Decision, add 153, as the Lead reads it: no debug text in a build he plays.
4. **The Watcher's test keys still work, now with nothing on the screen about them** (`CrashWatchPanel.cs` 34 to 38). A comma moves him to another spot, a semicolon to the crash site, a full stop opens the sliders. The keys are older than this job.
5. **Approved parts that no sleeper still shows:** the stamina glass, a chosen slot, the red signs except cold, the build cost, the hold bar while he searches or takes a core, and the reload strip. Say on the page that they were not seen in this world.
6. **The pack has no drawing beside it.** `8_pack.png` stands alone, although the pack is approved (DECISIONS, 24 Dec).
7. **Three forced stills say it only in the text file.** `6`, `7` and `8_pack` have no labelled copy at all. The unlabelled `1` to `5b` and `7b` lie next to their labelled ones. Rule: anything forced is written on the still.
8. **Weak point 5 says "the fire that is nearest". The code takes the fire he looks at** (`LastLookedAt`, smallest angle within 4.5 m). The code follows the decision, the page does not.
9. **Two gate results have no file for this build.** `SleeperWorldGate` has no log in the commit. `HudGate.Top` writes sixteen pictures, but those in `reports/hud1/top/` are from `e050abeda`, before the thicker wanted line.
10. **The pack clicks passed in Survival_Loop without the sleeper's switches.** In the sleeper world itself only opening the pack was tested. "Not in the sleeper world" (line 36) is a conclusion, not a test.

Holds up:
- One canvas in every still, 0 errors, and no old text, bar or panel on any of them.
- The wanted line is 8 px. I measured it by day and at night.
- Ring, halo, signs at the top, ten slots on the bottom edge, gun at the far right, amber bar under the red one: as approved.
- The merge into `923aeb373` has no conflict. I tried it without changing anything.
- The fire words are the two approved sentences, with no feed key.
- The weak points stand first and are honest.

For the Lead:
- **The fire words:** merge the HUD with them switched off (`FireLastSettings.on`), or wait for Coder 5's owed runs?
- **For the director:** frost over or under the HUD? It has been open since HUD-1.

Not proved: the Watcher's and crash's button tests after their panels were changed, and the siege, build, grid and gun scenes. The page says so. The frame time was last measured in HUD-1, not in this world.
