# Art the director could make, Tue 8 to Fri 11 Dec (DRAFT, the Lead's opinion)

Written by the Lead on Tue 8 Dec 2026. Asked for by the director: what he should make before the reset, with specification and scale, and what to leave to the Lead, if he does the 3D and the textures himself. Nothing here is decided. Look: "Elden Ring cyberpunk". Style: PS2, low poly, low-resolution textures from real photos painted over. The triangle budgets are the Lead's proposal of 6 Dec, never measured.

## Order I recommend

| # | Piece | Why it matters for next week's test |
|---|---|---|
| 1 | The four-legged raider | The fight was bland. A grey box enemy would hide whether the new fight is frightening. |
| 2 | The walk: field pylon, one wreck, the sledge, the field burner | The 80 m walk is where the loop lives. Today it is flat fog with nothing in it. |
| 3 | The player (the Master) with the heater on the back | Always on screen. Today's model is too big (director's note of 6 Dec). |
| 4 | Receiving hopper with ramp, field mast | Read the loop at a glance. Simple shapes; a grey box can stand in. |

If only one thing gets done, make it number 1.

## Scale and budgets

The player is 1.8 m tall. One unit is one metre. One build tile is 1 m.

| Piece | Size | Triangles | Texture | Parts |
|---|---|---|---|---|
| Four-legged raider (spider stance, director 8 Dec) | about 1.8 m across the feet, 1.0 m high at the knees, body 0.6 m | 1,500 to 3,000 | one 256 px sheet | body, head or lantern, 4 legs of 3 pieces each (two long pieces and a foot spike): about 14 rigid parts |
| Player | 1.8 m tall | 3,000 to 5,000 | one 512 px sheet | body; heater pack separate (it changes with the tier); sack separate |
| Sledge | 2.0 m long, 1.0 m wide, 0.5 m high | 400 to 800 | 128 px | body; ore load as its own piece in 3 fill sizes |
| Field burner | 1.0 m wide, 1.2 m high | 300 to 600 | 128 px | body; lid or grate separate |
| Field pylon | 20 m tall, 2 m foot | 600 to 1,000 | 256 px | one piece; lamp separate |
| Wreck (dead machine on the way) | about 4 m long, 2 m high | 800 to 1,500 | 256 px | one piece |
| Receiving hopper and ramp | hopper 2 by 2 m, 1.5 m high; ramp 3 m long, 1.2 m wide | 500 to 900 | 128 px | hopper; ramp |
| Field mast | 4 m tall, 0.3 m thick | 150 to 300 | 64 px | one piece; lamp separate |

## The four-legged raider in more detail

- It is a machine, not an animal: cable looms, connectors, plates. One lantern. A faith ring if it reads at this size.
- It must read as fast and low from 15 m away in fog, from behind the player's shoulder. Silhouette first.
- Iron stays rigid: no skinning. Each part is its own object with its origin at the joint.
- Moves the Lead will key on it: run, strike a building, lunge at the player, flare when a building explodes, fall.

## Moving it by code (talk 36)

The raider can be moved by code in Unity with no animation clips: each foot steps to a point on the ground and the two leg pieces are solved to reach it; the body bobs and leans with speed; the head turns to its target. This suits rigid iron parts. For that the model needs:

- each leg as two or three rigid pieces (the target pictures of `reports/explore/enemies/raider4_v01/` all show three, like a dog's hind leg; three is fine), each straight along one axis;
- origins at the hip and at the knee; the lower piece ends in a clear foot point;
- names: `Body`, `Head`, `Lantern`, `Leg_FL_Upper`, `Leg_FL_Lower` (and `Leg_FL_Foot` if three pieces), and the same for FR, BL, BR.

The player is a person in a suit and is better served by ordinary walk and run clips, with code on top for leaning into the wind, pulling the sledge and shivering.

## How to prepare the raider model (talk 38). No rig.

Do not rig it, do not weight paint, do not animate. The code moves the parts.

1. **Units.** Metres. The raider is about 1.8 m across the feet and 1.0 m high at the knees.
2. **Rest pose.** Standing, knees clearly bent, feet flat on the ground at height 0, centred left to right, facing the front view.
3. **One object per rigid part.** Nothing that moves is joined to anything else. Bolts, plates and cables are joined into the part they ride on.
4. **Origins at the joints.** Upper leg: origin at the centre of the hip hinge. Lower leg: at the centre of the knee hinge. Foot: at the ankle. Head or lantern: where it turns on the body. Body: at its own centre.
5. **Hinges hide the joint.** Put a round hinge disc at each joint and let the two parts overlap inside it, so no gap opens when the leg bends. Close every mesh (no open holes at the cut).
6. **Cables.** A cable must not bridge two moving parts; it would tear. End it on one part, or let it hang loose from one part.
7. **Leg lengths.** Upper and lower piece about equal. Together they should be about a quarter longer than the straight distance from hip to foot in the rest pose, so the leg can both stretch and fold.
8. **Names.** `Body`, `Head`, `Lantern`, then for each leg `Leg_FL_Upper`, `Leg_FL_Lower`, `Leg_FL_Foot` (FL, FR, BL, BR = front left, front right, back left, back right).
9. **Parents (optional).** Body is the parent of Head and of each Upper; Upper of Lower; Lower of Foot. If you skip this, the names are enough and the Lead does it.
10. **Clean up.** Apply mirror and other modifiers. Apply scale. Model one leg and copy it to the other three if you like.
11. **Materials.** One material and one texture sheet for the whole raider. A second material only for the lantern glass, so the code can make it glow and flare.
12. **Textures.** Paint at 1024 or 2048 px; the Lead shrinks it to 256 px and keeps your large one. Base colour is required; roughness and metal are welcome; a normal map is optional.
13. **Triangles.** 1,500 to 3,000 for the finished raider. The first rough version may be far under.
14. **Send.** The `.blend` file and the textures in `ArtSource/Creatures/Raider4/v01/`, named `Raider4_s0_v01.blend`. The Lead exports the FBX.

**If the model comes from Tripo** it arrives as one fused mesh. Send it as it is and say where the joints are; the Lead cuts it into parts and sets the origins.

**What comes back from the Lead:** size and triangle count, the list of parts found, a picture of every joint bent to its limits (to show gaps), and a view from the game camera in fog.

## Who does what

| Step | Who |
|---|---|
| Pick the design (from the faith and cyberpunk rounds, or new pictures) | Director |
| Target pictures on request, with Tripo | Lead |
| Model and texture | Director |
| Check: size, triangle count, renders from the game camera in fog | Lead (tools/art_model_check.py) |
| Cut into rigid parts, set joint origins | Lead, or the director if he wants to |
| Make it move by code in Unity (walk, strike, lunge, fall) | Lead writes it, the Coder runs it in Unity after the reset |
| Shrink textures to PS2 size, make LODs | Lead |
| Bring it into Unity and hook it up | Coder, after the reset (the Unity project is the Coder's) |

## How to hand a model over

- Folder: `ArtSource/Creatures/<name>/` or `ArtSource/Props/<name>/`, one sub-folder per version; never overwrite.
- File name ends in the stage and version, for example `Raider4_s0_v01.fbx`.
- Scale applied, 1 unit = 1 m. Origin on the ground at the centre. Facing forward.
- Stage 0 first: the right size and the right parts, even if rough. Detail only after it is seen in the game camera.
- Textures beside the model; the large source kept as well as the small one.

## Costs to know

- Bringing each model into the game costs Coder tokens next week. It belongs in the tuning share, not in pass 1.
- The raider's moves are the Lead's work and are small.
