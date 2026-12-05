# Game plan from the story v01 (DRAFT for the 13:15 talk)
Lead, Sat 5 Dec 10:35 Bangkok. First planning job (director's OK ~10:33, via the PA).
**Sources:**
- `world-book/Story - the whole game v01 (director, PROPOSED).md`
- `world-book/GM - Story v01 cross-check.md`
- `explore/Systems - Game structure v02.md`
- `ROADMAP.md`
- `explore/Systems - Continuous smelter spec v01 (DRAFT).md`

**Status:** DRAFT. Nothing here is approved. Once he approves a milestone, it goes into ROADMAP.md (decision queue on top, then the ready queue).
**How to read it:** each milestone has a **creative goal** (his vision, how it should feel), **technical objectives** (measurable), what it needs, and how the team works after each decision. â˜… = an open question for him.

---

## The whole game in one table
| # | Milestone | Story part | Player feels | Play time | State |
|---|---|---|---|---|---|
| M0 | Foundation (the recode) | â€” | â€” | â€” | Part 1 on main; part 2 running |
| M1 | **The Waking** | Prologue + Side 1, first half | Wonder: *I woke something* | 0:00-1:45 | Designed; smelter decided today |
| M2 | **The First Sump** | Side 1, second half | Terror, then pride | 1:45-3:00 | Partly designed |
| M3 | **The World** (tech milestone) | lets the Master leave home | â€” | â€” | Needs its own plan |
| M4 | **Beyond the World** | Side 2 Compression | Terror: *the world wants me dead* | 3-8 h | Designed on paper (Systems v02) |
| M5 | **The Settlement + the Line** | Side 3 Power | Weight: *people need me* | 8-13 h | Lore only; mechanics thin |
| M6 | **The Deep** | Side 4 Exhaust | Doubt: *what have I become?* | 13-17 h | Story only |
| M7 | **The Vigil + the Turnover** | the end + the twist | Mastery: *I choose where to stop* | 17-18 h | Numbers on paper (Systems v02) |
| M8 | **The Far Gods** | After | Open road | 18 h + | Idea only |
| â€” | Real co-op (networking) | runs beside M4+ | â€” | â€” | Later (~2-3 months) |

The order is a proposal. M3 sits before M4 because Side 2 is the first time the Master lives away from home.

---

## M0 Foundation (the recode)
- **Creative goal:** none of its own. It lets everything after it be big, smooth, and co-op ready.
- **Technical objectives:**
  - the sim runs at 20 Hz as plain data; the view only draws it;
  - **500 moving belt items at 60 fps** on his PC;
  - **300 raiders at 60 fps** (Swarmlings: 167 fps measured today);
  - every player action is a command, with a replay test passing;
  - the golden check passes (bot 20: ships 11-13, flame-outs 0-1, meltdowns 0).
- **After the 13:15 decision:** Coder 1 builds the smelter + the omen/gift cut + recode part 2's engine parts. Coder 2 moves raiders into the plain-data sim (his pick at 13:15).

## M1 The Waking (0:00-1:45)
- **Creative goal:**
  - "I woke something." Cold, alone, dying.
  - He feeds a dead machine, pulls the lever like a drum, and it roars awake.
  - Warmth = life. Every slow-down lets the cold creep back.
  - His first drill turns by itself. Then raiders come for the fuel.
- **Technical objectives:**
  - the engine wakes in the first 2 min of play (cold open to first roar);
  - continuous smelter: smelting never waits on the player; a rev shows on the gauge within 0.2 s;
  - the first 10 min tutorial completes with no help (bot + 1 human test);
  - the first raid at ~12 min; 3rd-person fight at 60 fps with 300 raiders;
  - the 11 M1 buildings readable at a glance from 3rd person and iso;
  - "this is fun, move on" from him after 30 min (the M1 done-when).
- **Needs:**
  - smelter (13:15);
  - turret; pistol + ammo; Caller, ranged raider, Swarmling (15:00 picks, now 13:15);
  - HUD v1, the hotbar/inventory (UI C4 mockup);
  - loop sounds.
- **Open in the story but not designed:**
  - â˜… **The cold.** In the story the cold kills: "every time he slows, the cold creeps back". Today the cold has no rule for the Master's body. Is there a body-warmth meter (Valheim-style), or is the cold only a mood?
  - â˜… **The prologue.** Is it played (the supply group, the raid, running lost) or a short told intro? A played prologue is a whole extra level.
  - **The first drill on any ore** (Q10; his pick at 13:15).
  - **Iron + coal first, copper later.** It changes the ring-0 map (LD).

## M2 The First Sump (1:45-3:00)
- **Creative goal:**
  - The factory needs something from beyond the ridges: darker snow, wrong silence, engine parts and bones.
  - The hardest fight of his life: the herald Knocker. He nearly dies and doesn't run.
  - He takes the first pry bar. Walking home, the engine's glow feels like home.
- **Technical objectives:**
  - the walk out and back with no loading screen (one world);
  - base raids keep running while he's away, and the base can hold one without him (turrets + walls);
  - a boss fight: Knocker herald, 2-4 min, readable tells, 0 cheap deaths in 5 test runs;
  - the Power Stroke call-down (the first airstrike, Locked) feels like the engine's hand.
- **Open:**
  - â˜… **What does an "expedition" mean in play?** Same map further out, or a separate area? How long? Can he die out there, and what does he lose?
  - â˜… **The base while he's away.** Does it fight alone (turrets), pause, or get raided harder?
  - **The key vs the Pry bar** (GM Q2; â˜… Pry bar).
  - **Glowplugs hit the supply group in the prologue** (GM B6).

## M3 The World (tech milestone, no new story)
- **Creative goal:** one long world he lives in. Leaving home must feel like a journey, not a menu.
- **Technical objectives:**
  - save/load of the full world (factory, raiders, outposts); a save loads in < 10 s;
  - a 3-5 km seed world (Valheim size), streamed; 60 fps while walking;
  - a world map;
  - the factory sim keeps running in far places (outposts) at low cost (sleep/wake).
- **Open:**
  - â˜… **When does save/load come?** Today there is none. The story's long world needs it before M2's expedition, maybe before M1's 30-min test. Lead pick: build save/load right after M1, before M2.
  - The Valheim-size test (3-5 km) still needs its own plan (ROADMAP phase 3).

## M4 Beyond the World (Side 2, 3-8 h)
- **Creative goal:** the world is bigger and scarier, and he gets better at it. He isn't the intern any more. Coming home to a dark outpost hurts.
- **Technical objectives:**
  - the second face opens by a breach raid + the pry (any of 3 faces, free order; each order reaches T6 within Â±15%);
  - shafts carry **power** to outposts (GM A2);
  - the tractor: a drivable warm vehicle, 3rd person, hauls ore;
  - outposts: drill + wall + warm spot, raided when he's away; a broken shaft shows on the map;
  - coolant (T5) and throughput (T6) tiers.
- **Open:**
  - â˜… **The lost ones.** Do they become the Hands (GM A3 â˜…)? Turning them away costs what?
  - **The Deadblock meeting 1** (a moving mountain; he runs). Not in the story yet (GM B4).
  - The R1 shadow in the smoke (GM C2).
  - â˜… **Outposts by hand vs blueprints.** Factorio players expect copy/paste for outposts. Not discussed.

## M5 The Settlement + the Line (Side 3, 8-13 h)
- **Creative goal:** people carry, build, repair and fight where he points. Plan heat late and people freeze. Lit trains at dusk. He sleeps in a bed.
- **Technical objectives:**
  - the Hands: 50+ helpers doing jobs (like Factorio robots) at 60 fps;
  - needs: food, warmth, shelter, lamp oil; a broken need shows a warning before anyone dies;
  - **trains**: rail, halts, signals, schedules (the biggest new system in the game, Systems v02 Â§5);
  - outposts grow into drill towns; raiders attack the Line.
- **Open (thin, never talked through):**
  - â˜… **How the Hands are told what to do.** Point and order (RTS), zones, or fully automatic like robots?
  - â˜… **Can Hands die?** If so, is there grief, a funeral, a cost?
  - â˜… **Trains: how deep?** Full Factorio signals, or simple point-to-point lines?
  - **"Going deeper"** (one line in the story): what is down there before Side 4?
  - Children, songs, the bed: art and sound only, or a mechanic (morale)?

## M6 The Deep (Side 4, 13-17 h)
- **Creative goal:** the town he left walks in, afraid. The roar is a bell that calls the monsters; every rev asks "how much is too much?" He drives an armoured train into the dark and breaks the last seal.
- **Technical objectives:**
  - the town arrives: a population jump (Systems sizes it); the foreman's scenes;
  - the armoured train goes down old shaft lines into the Deep (an underground layer);
  - **the load gauge**: a face's own ground feeds at most ~40%; â‰¥60% comes by train (bot checks L1, L2);
  - the rebuild: tearing out the early lines is the play.
- **Open:**
  - â˜… **The Deep = an underground layer.** That's a big tech change (a second map level). Real layer, or a separate scene behind a tunnel?
  - â˜… **Doubt as a mechanic.** Raids scale with noise (the smelter talk). Does the town's fear do anything (morale, a vote, people leaving)?
  - Side 4 pick in Systems v02: relics restored (A, the Deep) or far ore hauled (B). The story says the Deep. Confirm.

## M7 The Vigil + the Turnover (17-18 h)
- **Creative goal:** all four faces held at full for five minutes while every raider in the world comes. The foreman holds a gun for the first time. Then the final push: stop at the red line and save the world, or push for bronze. Then the twist: it was only the starter.
- **Technical objectives:**
  - `vigil_hold_s` 300 s; a face under 90% pauses the count;
  - the largest raid in the game at 60 fps (every face, outpost, camp and the Line at once);
  - the rite (180 s) + the turn (30 s) with the push ladder Ã—1 / Ã—1.25 / Ã—1.5 / Ã—2;
  - the twist reveal: the floor gear, the God Engine under Home, the thaw across the whole map.
- **Open:**
  - **The greed ending.** Does that save still go on to the far gods, or only into NG+ (GM B9)?
  - â˜… **The thaw.** Does the whole world visibly change (snow melts) in the same save? That's a big art/tech job.
  - The name: **the Turnover** (GM B8).

## M8 The Far Gods (after, 18 h+)
- **Creative goal:** the barrier opens, other God Engines sleep, and the trains roll out past the edge of the world.
- **Technical objectives:** a new region per far god; bronze keys 100 / 250 / 300 / 350; the Governor idle upgrade.
- **Open:** â˜… How many far gods, and is each a new map? It's out of scope until M7 is real.

---

## Open questions, â˜… first (for 13:15 onwards)
Sorted by what unblocks the most work first.
1. â˜… **Smelter** (Q1-Q10; the throwaway test result). It unblocks M1's engine, A1, B2 and D3.
2. â˜… **Save/load timing**: right after M1 (Lead pick) or later. It unblocks M2 and M3, and the 30-min test.
3. â˜… **The cold**: a body-warmth meter, or mood only. It changes M1 feel and the HUD.
4. â˜… **Expedition = what in play** (same world further out, or a separate area). It unblocks M2's design.
5. â˜… **The base while he's away** (fights alone / pauses / gets hit harder). M2 and M4.
6. â˜… **Who the Master is**: D, the Apprentice (GM Q1). Story, codex and tutorial text.
7. â˜… **Prologue played or told.** M1 scope.
8. **Pry bar, not key** (GM Q2). Story text and the face opening.
9. **Readable at the start: only the how-to plates** (GM Q3). Tutorial.
10. **Story beats follow the count of faces opened** (GM Q4). Story text.
11. â˜… **The lost ones become the Hands** (GM Q5). M4/M5.
12. â˜… **Hands: how they're ordered, can they die.** M5 design.
13. â˜… **Trains: full signals or simple lines.** M5 size (the biggest system).
14. â˜… **The Deep: real underground layer or a separate scene.** M6 tech.
15. â˜… **The thaw: the whole world changes or not.** M7 art/tech.
16. **Outposts: blueprints / copy-paste?** M4.
17. **Doubt as a mechanic** (the town's fear). M6.
18. **The greed ending â†’ far gods or NG+ only.** M7.
19. **Far gods: how many, new maps?** M8.
20. **Play hours:** Systems v02 = ~18 h; the game-length memo = 16-24 h (8-12 factory + 8-12 fight). Which is the target?

### Added 5 Dec 15:02: wait for the whole storyline plan (the story shapes the mechanic)
21. **How turrets get fed** (director 5 Dec). Options: a Factorio-style ammo feed (inserter → turret), power drawn from the Engine, or something else. Decide this when we plan the whole storyline, because the story should shape the mechanic. Until then the game keeps today's clip feed.
22. **Where turrets go:** players and the tutorial choose freely. LD's turret spots (`ArtSource/Buildings/Turret/LD - Turret pads v01.png`) are **for bot testing only**. They aren't shown or hinted in play.
23. **Where the swarm master and the Knocker sit in the progression** (which side, first sighting outside, boss or not): parked 5 Dec. Build it in the Fight Gym first and decide later.
25. **GM quick picks moved here (director 5 Dec 15:11):** the names Whistle / Slinger / Swarf, plus items 8-11 above (pry bar, readable plates, beats by faces, lost ones = Hands). Decide them with the storyline plan.
26. **Decided 5 Dec 15:23 (director):** ★2 save/load = **build right after M1** (before M2). The five story ★ questions (3 the cold, 4 the expedition, 5 the base while he's away, 6 who the Master is, 7 the prologue) **move to the storyline plan**, to be decided with the whole storyline.
24. **World building + storytelling gaps:** the narrative isn't figured out yet. Every mechanic that depends on the story (turret power, the enemies' place in the world, why the Engine feeds things) waits for the storyline plan.

## Options for the ★ questions (so each one is a fast pick)
**2. Save/load timing**
- ★ A. Right after M1 is fun, before M2. The expedition needs a world that lasts. Cost ~2-3 Coder 1 days (the recode's plain-data sim makes saving easy: it's mostly writing the sim state).
- B. Inside M1. Safer for the 30-min test, but it delays M1's feel work.
- C. With M3, the world. Means M2 is tested with no saves.

**3. The cold**
- A. A body-warmth meter (Valheim style). Cold drains it away from heat; at 0 you slowly freeze. Makes the engine "life", and fits the story best. Adds a HUD meter + one rule.
- ★ B. Warmth only outside the heat ring: inside the engine's heat you're safe; outside, a frost timer runs (Systems already has frost timers + hot bricks for raids). Same feeling, reuses existing rules, no new meter at home.
- C. Mood only (sound, frost on screen). Cheapest, but the story's "warmth = life" becomes words.

**4. What an expedition is**
- ★ A. The same world, further out. Walk or drive past the ridges; no loading. Fits "one long world" and Valheim. Needs M3's bigger map first.
- B. A separate area behind a gate (a dungeon). Faster to build and easy to tune, but it breaks "one world".

**5. The base while he's away**
- ★ A. It fights alone: turrets + walls hold small raids; big ones need him (a warning reaches him). It makes defence-building matter.
- B. Raids pause while he's away. Easy, but there's no tension.
- C. Raids hit harder while he's away. A strong pull to go home, but it can punish exploring.

**7. Prologue**
- A. Played: 3-5 min (the supply group, the raid, running lost in the snow). A great first impression, but a whole extra level.
- ★ B. Told in 3-4 still pictures (carving-style panels) + one line each, then he wakes up at the ruin. Cheap, and the first thing he *plays* is the Engine.

**12. Hands**
- ★ A. Robot-style (Factorio): Hands take jobs on their own from a job board (build, carry, repair); he sets priorities and zones.
- B. Point and order (RTS). More control, more clicks.
- Can they die? ★ Yes in raids, which makes defence matter; a new one walks in at the next warm halt. No grief system.

**13. Trains**
- ★ A. Simple first: fixed lines between halts, one train per line, no signals (T8). Signals come later with heavy trains (T10) when load needs them.
- B. Full Factorio signals from the start: deep, but the biggest system in the game on day one.

**14. The Deep**
- A. A real second layer under the map (like Factorio's Space Age planets or Terraria). Huge tech job.
- ★ B. Tunnel scenes: the armoured train enters a tunnel and loads a separate underground map. It feels deep, at a fraction of the cost.

**15. The thaw**
- ★ A. A big moment, then the world changes in steps: snow melts around Home first, then outward across the map over the next hours. The world-shader swaps snow cover; no new map.
- B. Only an ending film, and the world stays as it was.

## What runs after each decision (no dates)
- **Smelter yes** â†’ Coder 1: smelter + omen/gift cut + recode part 2 engine parts (~2-3 days by the old guess; the test gives a real number). Systems: re-price tech and building costs (~3Ã— more bars).
- **Fight picks yes** â†’ Coder 2: raiders into the plain-data sim, then the Caller and the ranged raider. LD: turret pads, grey box.
- **Save/load yes** â†’ Coder 1 after the smelter: save/load + a load test.
- **Cold yes** â†’ Systems: the warmth rule; UI: the meter; Coder 1: player warmth.
- **Expedition + base-away yes** â†’ Systems + LD: the M2 design pack (map, Knocker herald fight, base turrets). Coder 2: the boss fight in the Fight Gym first.
