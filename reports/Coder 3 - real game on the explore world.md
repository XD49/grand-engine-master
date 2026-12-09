# The real game on the explore world: what it would take

Coder 3, 9 Dec. A report, no code. For the director's decision on the big world.

## Short answer

It can be done, and no single step is a rewrite. But it is not a switch. The real game assumes one thing everywhere: **the ground is flat at height 0 and a place is a whole-number tile.** The explore world breaks that assumption in about 60 files. Most of those are one-line touches; four are real work. My estimate is **about 35 to 50 hours of my work** for "the Engineer walks the terrain, builds on levelled pads, the heat field works, ring 1 raiders hunt across hills, the gun works, save loads", and I would not trust that figure to better than plus or minus a third. Estimates are mine, from reading the files, not from trying it.

How I checked: I read `Grid.cs`, `Sides.cs`, and the entry points of `Raider.cs`, `Fight.cs`, `Engineer.cs`, `Heat.cs`, `Raider4Rig.cs`, and counted uses. I did not read all 1,200 lines of `Raider.cs` or `Fight.cs`, and I did not read `Ring1Save.cs` beyond finding it.

## The blockers I met, one by one

### 1. Flat y = 0 tiles (the big one)

`Grid.ToWorld(tile)` returns height 0. Tile (x, y) is centred on world (x, 0, y). 63 files outside the bench use `Grid`, about 150 calls. Buildings, belts, deposits, drops, raiders, shots and the build cursor all place themselves through it.

- **Smallest change:** one ground function for the whole game, `Ground.Y(x, z)`, returning 0 on the flat field and the terrain height on the explore world. `Grid.ToWorld` adds it. `Raider4Rig` already has exactly this hook (`GroundY`), so the pattern exists.
- **Files:** `Grid.cs` (the function), then every place that writes a height of 0 by hand. I counted about 50 lines that set a position directly outside benches. Each must be looked at.
- **Size:** 6 to 8 hours for the function and the sweep.
- **What could break:** anything I miss stands at height 0, which on a hill is underground or floating. These are quiet bugs: nothing errors, things are just in the wrong place. Belts are the worst case (an item path through the air). The flat field itself should be safe, because the function returns 0 there.

### 2. Buildings on slopes

Not a blocker I hit today, but it follows from the first one. A 3 by 3 building on a 15 degree slope has one edge 80 cm above the other. Belts between tiles at different heights need a rule.

- **Smallest change:** build only on ground that is flat enough, and reuse the bench's hold-L levelling (it already exists and already limits how far ground may move) so the player makes a pad first. Buildings take the pad's height. Belts may only join tiles within a small step.
- **Files:** `Builder.cs` (the placing test), `Belts.cs` and `BeltDraw.cs` (heights), the building views.
- **Size:** 8 to 12 hours. This is the part I am least sure of.
- **What could break:** belt drawing, and every layout the bot playtests assume. It also changes the game: making a pad is a new chore. That is a design call, not a coding one.

### 3. `Sides.Fighters` is hard-wired

It lists `Engineer.I` and `Raider.All`, nothing else. A bench creature cannot be a target or an attacker.

- **Smallest change:** a register call, `Sides.Add(fighter)` and `Sides.Remove(fighter)`, with the Engineer and raiders using it. About 15 lines.
- **Files:** `Sides.cs`, two lines each in `Engineer.cs` and `Raider.cs`.
- **Size:** 1 hour.
- **What could break:** very little. The risk is a fighter that is never removed and is targeted after it is gone.

This one only matters if bench creatures should fight. If the real raider runs on the terrain (next item), it is not needed.

### 4. Raiders are stepped only by `Raider.StepAll` in the Sim, and they walk flat tiles

The raider moves in tile space, finds its way round buildings on the tile grid, and gives up when there are no buildings (it is a base attacker). It has no idea of slope, trees, rocks or a lake.

- **Smallest change, in two parts.**
  (a) Height: after each step, set the raider's height from the ground function. The rig already follows `GroundY`. 2 hours.
  (b) Obstacles and steep ground: the raider's path-finder must treat steep cells, trunks and big rocks as blocked. The bench has a fast "is this spot free" test (`ExploreWorld.Free`, with a grid behind it since EXP-6). Feeding that into the raider's path-finding is the real work. 6 to 10 hours.
  (c) A raider that hunts a person in the open, not a base: ring 1 raiders give up past 25 m and leave when there is nothing to break. A hunter needs a different goal. The bench brain I wrote in EXP-7 is about 40 lines and could be the model. 3 to 4 hours inside `Raider.cs` / `Ring1Enemy.cs`.
- **Files:** `Raider.cs`, `Ring1Enemy.cs`, the Sim step.
- **What could break:** raid behaviour on the flat field, which is tuned and tested. Coder 1 owns these files. This must be done with or by Coder 1, not beside them.

### 5. `Fight.HostShoot` fires only from the Engineer, through Fight's own input and camera

The gun cannot be fired from a bench walker.

- **Smallest change:** none needed, if the Engineer itself walks the terrain. The Engineer uses a Unity `CharacterController`, which follows any collider. Give the terrain a collider and the Engineer walks it. The shot is a physics ray (`Physics.Raycast`), so it already hits terrain and trees that have colliders.
- **Files:** the world builder (colliders for terrain, trunks, rocks), `Engineer.cs` (slope limit, the slope speed rule from the bench).
- **Size:** 3 to 4 hours.
- **What could break:** the third-person camera on steep ground (it may dip into a hill), and aim at targets above or below you. I have not seen either.

So the gun is the cheapest of the four. The trick is to stop trying to bring the gun to the bench and bring the Engineer to the terrain instead.

### 6. The heat field

`Heat.cs` is a field on the tile grid. The bench has its own small copy of the warmth rule because the real one needs the Engineer and `Cmds`.

- **Smallest change:** the heat field stays flat (heat by tile, height ignored). The bench's fires and braziers become real heat sources in it. The bench's copy of the warmth meter is deleted and the real `WarmthMeter` is used.
- **Files:** `Heat.cs`, `HeatBuildings.cs`, the bench cold code.
- **Size:** 4 to 6 hours.
- **What could break:** cost. The field was sized for a base. A 1 km square is a million tiles; the director's target world is 3 to 5 km. The field must only run near heat sources. I do not know today whether it already does. **This is the thing to measure first.**

### 7. Save

`Ring1Save.cs` saves the flat game. The explore world is made from a seed, so the world itself costs one number to save. What must be added: the seed, levelled ground (the cells the player changed), fed braziers, the dropped sack.

- **Size:** 3 to 4 hours.
- **What could break:** old saves. They need a default (no seed = the flat field).

## What is hard, frankly

1. **Scale, not slopes.** Everything above is for the 1 km bench. The heat field, the raider path-finder and the terrain itself were never run at 3 to 5 km. The bench builds its whole terrain at start. A big world needs pieces loaded as you walk. That is a separate job, bigger than everything in this report, and I have not sized it.
2. **Building on uneven ground is a design question first.** Pads, or buildings that tilt, or stilts: each is a different game. Code follows.
3. **Two coders in the same files.** Items 1 and 4 are inside files Coder 1 changes daily. Done in a side branch for a week, the merge will hurt. It should be one coder's job in a quiet window, or done in small merges.
4. **The bench has shown the walk is good; it has not shown the game is.** Nothing on the bench has been played by a person in a real trip with a real threat. Moving the real game over before that is known risks a lot of work on a world that is nice to look at and no better to play.

## Recommended order

1. **Measure the heat field and the Sim on a 1 km and a 3 km empty world.** Half a day. If they do not scale, everything else waits for that answer.
2. **The ground function and the sweep (item 1), with the flat field still the only world.** No behaviour change, fully testable with the present suite. Safe to merge early.
3. **The Engineer on the terrain (item 5):** colliders, slope speed, the camera. At this point the director can walk the real character with the real gun on the explore world. That is the first thing worth playing.
4. **The real heat and warmth on the terrain (item 6),** and delete the bench copy.
5. **Raiders on the terrain (item 4),** with Coder 1.
6. **Building on pads (item 2),** after the design call.
7. **Save (item 7).**
8. Only then: the big world in pieces.

Steps 1 to 3 are about 10 to 14 hours and give a playable answer to "does the real character feel right out here". I would stop and let the director play at that point before spending the rest.
