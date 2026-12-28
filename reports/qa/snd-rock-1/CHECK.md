# Check: SND-ROCK-1, walking on rock and hands on rock

**PASS WITH NOTES.** The clips are fine. The wiring list leaves out code that is missing today. Add notes 1 to 5 before a coder starts.

Checked at `6383460ba`: the page, all 31 clips and the demo by meter, all nine Freesound pages, and the code on `survival/one-1`. I cannot listen.

1. **A landing on a placed rock plays the wood sound today.** `FallHurt.OnBuilt` calls anything 0.2 m or more above the ground "built", and then plays `fall_land_thud_wood`. A cover rock is such a thing. The page does not mention it.
2. **`fall_land_thud_rock` is not in the game.** Rule 6 says it "plays instead" when the landing hurts. `FallHurt` knows only wood and snow, and the clip is not in the game's sound folder.
3. **An unhurt landing already has a sound.** From a 1 m drop, `FallHurt` plays the wood or snow thud at 0.8. `rock_jump_land` must replace it, or both play. The page does not say so.
4. **`climb_catch` is not in the game either.** Rule 4 chooses between it and `rock_ledge_catch`. No code calls it, and the clip is not in the game's sound folder.
5. **The "Carries" distances cannot be set today.** `Sfx` uses 45 m for every sound. The page asks for 8 to 30 m and does not list this as new code.
6. **`rock_slip`: the code does have a slide.** The page says "I know of none today". `MoveBody.Sliding` is true when the ground is too steep to stand on. It is a real slide, not a foot that slips and holds, so the coder must know which is meant.
7. **`rock_hand_rest` needs a crouch.** I found crouching in the climbing code only, none for a man on the ground.

Holds up:
- 31 clips. Length, peak and loudness match the table for all. The demo is 35 s.
- `WalkPlayFeel.Under()` never says rock, and the names fit `"footstep_" + kind`, as the page says.
- `MoveAct` does play `footstep_packed` at the end of the ledge climb.
- My own wind sum agrees that bare rock steps nearly vanish in a blizzard.
- All nine sources are Creative Commons 0. The gravel under scuffs and slips is stated.

For the director: listen to `demo_rock.wav` (35 s). Nobody has.
