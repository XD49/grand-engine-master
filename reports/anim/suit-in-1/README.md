# SUIT-IN-1: the under-suit, the head cover and the goggles on his body

Switch `body.suit`, default OFF. Branch `survival/suit-in-1`, from trunk c342aa704.

## How it works

- Eight pieces, each its own skinned mesh on the same skeleton: suit, bare hands, gloves, bare feet, balaclava, goggles, head light, bare head.
- The list is `Rig/Resources/BodyLookSet.asset`. Each row has a lasting id. A new balaclava or new goggles is one more row.
- The grey body's 15 zone meshes are hidden while the look is on. The bones, the clips and the hands are not touched.
- A head cover hides the bare head. Goggles show only on a covered head. An id the game does not know gives a bare head, never a hole.
- Hands and feet are two places, like the head. A worn piece hides the bare part under it. He starts bare-handed and barefoot.
- There is no second slot list. What he wears there is what lies in his gear places HANDS and FEET (`Tables/gear_slots.csv`), put on by his click in the pack window (`gear.worn_by_hand`). The column `look` in `Tables/wear.csv` names the piece his body shows. The save already keeps the gear places.
- The first HANDS thing is `gloves`, piece `HANDS.GLOVES.KNIT_01`.
- STAND-IN: until Art's bare hands are here, the piece `HANDS.BARE_01` uses the glove's mesh. So he looks gloved though he wears none. When the file comes, change one file name in `BodyLookTools.cs`.
- The head light is the piece `HEAD.LAMP.BAND_01`, drawn while he wears his lamp (`gear.head_lamp`). `HeadLamp.cs` still does everything else. Its stand-in mesh is hidden, and its light starts at the new lens and points 6 degrees down at rest (`LampSeat.cs`, numbers from Art's facts file).
- The suit's mesh has two parts: the cloth, and the leather shoulder pads (`PL_ShoulderPad.mat`, its own maps). The pads take none of his colours.
- The head light is Art's 2x size (`lamp2/handover_v06b_L2`), its band directly above the goggle band.
- The lens is its own material and glows with the light: dark when off.
- What he looks like is `PlayerLook`, kept under his player number. Two players never share it.
- Two colours: the suit, and the head cover. The head cover has the suit's colour until it is chosen apart.
- Art's tint rule is counted in linear light and laid into his own copy of the colour map, once for each change.

## New art

1. Put the files in `Art/Characters/UnderSuit` (`tools/anim/suit_in_1/pack_maps.py` makes the metal and smoothness map).
2. Add its row in `Rig/Editor/BodyLookTools.cs`.
3. Run `Survival > Player Rig > Make the suit's materials and its set`. It also checks that each vertex stands where Art put it (1 mm).

## Check

`-cw31 -cw38 -cwSuit -cwSeed 1 -cwSuitOut <folder> -mySwitches <csv with body.suit,1 or 0>`, pass line `RESULT suit seed 1: PASS`.

With `gear.head_lamp,1` in the file too it checks the head light. `-cwPoseOut <json>` also writes his rifle poses; `tools/anim/game_pose/make_pose_blend.py` turns them into a Blender file for Art.

## Not done

- Nothing in the game gives him gloves: no recipe, no find. Their weight and size in `things.csv` are stand-ins and they give no warmth.
- No boots yet. The FEET place is ready for them; snowshoes use the same place, so he cannot wear both.
- There is no screen to choose a colour, and a choice is not saved.
- The feet are not in Art's handover. They come from Art's file `wr2/p15/Suit_ch5.blend` (`tools/anim/suit_in_1/export_feet.py`).
- The bare head is still the grey mannequin's.
- The feet are modelled toes down: 4.9 cm under the sole line at the toes.
- The head light's webbing can take a colour (Art made a mask). It is left as painted: nobody has said whose colour it follows.
- The head light is fitted to the head cover. On a bare head it stands off the skin.
- On a flat hard floor the bare feet go 4.9 cm into it: the toes are cut by the floor and the heels are up (Art's mesh).
