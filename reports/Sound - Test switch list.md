# Sound: test switch list (for the Coder, task #25)

The director approved the loudness rule ("I like the mix") and wants to try the new sounds in the game before choosing between their recorded sounds (set A) and ours (set B). Nothing is deleted; both sets stay.

## The switch
- One setting, **Sound set: Recorded (A) / Engine (B)**, changeable in play with a key (for example F9) and shown on screen for 2 s, so the director can flip during a shift streak and compare.
- Default A (today's sound). Remember the choice between sessions.
- Set B files: `ArtSource/Sound/RewardSet-engine/` (4 WAVs, README with the replacement table). Copy into `Resources/Sfx_engine/` with the same names. Same volumes as the old ones.

## 1. Reward set (first, ready now)
| Event | Set A (today) | Set B (new file) |
|---|---|---|
| Good shift | bang + `bell` | bang + `bell.wav` from the engine set (steel clang) |
| Perfect shift | bang + `bonus-2` or `bonus-3`, pitched a semitone per perfect | same code, `bonus-2.wav` / `bonus-3.wav` from the engine set |
| Missed shift | `fail` | `fail.wav` from the engine set |
Not switched (same in both): gear-1..3, relay ticks, the code's bang.

## 2. Loudness mix (test it too, ready as a setting)
A second toggle, **Mix: old / new**, so the director can hear the approved ladder against today's levels. New mix, relative to ignition = 0 dB: idle about -18, running about -14, gun and enemies about -8, strikes and meltdown up to +2, factory hum about -18 and ducked 8 dB in a fight, UI about -14. If the exact numbers are awkward in code, expose three sliders instead: Engine, Combat, Factory.
Reference: `ArtSource/Board/Sound/snd-rule_loudness_demo.mp3` shows the target feel.

## 3. Engine-cold cue (new, small, needs code)
When the engine stalls or dies, the director wants it heard at once. Needed: stop the engine and factory hum with a quick fall in pitch, then play a cough. I will make the cough and ticks as set B-style files; ask me when you reach it.

## 4. Next in line for A/B once they exist (not ready yet)
Gun shot, hit and death splats, Brute groan, raid tell, strike. For these the choice is "none or placeholder" vs ours; they come from the loop sound list section 9 build order.

## Test rules
- Flipping the switch never restarts the game or reloads the scene.
- Log which set was active in the playtest telemetry, so playtest notes say what was heard.
- The 7 recorded files stay in set A and remain marked UNKNOWN in the licence log until the licence file is logged.
