# S0-SNOW-MERGE: one snow for the whole game (APPROVED by the director, Thu 10 Dec late)

Written Thu 10 Dec after the official stage 0 playtest. Approved the same night: five steps in this order, fine drift window 60 m, realistic blue-shadow snow under the washed-out grade.

## Why

Stage 0 has four separate snows. Each scene proved one thing on its own copy:

| Scene | What its snow can do |
|---|---|
| Survival_Move | Slows the walk by depth, packs under feet, leaves tracks |
| Survival_Dig3 | Can be scooped, thrown, cleared; sits on ground that can be dug and levelled |
| Survival_Snow | Falls, drifts with the wind, piles behind walls, gives shelter and "feels like" |
| Survival_World | Covers a generated valley 1 km across |

The game needs one snow that does all of it in one place. This job joins them. It adds no new rule.

## Steps, with a look from the director after each

**Step 1. One grid.** One snow layer (loose depth + packed depth per cell) over the dig-able ground, in one scene: walk, pack, track, scoop, throw, level, snowfall. Check: every rule test from the four scenes still passes on the one grid; the three weather presets work.
Director looks: walk, dig and snowfall in the same place.

**Step 2. Born drifted (drift layer 1).** When the world is made, the snow is already shaped by the prevailing wind: hollow on the windward side of walls and ridges, piles on the lee side. Computed once at generation, no cost while playing.
Director looks: the valley from a ridge; drifts everywhere, not flat white.

**Step 3. Fine drift near the player (drift layer 2).** Today's drift simulation, but only in a window around the player (about 60 m), spread over several frames. Target: under 2 ms a frame. This fixes the frame-rate drop he felt (today the whole-valley step costs 37-57 ms).
Director looks: build a wall in a blizzard, watch the pile grow behind it; frame rate steady.

**Step 4. Slow coarse drift over the whole world (drift layer 3).** A coarse grid (about 4 m cells) for the whole map, one slice per frame, a full pass about every 10 s. Far places keep changing with the weather; the fine window takes over when the player arrives.
Director looks: walk away for ten minutes in a storm, come back, the place has changed.

**Step 5. Snow look.** One snow shader on the final surface: blue in shade and inside holes, soft glow on edges lit from behind, sparkle in sun, packed snow and tracks slightly darker and shinier. A cheap fake of subsurface scattering, not the real thing. Before/after stills and a key to flip old/new.
Director looks: a dug hole, a pile, a track, in day and in blizzard.

## Not in this job

Wind pushing the player (WIND-1, next), fire, weather that differs by place, vehicles, snow roads, saving the snow to the real save file (a debug save only).

## Risks, frankly

- Step 1 is the big one. Four codebases were written apart; joining them will throw up conflicts in who owns a cell's depth. Estimate 2-3 coder days for step 1, about 1 day each for steps 2-5.
- Layer 3 handing over to layer 2 can pop (a far drift suddenly changing shape as you arrive). It needs a blend, and may need a second pass.
- Born-drifted snow uses one prevailing wind. If storms later blow from other directions, old drifts will look wrong until layer 3 reworks them.
- A 1 km valley at 0.5 m cells is about 4 million cells. Memory is fine (tens of MB) but anything that touches every cell every frame is forbidden; the brief holds the coder to that.

## Who

Coder 4 (wrote the dig ground) leads step 1, with Coder 3 (wrote the snow and drift) on steps 2-4 after it. Step 5 goes to whichever is free. Lead reviews and merges each step.

## Decisions for the director

1. Approve the five steps in this order?
2. Step 3 window: 60 m around the player to start. OK?
3. Step 5 look: realistic blue-shadow snow, still under the washed-out grade (only fire saturated). OK?
