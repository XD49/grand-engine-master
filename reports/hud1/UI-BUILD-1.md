# UI-BUILD-1: the approved HUD in the sleeper world

Branch `survival/hud-sleeper-1`, made from `survival/sleeper-1` 923aeb373. Pictures: `reports/hud1/sleeper/`. `beside_*` = the game left, the UI Designer's drawing right.
What the test forced is written on every side-by-side and in `reports/hud1/sleeper.txt`.

## Weak points first
1. **When the cold hurts, the frost hides the HUD.** Life, warmth and the cold sign can hardly be read at the one moment they matter (`beside_3_cold_hurting`). The frost is drawn over the HUD; the drawing has no frost. Frost over or under the HUD is not decided, so I did not change it.
2. **No injector on the screen.** The drawing has one at the right. The world has nothing that gives him one, so its box stays away.
3. **Oiled and fed never show.** The signs are built; nothing in this world sets them.
4. **Two plates at a burning fire.** "Lasts the night" and the key prompt stand close together. The drawing shows the words alone.
5. **The words are about the fire he looks at**, within 4.5 m, not the nearest one. They count from now to the end of the night: the same start fires say "Will not last the night" at noon and "Lasts the night" in the middle of the night.
6. **No picture for scrap, core, cloth, powder, coal and some others.** They show their names in the slot.

7. **This branch carries FIRE-STATUS-1 (Coder 5's 956fc5fa8), which has not passed.** No fire that said "Lasts the night" was left alone until dawn, and its count is 14% off (limit 10%). The words can be turned off with one switch (`FireLastSettings.on`). Off or wait: the Lead's call.
8. **No sleeper still shows these approved parts:** the stamina line, the chosen slot, the red signs other than cold, the build cost, the hold bar, the reload strip. They are shown only in the HUD's own scene (`HudGate.Hud`), not in this world.

## What differs from the drawings
- The round count has no fine lines through it (the drawing has).
- The light of the chosen slot comes from Art's v02 picture.
- The bench list is a plain plate; no drawing exists.
- The reload strip is mine; no drawing exists.
- The building prompt has no thing to stand beside, so it stands by the aim point.
- The drawings show all eight signs at once on purpose; the game shows only what is true.
- There is no drawing of the raid. It stands beside the locked drawing in fog.

## Gone from the picture
The "feels like" text, the block of key hints, the red bar, the grey slot boxes and the tests' panels. The old code is switched off, not deleted.
Test text and test keys work only when the menu "GE/HUD/Test text and test keys in Play" is ticked. It starts unticked. The first version of this page said the ` key brought them back; that was wrong, it was H, and H also brought the old help text.

## Not built, because not decided
The blink in the last ten seconds; good signs fading while he aims; the new too-heavy sign; "Lasts the night if you feed it"; UI-PACK-1's extras.

## Checks
- `HudGate.Sleeper` (new: this world, all stills, one canvas in each): PASSED, 0 errors. Its first run was void: the game had paused itself because its window was not in front.
- `LoopTools.SleeperWorldGate`: PASSED, 0 errors.
@@CHECKS@@
