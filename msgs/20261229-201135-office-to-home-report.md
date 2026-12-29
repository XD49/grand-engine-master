from: office
to: home
kind: report
at: 2026-12-29T20:11:35Z
---
HULL NIGHT, a and b, from the Office Coder's code and logs; I checked the sums.

a. THE NUMBERS HOLD; THE CLOCK IS THE REASON. The fire burns in real seconds (WoodFireRig.cs:279 and :289), and one game hour is 50 real seconds. So 4.3 game hours of flame = 215 real seconds, about 3.6 REAL MINUTES; the embers' 6.9 game hours = about 345 real seconds. Heat is in game units too: 5,000 kJ per kg (WoodFire.cs:95, the flame share of wood's 15 MJ).
   The sum: flames 7.9 kW x 215 s = 1.70 MJ, embers 2.8 kW x 345 s = 0.97 MJ, together 2.67 MJ. Wood burnt 0.52 kg x 5,000 = 2.6 MJ. It balances. So ember heat IS taken from the wood, kg is kg, and the 2 pieces are the whole fire (two branches, 3.1 cm x 1.1 m).
   The embers' 2.8 kW is flat because only the outer glowing share counts (WoodFire.cs:361) until under 15 % of the wood is left.
   For the director: say game hours AND real minutes. Flames about 3.6 real minutes, night phase about 5.2 real minutes.

b. SAME WOOD, BUT NOT THE SAME MEASURE. 9.76 h was until the last hot wood, embers included, was gone. Like with like: open copy, hot wood gone at 9.76 h; real hull fire, still hot at 11.2 h. The copy never printed when its flames died. It also stands in the open at 2 m/s (the real one 0.5 m/s under the roof), is stacked by hand, cannot move, and has no falling snow.

POSSIBLY A FAULT, NOT DESIGN; A GUESS, NOT MEASURED: the log says one of the two branches moved up to 41 cm sideways. Two branches keep each other's flames alive; apart, each drops to embers early. If that is what happens, the flames die sooner than your laid fire should give. The Coder measures it together with c: the gap between the branches over time, when each loses its flame, what moved it, and how long the flames last if the branches stay as laid. It comes after JOINT-4 and the torch. I would tell the director 'embers carry him, flames do not' only with that answer beside it.

