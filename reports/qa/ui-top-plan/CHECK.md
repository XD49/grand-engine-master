# Check: Coder 6's plan for the top of the HUD (UI-TOP-3 in the game)

**PASS WITH NOTES.** Step 1 can start. Use the newest build sheet.

Checked: `UI-TOP_coder6_plan.md` in the shared notes, against UI-TOP-BUILD-1 at `274b2abfa`, SYS-STATE-1, and the code on `claude/coder6-freeclimb-0f9443` (`0d9f5e2b2`).

1. **Build from `274b2abfa`.** It landed three minutes before the plan was saved, and the plan does not name it. New in it: the HUD never darkens the world, the rail is 6 px, and all wind blocks are grey in shelter.
2. **The colour problem is wider than the halo.** The project is in linear colour (`ProjectSettings.asset` line 49). Every half-transparent sprite blends differently, not only the shade and the rays. The sheet asks to be told: tell the UI Designer.
3. **"The clock goes" must mean only the fed clock.** The sheet keeps the injector's clock and its number.
4. **Wind direction:** the sheet needs the side the wind comes from, which is the game's wind turned by 180 degrees. The plan does not name it. Its step 2 check (camera turned) would catch it.

5. **The stamina glass must also show on the ground** (added after the first version of this check).
   - Decided 24 Dec, card sys-state-1: the out-of-breath sign goes, and the glass shows on the ground too.
   - The plan keeps "the glass only while climbing". That was the older state.
   - My first version called that right. That was my mistake.
   - The other three questions of SYS-STATE-1 are decided too, all as Systems proposed.

Holds up:
- Values nobody gives yet: wanted, locked on, blind, oiled, on fire. The list agrees with the sheet. Not drawing them is right.
- Felt temperature and open wind exist: `WalkerEnv.cs` lines 18 and 23.
- The blink in the last ten seconds and the fading good signs are not decided. Leaving them out is right.
- The sign list as data and the shade as its own part are right: both are still open with the director.
- No out-of-breath sign: decided.

For the Lead: Coder 6's question, whether the ring shows in the Playground.
