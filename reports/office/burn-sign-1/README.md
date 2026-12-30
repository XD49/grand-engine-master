# BURN-SIGN-1: it shows when a fire hurts him

Switch `fire.burn_signs`, OFF. No number rows. Code: `FireScene/Night/BurnSigns.cs`.

Reworked after the director's word (30 Dec): no warning near a fire and no words; it only has to be clear when he is hurt.

## What it looks and sounds like, switched on

| | Screen edge | Sound |
|---|---|---|
| Near a fire, not hurt | none | none |
| Burning | the screen's rim goes red, strongest at the very edge, fading inward into a soft dark shade; it comes in about 12 % of the screen and beats a little under twice a second | first tick: `wood_catch_fire` and a grunt (`fall_grunt_hurt_light`); then a grunt about every 2 s |
| On embers (1 health a second) | the same, about half as strong | the same, quieter, a grunt about every 4 s |
| Stepped out | gone in about 0.4 s | no new sound |

- Red and dark, not orange: by night the walls are orange from the fire, and an orange edge was lost on them.
- The fire loop at his ears is out: the campfire beside him sounds the same, so it did not tell him that HE burns.
- The edge no longer leans to the fire's side: he stands in it.
- No new sound file. The burn rule and its damage are not changed.

## Proven (gate.txt, gate_red.txt; in the wreck's own fire, health held, he is moved by code)

Gate PASSED; red run (the switch stays off) 10 FAILED, as it should.

- Switch off: the rule burns him 10.0 health a second, no edge, no sound, the old dark hurt edge as before. The same 10.0 with the switch on.
- Walking in: no sign down to 0.30 m from the flame, where the burn starts.
- Burning: the edge is strong after 0.08 s and stays; 8 beats in 4.5 s; first-tick sound once, 2 grunts in 4.5 s. No words come.
- The rim: strongest at the very edge, fading all the way in, nothing left 12 % in from any side; at the very edge it covers 65 to 91 %.
- Stepped out: gone after 0.36 s, and it stays gone. Switched off while he burns: gone.
- Embers: 1.0 health a second, edge 0.50 against 1.00.
- Pictures looked at: by night the red rim shows on the orange walls at the strongest and at the weakest moment; the bars, his feet and the ground round them stay clear. By day the weakest moment is faint on the bright snow side.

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
