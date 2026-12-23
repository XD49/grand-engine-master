# Check: SYS-WATCH-1

**PASS WITH NOTES.** The six decided rules are stated right, but section 2 contradicts rule 5, and three sums need fixing before anyone builds from the page.

Checked: `reports/systems/sys-watch-1/` at `7fa831455` (page version 4 and sheet), the code at `55a991fd8`, and the decision files below.

1. **Section 2 cancels a raid that must still hit home.**
   - Line 53: the assault ends "when its waves are used up, or he is free". Line 59: "When he is free: no new wave comes."
   - Decided: "a raid called at the base still hits the base if he escapes" (`the-watcher-idea`). Lines 11 and 151 say so too.
   - A builder reading section 2 alone would build the opposite. Section 2 needs the home exception.
2. **The wall cover number is wrong for a standing man.**
   - Line 68: a 2.2 m wall hides him "up to about 5 m behind it". At 24°, 5 m is where the shadow meets the ground.
   - A 1.8 m man standing is hidden only to about 0.9 m. Crouched to 1 m, about 2.7 m.
3. **"Not by walking" is wrong on the page's own numbers.**
   - Line 76. The light follows at 2.0 m/s. He walks at about 2.18 m/s on firm snow (live settings).
   - So he walks out of the light in about 2.4 minutes from the middle. In deeper snow he does not.
4. **"A dropped core still draws machines by its warmth, as today" (line 193) is not today's rule.**
   - Today the code makes the dropped core the swarm's target (`SwarmSleeper.cs:104`). Warmth plays no part.
   - It also sits badly with rule 1: after the start, "the core plays no further part".
5. **The flash is narrower than decided, and the page does not say so.**
   - Decided: "for 2 seconds everyone stuns" (`flashbang-escape-idea`).
   - Line 106 stuns only machines within 25 m that see it.
6. **The light goes out for 10 s after a flash, and fades when he is unseen (lines 103, 128).**
   - `the-watcher-idea`: "We only see the light beam of its gaze all the time" and "Always visible: a BRIGHT beam".
   - It may be a fair exception. It is not marked as one, and he is not asked.
7. **Scouts change two older rules without saying so.**
   - 12-19: camp stays calm, the wreck causes the siege. Now firelight seen from 150 m can bring a raid home.
   - First night: "nothing attacks after midnight" (`story-v5-rebel-crash`). The page clears the crash patrol, but not scouts on that night.
8. **Is the home raid real loss?**
   - `enemy-must-be-aggressive`: left unprotected, "the base can be gone in one raid".
   - The page sends about 14 machines, and says it has not checked how much they break (line 221). He is not asked about the size.
9. **The first playground tests only one of the two decided ways out.**
   - Blizzard and trees are cut, so "wanted runs down" is not tested (line 203). The page says so.
   - The pass line (205) does not. A pass there covers way 1 and the flash only.
10. **Stamina is listed as unchecked, but the settings file answers it (line 217).**
    - `MoveSettings.asset`: 100 stamina, 1.667 a second. That is about 60 s of running from full, on flat firm ground, unloaded. The sprint needs 20 s.
    - Load, slope and deep snow shorten it.

**Still the director's:** fire out no longer stops the raid. The raid he liked stops when the fire goes out. The page asks this as question 1 and lists it as the first con.

Matches: wave tables (9 waves and 84 machines, 14 and 135, recomputed), sprint and machine speeds, 17 s to outrun the light, 7 s after a flash, 1 core = about 4 flashbangs, last blast, one named part per enemy, no gauge or dial, mark as fallback only, cons first.
