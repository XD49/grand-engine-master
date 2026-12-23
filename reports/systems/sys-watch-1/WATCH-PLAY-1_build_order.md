# WATCH-PLAY-1: the first Watcher raid, build order for one coder

Systems, 24 Dec 2026. The rules are in `SYS-WATCH-1.md` (version 6). This page is only what to build, in which order, and what is a live setting.
Nothing here is ordered until the Lead says so. Every number is a starting value.

**The rule being tested:** once found, he is free only when wanted reaches zero. It rises while the Watcher sees him, and falls while it cannot see him well.

## Traps first (read in the code at `55a991fd8`; the light at `d3e0893a6`)

1. **Do not copy the siege scene.** `FirstRaid` turns itself on by the scene name `Survival_SiegePlay`. A copy under a new name loses the first raid without any error. Build a switch in the same scene.
2. **The machines find their way only inside a 128 m window round the sleeper** (`SwarmRig.windowM`). Outside it they run straight at the target. `Spot()` in `SwarmSleeper` also refuses any place outside it. A chase needs its own way to choose a place, or the window must move with him (`SetSite`). The cost of moving it is not measured.
3. **The wave is made inside `Pulse()`.** Fire out stops both. The raid clock must stand outside the sleeper, or the raid will still stop with the fire.
4. **A carried core beats, calls machines within 120 m, and ends at 150 m** (`escapeM`). A dropped core pulls the whole swarm. All of that must be off with the new switch on.
5. **Today's beam finds the ground from the terrain generator** (`T.Gen.Height`). The siege field is not made by the generator. Use the host's own ground there.
6. **The Watcher lives in the crash world only** (`CrashWatchRig`). The siege scene has no Watcher, no trees and no roof.
7. **The gun has no "shot fired" event.** `LoopGun.Shots` is a counter. Read it each frame.
8. **Coder 2's light already narrows while it searches** (`ribbonFits`). That is against the decision. While it searches it must stay at `beamEndWidthM` = 160. Only a lock narrows it.
9. **Its dimming goes by place, not by lock.** `Dim()` darkens the view whenever he is inside the width it is given. Give it 160 m and the world dims while it only searches. The dimming must follow the lock.
10. **It has no shadows yet.** It shines through rock and roofs, so he would see light on himself while he is hidden.
11. **Its colour starts at yellow** (`pick`). It must be white.

## Before step 1

- **Build on the ONE-1 branch,** with the new character. The siege is already joined there (`survival/one-1`, sha 1). No scene with the old mannequin.
- **Wait for the ONE-1 step that puts the new character in the siege scene.** Building before it means doing the player's side twice.
- **Coder 2's light (`survival/watch-beam-1`) must be merged.** It already takes the place, width, colour and strength from outside: `WatchBeamRig.Set(...)`. Flicker can be made with the strength.
- **It still needs two things before the first play:** dimming on lock only (trap 9), and shadows behind rock, walls and roofs (trap 10). Steps 1 and 2 can start without them.

## The order

Size: S = small, M = medium, L = the biggest piece. The director can play after steps 3, 4 and 5.

### Step 1. The gaze (M)

**Build**
- One switch, `watcherRaid`, off by default, on the test panel. Off = the first raid exactly as now.
- An eye point high up, 2.2 km from the field and about 1000 m up. The present beam runs from it to the light on the snow. No body.
- Six states: **wandering, turning, locked, lost, searching, blind.** Lost = the 5 s on the old spot.
- **White. 160 m wide in every state but locked and lost. There it is 12 m.** The world dims in locked only.
- One switch for the test: on lock-on, white turns to orange with a strong sound. Off at first.
- A test key that calls it to where he stands.

**Done when:**
- The wide light turns to him, narrows to 12 m on him and follows. The world dims only then.
- His walk never shakes it.
- His sprint on firm snow leaves it in about 5 s. In ankle-deep snow it takes about 12 s.
- If he keeps sprinting in the open, it locks on again about 13 s after the first lock.

### Step 2. The pulse calls it, and the raid gets its own clock (M)

**Build**
- Sleeper B on the open flat is the one pulse source. Sleeper A stays unlit.
- A beat calls the gaze only when he is free. While he is found, a beat does nothing.
- Fire out before the gaze has settled: the call is off.
- Found: the raid clock starts. The table is below. It uses today's sides, distances and group shapes.
- The last blast stays, and stops the clock for 10 s.
- A pulled or dropped core is silent.

| Wave | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 |
|---|---|---|---|---|---|---|---|---|---|
| Seconds after found | 0 | 22 | 42 | 60 | 75 | 86 | 96 | 103 | 108 |
| Machines | 2 | 3 | 5 | 8 | 10 | 12 | 13 | 15 | 16 |

One wall breaker comes with wave 8, as today. At most 40 are alive at once, as today, so late waves may be smaller.

**Done when:** a lit fire starts the raid about 10 s after the first beat. Putting the fire out then does not stop it. The switch off gives today's raid, and its old checks still pass.

### Step 3. Wanted, hiding and the chase (L). First play for the director

**Build**
- The sight check, four times a second: is he in the light, and is a straight line from the eye to his head or hips free? Solid things block it. Trees and a blizzard make it "poorly".
- Wanted, 0 to 100, with the rates below. Zero = free.
- The search after it loses him: 5 s on the spot, then 160 m wide. 3 s in the open inside it = locked again, and wanted rises 10.
- A blizzard or trees never give a new lock.
- If he is behind cover when the gaze settles: wanted is 60, and it goes straight to the wide search.
- The chase: one wave each 15 s, after the assault, or as soon as he is more than 40 m from the sleeper with the core. It comes from the Watcher's side or behind him, 40 to 55 m from him, never within 25 m.
- Machines with no sight of him go to where the eye last saw him.
- Free: no new waves. Living machines lose him, and leave after 90 s.
- He dies: free.
- **Cover to add:** one stand of about 20 bare trunks, and one flat roof on posts. The rock face at sleeper A is already there. Grey boxes will do.
- **Blizzard:** one test-panel switch. If the scene cannot start one simply, leave it out and say so. The trees test the same rule.
- **How he reads it:** the light's size, the dimming, its brightness and flicker, and one held tone that climbs and sinks.
- The small eye mark, off, with its own switch.

**Done when:** a bot standing in the open never gets free. A bot that sprints and rests in the open does not either. A bot in the trees gets free 60 s after wanted 60. A bot under the roof does it in 30 s. All three are repeated with the fire out.

### Step 4. The flashbang (S to M). Second play

**Build**
- A box with two flashbangs beside the start. He can carry two. The box refills on a restart.
- Thrown with the same keys as any thrown thing in the new character's set.
- It stuns every machine for 2 s, and blinds the eye for 10 s if it goes off in the light under open sky.
- The last blast of the core blinds the eye in the same way.

**Done when:** wanted falls by 20 during the blind time, and no wave comes in it. If he sprints on in the open, the next lock comes about 18 s after the flash. A second one within 20 s stuns the machines but not the eye.

### Step 5. Two scouts (M). Third play

**Build**
- Two lone walkers with one lamp each, 40 health, that never bite. A swarm machine in another shape and colour is enough.
- They patrol a wide ring round the field, on opposite sides.
- They walk to a beat, a gunshot or firelight. They turn the lamp on him within 40 m if nothing is between.
- The call is a rising sound for 8 s. Then he is found. If he is already found, wanted rises by 10.
- Shot, flashed or out of sight: the call starts again from zero.

**Done when:** a scout with no wall between finds him. With a wall between it walks past. A shot at one brings the other.

## Live settings

All on the test panel, in one group, saved with the panel's own save.

| Group | Setting | Start | Range |
|---|---|---|---|
| **Gaze** | Turn speed, degrees a second | 15 | 5 to 60 |
| | Settle time, s | 5 | 0 to 15 |
| | Light width when locked, m | 12 (decided) | 6 to 120 |
| | Light width when searching, m | 160 (decided) | 12 to 240 |
| | Orange and a strong sound on lock-on | off | off / on |
| | World dims by, when locked | 0.45 (Coder 2's) | 0 to 0.9 |
| | Follow speed, m a second | 2.3 | 1 to 5 |
| | Stays on the lost spot, s | 5 | 0 to 15 |
| | Search reach, m | 80 | 20 to 200 |
| | Search speed, m a second | 10 | 2 to 40 |
| | In the open before it locks on again, s | 3 | 0 to 10 |
| **Wanted** | When found | 60 | 10 to 100 |
| | Rise, seen well, each s | 0.4 | 0 to 3 |
| | Fall, seen poorly, each s | 1 | 0 to 5 |
| | Fall, not seen, each s | 2 | 0 to 10 |
| | A shot stops the fall for, s | 5 | 0 to 20 |
| | A new lock adds | 10 | 0 to 40 |
| | A scout's call adds | 10 | 0 to 50 |
| **Raid** | Assault speed (1 = the table) | 1 | 0.5 to 2 |
| | Assault size (1 = the table) | 1 | 0.25 to 2 |
| | Chase wave each, s | 15 | 5 to 60 |
| | Chase size at wanted 60 / at 100 | 4 / 8 | 0 to 20 |
| | Leftover machines leave after, s | 90 | 10 to 300 |
| **Flash** | Machines stunned, s | 2 (decided) | 0 to 6 |
| | Eye blind, s | 10 | 2 to 30 |
| | Rest, s | 20 | 0 to 60 |
| | Carried at most | 2 (decided) | 0 to 6 |
| **Scouts** | How many | 2 | 0 to 6 |
| | Sees him from, m | 40 | 10 to 100 |
| | Hears a shot from, m | 200 | 0 to 400 |
| | Call, s | 8 | 1 to 20 |
| | Health | 40 | 10 to 100 |

The panel also shows, for testing only: the state, wanted, how well he is seen, and the seconds to the next wave.

**The first two to turn if it feels wrong:** "Fall, not seen" if escaping is dull or too easy, and "In the open before it locks on again" if the light feels unfair.

**Two that hang together:** if the search light is made narrower than 30 m, it passes a standing man in under 3 s and never locks on. Then lower the seconds or the search speed too.

## Cut from the first version

Home and the raid that hits it, making flashbangs, the scout's part, radar rings, scouts coming to a camp fire at night, the Watcher's body, a second player, higher tiers.
**So this version does not test decision 7** (a raid called at home still hits home).

## What it must answer

1. Does he know when he is found, when he is losing it, and when he is free?
2. Is letting wanted run down exciting, or is it waiting?
3. Does he still like the raid, now that he cannot stop it?

## Not checked

- No program was run and nothing was measured.
- How Coder 2's light looks and what it costs at 160 m wide. And which ONE-1 step brings the new character into the siege scene.
- The cost of moving the machines' path window while he runs.
- Whether 40 to 55 m is far enough to hide machines appearing on a clear day.
- The field is 260 by 180 m of firm snow. The 160 m search light covers most of it, so hiding there is about cover, not distance. It is too small for a long chase.
