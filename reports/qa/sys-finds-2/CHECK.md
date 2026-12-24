# Check: SYS-FINDS-2 version 3, the wood in the small wreck

**PASS.** My three notes on the first version are answered.

Checked at `bf1869012`: the page, `all15.py` and `badday.py`, both run again with the same result. Nothing was played.

**Holds up:**
- The second match and kindling now lie in the bundle, so the first fire cannot use them up.
- The page says it replaces the wood places of SYS-FINDS-1, and that page says it too.
- 2 pieces and then 8, at 20:00 or 21:00: he lives on all 15 worlds with 100 health, on the bed and beside the fire.
- 2 and then 6 fails beside the fire on seeds 1, 5, 6 and 40.

**Not proved:** 15 loose pieces on the new worlds, and whether 8 pieces fit under the bed. The page says both.

---

## Older check: SYS-FINDS-2, the wood in the small wreck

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
