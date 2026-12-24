# Check: SYS-FINDS-1 version 2, what he finds up there

**PASS WITH NOTES.** The old notes are worked in. The wood count must be made again for the new door and the cliff wind.

Checked at `90bbb7c86`: the page and the sheet. I ran `night.py` and `wood.py` again: the same.

1. **"2 on arrival, 6 at dark is enough" does not hold with Art's new door** (lines 8, 85).
   - With the 1.6 m/s cliff wind and the 1.3 m door, in the worst wind, he dies beside the fire on seed 1 at about 06:00. On the bed he lives on all three seeds.
   - 7 at dark are enough everywhere.
   - My earlier "enough" was counted with the old door. The full numbers are in the check of SYS-WRECK-4, note 3.
2. **The night and wood tables are still counted without the cliff wind.** The page says so. If the wind becomes a rule, both tables are old.

**For the Lead:** the card should not carry 8 pieces. Your 10 fits the count better.

**Not proved:** nothing was played. The pistol in the crash world is still not allowed there, as the page says.

---

## Older check: SYS-FINDS-1, the finds above the cliff and the night in the small wreck

**PASS WITH NOTES.** Both scripts repeat exactly. Look T passes the first-night rule. But the wood count for a fire lit on arrival is too low on seed 3 if the nearer wreck is taken.

Checked at `1a7211c66`: the page, the sheet, both scripts and outputs, the crash logs, and the game's code on `coder4/food-2`. I ran no Unity.

1. **The nearer wreck on seed 3 changes the wood, and the page does not say so.** Line 52 allows for that wreck. He then arrives with about 11 minutes of daylight left, not 4. Lit on arrival he needs 12 pieces, 13 in the worst wind, where the page says 8. With SYS-WRECK-4's stronger wind it is 13 and 14. The 12 on the sheet, with four from home, are then too few.
2. **"T passes with every wind direction" is counted for the bed only.** Beside the fire, Art's worst number is 57%, not 71%. There the suit still saves him: lowest warmth 29, 66 and 92. In the clothes his health falls to 21 on seed 1, not at "21 warmth left at worst" (line 69).
3. **A second gun does not exist in the crash world.** That world allows the rifle only (`CrashWatchPatrol.cs` line 147, `RifleOnly`). The gun playground also has a pistol and a launcher. "Light gun" is not one of the six decided types: pistol, rifle, shotgun, sniper, machine gun, launcher. "Worn" is a decided rarity. The director's question 2 should name the type.
4. **Digging by hand is in a test script, not in the crash world** (`Camp/Expedition.cs` line 354). The numbers are right: 7 cm deep, 1.2 m wide, every 0.35 s. The 5 to 20 seconds stay a guess, as the page says.
5. **"A flame within 2.5 m wakes a sleeper" is measured from a spot in front of the sleeper,** not from its body, and the size of the fire is added (`SwarmSleeper.cs` lines 70 and 121).
6. **T's door is being changed.** The Lead has ruled that nobody builds T until the door is wider. The shelter numbers must be measured again on the new door.

**The five things you were unsure of:**
- **Burn time of a piece:** it fits the log. 0.13 kg was left at 07:12, and one piece is 0.14 kg. It is still one night on one seed.
- **Snow through the roof hole:** the logs speak against the danger. In `facts10open_seed1.txt` the fire burns under open sky in the blizzard and has 0.00 kg of snow on it in every line. The crash hull has no roof entered in the game either, and shows the same. What eats an open fire is the wind. Not proved: a hole that drops a heap, or snow on embers.
- **The door:** see note 4.
- **The gun:** see note 3.
- **Changes to SYS-WRECK-2:** the table in section 7 is right against version 5. No decision forbids wood, matches or an injector in the wreck.

Holds up:
- The night table, the arrival numbers, the door times and the way home repeat.
- 2 pieces on arrival and 6 at dark are enough on all three seeds, in the worst wind too. I counted it, also with SYS-WRECK-4's wind.
- The coat that stays on the body breaks no decision. The director allowed a dead man's coat to be worn, he did not say every body gives one. Art's card asks him this now.
- The ration matches SYS-FOOD-2: +4 for 240 seconds.

Not proved: nobody has played this night. The page says so.
