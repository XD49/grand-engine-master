# Check: SND-PULSE-2, the closed last-beat rule and the ringing

**PASS WITH NOTES.** All ten notes of my last check are on the page. The rule now ends in a blast in every case I calculated. The notes below are lines for the Coder, not faults in the sounds.

Checked at `5485e22c2`, which is newer than the `5981af06a` I was sent. I read the page against `SwarmSleeper.cs` and `Sfx.cs` on `survival/sleeper-1` at `5db476ec6`, and measured the new file and its clip. I ran no Unity. Newest park note: add 213.

1. **Silencing the world must not be done with `Sfx.Master`.** The page's own players must follow `Sfx.Master`, so turning it down would also silence the ringing and the beats. The game has no audio mixer. The page does not warn about this.
2. **Two sounds do not go through `Sfx`, so they are easy to miss.** They are the wall breaker's whine (`SwarmBreaker.cs:116`) and his gasps when his health falls (`ColdBody.cs:244`). The page does not say if the gasps go silent.
3. **If the blast is called off in its last 0.12 s, the world has already gone silent.** The page brings back the rise and the energy, but does not name the wind, steps and fire.
4. **"The ice can then hold for 5 to 7 s" is too narrow.** In my cases it was 3.5 to 6.6 s.
5. **"At most 2.5 % was missing" is for Sound's cases.** Mine reached 3.2 %. The rule still works the same.

**Holds up:**
- My own calculation of the new rule, 400 random fires that weaken, stop, go out and are lit again: the blast came 400 times, 3.5 to 4.7 s after the last beat. The page gives the same numbers.
- The take waits for the blast, the beats no longer need the fire once the thaw is done, and both gates are named.
- The code has the stun at 2 s and the quiet at 10 s, as the page says. The page marks the stun as unanswered.
- Ringing: 12.6 s, starts and ends at zero, at -31 dB until 8 s and gone at 12.5 s. Its main tone is near 4850 Hz. With the blast the sum peaks at 0.996.
- The clip `blast_ringing_world_back` has the same ringing level, and the world comes back in it.
- P5, P6, the 40 m limit and the beats during the ringing are marked as not heard by him.

**Not proved:** the rule and the silence in the game, and the sounds together with guns and machines. His words are from Sound's page and message; I did not see them myself.

## Older check

# Check: SND-PULSE-2, energy loop, breath in, and the blast as the last beat

**SEND BACK, one section only: "The last beat is the blast".** The rhythm it gives is right, but four cases are missing. The two new sounds pass.

Checked at `1b77746ce`: the page, the six sound files, the clip `last_beats_breath_blast`, and `SwarmSleeper.cs` on `survival/sleeper-1` at `5db476ec6`. I ran the rule as a small calculation outside the game, with the game's own numbers. I ran no Unity. Newest park note: add 213.

**Missing from the rule**

1. **He can take the core through the ice, before the blast.** The take opens when `Thaw` reaches 1 (`SwarmSleeper.cs:249`, `Thawed` at `:61`), not when the ice comes off. It needs 1.2 s of holding F. In a two-minute raid the ice now holds 1.8 s after that moment. Say on the page that the take waits for the blast too.
2. **The blast can fail to come at all.** This needs a thaw that ends unforeseen, and then the fire going out before the next beat. With the fire out there are no beats (`:240`), and the rule waits for two of them. The ice stands, fully thawed, until he lights the fire again. In today's game the ice would already be off.
3. **A fire that only gets weaker is not covered.** The rule calls the blast off only if the fire goes out. If it still burns but heats less in the last gap, the fixed time comes with the thaw not done (0.991 to 0.995 in my two cases). The page does not say if the blast fires or waits.
4. **Foreseen, thaw done, then the fire goes out:** the page only implies that the blast still comes. One clear line is needed, because the beats stop in the code at that moment.

**For the Coder, also not on the page**

5. **The walk gate will go red though nothing is wrong.** It waits for `Thawed` and asks for the blast 0.3 s later (`CwProbeWalk.cs:418`). The blast now comes 0.4 to 6.6 s later. The siege gate also takes the core as soon as `Thawed` is true (`SiegePlayTools.cs:313`), so it may need the same change.
6. **The fixed blast time must be cleared when the sleeper is frozen again** (`Refreeze`, `:310`).
7. **The breath has no rule for his death, a load or a pause.** The page gives those rules only for the two loops.
8. **With `lastBlast` off,** the page does not say if the ice still waits for the beat.

**On the page**

9. **Weak point 1 is too small.** It says the pulse and the blast depend on the subscription. By the page's own licence part, the energy loop and the breath do too, and neither has a free backup.
10. **The weak points do not say that the last-beat rule has never been run.** You told me so in your message; the page should say it too.

**Your three cases, by calculation**

| Case | Last gap | Ice holds after the thaw is done |
|---|---|---|
| Full fire, 120 s | 4.1 s (the one before: 5.4 s) | 1.8 s |
| Weak fire, 60 %, 30 % and 10 % speed | 4.0, 3.7 and 3.6 s | 0.6, 1.3 and 0.9 s |
| Built up late | 3.5 to 4.5 s | 0.4 to 6.6 s |
| Out in the last gap, lit again 5 s later | 3.8 s | 2.8 s |
| Unforeseen end, then the fire goes out | **no blast until it is lit again** | no limit |

In every case where the blast comes, the last gap is 3.5 s or more, so the breath (3.02 s) always fits.

**Holds up:**
- Today's blast comes 2.3 s after the last beat, where 4.1 s is due. The page says 2.4 and 4.1.
- The clip has the right rhythm: the last gaps are about 7.1, 5.4 and 4.1 s.
- Energy loop: 21.6 s, steady within 1.5 dB by the second, no step at the join. Its volume rule gives 0.039, 0.15 and 0.614 as written.
- Breath: 2.9 s, rising to its end, and the clip has the silence before the blast.
- The ringing tone is marked "not decided, do not build".

**Not proved:** the rule in the game; how often a real fire weakens or dies in the last seconds. His words of approval are from Sound's page and message; I did not see them myself.

## Older check

# Check: SND-PULSE-2, the page after my notes on the endless rise (Sound)

**PASS.** All four notes are on the page and match what I measured.

Checked at main `22cc21e09`, the page only. The sound files did not change. Newest park note: add 209.

- The level is now -30.8 dB, 7 dB under the siren and 20 dB under the pulse.
- The steadiness is given for both 3 s and 0.4 s.
- The small kink at the join is written down.
- The loop has a stop rule for death, for loading or restarting, for going out of range and for pause, with the switch on or off.

**For the Lead:** Sound says one question is still with the director: does the rise come back after the blast? He may also send a new loop sound for the core.

**Not proved:** the rise in the game. The stop rules are not built or heard yet.

## Older check

# Check: SND-PULSE-2, the endless rise replaces the siren (Sound)

**PASS WITH NOTES.** The loop joins, the volume is the one in the clip he heard, and no siren rule is left in the Coder part. Two measured numbers on the page are a little off.

Checked at main `31846aed3`: the page, the new file, and the clips `rise_third_speed_with_pulses` and `rise_third_speed_alone`. I measured the files and did not listen. Newest park note: add 209.

1. **The level is -30.8 dB in the game, not -29.7.** That is the loudest 0.4 s, both ears, the way the page measures the pulse and the blast. By the same measure the siren was at -23.7, as the page says. So the rise is 7 dB under the siren and 20 dB under the pulse, not 6 and 19. The volume 0.20 is right: the clip he heard has 0.20.
2. **"Loudness steady within 1 dB" holds only over 3 s or longer** (0.6 dB). Over 0.4 s it moves by 4.2 dB, over 1 s by 2.0 dB.
3. **The join has a very small kink.** The step is 0.010, as the page says, and the level and the tone run on. But the direction of the wave changes there, and above 6 kHz the join is the loudest moment of the file. At volume 0.20 it is near -81 dB, so I expect nobody hears it. The clip of the rise alone (49 s) runs past the join, and there the rise plays at 0.90.
4. **P4 does not say what happens when the raid stops in another way:** he dies, loads a save, or leaves the area. A loop that runs by itself needs a stop for each.

**Holds up:**
- 36.0 s, stereo, peak 0.50, no flat tops.
- The sound after 36 s is the same as at the start, so the climb does not jump.
- Pulse and rise together: 0.80 at most. Blast and the fading rise: 0.96 at the worst moment I found. The page's 1.05 is a safe upper limit.
- The siren is named only as replaced, as not used any more, and as the source of the rise. SND-RAID-6 points to this page.
- P4 is marked as a proposal he has not heard, behind one switch. The page says no clip has the rise and the blast together.

**For the Lead:** his choice of the rise was told to Sound directly. It is not in the park notes yet. The question "siren on every beat or every second beat" is gone.

**Not proved:** the rise in the game with guns, wind and machines. The page says so.

## Older check

# Check: SND-PULSE-2, the three notes on the blast

**PASS.** Both ice cracks are under one switch, the dying machine is listed as P3, and the pulse fades out in 0.1 s at the blast.

Checked at `69749531b` (main): the page only. I made the sums again from the sound files. I ran no Unity. Newest park note: add 201.

1. **Small, no answer needed:** "never goes above 0.95" is true for the pulse and the blast alone. With a siren also fading out in its 0.5 s, I get 1.02 (short siren) to 1.06 (long siren). After `Sfx.Master` that is 0.61 to 0.63, so nothing clips.

**Holds up:** without the fade 1.64 at worst (Sound: 1.62), with it 0.95. The page says that the pulse was not faded in the clip he heard. If the last blast is off, the ice still cracks.

**Not proved:** how it sounds in the game. The director has not heard P1, P2 and P3.

**Open with the director:** after the blast, a siren on every beat or on every second beat.

## Older check

# Check: SND-PULSE-2, the new blast and the one wiring page

**PASS WITH NOTES.** The blast file is clean and the page's numbers hold. The Coder part misses a second ice crack that plays at the same moment.

Checked at `22acb41df` (main). I measured all the sound files again and read the code on `survival/sleeper-1`. I ran no Unity. Newest park note: add 201.

1. **Two ice cracks play at the blast, and the page names one.** Line 397 of `SwarmSleeper.cs` plays `ice_crack_big`, as the page says. `IceOff()` also plays it at full volume (line 415) and then calls the blast in the same frame (line 418). If the Coder removes only line 397, a crack still plays over the approved blast. P2 and its switch must say what happens to both.
2. **A third sound can play there too.** When the blast kills a machine, line 398 plays `machine_die` at full volume. It is not in the sound he approved, and the page does not mention it.
3. **1.11 is not the highest sum.** It is right for the timing in Sound's test. The thaw can finish at any time after a beat. With the blast 0.25 s after a hit, I measure 1.63 before `Sfx.Master` and 0.98 after it. That still does not clip, but nothing is left for guns and machines at that moment.
4. **For the Lead:** the new blast is the director's choice as Sound reports it. I find it on Sound's page only, not in the park notes. It is in `DECISIONS.md` with that source.

**Holds up:** blast 9.4 s, stereo, peak 0.95, no flat tops, starts and ends at zero, full after about 0.1 s. Loudest 0.4 s: blast -8.6 dB, pulse -10.6 dB. Without the part under 250 Hz: -12.0 and about -21 dB. Beats every 3.5 s with the siren: 0.80. The distance curve is the one the blast has today. The two proposals are marked as not heard by him.

**Not proved:** the licence text (only Sound has read it), "byte for byte" (the clip is an mp4; its loudness over time matches the file), and how it all sounds in the game.

**Open with the director:** after the blast, a siren on every beat or on every second beat.

## Older check

# Check: SND-PULSE-2, the last three lines and the quieter siren

**PASS WITH NOTES.** The three missing lines are on the page: the master volume, the siren on the pulse's distance curve, and `pulse_3_big` first after a fire is lit again.

Checked at `610aab307` (main): both pages only; no sound file changed.

1. **Weak point 4 is out of date.** It says that on a small speaker the blow is "about as loud as the siren". That was true at 0.34. At 0.23 the siren is 3.4 dB quieter, so the blow is about 1 to 3 dB louder than it.
2. **For the Lead:** the siren at 0.23 is the director's choice as Sound reports it. I find it on Sound's page only, not in the park notes up to add 201. It is in `DECISIONS.md` with that source.

**Holds up:** 0.23 is a third less than 0.34. The sums on the page were made at 0.34, and the page says so.

## Older check

# Check: SND-PULSE-2, the corrected Coder part

**PASS WITH NOTES.** All eight notes are answered on the page. Three small lines are still missing for the Coder.

Checked at `e7710b67d` (main): the page only; the two sound files did not change. Code read on `survival/sleeper-1`. I ran no Unity. Newest park note: add 201.

1. **The pulse's own two players must still follow the game's master volume.** `Sfx` plays everything at 0.6 of its volume (`Sfx.cs:12` and `:44`), the boom too. A player outside `Sfx` at 1.0 would be 4.4 dB louder than planned. Then the pulse is louder than the boom, not 3 dB weaker.
2. **The siren keeps 0.34 at every distance, but the pulse now falls to 0.45.** So far from the core the siren is up to 7 dB stronger against the pulse than in the clip he approved. The page does not say so.
3. **A fire that is lit again also starts with a beat nobody knows early** (`SwarmSleeper.cs`, `nextPulse = now`). If it is then the turn of `pulse_1_big`, the blow is 0.25 s late. The page covers only the first beat of all.

**Closed:** own name, both beat lines, turns, pitch, the whine, the small-speaker loss, the late first beat, who read the licence. The curve with distance is written down and marked as Sound's proposal that he has not heard.

**Holds up:** a file comes back after 7 s at the fastest, and both are at about -45 dB there. The sums stay under 0.92 with either file first.

**Not proved:** the licence text (only Sound has read it) and how it sounds in the game.

## Older check

# Check: SND-PULSE-2, the core pulse the director chose

**PASS WITH NOTES.** The two sound files are clean and all measured numbers hold. The wiring lines are not complete: followed as they stand, the game will not play the pulse as he approved it.

Checked at `cc31931fa` (main) against `SwarmSleeper.cs`, `SwarmRig.cs` and `Sfx.cs` on `survival/sleeper-1`. I measured both wavs, the sums and two clips. I ran no Unity and cannot listen. Newest park note: add 201.

1. **Pitch 1.0 will not happen by changing line 276.** The game's sound player changes the pitch of every sound by up to 6 % up or down (`Sfx.cs:44`). The far line, `SwarmSleeper.cs:277`, also plays the knock at 0.9. The page names only line 276.
2. **The old knock is used in four other places.** `core_pulse_knock` also plays when a machine survives a hit (`SwarmRig.cs:1101`), when the core is dropped (`SwarmSleeper.cs:208`) and when he takes it (`:336`). If the new files are put in under the old name, an 8.5 s pulse sounds on every such hit and at the take, where the beats should stop. The new pulse needs its own name.
3. **Taking turns needs new code.** `Sfx.cs:45` picks one file at random from those with the same name.
4. **The rising whine is not mentioned.** The game plays `core_whine_rise` with every beat (lines 276 and 277). It is not in the clip he approved. The page must say if it goes.
5. **The volume with distance is not settled.** "Volume 1.0" and "the volume falling with distance" are both on the page. Today the pulse is 1.0 inside 40 m and jumps to 0.8 there, down to 0.25 at 160 m. The boom falls only to 0.45. So "the boom is 3 dB louder" is true near the core; at 160 m it would be about 8 dB.
6. **On a small speaker the balance did change.** Without the part under 250 Hz the new blow is 6 to 7 dB weaker than pulse A's was (-21.1 and -22.6 dB against -15.5). The siren at 0.34 is then about as loud as the blow (-20.3 dB). The page says that the weight is lost, but also that "the balance stays as it was".
7. **The first beat comes late by 0.25 s.** Nobody knows that beat before it comes (SND-RAID-6), so its file cannot start early. The page says it "needs nothing special".
8. **The licence is not confirmed by me.** Envato's help page refuses automatic reading (error 403). The licence text on the page stands on Sound's reading alone.

**Holds up:**
- Both files: stereo, 44.1 kHz, 16 bit, 8.5 s, first and last sample zero, peaks 0.67 and 0.70, no clipping.
- Loudest 0.4 s: -11.2 and -11.1 dB, so they are equally loud. The boom is 3 dB louder.
- The blows are at 0.25 s and 0.12 s.
- Sums: 0.82 for beats every 3.5 s with the short siren, 0.91 for the last four beats with sirens and boom (page 0.92).
- The old echo is 16 to 17 dB under the next blow (page: about 15).
- `pulse_beats.mp4`, which he heard, has the same two files taking turns.

**Not proved:** how it sounds in the game with guns, wind and machines; whether 16 shared sound players are enough to let each 8.5 s pulse ring out in a fight, because the oldest sound is cut when all are used (`Sfx.cs:43`).
