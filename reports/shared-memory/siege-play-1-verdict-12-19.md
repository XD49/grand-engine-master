---
name: siege-play-1-verdict-12-19
description: "12-19 director played the joined thaw siege (laptop) - likes it, \"great proof of concept\", too hard; building not as briefed (edge walls), wants non-stop shooting, auto rifle, Helldivers ammo baseline, dodge for the charger, swarm must also come for him; DISCUSS before any order"
metadata:
  node_type: memory
  type: project
  originSessionId: 26302bd7-326b-494a-aaae-f592ccd27b61
  modified: 2026-12-19T02:58:57.150Z
---

Director, 19 Dec 2026, after playing `Survival_SiegePlay` (branch survival/siege-join) on the laptop. In general he likes it: "a great proof of concept". A bit too hard; go through it one by one. **Discuss first, order nobody until he says.**

His points:
- **Building is not what he briefed** ([[build-grid-block-idea]]). Walls sit on the cell EDGE, 1 wide by 2 high, which feels weird. Fences normally sit in the middle of the cell. Choose: edge, cell (Minecraft), or "the same as Valheim instead". Fact: the brief said Minecraft-style, one cell size; the Lead let Coder 2 build thin edge walls (GridBuild.cs "on a cell edge") - Lead's miss.
- Guns are not good enough for a horde this big; lots of balancing needed.
- Wants to try an **automatic rifle**.
- Some mods should not cross frames (pierce on the launcher is strange); balance later.
- **The fun = shooting almost non-stop, pausing only to reload**, while the enemy keeps coming.
- Carried ammo: use **Helldivers 2 as the baseline**.
- Small swarm pathfinding is bad: gets stuck behind the sleeper, he must walk out to kill it and stands exposed.
- **Likes the charger (wall breaker) a lot**, but there is no way to dodge it; wants to dodge while fighting the swarm.
- Some of the swarm must come for HIM; now the swarm is too easy and the charger too hard.

Helldivers 2 numbers found (patch-dependent): assault rifle 45 rounds x ~6-8 spare magazines (~300-400 rounds); pistol 15 x 5-8; machine gun 175-round belt + 2-3 spare; 4 grenades; a resupply box gives most of it back.

Lead's position given the same day (awaiting his answers): keep the grid, walls become full cell blocks (Minecraft), not Valheim free-snap; mods allowed per frame by tag; dodge = a heavy side dive, charger crashes if it misses; a share of the swarm drawn to gunfire ([[systemic-game]]); order = path bug, dodge + swarm on him, rifle + ammo, then the building rework. See [[thaw-siege-design]], [[weapon-slots-direction]].

**12-19 later, director's answers:**
- **Targeting, TRY IT:** the mob always targets the player first (any player in co-op); if the player runs away they go for the fire next. Reason: walking around must be dangerous, the player must protect himself. He will say if it is not good.
- **Thaw:** he saw the fire out while the thaw kept going; asked if fire out should stop the thaw. Lead: yes (held, not lost).
- **Fence, his brief restated (do not deviate):** exactly the Minecraft STONE WALL shape, in wood. 1 x 1 cell, sits in the MIDDLE of the cell, about 1/3 of a cell thick; one piece alone = one pole; joined pieces become an opaque wood wall (not see-through sticks). He likes this thickness more than a full block. Lead drew a mock-up (pole 0.5 m, arms 0.375 m thick x 0.875 m high, straight runs lose the middle poles, corners keep the pole); awaiting his yes on the shape and on the height (1 m = waist high; Minecraft stops jumping over it with an invisible 1.5 m).
- Ordered SWARM-2 to Coder 4 (coder4/pull1-wip): player-first targeting (reach slider 25 m, hold 3 s), thaw stops with the fire, stuck-behind-sleeper fix. Wall rework NOT ordered yet.

**12-19 DODGE + CLIMB approved to try:** side dive yes (about 3 m, stamina, lands prone, 0.8 s get-up, no invincibility, no shooting). Space = jump, and climbs a ledge up to 1 m (he wants to climb the fence to build; not a jump over). Dive binding undecided: BOTH live to compare - double-tap Space (his memory of other games) and Left Ctrl (Lead prefers an own key, Helldivers-style). Charger crashes and is stunned if it misses. Ordered as MOVE-1 to Coder 4 (queue: SWARM-2 -> MOVE-1 -> SWARM-3).

**12-19 afternoon, siege play 2 (laptop, siege-join 7280ef20: fence + gun rules + rifle + player-first):** "a bit better, still needs tuning". Bug: after the charger knocks him down he never gets up, the view faces the floor so shots hit the floor, cannot continue (ordered to Coder 4 as a bug, before SWARM-4). **New direction:** not all the swarm on the player; a FIXED number (e.g. always 20) on him, topped up as he kills, so it is steady and not overwhelming. Asked the Lead to research attack tickets (Doom, Half-Life) and propose ours.
Research: Doom 2016 = a shared pool of attack tokens per attack type, an enemy needs one to attack, returns it after; no token = keep pressure (move, strafe), tokens can be stolen, bigger pool on higher difficulty. Half-Life 2 = squad slots, 2 attack slots per enemy target, soldiers swap slots, the rest move/cover.
Lead's proposal (awaiting his yes): two tickets per player - HUNT tickets 20 (who chases him, refilled from the nearest body after a short delay) and BITE tickets about 5 (who may bite at once; the rest press close and circle); bite tickets prefer bodies he can see; everyone else goes for the fire; one breaker on him at a time; all sliders; later option: gunfire noise raises the hunt number ([[systemic-game]]).

**12-19 DECIDED after play 2: fewer, bigger, harder swarm + step-1 brains + two tickets.** Most alive 200 -> 80, body x1.5, health 40, bite about double; HUNT tickets 20 per player (topped up after a short delay), BITE tickets 5 (rest press close and circle, bodies in view bite first); others raid the fire / gnaw walls; one breaker on a player at a time. All sliders. AI steps agreed as a ladder: 1 roles (now), 2 senses (sight, hearing, memory, calls) after he plays step 1, 3 drives ([[enemy-ai-method]]) after the siege. Ordered as SWARM-5 to Coder 4.
