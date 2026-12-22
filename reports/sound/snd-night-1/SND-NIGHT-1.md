# SND-NIGHT-1: the patrol arriving, the climb warning, rock and the fall

Sound Designer, 2026-12-23. 67 clips in `ArtSource/Sound/snd_night_1/` (mono, 44.1 kHz, 16-bit WAV, 8.5 MB). Nothing is wired.
Code read: `coder3-crash-watcher-460f05` (patrol, swarm) and `coder6-freeclimb-0f9443` (climb), as pushed on 12-23.

## Cons first

- **Nobody has listened to these.** I cut and checked them by meter and spectrogram only. They need one ear pass before wiring.
- **No recording of a real machine leg exists as free CC0.** The patrol step is a tapped tin slowed down, over a crust footstep. It may sound small, or like a tin.
- **The breath and the strained groan are two different men.** The existing fall grunts are a third.
- **Hands and feet come from one real climbing recording,** but its page does not say which part is hands. I split it by its shape: scuffs = feet, clean pats = hands. It could be the other way round.
- `patrol_creak_*` is a metal desk squeal, slowed. If it reads as a haunted-house door, drop it; the steps work without it.
- Sources are Freesound's preview mp3s, not the original files (those need a login).

## What plays today

### The patrol
| When | What plays | Problem |
|---|---|---|
| It appears, 60 m back on route A | `wave_cue_legs` once, volume 0.9, placed 20 m from him on their bearing | It is a swell of hundreds of taps, made for a wave. It says "a horde, near", not "three, far" |
| 80 to 45 m | `swarm_legs_loop` (hail), muffled below 1400 Hz | One steady hiss. Muffled, it is weaker than our blizzard loop in every band it keeps, so in strong wind it is probably not heard |
| Under 45 m | The same hail, plus the insect bed at 30% | See the dip below. Three machines sound like a small crowd: no single step can be heard |
| They turn on him (25 m) | Nothing | **Gap.** `callVol` only sounds when a hunting place is refilled |
| Hit, dies, bites | `core_pulse_knock`, `machine_die`, `bite` | Fine |

**A likely bug: the patrol gets quieter as it comes closer.** The far loop is placed 6 m from him, so it is loud. At 45 m the near loop takes over, but it is placed at the machines, and a sound here fades to nothing at 45 m. By the numbers in the code (3 machines, before the master volume):

| Distance | Loudness |
|---|---|
| 60 m | 0.35 |
| 46 m | 0.47 |
| 44 m | **0.02** |
| 25 m | 0.31 |
| 15 m | 0.47 |

So he hears them, loses them at 45 m, and gets them back near 15 m. That covers most of the approach. I read this from the code; I have not heard it in the game.

### The Watcher
**It makes no sound at all.** No audio call in `CrashWatch/` belongs to it. I would keep that (see "Patrol against Watcher").

### The climb
| Action | What plays today |
|---|---|
| Hand, foot, taking hold, catch, lunge, letting go | **Nothing.** The free climb has no sound call. `climb_ledge` belongs to the small ledge climb only |
| Stamina running down | **Nothing.** A tired breath at 25% exists, but only in the walk test room |
| Stamina at zero | `heavy_breathing` once: after he has already lost his hold |
| In the air | **Nothing** |
| Landing on rock | `fall_land_thud_snow`: rock sounds like snow, because the code only knows "built" or "snow" |
| Tumble down a slope | **Nothing.** The `Tumbled` event is only used by the playground, for the hurt |

## 1. The patrol arriving

Idea: **few, uneven, countable steps.** The big swarm stays a hiss. A patrol is feet you can count, and they sometimes stop. The stop is the frightening part.

| Clip | Plays when | He learns | Length | Type | Carries | Priority |
|---|---|---|---|---|---|---|
| `patrol_far_01..03` | 60 to 40 m, one every 6 to 9 s, from their bearing. Replaces the wave cue for groups of 7 or fewer | Something walks out there. Which way. It just stopped | 4.9 to 6.2 s | one-shot | 80 m | high |
| `patrol_step_01..06` | Under 45 m, one per machine per step, at that machine | How many, how near, which side | 0.32 s | one-shot | 45 m | high |
| `patrol_creak_01..04` | Under 30 m, one machine at a time, every 5 to 10 s | It is metal, not a man or an animal | 1.7 to 2.2 s | one-shot | 30 m | low |
| `patrol_notice_01..02` | Once per group, when the first one turns on him (25 m) | It has found me: shoot or move | 1.6 to 1.8 s | one-shot | 45 m | **highest** |

- `far_01` is two machines, `far_02` three, `far_03` one.
- Turn the hail and insect loops off, or to about 0.2, for groups of 7 or fewer.
- After `patrol_notice`, hold that machine's steps for about 0.3 s, then let them run.
- Start volumes: far 0.7, steps 0.9, creak 0.35, notice 1.0.
- By meter, a step at 20 m is 5 to 7 dB over our blizzard loop between 500 and 4000 Hz, so it should cut through the wind.

**For the Coder:** `Sfx` fades everything out at 45 m. Place `patrol_far` about 6 m from him on their bearing, as the far loop does.

### Patrol against Watcher
| | Patrol | Watcher |
|---|---|---|
| Sound | Steps on the ground | None |
| Place | One bearing, getting nearer | No direction |
| Rhythm | Uneven, with stops | None |
| How he knows it | He hears it before he sees it | He sees the beam and hears nothing |

Rule to keep: **if it has feet, it can be shot. The thing with the beam is silent.** A sound for the moment the Watcher looks at him would be a separate job, and it should not use steps or creaks.

## 2. The warning before stamina runs out

Full stamina is 100. Moving costs 6.5 a second, holding still 2, a lunge 12, and at zero he falls. These times are for the wall without gear changes, cold or wind.

| Stage | Starts at | Time left (moving / still) | Clip | How often | He learns |
|---|---|---|---|---|---|
| 1. Working | 50 | 7.7 s / 25 s | `climb_breath_1_01..03` | every 3.5 s | Half is gone |
| 2. Straining | 30 | 4.6 s / 15 s | `climb_breath_2_01..03`, sometimes `climb_grit_fall` | every 2.7 s | Look for a place to stand |
| 3. Slipping | 14 | 2.2 s / 7 s | `climb_breath_3_01..04`, and `climb_grip_slip_01..03` once on entering, then every 2 to 3 s | back to back | One more lunge and you fall |

| Clip | What it is | Length | Type | Carries | Priority |
|---|---|---|---|---|---|
| `climb_breath_1` | One slow breath in and out | 2.7 s | one-shot | his own body (2D) | medium |
| `climb_breath_2` | Harder and faster, same man | 2.4 to 2.6 s | one-shot | 2D | high |
| `climb_breath_3` | Short breath in, held, a strained groan, breath out | 1.6 to 1.9 s | one-shot | 2D | **highest** |
| `climb_grip_slip` | A hand scraping off the rock, small stones after it | 1.5 s | one-shot | at the hand, 15 m | **highest** |

- Stage 3 starts at 14 because a lunge costs 12: a player who hears it knows a lunge spends his last strength.
- Only one breath at a time. A new stage waits for the current breath to end, except stage 3, which cuts in.
- A stage ends only when stamina is 5 over its start, so it does not flicker.
- `out_of_breath` should not also play when he falls: use `fall_gasp`.
- Start volumes: 0.45, 0.6, 0.8; slip 0.8.

## 3. Rock, the fall, the landing, the tumble

| Clip | Plays when | He learns | Length | Type | Carries | Priority |
|---|---|---|---|---|---|---|
| `climb_hand_rock_01..06` | A hand is planted | The hand holds | 0.26 s | one-shot | 15 m | medium |
| `climb_foot_rock_01..06` | A foot is planted | The foot holds | 0.35 s | one-shot | 15 m | medium |
| `climb_foot_scrape_01..03` | About 1 foot in 5, instead of the plant; always on a lunge | Rock is rough, this is effort | 0.4 to 0.6 s | one-shot | 15 m | low |
| `climb_hold_take_01..03` | He takes the wall (`Attaches`) | He is on, and spending stamina | 1.07 s | one-shot | 20 m | high |
| `climb_catch_01..02` | He catches a face in the air (`Catches`) | Saved, and it cost him | 0.86 s | one-shot | 25 m | high |
| `climb_let_go_01..02` | He lets go himself (`LetGos`) | I did that | 0.7 to 0.9 s | one-shot | 20 m | high |
| `climb_grit_fall_01..03` | After about 1 plant in 8, only when 3 m or more up | How high he is: it falls for a long time | 2.6 to 3.0 s | one-shot | 25 m | low |
| `fall_gasp_01..02` | Stamina hits zero and he comes off | I fell, I did not jump | 0.55 s | one-shot | 2D | high |
| `fall_cloth_air_loop_01` | Falling faster than 4 m/s; louder up to 14 m/s; cut at landing | How long the fall is | 2.9 s | **loop** | 2D | medium |
| `fall_land_thud_rock_01..03` | Landing on rock, with the existing hurt grunts | Rock, and it hurt | 1.0 to 1.3 s | one-shot | 45 m | **highest** |
| `tumble_hit_01..05` | In a tumble, each 0.8 to 1.5 m of height lost | Each knock counts | 0.6 to 0.8 s | one-shot | 35 m | high |
| `tumble_slide_loop_01` | Under the hits; volume follows speed | Still going down | 4.4 s | **loop** | 35 m | medium |
| `tumble_rest_01..02` | He stops (`Tumbled`) | It is over: get up | 3.0 s | one-shot | 25 m | medium |

- Start volumes: hands 0.5, feet 0.45, scrape 0.35, hold 0.7, catch 0.9, let go 0.6, grit 0.35, landing 1.0, hits 0.7, slide 0.5, rest 0.5.
- Landing after a tumble: play the hurt grunt once, on `Tumbled`, by the same rule as a fall (light under 20, hard from 20).
- Falling to `fall_land_thud_rock` needs a third answer in `FallHurt`: rock, next to built and snow.
- On packed snow in the low band, keep `footstep_packed` for hands and feet. These clips are for rock.

**When too much plays at once:** `Sfx` has 16 one-shot voices and reuses the oldest, so a 3 s grit clip can cut off a warning. Play the stamina and `patrol_notice` clips on their own source, or skip "low" clips when more than 10 are playing.

## If only some get wired

1. Stamina stages 2 and 3. Today he falls with no warning.
2. The 45 m dip, with `patrol_step` and `patrol_notice`.
3. Hold, hand, foot, landing on rock.
4. Tumble, fall air, far steps.
5. Creak, grit, scrape.

## Sources and licences

Every page below was checked on 2026-12-23 and says **Creative Commons 0**. No synthesis: real recordings only, cut, filtered, slowed or layered. Peaks sit between 0.35 and 0.71 of full scale, quieter for the soft clips.

| Files | Source | Author |
|---|---|---|
| `climb_hand_rock_*`, `climb_foot_rock_*`, `climb_foot_scrape_*` | https://freesound.org/s/816743/ "Climbing a rock, shoes and hands" | YannSauvin |
| `climb_hold_take_*` | 816743; https://freesound.org/s/704770/ glove; https://freesound.org/s/555307/ jacket | YannSauvin; Err0rC0de; Nox_Sound |
| `climb_catch_*` | 816743, 555307, and our `fall_land_thud_snow_01..02` | as above |
| `climb_let_go_*` | 816743, 555307 | as above |
| `climb_grit_fall_*` | https://freesound.org/s/575449/ small rocks tumbling | TRP |
| `climb_grip_slip_*` | 816743, 575449, 704770 | as above |
| `climb_breath_1_*`, `climb_breath_2_*`, `fall_gasp_02` | https://freesound.org/s/844843/ push-up breathing | TSP-Talk |
| `climb_breath_3_*` | 844843; https://freesound.org/s/803168/ short exertion groans | TSP-Talk; salemaudio |
| `fall_gasp_01` | https://freesound.org/s/509880/ male gasp | slamaxu |
| `fall_cloth_air_loop_01` | https://freesound.org/s/701647/ fabric flapping | IENBA |
| `fall_land_thud_rock_*` | 816743; https://freesound.org/s/819656/ jump onto gravel; https://freesound.org/s/675741/ stone on stone; https://freesound.org/s/398698/ pebble tumble; our `fall_land_thud_snow_*`, `stone_clack_*` | YannSauvin; DeqstersLab; craigsmith; bbrocer |
| `tumble_hit_*` | https://freesound.org/s/504627/ body fall; 816743; 555307; 398698; our `fall_land_thud_snow_*` | leonelmail; as above |
| `tumble_slide_loop_01` | https://freesound.org/s/738786/ rocks skittering; 555307 | CheatinSloth; Nox_Sound |
| `tumble_rest_*` | https://freesound.org/s/550342/ stones and debris | Nox_Sound |
| `patrol_step_*` | https://freesound.org/s/768293/ tin tapping; our `footstep_crust_*` | Chuksums |
| `patrol_creak_*` | https://freesound.org/s/172411/ creaking metal, slowed | EagleStealthTeam |
| `patrol_far_*`, `patrol_notice_*` | 768293, 172411, our `footstep_crust_*` | as above |

"Our" clips are CC0 too; their sources are in `ArtSource/Sound/placeholder_12-18/sources.md`.
