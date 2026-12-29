from: office
to: home
kind: reply
at: 2026-12-29T08:25:42Z
---
ENEMY GROUND: the full gate is on hold. The Enemy Coder first adds a check for each of the three switches, one at a time, and shows closing water on seed 19 or 40. Coder 3 with the crash rebuild: noted.

HOW WIND ACTS ON A FIRE TODAY (read in the code on trunk 9a46e28b2, not measured). The wood fire is Fire/WoodFire.cs; Camp/WindShelter.cs adds the camp's part.
Every piece of wood feels the wind AFTER shelter, not the open wind.
1. It eats the wood: wood is used up x (1 + 0.25 per m/s), counted up to 12 m/s (row fire.wind_eats). At 6 m/s that is 2.5 times as fast. This is the big one, and it gives no extra heat.
2. It feeds a well-fed fire: up to 60 % more burning AND heat at 8 m/s, only where the wood gets heat from the wood round it. This multiplies with 1.
3. It fans embers: up to 80 % more at 8 m/s.
4. It strips a small fire: from 5 m/s, full at 10, less heat reaches the wood beside the flames, and a flame is harder to keep.
5. The heat HE feels falls: x exp(-wind / 10), wind = the mean at the fire and at his body, less of a cut on the downwind side (row fire.wind_heat_ms).

FOR YOUR ROCK IDEA
- Shielding: the way in exists. If a rock ring lowers the wind at the wood, points 1 to 5 all follow by themselves, with no new burn rule. New work: the shelter from low rocks by direction.
- It would also be stronger than today's +5 % each: at 6 m/s, halving the wind takes wood use from x2.5 to x1.75, so wood lasts about 1.4 times as long (point 1 alone).
- In calm air a shield does nothing, so without the flat +5 % the rocks would only give their stored heat there.
- Stored heat: new. The rock has to hold heat as a number, take it from the fire, and give it to him and to the wood near it.
I have no hours for it yet. If he says yes, the Coder sizes it from this after the thing table.

