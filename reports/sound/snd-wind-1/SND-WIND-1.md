# SND-WIND-1: the wind as a warning he can hear

Sound Designer, 24 Dec 2026. 4 demos in `ArtSource/Sound/snd_wind_1/` (mono, 44.1 kHz, 16-bit WAV, 15.5 s each). Not wired. Nothing in Unity was touched.
The wind plan is SYS-WRECK-4 version 2, section 4. It is a proposal, not decided.

**Listen in this order:**

| Demo | What it is |
|---|---|
| `demo_wind_1_normal_day` | At the crash, 1.2 m/s. Four steps, then almost nothing |
| `demo_wind_2_windy_day` | At the crash, 2 m/s. A thin whistle from the cliff in three uneven breaths |
| `demo_wind_3_bad_day` | At the crash on a bad day. A steady howl from the cliff that never stops |
| `demo_wind_4_over_the_edge` | A normal day. He walks out of the shelter of the cliff. The edge is at 6 s, the first gust hits at 7 s |

The four steps are equally loud in demos 1 to 3, so they show how loud the wind is. Demo 4 uses the same step level.

## I would cut the windy day

**Cut demo 2, the whistle.** Three reasons:

1. **It changes nothing he does.** At 2 m/s he is warm at the crash and lives above the cliff in the suit. A warning with no danger behind it teaches him to ignore warnings.
2. **It is the hardest to read.** A thin note far away can be anything. The howl cannot.
3. **Two states are clearer than three.** Quiet means go. Howl means stay low.

If it stays, let it be only weather, not a warning.

## Cons first

1. **Nobody has listened to these.** I checked them by meter and spectrogram only.
2. **The bad day differs from the order.** The order says 3 m/s at the crash. SYS-WRECK-4 version 2 says the crash stays at 2, and only the wind above the cliff grows. So in demo 3 the wind around him is the 2 m/s one, and the howl comes from the cliff. If the Lead keeps 3 everywhere, the wind around him must go up too.
3. **The demos do not show direction.** They are mono. In the game the howl should come from the cliff, and that is half of the message.
4. **The howl shares its notes with the Watcher.** It moves between about 350 and 750 Hz. The Watcher's strongest notes are 283 to 476 Hz. Only the behaviour is different, see below.
5. **The howl can hide the Watcher.** At the level in the demo it is 2 dB over the Watcher's quietest tone in that range. So play it at half that level, and turn it down by a third while he is locked.
6. **The whistle is not low.** Systems asked for a low one. I put it mostly between 550 and 900 Hz, to keep it above the Watcher.
7. **Real wind of 2 or 3 m/s hardly makes a sound.** The whistle and the howl are stronger than nature, like the snow flag on the edge.
8. **A night blizzard hides all of this.** The warning works by day only.
9. **The howl and whistle were recorded indoors,** at windows and in a church. I filtered them and added a soft echo so they sound far away.
10. **Laptop speakers lose part of demo 4.** The blow at his ears is mostly deep sound. The hiss of snow and the flapping cloth stay.

## A fault in the game today

**`wind_light_loop` holds one steady note, about 440 Hz, all the time.** It stands 17 dB over the sound around it. The Watcher's held tone climbs from 283 to 476 Hz, so the note is inside its range. It repeats every 5 s. The clip is from the first placeholder set.

I did not use it here. I propose replacing it with the calm air of demo 1. That is a small job and I can do it next.

## Not the Watcher, not a machine

| | Watcher, family A | Machine | The wind here |
|---|---|---|---|
| Note | One clear note that stays | One clear note that stays | Many blurred notes, always moving |
| How far the strongest note stands out | 25 to 28 dB | 20 dB (truck) | 10 to 13 dB |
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

| | 60 to 200 Hz | 200 to 600 | 600 to 2k | 2 to 8k |
|---|---|---|---|---|
| Above the edge against below | +30 dB | +18 | +12 | +6 |

- It takes 1.4 s, and the first gust is the hardest. That is my proposal.
- His own steps nearly vanish. That makes him feel small, and it also hides steps behind him.
- **Going back down must sound like relief.** Play the same change the other way, over about 2 s.
- On a bad day the howl from the cliff should fade out as he passes the edge. He is then inside that wind.

## If it is approved

What I would make next, as loops: calm air, windy air, howl, and the exposed set in three layers (blow, hiss, cloth). Plus the whistle, if it is not cut.

What the code needs, on `survival/one-1`:
- A day wind that changes. Today it is always 1.2 m/s.
- The line of the cliff edge, and how far he is over it.
- A sound source at the cliff with a long reach. `Sfx` fades everything out at 45 m.
- `LoopSfx` sets the light wind's volume from the wind speed alone. It would need these states instead.

## Loudness

Measured from 4 s on, in demo 4 from 8 s on.

| Demo | Loudness | Peak |
|---|---|---|
| 1, normal day | -38.6 dB | 0.34 |
| 2, windy day | -29.1 dB | 0.35 |
| 3, bad day | -22.1 dB | 0.46 |
| 4, above the edge | -18.1 dB | 0.70 |

The four demos keep their true distance to each other. Set the volume once, on demo 4.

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
