# UI-BODY-1: everything on him, with the heater pack

Pictures only. Nothing is built. Checked against locks: one old line needs a word, see "Locks".

## Short answer

- **The pack hides the shoulder wick completely.** That pick from UI-FED-1 is dead.
- **The meal moves to the back of his hood.** One short line, lying flat. It is there before and after the heater.
- **The heater ring is his warmth.** Bright when warm, dim when cold. Nothing else.
- **Orange means heat only.** The ammo lines turn pale.
- **The injectors stay dark** until he is hurt or uses one.
- **The rifle hangs on the left side of the pack** when he climbs. Today the two collide.

**Cons of my pick**
- **Climbing with the pack, the head on the pack hides most of the meal line.** Only its right end shows.
- The meal line is small: 37 px long, 5 px thick at 1080p.
- It moves when he turns his head.
- The ring outshines everything on him. At night it should burn at about half of what I drew.
- A slow fade is hard to notice. He must remember how bright the ring was.
- At its coldest the ring is a dull dark red. That is close to red for danger.
- The director has already seen the ammo lines in orange. This changes them.
- At night he cannot count his injectors until he is hurt.

**Why I still pick it:** it is the only place that is the same with and without the heater, and it cannot be mixed up with the ring. He is unlikely to need the meal line in the middle of a climb.

## The pages

| Page | What it shows | Main con |
|---|---|---|
| [1: what the pack covers](1_what_the_pack_covers.png) | The wick is gone. Injectors, rifle line and magazines stay clear | |
| [2: meal on the pack frame](2_meal_on_the_frame.png) | A longer line on the right post | Orange line beside an orange ring. No place before the heater |
| [3: meal is the ring](3_meal_is_the_ring.png) | The ring burns away as the meal runs out | A countdown ring. "Not fed" looks like a broken heater |
| [4: meal on the hood, my pick](4_meal_on_the_hood.png) | Off the back entirely | Mostly hidden while climbing with the pack |
| [5: what the heater says](5_what_the_heater_says.png) | A warmth (my pick), B fuel, C both, D nothing | See below |
| [6: count the lights](6_count_the_lights.png) | Five lights, then the colour rule | Ammo and injectors are both pale |
| [7: rifle and pack](7_rifle_and_pack.png) | Today, left side (my pick), flat under | He gets wider on the left |
| [8: my pick, before and after](8_my_pick_before_and_after.png) | First night, then every pose in every light | |

**Second choice for the meal:** page 2. It is twice as long and stays visible when he climbs. Its price is that he learns two places.

## What the heater light says

- **A, his warmth (my pick).** The ring is the only warmth read.
- **B, fuel left.** Whether the heater needs fuel is not decided. He could also freeze with a full ring.
- **C, both.** Ring for warmth, embers for fuel. The embers are too small to read.
- **D, nothing.** The ring only says the heater is on. Frost on his body says how cold he is. At night that is hard to see.
- **D is the honest fallback.** He parked the back gauge on 12-12 to try without any gauge first. If A feels like a gauge, D costs nothing to switch to.

## Five lights become three

| Light | Colour | When |
|---|---|---|
| Heater ring | orange | always, once he has it |
| Meal | orange hot, pale cold | only while fed |
| Ammo: rifle and magazines | pale, red for the last rounds | as in UI-AMMO-2 |
| Injectors | pale | only when hurt or in use |

- Shape tells them apart too: the ring is round, the meal lies flat, the ammo lines stand up.

## Before and after the heater

- **Before:** meal on the hood, pale ammo, no ring. Frost, shaking and the screen edge tell him he is cold.
- **After:** the ring is added. Nothing he learned moves.

## What it needs if the answer is yes

- **Art:** a dark slot across the back of the hood. A low head on the pack: every centimetre it loses shows more of the line. A hook for the rifle on the left of the frame.
- **Coder:** ring brightness follows his warmth, with a lower cap at night. Ammo lines pale. Rifle hangs on the pack when it is worn.
- **Animation:** his left arm must clear the rifle when he reaches up. The pack must stay steady.
- **Sound:** nothing new. The meal sounds from UI-FED-1 stay.

## Locks

- The 12-06 look has a round boiler tank with an amber lamp on his back. The heater pack from 12-15 is a later design for the same place. I followed the later one.

## What is real and what is drawn

- **Real:** the pack is Art's own PACK-V15 model, at its real size. The scenes and his body are game stills.
- **Put together by me:** I drew the pack with my own simple renderer, not in the game. Its place on his back is fitted by eye. The climbing still is recoloured and enlarged, and I painted the old rifle out of it.
- **Stand-ins:** the head on top and the torn wires. The model does not have them yet, and I guessed the size of the head.
- **Drawn by me:** every line, the frost, the injectors, the magazines, and the rifle hung on the pack.
- **"Walking" is the low-rifle still.** He is not in motion.
- **Not tested:** anything moving. Whether the ring fade is noticed can only be seen in the game.

## Questions for the director

1. **Meal on the hood, or on the pack frame?** My answer: hood.
2. **Does the ring show his warmth, or say nothing?** My answer: his warmth.
3. **Orange for heat only, so the ammo lines turn pale?** My answer: yes.

Whether the pack comes from the fire maker changes nothing here.

Scripts: `tools/ui-mockups/ui_body_1.py`, `pack_view.py`, `dump_pack.py`
