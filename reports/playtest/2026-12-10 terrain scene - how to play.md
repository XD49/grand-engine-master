# Terrain scene - how to play

**Open:** Unity, scene `Assets/_Game/Scenes/Ring1_Terrain.unity`, press Play. Click in the Game view once so the mouse is caught.

**What it is:** the real Engineer, the real third-person camera and the real gun, on the explore world (seed 1). You start by
the start fire. Three raiders stand about 14 m away. No buildings, no heat, no save.

## Keys

The game's own:

| Key | What it does |
|---|---|
| W A S D | walk |
| Left Shift | run |
| Mouse | look |
| Left mouse | shoot |
| Right mouse | aim |
| Mouse wheel | camera nearer and further (all the way out goes to the build view: not made for hills yet) |

From the explore bench, still working here:

| Key | What it does |
|---|---|
| Hold M | mine at an ore spot (the bench used the right mouse; here that is aim) |
| Hold E | feed a brazier 1 coal |
| Hold Tab | radar |
| N | plant a mast |
| Hold L | level view |

## Things to try

1. Walk up the nearest slope and back down. Watch the camera and the feet.
2. Shoot a raider from below, then from above. Shoot the ground in front of you.
3. Kill one and walk over the scrap it leaves.
4. Climb the big hill (to the east of the start) and look for the colossus.
5. Stay out in the cold until the frost comes, then go back to a lit brazier.

## Known rough spots

- The raiders walk on flat maths (straight lines, through trees). Raiders on hills are a later step.
- You walk through rocks. Trees block.
- Two HUDs draw at once (the game's and the bench's cold bar). Knob `terrain_hud` 0 hides the game's.
- Very steep ground just stops you.

## Knobs

`terrain_raiders` (3), `terrain_raider_m` (14), `terrain_step_m` (0.35), `terrain_hud` (1). The world itself uses the bench's
`explore_*` knobs. `ring1_ground_on` stays 0 in the file: this scene turns it on for itself.
