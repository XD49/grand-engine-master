---
name: the-watcher-idea
description: 12-19 director idea, NOT decided - the biggest colossal "The Watcher" with face and eye, turns to look at the player when he does wrong
metadata:
  type: project
---

Director's idea (12-19 night, not decided): the biggest colossal on the map is "The Watcher". It has a face and an eye and always looks straight ahead. When the player does something wrong it quickly turns and looks at him, with an intense sound, keeps watching, "and maybe something happens". Inspired by angelic heavenly beings. It is the main guardian of the "God of AI": the holy message, top of the machine ecosystem.

Lead's proposal given the same night (his answer pending): "wrong" = a systemic rule on what the player gives off/takes (prying a core, a fire past the forest-fire threshold, killing above a rate), three stages glance -> stare -> judgement, the gaze is a light beam seen through fog, being watched = the ecosystem knows where you are (escalation), ends by breaking the line of sight / dousing / blizzard. Flagged: "God of AI" vs [[engine-worship-lore]] (Engine God) naming; fit with [[three-giants-endgame-idea]] (Watcher = on or is the End); must stay neutral per [[story-tone-silent-hill]].

**Why:** gives the world a single holy presence and a readable consequence system.
**How to apply:** do not build; wait for his answers. Check these locks before presenting any version.

**12-19 later, DECIDED direction (director):** the Watcher guards the Dome shield that covers the whole area (bigger than 8 km). It looks for anyone trying to climb the mountain. The mission is to climb slowly and avoid its attention. It sits ON the mountain itself (his sketch: ArtSource/Concepts/Watcher/v02/director_sketch.jpg), the peak as its backrest. Art direction liked from Codex pictures: ArtSource/Concepts/Watcher/v03/ (1_front_day, 2_night_stare). Image route he chose: Codex (codex.exe exec, prompt on stdin), not ComfyUI/Tripo. Story frame: [[story-v5-rebel-crash]] ("God of AI" naming now fits; the Engine God is superseded).

**12-20 FACE DECIDED:** the one-eye face of v03/1_front_day.png (smooth closed steel mask, one glowing eye, thin halo). Not the human mask, not the lens.

**12-20 DECIDED after the first real-world scale test (Coder 3, WORLD-CW-1, stills at 300/600/1000 m):**
- "I like the Watcher 1000 m."
- "The Watcher shouldn't be visible during the starting game. We only see the light beam of its gaze all the time. We only see its face when we start going nearer and higher into the mountain. So the mystery unveils with the progression of climbing."
- So: at the start only the gaze beam shows, always; the body and face are revealed by climbing ([[going-up-is-the-objective]]). This REPLACES the earlier "eye is a small pale point seen from the crash site" and the Lead's idea of a generator rule keeping the head visible from the spawn.
- Test facts to remember: at 1000 m and 2.2 km it stands 24 degrees tall from the spawn; on seeds 2, 3, 7 near ground already hid a 300 m figure; generated peaks are gentle (114 m drop per 200 m).

**12-20 later, director corrects the Lead's "land must hide it":** "Don't need to be too serious about the land needing to hide it. Because we can see the Watcher, it's just rare. 2.2 km away standing 24 degrees sounds very intimidating. I love it. I thought currently the fog during the day is 1 km." So: keep it near (~2.2 km, "don't move too far back"), no land rule; day fog hides the body most of the time, a rare clear view is welcome. Always visible: a BRIGHT beam of its gaze. Ordered from Coder 3 as WORLD-CW-2 (same branch, not merged).

## 12-20 later: fog and beam (director)
- NO clear spell in the low zone. Body and face stay behind the fog from low ground; the low visibility may already do the "face shows higher up" job. Check later, when walking near it, whether the face shows.
- The beam must shine straight from the eye and is NEVER hidden by fog; the eye reads as a light source while the face and body stay hidden.
**How to apply:** beam + source glow drawn outside the fog fade; mesh stays fogged; the beam must not light the body.

## Director's placeholder look values (12-20, laptop panel)
body through day fog 0.01, body at night 0.00, far mountains 0.60, eye glow day 0.30 / night 0.65, beam brightness day 0.25 / night 0.10, beam width at the eye 80 m (slider max) / at the ground 160 m, landing glow 1.0, height 1000 m. He called them "placeholder": dimmer and much wider at the eye than the coder's defaults.

**12-22 verdict:** director played the Watcher world on the laptop (siege-join f7366b7b, his panel values as defaults) and said "I think the watcher world. Im okay now". Accepted as the placeholder look; no changes asked.

**12-23 (director), raid cause + escape:** "The raid should change that the core pulsing actually called the watcher on us. So thats why the raid start." Escape rule: "core shouldnt pulse anymore when escape. It just that watcher will try to follow us and the raid will continue. And if we break line of sight or lose the wanted meter. Then we are free." So: pulse only starts it; found = gaze follows + raid continues; free by breaking line of sight or the wanted value running down (GTA-like); flashbang breaks the gaze lock ([[flashbang-escape-idea]]). Scouts also wanted. SYS-WATCH-1 ordered from Systems; see [[one-body-one-world-first]].
**12-23 "Agree":** a raid called at the base still hits the base if he escapes; wanted level shown by beam / scouts / sound first, small plain mark only as fallback.

**12-23 night DECIDED:** raid keeps coming even after the fire is gone; blizzard and trees help hide him (fog alone does not); max 2 flashbangs carried; wanted runs down by "way 2" on the SYS-WATCH-1 sheet (reports/systems/sys-watch-1/). Coder 2 builds the beam light pool on snow (WATCH-BEAM-1, stage 1).
**12-23 (director), beam by day:** "we can reduce the environmental light so Watcher is always the brightest too." Dimming allowed; Coder 2 tries A (dim while the gaze is on him) and B (lower day brightness) as settings; Lead position: A first.**DECIDED "Agree with A":** the world dims only while the gaze is on him (fade in/out, doubles as the found signal); no permanent day dimming.**12-23 light pool (watching Coder 2 on the laptop):** radius too big; pool should stay about 6 m radius at the player ("Then 6 might be better"), cone end adapts to his distance; yellow "looks a bit strange", maybe the same colour as all enemy eyes; compare white / yellow / orange (enemy eyes). Not decided yet.

**12-23 late, DECIDED from the wb3 stills:** the light is **white** ("white looks like spotlight the most. Colored light look off and wouldn't understand what it means"). While the cone is still SEARCHING and not locked on him it follows his old approved setting, unchanged; the radius changes (6 m pool) ONLY when it locks on the player. To TEST later in real game weather (not decided): on lock-on the light turns white -> orange with a strong sound, to see if the danger tell is stronger.

**12-24 DECIDED (director saw the wb4 stills): "I like the light white only. Confirm. And lets move on."** The Watcher light is white only, searching and locked. The white-to-orange lock-on test is dropped (remove the test switch from panels and pages). Danger on lock-on is told by the 6 m pool, the sound and the dimming, not by colour.

**12-24 director on the brighter lock pool (wb6): "I think it is not brighter. The light should still cast from one side (the direction of the light) and the other side should still be dark and in shadow."** Flat whitening rejected. The lock light must be a real one-sided light from the Watcher's eye: lit side, dark side, cast shadows (his words = go-ahead for shadows on the lock light only). Ordered from Coder 2; Lead raised the lock-moment cost limit to 1.0 ms at 1440p (Lead's call, not his).

**12-24 APPROVED (wb7 stills, Coder 2 63fb1f1ad on survival/watch-beam-1): "Yes this is the light I want. And strength 4 is ok. Look nice."** Lock light = white, 6 m pool, one-sided from the Watcher's eye with cast shadows, strength 4, only while locked. This look is now approved: only he changes it. Open: his question "with a swarm raider will this break the game?" (cost with a real raid in the pool not measured; ordered from Coder 2).

**25 Dec DECIDED (director agreed the Lead pick):** fog does NOT hide the player from the Watcher; it sees through fog.

**12-24, director on the gaze card (approved, note found late by the Lead):** "From the story perspective the watcher already terminate the aircraft. So it didnt try to follow up by killing us". Story reason why the Watcher looks but does not finish him at the crash.

**25 Dec ~16:50, director idea (NOT decided, "my idea right now is maybe"):** the Watcher is "like a light house tower only. At the top. So it is our destination for final boss too. And we can keep the humanoid watcher as a boss instead. Somewhere. Smaller." Reason: the 1000 m figure needs the mountain behind it and faces the start, which pushed the flat pockets to the far side. Lead position told to him: agrees for layout, cost and a clear final destination, and a sweeping light gives timing to hide; cost = the dread of a colossal figure ([[story-tone-silent-hill]]); suggested keeping the humanoid tied to the tower (its keeper, met on the way up) instead of unrelated. LD asked for a massif pass with a summit tower and pockets facing the start.

**25 Dec ~17:00 DECIDED:** director: "Yes tied as keeper". The Watcher is now a lighthouse-like TOWER on the summit of the massif, the final destination; the humanoid is its KEEPER, smaller than the old 1000 m figure, glimpsed at the light from afar and met on the way up as the last fight. This REPLACES the 1000 m humanoid seated on the mountain flank. Kept from before: hidden/gaze beam logic, flashbang breaks the gaze lock. Open: tower look and height, keeper size, whether the light sweeps on a rhythm (Lead idea), what happens to the built Watcher model and code on survival/sleeper-1 (do not change before he has played the combined world).

**25 Dec ~17:10, director (a topic for later, his idea):** how we interact with the light sweep is its own topic. Things that RAISE ATTENTION: walking in the open, the siege core thaw, a lot of shooting, "etc". Lead added candidates: a big fire at night, vehicles and machines running, blasts; things that lower it: cover, fog and blizzard, staying still, small fire in a shelter. Fits [[systemic-game]] (react to what things give off) and [[map-heat-points-and-contours]] (heat = what the world notices). Not designed, nothing ordered.

**26 Dec DECIDED (director):** "I think we have the top of the mountain as its own unique biome? So it is the last biome at the end." The SUMMIT is its own biome, one per world, outside the four tiers: hand-made crown + tower + keeper = the last biome of the game. Lead reading (told to him, not yet confirmed): tier 4 keeps its own boss below; edge = the cliff band needing climbing gear; "Dark crown" no longer a repeating tier 4 sub-biome. Ordered to the LD.
**3 Jan 2027, DECIDED (director, after his joint-17 play): "I think we can keep watcher light house... for the most hardest raid.. that came from biggest attention... .. comparing to GTA then it would be six star"** = the lighthouse STAYS; its beam/response is the TOP level of attention (the hardest raid), like a six-star wanted level. Lead reading (told to him, not confirmed): the searcher is the lower levels, the lighthouse answers only at the highest; levels in between not designed. Ties to [[attention-follows-progress]], [[searcher-replaces-far-eye]]. Nothing ordered.
