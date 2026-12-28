---
name: sound-cinematic-big
description: 25 Dec - all sound must be cinematic and BIG (reference Dune for scale); raid sounds sent back whole; not clean synth, not literal foley
metadata:
  type: feedback
---

25 Dec 2026, director, on the raid sound card (SND-RAID-3, thaw / core pulse / siren): "I think the sound is still not going in the right directions. I think i want the sound to sound cinematic. Imagine Dune. Something big. Revise everything in the posted sound card."

Earlier notes that fit: the thaw sounded "like stick breaking", the core "like engine" (he wants an "energy bass drop pulse"), the siren "too clean, like synthesized".

**Why:** our sounds were small, close and literal. He wants scale and weight, as in a film.
**How to apply:** treat it as the direction for all sound, not one card (that width is the Lead's reading). Scale first: sub weight, long tails, huge space. Built from real material, pitched and layered; never a plain synth tone. Dune is a reference for scale only; copy none of its sounds or music. Sound is judged one clip per sound, see [[sound-judged-by-clips]]. The Watcher's Family A stays approved.

**25 Dec night, director:** "ill talk to sound straight... sound need alot of back and forth now". He works with the Sound session directly on the raid sounds. The Lead does not card or relay those passes; Sound reports accepted results to the Lead, who passes the wiring to Coder 3.

**25 Dec late (Sound's report, not heard from the director by the Lead):** he sent Sound an Envato pack and chose its two long sounds for the core pulse in Sound's "bigger" stereo-echo version. This would REPLACE the locked pulse A. Envato licence (monthly subscription) NOT confirmed: nothing from the pack goes into git or the game until he has checked it. Coder 3 holds all raid sound wiring. Card snd-raid-6 put on hold by the Lead (its clips use the old pulse).

**25 Dec late (Sound's report):** the director accepted a NEW CORE PULSE in Sound's chat: "exactly what i want". It replaces pulse A and the short pulse. Page reports/sound/snd-pulse-2/SND-PULSE-2.md, main cc31931fa. Files pulse_1_big.wav + pulse_3_big.wav (stereo, 8.5 s, take turns, volume 1.0, played flat 2D). From his Envato pack: Sound's reading is that the licence holds only if the game is completed while his subscription is active; he says he keeps it. NOT verified by the Lead: he should check the Envato terms and register the items for this game. Siren and boom still in talks with him.

**25 Dec ~05:00 (Sound's report of his words in its chat):** siren now 0.23 ("a third quieter"), then REPLACED: he chose an endless rise instead of the siren, and a core energy loop that grows as the ice melts. THE BLAST IS THE LAST BEAT: "the blast should feels like it is the last pulse", "we need to end on the same rhythm", with "a breath in" before it. Game change needed (SwarmSleeper.cs, Coder 3): the ice holds until the next beat is due and that beat is the blast (thaw ends ~1.7 s later in a two-minute raid). NOT ordered yet: the exact rule comes on SND-PULSE-2 with Sound's ONE final commit, after the Checker; then the Lead passes it to Coder 3. Escape sounds: he wants to discuss later.

**25 Dec ~06:00, RAID SOUND FINAL (Sound's report):** director in Sound's chat: "I think the raid sound is done". Page reports/sound/snd-pulse-2/SND-PULSE-2.md at main df1027972, Checker passed. Sounds: pulse (2 files in turn), endless rise (replaces the siren), core energy growing with the thaw, breath in, blast, ringing + 8 s of silent world. Game rule change: the blast is the LAST BEAT; ice holds until that beat; core cannot be taken before the blast (calculated only, not run). Sound's proposals P1-P6 behind a switch. Wiring ordered to Coder 3 (hold lifted). OPEN WITH HIM: blast stun length, he spoke of 10 s, code has 2 s (flashbang decision was 2 s); stays 2 s until he decides. Escape sounds: later. Envato: subscription must stay active until the game is finished; Lead has not verified the terms. Board card snd-raid-6 closed.
