# BURN-SIGN-1: he sees and hears that he is burning

Switch `fire.burn_signs`, OFF. Number: `fire.burn_near_m` 0.6 (metres, stand-in). Code: `FireScene/Night/BurnSigns.cs`.

## What it looks and sounds like, switched on

| | Screen edge | Words | Sound |
|---|---|---|---|
| Within 0.6 m of a flame that can burn him | faint orange, stronger on the fire's side | none | none |
| Burning | strong orange, flickers a little | "burning: step out of the fire", on the message line, nearly white, a soft dark patch behind it | first tick: `wood_catch_fire` and a grunt (`fall_grunt_hurt_light`); then `fire_small_loop` at his ears and a grunt about every 2 s |
| On embers (1 health a second) | about half as strong | the same | the same, quieter, a grunt about every 4 s |
| Stepped out | gone in about 0.4 s | gone | gone |

No new sound file. The burn rule and its damage are not changed; it now also tells how far the nearest flame is.

## Proven (gate.txt, gate_red.txt; in the wreck's own fire, health held, he is moved by code)

- The faint edge comes 0.60 m from the flame, the burn at 0.30 m. No word or sound before it hurts.
- When it hurts the words come at once and the edge is strong within 0.2 s.
- All signs are gone within 1 s of stepping out, of flames and of embers.
- Switch off: no edge, no words, no sound; the rule burns him at the same 10 health a second. Switched off while he burns, all signs go.
- Red run (the switch never turned on): 9 checks fail, as they should.

## Not proven

- How it sounds. The check only counts that the sounds are started and how loud; nobody has listened.
- His own walking into the fire by keys, and the damage taking his health down while the signs show (health was held).
- The dark hurt edge going out while the orange stands: read from its number, not seen in a picture.
- The cost per frame was not measured.
- Burning oil on the ground gives none of these signs: it hurts by another rule.
- One thin stick burning alone gives no sign, because the burn rule does not hurt him there.

## For the director to look at

- By night, close to the fire: is the faint edge enough? The walls are orange from the fire too, so it shows much less than by day.
- Are the grunts and the crackle right, or too much?

Pictures (not in git): `office-stills/burn-sign-1`, ten, by night and by day; two of them with the switch off, to compare.
