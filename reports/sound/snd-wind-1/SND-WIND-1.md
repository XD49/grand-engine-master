# SND-WIND-1: the wind as a warning he can hear

Sound Designer, 24 Dec 2026. 4 demos in `ArtSource/Sound/snd_wind_1/` (mono, 44.1 kHz, 16-bit WAV). Demos 1 to 3 last 15.5 s, demo 4 lasts 43 s. Not wired. Nothing in Unity was touched.
The wind plan is SYS-WRECK-4 version 3 and SYS-WRECK-5 version 3. Both are proposals, not decided.

**Version 2, after the Checker's note.** "Quiet means go" was wrong and is gone. The howl now also plays on a normal day, from the foot of the climb. Demo 4 is new: the wind grows over 40 m, in real time. The bad day became a bad morning, and the howl has an end.

**Version 3, after the second check.** The clothes flap from the edge on. In version 2 they were 6 to 17 dB under the wind, so nobody could have heard them. Now single flaps stand 3 to 10 dB over it from about 6 s past the edge. In the first 3 s they are only level with the wind, so the start is easy to miss. Demos 1 to 3 are unchanged.

**Listen in this order:**

| Demo | What it is |
|---|---|
| `demo_wind_1_normal_day` | At the crash, 1.2 m/s. Four steps, then almost nothing |
| `demo_wind_2_windy_day` | At the crash, 2 m/s. A thin whistle from the cliff in three uneven breaths |
| `demo_wind_3_bad_day` | At the crash on a bad morning. A steady howl from the cliff |
| `demo_wind_4_over_the_edge` | A normal day. The end of the climb with the howl above him. The edge is at 12 s, the whole wind is there at 36 s |

The four steps are equally loud in demos 1 to 3, so they show how loud the wind is. Demo 4 uses the same step level.

## One howl, one meaning

**The howl means: there is a deadly wind up there.** It is one sound. Only the place where he starts to hear it changes:
- **From the foot of the climb:** without the suit it kills him.
- **Already at the crash:** it kills him even in the suit. Stay low.

| | At the crash | Foot of the climb | On the climb | Past the edge |
|---|---|---|---|---|
| Normal day | Almost quiet | The howl begins, thin | It grows | It sinks into the wind around him |
| Bad morning | **He hears it already here** | Loud | Louder | The same |

- **Quiet at the crash does not mean the top is safe.** It means only that this is not a bad morning.
- **A bad morning ends by 10:00.** The howl breaks into breaths with longer and longer gaps for the last half hour of game time, then it is gone. The breaking up tells him it will soon be over.
- **The Lead decides if the howl plays on a normal day.** UI-WIND-1 and SYS-WRECK-5 count on it, and I agree. If not, nothing warns him on a normal day.

## I would cut the windy day

**Cut demo 2, the whistle.** Three reasons:

1. **It changes nothing he does.** At 2 m/s he is warm at the crash, and the top needs the suit on every day anyway.
2. **It is the hardest to read.** A thin note far away can be anything.
3. **It would be a second sound beside the howl.** One sound with one meaning is clearer.

If it stays, let it be only weather, not a warning.

## Cons first

1. **Nobody has listened to these.** I checked them by meter and spectrogram only.
2. **In the suit the howl is a warning without a danger** on a normal day. He may learn to ignore it, and then a bad morning kills him. Only the place tells them apart: heard at the crash, or not.
3. **The bad morning differs from the order.** The order says 3 m/s at the crash. SYS-WRECK-4 says the crash stays at 2, and only the wind above the cliff grows. So in demo 3 the wind around him is the 2 m/s one, and the howl comes from the cliff. If the Lead keeps 3 everywhere, the wind around him must go up too.
4. **The demos do not show direction.** They are mono. In the game the howl should come from the cliff, and that is half of the message.
5. **The howl shares its notes with the Watcher.** It moves between about 350 and 750 Hz. The Watcher's strongest notes are 283 to 476 Hz. Only the behaviour is different, see below.
6. **The howl can hide the Watcher.** At the level in the demo it is 2 dB over the Watcher's quietest tone in that range. So play it at half that level, and turn it down by a third while he is locked.
7. **The whistle is not low.** Systems asked for a low one. I put it mostly between 550 and 900 Hz, to keep it above the Watcher.
8. **Real wind of 2 or 3 m/s hardly makes a sound.** The whistle and the howl are stronger than nature, like the snow flag on the edge.
9. **A night blizzard hides all of this.** The warning works by day only.
10. **The howl and whistle were recorded indoors,** at windows and in a church. I filtered them and added a soft echo so they sound far away.
11. **A wind that grows over 25 s is easy to miss.** Each second is only a little louder. The first gust at the edge and the flapping clothes must carry it.
12. **Laptop speakers lose part of demo 4.** The blow at his ears is mostly deep sound. The flapping cloth stays. The hiss of snow stays too, but his own steps cover much of it.

## A fault in the game today

**`wind_light_loop` has a strong note near 447 Hz, all the time.** It wavers between about 415 and 452 Hz and stands 15 to 16 dB over the sound around it. (Version 1 called it steady. The Checker measured that it moves.) The Watcher's held tone climbs from 283 to 476 Hz, so the note is inside its range. It repeats every 5.2 s. The clip is from the first placeholder set.

I did not use it here. I propose replacing it with the calm air of demo 1. That is a small job and I can do it next.

## Not the Watcher, not a machine

| | Watcher, family A | Machine | The wind here |
|---|---|---|---|
| Note | One clear note that stays | One clear note that stays | Many blurred notes, always moving |
| How far the strongest note stands out | 25 to 28 dB | 20 dB (truck) | 11 to 13 dB |
| Same note half a second later | 40 to 73% of the time | 62% (truck) | 0 to 10% |
| Beat | None | Clear, every 0.4 s (hauler) | None found |
| Where from | Everywhere | The machine | The cliff |

These rules follow from it:
- The wind never holds a note, and it never climbs in steps.
- It never stops dead. The Watcher and its scouts own silence and sudden cuts.
- When the Watcher locks him, the wind goes down.

## The step over the edge

Louder alone is not enough. Below the edge the wind is **over there**. Above it the wind is **on him**. Three new sounds say so:

- A deep blow at his ears.
- A hiss of snow going past.
- His clothes begin to flap.

How much louder than the first 4 s of the climb. Measured on the demo's own mix before his steps are added:

| | 60 to 200 Hz | 200 to 600 | 600 to 2k | 2 to 8k |
|---|---|---|---|---|
| End of the climb, 8 to 12 s | +6 dB | +9 | +6 | +2 |
| Just past the edge, 13 to 17 s | +16 | +8 | +7 | +28 |
| 20 to 26 m past it, 24 to 28 s | +26 | +11 | +12 | +35 |
| The whole wind, 37 to 42 s | +32 | +14 | +16 | +39 |

**With his steps it is less.** Each step has a hiss of its own. In the finished clip the 2 to 8 kHz part rises only 6 dB at the whole wind, not 39. So while he walks the snow hiss is half hidden. It is clear between his steps and when he stands still.

- **At the edge he gets a sixth of it at once,** so that he notices the line. The rest grows over 40 m, 25 s at the 1.63 m/s of SYS-WRECK-5. The sixth is my proposal.
- **The clothes start to flap at the edge,** softly, and get stronger over the 40 m. UI-WIND-1 is being changed to match: his coat flaps from the edge too, not after 9 m.
- His own steps nearly vanish at the end. That makes him feel small, and it also hides steps behind him.
- **Going back down must sound like relief.** Play the same change the other way, by distance to the edge.
- **Past the edge the howl sinks** to about a fifth. He is then inside that wind.

## If it is approved

What I would make next, as loops: calm air, windy air, howl, and the exposed set in three layers (blow, hiss, cloth). Plus the whistle, if it is not cut.

What the code needs, on `survival/one-1`:
- A day wind that changes, with bad mornings. Today it is always 1.2 m/s.
- Where the climb begins, so the howl can start there on a normal day.
- The line of the cliff edge, and how far he is over it.
- A sound source at the cliff with a long reach. `Sfx` fades everything out at 45 m.
- `LoopSfx` sets the light wind's volume from the wind speed alone. It would need these states instead.

## Loudness

Demos 1 to 3 from 4 to 14 s. Demo 4 at the whole wind, with his steps.

| Demo | Loudness | Peak |
|---|---|---|
| 1, normal day | -38.6 dB | 0.34 |
| 2, windy day | -29.1 dB | 0.35 |
| 3, bad day | -22.1 dB | 0.46 |
| 4, the whole wind | -16.4 dB | 0.70 |

The four demos keep their distance to each other. Set the volume once, on the end of demo 4.

## Sources

Real recordings that I cut, slowed, evened out, filtered and layered. No synthesis by me. Every page showed Creative Commons 0 on 24 Dec 2026. No account was used.

| Freesound id | Author and title | Used for |
|---|---|---|
| 454092 | kyles, mountain wind heavy strong gusts Swiss Alps | calm air, part of the howl, hiss of snow |
| 473815 | guyburns, Wind during snow storm #1 | windy air, the blow at his ears |
| 202519 | LudwigMueller, AMBLM wind interior howling stronger | whistle, howl |
| 396533 | pavelvon, Wind Whistling Window Frame | whistle |
| 557380 | Tonmeister88, AMB_Wind_Howling_empty Church | roar under the howl |
| 569539 | bmacphail, Tent Fabric Blow in Heavy Wind | clothes flapping |

The steps are our own `footstep_snow` (placeholder set, CC0).

**Turned down:** 575287 "window wind moans" is beautiful, but it is one clear gliding note in the Watcher's range. 447375 "wind singing in an old tube" holds one note. 245839 "Cloth Flapping" has a wind chime in it. 185070 is cut up and does not say how it was made.

## Not verified

- How anything sounds.
- Whether a player understands the howl without being told.
- All times and levels are my proposals.
