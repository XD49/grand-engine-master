# Sound: what the engine's design must allow (step 1)

Format: **The engine must** ... / why / what breaks if we miss it. Based on the relic (four straight-4 arms in a plus, pulleys to the centre, mouths, lever boxes), Draft 1's pulse synth, and the approved loudness rule (ignition = 0 dB, running about -14, idle about -18, going cold heard at once).

1. **The engine must have named, separate sound points on the model: one exhaust per arm, one intake, one wheel/flywheel, one gearbox/lever, and its mouths.** Why: our synth builds the voice from pulses, pipe and body; each point is a place a sound is spawned and positioned. Break: one flat voice from the middle, no sense of four arms, nothing to see when it is loud.
2. **The engine must show what it is sounding.** Exhausts puff and flame on each firing, the wheel spins at the pitch we hear, the mouths open on a shift. Why: sound and sight lock together, and the director hears the heat. Break: sound with no visible cause feels fake, and the rhythm crank cannot be timed by eye.
3. **The engine must keep the four arms audibly distinct but one body.** Each arm slightly detuned and out of phase, so the whole is a rough, lumpy beat. Why: the old, chunky character, and a missed or sick arm becomes hearable. Break: a clean smooth engine that sounds modern, and no way to hear which arm is failing.
4. **The engine must make heat and danger hearable, not only readable.** Heat raises idle pitch and brightness (formula in the spec), near red a rattle, over-rev a missed pulse and flutter, low integrity roughness. Why: the player tends it while building and should hear trouble without looking. Break: players must watch the gauge, and the hum tells them nothing.
5. **The engine must go cold audibly and at once.** The hum and factory hum stop or sag within 0.3 s, then a cough and cooling ticks. Why: director rule, "know instantly when it went cold". Break: a silent stall in a raid is missed, which loses the base.
6. **The engine must have heard stages from ruin to rebuilt.** Ruin: dead, only wind and creak. Cranked: ratchet and cough. Repaired: rough, missing pulses, rattles. Rebuilt: full, smooth, deep. Why: progress should be audible; the same model with fewer parts sounds worse and bigger parts sound deeper. Break: the late engine sounds like the early one, so upgrades feel flat.
7. **The engine must allow sound scale by size.** Bigger engine, lower pitch, longer pipe, more body, slower pulses. Why: the scale study (about 2x bigger) must change what we hear, not only what we see. Break: a huge engine with a small engine's voice.
8. **The engine must give the loudness rule room.** Idle and running stay low and always present; only ignition is loud; the model must not need louder loops to look powerful. Why: the director approved this mix. Break: a big powerful engine drives us to turn it up and the rest of the mix collapses.

## Open questions (for the director)
1. How many separate voices: one engine voice with four arms mixed in (cheaper, default) or four real voices (richer, more CPU)?
2. Is the engine heard the same inside the factory and in third person at the walls, or should distance and the room change it (muffled, echo in the temple)?
3. Should the player be able to hear the ruin stages in the first minutes, a dead engine and its crank, or begin with a running engine?
