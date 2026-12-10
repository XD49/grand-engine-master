# Wearables foundation: draft brief for the director's approval

**Status:** DRAFT, 10 Dec 2026. Nothing is built or briefed to any seat until the director says yes.
**Starts:** after the reference-video animation test is settled.

## Goal

The player can put on, take off and swap things he wears, and each thing shows on the body and can change one number.

This brief builds the ability only. It designs no real items, tiers or recipes.

## The principle it follows (director, 10 Dec)

- The environment asks the question; equipment is the answer.
- So we tune the environment first, find the constraints that hurt, and only then design the items that answer them.
- The one firm want today: wearable items can be changed and crafted.

## What gets built: four parts

### 1. The locked skeleton (Art, then the director confirms)

- One standard human skeleton. Every animation targets it, never a particular mesh.
- Attach points added now, because adding them later is painful:

| Attach point | For |
|---|---|
| Head | Mask, hood, helmet |
| Chest | Armour plate, straps |
| Upper back | Pack |
| Lower back | Tank or a long tool |
| Left hip, right hip | Holster, pouch, small tool |
| Left hand, right hand | Tools, weapons |

- Proportions fixed with it: height, leg length, shoulder width.
- Deliverable: one sheet showing the skeleton, the attach points and the proportions, for the director to sign.

### 2. The base body (Art)

- A plain human body wearing the full-body thermal base layer. He is never naked.
- Built to sit under everything else, so it is slim, with no pack, tank, hoses or coat.
- Texture at 1024, the size agreed on 10 Dec (unofficial until the director has played).
- This replaces body A2b as the working body. A2b stays as a test dummy only.

### 3. The wear mechanism (Coder)

- An item can be put on and taken off at run time.
- It shows on the body by one of two methods:
  - **Rigid attach:** the item's model rides on an attach point. For pack, tank, mask, plates, tools.
  - **Swapped part:** the item replaces a skinned part of the body. For coat, trousers, boots, gloves.
- An item can hide what it covers, so layers do not poke through each other.
- An item can change one number on the player. The test numbers are warmth, carried weight and carry slots.
- Carried weight feeds the movement rule we already have: speed and the load lean in the walk.
- Clean survival code under `_Survival/`, settings in assets, tests, co-op ready (the host decides what is worn).
- No inventory screen in this brief. Test keys only.

### 4. Two test items, one per method (Art + Coder)

| Test item | Method | What it proves |
|---|---|---|
| A pack with two fill states, empty and full | Rigid attach | Attach points, visible cargo, weight changing the walk |
| A coat | Swapped part | Skinning a separate piece to the locked skeleton, hiding the base layer under it, no clipping in walk, run and squat |

- Both are grey-box quality. They test the workflow, not the look.

## What is deliberately not in this brief

- Real items, tiers, recipes, crafting costs.
- The depleting tank as a mechanic. It needs the world answer first: what is in it, and why we need it.
- Armour, wetness, and any stat balance.
- The inventory and crafting screens.
- The final character design.

## How the director checks it

In one scene, on keys:
- Put the pack on and off; switch it empty and full; watch the walk get heavier.
- Put the coat on and off over the base layer.
- Walk, run, squat and wade with each combination.
- A short video and stills come with it.

## Risks, stated plainly

- **Cutting generated models into wearable parts is unproven.** Our generator gives one fused lump. The coat test exists to find out how hard a separate, skinned piece really is. It may show we need hand modelling for clothes.
- **Skinned parts are the expensive method.** Every coat, boot and glove must be fitted to the skeleton and to its neighbours. If the coat test goes badly, the fallback is fewer swapped parts and more rigid ones.
- **Nine slots is about double the art of a lean four.** This brief does not decide the slot count; it only makes sure either is possible.

## Size

| Part | Who | Rough time |
|---|---|---|
| Skeleton sheet | Art | Half a day |
| Base body | Art | 1 day |
| Wear mechanism | Coder | 2 days |
| Two test items, fitted and in the scene | Art + Coder | 1 to 2 days |

About 4 to 6 working days across two seats, partly in parallel. These are the Lead's estimates.

## Decisions asked of the director

1. Approve this brief as written, or change it.
2. Confirm the attach-point list.
3. Confirm the base layer idea: a full-body thermal suit as the always-on body.

## Open design questions, for later, not blocking this brief

- What is in the tank, and why does it run out?
- How many slots in the end: lean or medium?
- Does each piece have one main job, or several stats?
- Does armour sit over clothes as its own layer?
- How does wetness work, kept to one value?
- Does the pack show categories of cargo or specific items?
