# The Seizer fight v2: what we learn from the Bile Titan (Systems, explore)
office-Systems, 2026-12-03. **DECIDED (director 12-03): "parts" (v2), on Art's shape B (crab, arms raised), so §7 applies.** Build list: `reports/Systems - Seizer fight Coder list.md`. The director sent v1 (`Systems - Seizer boss fight.md`) back with "REVISE": study the Helldivers 2 Bile Titan and make our own spin. This page takes **principles** from it, not its look, moves or story. Everything v1 doesn't change here stays as v1 has it.

---

## 1. The Bile Titan in short (reference only)
Sources: public guides (GamesRadar, PC Gamer, Game8, Sportskeeda), plus how the fight plays. Patches may have changed details.
- **What it is:** the bugs' heavy giant. It walks into the fight, often late, and the whole squad has to deal with it.
- **Armour:** a heavy shell over the head, back and legs. Normal guns bounce off. Legs are a waste of ammo.
- **Weak points:** soft glowing flesh at the mouth and the belly sacs. **Breaking the belly sac turns off its acid attack**, so damage changes what it can do.
- **Moves:** a ranged acid spew (an arc you must move out of), a short-range spray, stomps and leg swipes up close. When it dies it falls and can crush you.
- **The answer:** heavy weapons (anti-tank shots to the head, a railgun stun) or a called-in strike thrown into its path. Players split up: one draws it, one shoots the weak spot.
- **Why it feels good:**
  1. You read it at a glance: a huge shape, and the weak spots glow.
  2. It asks for the **right tool**, not more bullets.
  3. **Damage shows**: sacs burst, attacks stop.
  4. Its ranged attack **keeps you moving**, so you can't stand and shoot.
  5. The death is a **show**: it falls, and the body stays in the world.

## 2. What we borrow (principles), and what we don't
| # | Principle | Bile Titan | The Seizer's own version |
|---|---|---|---|
| 1 | Armour you can read, a weak spot that glows | Shell; glowing belly and mouth | Scrap plating ×0.1; the **violet firebox door** (v1, kept) |
| 2 | **Break a part, lose a move** | Burst the belly sac: no acid | **Break its arm couplings: no seizing.** Break its feed chutes: it can't be refuelled (§3) |
| 3 | The right tool beats more bullets | Anti-tank, railgun, strikes | The **Power Stroke** frees, stuns and breaks couplings. The gun is for the door and the chutes |
| 4 | A ranged attack keeps you moving | Acid spew | **It hurls what it seized:** it rips up one of your machines (or a slag lump) and throws it (§3) |
| 5 | Bait and a split | One draws it, one shoots | **Your factory is the bait:** while it seizes a building it is planted with its arms busy and its door toward you. Solo play, but your buildings play the "other diver" |
| 6 | The death is a show and stays | Falls, can crush, the body stays | It **sways and falls forward** (a crush tell). The stolen fire **flies home** to your engine (heat refill, nest raids "heat" rule). The **wreck stays** as scrap you can salvage for gears |

**What we don't take:** no insect, no acid, bile or vomit, no mouth weak spot, and no squad-only design. The Seizer is a **stolen engine on scrap legs** that grabs what still turns. Its threat is **seizing**: stopping your machines and your engine. That's the part no other boss has, so the fight is built around it.

## 3. Changes to v1
### 3a. Break-states instead of hit-point phases
v1 had phases (fed, cold, last fire). v2 keeps the fed ↔ cold loop and adds **parts you choose to break**, like the Titan's sacs. Each one changes the fight, so the player plans an order.

| Part | Where | Hp | Takes | Broken = |
|---|---|---|---|---|
| **Feed chutes** (2) | On the hump, where Siphons climb in | 15 each | Gun ×1 | Both broken: feeders can't refuel it, so once cold it **stays cold** |
| **Arm couplings** (2) | At the shoulders: thick pins and hoses | 25 each | Gun ×0.3, Stroke ×2 | One: that arm hangs, so the grab and the hurl are slower (tell +0.4 s). Both: **no seizing and no hurl**; only stomp and walk are left |
| **Firebox door** | Chest, violet | Body hp 200 | ×1 fed / ×1.5 cold / ×2 last fire | v1 as is: below 30% the door blows off (last fire) |

- Damage to parts also counts toward the 200 body hp at half rate, so breaking parts is never wasted.
- The look of each break goes to Art (hoses spray steam, an arm drops). Sound: a hard metal snap.

### 3b. New move: the Hurl (the ranged threat)
| | |
|---|---|
| Tell | One arm rears back holding a seized building or a slag lump, and the hooks glow violet for 1.5 s |
| What | Throws it up to 30 m at the Master: 30 damage in a 3 m splash, knockback. A thrown building is **lost** |
| Counter | Move sideways during the tell. Or break that arm's coupling |
| Limit | At most once per 10 s. Not while both couplings are broken |

**Why it's ours:** the ammo is your own factory. Leave it seizing and it will throw your smelter at you.

### 3c. The wreck
- On death it sways for 1 s, then falls forward 6 m (40 damage to anything under it).
- The wreck stays where it falls as scrap: hand-salvage it for **20 gears + 4 circuits**. That's a link to the jump start, since gears are what a dark engine needs.
- The heat refill from the nest raids pick (`seizer_kill_heat` 90) plays as violet fire streaming home to the engine.

### 3d. Kept from v1
Walk, stomp, seize a building, seize the Master (escape by 10 damage to the door, or a Stroke), call feeders, asleep at the nest, the march after 10 min, gripping the engine (heat drains, no ignition, no integrity damage), 200/200/250/300 hp by nest.

## 4. The fight as a player sees it
1. **Spot it asleep** at the nest. Lanterns on the hump. Choose when to wake it.
2. **Wake it:** it calls feeders. Shoot the Siphons on the climb, or the **chutes**, so it can't be fed again.
3. **Lure it onto a cheap building** (a belt, a chest). While it seizes, it's planted: burn the door, or Stroke a coupling.
4. **Strafe its hurls.** Break an arm and the hurls slow; break both and it can only stomp.
5. **Cold and broken:** the door swings wide. Finish it, step out from under the fall, and salvage the wreck.

Target length: 60–120 s for a player who uses the parts; 3 min+ for one who only shoots.

## 5. New knobs (range, default)
`seizer_chute_hp` 5–30, 15 · `seizer_coupling_hp` 10–50, 25 · `seizer_coupling_gun_mult` 0.1–1, 0.3 · `seizer_part_to_body` 0–1, 0.5 · `seizer_hurl_range_m` 15–40, 30 · `seizer_hurl_dmg` 15–50, 30 · `seizer_hurl_r` 2–5, 3 · `seizer_hurl_tell_s` 1–2.5, 1.5 · `seizer_hurl_cd_s` 6–20, 10 · `seizer_fall_m` 4–9, 6 · `seizer_fall_dmg` 20–60, 40 · `seizer_wreck_gears` 0–40, 20 · `seizer_wreck_circuits` 0–10, 4

## 6. Bot checks (home)
As v1 (batch L3), plus:
- parts broken per fight, and in what order;
- hurls landed vs dodged;
- buildings lost to hurls.

**Pass:**
- ≤ 1 down per fight;
- ≥ 60% of hurls dodged;
- a parts-first bot finishes ≥ 30% faster than a door-only bot. That proves breaking parts pays.

Sources: [GamesRadar](https://www.gamesradar.com/helldivers-2-bile-titan), [PC Gamer](https://pcgamer.com/games/third-person-shooter/helldivers-2-bile-titans), [Game8](https://game8.co/games/Helldivers-2/archives/446565), [Sportskeeda](https://sportskeeda.com/esports/how-kill-bile-titans-helldivers-2).

---

## 7. Check against Art's shape B (crab, arms raised; `reports/art/codex/codex_seizer_design5_artpass_v01.png`, office/art)
**Verdict: the v2 fight works with B, and B suits it better than the old shape.** Four moves need small changes, listed below.

| Fight part | With B | Change |
|---|---|---|
| Firebox door | Low in the front of the body, ~2–3 m up, under the arms. Easy to see and shoot | None. It keeps v1's "chest height or lower" |
| Arm couplings | At the shoulders, high (~5–7 m) on each side of the hump. Seen from the front, the raised claws can hide them | The gun can hit them from the ground. **The Power Stroke must count as a vertical column** (it falls from above), or a ground blast won't reach a coupling 6 m up. Note for Coder |
| Broken coupling | A raised arm that drops and hangs is easy to spot at a glance: the best "broken" read of the three shapes | None |
| Grab the Master | v1's tell ("both arms rise") doesn't work: B's arms are always up | **New tell:** the claws open wide and draw back, and the firebox flares (1.2 s). The grab comes down from above |
| The Hurl | The raised arms fit an overhead throw: one claw lifts the building high over the hump | Tell: the claw lifts the prize above the hump and glows (1.5 s), as v2 says |
| Feed chutes | The tall stacks on the hump can **be** the chutes. Siphons climb the legs to them | They're behind the claws when seen from the front, so you **flank to shoot them**. That's good: it moves the player |
| Stomp | Many legs, so "one leg lifts" is hard to read | **New stomp: the front legs rear up and the body slams down** (1.0 s tell), 3 m circle in front |
| Walk and turn | A crab body reads wider than long | It **sidles** sideways at full speed but turns slowly (45°/s). Stay behind its side to keep it turning |
| Fall | The legs splay and the claws crash forward | Crush zone = where the claws land (6 m in front) plus under the body |

### Shape needs for Art (through the Office Lead)
1. **Shoulder couplings visible from the front 3/4 and the side:** thick pins and hoses in a lighter metal than the rust, not violet (violet stays the only light). Leave a gap between the claw and the shoulder.
2. **Two feed chutes:** make two of the hump stacks clearly bigger, with open mouths Siphons can climb into. Keep them on the hump's top or back.
3. **Claws that open and close** (grab tell), and a pose where one claw holds an object above the hump (Hurl).
4. **A broken-arm pose:** one arm hanging down, hoses spraying steam.
5. **Front legs that can rear up** for the stomp.
6. **A lying-wreck pose:** legs splayed, claws forward, firebox dark (it stays in the world as scrap).
7. Keep the firebox **low and in front**, as in the sketch.

---

## 8. Check against a possible body change: concept 13's hulk + B's raised arms (card of-art-seizer-13-or-b)
Looked at: `reports/art/codex/concepts/codex_concept_13_feeding_the_seizer_v01.png` (office/art). It shows a long, low scrap hulk (~9 m) lying at the nest, a hump of round dead cylinder heads, and the violet firebox at the **front top** of the hump. A line of Siphons with lanterns climbs from the tail up the spine to the firebox. The mix would add B's two raised seize arms.

**Verdict: the v2 fight works with 13 + B. It also makes "starve it" easier to read than B alone, because you can see the feeding line.** Changes below. Nothing changes if the director keeps plain B (§7 stands).

### 8a. If the feed chutes become the Siphons' climbing route
| v2 now (B) | With 13 + B |
|---|---|
| 2 feed chutes (stacks on the hump), 15 hp each; both broken = it can't be refuelled | **One climbing route** up the spine from the tail. Its breakable part is the **tail ramp**, the scrap plank and ladder where the Siphons start climbing: `seizer_ramp_hp` 30, gun ×1. Broken = Siphons can't get up, so once cold it **stays cold** (same result as both chutes) |
| Shoot the chutes from the side | The ramp is at the **back**, so the player has to get behind a slow-turning giant. That's a stronger flank than the chutes, with the same "move the player" goal |
| Feeders climb to the door unseen | **The line of lanterns on the spine is the "fed" read.** Count the lights: no Siphons on the spine for 6 s = cold. Shooting them off the spine is the visible way to starve it |
| — | Siphons knocked off the spine fall and die (hp 3), so a line on the spine is an easy chain of kills from the side |

- One ramp instead of two chutes means fewer parts to learn (the door, 2 couplings and the ramp). Telemetry `seizer_part_break` gets `ramp`.
- Knobs: `seizer_ramp_hp` 10–60, 30 replaces `seizer_chute_hp`; `seizer_spine_fall_kill` 0/1, 1.

### 8b. Other changes from the body
| Fight part | With 13 + B | Change |
|---|---|---|
| Firebox door | At the front top of the hump, ~4 m up, facing forward | Still shootable from the ground in front and from the front 3/4. v1's "chest height or lower" becomes **~4 m, front-facing**. A grabbed Master is held at the door, so the point-blank escape still works |
| Arm couplings | At the front shoulders, lower than on B (~4–5 m) | Easier to hit; Stroke as a vertical column still applies |
| Walk and turn | A long body can't sidle like a crab | **Drop the sidle.** It walks forward and turns at 45°/s, so circling to its side and back works, as with v1 |
| Rear safety | Players will camp behind it to shoot the ramp | **New, small: tail sweep.** The tail lifts for 1.0 s, then sweeps a 4 m arc behind: 25 damage and knockback, at most every 8 s. The back is good but never fully safe. Knobs `seizer_tail_dmg` 25, `seizer_tail_r` 4, `seizer_tail_tell_s` 1.0, `seizer_tail_cd_s` 8 (0 turns it off) |
| Stomp | Front legs rear up and slam (as §7) | None |
| Hurl, grab, broken arm | B's raised arms do these | None |
| Asleep at the nest | Concept 13 *is* phase 0: lying down, being fed | The asleep look comes for free: the lantern line climbing while it sleeps |
| Wreck | A long hulk lying flat | A longer wall of scrap: better cover, more salvage room. Same 20 gears + 4 circuits |

### 8c. Shape needs for Art if 13 + B is picked (through the Office Lead)
1. **A clear climbing route** from the tail up the spine to the firebox: scrap planks, handholds, a worn path. Siphons must read as climbing *it*, not floating.
2. **The tail ramp as its own piece** (a hooked-on plank and ladder) that can visibly break and drop off.
3. **B's arms on the front shoulders, the firebox between them**: from the front, the raised arms must not hide the violet door.
4. **Couplings** visible at the front shoulders, in a lighter metal, not violet.
5. **A tail that can lift** for the sweep.
6. Keep the hump of **round** cylinder heads (never a cube), and the firebox as the only light besides the Siphons' amber lanterns.
7. Rules held: no stripes, and no Frostpunk look (rusted raider scrap, not a steampunk city machine).

**Systems' view on the pick:** 13 + B is the better fight. You see the feeding line, the ramp gives a real flank, and the asleep phase looks after itself. Plain B also works (§7). It's Art's and the director's call on looks.
