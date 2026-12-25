# Check: BUILD-1 follow-ups, survival/build-1 (Coder 2)

**PASS WITH NOTES.** The game code may go to Coder 3. "Feeding a fire works, 9 of 9" is not what the runs show: only the first trip of each run fed new wood.

Checked at `2ac1b7c95`, 25 Dec, park read to add 262: the page, the code change since `f592ded9f`, the new facts, the player log, pictures 9 to 12. I ran no build.

1. **Trips 2, 3 and 4 fed no new wood.** They took the first stick back out of the hull fire and laid it in again.
   - The tester always takes the first free piece of the pile's list (`BuildWalk.cs`, `PileWood.FirstOrDefault`). The stick from trip 1 stays first in that list.
   - It takes it with `TakeIntoHand` (`WoodFireHold.cs:173`), which has no reach limit. So it pulls the stick out of the fire while it stands at the pile.
   - `player_w3_night.txt` lines 189 to 279: trip 1 "took the stick", 0.14 kg, 7 pieces near. Trips 2, 3 and 4 "took the burning stick out", 0.08, 0.04 and 0.04 kg, 2 pieces near.
2. **So the counts are smaller than the page says.** New wood was fed 3 times in the build (three runs), and 4 times in the editor (four runs), not 9 and 8. The other runs have no player log on the page. The same code ran in them.
3. **"The stick caught" is not shown after trip 1.** That stick was already burning in his hand. The test also counts an ember as burning (`AnyHot`).
4. **The trip table cannot be read as "what one stick adds" after trip 1.** In trip 2 the 44 s is the fire with its own stick taken away, and the 92 s is the same stick put back. Trip 1 stands: 140 s to 180 s with a new stick.
5. **"One stick a trip is too little" does not follow (weak point 2).** The hull fire got one new stick in the whole night.
6. **The missing words in trips 3 and 4 came up in this same false case.** The stick had just been taken out, and the log says "the fire is down to embers: feed it" before both trips. The code shows no words for a fire under 0.5 kW (`WoodFireLast.cs`, `fireKw`). The page's kW is a sum over the two first pieces, not the number that rule reads. This may be the cause; it is not proved.
7. **Feeding a low fire with new wood was not tested.** The only new wood went on at 7.7 kW and above.

**Holds up:**
- The cause of the 11 old misses: the fixed 40 degree look. The rule in the code needs the crosshair near a burning fire, and trip 1 now works in all seven runs.
- Wood in the Watcher's light: 0 pixels apart, day and night, as in `p_noon3.txt` and `p_night3.txt`. The page says itself what the movement could hide. In pictures 9 and 10 I see no difference.
- The committed `BatchLayer` is a constant.
- The play log line and the WoodDraw comment are the only changes to game code since the last check.
- `Sprites/Default`, the shader of the rifle's beam (add 260), is already in the build's list (`BuildKeep.cs:38`).
- The 138 lines and the forest test's times agree with their files. The Lead's new limit of 0.45 ms is above all seven optimised runs of today's and the first code (highest 0.395).
- The black ground is in the editor and in the build (`12_ground_noon.jpg`).
- My other notes from `f592ded9f` are answered.

**Not proved:** that a build writes the play log in the new folder ("seen in both kinds of run" has no log line or file). The rifle's beam in a build: it came after this branch was cut (`498873ce1`).

**For the Lead:** add 262 takes "9 of 9" as proof that feeding works. The proof is 3 of 3 in the build, at a strong fire. The hunt for the missing words should start from a true case: new wood, a low fire.

**SNOW-EDGE-2 at `99f407ec5`: PASS.** All seven notes are worked in. I compared the new files `checks.txt` (266 of 267 tests, two gates passed) and `build_first_broken.txt` (98,186 exceptions) with the page.

---

## Older check

### Check: BUILD-1, the sleeper world in a normal build (Coder 2)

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
