# Check: SYS-FINDS-2 version 4, ten pieces with the new wind, and the light gun

**PASS WITH NOTES.** Every night and every gun number on the page repeats.

Checked at `248da8c67`: the page, the sheet, `tall.py` and `gun.py` run again in a copy. Nothing was played.

**Closed at `c3a860be5`: notes 1 and 2.** `tall.py` makes the day lines now and repeats fully. Page and sheet both say 80 m. Note 3 is marked open for the Lead.

**The new count, if he misses the four pieces outside:** it repeats. The page first gave only the second fire lit at 20:00. Since `aa0f31ff9` it has the milder 21:00 row too, and both rows match the output:

| 2 pieces, then 4, on the bed | Dies, usual wind side | Dies, worst wind side |
|---|---|---|
| Lit at 20:00 | 9 of 15 worlds | 15 of 15 |
| Lit at 21:00 | 0 of 15 | 12 of 15 |

1. **"By day the wreck needs no fire" has no script.** The three lines for 19:00 and 20:00 stand at the end of `tall_out.txt`, but `tall.py` does not make them, and no other file in the folder does. The page needs them for a claim.
2. **The page and the sheet give a different height for "tight".** The page says from about 80 m he needs a fire by day too. The sheet says ten get tight at 95 m or more.
3. **The wood places differ from the Lead's last order.** Here all ten lie inside, 2 loose and 8 tied. The park note (add 84) tells Art 2 loose, 4 under the bed and 4 outside. The Lead must settle it.

**Holds up:**
- 10 lit on arrival: dead on seeds 1 and 3, alive on seed 2. The new wind gives 8 to 97 minutes more.
- 2 and then 8 at 20:00 or 21:00: alive on seeds 1 to 3 and on all 15 worlds, with 100 health.
- At 95 and 110 m ten at 20:00 kill him.
- The gun table, and 46, 3 and 0 in a hundred at 7 of 10 hits.
- The page says plainly that the pistol is its own reading of "light gun", and that the split and the 20 damage are proposals.

**For the Lead:** the question to the director is one shot or two for a small machine.

**Not proved:** arrival at 80 to 110 m, shots a second, and the pistol in the crash world. The page says all three.

---

## Older check: version 3

### Check: SYS-FINDS-2 version 3, the wood in the small wreck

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
