# Check: BUILD-1, the sleeper world in a normal build (Coder 2)

**PASS WITH NOTES.** The build runs without errors in the logs, and what the old build lost is back. Feeding a fire has not worked once in the tester's hands, and nobody knows why.

Checked at `f592ded9f` (`survival/build-1`, on `498873ce1`), 25 Dec: the page, the code and project settings, the player logs, the tester's facts, all 8 picture sheets. I ran no build.

1. **All 11 wood trips failed to feed the hull fire** (9 at night, 2 at noon), and the fire died. The tester stands at his own hull place, looks at the fire for 1.6 s and calls the game's own `SetDown`. The game each time laid the wood beside the fire. The page says it was not fed, but gives no cause. It is the same in the editor, so the build did not cause it. It is either the tester's aim or a fault in the game. The first night hangs on this fire, so it needs an answer.
2. **No picture shows wood in the Watcher's light.** In the two beam pictures only 8 and 15 pixels are wood. The four "0 pixels changed" places were taken with the Watcher wandering, so his light was off. The change touches only his light's passes. So "as before" in his light rests on the code, not on a picture.
3. **The build's guard is narrower than the page says.** "A new name or keyword without a row stops the build" is true for one name or one keyword written in the code. It does not check combinations. A see-through URP Lit that also glows would pass the guard and could still draw wrong. No such material was alive in the walk.
4. **The black ground by the wreck at noon** is plain in `2_rifle.jpg`. The page says the editor has it too, but shows no editor picture. It has no owner.
5. **Small: the label on `7_editor_wood.jpg` is wrong.** It says "HUD hidden" and the HUD is in the picture. The measuring was done with it hidden.

**Holds up:**
- 0 errors and 0 exceptions in all three player logs: 10.9 min at night with 16 locks, 2.9 min at noon with 2 locks, and the plain build.
- The beam still lights him, and his shadow falls on the snow, at noon and at 21:39.
- The old build lost 2 of 24 shader names and threw 4,963 errors. The new one misses none.
- Fire, fog, bloom, falling snow, wood and rifle are back in the pictures. The bloom and tone curve sets are in the build's list.
- The wood's layer: 0 of 2,073,600 pixels changed at the four places. The log has a fifth clean place, the pile at noon, which the page leaves out.
- `BuildStart.cs` throws the same four switches as the Play menu, and the guard compares the two lists.
- `WoodDraw.cs` changed only by the granted layer, with a name for it.

**Not proved (the page says so):** a person walking in the plain build, a raid at a camp, a saved game, other seeds and laptops, the 138 missing-set lines being harmless.

**For the Lead:** who finds out why the wood does not land on the fire, and who owns the black ground?
