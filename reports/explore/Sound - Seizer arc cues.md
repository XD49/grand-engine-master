# Seizer arc: sound cues (PROPOSED)
office-Sound, 2026-12-03. This answers GM's note `GM - The Seizer arc v01.md` (wt-gm) and uses Systems' numbers in `Systems - Seizer arc numbers v01.md` (7564c03). Everything here is PROPOSED; the numbers belong to Systems.

**What stays:**
- The wake sting is DECIDED.
- The Seizer hit and the Seizer death (`seizer_death_v2`) are DECIDED.
- The Seizer MIX part breaks (a4e1141) are unchanged.
- The tail moves (ramp break, tail sweep) are waiting on the director's pick (listening v14).

**What we already have to build from:**
- `S.missing_engine` in `render_seizer_places.py`: the heavy engine that misses beats. It is the Seizer's voice and the nest's voice.
- `lantern` and `scurry` in `render_raiders_v2.py`.
- The frost ticks and the debris cuts.

No downloads are needed.

## (a) The tease: nest 2 falls, and far off the beats miss
- **When:** about 2.5 s after the nest-cleared beat (silence, then the slow warm crackle). It must never land on top of that crackle.
- **Sound:** the missing-beat engine, very far away:
  - low-passed to about 300 Hz, so only the thump of each beat is left;
  - a long outdoor tail;
  - about 6 s long, fading in and out;
  - about 4 beats, with one or two missed.
- **Level:** -24 dB, below the idle (-18). The player should wonder whether they heard it at all.
- **Where:** a fixed direction, toward the Wilds, 3D, far.
- **What goes with it:** nothing on screen, no text, no codex entry. It is heard only once (Systems: sound only).
- **Game file name, if picked:** `seizer_far_beats.wav`.

## (b) Meeting 1 in the Wilds: closer, closer, then the claw tell
The distance does the work. The layers below are 3D on the Seizer, and each one starts as the player comes into its range.

| Range | Layer | Notes |
|---|---|---|
| out to ~120 m | **Missing beats, far:** low-passed hard, like (a) but live | The first thing you notice. A beat about every 0.9 s, with misses. |
| ~60 m | **Ground shake:** a sub thump on each beat that lands, plus loose grit and scrap settling | It goes in step with the screen shake and the frost cracking on the screen edges (Art/UI). |
| 25 m (`seizer_chill_r`) | **The chill:** a frost crackle that creeps in from the edges of the stereo field as warmth drains away | It tells the player "it is drinking your heat" without any text. The Master's own warmth sound, if there is one, thins out. |
| ~15 m | **The full Seizer:** the whole missing-beat engine, iron creaks, the steam of its firebox | The MIX body we already have. |

- **Claw tell, `seizer_grab_tell_s` = 1.2 s.**
  - **Sound:** iron groaning as the claws rise to 8-10 m, with the hydraulics climbing in pitch over the full 1.2 s.
  - **Steps:** three hard steps at 0, 0.4 and 0.8 s, in the same family as the Knocker tell (this one is longer and lower). The **grab lands as the clip ends**.
  - **3D and ducking:** the same rule as the other attack tells. It is never ducked, and while it plays the gun and other enemies dip 4 dB.
  - This is the only warning. A player who listens can dodge.
- **The grab:** a giant iron impact plus a crush, then the downed sound.
  - Losing the haul gets **no jingle**: only scrap scattering and the wind coming in.
- **If you walk away:** the beats fall back to the far layer over about 20 s, and the wind returns.
- **First sight:** there is no sound sting for the "Not yet" codex page. The beats are the moment.

## (c) Meeting 3: the Vigil, ~120 s in (`seizer_vigil_at_s`)
- **About 10 s before it arrives:** lantern rattles grow on one side, many of them and slow, a procession rather than a swarm. The Siphons are leading it with fire.
- **On arrival:** the missing beats come in under the lanterns.
  - The contrast is the point: our engine at full load runs **steady**, while the dead one **stumbles**.
  - Keep the two clearly apart in pitch: the Seizer sits about 5 semitones under our running engine.
- **While it seizes a face (15 m, `seizer_seize_r`):**
  - that face's factory loops **strain and cut out one by one**, as in the meltdown list, but held, not broken;
  - the Vigil count pausing gets **no tick or countdown sound** (Locked).
  - When the face comes back, its loops come back with a short catch.
- **Two Seizers** (the surge at the second or third mark): two missing-beat engines, **out of step** with each other, one on each side. You hear "two" before you see them.
- **Level:** the Seizer's body runs at about -10. The claw tell and the hit cues keep their own levels, and nothing ducks the tells.

## Next
1. If the director wants to hear them, the first drafts would be:
   - (a) the far beats;
   - (b) a ~25 s approach walk through the ranges, ending in the claw tell and the grab;
   - (c) a ~20 s Vigil arrival.

   All three are made from files we have, with v01 names.
2. Systems: is there a Master warmth sound for the chill layer to thin? If not, the chill is the crackle only.
