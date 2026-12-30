# BURN-SIGN-1: it shows when a fire hurts him

Switch `fire.burn_signs`, OFF. No number rows. Code: `FireScene/Night/BurnSigns.cs`.

Reworked after the director's word (30 Dec): no warning near a fire and no words; it only has to be clear when he is hurt.

## What it looks and sounds like, switched on

| | Screen edge | Sound |
|---|---|---|
| Near a fire, not hurt | none | none |
| Burning | a deep red rim with a black band inside it, beating about twice a second and closing in at each beat | first tick: `wood_catch_fire` and a grunt (`fall_grunt_hurt_light`); then a grunt about every 2 s |
| On embers (1 health a second) | the same, about half as strong | the same, quieter, a grunt about every 4 s |
| Stepped out | gone in about 0.4 s | no new sound |

- Red and black, not orange: by night the walls are orange from the fire, and an orange edge was lost on them.
- The fire loop at his ears is out: the campfire beside him sounds the same, so it did not tell him that HE burns.
- The edge no longer leans to the fire's side: he stands in it.
- No new sound file. The burn rule and its damage are not changed.

## Proven (gate.txt, gate_red.txt; in the wreck's own fire, health held, he is moved by code)

RESULTS

## Not proven

- How it sounds. The check only counts that the sounds are started; nobody has listened.
- His own walking into the fire by keys, and his health falling while the edge shows (health was held).
- The dark hurt edge going out while the burn edge stands: read from its number, not seen in a picture.
- The cost per frame was not measured.
- Burning oil on the ground gives no signs: it hurts by another rule.

## For the director to look at

- Is the beat plain enough by night, and not too much by day?
- Are the flare and the grunts right?

Pictures (not in git): `office-stills/burn-sign-1`, by night at the strongest and the weakest moment of the beat beside one with the switch off, and by day.
