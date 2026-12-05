# Systems Designer: fear, expeditions and the endgame v01 (2026-12-06, DRAFT, nothing locked)

> **PARKED (Lead + director, 12-06): the settlement as a system.** The text is kept, but none of it is live: Heart, Dread, Answers/Tunings, Asks/Loads, Demands/Terms, Jamming/Choke, the Walkout/Drift, rations and lamp oil. The director: "we can have a good game with just factory and expedition".
> **What stays instead:** the Hands as build drones only (a thin Factorio-robot version). See `Systems Designer - Materials and navigation pass v02.md`, section 4.
> **Side 3's new layer is now DISTANCE** (trains, the gun wagon, the Throw/Pull, blueprints + Hands).
> **The final push:** everyone still fights (wall slots + escort), with no meter modifiers.
> Sections 2 (expeditions) and 3 (the ending) still stand where they don't lean on the meters.

**The ask (director, 12-06, through the home Lead, after the GM's Storyline v02):**
1. Make the town's fear a real mechanic, and give the people a motivation. Look at Frostpunk's Hope and Discontent.
2. The expedition loop is weak: why go out again and again?
3. Is the four-arm-ends endgame fun or a chore? Make it a climax.

**Rules kept:**
- Make-it-hard.
- "Strictly inspired by Factorio for now", with Helldivers for the fight half and Frostpunk only for the town.
- Player text uses engine and world words only.

**Names:** every name here is a placeholder for the GM.

**Clock:** hours are on the **whole-game clock**, Sides 1–4 = 0–5 / 5–11 / 11–17 / 17–24 h (fuel v04's clock table).

---

## 1. The town's fear and the people's motivation (PARKED 12-06)

### 1a. What Frostpunk does (my own summary, from playing knowledge; no numbers copied)
- **Two meters.** **Hope** is how much the people believe they'll survive. **Discontent** is how angry they are at the leader right now.
- **What moves them:**
  - cold homes, hunger, sickness and deaths;
  - harsh choices (long shifts, child labour);
  - and good things: warm homes, kept promises, a good outcome after a crisis.
- **Laws:** a book of laws, one signed per cooldown. Each law fixes one problem and costs something else. Late laws split into two paths (Order or Faith) that give the leader tools to push the meters.
- **Promises:** the people ask for something with a deadline. Keeping it raises Hope and lowers Discontent a lot; failing it does the opposite, harder.
- **The extremes:**
  - high Discontent brings protests, then an ultimatum, then exile;
  - low Hope brings the same end by another road.
  - So the meters are a **lose state**, and every warmth and work decision is also a decision about them.
- **What makes it work:** the meters are fed by systems the player already runs (heat, food, work shifts). It is not a separate minigame. The rare law and promise choices are the only *new* actions.

### 1b. Our version: two meters, fed by what you already do

| meter (placeholder; GM names, e.g. *Spark* and *Knock*) | what it is | who it belongs to | when it shows |
|---|---|---|---|
| **Heart** (0–100, start 50) | the people's will to work for the engine | the Hands, then the town | from S3.1 (the Hands, ~11 h) |
| **Dread** (0–100, start 0; the town arrives at 55) | fear of the engine and of the one who woke it; the uncle and the Rule feed it | the town | from S3.9 (the brother's news, ~15 h); the town brings it in S4.2 (~17.5 h) |

**Why two and not one:** they pull against the core loop in different ways.
- **Heart** rewards a warm, safe settlement. It is the Frostpunk "warmth and needs" side.
- **Dread** punishes **pushing the engine hard**: red ships, the Primer, raids that reach the yard. It's the uncle's Rule turned into a number. It is the brake on the greed the whole game teaches. **That is the real tie:** the town is afraid of exactly the thing that makes you strong.

### 1c. The needs (Side 3 on)
Three needs, each tied to a system we already have.

| need | what meets it | ties to |
|---|---|---|
| **Warmth** | every bunkhouse (8 people) inside warmth: main R, a bubble or a shaft strip | fuel tier R and the shafts (fuel v04) |
| **Lamp oil** | 1 Lamp oil per bunkhouse per 10 min (Pitch + a Still step) | the Pitch chain |
| **Rations** | 1 Ration per 4 people per 10 min, grown in the fin marshes (the Radiator) or traded at the gear-towns | the expedition loop (2) and trains |

### 1d. What moves the meters (draft numbers)

| event | Heart | Dread |
|---|---|---|
| all needs met, per hour | **+6** | |
| lamp oil short, per hour | −4 | |
| rations short, per hour | −8 | |
| a bunkhouse frozen, per minute it stays frozen | −1 | |
| a bunkhouse freezes (event) | | +2 |
| the engine goes COLD (once, then per minute COLD) | −5, then −1/min | +3 |
| a Hand dies | −3 | +2 |
| a raid held at the yard (nothing lost) | +2 | |
| a raid breaks into the yard | −3 | +3 |
| a red ship (past the red line) | | **+1** |
| a ship past the last mark | | **+5** |
| the Primer burning, per hour | | **+2** |
| the uncle's word at the fire, every 30 min (Side 4) | | **+3** |
| an Ask kept / failed (1f) | +10 / −10 | −5 / +5 |

So a careful player who keeps bunks warm and ships safe sees Dread creep up slowly, only from the Primer and the uncle. A greedy player who rides the red sees it climb fast.

### 1e. What the meters do in play

| state | effect |
|---|---|
| Heart ≥ 75 | Hands work **×1.25** (build, carry, repair); they crew outposts on their own; word spreads, and **1 new Hand per 30 min** walks in |
| Heart 25–75 | normal |
| Heart ≤ 25 | Hands work **×0.75** |
| Heart ≤ 10 | **1 Hand leaves every 5 min** for the Flats |
| Dread ≥ 60 | **the uncle's Demand**: one at a time, 15 min to meet it (e.g. "no red ship for 20 min", "bank the engine to BASE for 10 min", "put a warding stone at the gate"). Meet it: Dread −10. Refuse or fail: Dread +10 |
| Dread ≥ 85 (Side 4) | **the Jamming**: townsfolk jam one face to 50% output until you go and clear it (a 30 s hold at the face, sometimes under attack). The Hands won't work inside the faces |
| Dread 100 | **the Walkout**: half the town and a quarter of the Hands leave for the Flats. They come back if Dread stays under 40 for 30 min |

**No game over.** This is an open-ended factory game; the loss is people, output and time, which is hard enough. Frostpunk's exile doesn't fit a 24 h save.

### 1f. Answers and Asks (our laws and promises)
**Answers** (laws):
- One per **20 min**, permanent.
- 6 to start, in two branches that unlock in Side 4.
- No more than you can read on one page.

| branch | Answer (placeholder) | effect | cost |
|---|---|---|---|
| any | **Bunks at the warm wall** | bunkhouses inside R 85 need no lamp oil | they take build room |
| any | **Shift songs** | Heart +4/h | Hands ×0.95 |
| any | **Warm meals at the engine** | rations −20% | 2% of the smelt rate |
| **Keep the Rule** (Side 4) | **Warding stones** (1 per 20 people) | Dread gains ×0.7 | stone + build room |
| Keep the Rule | **The uncle's seat** | Demands get 25 min, not 15 | red ships give Dread +2, not +1 |
| **Show the Engine** (Side 4) | **The open face walk** | Heart +6/h; Dread −1/h | one face can't ship red while people walk it |
| Show the Engine | **Lamps from the engine** | no lamp oil needed anywhere in warmth | 3% of the smelt rate |

- You can take only **one branch**: the first Side-4 Answer locks it.
- **Keep the Rule** makes the town quiet but caps your greed.
- **Show the Engine** wins the people over, but costs output, and Dread only falls slowly.

**Asks** (promises):
- One appears every **~30 min**. Accept within 10 min, then meet it in 30 min. Ignoring one changes nothing.
- Examples:
  - "keep every bunk warm for 15 min";
  - "bring in the lost at the Overflow" (a sortie);
  - "clear the Sump on the north side";
  - "no red ship for 15 min";
  - "build a second bunkhouse".

### 1g. The payoff in the climax
The meters pay off in the Vigil, so they aren't a side system.
- **Heart ≥ 50:** the Hands man the walls in the Vigil (each Hand is a weak gun on a wall).
- **Dread < 40:** the town fights too, and **the uncle takes a gun** (V1's beat becomes earned).
- **Dread ≥ 60:** the town hides. The uncle's people jam a face at the worst moment, which is **one cause of V2, "a face falls"** (the other is raiders). The brother's crank (V3) still saves it.

The story beats stay the same; the meters decide who stands beside you.

### 1h. Not a chore
- The meters are fed only by things you already do: warmth, fuel, raids, how hard you ship.
- The only new actions are 1 Answer per 20 min and 1 Ask per 30 min, both optional.
- No per-person needs, no sickness, no housing grid. Bunkhouses are buildings like any other.
- **Bot measure:** log Heart and Dread every minute, plus Demands met or failed, and Walkouts. Target: a steady bot holds Heart 45–70 and Dread 30–60 in Side 4 without Answers; a greedy bot (red ships) hits a Demand within 30 min.

---

## 2. The expedition loop: why go out, again and again

### 2a. Why it's weak now
- Once a shaft or a train reaches a resource, it's automated, so there's no reason to go back.
- Nests are cleared once.
- Story beats pull you out one time each.
- Helldivers works because **missions are the loop**: drop, do objectives under fire, grab samples, extract. Samples are the only way to upgrade the ship. Our "outside" has no repeatable reason yet.

### 2b. The fix: four pulls that renew themselves

| pull | what it is | why it renews | the Factorio / Helldivers reference |
|---|---|---|---|
| **1. Relics** (expedition-only materials) | three grades found only outside: **Filings** (common), **Castings** (rare), **Bronze** (top) | research past tier 1, Flywheels, Stroke charge, call-down shells and the face fittings all need them; you can't make them | Helldivers samples |
| **2. Sumps that grow** | raider camps spread: a new Sump seeds every **~60 min** within 300–600 m of your farthest building; each hour a Sump lives, raids from its side are **+10%** bigger (max +50%) | it never stops: the world fights back | Factorio biter expansion + pollution |
| **3. Flares** (timed rich spots) | a Pitch boil, an ember fall, a burst seam: a rich deposit that lasts **20–30 min**, then goes cold | they appear every ~40 min, somewhere new | Helldivers' timed side missions |
| **4. Veins run dry** | far outpost veins are finite (Factorio-like); the near ring stays endless (the coal floor) | every few hours an outpost must move outward | Factorio ore depletion |

Plus one **people** pull in Side 3: Hands and lost people come in only if you go and get them (Asks).

### 2c. Sorties: the shape of one trip
- **The map shows 2–3 offers** at once (Flares, Sumps, salvage sites, Asks). Each shows its reward grade and how long it stays.
- **Go out → do it under fire → come home.** A sortie is not a separate level: it's the same world. You run, ride the tractor, take the train, or (Side 3 on) **Drop**.
- **The mission clock is the engine.** While you're away, the COLD timer runs and you can't ship. So **the Flywheel ladder sets how long a sortie can be.** This is the tie that makes it all hang together:

| Side | travel | sortie length (fits the window) | timer |
|---|---|---|---|
| 1 (0–5 h) | on foot, ≤ 550 m | **5–8 min** | 360 s → 600 s (Flywheel ~3 h) |
| 2 (5–11 h) | foot + tractor + Long Shaft paths, ≤ 600 m warm, the bowl beyond | **8–12 min** | 600 → 900 s (~8 h) |
| 3 (11–17 h) | trains to Stack stations, then on foot; **the Drop** from ~14 h | **12–18 min** | 1200 s (~13 h) |
| 4 (17–24 h) | the Drop + trains; set-piece sorties at the arm ends (3) | **15–20 min** per leg | 1200 s, the Primer at home |

- **Out in the cold, you don't heal.** Regen works only inside warmth (main R, bubbles, strips). Helldivers has stims; we have "get back to warmth". Service Crate call-downs heal anywhere.
- **Raids while you're away:** Noise fills only from ships, so a raid comes only if you left with Noise high. Leaving right after a big ship is a gamble: a long BONUS but a raid waiting. Turrets and the Heat Sump (turret kills at half) hold or don't. Outposts near a live Sump get hit while you're away (S2.6).

### 2d. The Drop (Helldivers' drop, our way)
- **Unlocks ~14 h** (Side 3, after the Line).
- The engine throws a capsule where you aim, inside the shaft range of your fuel (Spirit 1.2 km, Primer 2.5 km). It is a revved call-down, so the rule "every call-down is revved" holds.
- **Cost per drop:** 1 Spirit (2 later on the Primer).
- **Extraction:** call the **Recall** (placeholder). Hold **60 s** at the beacon under attack, then the line pulls you home. Or ride a train back for free.
- **Why it matters:** it cuts travel to near zero in the late game, so sorties are about the fight, not the walk. It is the Helldivers half's front door.

### 2e. How often (the time budget)
The design frame says **half the time is fighting.**
- Home raids at ~every 8–12 min, 2–3.5 min each, are about **25%**.
- **One sortie every ~30–40 min, 8–15 min long, is the other ~25%.**
- Over 24 h that's about **35–45 sorties**: about 6 in Side 1, 10 in Side 2, 12 in Side 3 and 12 in Side 4 (4 of them set pieces).

### 2f. Pull out vs keep home

| pulls you **out** | keeps you **home** |
|---|---|
| Relics gate research and call-downs | the COLD timer (can't ship while away) |
| Sumps make raids grow each hour | Noise: a raid waiting if you left loud |
| Flares expire | the town's Heart and Dread (a COLD engine and a frozen bunk hurt both) |
| veins run dry | the factory needs you to rev for the BONUS |
| Asks and lost people | no healing out in the cold |

**Relic numbers (draft), per sortie:**

| sortie | reward |
|---|---|
| Flare | 15–25 Filings + the Flare's bulk resource |
| Sump cleared | 4–8 Castings |
| salvage (Cold Blocks, burst pits) | 10 Filings + 2 Castings + a carving (a recipe or lore) |
| Deadblock or herald | 1–3 Bronze + a gadget |

**Research use (rough):**
- Tier-2 techs: 20–50 Filings.
- Tier-3: 5–15 Castings.
- Stroke charge III+ and Flywheels: Castings.
- Face fittings: Bronze.

The Coder and Systems would re-cost the tech tree once this direction holds.

---

## 3. The ending: climax or checklist?

### 3a. The director's version, checked
"The four arm ends need resources from each side, plus a big base rebuild, train lines to each side, and many expeditions on the way."

**It turns into a chore if:**
- the four ends are the **same verb four times** (go, collect, come back);
- **travel** is most of the time (2.2 km × 4, there and back);
- the rebuild is **tearing out working lines by hand** to place the same lines bigger;
- it's gated on **quotas** ("bring 500 X") with no new pressure;
- nothing **escalates**: the 4th end feels like the 1st.

**It's a climax if:**
- each end is a different test of something you built;
- the world gets visibly more dangerous as you go;
- the rebuild is a **planning** job done by your people, not by your hands;
- everything (fuel, shafts, trains, call-downs, the Heat Sump, the town) is tested at once in a final hold.

Frostpunk's last storm and the Factorio rocket both work this way: a final test of the machine you built.

Verdict: the director's ingredients are right. Their **order and shape** decide which one it is.

### 3b. The proposal: four tests, one fitting, one hold

**The four ends** are set-piece sorties.
- You pick the order.
- Difficulty goes by **how many ends you've done**, not by which one (agency without a weak first pick).
- Each end has one Turnover part, **one resource found only in that land**, and **one test**:

| end | its land's resource (placeholder) | the test (a different verb each time) | what it checks you built |
|---|---|---|---|
| **N Intake** | **Rime glass** | **Hold a warm road**: run a Primer shaft spur into the wind while the frost pushes back at 2 m/s; hold the strip open for 10 min | the fuel chain and the shafts |
| **E Squeeze** | **Spall iron** | **Drive the crush**: push a train through piston canyons that close in a rhythm; time the runs (the rev rhythm again) | trains and timing |
| **S Drive End** | **Bronze** (the bulk vein) | **The big fight**: the Deadblock's kin at the giant shaft; call-downs and the gun wagon | call-downs and the fight |
| **W Exhaust** | **Ash salt** | **Hold a forward camp**: the only warm land, thick with deep Sumps; a forward base must survive 3 raids | the Heat Sump, turrets and walls |

**After each end the world escalates:**
- raids +1 size step everywhere;
- one more Sump seeds;
- the God Engine's stir is felt (a tremor, the frost line flickers).

The 4th end comes at the world's worst.

**The rebuild becomes "the Face Fittings":**
- Not a tear-out. Each face gets one big **Fitting** (a 6 × 6 build) that needs its land's resource, brought in **bulk by train**: one line per arm, 100–200 units each.
- **Factorio's answer to rebuild chores is planning tools plus robots.** Ours:
  - **blueprints** (copy and paste, unlocked ~15 h);
  - **a rail planner** (drag a line along an arm's old causeway bed);
  - **the Hands build what you plan** (they are our construction robots, and Heart sets their speed).
- So the rebuild is a 20–30 min planning job, not 2 h of placing.
- Each Fitting raises its face's output so the Vigil's "full output on all four faces" is possible. That's S4.9's face load gauge, made of the things you fetched.

**The Deep and the Vigil stay as the GM wrote them.** The Vigil (300 s) tests everything at once. The town meters decide who stands with you (1g).

### 3c. Side 4 time budget (17–24 h = 7 h)

| part | time |
|---|---|
| S4.1–S4.3: the Primer, the town arrives, Dread and the Answers' branch | 0:45 |
| the four ends (each ~50 min including its train line, set-piece sortie, and fetching the resource), with Flares, Sumps and Asks between | 3:20 |
| the Deep (S4.6–S4.7) | 0:45 |
| the Face Fittings (planned, Hands build, trains feed) | 0:40 |
| buffer for raids, the town's Demands, and Jammings | 1:00 |
| the Vigil, the last carving and the Turnover | 0:30 |
| **total** | **~7:00** |

### 3d. Anti-chore rules for the endgame
1. **No end without a new verb.** If an end plays like another, cut it or change its test.
2. **Travel under 20% of an end's time.** Trains, the rail planner and the Drop make this true.
3. **Nothing is torn out by hand.** Upgrades go on top (Fittings), and the Hands do the building.
4. **Quotas only through trains.** The player never carries bulk; you fetch the first sample and set up a line.
5. **Escalation is visible**: the world gets worse after each end, so the last end is the hardest.
6. **Everything returns in the Vigil**: fuel, shafts, trains, call-downs, the Heat Sump, the town.

---

## 4. Open questions for the director
1. Two meters (**Heart** and **Dread**), or Dread only? My pick: two. Heart rewards warmth, and Dread brakes greed.
2. Is **no game over** right? The loss is people, output and time (a Walkout), not the save.
3. Relics as the expedition-only materials (Filings, Castings, Bronze): OK? They'd need a tech-tree re-cost.
4. **Sumps that grow** (a new one ~every 60 min, raids +10% per hour alive): OK, or too much pressure on top of the COLD timer?
5. **The Drop** at ~14 h, costing 1 Spirit, with a 60 s Recall hold: OK?
6. No healing in the cold: OK? (Service Crates heal anywhere.)
7. The four ends in **any order**, with difficulty by count: OK?
8. The rebuild as **Face Fittings** built by the Hands from blueprints, not a tear-out: OK?

## 5. For the GM (story, not briefed)
- **Names to make:** Heart and Dread (engine words such as *Spark* and *Knock*), the Answers, the Asks, the Demands, the Jamming, the Walkout, Relics (Filings, Castings, Bronze), Flares, the Drop and the Recall, the four end resources, and the Fittings.
- **The uncle's Demands** are a voice line each.
- **The branch pick** (Keep the Rule or Show the Engine) is a story moment in Side 4.

## 6. Coder 1's buildability check (12-06): Systems' answers (nothing locked)
1. **Hands building:** yes to the cheap version. Inside warmth, blueprint ghosts fill in at a rate: ~~1 building per 6 s × Heart~~ (superseded 12-06: see the Hands build rate in Materials pass v02, section 4). A few Hand figures work at the front ghost. There is no real logistics, and there is no fill outside warmth.
2. **Hands in fights:** yes. Wall gun slots are the main use. Plus one escort squad of **4–6** with follow-and-shoot AI, for the final push only.
3. **The final push:** merging the Vigil into the Turnover is the GM's story call; the meters in 1g stay. Numbers:
   - a **360 s** burn with a push every **30 s** (12 pushes);
   - a face under 90% pauses the count;
   - raids come non-stop for the whole burn.
4. **The pressure stack:** yes.
   - In Side 4, **no new Sumps seed**. Live ones keep the raid bonus they had, frozen at that level.
   - The ends' escalation (3b) and the Smoke are Side 4's pressure instead.
   - The Smoke eats only the Cold Blocks band, outside ~1.8 km.
   - Jammings come only at Dread ≥ 85, so a normal run doesn't stack all five.
5. **The Drop:** no instant drop is needed. A **3–6 s** flight that loads the land is fine. If the land isn't loaded yet, the capsule hangs at the top of its arc until it is. The 60 s Recall hold stays.

## 7. Storyline v04 alignment (12-06, Systems' side, sent to the GM and the Coder; PROPOSED until the GM's v04 is agreed)
The director opened cross-talk for this one job. The GM leads v04. These are Systems' positions; where they replace parts of sections 1–3 above, this section wins.

1. **The rebuild:** settled. Face Fittings go on top, built from blueprints. The Hands fill ghosts (section 6, point 1), and trains bring each end's resource. Nothing is torn out by hand.
2. **The pulls are merged into the GM's four reasons to go out** (carvings, Wakes, Falls, people). My 2b pulls fold in:

   | GM's reason | takes in | numbers |
   |---|---|---|
   | **Carvings** | — | one-off story goals; no loop numbers |
   | **Wakes** | Flares, Sump seeding, dry veins | Appear on each face opened or fuel tier reached, plus one every ~40 min, inside shaft reach + 300 m. A rich spot with a finite vein (Filings + the local bulk resource). **Unclaimed for 60 min → it becomes a Sump** (+10% raid size per hour alive, max +50%). A claimed vein runs dry in ~1.5–3 h. |
   | **Falls** | Relics (Castings, flask parts, gun-wagon plate; Bronze from Side 3) | Come after a loud night: a raid triggered at Noise ≥ 150%, or a ship past the last mark. **At most 1 per 45 min.** The crater lasts **20 min**; raiders race you to it (and the Deadblock in Sides 2–3). Loud play brings more Falls and more Dread. |
   | **People** | Asks, rescues | Heart up, more Hands |

   Sumps no longer seed at random; they grow only from Wakes you ignored. The trip lengths and the ~1 trip per 30–40 min from 2c–2e stand.
3. **End order:** the GM's order. The first three ends are in the player's order, and the uncle's end is always last. Difficulty goes by how many ends are done. **Cost cut (agreed with Coder 1, 12-06): only two ends get a special test.**
   - **N** holds a warm road (it reuses the shafts).
   - **W** holds a forward camp (it reuses the fight and the turrets).
   - **E** and **S** get a landmark, a guardian fight and a vault, and they differ by arena:
     - **E** is a tight-canyon fight: close quarters, no room for turrets, the pistons as cover.
     - **S** is the open-arena big fight under the Drive Shaft: call-downs, and the gun wagon if the Line reaches it.
   - Drive the crush (train timing) is cut.
   - Rule 1 in 3d bends to "**no two ends play the same**".
   - This takes the cost from ~6–8 weeks to ~3.
4. **The Smoke deadline and escalation are one system.** Strokes are the steps, and the Smoke is the deadline between them.
   - After each stroke: +1 raid size step everywhere, every Wake flares (×2 output for 10 min), and the Smoke edge jumps in. Stroke 2 always swallows the farthest outpost (the GM's beat).
   - Between strokes, the Smoke eats one Wake or outpost in the outer band every **~20 min**, with a 3 min grey warning. The outer band is outside ~1.8 km, never the arm-end lands, the Lines or Home's side.
   - Falls land only outside the Smoke. So waiting shrinks your outer resources and loot, but there is no fail state.
   - No Wake turns into a Sump in Side 4: the Smoke takes them instead.
5. **The final push** (director 12-06: the most intense moment; ALL settlement people fight). The Vigil merges into the Turnover.
   - A **360 s** burn with a push every **30 s** (12 pushes) at full rate. A face under 90% pauses the count, and raids come non-stop.
   - **Every** Hand and townsperson fights on wall gun slots, plus the 4–6 escort.
   - **This changes 1g:** the meters now set how well they fight, not whether: fire rate ×0.75 / 1 / 1.25 by Heart. The uncle takes a gun at the start if Dread < 40; otherwise at V3, when the brother runs in.
   - The GM's rules stay: stop or overrun is the last input, and V4 comes after it.

### 7b. After the GM's points A–F (12-06; replaces 7 where they differ)
- **Wakes:**
  - A Wake wakes rich for **20–30 min** (×2).
  - If claimed, it stays as a finite vein that runs dry in 1.5–3 h.
  - If unclaimed with raiders on it for 60 min, it seeds a Sump.
- **Falls:**
  - About **every 90 min** after loud nights, never closer than 45 min.
  - The crater lasts 20 min.
  - It holds Castings, a chance of Bronze, and flask parts.
  - Bronze otherwise comes from the Deadblock and the heralds.
- **End order:** any order, with difficulty by count. The uncle's end has one extra gate the first time you reach it: the brother's night walk (S4.9).
- **The Smoke:** a step after each stroke, plus Systems' slow creep between strokes (one Cold Blocks Wake or outpost every ~20 min, 3 min warning). **The creep is still open with the GM.**
- **Ends:** only N and W get special tests. E is a canyon guardian fight; S is the open big fight.
- **The final push:** everyone fights. **Up to ~24 gunners are drawn**; the rest add fire rate to the slot they stand behind (Coder). Dread ≥ 60 means the uncle's people jam a face (one cause of V2), and the uncle takes a gun only at V3.
- **Names (GM, PROPOSED):**
  - Spark (Heart), Shudder (Dread);
  - Tunings (Answers), Calls (Asks; Systems flags a clash with call-downs), Terms (Demands);
  - the Choke (the Jamming), the Drift (the Walkout);
  - the Throw (the Drop), the Return Stroke (the Recall).

### 7c. Agreed (12-06): Storyline v04
Systems said yes to `explore/GM - Storyline v04 (agreed with Systems + Coder).md`. Where it differs from sections 1–7b, v04 wins:
- **The Smoke creep** swallows only *unclaimed* Wakes or empty sites. Only the strokes take lit outposts.
- **Names (PROPOSED):** Asks = **Loads**, the Recall = **the Pull**.
- **Spirit timing:** fuel v04's clock moved Spirit to ~10:30–11:30 h (the end of Side 2) and the Great Flywheel to ~11:30–12 h, to match v04's 24 h table.
