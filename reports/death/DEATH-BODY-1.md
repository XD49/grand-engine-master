# DEATH-BODY-1: his things stay on the body where he fell

A page, no code. Written 1 January 2027 by Coder 5, from reading `origin/office/joint-16-found` at `276ea3144`.
Nothing was run. The branch stands on my worn-by-hand branch, because this job needs it. Paths are under `GrandEngine/Assets/_Survival/`.

## The rule

The director, 1 January, as the Lead gave it to me:

> "Item stay on the body that felled. And despawn the body take a long time (or never if possible). So the body stay there until someone retrieve the loot."

With what he approved beside it:

- He wakes at the wake-up spot with nothing.
- The world carries on. Nothing is loaded again.
- Everything he carried lies on his body: pack, worn things, gun, magazines.

This replaces his rule of 25 December (same world, everything fresh). It agrees with 19 December (guns stay on the body).

## The short answer

- **It can be built.** An old wake-up without a reload is still in the code and can be mended for this.
- **Never despawn is safe.** A body costs a few KB in the save and is only drawn when its ground is near.
- **The frozen soldiers' code carries half of it.** Their look, ground rule and hold F can be reused. Their contents cannot: they hold a count, not things.
- **It needs two other pieces first:** worn-by-hand (worn things must be real things) and the office's save by player.
- **The biggest risk is play, not code.** He wakes unarmed, without clothes, perhaps at night, perhaps far from his things. Today's reload hides that. Decision 1 gives him a burning fire.
- **The raid does not end when he dies** (decided 1 January). That is work in the raid's own files, not in mine. See section 6.

## 1. How death works today

**In the crash world:**

1. His health reaches 0. `FireScene/ColdBody.cs:202` `Kill` starts a fall clock and keeps the cause.
2. His keys are dead from that moment, except Alt+R, Alt+F5 and Alt+F9 (`CrashWatch/CrashWatchRestart.cs:98`).
3. After 2.2 s the world stands still and "You died (cause)." shows (`CrashWatchRestart.cs:296`).
4. After 3 more real seconds the restart comes by itself (`:294`). Alt+R does the same at once.
5. The restart throws the scene away, clears every static, and loads the same scene with the same seed (`:45-56`).
6. The screen stays black until the world is ready.

**What is made fresh:** all of it. The ground, fires, buildings, boxes, trees, loot, machines, clock, weather, pack, worn things and rifle.
**What is kept:** only the seed. The save file is not read by a death.

**The old wake-up is still there, and is cut off.**
At 2.5 s `ColdBody.DieStep` (`:208`) moves him to a wake place without a reload. The stop at 2.2 s always comes first.
It is the right way to build on, but five things in it are wrong for the new rule:

| The old wake-up does | The new rule needs |
|---|---|
| Wakes him at the night scene's start place (`NightScene.cs:91`) | His place in the hull (`CrashWatchRig.cs:1894`, `WakeAt`) |
| Sets the clock to morning and the weather to mild when free day is on (`NightScene.cs:326`) | The clock and the weather go on |
| Destroys what he carried (`LoopInventory.cs:587`) | It lies on the body |
| Gives him one match | No match (decision 2) |
| Leaves the head light, snowshoes, heater and rifle as they were | They go to the body |

**No fall is played.** `MixBody.Die` (`Anim/Mix/MixBody.cs:546`) has six death poses. I found no call to it in the crash world, only in a test scene and the food playground. Today the camera sinks and the picture goes black.

**These things already handle a death without a reload** (read, not run):

- The raid ends and the gaze lets him go (`Swarm/RaidClock.cs:78`, `WatchGaze/GazeCalls.cs:46`). **This must change, see section 6.**
- A stolen core drops where he fell (`Swarm/SwarmSleeper.cs:217`).
- The swarm loses him, and leaves him alone for 8 s after he wakes (`Swarm/SwarmLife.cs:37`).

**These have lived behind a reload, and each needs a look:** the crash patrol, the clothes lesson, the play log, and every static the restart clears today.

## 2. The body as a thing in the world

### What it is

| It holds | How |
|---|---|
| A lasting id | The `KeptId` shape: who made it + a counter. Maker = player id + 1, as the co-op page proposes |
| Whose it was | The player id (0 today) |
| Where and how it lies | World place, turn, and which death pose |
| When and why | The ground's play time, and the cause as a key, not a sentence |
| A whole pack | A real `Inventory`: 10 bar places, 30 pack places and the worn places, each thing where it was |

The pack is a real one so that nothing loses its state.
A hot stone keeps its heat, a tool its uses, a lamp its charge, a rifle its rounds, a heater what is in it.

**What goes on the body:** the bar, the pack, the piece in his hand, wood in his arms, everything worn, the rifle with its rounds, the magazines, the matches.
**What does not:** a log he dragged, a sledge and a stolen core. They stay in the world where they are.
**A piece that burns in his hand** falls beside him, still burning. It must not go out inside a pack.

**Where it is laid:** where he comes to rest, not where the fall clock started, or a man shot off a cliff would hang in the air.
If that is in water, it goes to the last solid ground he stood on, so the loot can be reached.

### How it is saved (agreed with the office on 1 January, built in its step 2)

One new block in the WORLD part of `Core/SaveParts.cs`, named `bodies`, version 1:

```
version
for each player who ever died:  player id, last body number used
count of bodies
for each body:
    id (8 bytes)
    player id
    world x, y, z, turn
    pose
    died at (play time), cause key
    length of the pack in bytes
    the pack
```

**What the office does in step 2** (1 to 3 as asked and agreed, 4 is new from the office's own ask):

1. **One writer for any pack.** `PackSave.Write` (`Loop/PackSave.cs:71`) is tied to the player's own bag today. Split it into "write this pack" and "find this player's pack". The player part and my body then use the same bytes.
2. **A thing's own state for lamp, heater and rifle.** Today they are saved as flags on the player (`Hud/World/CarriedSave.cs`), not as things. Worn-by-hand has the thing for it (`GearThing`). `SlotOut` must write it in full.
3. **Player id + 1 = maker**, as one agreed rule.
4. **A block nobody reads is kept and written back.** See "The switch turned OFF later" below. `Core/SaveParts.cs` is the right place for it, so it holds for every block, not only mine.

**Where the id's counter lives:** in this block, so the body does not need `kept.store`, which is off and has not been tried together with the pack save. If the store is on, both raise each other's counter at a load (`KeptStore.RaiseCounter` exists), so no id is given twice.

**Why not in the land page, as the storage box does:** a page holds only numbers under a name. A body in the world part is also easy to find when its ground is far away, for a map mark or a second player.

### Can the frozen soldiers' code carry it?

| Part | Use it? | Why |
|---|---|---|
| Frozen look (`Camp/FrozenDead.cs:326`) | Yes, changed | It bakes the player's own body into a still shape. I would bake the death pose he really ended in |
| Ground rule (`:106`) | Yes, changed | Shown only when its ground is loaded. Theirs sets the height once; mine must each time the ground comes back |
| Hold F to search, and its arm movement | Yes | Same key, same movement, known to him |
| Contents | No | A soldier has a number of scraps |
| Wreck search contents (`CrashWatchSearch.cs:69`) | No | Words and counts. What does not fit stays, which is right, but a thing's state is lost |
| Id and save | No | No id. "Searched" is matched by place within half a metre |

So: a new small part that borrows their look, and holds a pack as a storage box does.

### Taking the things back

- **First version:** hold F. Everything that fits goes into his pack. The rest stays on the body, and the line says what did not fit and why (room or weight).
- Nothing is worn or put in his hand by itself. That is the worn-by-hand rule.
- **Later:** the body opens beside his pack in the one window, and he picks. That window is the office's. The storage box has no such window yet either, so one piece of work can serve both.
- An emptied body goes away when he is out of sight of it. It stays as long as one thing lies on it.

## 3. Never despawn: what it costs

**In the save** (worked out from the format, not measured):

| Thing | Bytes |
|---|---|
| A plain thing (a magazine, a stone) | about 10 |
| A stick 1 m long, with its wetness | about 70 |
| A usual full pack | 2 to 5 KB |
| A pack full of wood | about 20 KB |
| One 32 m land page he has changed, for scale | 32 KB |

100 deaths at 5 KB are half a megabyte. One body is smaller than one page of ground he dug in.

**On screen:** only bodies on loaded ground near him are made at all. The land window is 512 m wide and the ground is drawn to 128 m.
The closest measurement we have is CORPSE-COUNT-1, for machine bodies as separate objects: about 1 ms a frame for 50 and 2 to 3.4 ms for 200, lying spread out. I expect his body to cost about the same, but it was not measured.

**When the land window moves away:** the shown body is removed and its record stays. When the ground comes back it is shown again, on the snow as it is then. Nothing of the pack moves, so nothing can be lost on the way.

**What I propose: never.** No timer and no limit.
One guard: only the 40 nearest bodies are shown as full shapes. The others keep their things and show when he comes nearer. 40 is a stand-in.

**Snow:** falling snow would bury it. I propose it is lifted to lie half in the snow, as the soldiers do, so it can always be seen and reached.

### What a machine or a fire does to a body: nothing

- **Machines** do not see it, bite it or take from it. After a death in a raid they hunt round the place for a while (section 6), and the body is not what they hunt. They walk through it, and it never blocks their way or his.
- **Fire** does not burn it or what lies on it. Wood in its pack does not catch. Cloth and magazines are safe.
- **Heat** does not reach into it. Wet wood in it does not dry. A hot stone in it cools by its own clock, as in his pack.
- **The body gives nothing off:** no heat and no sound, so it draws no machine.
- **Shots, the axe, falling trees and a blast** do nothing to it.

The reason is his rule: the body stays until someone takes the loot. Anything that can destroy it is a second way to lose everything.
A fire or a wall may stand on the same spot. The body can still be searched there, because holding F asks only for reach and aim.

## 4. The office's two questions

### An old save made under the old rule

- **It loads as before.** It has no `bodies` block, so there are no bodies, and he has what the save says. Nothing is converted.
- **One trap:** if he died and then loads an older save, the bodies of now must go first. Otherwise he holds the pack and it also lies on a body. The storage box clears itself at a load (`Loop/StorageBox.cs:284`); the bodies must do the same.
- **A save of the new rule in an older build:** that build steps over the block. The bodies are not there, and if it saves again their things are lost for good. I can write one line in the log, not prevent it: that build is already made.
- **The switch turned OFF later: the bodies are not lost.** At a load the block is read as raw bytes and not looked into. Every save writes the same bytes back. With the switch ON again the bodies lie where they lay, with their things.
    - Today `SaveParts` steps over a block it does not know and forgets it (`Core/SaveParts.cs`, `Body`). The mend: keep those bytes, write them back unchanged, and drop them when another save is loaded.
    - The same for a block that is damaged or from a newer build: kept as it is, not thrown away.
    - A save that never had bodies still gets no such block, so OFF stays today's file to the byte.
    - **Limit 1:** it needs `save.carried` on. With that off the whole part is not written, his pack neither.
    - **Limit 2:** with the switch OFF a death is today's death, and it makes the whole world fresh, his buildings too. The bodies go with that world. The save file keeps them until he saves over it.
- **Alt+F5 works while he is dying.** A save at that moment would hold a dying man. A save is refused, with a word, from the fall until he is awake (agreed).

### He dies a second time before fetching the first body

**Two bodies, as the office assumes.** Each has its own id and its own things.
The first stays exactly as it was. The second holds only what he carried the second time.
If he carried nothing at all the second time, I still lay a body, because every death should leave a mark. It goes when he is out of sight.
If both lie in one place, the nearer to his crosshair is taken, and the line says which: "your body, the older one".

### One more that nobody asked: the second rifle

Each fresh start lays the crash rifle in the hull (`CrashWatch/CrashWatchPatrol.cs:215`).
A save only says "he has the rifle" or "he has not" (`CrashWatchMags.cs:184`).
So: he dies, the rifle lies on his body, he saves and closes the game. After "continue" there would be a rifle in the hull AND one on the body.
The save must also say "the hull's rifle was taken". It is a small world fact. The office puts it in its step 2 (agreed).

## 5. Co-op ready

| | Whose |
|---|---|
| His warmth, health, pack, worn things, wake-up spot | The player's |
| The body, its place and all on it | The world's |
| Who it was | One number on the body, never a link to a player object |

- **Death is one step.** His things leave the player and lie on the body in the same moment. No save can fall between.
- **One way to take:** `Take(player, body id, what)`. The key only asks. The world answers with what was given. Two players asking in the same moment cannot both get a thing.
- **Only the one who died** has dead keys and the black screen. The time stop (`CrashWatchDeath`) must go: with two players it stops the world under the other.
- **The wake-up asks which player.** Today's code finds "the" body by type. I use the player handle when it is there.

### DECIDED by the director, 1 January 2027

His words, as the Lead gave them to me: "agree to all lead picks".

1. **The wake-up spot.** If the hull fire is dead, its first wood is laid and lit again. Nothing else is given.
2. **No match,** if that fire burns.
3. **Finding the body.** A marker stands out of the snow beside it and is seen from some distance. No mark on the map at first.
4. **Anyone may take** from another player's body.
5. **Every player down:** the world goes on.
6. **The raid does not end when he dies.** Section 6.
7. **Alt+R** still starts the whole world fresh. It is a test key and not a death.

**What 1 to 3 need:**

- **The fire:** the hull's first wood is known to `CrashWatch/CrashWatchRig.cs` (`HullFireWood`, `HullFireAt`). Laying it again is a call there, which is Coder 3's file. The fire code itself does not change. If the hull fire still burns, nothing is done.
- **If wood of his lies on the hull fire, unburnt:** it stays, and the first wood is laid with it.
- **The marker:** the rifle pole of the frozen soldiers stands in until Art has one. How far it is seen is a row, `death.marker_seen_m`, a stand-in.

## 6. A raid goes on after his death

**The rule:** a raid ends only by escape, and death is not the way out.
The machines hunt for a short time at the place he fell, then go back. He wakes at the hull. His body and the core lie where the machines are.
**Stand-in:** 60 s of hunting, as a row: `raid.hunt_after_death_s`.

### What happens today

| At his death | Where |
|---|---|
| The raid clock ends and says "he is free" | `Swarm/RaidClock.cs:78` |
| The gaze lets him go. That counts as an escape and ends the clock a second time | `WatchGaze/GazeCalls.cs:46`, `GazeRig.cs:90` |
| The machines lose him and run on to the sleeper's fire | `Swarm/SwarmLife.cs:152` |
| They go home after 90 s with no living player and no standing wall within 25 m | `Swarm/SwarmLeave.cs` |
| The core falls on the snow where he fell. This is already right | `Swarm/SwarmSleeper.cs:217` |

### What it needs

| | Change | File | Owner |
|---|---|---|---|
| a | A third state beside "running" and "ended": **waiting**. At his death the clock keeps its wave and its time, and remembers the place | `RaidClock.cs` | office Coder until about 7 January, then Coder 4 |
| b | For 60 s the raid's machines hunt round that place | `SwarmLife.cs` | the same |
| c | Then they go back at once. Today's 90 s are not added | `SwarmLeave.cs` | the same |
| d | Nothing of the raid follows him to the hull: no wave, no hunt | `RaidClock.cs`, `SwarmLife.cs` | the same |
| e | The gaze does not call his death an escape. Its light stays on the place for the same 60 s, then goes back to its round | `GazeCalls.cs`, `GazeRig.cs` | Coder 3 |
| f | My side tells them once: who died, and where he lies | the new death code | me, Coder 5 |

If the gaze finds him again later, the raid goes on from the wave it had reached. Today's `Begin` already does that for the same sleeper.
With `death.body_stays` OFF, all of this is as today.

### My readings, for the Lead to correct

- **No new wave comes in the 60 s.** "Keep hunting" means the machines already there.
- **With a second player alive in the raid,** nothing waits. The raid goes on for that player. The 60 s count only when nobody in it is left standing.
- **The same for every cause of death in a raid,** also cold or a fall.

### Four traps I found

1. **The machines would be pulled along to the hull.** The loaded land is 512 m wide and follows him. The sleepers stand 300 to 600 m from the crash, so their ground is unloaded when he wakes. A machine off the land is set back on its edge every frame (`Swarm/SwarmRig.cs:622`). They would stand in a row about 256 m from the hull. They must be taken out when their ground goes, and the 60 s must run on as a clock without them.
2. **Alone, he will probably not meet them again.** He needs 60 to 120 s for 300 to 600 m at 5 m/s, without snow or a climb. So after 60 s his body and the core lie there unguarded. If he should have to get past machines, the 60 s must be longer, or some must stay until he comes back. That is a number for the director after he has played it.
3. **A standing wall within 25 m holds them for ever** (`SwarmLeave.cs`, known since LEAVE-1). If he built at the sleeper, they would never go back. After a death a wall must not hold them.
4. **The patrols stay away while the core lies on the snow** (`CrashWatch/CrashWatchSleepers.cs:248`, `CrashWatchPatrol.cs:659`). Today a death clears that with the reload. With the new rule it lasts until he fetches the core. So leaving the core there would buy him a world without patrols. The core on the snow should count only while the raid's machines are there. Coder 3's file; the patrol rule itself is with the Enemy Coder.

**Saving:** the raid is not in the save today, so a continue starts without it. The body is there. I did not find the dropped core in the save, and it should be looked at with the office's step 2.

## 7. The switch, the order and the hours

**Switch:** `death.body_stays`, OFF. OFF is today's death: the same stop, line and reload. The save file is then the same to the byte.
It needs `gear.worn_by_hand` and `save.carried`. If either is off, it says so once in the log and today's death stays.

**Order.** Hours are mine, and most of them are Unity checks running, not writing.

| Step | What | Needs | Hours |
|---|---|---|---|
| 1 | The body's record, its save block, tests without Unity | The office's one pack writer (step 2 of co-op) | 0.5 |
| 2 | Death: everything to the body, wake in the hull, world goes on, no time stop | Worn-by-hand steps 4 to 7 | 1 |
| 3 | The body's look, ground rule, hold F, the words | 1, 2 | 1 |
| 4 | The sweep: everything that lived behind the reload; the second rifle; the save refused while he dies | 2 | 1 |
| 5 | The checks in the game, seeds 1 to 3 | all, and the raid's owners' part for the raid checks | 1.5 to 2.5 |
| | **Together** | | **5 to 6** |

These are estimates, not measured. Step 4 is the least certain. Not in it: the raid's part in section 6 (the office's and Coder 3's), the office's pack writer, a window for the body, and art for it.

**The checks in step 5:**

- Count every thing and its state before the death, on the body, and after taking it back. Equal each time.
- Die twice: two bodies, each with its own things.
- Save, close, continue: the same bodies, one rifle in the world.
- Load an older save after a death: nothing twice.
- Walk until the ground is gone and back: the same body, on the snow.
- Die by cold, by fire, by a fall, by a machine, in a raid, on a wall, in water.
- Die in a raid: no machine and no light follows him to the hull; the raid did not end as an escape; the machines are gone after the 60 s, also with a wall beside them; patrols come again while the core lies there.
- Die with the hull fire dead: it burns when he wakes, and he has no match. With the hull fire alight: nothing is added.
- Switch OFF: today's death and today's save file.
- Save with two bodies, load with the switch OFF, save again, load with it ON: the same two bodies, thing for thing.
- A machine walks over a body, and a fire burns on one: every thing on it is the same after.

## What I could not judge by reading

- **Whether it is fun or cruel** to wake with nothing. Only play can say.
- **How long he lives** at the wake-up spot at night without clothes.
- **What the crash patrol does** when he wakes in the hull while it searches near it. The 8 s of peace are the swarm's; I did not find the same for the patrol.
- **Which statics go wrong without a reload.** I read everything that asks "is he dying", not every static.
- **Whether the death pose looks right** on a slope, on stairs or against a wall.
- **The real time and size** of a body on screen and in the save.
- **Live switch values in his rows.** I read the code's defaults.
