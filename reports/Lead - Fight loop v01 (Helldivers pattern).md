# Fight loop v01: the Helldivers pattern in our game (Lead)
Mon 7 Dec 2026. **PROPOSAL for the director. No department works from this yet.**

Data: `reports/explore/research/Helldivers 2 combat data.md` (bug front, wiki data version 1.007.203).
Our enemies: `reports/explore/enemies/GM - Enemy ecosystem rule book v01.md`. Their behaviour stands. Their reasons (gods, the rite) were written before the hijack story and get rewritten in the story pass.

**How far each number can be trusted:**
- **[solid]** read from the wiki's data tables.
- **[weak]** a forum claim, an old community test, or the researcher's memory. You can check these best by playing.
- **[mine]** my own proposal or arithmetic. Not tested.

As with Factorio, we take the pattern and the pacing, with our own enemies, weapons and names.

---

## 1. Why the Helldivers fight works
Eight things carry it. The right column says whether we can change it.

| # | What Helldivers does | Number | Change? |
|---|---|---|---|
| 1 | **Three enemy weights.** Fodder dies in 1 to 2 bullets. The middle takes a third to half a magazine. Heavies ignore rifles completely | Rifle: 1 bullet, 5 bullets, 25 bullets, then no damage at all [solid inputs, computed] | **Keep.** This is the whole feel |
| 2 | **One armour rule.** Weapon beats armour = full damage. Equal = 65%. Lower = the shot bounces | 100% / 65% / 0% [solid] | **Keep.** It is why a new weapon matters |
| 3 | **Weak points.** A heavy has a soft or fatal part that a cheap gun can reach with skill | Charger: about 28 rifle bullets in the back, or 1 anti-tank shot to the head [computed] | **Keep** |
| 4 | **The player is fragile.** 3 to 4 hits from small enemies kill; a heavy's stomp kills at once | 125 health [solid] | **Keep** (it fits "make it hard") |
| 5 | **You run dry.** The rifle you land with holds about 30 seconds of held trigger | 315 bullets; a refill at most every 180 s [solid, computed] | **Keep.** This is where our factory comes in |
| 6 | **Big answers are called in under fire.** You type a code while being chased, throw a beacon, wait 3 to 8 seconds | 4 slots; strikes return in 70 to 240 s; a support weapon in 480 s [solid] | **Ours:** revving replaces the code |
| 7 | **Your own progress raises the pressure.** No clock makes it harder. Each nest you close, the main goal, and above all waiting at the exit bring more patrols | Patrol every 100 to 174 s solo; up to 5 times faster at the exit [weak] | **Keep** the shape |
| 8 | **One small enemy can call a flood.** It stops, makes a sound and a mist. Kill it in time and nothing comes | About one call every 150 to 250 s; 20 to 40 arrive [weak] | **Keep.** It makes the smallest enemy the first target |

What it does **not** have: your character never gets stronger. Progress is a wider toolbox. That fits us: the factory is what widens the toolbox.

---

## 2. Which of our enemies is which of theirs

| Helldivers | Its job in the fight | Health [solid] | Ours | Difference |
|---|---|---|---|---|
| Scavenger, Pouncer | Fodder in packs; calls the flood | 60 | **Swarf** | Ours is a true swarm, counted in hundreds (section 4) |
| the calling stance | The flood alarm | - | **Whistle** | In Helldivers any small bug can call. Ours is one clear enemy: kill it and the swarm scatters. Easier to read |
| Hunter | Fast flanker that leaps and slows you. The main killer in a swarm | 160 | **Kindler** | Ours clings and drains warmth instead of slowing |
| Warrior | The plain line fighter, the bulk of the middle | 325 | **GAP** | We have no plain middle fighter. See below |
| Hive Guard | Armoured blocker; the first enemy your rifle bounces off | 500, armoured front | **GAP** | The enemy that teaches the armour rule |
| Spewer | Ranged; a stream that kills in a second, or lobbed shots | 750 | **Stoker** (throws burning clinker) | Close match. Not built yet |
| Brood Commander | Small boss that summons fighters | 800 | none | Not needed early |
| Stalker | Invisible hunter from its own lair. The fix is to find the lair | 800 | none | Not needed early |
| Charger | Heavy that charges. Dodge sideways, hit the back | 2,400, rifle-proof shell | **Knocker** | Close match, already specified with a tell (three knocks) |
| Bile Titan | Walking boss. Needs a call-in or an anti-tank weapon | 6,500 | **Founder** | Ours also eats buildings and drinks an outpost cold |
| Shrieker | Flyer from a nest tower | 80 | Porters (drop from above), later | Late game |
| Hive Lord | Set-piece giant | 150,000 | the colossi | Not a fight for now |
| Bug nest and its holes | The thing you go out to close | 1 to 14 holes | **Sump** | Same role. See section 3 |
| **nothing** | - | - | **Siphon** | Ours alone. See below |

**The Siphon has no Helldivers twin, and that is right.** It is the Factorio side of the game: the pack that comes to your yard, steals and wrecks. It is the home raid. Out on an expedition it is the worker you find around a Sump.

**The two gaps matter.** Helldivers' middle weight is what makes a rifle feel good: enough bullets that you must aim, few enough that you win. We have fodder (Swarf), specials (Kindler, Stoker) and heavies (Knocker, Founder), but no plain fighter and no armoured one. My proposal: two new members of the Siphon family, a guard that fights and a plated one. Names by the job-name rule, later.

---

## 3. Their mission, our expedition

| Helldivers | Ours | Change? |
|---|---|---|
| Drop from orbit onto a map, 40 minute timer | You leave home on foot, by vehicle or by train. **The clock is your warmth meter**, not a timer | **Ours** |
| Main goal, optional goals, nests | The goal is what the factory needs: a new ore field, a fuel, a part. Sumps guard it | **Ours** |
| Close a hole with an explosive inside it | Same: a blasting charge into each mouth of the Sump. Charges are made by the factory | **Keep** |
| Patrols that walk toward where you were | Same | **Keep** |
| Pressure rises with your progress | Same, and it has a reason here: each Sump you close and each outpost you light is more warmth where there was none | **Keep** |
| Samples count only if you carry them out | What you found counts only when it reaches warm ground | **Keep** |
| Extraction: hold a circle for 2 minutes, the peak of the mission | The way home, or holding the new outpost until its heat is up. The train ride home with the load is the big version | **Ours** |
| Stratagem: type a code, throw a beacon | **Rev to call a capsule.** Good revving = faster and closer. A bad rev = late or off target [mine] | **Ours** |
| Call-ins return on a cooldown, unlimited uses | **No cooldown. The limit is your stock**: every capsule is something your factory built and loaded [mine] | **Ours.** This ties the two games together |
| Refill pod every 180 s, shared | An ammunition capsule from your own stock | **Ours** |
| 5 lives each, then one every 2 minutes | Open. See question 3 | **Open** |
| 4 players | Alone first. Co-op later (planned) | - |

**What you rev out there (my proposal):** early, your vehicle carries a small driven wheel and you rev at the vehicle. The later technology "long-range rev" lets you call from a hand unit anywhere. So the first expeditions keep you near your vehicle, and the tech sets you free.

**The numbers to start from [mine, to be play-tested]:**
- Rifle: fodder 1 bullet, Kindler 2, the middle fighter 5, the plated one bounces from the front.
- The Knocker ignores the rifle from the front. The back, a tier 2 weapon or a capsule kills it.
- The Founder needs a capsule or the Engine's great gun.
- Master: dies to 3 or 4 small hits.
- Carried ammunition: about 30 seconds of held trigger, so one expedition burns several refills.
- Alone you cannot hold a Helldivers squad's flood. Their four players make roughly 20 to 50 kills a minute [weak]. One player is about a quarter of that, before the swarm.

---

## 4. The swarm (what Helldivers does not have)
Your picture: it starts small; deeper in the cold it is bigger than we are; we fight it from the roof of the train.

**I think it can work, with one rule: a swarm is a flow, not a crowd of single enemies.**
- A Helldivers horde is 40 to 80 bugs, each one aimed at [weak].
- A swarm is hundreds. You do not aim at one; you cut the flow. So it needs weapons that hit an area or a line: flame, a sweeping gun, a blast. A rifle is the wrong tool, and that is the lesson it teaches.
- It never dies to the last one. It breaks: kill the Whistle, or thin it enough, and it scatters.

**Three sizes, one per stretch of cold [mine]:**

| Where | Size | Count | The fight |
|---|---|---|---|
| Near home, first cold band | Ankle high, a rust carpet | Hundreds | Do not walk through it. Burn a path |
| Middle bands | Dog size | A hundred or more | It chases vehicles. The first roof fights |
| Deep cold | Bigger than us | 20 to 40 big ones, with the small carpet running between them | The train fight |

A swarm of hundreds that are all bigger than us would be unreadable and too heavy to draw. So in the deep cold the big ones are few enough to aim at, and the carpet around them keeps the swarm feeling.

**The train fight:**
- The train is moving warmth. The rule book already says moving warmth drags the Swarf after it, so the reason is there.
- You stand on the roof. They run alongside, climb the sides and try to reach the locomotive.
- The gun wagon (approved 5 Dec) is your heavy weapon. You move between wagons as the swarm shifts sides.
- **The choice:** drive faster and you make more heat, which wakes more of the carpet ahead, but you leave the ones behind. Drive slower and the swarm is smaller but it catches you [mine].
- The cargo is the stake. A wagon they strip is a load you lose.

**The risk:** it must not become a turret section where you only hold the trigger. It needs reasons to move along the roof, and the speed choice.

**How to find out cheaply:** a bench where the train stands still and the ground scrolls under it, grey boxes for the swarm. If that is fun in grey, it is worth building.

---

## 5. The first loop of the two games together
1. The factory runs. One of its lines makes ammunition.
2. Your warmth grows, so Siphons come to the yard. Turrets and walls hold the edge; you fight in third person where they break through. This is the Factorio pressure.
3. The home ore runs thin, or a recipe needs something that is not here. This is the Factorio reason to go out.
4. You load ammunition and capsules and leave the warm ground. The warmth meter starts to fall.
5. On the way: patrols you can avoid, and the first small Swarf carpet.
6. At the field: a Sump. You fight in, kill the Whistle first, and put a charge in each mouth. A Knocker comes; you rev and call the capsule that kills it.
7. You light the outpost. It becomes warm ground: your meter refills there, and the field feeds the factory.
8. The new warmth draws them to the outpost too. So you need more ammunition, better weapons and more capsules.
9. Those are the dearest things in the tier, so the factory must grow. Back to step 1.

Each step makes the need for the next. That is rule C of Direction v2, now running across both games.

---

## 6. What I need from you
1. The enemy match in section 2: right, or what to change? And the two new middle enemies (a fighter and a plated one): yes?
2. Capsules limited by stock, with no cooldown: yes, or do you want cooldowns as well?
3. Death out there. My lean: you wake at the nearest warm ground, and what you carried lies where you fell, to be fetched. Or do you want lives like Helldivers?
4. The swarm as a flow that breaks, in three sizes, with the scrolling-train bench as the first test: yes?
