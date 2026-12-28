# LD-CRASH-3 update 6: update 5 on measured values and the laid model (23 Dec 2026)

One small pass on the update 5 sheet, after the director's answers and Coder 3's measured facts (WORLD-CW-16 and CW-17). Everything below this section is history.

**Sheet:** `LD-CRASH-3_v6_collect.png`. Script: `tools/level/ld_crash3_v6.py`. The update 5 sheet is kept, but its script no longer reproduces it, because the plan under it changed.

**Director's answers taken in**
- The wake time stays 20:00.
- There is no lead to the hull: LD-LEAD-1 is closed.
- He has not commented on the map itself yet.

**Corrected to the laid model (CrashSite_v02)**
- **The tail is back where the model has it.** F5 is at (19.0, -31.6), 22 m nearer than my plan had it. The tail ammo case sits at the model's tail marker, 45 m from the wake spot.
- **Con: F5's ring now overlaps F3's.** The two read as one warm place, and south of them the field is dark for 58 m to F8.
- **Still only in my plan, not in the model:** the torn engine's new place, the seat row, the pallet spill, the ramp, the galley and the other pieces added in update 1.

**Measured values now used**
- **Movement:** walking 1.9 m/s.
- **Wood:**
  - A loose wreck piece takes 2 axe swings (3 s) and gives 2 sticks, plus 1 s to take them.
  - An uncut piece is carried one at a time. Cut sticks go 10 to an armful, so every outing is capped at 10 sticks.
  - Crates and pallets: 3 cuts and 6 sticks each. That is my guess.
- **Searching:** a body takes 1.5 s; an ammo case is a tap (1 s) and gives 1 magazine.
- **Cold:**
  - The evening is not free at the start. He loses 1.40 warmth a second from five seconds after waking, and 1.98 a second by 23:30.
  - From a full bar he shivers after 39 s at 20:00, 34 s at 21:00 and 28 s at 23:30.
  - A refill takes 19 s early and 41 s late.
  - The blizzard starts at 23:36, so the open evening is 180 s of play.

**What lies out there: 58 things**
- 154 sticks of wood and 19 finds.
- Taking everything is 296 s of handling alone. With real times the finds are quick; the walking and the wood are what cost.
- Nothing at the crash can be searched today: bodies, lockers, cases and kit bags all need building.
- **If Systems' proposal (SYS-WRECK-1, not decided) is approved:** the 6 kit-bag marks (B) go. Gloves, scarf and goggles are cut. Tins, matches and the flare move onto the crew marks (C) in the hold and the nose, and onto the ammo cases (A). Nothing else on the plan changes.

**The choice, from each fire (at 21:00, 34 s to shivering)**
- One outing reaches about 30 m out and back with one stop. He is back at 45-58 warmth.
- One more costs 6-28 s. He is back at 20-41 for the near ones, and nearly empty (2-6) for the far crates.

**First-night action**
- **Patrol 1 (built):**
  - 4 units appear 69 m from him on route A. For his first play the Lead set 3 units and a weaker bite.
  - They appear 45 s after he takes the axe, or 75 s after waking.
  - They reach the 25 m line in about 25 s and him about 15 s later.
  - He cannot out-walk them, but he can outrun them.
- **Group 2:** 7 units at 22:30 on route B. It is built and off by default.
- **Route C** (up the skid trail) is now dark for 58 m between F8 and F5, so I keep it only as a spare.
- **The hold's roof is out:** it is 3.9-4.2 m up and his climb reaches 1.10 m.
- **Fight spot 1, the bench stack by the hold:** 0.9 m up, one Space climb, the hull wall behind it, the hold's ammo case 7 m away, 8 m outside F1's ring.
- **Fight spot 2, the snow bank the nose dug into:** 1.9 m up, a walk-up slope, right on route A, 4 m outside F7's ring, an ammo case 10 m away.
- **Warm spot:** beside any fire. A fight there costs no warmth (measured), but the ground is flat and open.
- **What would make the roof reachable:** the 14 m left outer wing leaned against the hold as a ramp, at about 17 degrees. I would not do it, because the snow bank gives height for free.

**How hard it reads (simulated)**
- **Careful:** turns back at the first shiver, and waits by the fire when he sees the patrol. He ends with 10 sticks and 7 finds (2 of them ammo), and loses no health. About 6 sticks keep the hull fire to dawn.
- **Greedy:** fills every outing and is caught in the open by the patrol. He ends with 12 sticks and 6 finds, comes back at 3 warmth, and loses no health to the cold.
- **Greed gains almost nothing:** the evening fits only two or three long outings.
- **What can kill him is the patrol, not the cold:** four units took a bot that did not shoot from 100 to 25 health in about 10 s.

**Cons first**
- The evening is 180 s: five or six short outings, or two or three long ones.
- F3 and F5 are one place now, so the dying-fire lesson rests on F8, F9 and F10.
- The simulated fight is a flat 15 s with no bites.
- My guesses: 6 sticks a crate, every position, and 1 health a second once the bar is empty.

**What I need**
- **From Coder 3:** bodies, lockers and cases that can be searched; a check that the bench stack and the nose bank can be stood on in the game; the health lost a second at 0.
- **From Art:** ammo case art (stand-in boxes today). A kit-bag prop only if the bags stay.

---

# LD-CRASH-3 update 5: time in the open (22 Dec 2026)

The director decided: no change to the cold rule, the wind or the clock (a 10-minute night is fine), and it need not be that hard. The lesson moves from distance to time in the open: lots to collect and explore out in the cold, so he must choose between one more pick-up and going back to the fire. The tight field (140 x 140 m, today's art) stays. Updates 1-4 below are history. In update 4, only the fire lives and the clock finding still hold.

**Sheet:** `LD-CRASH-3_v5_collect.png`. Script: `tools/level/ld_crash3_v5.py` (it also simulates the evening and prints each outing).

**Rules used:**
- Real, from Coder 3: a loss of 0.2 a second until 20:45, 1.65 a second until 22:00, then 1.9 a second; shivering under 45, danger under 25; a refill of 1.75 a second; 50 s of play a game hour; fires warm him until 40 minutes after their flames end.
- Placeholders from the Lead: walking 1.7 m/s, 3 s a pick-up, 6 s a search.
- My guesses: 6 s an axe cut and 3 cuts a crate (3 pieces of wood); 1 health a second once the bar is empty; no carry limit.

**What lies out there tonight: 58 things, all in the open (54 plus 4 thrown ammo cases)**
- **Wood, 77 pieces in all:**
  - 20 loose wreck pieces, 3 s each;
  - 19 crates and pallets to cut with the axe, 18 s for 3 pieces each: the pallet spill (7), the ramp crates (4), 5 thrown crates, the hold crate and 2 cabin floor sections.
- **15 finds, 6 s each:**
  - 7 dead crew with coats;
  - the galley's blankets;
  - the tail's ammo locker;
  - 6 thrown kit bags: gloves, scarf, tins, matches, goggles, a flare.
- **Taking everything is 492 s of handling alone, before any walking.** The evening (20:00 to midnight) is 200 s of play, and about half of that is spent in the open whatever he does. He gets a third at best.
- **New art or a decision:** only the kit bags (one prop, and what each thing in them does). The loose pieces and crates are today's 48 debris pieces and crates, moved. The bodies and lockers are in the field already.

**The choice, on the plan**
- **One outing:** at 21:00, a full bar gives 33 s before shivering, about 25 m out and back with one pick-up. A blue loop at each fire shows its best single outing: what it brings, and his warmth when he is back (47-68).
- **One more:** red dashes show what lies just past each loop: a kit bag, a body or a crate.
  - Each costs 5-35 s more.
  - The near ones bring him back shivering (31-44); the far ones bring him back in danger (9-14).
- **Wood or finds:**
  - Wood is close and safe: the pallet spill is 9 m from the wake fire, and the ramp crates are beside F9.
  - The finds lie farther out: the kit bags, the tail locker, and the galley 16 m past F3.
- **Fires dying on the way back:** as in updates 3 and 4. F8 goes out first (21:30), and F3 glows red and cold after 22:40. An outing that ends at a dead fire turns a safe trip into a greedy one.

**First-night action (director 12-22: small, winnable by anyone)**
- **He wakes with the rifle and about two magazines.**
- **Patrol 1 (3-5 weak units)** comes at about 21:10, about a minute of play after he wakes. It comes by route A, from the north-east past F7 and F6, so it is in front of him as he wakes facing the nose. He sees it in the fire light before it reaches him.
- **Maybe a slightly bigger group** comes at about 23:00. It takes route B (from the east, past F10) or route C (up the skid trail, past F8, F5 and F3, lit all the way). Nothing attacks after midnight.
- **Ammo:** 5 places, 6 s each to open. They are the hold (an ammo case below fight spot 1), the tail locker, and thrown cases to the north-east, east and south-west, all outside the rings.
- **Fight spot 1, on the hold's roof:**
  - About 3 m up (a guess), with the hull for cover and an ammo case below it. It overlooks routes A and B.
  - It is 10 m outside F1's ring, so a 20 s fight there costs about a third of his warmth bar.
- **Fight spot 2, behind the torn engine:** inside F3's ring, so it is warm, but it is low and only works until 22:40. He has to choose height or warmth.
- **How a fight pulls him from the fire:** the good spot is in the cold, and the fallen units and the ammo cases lie past the rings. After a fight he is tempted to gather ammo while he is already cold. A fight plus one more ammo case is the greedy outing.

**How hard it reads (simulated on this plan, with the real loss and refill)**
- **Careful player:** turns back at the first shiver. He ends the evening with 4 wood and 6 finds (one of them ammo) and loses no health. About 3 pieces of wood keep the hull fire to dawn (a fed piece burns 3.3-3.8 h). With ammo out there, the careful player takes fewer pieces of wood than in the first run (8).
- **Greedy player:** stays for one more every time and comes back with an empty bar. He ends with 12 wood and 4 finds, loses about 6 health, and lives.
- **Greed buys little, because the refill (1.75 a second) is as slow as the loss.** That matches the director's "it doesn't need to be that hard".

**Cons first**
- **Patrol timing:** "a few minutes after waking" does not fit, because the whole evening is 3 min 20 s of play. I put patrol 1 at about 1 minute. The 20 s fight and the 3 m roof are guesses.
- **The simulation leaves the fights out:** each one would cut an outing.
- **The evening is short:** 200 s of play, which is 3 to 5 outings. The choice comes up only a few times. Most of the 10-minute night is spent in the hull, where blizzard outings last about 18 s (shivering starts 31-35 m out, one way).
- **The lesson is mild:** a greedy player loses 6 health. The fright comes from coming back to a dead fire, not from the cold.
- **Guesses:**
  - I used a 1.75 refill all evening, but Coder 3 measured 1.4 by 23:00, so late outings cost more.
  - If a coat slows the loss, the first coats (near F1, in the free time) change every number here.
  - Every position is mine, and so are the bag contents, the cut times and the health rate.
- **The simulated players are simple:** each takes the outing with the most value a second. A real player will waste some time, and will find some better routes.

**What I need**
- **From Coder 3:**
  - measured pick-up, search and cut times;
  - health lost a second at 0;
  - whether a coat slows the loss;
  - the patrol units' speed, health and damage, so that the fight stays short and winnable;
  - whether he can mantle onto the hold's roof;
  - a carry limit, or none;
  - the crash fire lives set with smallOutHours in this plan's order, with no log fires on the crash fires.
- **From Art:** one kit-bag prop. The rest is today's debris, moved.
- **A decision:** what gloves, scarf, tins, goggles, matches and a flare do. Until then the bags can hold coats or wood.

---

# LD-CRASH-3 update 4: the field against Coder 3's real numbers (22 Dec 2026)

Coder 3's measured warmth (WORLD-CW-14, seed 1) breaks the 25 m placeholder: in the evening he walks 60-65 m before shivering. Two variants, one sheet each, so the director can choose. Everything below this section (updates 1-3) used the placeholder and is kept only as history.

**Sheets:**
- `LD-CRASH-3_v4_V1_wide.png`: V1, wide field, warmth rules as they are.
- `LD-CRASH-3_v4_V2_tight.png`: V2, today's tight field, with the colder evening it would need.
- `LD-CRASH-3_v4_fire_lives.png`: both variants. For each fire, its flames, the 40 minutes its embers still warm him, and the 1.2 hours it glows red and gives nothing; then the blizzard from midnight.
- Script: `tools/level/ld_crash3_v4.py`.

**Fire lives (both variants):**
- Flames end, in order: F8 21:30, F9 21:45, F3 22:00, F10 22:15, F5 22:30, F4 23:00, F1 23:30, F6 23:45 (V2 only), F7 00:00.
- That is wood of about 1.1 to 1.9 cm (my estimate from Coder 3's two ends).
- Midnight shrinks both fields to the hull. From 00:00 no open fire keeps him warm, so every crash fire stops counting at once, lit or not. Only his fed fire in the nose holds. The last crash flames end at midnight too, so the sight and the rule agree.

**The return-route lesson uses the ember tail:**
- F3's embers warm him until 22:40, then glow red until 23:52 and give nothing.
- Coming back to F3 he finds a red glow that looks alive and is cold.
- The right play: lay a wreck piece he carried on the embers. Embers relight; ash never does.
- Or go on to the next live fire.

**The nearly free first 45 minutes:** he spends them in the core (the axe, the seat-row coat, the hold), so the cold comes on while he is still by F1. Today they are only 37 s of play.

## V1: wide field (about 290 x 310 m), rules as they are
**The layout:**
- The hull core stays as it is and is one warm zone.
- Ring 1 is one hop each: F3 at 72 m of cold, F9 75 m, F10 71 m.
- The tail (F5) is a further 62 m.
- The impact scar (F8) lies 76 m past the tail: out of reach.

**What it costs:**
- **He cannot see the next fire.** Flames read to about 45-50 m in my night stills, and the nose goes at 41 m. He would walk about 30 m blind on every hop, so each stop needs a beacon that carries 80 m.
- **There is no time.** A hop is 39 s of walking and a refill 37 s, which is 1.5 game hours per stop at today's 50 s a game hour. Leaving at 20:45, he reaches F3 and has refilled by 22:16, and the tail by 23:40. So a tail trip with the way home does not fit before midnight at all.
- **Lesson 2 has to change shape.** It becomes "the stop he refilled at an hour ago is embers when he wants his second refill".
- **Running breaks lesson 1.** A runner does the 72 m hop in 25 s and arrives at 59 warmth, with no shiver.
- **The free 45 minutes break it too.** He could walk the whole first hop in them for free.
- **It is a big site.** Nearly 4 times the area, and every outlying piece moves.

## V2: tight field (140 x 140 m), colder evening
**The cold it needs (one way, walking, in the evening, from a full bar):**
- Shivering from 14 m, danger from 19 m, the bar empty at 25 m.
- That is a loss of about 7.3 warmth a second, 4.4 times today's 1.65 (a felt -70 by the 0.104 rule).
- Running would need the same fix as in V1.

**The question for Coder 3:**
- An open fire already fails at a felt -30, so colder air alone kills every crash fire.
- It needs one of two things: a site wind that bites only away from the fires (blocked within the ring by the fire's heat and the wreck), or crash fires that refill at least 5 warmth a second (full from danger in about 15 s).
- Which is cheaper?

**The lessons in V2:**
- **Lesson 1:** the first hop, F1 to F6, is 17 m of cold. He shivers for the last 3 m and arrives at 34. F1 to F3 (19 m) arrives at 26, at the edge of danger. From F5, F8 is 32 m away: out of reach.
- **Lesson 2:** he goes south about 21:00 (two hops, two refills) and loots the tail. If he is back at F3 after 22:40, he finds the red glow.
  - The right play: feed it a carried piece, or step on 5 m to F4, which flames until 23:00.
  - Misread: he waits at the glow. His bar is gone in about 5 s, and the step to F4 costs health.
  - It kills only if he then heads for F1, 19 m away.

## My pick: V2, cons first
1. **It needs a cold-rule change:** the bite away from fire, or faster refills at crash fires. Coder 3 must say which, and what it does to the rest of the world.
2. **Running must cost in both variants,** or lesson 1 is lost on anyone who runs.
3. **The clock is very fast.** At 50 s a game hour, "a fire that lasts a good while" is 1.5 to 4 minutes of play, and the whole evening is 3 min 20 s.
   - V2 survives it: a hop is 9-15 s.
   - It still feels rushed for the director's "lasts quite some time". A night clock 2-3 times slower would suit both lessons; that is a question for whoever owns the clock.
4. **The way home past a red glow is a short step in V2** (F3 to F4, 5 m), so the trap scares and hurts rather than kills. I think that is right for the first evening.
5. **These numbers are mine:** 14/19/25 m in V2 and the 5-a-second refill.

**Why V2 anyway:**
- Every fire can be seen from the last one, which V1 fails outright.
- The field, lights and art stay as they are.
- A tail trip fits in the evening.

**V1 fails on three counts:**
- You cannot see the next fire.
- At today's clock there is no time for a trip.
- It needs a field nearly 4 times as big.

---

# LD-CRASH-3: the crash site as a debris field (Level Designer, 22 Dec 2026)

**Update 2 (same day): the two lessons.** The director wants the field to teach, with no text: (1) leaving a fire is dangerous, (2) fires do not last the night: he finds a stop gone cold when he comes back (director's correction, same day: no staged death in front of him). The fires were re-spaced and re-timed for this; see `LD-CRASH-3_lessons.png` and "The two lessons" below.

This is a proposal only. Nothing is built into the site or Unity.

**What the director asked for:**
- The night is a loop: move between the wreck and the fires, collect from the ship pieces, and come back to the hull nose to build one big fire that lasts the night.
- The pieces are scattered. To explore them he hops from fire to fire, warming up at each.

**Decided today and used here:**
- No fellable tree near the crash. Every stand-in tree within 45 m of a piece or fire is now a burnt stump.
- The axe lies near the wake spot, and it cuts wreck wood into sticks.
- The crash fires are the heat stops.

## Sheets
- `LD-CRASH-3_field_plan.png`: the whole field at 20:00, with:
  - every ship piece, numbered, with what it holds (marked TONIGHT or TOMORROW);
  - each crash fire's warmth ring and the hour it goes out;
  - the hop routes, with the cold metres written on each;
  - a badge on each piece saying how far it is in hops.
- `LD-CRASH-3_night_shrink.png`: the same field at 20:00, 22:00, 23:00 and 00:30. The fires go out from the edge inwards, so the field shrinks toward the nose.
- `LD-CRASH-3_lessons.png`: the two lessons marked on the core of the field, with what he would do if he misread each one.
- `LD-CRASH-3_stills.png`: two eye-level night stills, one from the wake spot and one from the tail looking back.
- `reach.json`: the hop counts, routes and sight-line results behind the badges.
- `_raw/`: the renders and `crash3.json` (positions).
- Scripts:
  - `tools/blender/make_ld_crash3.py` (Eevee for the stills, Workbench for the plan)
  - `tools/level/ld_crash3_sheet.py`

## The proposal in short
**Field size:** about 140 x 140 m, with the nose at the north end and the impact scar at the south end. The v02 core is kept (wake spot, hold, nose), with two changes:
- The tail now lies 22 m further south.
- The skid trail starts at y -100.

**Fires (F1, F3-F10; F2 at the hold's mouth is gone):** each warmth ring is a guess of 2.5 m + 3.5 m x fire size, so 4-6 m (F1 only 3.9 m). Each burns 1.5-4.5 hours (guesses), none the whole night. Out by:
- F8 (impact scar) 21:30, F3 (torn engine) 21:45, F9 (ramp) 22:00, F10 (right engine) 22:15, F5 (tail) 22:30.
- F4 (wing fuel) 23:00, F1 (his wake fire) 23:30, F6 (on the way to the nose) 00:30, F7 (nose break) 02:00.
- After that, his own fire is the only heat in the field.

**The loop:**
- **Tonight's things are close:** wood, and coats off the dead crew.
- **Tomorrow's things are far or behind hops:** scrap, the ammo locker, craft parts.
- **The wood:**
  - The pile at the nose is enough to light the fire, not to last the night.
  - The rest has to come from the hold crate, the pallet spill and the ramp crates.
  - The ramp crates are 1 hop away, and their fire goes out at 22:00.
- **The big fire opens up more of the field:**
  - Once it burns, its ring reaches the cabin floor (piece 10), which holds more wood.
  - Coats from the dead crew lead to more cloth: with better clothes (budget 40 m, a guess), the galley's blankets (11) come in reach, and so does the impact scar (14).

**Placeholder budget (until Coder 3's numbers):**
- **The budget:** 25 m of cold walking between heat stops. That means up to 12.5 m out from a ring and back, or 25 m one way into the next ring.
- **What counts as a hop:** a hop counts only if he can see the next fire from the ring. Nothing may be in the way (I checked with rays in Blender), and it must be under 45 m in the night fog.

**Reach at 20:00:**
- No hop: the hold (2), the seat row (3) and the pallet spill (4).
- 1 hop: the nose (1, via F6), the left wing (5), the torn engine (6) and the cargo ramp (8).
- 2 hops: the tail (7) and the right engine (9).
- After the big fire: the cabin floor (10).
- With coats: the galley (11, blankets) and the impact scar (14).
- Day only: the raft (12) and the container (13).

## The three LD-LEAD-1 findings, now solved in the field
1. **Wake facing:** he now wakes facing the nose (turned 54 degrees left). His wake still shows F7 at the nose's torn end ahead.
2. **Sight line:** the trees around the wreck are burnt flat, so the line from the wake spot to the nose is clear (ray check).
3. **The hold as a false shelter:** it is still open at both ends. It is marked "exposed" on the plan, and the shelter check must say so. Its mouth now has no fire at all, so it reads cold from the start.

## The two lessons (no text, no UI)
**Lesson 1: leaving a fire is dangerous.**
- He wakes by F1, a small low fire with nothing warm near it. Every first hop out is long: F6 17 m of cold (on the line to the nose), F4 18 m, F3 19 m, F9 21 m. The torn engine and F3 moved 8 m south and F6 moved onto the line to the nose for this.
- Shivering starts half-way through the budget (12.5 m out, a guess). On the first hop to F6 he shivers for the last 4-5 m and arrives with about 8 m to spare. He arrives, but he felt it.
- Later hops are longer or more open: F3 to F5 is 16 m down the bare skid trail. From F5 he can see F8 burning 41 m away with 32 m of cold: in sight, out of reach without a plan (coats, or a fire of his own).
- **If he misreads it** he walks on into the dark past the shiver. Proposal for the first evening: past the budget he shivers hard, the view greys, he slows and loses health; he dies only at about twice the budget (50 m) from any heat. So turning back only scares him and costs some health; walking on and on kills him.

**Lesson 2: fires do not last the night.**
- Every crash fire burns long enough to trust it and go exploring, and none lasts the night. Nothing dies in front of him on purpose: he learns it by coming back.
- **The return route (on both plans, orange):** about 21:00 he goes south for the tail: F1 to F3 (19 m cold), F3 to F5 (16 m). He loots the tail and the torn engine. Heading home about 22:00 he looks for F3, his stop on the way down: it went out at 21:45. Cold ash, and F5 to F1 is 54 m.
- **What he does then:** he sees F4 still burning off to the side (38 m, clear line) and goes for it: 27 m of cold, 2 m over the budget. He arrives shivering hard with some health gone, warms up, then F4 to F1 (18 m) home. The lesson costs him on the way back; it is not a show.
- **If he misreads it** he waits at F5: it goes out at 22:30 and F4 at 23:00, so waiting only makes it worse. Past 23:00 the south has no way home and the cold kills him. On the first evening the fires leave him about an hour of slack, so a first misread costs health, not his life.

## Cons first
1. **The lessons are tight on the numbers.** The first hop is 17 m cold against a 25 m budget, so he arrives with 8 m to spare. If Coder 3's budget is under about 20 m, the first hop fails and the lesson turns into a death; if it is over 35 m, he never shivers and there is no lesson. Every fire must be re-spaced when the real number comes.
2. **Lesson 2 only lands if he goes south about 21:00.** If he goes earlier, F3 still burns on his way home and he learns nothing yet; if he goes later, he finds F3 out on the way down, which is a warning, not a cost. Other stops teach the same later (F9 at the ramp, F4 at 23:00), but the timing is not under our control.
3. **The way home is 2 m over the budget.** That is the price I want: hurt, not dead. If Coder 3's numbers make the cold harsher past the budget, F4 must move 2-3 m closer to the tail.
4. **The hops depend on fire reading through fog.** In the stills, flames read to about 50 m. If Unity's fog hides a fire before about 35 m, the long hops vanish (F1 → F9 29 m, F1 → F3 28 m).
4. **Fuel fires burning for 1-6 hours is a stretch.** Real fuel spills burn out much sooner. The long ones need something else burning: cargo, tyres, oil-soaked insulation.
5. **The hold blocks F4 → F6** (28 m, behind the hold), so the east side reaches the nose only through F1.
6. **This is a much bigger site than v02.** v02 was a 30 x 120 m strip; this is about 140 x 140 m. It means:
   - 13 named pieces, plus 7 bodies to loot.
   - 9 fire lights at once. Only the nearest 3-4 should cast shadows.
7. **The stumps may invite questions.** If they look like wood, he will ask why the axe cannot cut them. They must read plainly as charred and frozen.
8. **The shiver point and the death distance are mine,** not Coder 3's: shivering at half the budget, death at twice it. They decide whether a misread scares or kills.
9. **Some numbers are guesses, not tested:** every die time, every ring size, the 45 m sight distance, the 40 m budget with coats, and the size of his big fire's ring (10 m).

## What it needs
**Art (grey box first, then models):**
- Thrown seat row.
- 5 pallets and 6 burst cargo crates (the crash-only wood).
- Cargo ramp door.
- Right engine and wing root.
- Cabin floor section with seat stubs.
- Galley box with crew lockers.
- Life-raft canister.
- Cargo container.
- 3 burnt stump variants.
- Fire beds for 9 crash fires, each with a cold ash version: fuel spill, burning cargo, burning engine.
- Coats on the 7 crew bodies.
- The v02 hulls, kept as they are.

**Coder:**
- **Fire timers:** each crash fire goes out on its own timer (out-by times above), fading over about 10 minutes rather than snapping off, and leaves a visible cold ash bed with no warmth.
- **Cold steps:** shiver at half the budget, hard shiver + grey view + slowing past it, death at about twice it (first-night proposal).
- **Warmth rings:** a ring per fire that refills his cold budget (real numbers from Coder 3).
- **Fire visibility:** the flames must read through fog up to about 45 m.
- **Lights:** only the nearest 3-4 fire lights cast shadows.
- **The axe:** it cuts pallets, crates and floor boards into sticks.
- **Loot:** searchable bodies (coats) and lockers.
- **The big fire:** built in the nose from carried sticks. It needs a wood count that the nose pile alone cannot meet.
- **Shelter check:** the hold counts as exposed.
- **Spawn facing:** turned 54 degrees, to face the nose.

**Level Designer (me), once approved:**
- Move the tail and extend the trail.
- Place the pieces and fires.
- Turn the trees within 45 m into stumps.
- Write the new points.json for the Coder.
