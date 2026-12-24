# Check: coal and pickaxe after the director's yes

**PASS WITH ONE NOTE.** Checked at `7a2673711`: the changed lines of SYS-PRICE-1, SYS-DEMAND-1, SYS-VEHICLE-1, VEHICLE-QUESTIONS-1 and SYS-COAL-2.

- A crate for three nights, and one machine part in the pickaxe, are in all of them.
- The old "comfort only" is marked as replaced in the text of SYS-VEHICLE-1, but not on its sheet.
- The page says that the machine part is not an item in the game yet, and that the pickaxe now waits for a fight.

1. **SYS-VEHICLE-1's cold for riding is an old number.** The page now says so itself: -4 instead of -6, not counted again. Do not use its 700 m on an open sled.

**Closed at `4d8e9ff9f`:** counted again from -6, and the sums repeat. In made clothes he shivers after 430 m on an open sled and is dead after 1.3 km. The page now says that the open sled needs a heater for the road between two bases.

The Hauler holds too: with its heater it never shivers with 4 logs, and after 3.2 km when empty.

**Still open, found at `4d8e9ff9f`. I missed it in my first read, when I opened no sheet:** the last line under "Decided" on `SYS-VEHICLE-1_sheet.png` still says "Fires at home may burn coal, as a comfort only". The director decided three nights a crate. The same sheet says "Coal: 3 nights a crate" further up.

**In another department:** UI-BENCH-1 (line 51) still calls the pickaxe not decided, with 4 metal and 2 sticks.

---

## Older check: the notes at `69e0f4cd3`

### Check: SYS-PRICE-1 again, the notes

**PASS.** The three notes are in.

Checked at `69e0f4cd3`: the changed lines of the page.

- Cloth on the first evening is 2 for the careful player and 1 for the greedy one.
- The reeds and the powder are marked as your own plan, not measured.
- The pickaxe recipe waits for the director's yes.

---

## Older check: SYS-PRICE-1, the bench's first prices

**PASS WITH NOTES.** The prices and what is in the game are right. One amount in the first-day table is wrong for the careful player.

Checked at `8a69c09b3`: the page, the sheet, and the code at `1e017d397`. No sums script comes with it.

1. **Cloth on the first evening is 2 for the careful player, not 1.** SYS-WRECK-1 line 71 gives one cloth in the hold, and line 74 gives one from the pilot. The careful player gets both. Only the greedy one ends with 1. The total of 4 is right.
2. **Too much weight on "nothing to spare".** The 6 reeds, 8 metal and 40 sticks come from your own first-day plan (said in line 75). So line 64 asks the Level Designer to hold numbers that nobody has measured on the land.
3. **The pickaxe's price is in the table before the pickaxe is approved.** The page says so in line 22 and in section 6. The sheet says "Not decided yet". No coder should build line 68's pickaxe recipe before his yes, and line 68 does not say that.

**Your question, the sledge price: "not found as decided" is right for the numbers.**
- I found no decision for 4 logs and 6 reeds, in `DECISIONS.md` or in the memory notes.
- The material is on record, though. The ladder agreed on 16 December says logs from a big tree, carried in the arms, lead to the sledge (`crafting-mechanic-12-16`). "The sledge may need two ingredients" is his too. Your price fits both.

Holds up, in the code:
- Sledge 4 logs and 6 reeds, bench 12 sticks, axe 1 stick and 1 stone.
- 3 cloth for clothes of +6 today, no coat needed.
- 45 rounds in a magazine, 6 spare at most, bench reach 4.5 m for logs only.
- The magazine for 1 powder and 1 metal is on record (`wreck-finds-decisions`), and so are coat +3 and bench +6.
