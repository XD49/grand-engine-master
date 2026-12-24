# Check: SYS-FINDS-2, the wood in the small wreck

**PASS WITH NOTES.** The wood count holds, and the rifle reading is right. The matches and kindling for two fires are not on the page.

Checked at `b583b4e83`: the page, the sheet, the sums and the gun code on `origin/survival/one-1`. I ran `wood2.py` and `more.py` again: all the same. Nothing was played.

1. **Two fires need two matches and two lots of kindling. The page does not name them.**
   - SYS-FINDS-1 puts 2 matches and "a handful of kindling" in the wreck.
   - If he uses all the kindling on the first fire, the second fire at 20:00 may not catch. Nobody counted that.
2. **The page does not say that it replaces the places in SYS-FINDS-1.** There 4 pieces lie inside and 4 outside at the broken end. Here all 10 are inside. Art and the Coder need one list.
3. **"15 loose pieces also works" fits the worst case exactly** (line 74). Seed 3 needs 15 in the worst wind. There is nothing left over.

**Holds up:**
- 10 pieces lit on arrival kill on seeds 1 and 3. Two on arrival and eight at 20:00 live all 12 nights.
- 6 at dark die beside the fire on seed 1 in the worst wind. My own sum says the same, with half an hour between us.
- The page uses Art's new door numbers.
- **Rifle only:** `LoopGun.cs` line 417 changes any other gun back every frame, and line 418 blocks the keys. `CrashWatchPatrol.cs` lines 147 and 151 switch it on. The pistol has 14 shots, and its own note says 2 hits for a plain dummy.

**For the Lead:** your position was "gun yes if it exists". It exists in the playground only. Systems now says later.

**Not proved:** whether 8 pieces fit under the bed, and whether a player reads "loose" and "tied" as "now" and "later". The page says both.
