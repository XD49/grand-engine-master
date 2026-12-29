---
name: envato-sounds-need-subscription
description: Envato Elements sounds are only licensed for good if the game is completed while the monthly subscription is active; director keeps it until the game is finished
metadata:
  type: project
---

12-25: the director gets sounds from Envato Elements (monthly subscription) and said he keeps the subscription until the game is finished. Core pulse = "Gritty Sci-Fi" sounds 1 + 3, "bigger" versions taking turns: "exactly what i want" (SND-PULSE-2, replaces pulse A). Blast = "Explosion Sci-Fi" ODY-1572-002, "bigger" version.

**Why:** licence clause 8: it becomes permanent only when the End Product is completed during an active subscription; cancelling earlier ends the right to use the items.

**How to apply:** warn before he cancels the subscription; keep every Envato sound listed on its report page with a free backup; raw packs stay out of git (they are in `D:\Game Dev\snd-form-work\envato\`). Early access and updates after cancelling are not covered by the text: ask Envato first. Related: [[selling-cuts-and-tax]].

**Siren replaced (12-25):** "endless rise" (Shepard tone from the real siren) INSTEAD of siren A, one octave in 36 s ("A third"), half the last siren loudness = `ArtSource/Sound/snd_pulse_2/rise_loop_slow.wav` at 0.20. Built by `D:\Game Dev\snd-form-work\r8\rise.py` + `saverise.py`. Still owed by him: the sound file for a seamless core-energy loop that grows louder as the ice melts (his link was the licence page).

**Energy loop (12-25):** he sent Envato "Horror Ambience" (Horror.wav) = the core's energy coming out of the ice, seamless loop, louder as the ice melts. Loop built (21.6 s, `r8/energy.py`, `r8/out/energy_loop.npy`), clips energy_loop_alone + thaw_energy_grows sent; waits for his yes on loudness, then into git + SND-PULSE-2. **After the blast:** the endless rise "can come back but it need other sound too... we discuss about the escape later".

**Energy loop approved (12-25):** "yes keep it.. it is nice already" (-22 dB at full thaw, 24 dB quieter at the start, linear in dB with thaw). **Blast rule DECIDED:** the blast is the last beat in the same accelerating rhythm (gaps 9.2, 7.1, 5.4, then 4.1 s; today it fires 1.7 s too early), with a breath-in whoosh before it. Breath 2.9 s + 0.12 s silence built (`r8/breath.py`, `r8/out/breath.npy`), clips last_beats_breath_blast + breath_then_blast sent; waits for his yes. Code rule to write on SND-PULSE-2: at each beat, if thaw will reach 1 before the next one, the next beat is the blast (breath starts 3.02 s before it); if thaw reaches 1 unforeseen, one more normal beat first; fire out = breath cancelled. Then: energy loop + breath into git, page, Checker, one final message to the Lead.

**Breath approved (12-25):** "yes keep it". Energy loop + breath_in are in `ArtSource/Sound/snd_pulse_2/` and the last-beat rule is on SND-PULSE-2. **Ringing after the blast:** he asked for a flashbang high tone about 10 s, then wind/snow fading back; clip blast_ringing_world_back sent (`r8/ring.py`, `r8/deaf.py`), waits for his yes. He believes the blast stuns for 10 s; in code machines are down only 2 s (`blastDownS`), 10 s is only no new pulse or wave (`blastQuietS`): asked him.

**Ringing approved (12-25):** "Yes, keep it" = `snd_pulse_2/blast_ringing.wav` at 0.162, world silent 8 s then back by 13.5 s; on SND-PULSE-2. Still open: machine stun length after the blast (2 s today, he said 10), escape sounds.

**Raid sound DONE (12-25 night):** director "I think the raid sound is done.. i will do other section tomorrow"; Checker passed SND-PULSE-2, final commit sent to the Lead for Coder 3. Next with him: another sound section (his pick), later the escape sounds; machine stun 2 s vs 10 s still unanswered.
