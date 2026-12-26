# Check: the rifle's F prompt (Coder 6)

**PASS.** The prompt is drawn in every frame in which F would take the rifle, and in no other. Coder 3 can merge it.

Checked at `82b3feb19` on `survival/hud-rifle-prompt`, one commit on `3c907c0f7`, 26 Dec, park read to add 324: the change, the new check, the four logs and the still. I ran no Unity.

**The change, by reading:**
- Seven lines in `WorldHud.cs`, nothing else in the game. They ask `RifleInReach()`, the same test F itself asks (`CrashWatchPatrol.cs:459`).
- Standing first is right for F: with the rifle in reach, F takes it before the ammo case, and the pack's own F is held back (`FClaimed`).
- During the death line there is no prompt, as before.

**The proof:**
- Red before, seed 1: 807 of 807 frames in reach without it.
- Green after, seeds 1, 2 and 3: missing in 0 of 831, 0 of 982 and 0 of 967 frames. Never drawn out of reach.
- One tap of F takes the rifle, and the prompt is gone.
- The check reads the words on the screen, not the HUD's own state.
- The still `beside_s1.png` shows "F take the rifle" beside the beam and the word RIFLE.

**Notes, none blocking:**
1. While he is within 1.6 m of the rifle, no other prompt is drawn. The left mouse, C and Q still work there. It ends when he takes the rifle.
2. Not tested: with the pack open, or while he drags a tree. By the code the prompt and F agree there too.
3. The red run used the first version of the check, as Coder 6 says. The walking part gives the red line, so it counts.
4. A line in the crash world's own rifle gate is now out of date: `CwProbeRifle.cs:56` says the prompt is not tested because the HUD has none. Coder 3's rerun with a prompt check should replace it.

**Not run:** the whole HUD gate on this commit. Coder 6 says so and has started it.

**For the Lead:** this commit does not hold the axe mend, nor the black and Alt+R mends of my check on `3c907c0f7`. Coder 3 makes those as separate commits.
