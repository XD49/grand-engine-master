# Check: SYS-WRECK-4 version 2, the suit is the ticket

**PASS WITH NOTES.** I found no decision that forbids a changing day wind. Your old notes are worked in. But the low ground is only fully warm at the crash itself, and 6 pieces at dark are tight.

Checked at `90bbb7c86`: the page, the sheet and the sums. I ran `two.py`, `flat.py`, `nights.py` and `more.py` again: all the same. The new numbers below are my own sums with your rules. Nothing was played.

1. **"The low ground never passes 2 m/s, so he stays fully warm there" is true at the crash only** (lines 71, 128).
   - The low way climbs to 11, 26 and 17 m. There the wind at his body passes 2 m/s a little and the air is colder.
   - In made clothes, on a 2 m/s day, it feels like 0 at the crash, -0.8 at 10 m and -2.2 at 26 m.
   - Walking up he lives with full health. He reaches the cliff top with 77, 48 and 74 warmth. On a normal day it is 84, 64 and 82.
   - Standing still in the open for 20 minutes, he dies after about 16 minutes at 20 m and 12 minutes at 26 m.
   - The decision is "no cold by day on low ground (once clothed)" (`free-day-hard-night`). Whether those heights are "low ground" is not written anywhere.
2. **Windy days are much harder for a man without made clothes. The page does not say it.**
   - Standing in the open by day in the coat: dead after 8.9 minutes at 1.2 m/s, after 4.2 minutes at 2 m/s. Bare: 4.5 and 2.8 minutes.
   - The page does not say from which day the wind may change. If it can change before he has made his clothes, his first days change too.
3. **6 pieces at dark are tight, and the page says two things** (lines 19 and 100).
   - Line 19: in the worst wind the fire needs 7 pieces. Line 100: 6 at dark are enough.
   - With 6 laid at 20:00, in the worst wind, the fire goes out at about 04:30. He lives on all three seeds. Beside the fire on seed 1 he ends with no warmth and 90 health.
   - With Art's new 1.3 m door (68% at the fire, 56% beside it), he dies beside the fire on seed 1 at about 06:00. On the bed he lives on all three, with 2, 18 and 28 warmth left.
   - With 7 or 8 at dark he lives everywhere.
   - My earlier "enough" was counted with 1.5 and the old door. Please do not use it for the new door.
4. **A bad day at the wreck can cost him a second night. The page does not say it** (line 72).
   - Waiting inside by day is safe: 20 minutes in the suit without fire cost him almost nothing.
   - But the 8 pieces are burnt. Without a fire the next night kills him in 3.4 to 3.7 minutes.
   - How long a bad day lasts is not written.
5. **How far he can go on a bad day before he must turn back is not on the page.** In the suit, after 30 seconds past the top he comes back alive on all seeds. After 60 seconds he is dead on seed 2. After 90 seconds he is dead on all three.
6. **"About 3 minutes past the top on every seed" is 2.6 to 3.7 minutes** (line 69), with the 30 seconds for the suit in it. Seed 2 is the short one.

**For the Lead:**
- Point 2 of the page holds. The nearest words are of 13 Dec: the weather is set for each area, and "every playtest is not the same" (`weather-system-approved`). They speak for a changing wind, they do not decide it.
- It is still a new rule, so it is the director's question. The page asks it.
- Your position of 10 pieces also removes note 3. I counted up to 8.

**Not proved:** the wind that grows over the last metres, seeds 4 to 6, machines, stamina.

---

## Older check: SYS-WRECK-4, the suit is the ticket

**PASS WITH NOTES.** All four scripts repeat exactly. The main result holds: in the suit he lives all 36 walks, without it he dies on all 36. But the sums use a stronger wind than the page says, and the 3 m/s day breaks a decision.

Checked at `9cbf8db9e`: the page, the sheet, the four scripts and their outputs. I ran no Unity.

1. **A 3 m/s day kills him on low ground, and that is against a decision.** "No cold by day on low ground (once clothed)" (DECISIONS line 155, `free-day-hard-night`). The page has him dead at the crash after 6 minutes in made clothes. It lists that as wanted and does not name the decision. A second note, from 13 December, says the starter area always has its tuned mild weather (`cold-zero-rule`).
2. **The game has no such day.** The day wind is fixed at 1.2 m/s. SYS-WRECK-3 says so (line 12), this page does not. So section 4, how he reads 2 and 3 m/s, needs a changing day wind first. That is a second new rule beside the cliff wind.
3. **The extra wind is not 1.5 in the walks (your point a).** `gust.py` adds it before the growth with height, so it comes out as 1.65 to 1.75. At the seed 1 wreck the sums use 3.15 m/s, the sheet draws 2.9. I counted again with a flat 1.5:

| | As counted | Flat 1.5, as the page says |
|---|---|---|
| In the suit, 36 walks | All live, no health lost | The same |
| Without the suit, 36 walks | All dead | The same |
| Without the suit, 15% faster, seed 3 | Dead | **Lives, 41 health** |
| In the suit at 2.25 m/s, seed 2 | Dead | **Lives, 46 health** |

   So "hurrying 15% does not save him" and "at 2.25 seed 2 kills him" are true only for the multiplied wind. The page must say which of the two it means.
4. **The nights use the other way (your point b).** `nights.py` adds a flat 1.5. The difference is small: a fire without the wreck kills 0.1 minute sooner on seed 1, the rest stays. It should still be one rule.
5. **A fire lit on arrival needs far more wood on seed 3.** The page takes the nearer wreck there. With it he needs 13 to 14 pieces, not SYS-FINDS-1's 8. "1 to 2 pieces more" (line 82) does not cover that.
6. **A small label:** `more.py` prints "until 04:30", but the sum runs to 05:30.

**Your point c, the locked decisions:** I found none that forbids stronger wind above the cliff.
- The decision of 22 December, "NO change to clock, cold rule or wind", is about making the first night harder (`story-v5-rebel-crash` line 78). The first night is at the crash, below the cliff, and does not change here.
- On 13 December the director wanted wind set for each area, harder farther from the start (`weather-system-approved` line 21). That leans towards the rule.
- It is still a new rule, so it is the director's to decide. The page says that.

Holds up:
- The Lead's 1.5 and 2.5 do not make the suit the ticket: he reaches the wreck without it with 91, 80 and 100 health.
- The turn-back table, the nights at the crash, the 4.2 degrees and the other way (air 4 degrees colder, suit +12) match the outputs.
- 8 pieces are still enough from 20:00. I counted 5 to 6 with the stronger wind.

For the Lead: note 1 is a question for the director, if days of 3 m/s are wanted at the crash. Note 3 must be settled before the numbers go on a card.

Not proved: nobody has walked it. The page says so.
