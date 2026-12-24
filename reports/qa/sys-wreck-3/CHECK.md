# Check: SYS-WRECK-3, room for error on the first trip up

**PASS WITH NOTES.** The sums repeat line for line and the game's code has these rules. One sentence about the night is wrong, and it belongs in the question to the director.

Checked at `8078ed733`: the page, the sheet, `cold.py` run again, and the code on `origin/survival/one-1`. I ran no Unity.

1. **"The night's 6 m/s stays as hard as now" is only true in the open.**
   - Inside the wreck 6 m/s becomes 1.46 m/s. Today that still bites (-20.5 feels like -25). The change takes that bite away for a man in made clothes or the suit.
   - So nights behind walls get up to 4.5 degrees milder. One night, my run with the page's own rule:

| Made clothes (+6) | Today | With the change |
|---|---|---|
| In the wreck, no fire | dead, 3.4 min | dead, 3.4 min |
| In the wreck, fed fire | warm | warm |
| In the wreck, the fire dies after 5 min | dead, 6.4 min | dead, 6.9 min |
| In the open, fed fire | dead, 7.6 min | dead, 7.6 min |
| My example of a poorer shelter (70% closed, fire +15) | warmth 0, health 12 | **warm all night** |

   - The decided rule holds: the wreck alone freezes him, a fire alone freezes him, both together save him. In the suit it holds as well, except that a fed fire in the open leaves him 55 health, today too.
   - The first night does not change, because he is bare or in the coat.
2. **Change 2 clashes with the Level Designer's third seed.** The wreck there is 26 minutes there and back (LD-ABOVE-1). "At most about 14 minutes" from the crash is a new limit for the generator, and nobody has agreed it.
3. **The healing number may change.** 0.67 a second from warmth 50 is the code today. `FoodRules` (Coder 4) heals by degrees above 0. With both changes nobody loses health, so the main result stands. The rows with lost health do not.
4. **The ways are from `f70f5f4ce`.** The Level Designer has a newer script (`cc37b1a1c`). The page names its version, not that a newer one exists.

Your five questions:
- **Slow when hurt:** right. 0.7 under 60 health, 0.3 under 25.
- **30% slower is 1.43 times the minutes:** right. The load rules are right too: nothing up to 500 kg, then 0.6. In the arms 0.75 at 30 kg.
- **The change:** see note 1. It breaks no decided rule.
- **1.4 m/s by day against a decided rule:** yes, a real clash. DECISIONS says "No cold by day on low ground (once clothed)", and "Cold by height, night and storm". It does not happen today, because the day wind stays at 1.2 m/s.
- **The later trip:** the page's 10, 16 and 11 come out of the sums. It says itself that the +14 is replaced.

For the Lead:
- The question to the director should say that nights behind walls get milder too.
- The suit at the top is still a question on the card, not a decision.

Not proved, and the page says so: a walk in the game, how deep the snow lies up there, seeds 4 to 6.
