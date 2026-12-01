# Systems: the first raid as a real fight (task #36, proposal)

Systems Designer, 2026-12-01. Card `sys-first-raid`. Pictures: `ArtSource/Board/Fight/raid1_*.png`.
**The director (locked as #36):** "I think I understand why I felt the enemy is weak. They don't attack me. So there is no threat. When the raid happens, I want to feel overwhelmed, just like when we play Helldivers. So there should be 2 enemies: one steals your resources, another tries to kill you. Before we see the Knocker, we have to have a good fight with just the first raid first."

## What the enemies do today (from the code)
- **Siphons** walk straight at spills, then chests, then drill buffers, then the engine. They bite only what blocks them, and a Siphon goes for you only if you come within 5 m.
- **1 Siphon in 7 is a "biter"** (`biter_every` 7) and goes for the Driver. Its bite does 5 damage per second at 1.5 m, with no tell and no lunge to dodge.
- **The Driver:** 100 hp, heals 4 hp/s after 7 s without a hit. At 0 hp you're down for 8 s, then a pod brings you back and what you carried spills.
- **So a first raid of about 10 Siphons sends 1 biter that nibbles for 5 a second.** You can't feel that. The director's read is right: nothing hunts you.

## The idea: two jobs, so every raid is a choice
| | **Siphon** (keep) | **The hunter** (new; the GM names it, Art draws it) |
|---|---|---|
| Wants | your ore | **you** |
| Never | attacks you unless you block it | touches ore |
| Body | about 1.3 m, hunched, a sack on its back | **low and long, about 1.8 m nose to tail, 0.9 m high**, a hard head, legs that coil |
| hp | 5 (First 10 minutes v1) | **8**: about 2.5 s of steady fire at 60% hits |
| Speed | 5 m/s | **6 m/s**: just under your sprint (6.75), so you can buy a step, never escape |
| Attack | — | **a pounce:** crouch 0.5 s, then a 4 m leap, **12 damage**, 1.5 s to recover. Up close, a bite of 6 damage per second |
| Pack | spreads to targets | **comes in 2s and 3s and flanks:** spawns 30–60° apart, circles at 6–8 m, and one pounces at a time |
| On death | the ore burst (keep) | a hard crack and a short burst; it fills the Power Stroke charge a little (the reward for fighting) |

**The choice:** shoot the hunters and live, or shoot the Siphons and keep your ore. Helldivers keeps one rule here: the thing trying to kill you comes first, and the cost of that is what you lose.

## Readable tells (it must never feel cheap)
1. **The pack announces itself:** a shriek on spawn, and red eyes that show from far away.
2. **A screen-edge marker** for every hunter off screen (Helldivers-style).
3. **The pounce tell:** it crouches, its head glows, a hiss for 0.5 s, then it leaps in a straight line. **A sidestep or a dash dodges it.** A missed pounce leaves it stuck for 1.5 s, which is the moment to shoot.
4. **When you're hurt:** a red screen edge below 50%, a heartbeat below 25%, and the camera kicks on each hit (exists).

## Getting downed and coming back
| Knob | Today | **Proposal** | Why |
|---|---|---|---|
| Driver hp | 100 | 100 | — |
| Hunter pounce / bite | — | **12 / 6 per s** | a pack of 3 downs you in about 6–8 s if you stand still and ignore them |
| `regen_delay` | 7 s | **4 s** | hit and run: break contact and you come back quickly, which keeps fights moving |
| `regen_rate` | 4/s | **8/s** | |
| Down time | 8 s | **6 s** | |
| While you're down | — | **hunters go for the nearest Siphon target** (they guard the loot) | going down costs ore, not a chain of downs |
| First down ever | — | **no spill, 4 s** | the lesson, not a punishment |

## The first raid (the fight lesson in the tutorial, about 8–10 min)
| Time | What comes | What the player learns |
|---|---|---|
| Tell, 6 s | a rumble and "Raiders from the south" | where they come from |
| 0:00 | **Wave 1: 6 Siphons** go for the drill buffers | shoot the thieves; they don't hurt you |
| 0:15 | **Wave 2: 2 hunters**, a shriek from the side | dodge the pounce, then shoot it while it's stuck |
| 0:30 | **Wave 3: 4 Siphons + 1 hunter** together | the choice: you or your ore |
| about 1:00 | the last one dies or flees | the raid report: ore lost, hunters killed |

- First raid only: hunter damage is ×0.75, so a player who dodges never goes down, and one who ignores the hunters does.
- In total, 10 Siphons and 3 hunters. The first raid comes by 12 min (`first_raid_by_min` from First 10 minutes v1).

## After the first raid: "always a little overwhelmed"
- **Raid mix:** a hunter costs **2 raid points**. The director spends **25% of each raid's points on hunters**, which is about 3 hunters at 0:40 and 6 at 2:00.
- **At most 8 hunters alive at once** (`max_hunters`), so it never turns unfair.
- **Strain:** a hunter counts **5** (a Siphon counts 3), and Driver damage already counts. Hunters push Strain into the band.
- **The Knocker** comes later, as today (after the first nest), and it's the big one. By then the player has had a few good fights with hunters.
- **Downs target:** stays about 1 per 4 raids late in tier 1, none in the first 3 (the first-raid damage scale and dodgeable pounces).
- **Today's biter Siphon** (`biter_every`) goes away: hunters do that job. Set it to 0.

## New knobs (for the Coder once picked)
- `hunter_hp` 8, `hunter_speed` 6, `hunter_pounce_dmg` 12, `hunter_bite_dps` 6, `hunter_pounce_tell_s` 0.5, `hunter_pounce_m` 4, `hunter_recover_s` 1.5.
- `hunter_points` 2, `hunter_share` 0.25, `max_hunters` 8, `strain_per_hunter` 5.
- `first_raid_hunter_dmg_mult` 0.75.
- `regen_delay` 4, `regen_rate` 8, down time 6; `biter_every` 0.

## Questions for the Coder (through the Lead)
- Can Gleaner AI gain a circling state (orbit at 6–8 m, one pouncer at a time) cheaply, or should it be a new class?
- The Driver has a sprint (×1.5) but no dodge today (checked in `Engineer.cs`). A **sidestep dash** (about 3 m, a 1 s cooldown) is needed for the pounce to be fair. It's part of this proposal (`dash_m` 3, `dash_cd_s` 1).

## Addendum (board round 7): no waves you can see, a base that can die, hardcore in numbers
**The director (sys-first-raid = Build it):** "the wave ideas has to not be so telling. We must not make the player know it is a wave. But felt like this is a natural stuff happening. Also I want the enemy to be able to break your base too. Same as factorio. Rebuild has same cost. So it is punishing. This is a hardcore game when it come to combat."
The hunter, the dash and the downs above stay as they are. This addendum changes how a raid is *shown and paced*, and what it can *destroy*.

### A. No waves the player can see
The Director (Noise, raid points, Strain, surge-and-rest shape B) stays as it is, out of sight. What the player sees changes:

| Today | **Change** |
|---|---|
| Fixed waves (wave 1, 2, 3) on a fixed 14 s gap | **A stream of groups.** The raid's points are spent as groups of 1–6, each after a random gap of 4–25 s (`group_gap_min_s` 4, `group_gap_max_s` 25). The size and the gap are both random, and they ramp up and then die out over 60–150 s. Strays between raids stay, so small visits and real attacks blur together. |
| One spawn side per raid | **1–2 directions**, from where the nests are; one in 4 groups comes in from 30–60° off the main line (`group_offline_share` 0.25). |
| Text tell "Raiders from the south" + a 6 s countdown | **A world tell only:** a distant rumble and shriek from that direction, birds and dust rising. The first time ever, one line of hint text names the sound ("They come when the engine is loud"). No countdown. |
| "RAID HELD / RAID LOST" banner and a report with "raid" in it | **A quiet line when it's over:** "Quiet again. Lost: 12 ore, 1 drill." Nothing says "raid". A wreck marker over each ruin (it exists). |
| The held bounty paid as a raid reward | **The bounty drops from kills**, where they die (K1: visual only). There is no raid-end payout to announce that a raid ended. |
| Words "wave", "raid", "incoming" in player text | **Gone from player text.** Code and telemetry keep them. |

**The first raid (the lesson) without waves:** the same budget (10 Siphons + 3 hunters), but as about 6 groups at random gaps:
- **The first 2 groups:** Siphons only.
- **The first hunters:** they come together in the 3rd or 4th group.
- **The last hunter:** it's mixed into one of the last groups.

The lesson order holds (thieves first, then hunters, then both), but nothing shows where one part ends.

### B. The base can be destroyed (Factorio rules)
**What each enemy goes for:**
- **Siphons:** ore first (spills, chests, drill buffers, as today). Once a drill's buffer is empty, they **bite the drill itself** (the polluter: Factorio biters go for what makes the noise). They chew anything that blocks them.
- **Knockers:** buildings on their path to the engine, one after another, in a straight line. They're the base wreckers.
- **Hunters:** you only, as above. They never bite buildings.
- **The engine:** cracked by bites (0.5% each, today). It never dies; see objective 10 in the engine brief.

**Building hp, on Factorio's scale:** our `wall_hp` 60 ≈ Factorio's stone wall 350, so the factor is 0.17.

| | Factorio | **Ours** (knob) | One Siphon alone (1 hp/s) | A group of 4 Siphons |
|---|---|---|---|---|
| Wall | 350 | **60** `wall_hp` | 60 s | 15 s |
| Drill, furnace, inserter, belt | 150–200 | **25** `building_hp` (today 10) | 25 s | 6 s |
| Chest | 100 | **15** `chest_hp` | 15 s | 4 s |
| Knocker | — | 5 hp/s | — | a drill in 5 s |

**How a building dies:**
- **At 0 hp it's destroyed.** It doesn't become a wreck you mend by walking past. It's gone.
- **Its contents spill** on the ground (Siphons grab them).
- **It leaves a ghost:** a red outline of the building, the same as Factorio 2.0, which gives ghosts on death from the start.
- **To rebuild,** stand near the ghost with the item and click (or press the build key over it). This **costs the full recipe again**. There is no refund, no insurance and no free rebuild.
- Ghosts can be cleared. They never block building.

**Damaged but not destroyed:** walking past mends, as today, and it's free. The punishment is losing the building, not scratches. That keeps mending from becoming a chore and makes "did it die?" the question that matters.

The ghost is not a card. It's Factorio's rule, and without it the rebuild is only tedious, not more punishing. If the director wants no ghosts (harder still), it's a one-line knob: `ghost_on_death` 0.

### C. What "hardcore" means in numbers (targets for the bot and for playtests)
| Measure | Target | Today |
|---|---|---|
| An **undefended** mid tier-1 attack (about 40 points) | destroys **6–10 buildings** ≈ **15–25% of a tier-1 base's build cost**, about 5–8 min of mining to rebuild | 0 destroyed (wrecks mend free) |
| A **well-defended** attack (you're there and you fight) | **0–2 buildings** lost, mostly at the break-in | — |
| A **lost** attack (half the base unguarded) | can take a whole drill line; the engine drops to about 70–80% integrity | — |
| **Downs** | about 1 per 4 attacks late in tier 1; none in the first 3 (as above) | — |
| **First attack ever**, ignored | 1–2 drills lost and ~15 ore. It hurts but you recover in 2 min: the lesson. | — |
| **Death spiral guard** | after an attack that destroyed ≥ 25% of the base, the next one waits at least `spiral_rest_s` 240 s (on top of `relax_s`). Hardcore, not hopeless. | — |
| **Engine at 0% integrity** | **waits on the director** (objectives page, choice D). Systems pick: a side cracked to 0% closes until it's mended with parts; the other sides keep running. Never game over. Until then, keep today's behaviour. | flash below 30% |

**New knobs:**
- `building_hp` 25, `chest_hp` 15, `ghost_on_death` 1, `spiral_rest_s` 240;
- `group_gap_min_s` 4, `group_gap_max_s` 25, `group_offline_share` 0.25.

**Retired:** `wave_gap_s` (replaced by the group gaps). Bot pass check: rerun R1b seeds; raid held 60–85% (unchanged); the undefended-attack row above, measured with `bot_no_fight` if the Coder can add it cheaply.
