# WORLD-CW-17: the first patrol (Coder 3, 12-23)

Built in `CrashWatch/` only. No file in `Swarm/`, `Loop/`, `Move/` or any shared asset was edited.
The CrashWatch master switch is still OFF on disk. The CW-17 switch is `patrolOn` (ON inside the crash start).
Raw numbers: `reports/world/crash-watcher/facts19*_seed1..3.txt`, `facts19cold*_seed1.txt`, `facts12worked_patrol_seed1..3.txt`.

## Gaps first

- **The bot cannot tell the fight length.** It aims straight at each unit and taps the trigger twice a second. It hit 7 or 8 of 47 to 64 shots at 10 to 25 m. Its fights lasted 13.5 to 17.5 s. At point-blank it hit 7 or 8 of 7 to 11 and the fight took 1.5 to 2.5 s. A person's fight lies somewhere between. The director's hand must tell.
- **The first evening is not nearly free.** The CW-16 table said 0.3 a second at 20:00. That was computed and it was wrong. Measured: 1.40 a second five seconds after waking, 1.62 by 21:00. The CW-16 report is corrected.
- **The patrol is deadly if he does not shoot.** Four units took health from 100 to 47 in about 5 s and to 25 in about 10 s. The run held him at 25, so he would have died about 12 to 15 s after the first bite. Whether that is "winnable by anyone" is the director's call. `patrolBiteHurt` and `patrolN` are live.
- **He cannot climb onto the hold's roof.** It is 3.9 to 4.2 m over the ground at fight spot 1. A Space climb takes a ledge up to 1.10 m. Fight spot 1 does not work on this model without steps or a ramp.
- **The Level Designer's plan and the laid model differ at the tail.** The plan's F5 is 22 m farther out than the model's F5 (the plan has (16.5, -53.6), the model has (19.0, -31.6)). All other fires match to 0.0 m. I put the tail ammo case at the model's own tail marker: 19 m from the plan's place, 45 m from the wake spot, on a wreck part 0.5 to 0.9 m over the snow. No bot took that case; only the hold case was taken. The plan's route C would run past a fire that is not where the plan shows it.
- **The ammo cases are stand-in boxes** (olive, 50 x 24 x 28 cm, named "CW-17 stand-in"). You allowed two; all five are stand-ins because no ammo art exists. A taken case lies flat. The pick-up is a tap of F, not the plan's 6 s open.
- **Patrol 1 comes at about 21:30 by the clock** when he does not take the axe (75 s), and about 20:55 when he takes it at once. The plan said about 21:10.
- **The plan's south-west case place lies in 5.4 m of snow on seed 1.** The code moves a case out of any drift deeper than 1 m (14 m aside there).
- **No art, sound or word for the patrol's arrival.** They are the swarm's own grey units. He sees them only by the fire light and the dark.
- **Not tested:** the second group on its own clock time (I forced a group of 3 on route B instead), a real person switching between rifle and axe in a fight, and the rifle's look on his back while he carries wood (it is hidden, not slung).
- **The fed nights with the patrol on used a stand-in for his trigger.** The night bot does not shoot, so the probe felled one unit within 10 m every half second. It proves the patrol does not break the night, not that the fight is right.

## What was built

- `CrashWatch/CrashWatchPatrol.cs` (new) and 23 new live numbers in `CrashWatchSettings`.
- **The rifle.** He wakes with the gun play's own rifle: 45 in the magazine and 1 spare (`startSpareMags`). Rifle only, no mods, no other guns.
- **The hands.** Hands empty = the rifle is out. A number key picks a bar slot and puts the rifle away, so the axe and the Loop work as before. The same key again brings the rifle back. Wood in his arms also puts the rifle away.
- **Ammo.** Five cases at the Level Designer's places. A tap of F within 2 m gives 1 magazine. He carries at most 6 spare.
- **The patrol.** 4 swarm units (health 20) appear 60 m back along route A. That is 45 s after he takes the axe, or 75 s after waking, whichever is first. They walk to the strongest crash fire. Within 25 m they go for him.
- **The second group.** 7 units at 22:30 on route B. Its own switch, OFF.
- **Late evening.** Nothing appears from 23:30. At midnight the living ones lose him and walk off.
- **Fire role.** Fully off (`dragsMax` 0), as you ruled.
- **Day-two trees.** One stand of 6 thin dead trees (15 cm, 4 m) at a seed-chosen gentle spot, 100 to 130 m from every crash fire and the wake spot.

## Bot runs (bugs only)

All runs: exit 0, 0 exceptions. 7 patrol runs on seeds 1, 2, 3 (plain, axe taken, fire held) all PASS; 5 of them were run again after the tail case moved and PASS.

| Check | Result |
|---|---|
| The plan laid on the site | 8 of 9 points fit to 0.0 m; F5 left out (see gaps) |
| Wakes with the rifle | 45 + 1 spare, 0.8 s after waking |
| Key 1, then key 1 again | rifle away and slot picked, then rifle out |
| Patrol 1 timing | 75.0 s after waking; 46.3 and 46.6 s when the axe is taken at 1.3 and 1.6 s |
| Where it appears | 69 m from him, 12 degrees off his line to the nose fire F7, 34 m from F7 |
| All four came and all four were shot | yes, every run |
| Left alone they bite | first bite 40.7 and 41.1 s after appearing (15 s after they come within 25 m) |
| Tap F at the hold case | spare magazines +1, the case empty, a second tap gives nothing |
| Stand planted and fellable | 6 of 6, 100 to 129 m out, none inside the cleared zone, felled in 4 strikes |
| A group on route B, then midnight | 3 came; at 00:20 none chase and they move away |
| Fed hull night with the patrol on, seeds 1, 2, 3 | lowest warmth 91 / 88 / 92, dead never, feeds missed 0 |

## Answers for the Level Designer

- **Unit speed:** 2.00 to 2.35 m/s (his walk of 2.18 m/s x 0.92 to 1.08). He walks 1.8 to 2.1 and runs 3.0 to 3.2. He can outrun them; he cannot out-walk them.
- **They cover 60 m to the 25 m line in about 25 s.** From there they reach him in about 15 s more.
- **Health:** 20. The rifle killed one with 2 body hits in these runs.
- **Damage:** 14 per bite, one bite per 1.1 s per unit, within 1.35 m.
- **The hold's roof:** 3.94 to 4.15 m over the ground at fight spot 1 (the hull's highest point is 4.1 to 4.3 m). The hold's floor is 0.05 to 0.15 m. A Space climb reaches 1.10 m. So no.
- **The real cold from 20:00** (in the open, or 8 m from the wake spot; the same): from full he shivers after 39 s and freezes after 52 s. From 70 he shivers after 17 s.
- **A fight costs warmth only away from a fire.** The bot stood by the hull fire and lost none.

## Open grant (not asked now)

- To let them tear at the far fires but never at the hull fire or his pile: one line in `Swarm/SwarmLife.cs` near line 411. A static filter `public static System.Func<WoodPiece,bool> FireSkip;` read in the burning scan. You said you ask for it after the director has played the patrol.

## Dropped by the director (12-22 late)

- The wake time stays 20:00. The wake-earlier facts are not in this report.
- No lead to the hull. Nothing was built for it.

## Update 12-23 (the Lead's six rulings)

Gaps first:

- **Route A passes no log fire today.** Since the hull night (CW-11) the fire points F6 and F7 are not log fires. Only the small hull fire burns at the nose (about 7 kW, inside the hull). So "their shapes crossing a fire's light" rests on that one small fire. No bot can judge it and I took no picture.
- **Nobody has listened to the cue or the legs.** The loudness numbers below are read from the game, not heard.
- **The fight length is still the bot's.** With 3 units its fights took 4.6 to 15.5 s. One run hit nothing with its first 43 shots.

What changed:

- **Start values:** `patrolN` 3, `patrolBiteHurt` 8. Left alone, three units took him from 100 to 92 / 71 / 43 at 0 / 5 / 10 s after the first bite. Lowest 35 before the bot shot.
- **What he would notice first before this change:** nothing until about 25 m. The swarm's own legs sound is scaled for 20 to 25 units, so three of them play at about 0.1 of full.
- **Smallest thing, built, no new art:**
  - Sound's own wave cue (`wave_cue_legs`) plays once as they appear, from their bearing (`patrolCueVol` 0.9; 0 turns it off).
  - On my patrol only, the legs are at full loudness with 4 units, not 20 (`patrolHeardFullAt`). Measured: far legs 0.52 of full from the first second, near legs up to 0.68.
  - They walk the route's own points (`patrolWalksRoute`). They pass 0.2 to 3.6 m from the nose and 0.6 to 5.0 m from the old F6 place, about 20 and 27 s after appearing.
- **Clock:** unchanged (45 s after the axe, 75 s after waking).
- **Ammo cases:** Art's grey-box `CF_AmmoCase_Closed` and `CF_AmmoCase_Open` (main 09a9cd494) are in `CrashWatch/Resources/CrashWatch/`. Closed until taken, then open. A tap of F stays. The stand-in boxes are gone. They wear the plain grey-box material.
- **Bot runs:** 5 runs on seeds 1, 2, 3 (plain, fire held, axe taken): all PASS, 0 exceptions.
- **Laptop hand-over:** `reports/world/cw17/coder3-crash-night-laptop-handover.md`.
