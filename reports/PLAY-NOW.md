# PLAY NOW

Updated Thu 10 Dec 2026 by the Lead.

## 1. The fire-only build (the last build of the old game)

Commit: the trunk tip (`origin/explore/frontier-ring1`), which holds coder3/zero-1 27bd1067.
In `GrandEngine/Assets/_Game/Resources/Data/knobs.csv` set ONE line to 1 (local only, do not commit):

    ring1_fire_only 1

Delete the old save first. Open the Graybox scene and press Play.
You wake by a dying fire. Sticks come from log piles and trees, by hand. There are no enemies, no ore, no crafting and no build view.
Passed the test suite (634 passed, 0 failed, 1 skipped) and one scripted run of 8 game minutes with no errors. Not played by hand.
Not proven: the far shapes in the fog (wreck, mast, tower, night lamp) may not be visible; look for them.

## 2. The new clean valley (start of the rebuild)

Same commit. Open the scene `Assets/_Survival/Scenes/Survival_Valley` and press Play.
WASD, Shift to sprint, click to lock the mouse, Esc to free it. It is only the ground and a walker so far.

## 3. The old full game

Tag `old-game-ring1`. Knob set as before: ring1_start_zero, ring1_hud_lean, ring1_art_props, ring1_art_base, ring1_sled_window, ring1_gather_on, ring1_campfire_on, ring1_weather_on, ring1_look_v2, ring1_sleep_night, ring1_sleep_factory, ring1_turret_on.
