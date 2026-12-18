# Path of Exile balance method study

Date: 2026-12-19.
Question: how and why Grinding Gear Games (GGG) keeps re-balancing Path of Exile 1 and 2, and what a single-player/co-op survival shooter with stackable weapon mods should take from it.

How to read the confidence marks:

- **[V]** = I read the source in this study (links at the end).
- **[M]** = widely reported and I am confident, but I did not re-open a primary source today.
- **[unverified]** = I could not confirm it. Treat as a lead, not a fact.

---

## 0. Short answer

- The churn is deliberate, but it is not the fun by itself.
- The fun is **solving a new puzzle from a fresh start**. The churn only supplies the new puzzle.
- The reset (new league, empty economy, new characters) is what makes the churn tolerable.
- When GGG nerfed hard **without** giving something new and exciting in return, it went badly. Twice (PoE1 3.15 in 2021, PoE2 0.2.0 in 2025). Both times they apologised and reversed part of it.
- A game with no seasons and no economy has almost none of GGG's reasons to nerf. It keeps only one: "this combination makes the rest of the game pointless."

---

## 1. The league model

### What it is

- PoE1 has run "challenge leagues" since 2013, on a fixed rhythm of about 3 months since 2016. [M]
- PoE2 early access follows roughly 4-month leagues. [M]
- Each league: everyone starts a new character, in a new empty economy, with one new mechanic and a big balance patch.
- Old characters are not deleted. They move to a permanent "Standard" league that few people care about. [M]

### What Chris Wilson said (GDC 2019, "Designing Path of Exile to Be Played Forever")

- The official session description promises: seasons "with predictable release dates and scope", content re-use, procedural generation against staleness, and layered randomness for replay. [V, session description]
- I could not open the talk itself today. The points below are from memory of the talk and secondary summaries. [M / partly unverified]
  - Player numbers spike at league start, then decay over weeks. GGG accepts the decay and plans for the next spike.
  - The aim is that players **come back** each league, not that they never leave.
  - Fixed dates matter. Players plan holidays around league start.
  - Each league is aimed at a different player type, so no single group is ignored for long.
  - Balance changes at league start are part of the "new" in a new league.

### Why the reset makes churn tolerable

| Without a reset | With a reset |
|---|---|
| A nerf deletes a character you still play. | The nerf lands on a character you were going to abandon anyway. |
| Old rich players stay ahead forever. | Everyone is poor again on day one. |
| The best build is known and stays known. | The best build has to be found again. |
| Patch notes are a threat. | Patch notes are the start of the next puzzle. |

- The key point: **the loss is pre-paid**. You already agreed to start over. So a nerf costs you a plan, not a possession.
- This is also why GGG's worst backlashes are about mid-league nerfs or about patches that change the *feel* of the whole game. Those hit things the player still holds.

---

## 2. The stated balance philosophy

### Power fantasy and challenge, both

- Wilson, 3.15 Q&A: mapping stays fast "as it's a power fantasy". [V, community transcript of the Q&A]
- Same Q&A: it is a "10 year game and power creep is something we need to combat". [V, same transcript]
- So the stated target is: you should end up feeling broken, but you should have had to **earn** it, and bosses should still get to do their moves.

### Why they nerf (their stated reasons)

| Reason | Evidence |
|---|---|
| Content trivialised | 3.15 manifesto: mid-tier bosses dying "in a fraction of a second", so boss mechanics never happen. [V] |
| Power creep over years | Every league adds power. Without cuts, old content dies. Wilson called 3.15 a response to a breaking point. [V, via search excerpts of his 22 July 2021 post] |
| Build diversity | 3.15 manifesto: high-multiplier damage supports were always picked, utility supports never. [V] |
| Costs being bypassed | 3.15: triggered skills paid no mana, so the cost that balanced strong skills did nothing. [V] |
| Unfun input | 3.15: flask "piano" spam for permanent buffs. Wilson cited repetitive strain. [V] |
| Room for future power | Wilson: cut now so later leagues can add power again. [V, Q&A transcript] |
| Economy protection | PoE2 2026: Rogers defended a mid-league farm nerf: "I don't care if it's a mid-season nerf." [V, secondary report quoting GamesRadar] |
| One skill dominating usage | GGG publishes skill-usage rankings and says they "help us make future development decisions". [V] A hard usage threshold that triggers a nerf is **unverified**. |
| Server performance | Often cited by the community for some skill/effect changes. **Unverified** in this study. |

### Why they let overpowered builds live for a league

- Rogers (April 2025): "I don't think you can just nerf people in the middle of a league". [V, PCGamesN report of the Ziz interview]
- His reasoning: a mid-league nerf makes the active player worse off. Mid-league **buffs** are fine.
- Wilson said the same in 2021: they dislike mid-league nerfs and try to avoid mid-league buffs too. [V, Q&A transcript]
- Practical effect: a broken build gets about three months of life. Then it is cut at the next reset.
- That three-month window is a feature. Finding the broken thing is the prize. The nerf at reset is the price everyone expected.

### The exceptions they make

- Early access PoE2, first week (Dec 2024): fast nerfs to a few skills. Stated reason: "It is better to do this early." [V, PC Gamer headline quote]
- Things that damage the economy or are bugs. Those get fixed mid-league. [V for the 2026 farm nerf; M in general]
- So the real rule is: **no mid-league nerfs to builds, but exploits and economy leaks are fair game.** The line between the two is where arguments start.

### Nerf outliers, or buff everything?

- GGG's default has been to cut the top, not raise the bottom. Reason: raising everything is power creep by another name, and monsters then need buffs too. [M, consistent with the 3.15 manifesto]
- But they do pair cuts with buffs. In 3.15, melee skills got about 25% more damage at gem level 20 and a list of weak skills was raised. [V]
- After both big backlashes, the public promise shifted toward buffing. See section 4.

### Where they admitted mistakes

- 3.15 (2021). Wilson: mana changes "weren't tested fully on builds"; the flask rework "fell flat"; too many nerfs were bundled; the reveal stream spent too long justifying nerfs. [V, Q&A transcript and Baeclast report]
- 3.15 manifesto was vague on support mana costs, which hid the size of the change. Wilson apologised for that. [V, search excerpt of his post]
- PoE2 0.2.0 (2025). Roberts: "blatant" mistakes, "firing from the hip a lot". [V, PCGamesN]

---

## 3. The method

### Data they look at

| Data | Status |
|---|---|
| Skill gem usage per league, by level band and by league type (softcore, hardcore, solo self-found) | [V] Published for Bestiary league, April 2018. |
| Boss kill times | [V] Used as the headline argument in the 3.15 manifesto. |
| Deaths, clear speed, economy prices and item supply | [M] Referred to in many interviews. Not re-verified today. |
| Streamer and community feedback before launch | [V] After 3.15 Wilson said they would announce balance changes earlier to get feedback. |

- Warning from their own post: raw usage lists are skewed by low-level throwaway characters. They split by level 70+ and 90+ to see the real endgame picture. [V]
- Lesson: **always read usage data at the level of play you care about.**

### Internal testing and its limit

- Wilson admitted the 3.15 mana changes were not tested on real builds. [V]
- With thousands of gem, item and passive combinations, the studio cannot test the space. The players test it in the first weekend.
- This is why the "no mid-league nerf" rule exists. They know they will miss things, so they pre-commit to living with the misses.

### Size and timing of changes

| When | What they change |
|---|---|
| League start (every 3-4 months) | Everything. Big numeric passes, reworks, new skills. |
| First days of a league | Hotfixes for bugs, crashes, and things far below target (buffs). |
| Mid-league | Buffs to undertuned things. Exploit and economy fixes. Rarely build nerfs. |
| Rare "big reset" patches (3.15, PoE2 0.2.0) | Whole-game power level moved down. These are the ones that blew up. |

### Manifestos and reasoned patch notes

- Before a big change GGG posts a "Development Manifesto". It states the problem, the goal, and then the change. [V, 3.15 balance manifesto and 2017 trade manifesto]
- The manifesto does three jobs. It gives theorycrafters material a week early. It moves the argument to the reasons, not the numbers. It leaves a record the studio can be held to.
- It fails when it is vague. In 3.15 the support-gem mana section had no numbers, so the real patch notes felt like a betrayal. [V]

### The numeric levers

GGG almost never removes a mechanic. They turn a dial on it. From the 3.15 manifesto [V]:

| Lever | 3.15 example |
|---|---|
| "More" damage multiplier on a support | Top damage supports cut; six-link damage down an estimated 20-40%. |
| Add a downside to a support | Controlled Destruction now penalises crits. Second Wind became a penalty, not a bonus. |
| Mana cost multiplier | Supports that cost too little were raised. Triggered skills now pay mana. |
| Cooldown / speed | Dash, Flame Dash, Smoke Mine: longer cooldowns, lower speed bonus. |
| Gem level scaling | Melee skills given +25% at gem level 20. |
| Resource generation | Flask charge gain cut. |
| Rule change (rare) | Ailment immunity only applies after removing an ailment. |
| Compensating buff | Poison given 50% more damage inherently. |

- Also in the general toolbox: aura reservation cost, area of effect, number of projectiles, limits ("only one of this support"), and where on the passive tree a node sits. [M]
- Note the pattern: **multiplier, cost, cooldown, downside, limit.** Five dials. A mod system should expose the same five from day one.

---

## 4. Player psychology

### Why they complain and still come back

- Patch notes are content. The week before a league, players read, plan, argue and build in planning tools. That week costs GGG almost nothing. [M]
- League start is a race. Being early on a strong build has real value because the economy is empty.
- Finding something broken before it is fixed is a status win. Others copy you. Streamers and guide writers live on this.
- The knowledge is temporary. That is what keeps it valuable. A solved game has no experts, only a wiki.
- Complaining is part of the ritual. Loud forums and returning players are not in conflict. Both are signs of investment.

### The cost side

- Players who loved one build feel it was deleted, even though the character still exists on Standard.
- "Nerf fatigue": if every strong thing you find gets cut, you stop trusting the search. One PoE2 headline had players saying nerfs discourage creativity. [V, headline only]
- Respec cost makes it worse. PoE2 players hit by a patch could not afford to rebuild. [V, headline only]
- Whole-game slowdowns hurt more than single-build nerfs. A build nerf says "find another build". A feel nerf says "the game you liked is gone".

### Case 1: PoE1 3.15 Expedition (July 2021)

| | |
|---|---|
| What GGG did | Cut support gem damage, raised mana costs, slowed movement skills, reworked flasks, all in one patch. [V] |
| Stated why | Bosses dying instantly, power creep at a breaking point, make room for future power. [V] |
| Reaction | Large backlash. Player numbers reported well down on earlier leagues. [M; exact figures unverified] |
| What GGG admitted | Under-tested mana changes, failed flask rework, too many nerfs at once, poor communication. [V] |
| What changed after | Flasks reworked again in 3.16. Some nerfs partly reversed. Wilson said no more nerfs in 3.16 or 3.17. Earlier balance announcements promised. [V, via reports of the Baeclast podcast] |
| Longer term | A separate optional hard mode was floated. It later shipped as "Ruthless" (Dec 2022). [V for the idea; M for Ruthless] |

- The important move is the last one. They **split the audience instead of forcing one difficulty on everyone.**

### Case 2: PoE2 0.2.0 Dawn of the Hunt (April 2025)

| | |
|---|---|
| What GGG did | A huge patch, widely read as nerf-heavy. Stated view: the build power ceiling was too high. [V, secondary] |
| Reaction | Recent Steam reviews fell to "Mostly Negative". Main complaint: slow and frustrating, especially the campaign. [V, secondary] |
| What GGG admitted | Roberts: "blatant" mistakes, shooting from the hip under the early-access label. [V] |
| What changed after | Within days: monster life cut 25% for levels 15-46 (0.2.0b), class buffs, rare monsters shown on map, less tedium in zones, more crafting currency early. [V] |
| Policy restated | No mid-league build nerfs; mid-league buffs are fine. [V] |
| Later | The following big patch was pitched as fixing "every problem anyone has". [V, headline only] Its details are unverified here. |

- The PC Gamer analysis names the core tension: GGG wants "meaningful combat", most players want to "blast". [V, headline]
- Both cases show the same thing. **Players forgive a nerf to a thing. They do not forgive a nerf to the pace.**

---

## 5. The studio name and the stance on friction

- I found no source where GGG explains the name. The common reading is "grinding for gear", the heart of the genre. **Unverified.**
- Their stance on friction is well documented in the 2017 Trade Manifesto, written by Chris Wilson. [V]
  - "Easy trade reduces the number of times a character improves their items."
  - Fewer upgrade moments means a shorter, flatter game.
  - The hope that the next monster drops an upgrade is the main reason to keep killing monsters.
  - Easy trade would force lower drop rates, or the game becomes trivial.
  - The inconvenience left in trading is there on purpose.
- The same thinking shows in loot and crafting. Deterministic crafting (Harvest, 2021) was cut because near-perfect items became too easy. [V, secondary quote of the manifesto]
- The idea of items having "weight" (picking up and using an item should feel like a decision) is a GGG talking point. [M; I did not find the primary text today]
- One line summary: **GGG treats friction as the thing that gives rewards their value.** They would rather be accused of tedium than hand out rewards that mean nothing.
- Fair criticism: they often overshoot, and they are slow to admit when friction is just friction.

---

## 6. Contrast with other games

| Game | Model | How balance is handled | What happened |
|---|---|---|---|
| Diablo 4 | Seasons, shared economy light | Season 1 patch 1.1.0 (July 2023) nerfed broadly. | Backlash. Devs said they "don't plan on doing a patch like this ever again". [V] |
| Diablo 3 | Seasons, no real economy after 2014 | Buff-led. Each season pushes a few sets far above the rest. | Huge power creep, but accepted, because nothing is at stake between players. [M] |
| Warframe | No resets, permanent accounts | Mostly adds power. Nerfs are rare and get strong push-back because players keep items for years. | Heavy power creep; old content trivial; devs add new harder modes on top. [M] |
| Helldivers 2 | Co-op PvE, no reset | Early 2024: frequent nerfs to popular weapons for "balance". | Backlash peaked Aug 2024. A "60 day plan" followed. Director: balance "should be fun". The creative director agreed nerfing is "an unimaginative way" to tune. Buff patches won players back. [V, secondary] |
| Risk of Rain 2 | Single-player/co-op roguelike | Broken item stacks are the point. Runs end, so nothing persists. Difficulty scales with time. | Loved for it. [M] |
| Vampire Survivors | Single-player | Being absurdly overpowered at minute 25 is the goal. Few nerfs. | Loved for it. [M] |
| Factorio | Single-player/co-op, one long world | Very stable numbers. Large changes saved for major versions and the expansion. | Players build for hundreds of hours without fear of a patch. [M] |

### What differs with no economy and no seasons

- No other player is harmed by your broken build. The "fairness" reason to nerf is gone.
- There is no reset, so a nerf always lands on something the player still owns and uses. This is the Warframe and Helldivers situation, not the PoE one.
- There is no league start, so there is no free "solve it again" moment. If you want one, you must build it into the game (new game, new seed, new tier of mods).
- The only reasons left to nerf are: the combination removes the game's threat, or it removes the reason to use anything else.
- Helldivers 2 is the closest case to a co-op shooter. Its lesson: when players say a strong gun is fun, raise the weak guns and the enemy pressure, do not cut the gun.

---

## 7. What this means for a single-player/co-op survival shooter with stackable weapon mods

These are my own recommendations. They follow from the evidence above but they are judgement, not sourced fact.

### 7.1 Is the churn itself worth copying?

- No. Without resets, churn is all cost.
- Copy the **discovery**, not the churn. Discovery can come from the game, not from patches.
- Ways to get discovery without patches: mods found in the world in a different order each seed; mods that change meaning depending on weapon type; later tiers of mods that re-open old choices.

### 7.2 Where to allow broken combinations

| Allow it | Why | Risk |
|---|---|---|
| Late in the progression, after real effort | PoE's rule: broken is earned. It is the reward for hours of search. | Late game may become a victory lap. Accept some of that. |
| On one weapon at a time | The player still needs other tools for other jobs. | Needs enemies that actually demand other tools. |
| In combinations the player had to notice | A found synergy feels like the player's cleverness. | If it is obvious, it is just "the build". |
| With a visible cost | Broken damage that eats fuel, heat, ammo or durability stays a decision. | Costs that are too mild get ignored. Costs too harsh kill the fun. |

- Do **not** allow broken combinations that remove the survival pressure itself (cold, scarcity, darkness). A gun can be broken. The world should not be.
- That is the same split as PoE: the build may trivialise monsters, but GGG protects the economy and the pace of rewards at all costs.

### 7.3 How to stop one combination trivialising everything

Use the five GGG dials, in this order of preference.

| Tool | How it works in a shooter | Pro | Con |
|---|---|---|---|
| Cost multiplier per mod | Each added mod multiplies ammo, heat, fuel or wear (PoE: mana multiplier). | Self-limiting. Stacking is always legal but never free. Fits a survival game: power costs supplies. | Needs the resource to really be scarce. |
| Limited slots per weapon | Small weapons 1-2 slots, big ones 3-4 (PoE: links). | Easy to understand. Makes the weapon itself part of the build. | Slot count becomes the only thing that matters if too generous. |
| Downsides on the strongest mods | More damage but slower fire, louder, more recoil, attracts enemies. | Creates real trade-offs and identity. | Players hate downsides that feel like a tax. Make them playable around. |
| "More" vs "increased" split | A few multiplicative mods, many additive ones that share one pool. | Lets you control the ceiling with a handful of numbers. | Must be explained simply or it confuses. |
| Enemy counters | Some enemies resist a damage type, punish noise, or need a second tool. | Keeps variety alive without touching the player's gun. | Hard counters feel unfair. Use soft ones (takes longer, not immune). |
| Uniqueness limits | "Only one mod of this family per weapon". | Cheap kill-switch for a runaway stack. | Feels arbitrary if overused. Keep for emergencies. |

- Prefer cost and downside over caps. A cap ends the search. A cost continues it.
- Tie costs to the survival loop. If a broken gun burns heat or fuel the player also needs to stay alive, the system balances itself and is on theme.
- In co-op, watch for one player's build removing the other player's job. That is the one place a "fairness" nerf still applies.

### 7.4 How to tune a first baseline

1. Pick one plain reference weapon with no mods. Give it a target time-to-kill on a reference enemy. All else is a ratio to this.
2. Give every mod a budget in the same unit (for example "+X% effective damage per second" or its equal in utility).
3. Price each mod: stronger effect, higher cost multiplier. Start costs higher than feels right. Lowering a cost later is a buff, and buffs are welcome.
4. Measure, do not guess. Build a test bench that fires every weapon-plus-mod set at the reference enemy and logs damage per second, damage per unit of supply, and time-to-kill.
5. Look for outliers by ratio. Anything above about 2x the median for the same investment is a suspect. Anything below about 0.5x is dead and needs a buff.
6. Check **pairs and triples**, not single mods. Broken things come from multiplication between mods, never from one mod.
7. Change few numbers at a time, and change them by enough to notice (20-30%, not 5%). GGG's small quiet changes taught players nothing; its big bundled ones broke things. Aim between.
8. Fix an outlier with the mildest dial first: cost, then downside, then multiplier, then a limit. Never remove the mechanic if a number will do.
9. Leave some outliers in on purpose. Decide which ones, and write down why. A system with no best answer has no discovery.
10. Record each change with its reason, manifesto-style: problem, goal, change. It keeps later tuning honest.

### 7.5 Does periodic rebalancing have value without leagues?

| Option | Pro | Con |
|---|---|---|
| No rebalancing after launch except fixes (Factorio style) | Trust. Players invest long-term in one world. Fits a persistent world. | Mistakes stay. The solved build stays solved. |
| Buff-only tuning between content drops (post-2024 Helldivers style) | Old save files only get better. Weak mods get a second life, which is a small "new puzzle". | Slow power creep. Enemies need to grow too. |
| Nerfs only with new content, and only for things that remove threat | Keeps the game from collapsing. The new content softens the loss. | Still hits owned gear. Must be rare and explained. |
| Seasonal resets | Gets the full PoE effect. | Wrong for one long persistent world. Needs a live team. |
| Built-in fresh starts: new seed, harder mode, challenge modifiers (Ruthless / roguelike style) | Gives "solve it again" with zero patches. The player chooses the reset. | Costs design work. Only some players will use it. |

My position:

- During development and early access, rebalance freely and say so. Players accept it under that label, as PoE2 shows, until the pace of the whole game is cut.
- After release, default to stable numbers. Buff weak things. Nerf only what deletes the threat, and pair it with something new.
- Never nerf the pace. If the game needs to be harder, add a harder place or mode. Do not slow the existing one.
- Put the "new puzzle" into the world: new seeds, new mod tiers by height or distance, enemies that shift what is good. That replaces the league.
- Keep difficulty options separate from mod balance. GGG's own fix for the easy/hard fight was a second mode, not a compromise.

### 7.6 The frank risks

- A stackable multiplier system **will** produce a build that is 10x the intended power. Plan for it. Do not plan to prevent it.
- If supplies are generous, cost-based balance does nothing. The mod system is only as balanced as the survival economy is tight.
- Enemy counters are the most expensive tool to build and the easiest to get wrong.
- Too many downsides and players stop experimenting. PoE gets away with heavy friction because its audience chose it. A wider audience will not.
- Measured balance finds number outliers. It does not find "boring". Only play finds that.

---

## What I could not verify

- The content of Chris Wilson's GDC 2019 talk beyond the official session description. Retention-curve and "players come back each league" points are from memory and secondary summaries.
- Any Wilson quote saying balance churn is deliberately used to refresh the metagame. The idea is consistent with what GGG does, but I found no direct quote today.
- The full text of Wilson's 22 July 2021 Reddit post ("Some thoughts from Chris"). I saw only search excerpts. The Q&A notes I used are a community-made transcript, not an official one.
- Exact player-count or retention numbers for 3.15 Expedition.
- Server performance as an official nerf reason.
- A fixed skill-usage percentage that triggers a nerf. GGG confirms it uses usage stats; no threshold was found.
- The origin of the name "Grinding Gear Games".
- The primary source for GGG's "item weight" language.
- Details of PoE2 patches after 0.2.0 (the 0.3.0 and 0.4.0 balance approach, and anything about a 1.0 launch). I saw headlines only.
- The Rogers quotes on the 2026 mid-league farm nerf come from one secondary article quoting other outlets.
- Several PC Gamer and GamesRadar articles opened as headline only. Where I cite them, I cite the headline.
- Warframe, Diablo 3, Risk of Rain 2, Vampire Survivors and Factorio rows are from general knowledge, not re-checked.

---

## Sources

Primary (GGG and developers):

- 3.15 balance Development Manifesto, 20 July 2021: https://www.pathofexile.com/forum/view-thread/3147157
- Trade Manifesto, Chris Wilson, 3 Nov 2017: https://www.pathofexile.com/forum/view-thread/2025870
- Skill Usage Statistics (Bestiary), 11 April 2018: https://www.pathofexile.com/forum/view-thread/2129907
- GDC 2019 talk announcement: https://www.pathofexile.com/forum/view-thread/2320362
- GDC 2019 talk video (not viewed today): https://www.youtube.com/watch?v=tmuy9fyNUjY
- GDC session write-up: https://www.gamedeveloper.com/design/video-designing-i-path-of-exile-i-to-be-played-forever
- "Some thoughts from Chris" Reddit post, 22 July 2021 (seen as excerpts only): r/pathofexile post id op73wg
- Community transcript of a 3.15 Q&A with Chris Wilson: https://pastebin.com/raw/yUE01aTE
- PoE2 0.2.0 patch thread: https://pathofexile.com/forum/view-thread/3740562
- PoE2 0.4.0 patch thread (not read): https://www.pathofexile.com/forum/view-thread/3883495

Secondary reporting:

- Baeclast podcast report (3.15 admissions), 13 Aug 2021: https://mein-mmo.de/en/path-of-exile-was-really-too-hard-developer-admits-we-completely-failed,710559
- Post-3.15 plans, 30 Aug 2021: https://mmobomb.com/news/path-of-exile-chris-wilson-talks-about-balance-flasks-more
- 3.15 manifesto coverage: https://www.mmobomb.com/news/path-exile-produces-lengthy-manifesto-detailing-balance-changes
- Ziz interview with Rogers and Roberts, 9 April 2025: https://www.pcgamesn.com/path-of-exile-2/developer-interview-zizaran
- Same interview, other coverage: https://www.gamepressure.com/newsroom/there-were-some-blatant-f-ups-the-poe-2-devs-admit-their-mistakes/z57cd7
- PoE2 0.2.0 backlash: https://www.pcgamer.com/games/strategy/path-of-exile-2s-nerf-happy-update-has-the-playerbase-revolting-review-bombing-their-baby-and-scorning-the-developers-promises-like-reading-a-blizzard-post-on-fixing-diablo-4
- PoE2 0.2.0 design-tension analysis, 7 April 2025: https://www.pcgamer.com/games/rpg/path-of-exile-2s-disastrous-new-update-reveals-the-core-tension-at-the-heart-of-its-design-how-do-you-make-a-game-with-meaningful-combat-when-everyone-just-wants-to-blast-monsters
- PoE2 0.2.0 scale of changes: https://www.gamepressure.com/newsroom/poe-2-shocks-players-with-the-scale-of-nerfs-update-020-introduce/z67c6f
- PoE2 first nerfs, 9 Dec 2024: https://www.pcgamer.com/games/rpg/path-of-exile-2-gets-its-first-hits-with-the-nerf-bat-to-bring-mace-slams-magnetic-arrows-and-stinky-clouds-in-line-it-is-better-to-do-this-early
- PoE2 "trying to avoid nerfing" (headline): https://www.gamesradar.com/games/action-rpg/path-of-exile-2-developer-says-we-are-trying-to-avoid-nerfing-skills-and-builds-but-as-it-sets-its-sights-on-a-popular-explosive-build-players-argue-it-discourages-creativity
- PoE2 respec-cost complaint (headline): https://www.pcgamer.com/games/path-of-exile-2s-build-breaking-patch-leave-fans-calling-for-better-respec-options
- PoE2 next-patch pitch, 20 Aug 2025 (headline): https://www.pcgamer.com/games/rpg/lets-fix-every-problem-anyone-has-path-of-exile-2-director-says-its-massive-next-patch-should-pull-the-game-out-of-its-dawn-of-the-hunt-depression-era
- PoE2 2026 mid-league farm nerf: https://www.explosion.com/209119/ggg-director-nerfed-vaal-temple-mid-season-has-no-regrets/
- Diablo 4 patch 1.1.0 response: https://www.pcgamer.com/diablo-4-nerfs-patch-1-1-campfire-chat-livestream
- Diablo 4 campfire chat (official): https://news.blizzard.com/en-us/article/23985148/catch-up-on-the-season-of-the-malignant-campfire-chat
- Helldivers 2 60-day plan: https://www.pcgamer.com/games/third-person-shooter/helldivers-2-game-director-says-a-chargers-rework-and-an-update-to-fire-damage-are-part-of-a-60-day-update-plan-what-matters-most-now-is-action-not-talk/
- Helldivers 2 "nerfing is unimaginative": https://gamesradar.com/games/third-person-shooter/as-the-first-big-helldivers-2-patch-of-arrowheads-60-day-plan-wins-back-divers-the-shooters-creative-director-agrees-that-nerfing-is-an-unimaginative-way-of-tweaking-a-game
- Helldivers 2 reflection: https://www.pcgamer.com/games/third-person-shooter/the-guns-werent-doing-what-it-says-on-the-box-johan-pilestedt-reflects-on-helldivers-2-balance-changes-that-disrupted-the-positive-vibes
- Fan-made PoE design-tension notes (used for leads only): https://saschb2b.github.io/game-mechanics/games/path-of-exile/design-tensions
