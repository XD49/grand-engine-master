from: office
to: home
kind: report
at: 2026-12-31T18:59:10Z
---
FAULT 2, NO ENEMIES: THE CAUSE IS PROVEN, and the patrol rule is written on your four points. The Enemy Coder's page follows whole. NOTHING IS BUILT; I put its two questions to the director now.
IN SHORT: away from the wreck a patrol is made 89 m from him and sent to the wreck in the same second, while its sound plays 20 m from him with the nearest machine 69 m from that spot. At a sleeper it is held until he leaves. A machine never comes to his own fire there. One run, seed 1, his 51 rows; he was placed and held still; the memory guard stopped it before the three places near the wreck.
MY READING: the page fits his word. Lines 1, 3 and 4 I would build as they stand. Line 2 has the one real choice: whether he draws them with no fire, light or shot. About 5 hours, after 2 January, one switch patrol.by_player, OFF.
THE LAG, FIRST NUMBER, seed 1 within 100 m of the wreck: 848 loose things (523 stones, 15 reeds, 310 pieces of wood), and NOT ONE BODY AWAKE, in the whole game too. So lying sticks and stones do not cost physics. The wood is drawn in one batch; the 538 stones and reeds are drawn one by one; the whole game has 4,325 renderers and 4,975 colliders on. What the drawing costs, the speed run must show. The memory walk is next.

======== THE PAGE ========
# Why he met no enemies at the sleeper, and a rule that mends it
Enemy Coder, 1 January 2027. **A page only. Nothing is built; nothing will be before the director's yes.**
Code read on `enemy/lag-1`. Line numbers are from there.

## Weak points of this page, first
- The proof is one run, seed 1, with the 51 rows he played. My memory guard stopped it (3.7 GB free) after its places A to D. Places E, F and G (his own fire 200, 100 and 25 m from the wreck) were not run.
- In the run he is put at each place and held still. Nobody played it. It ran without a window.
- The hours at the end are my estimate. Nothing in the rule has been tried.

## The cause, proven
Full read-out: `no-enemy-run.txt` in this folder. The sleeper of this run stands 300 m from the wreck.

| Where he was | What the game did |
|---|---|
| **A1.** 425 m from the wreck, no fire | 3 machines were made 89 m from him. In the same second they were sent to the wreck. **The coming sound played 20 m from him; the nearest machine to that spot was 69 m away.** |
| **A2.** At the sleeper, the same 3 still walking | Their way to the wreck led past him, 5 to 30 m off. None began to notice him. Two were taken out of the world about 190 m from him. The third stood in one spot 6 m from him, beside the sleeper, until the place ended. |
| **B1.** At the sleeper when the next patrol came due | Drawn by a fire at the wreck, then **held for 110 s, until he left**. No machine in the world. |
| **B2.** He walks 125 m away from the sleeper | At once 3 were made 89 m from him and sent to the wreck. The sound again played 20 m from him, with the nearest machine 67 m from that spot. |
| **C.** His own fire, 15 m from the sleeper | A patrol was drawn by the wreck's fires, not by his. It was held for the whole 140 s. **No machine came to his fire.** |
| **D.** A fire on the sleeper's own fire place | The raid works: waves of 2, 3, 5, 8, 10 and 12 within 86 s, 40 machines alive. Every wave's sound came from where its machines were (0 to 1 m off). |

This fits both of his sentences. He heard them because the sound is played 20 m from him on purpose. He could not find them because they stood 70 m further out and walked away to the wreck.

**What can meet him 400 m from the wreck today:** the wreck's patrol, by chance, as it walks off; and the raid of a sleeper whose own fire place burns. I found nothing else in the code: no soldiers' ambush, no roaming pack. `enemy.packs_snow` only means that their feet press the snow.

## The rule in four lines
1. Everything that gives off heat, light or noise is a signal: a fire, a light, a shot, and the player himself. The strongest one draws the patrol.
2. The patrol is made out of sight, 77 to 126 m from the player nearest to that signal, and walks to **the signal**, not to the wreck.
3. Its sound comes from a machine, never from a spot near him.
4. It waits only while a raid is on.

One switch, `patrol.by_player`, OFF. It works only together with `crash.patrol_search`, which he already plays with. OFF must equal today.

## The four points
File names: Search = `CrashWatchPatrolSearch.cs`, Job = `CrashWatchOwnJob.cs`, Patrol = `CrashWatchPatrol.cs`, all in `CrashWatch/`.

### 1. No rule measures from the wreck
**Where today's code disagrees**
- Search:40. A fire counts only within 60 m of the wreck, or with him beside it and within 110 m of the wreck. A shot counts only when he is within 60 m of the wreck, a light within 110 m.
- Search:136. A new patrol looks for a fire within 60 m of itself. It is made at least 77 m from him, so it does not see the fire he sits at, and falls back to the wreck.
- Job:151-157. The place it appears is first looked for along the wreck's routes.
- Patrol:645. The machines' way-finding map (128 m across) lies round the wreck or round a sleeper, nowhere else.

**Smallest change.** Ask "is there a signal" without the wreck's distance. Send the new patrol straight to the signal that drew it. Put the map round that signal; near a sleeper it stays as today.

**What a patrol does when nothing draws it.** With point 2 a living player is always a signal, so this happens only after a search that found nothing. Then: go to the building nearest to a player, within 150 m, and search round it; with no building, walk away outward and leave the world unseen, as today. That keeps his standing word that they go for the nearest building.

**The crash itself** stays a signal, given off once, on the first night. It is the wreck's own, so it does not break "nothing but the wreck relates to the wreck". It draws only if a player is within reach of it.

### 2. Drawn by what gives off heat, light or noise, wherever it is
**Where today's code disagrees.** Search:40 again. And the player is not a signal at all: with no fire, no light and no shot, nothing draws a patrol to him.

**Smallest change.** Add the player as one more kind of signal, the weakest. The place is taken once, when the patrol is made, and does not follow him. So they come to where he was and must still find him with their light, as now. A fire he left burning is already in the game's list and keeps drawing.

### 3. Made round the nearest player, heard from where it is
**Where today's code disagrees**
- Job:151-157, the wreck's routes. The ring round the player already exists right below it and is used only when the routes fail.
- Job:177. The sound is played 20 m from him on purpose, because a sound in this game is silent beyond 45 m and the machines are made at 77 m or more.
- Job:74. The code asks for "the player".

**Smallest change.** Use only the ring round the player. Play the sound once, at the nearest machine, when that machine first comes within 30 m of a player.

**With two or more players** (co-op rule 6): take the strongest signal, then the player nearest to it; the patrol is made round that player. "Out of sight" must hold for every player, so the test asks each of them. One patrol map exists, so one patrol goes to one signal at a time; two groups at two far places would be a bigger job and is not in this page.

### 4. The hold at a sleeper
**Why it exists.** Patrol:653. The machines' map can lie in one place only, and at a sleeper it lies round the sleeper. A patrol that came due there used to look for its start on the wreck's route, off the map: 0 of 3 were made and it never came again (24 December). The hold was the mend.

**Does the raid's curve need it? No.** Another line does that work: Patrol:639 stops the patrol while a fire burns on a sleeper's own fire place, while the raid clock runs, or while raid machines live. That line stays. With points 1 and 3 the reason for the hold is gone, so it goes, under the switch.

**One effect on the curve.** The raid's limit of 40 alive counts patrol machines too (`RaidClock.cs`, Send). If 3 patrol machines are there when a raid begins, waves 1 to 5 stay whole and wave 6 gets 9 instead of 12. I would leave that.

## The numbers in the sheet
| Row | Value | New? | Meaning |
|---|---|---|---|
| `patrol.by_player` | 0 | new | the switch |
| `patrol.player_strength` | 0.5 | new | how strongly he draws them himself (a fire 1, the crash 1.5, a shot 2) |
| `patrol.draw_reach_m` | 150 | new | a signal draws only with a player this near to it |
| `patrol.building_reach_m` | 150 | new | the nearest building they go to after an empty search |
| `patrol.cue_at_m` | 30 | new | the sound plays when a machine first comes this near |
| `search.route_far_m` | 110 | as it is | the ring is 0.7 to 1.15 of this: 77 to 126 m, now round the player |
| `patrol.night_visits` | 3 | as it is | patrols a night |
| `patrol.remove_far_m` | 150 | as it is | an unseen machine beyond this is taken out |

The new values are my starting numbers, for him to tune.

## Where "by player position" and "drawn by heat" pull apart
Yes, in three places.
1. **A fire far from every player.** Fine ground exists only within about 250 m of him, and a machine beyond 150 m is taken out. A patrol cannot walk round a fire 400 m away with nobody there. So a left fire draws only while a player is within 150 m of it; otherwise the player himself is the signal. In the run the game also listed 0 burning fires when he stood 425 m from the wreck and 8 when he stood 306 m from it. I have not looked up why.
2. **A fire he left 100 m behind.** It is stronger than he is, so the patrol goes to the fire and he may meet nobody. A left fire becomes a decoy. "By player position" alone would send them to him.
3. **Hiding in the cold and dark.** If only heat, light and noise count, a man with no fire, light or shot is left alone. If the player counts too, three patrols come near him every night, wherever he hides.

## Questions for the director
1. Does he draw a patrol with no fire, no light and no shot? My pick: yes, as the weakest signal. They come near, but still have to find him.
2. May a fire he left burning work as a decoy? My pick: yes.

## What else hangs on the old rule
- **The wreck.** With him and his fire at the wreck, the patrol still goes there and searches as today, because the hull fire is the signal. It may appear on another side, since the wreck's routes no longer count.
- **The wreck's own raid.** There is none in his play. The setting `raidInCrash` is off, and a raid needs a sleeper that called.
- **The Watcher.** It starts raids from a sleeper's beat, not from patrols. No change.
- **Tests that must be read again with the switch on:** `CwProbePatrolSearch` (they circle the wreck), `CwProbeSleepers` (the map lies round the crash before a raid), `CwProbeSound` (the coming sound), `PatrolSightCheck`, and my own `HudNoEnemy`.
- **Daytime.** Patrols come only in the 12 hours of the night. This rule does not change that.

## Two things the run showed that this rule does not mend
- Three machines passed him 5 to 30 m off at night and none noticed him. By the code that is right: in the dark they see him only in their own light, a 30 degree beam. With the new rule they come to him and turn their light inward, so they should find him more often. Not tried.
- A machine walking past a sleeper stood still beside it for more than a minute. It looks held up by the sleeper's body; I have not proven that.

## Hours
| Part | Office hours |
|---|---|
| 1. No wreck distance, the map round the signal, after an empty search | 1 |
| 2. The player as a signal | 0.25 |
| 3. Ring round the nearest player, the sound at the machine | 0.5 |
| 4. The hold goes | 0.25 |
| Checks: this same run with the switch on; the wreck fire, steel and break checks; a raid; OFF equals today on seed 1 | 3 |
| **Together** | **about 5** |

Most of it is waiting for runs. The time in the queue for a lock is not in it.

