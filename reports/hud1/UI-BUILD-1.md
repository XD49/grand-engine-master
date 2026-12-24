# UI-BUILD-1: the approved HUD in the sleeper world

Branch `survival/hud-sleeper-1`, made from `survival/sleeper-1` 923aeb373. Pictures: `reports/hud1/sleeper/`. `beside_*` = the game left, the UI Designer's drawing right.
What the test forced is written on every side-by-side and in `reports/hud1/sleeper.txt`.

## Weak points first
1. **When the cold hurts, the frost hides the HUD.** Life, warmth and the cold sign can hardly be read at the one moment they matter (`beside_3_cold_hurting`). The frost is drawn over the HUD; the drawing has no frost. Frost over or under the HUD is not decided, so I did not change it.
2. **No injector on the screen.** The drawing has one at the right. The world has nothing that gives him one, so its box stays away.
3. **Oiled and fed never show.** The signs are built; nothing in this world sets them.
4. **Two plates at a burning fire.** "Lasts the night" and the key prompt stand close together. The drawing shows the words alone.
5. **The words are about the fire he looks at**, within 4.5 m, not the nearest one. They count from now to the end of the night. In the newest stills the start fires say "Will not last the night" at noon and at night too; in an earlier run they said "Lasts the night" at night.
6. **No picture for scrap, core, cloth, powder, coal and some others.** They show their names in the slot.

7. **This branch carries FIRE-STATUS-1 (Coder 5's 956fc5fa8), which has not passed.** No fire that said "Lasts the night" was left alone until dawn, and its count is 14% off (limit 10%). The words can be turned off with one switch (`FireLastSettings.on`). Off or wait: the Lead's call. In my own runs the same laid fire, lit the same way at noon, said "Lasts the night" in four runs and "Will not last the night" in one.
8. **No sleeper still shows these approved parts:** the stamina line, the chosen slot, the red signs other than cold, the build cost, the hold bar, the reload strip. They are shown only in the HUD's own scene (`HudGate.Hud`), not in this world.
9. **The raid still shows no machine that I can name.** 4 are alive, the nearest 20 m off. A small dark shape stands by the snow shelter; it is in the same place in the later pack still, so I do not claim it as one.

10. **Some test keys still work in a play, with Alt held** (the Checker's note; read in the code, not pressed by my check). They are the weather, the clock, start over, save and load (OneRig), the fog, high view, map and new land (TerrainOne), endless ammo and the rush (LoopGun), and the frost's softness (ColdBody). They are behind Alt by an older ruling, not behind F12. The Lead decides.

## What differs from the drawings
- The pack: its words are "Made by hand", "Pack", "Axe", "Bench" and "500 kg"; the drawing has small letters and no "kg". The game also writes what a thing needs. The drawing's plates that explain the signs are not built (UI-PACK-1's extras, not decided).
- The round count has no fine lines through it (the drawing has).
- The light of the chosen slot comes from Art's v02 picture.
- The bench list is a plain plate; no drawing exists.
- The reload strip is mine; no drawing exists.
- The building prompt has no thing to stand beside, so it stands by the aim point.
- The drawings show all eight signs at once on purpose; the game shows only what is true.
- There is no drawing of the raid. It stands beside the locked drawing in fog.

## Gone from the picture
The "feels like" text, the block of key hints, the red bar, the grey slot boxes and the tests' panels. The old code is switched off, not deleted.
Test text, and the test keys that need no Alt, work only after **F12** (the Lead's ruling: one switch, starts off; F12 again hides all of it). The menu "GE/HUD/Test text and test keys in Play" has them on from the start of a Play; it starts unticked. The first version of this page said the ` key brought them back; that was wrong, it was H, and H also brought the old help text.

## Not built, because not decided
The blink in the last ten seconds; good signs fading while he aims; the new too-heavy sign; "Lasts the night if you feed it"; UI-PACK-1's extras.

## Checks
- `HudGate.Sleeper` (new: this world, all stills, one canvas in each): PASSED, 0 errors. Its first run was void: the game had paused itself because its window was not in front.
- `HudGate.Sleeper`: PASSED (`sleeper.txt`). New in it, after the Checker's notes: 35 test and help keys are pressed in the play, without Alt, and none does anything that the check can see: text, a jump over 3 m, the pace of time, the wind, the Watcher, the fog. **It would miss a change of weather, clock, ammo, life or pack;** no text from anyone else in any still; the pack's clicks (made by hand, moved, halved, dropped) pass in **this** world.
- What the new part found first: H, I, Insert, F3 and the Watcher's keys did things in a play. One of my own runs said PASSED while F3 had brought all the old text back; I saw it in the stills. The check now looks at every canvas.
- `LoopTools.SleeperWorldGate`: passed before the merge. **On the merged world it is red on one line, see the last section** (`sleeper_world_gate.txt`).
- `HudGate.Hud` and `HudGate.Top`: PASSED with the new line; their pictures are from these runs.
- The Watcher's light buttons (`WatchBeamTools`): all work with the test switch on.
- The Watcher's own test (`CwProbe -cw5`): every key works with the switch on. **Red, 1 line: a click on its "Watcher" button does not open the sliders.** The same line is red on `survival/sleeper-1` 923aeb373 without my work (its log: `watcher_button_on_923aeb373.txt`). Not fixed; the . key opens the same sliders.
- **An error in the Watcher's light:** Unity logs that the shader `GE/WatchBeamLight` does not suit the batching (`_WbShX`). It is in the logs of the HUD check and of the light's own test, not in the others; an earlier version of this page said every run. My branch does not change that shader. I have no log of it from before my work, so "older than this job" is not proven. Not fixed; it belongs to the light.
- `HudGate.Count`, two scenes (`count_sleeper_playground.txt`, before the notes): one HUD, nobody else draws in both. Red, 2 lines: Survival_Loop without the sleeper's switches has the old body (known). Red, 3 lines: the pack clicks in the playground (likely two packs hear one click; read in the code, not proven).
- Not run: the siege, build, grid and gun scenes. Frame time is not measured in this world.

## The merged world, seed 1 (24 December, 23:41)
This branch with `survival/sleeper-1` at 70c76666c inside it. The merge had no conflicts.
- **Red, not from the HUD:** in the sleeper world check, the rifle is 18 degrees off the view as he starts to walk while aiming (limit 12). Coder 3's own report has the same red line with the same number, from before this merge.
- **Red, old:** the click on the Watcher's test button does not open its sliders. The `.` key does. It was red before this work too.
- The HUD check passed, F12 on and off included (`sleeper.txt`).
- Coder 3's check of the six fixes passed (`merged_fix1_gate.txt`).
- One run of that check hung and was thrown away: the game pauses when its window loses focus. The run that counts has that pause switched off.
