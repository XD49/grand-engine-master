# CrankSet: hand crank and stall restart (our own synth, no licence row needed) — PROPOSED, not yet heard by the director
Made by `tools/sound/render_crank.py <out dir>` (numpy only, seeded: every render is the same). Mono 44.1 kHz 16-bit WAV, baked at -1 dBFS peak, so the game sets the level. Volume = 10^(dB/20). **Sound could not listen here: the levels come from measured RMS and the ladder, and need one listen in the Gym.**

| File | Event | Level | Volume | Notes |
|---|---|---|---|---|
| crank_tap_01..04 | one crank pull | -10 dB | 0.32 | 0.45 s: handle creak, three pawl clicks, a dull compression thump. Pick at random, never the same twice in a row; pitch plus or minus 3% |
| crank_tap_good.wav | a pull on the beat (rhythm cranking, S1.3) | -8 dB | 0.40 | Same, firmer, with a bright steel tick. It is the only reward the crank gets: no bell, no sparkle |
| crank_slip.wav | a missed or late pull | -12 dB | 0.25 | 0.6 s: the pawl skips, loose clatter, a short whirr down |
| crank_catch_01..04 | one cylinder fires under the crank | -6 dB | 0.50 | 0.5 s. Play number 1 after the first good run of pulls, 2, 3, 4 as more cylinders catch; each is a little higher. Beyond 4, repeat 4 |
| crank_die.wav | the restart fails and the engine dies back | -8 dB | 0.40 | 1.1 s: it fires, twice more and weaker, then the rotor rocks and stops |

## Play rules
- **Restart (stall, final push 8-12 s):** every tap plays at the player's pull time, so the rhythm is theirs. The first Hand's crank in F3 plays the **saved pull times** of the player's S1.3 crank with the same files, at -16 dB (volume 0.16), so it sits under the roar.
- **Catch:** play `crank_catch_n` on each cylinder that picks up. When the engine truly lives, play `eng_ignite_rumble` at 0 dB as today.
- **Fail:** `crank_die` then the existing `eng_cold_cough`.
- **Group:** Factory group (ducked in a fight like the rest of the factory). 3D at the lever, `spatialBlend` 1, full volume to 15 m.
- **Rate limit:** at most one tap per 150 ms; closer pulls play only the clicks of the newest one.
- No UI sound goes with the crank. The meter is visual.
