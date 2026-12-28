# ART-PILOT-1: the dead pilot at the mast, and his suit on our player

A proposal for the director. All pictures are Blender, not the game.

**My pick: B, the pilot still belted into his torn-out seat.**
The seat says "pilot" and "thrown out of the plane" without a word.

## Cons first

- The mast's own lamp does not light him. It hangs 16 m up, and the mast shades A completely and B partly. At night the player needs a lamp or fire of his own to see him.
- At 20 m he is small in both looks: a dark lump about as high as the player's waist. The mast brings the player there, not the pilot.
- At 20 m at night B was drawn from behind the light, so he shows only as an outline.
- The two close pictures of the looks are in clear air, not in the game's fog.
- The under-clothes came out dark grey-brown, and the socks look like dark shoes. I meant them pale. The texture needs a second pass if he is picked.
- The pictures are not equally sharp: the seat has 34 pixels per metre. The other low ones have 58, 65 and 67. Our rule for small props is 128.
- A looks like the slumped crewman from the crash field with a helmet on. That is his weak point.
- B needs a second model, the seat, and flat ground of about 1 x 1.4 m.
- The front harness and the zip stand slightly off the chest in the aiming and crouching poses.
- The suit's back straps will sit under the player's pack. I did not test the pack or a gun.
- The bare head and hands on the player are the grey test body. The suit has no hood, hat or gloves.
- Nothing is imported in Unity.

## The two looks

**A sits** against the mast, knees up, arms folded, head sunk.

![A](look_sit.jpg)

**B in his seat**, 2.4 m to the side of the mast, belts still closed. His boots stand on top of the snow, not in it.

![B](look_seat.jpg)

Both wear a flying helmet, goggles and a breathing mask, so no face shows, also after the suit is gone.
When the player takes the suit, the model changes to long underwear and socks. In B the belts stay on him: he is swapped as a whole, not undressed.

## 20 m in the game's day fog

![20 m](fog_20m.jpg)

## What he sees first, coming over the edge

![edge](edge.jpg)

**The mast first, then the pilot.** The hand way comes up in a dip, so the snow hides the pilot at first. Only the mast stands over it, against the sky.
About 7 m further up the dip the pilot comes into view 10 m away, lying back in his seat, dark against the sky. That is his best view.
Look A sits against another side of the mast. I did not draw A from here. The snow shapes in the dip are those of the older notch.

## At night

**Added 24 Dec, for look B: a small dying red light on the bent end of the seat's torn rail.**

![red light](light.jpg)

The Lead asked for dull amber instead. That still is in ART-WRECK-S2.

- It is seen at 20 m and is still a small red dot at 40 m. Without it he cannot be seen at all at 40 m.
- It lights the snow and the mast beside him, but hardly him. Up close he is a black shape with a red edge.
- It has to shine through the fog as the mast lamp does. That is the Coder's no-fog glow.
- It must not blink like the mast's lamp: a slow blink means people were here. I would let it glow weakly and fail now and then.
- The still has the mast lamp's glow in it, but not its light on the snow.


The left picture has only the mast lamp, much brighter than I would set it.
The other two have a small lamp 2 m in front of him. Whether the player carries one is not my decision.

![night](night.jpg)

## The suit on the player

One step that replaces coat and clothes: dark padded suit, pale fur collar and cuffs, belts, big boots, and a neck tube that closes the gap to the head.
It is bound to the player's own skeleton (at most 4 bones per point), and no bone was changed.
It hides the body parts under it, so skin cannot come through there. I looked at one moment each of idle, aiming, crouch walk and sprint, and two of the run, from four sides. I saw no holes. I did not check every frame.

![suit](suit.jpg)

## Numbers

| Model | Triangles | Picture |
|---|---|---|
| CF_Pilot_Sit | 1219 | 256 |
| CF_Pilot_Sit_NoSuit | 891 | 128 |
| CF_Pilot_Seat | 1242 | 256 |
| CF_Pilot_Seat_NoSuit | 918 | 128 |
| CF_PlaneSeat | 182 | 128 |
| Suit on the player | 1184 | 256 |
| Boots on the player | 200 | 64 |

- B is the pilot and the seat together: 1,424 triangles.
- The pilots are over the crewmen's limit of 900 triangles (680 without the coat). Helmet, mask, hose and belts cost the difference.
- With the suit the player is about 1384 triangles plus his head and hands. The bare body is 870.
- The underside of A is cut away, because it lies on the snow.

## Files

`ArtSource/Props/CrashPilot/v01/`: `fbx/`, `tex/`, `CrashPilot_v01.blend`, `FlightSuit_on_player_v01.blend`, and the scripts.
For the player use `fbx/PL_FlightSuit_Skinned.fbx`. It holds the skeleton, the suit and the boots. `PL_FlightSuit.fbx` and `PL_FlightBoots.fbx` are not skinned.

## For the director

1. Which pilot: A or B?
2. Is the suit's look right as the warmest thing he can wear at this point?
