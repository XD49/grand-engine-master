# Story v5 build plan: crash, scouts, the eye, the raid

Lead, 20 Dec 2026. For the director's yes. Nothing here is ordered yet.
Source of the decisions: memory `story-v5-rebel-crash` (five rounds, 19-20 Dec).

## The aim

One 30-minute play that proves the new spine:

> Wake at the crash. Loot the wreck. Survive the first night. Find the first Sleeper.
> Take its core while the eye is on you. Run home and lose the eye.

Pass = after it, the director wants to go out again. This is the same pass rule as the expedition test week.

## What is decided (not reopened here)

- Rebel mechanic, shot down on a front line of the machine crusade war. Alone; the crew are dead.
- Start at the wreck: many fires, crew bodies to search, an axe on the ground, first crafts from the wreck.
- One mountain. The Watcher sits on it and guards the Dome shield. It is never fought.
- Frozen soldiers are earlier rebel crews.
- Cores craft higher-tier equipment and factory.
- A core's pulse is seen by the Watcher at once. The siege is the Watcher's raid: one curve, harder with time. Tier = how long the thaw lasts (and, Lead's fix, how far along the curve it starts).
- After the core is free the raid follows until the eye's sight is broken.
- Scouts walk to our progress, also to camp. They notice our body and gunfire. Walls hide us; a fire behind walls is safe. Kill a scout in time or the eye turns.
- The fog never changes. Only the eye and its beam cut through. By day the beam is amber and the day dims.
- Death: respawn at the bed slept in most recently (no bed = the crash site). All gear drops where we died.
- The end: a smaller boss at the shield generator. Key item, if any, undesigned.

## The one system: attention

One number per player, shown only by the world (no gauge).

| Level | What it means | Seen | Heard |
|---|---|---|---|
| 0 | Unnoticed | The eye looks straight ahead, a small pale point through the fog | Wind only |
| 1 | A scout has met you | The scout stops, lifts, its light turns to you | A rising call, getting faster |
| 2 | The eye glances | The head turns, the beam lands where you were seen, amber pool on the snow, the day dims | The turn sound (one hard hit, then a held low tone) |
| 3+ | The raid | Waves arrive at the pool; each level adds bodies and types | The tone climbs a step per level |

**What raises it**
- A core pulse: straight to level 2, and it climbs with time while the core is hot.
- A scout that finishes its call: level 2.
- Each raid unit that sees you keeps the level from falling.

**What lowers it**
- The beam points at where you were last seen, not at you.
- Out of the pool, no unit seeing you, no gunfire: after a set time the level drops one step, then the next.
- A carried hot core slows the drop until it has cooled.

**The flash (decided 20 Dec): the way out of the gaze**
- A flash stuns everything that sees it for about 2 seconds. The Watcher is stunned longer and loses its lock on you.
- A core's final pulse is this same flash, free: it kills close (8 m), stuns wide, and the core stops pulsing once it is taken. The first raid teaches the tool.
- A flashbang you throw only stuns. It is made from core material: one core makes about 4.
- Lead's working rules, his to change: the flash only buys time. The lock is lost only if you are out of the eye's sight (fog, terrain, a wall) when its stun ends; in the open it finds you again. The raid goes to where you were, not to where you are.
- Sliders: body stun, Watcher stun, flashbangs per core.

**The cap (Lead's rule):** the level cannot rise more than one step above the tier of the place you stand in. This stops a bad fight from snowballing into one nobody survives.

Every number above is a slider with a default. Balance is the director's.

## The pieces, in build order

### 1. Crash site (what he plays first)
- **Level Designer + Art:** grey-box wreck in Blender: broken hull in three parts, a debris trail, a scorched ground strip. Walk-in rooms in the hull (the "go inside" space he asked for).
- **Coder:** place it at the world spawn of `Survival_Loop`; 6-8 wreck fires that burn out one by one over the first hour; crew bodies reuse the frozen-dead search; an axe on the ground by the spawn.
- **Night start (decided 20 Dec):** the play begins at 20:00, fully dark. The fires are the only light and are stepping stones (grey-box v02: eight hops, none over 30 m). Fallen logs lie ready to drag to a fire.
- **First crafts (decided 20 Dec):** the BENCH first, built from wreck metal lying by the first fire; then a plain gun made on it from wreck metal. Then clothes, a bed roll (the first respawn bed), a torch. The tail locker holds ammo and a part. Sticks and rocks stay as the fallback.
- **Materials (decided 20 Dec):** wrecks give METAL; enemies give COMPONENTS only; wood and rock build walls and base. Iron mining later replaces wreck metal, nothing replaces a kill.
- **Wrecks are a world landmark (decided 20 Dec):** many on the map, placed by rules from the seed; ours is the only burning one, the others are cold, sometimes with a scout or a few machines. New ones are uncovered by blizzards. First test: ours only, hand-placed on seed 1.
- **Guns (decided 20 Dec):** crafted and found. Upgrading rarity and effects with drops (Path of Exile style) is NOT in this plan; it waits until the first raid is judged fun.
- **Sound:** fire crackle already exists; add hull metal ticking as it cools and wind through the hull.
- **Done when:** a new player has a weapon, clothes and a bed within ten minutes without picking up a rock.

### 2. Respawn and dropped gear
- **Coder:** sleeping in a bed sets it as the respawn point. Death drops everything as one bundle at the spot, marked by something seen from far (the pack standing in the snow).
- **Done when:** die far out, wake at the bed, walk back, pick it all up.

### 3. The Watcher and its eye
- **Playground first** (live sliders), then the world.
- **Art:** grey-box seated figure from the v03 pictures, sized to the mountain. Face choice still open with the director.
- **Coder:** a ledge and backrest on the one mountain in the terrain generator; the eye and beam drawn through the fog; the amber pool on the snow; the day dimming; the head turn.
- **Sound:** the turn sound and the held tone, from real recordings (CC0).
- **Done when:** from the crash site, by day and by night, the turn makes him stop walking.

### 4. Attention and the raid curve
- **Coder:** the level, its rises and falls, the beam on the last seen place, the raid spawner reading one curve over time. Built on the swarm that exists (hunt and bite tickets, breaker). The flash: the throwable, the Watcher's longer stun and the lost lock; made at the bench from a core.
- **Done when:** a bot can raise the level, break sight, and see it fall step by step. Bots prove no bugs only.

### 5. The scout
- **Art:** one new machine, readable from far, clearly not a swarm body.
- **Coder:** walks towards things that stand out (big fire in the open, gunfire, new buildings); notices a body in view and gunfire; walls block its view; a call that takes a set time; killing it stops the call. Drops one named part (the rule he agreed).
- **Sound:** its call.
- **Done when:** it walks past a walled camp with him inside and leaves.

### 6. The siege on the new rules
- **Coder:** thaw length and curve start by tier; the first Sleeper is a short grab; after the core is free the raid follows until sight is broken.
- **Done when:** the first Sleeper can be taken and escaped by an ordinary player, and this week's siege still plays as the middle tier.

### Not in this plan
- The shield generator and its boss.
- The key item.
- Tiers above the second.
- The factory side.

## Order and time

- This week (to Fri 25 Dec): the siege test goes on untouched. Only piece 1's grey-box and piece 3's playground start, because they touch no siege code.
- After the director's siege verdict: pieces 2, 4, 5, 6.
- Honest size: about two weeks of building for the 30-minute play. The director is away from 28 Dec, so the full play lands after the trip; the crash site and the eye can be shown before it.

## Costs and risks

- The wreck is the biggest art job so far. Grey-box first; real art only after he likes the start.
- The scout's "sees a body, not through walls" needs real sight checks, which cost frame time on the laptop. Measured before it is promised.
- The beam through the fog is a rendering trick, not a real light. It may look wrong at some angles; the playground is where we find out.
- Two weeks without a new mechanic to play is the same trap as before. The crash site alone must be playable inside this week to avoid it.

## Open with the director

1. The Watcher's face (calm mask with eyes that open, or the lens).
2. The first-craft list above.
3. Whether the crash site shows before the siege verdict, or everything waits.
