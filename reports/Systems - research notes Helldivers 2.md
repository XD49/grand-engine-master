# Helldivers 2: design decisions (research notes)

Scope: Helldivers 2 (Arrowhead, Feb 2024) design decisions, the stated reasons behind them, what they cost the player, and why they work. Sources are listed inline. Quotes are kept short and everything else is paraphrased. **[unsourced]** marks claims from memory that I did not find a source for this session. Where only a headline was readable (PC Gamer and GamesRadar pages were often cut off), I cite the headline wording and say so.

Source quality, best to worst:
- **Primary-ish:** PlayStation Blog interview, Arrowhead patch notes (via Shacknews), and dev Discord/Reddit posts as reported by the press.
- **Community data:** helldivers.wiki.gg, which is datamined or tested by players. These numbers drift from patch to patch.
- **Opinion:** player commentary.

---

## 0. Core philosophy (applies to every topic below)

- **"Don't mimic", use one systemic rule set.** Pilestedt (creative director, then CEO, later CCO) says the studio's approach is "don't mimic, understand deeply and go from there". They build one rule set that covers everything in the world, with only minor exceptions. ([PlayStation Blog](https://blog.playstation.com/2024/03/12/helldivers-2-how-arrowhead-turned-the-twin-stick-shooter-original-into-a-bombastic-ps5-sequel/))
- **Believability comes first.** Pilestedt: "The most important thing when we make games is believability." Friendly fire, physics and ballistics all follow from that. (same source)
- **"Fragile humans, overpowered tools."** The stated fantasy is "the fragility of humans with overpowered tools versus physically superior foes". (same source)
- **"A game for everyone is a game for no one."** This is an Arrowhead motto, credited to CEO Shams Jorjani rather than Pilestedt. Pilestedt has made the same point with a car analogy: a car built for everyone serves no one, and the market is now big enough for niche games. (search summaries of [GamesRadar](https://www.gamesradar.com/games/third-person-shooter/helldivers-2-designer-outlines-arrowheads-trainwreck-in-slow-motion-design-philosophy-and-another-essential-guiding-star-the-tingle-in-the-ass) and [PC Gamer](https://www.pcgamer.com/games/third-person-shooter/helldivers-2-cco-johan-pilestedt-says-the-industrys-got-it-backwards-by-putting-features-over-fundamentals-we-talk-way-too-little-about-the-core-philosophy)) The original GamesIndustry.biz wording was not checked.
- **Fundamentals over features.** Pilestedt argues the industry has this backwards: "We talk way too little about the core philosophy." ([PC Gamer, headline](https://www.pcgamer.com/games/third-person-shooter/helldivers-2-cco-johan-pilestedt-says-the-industrys-got-it-backwards-by-putting-features-over-fundamentals-we-talk-way-too-little-about-the-core-philosophy))
- **The "it could happen" design trick (GDC 2025).** Pilestedt described convincing the studio that an "it could happen" approach (plausible, systemic outcomes) is very powerful. ([GamesRadar](https://www.gamesradar.com/games/action/helldivers-2-boss-outlines-the-single-design-trick-that-eventually-led-to-his-breakout-success-this-works-i-think-were-gonna-be-rich-someday), via search summary)
- **Tabletop roots.** The farcical friendly-fire comedy is said to come directly from tabletop RPG chaos (D&D, Call of Cthulhu). One headline motto: "Let the player do the action, and you'll see what happens." ([PC Gamer](https://pcgamer.com/games/third-person-shooter/helldivers-2-director-explains-how-its-freedom-and-wacky-guns-were-inspired-by-tabletop-let-the-player-do-the-action-and-youll-see-what-happens); [TechRadar](https://www.techradar.com/gaming/helldivers-2-aims-to-channel-the-immersive-quality-of-dungeons-and-dragons-says-game-director))
- **Two "guiding stars" for combat**, from an Arrowhead designer's Reddit post (account AHGS_Designer_Patrik, likely Patrik Lasota, head of product testing), reported by [GamesRadar](https://www.gamesradar.com/games/third-person-shooter/helldivers-2-designer-outlines-arrowheads-trainwreck-in-slow-motion-design-philosophy-and-another-essential-guiding-star-the-tingle-in-the-ass):
  - **"Trainwreck in slow motion."** Fights should escalate, but not too fast, and stay recoverable. Spawn counts are balanced against enemy movement speed, so you feel outmatched but can usually run away. Many attacks knock you around or nearly kill you instead of killing you outright. That gives you time to think "oh shit" before you die, or survive.
  - **"The tingle in the ass."** These are moments that make you lean in and tense up because you expect things to go badly.
  - The same post uses stratagem code input mid-fight as an example of deliberate friction that other games would smooth away.

---

## 1. Stratagems

**The decision**
- Every big tool comes from orbit. You hold a button, enter a d-pad/arrow sequence of 3 to 8 directions, then throw a beacon ball that marks the target.
  - Eagle Airstrike: up, right, down, right.
  - Orbital Laser: right, down, up, right, down.
  - Resupply: down, down, up, right.
- Each stratagem has a call-in delay, a cooldown, and sometimes a limited number of uses.
- A wrong input or closing the menu makes you re-enter the whole code. ([wiki: Stratagems](https://helldivers.wiki.gg/wiki/Stratagems))
- Stratagem families:
  - **Orbitals:** slower to arrive and bigger, with the cooldown starting on impact.
  - **Eagles:** faster, several uses per sortie, then an automatic rearm. You can force an early rearm with the Eagle Rearm code.
  - **Support weapons, backpacks, sentries, exosuits:** dropped in Hellpods.
  - **Mission stratagems:** Reinforce, Resupply, Hellbomb, SSSD and so on.

**Intent**
- Codes are a deliberate input-under-pressure skill. Arrowhead uses them as the example of refusing the radial-menu convenience other games offer ([GamesRadar on the "guiding stars" post](https://www.gamesradar.com/games/third-person-shooter/helldivers-2-designer-outlines-arrowheads-trainwreck-in-slow-motion-design-philosophy-and-another-essential-guiding-star-the-tingle-in-the-ass)).
- Stratagems are "based on real world examples" (military fire support) ([PS Blog](https://blog.playstation.com/2024/03/12/helldivers-2-how-arrowhead-turned-the-twin-stick-shooter-original-into-a-bombastic-ps5-sequel/)).
- New ones come from play: "We play the game and get bored by the current selection." (same source)
- Primary guns are deliberately underpowered so that you lean on stratagems. Lasota said this is "very much intentional". ([GamesRadar, headline](https://www.gamesradar.com/helldivers-2-dev-on-complaints-that-primary-weapons-are-underpowered-this-is-very-much-intentional-you-need-to-rely-on-your-stratagems))

**Cost to the player**
- You cannot shoot while dialling, so you are exposed.
- Misinputs happen under stress.
- The ball can bounce, stick to an enemy (a Charger carrying your 500kg into your squad), or land under cover so the orbital is blocked.
- Delays mean you must predict where enemies will be in 2 to 10 seconds.
- Operation modifiers turn this friction up:
  - Complex Stratagem Plotting: +50% call-in time.
  - Orbital Fluctuations: +25% cooldown.
  - Ion storms intermittently disable stratagems.
  - Removed modifiers once scrambled codes (Electronic Countermeasures) or took away a slot (AA Defenses).
  - Source: [wiki: Operation Modifiers](https://helldivers.wiki.gg/wiki/Operation_Modifiers).

**Why it works**
- **Typing is a performance.** It is a small rhythm minigame that turns "press button, get airstrike" into a moment of tension and mastery.
- **Codes become muscle memory**, which makes them part of player identity. Players argue against macros because the frantic punching is the fun ([PC Gamer on Stream Deck macros](https://www.pcgamer.com/games/third-person-shooter/helldivers-2-players-become-part-automaton-by-mapping-stratagems-to-a-stream-deck)).
- **The throw is physical and readable.** A glowing beam tells everyone, enemies' victims included, where death will land. That creates anticipation, comedy and team communication.
- **The delay opens a gap between decision and outcome**, and "it could happen" moments fill that gap: the ball rolls downhill, the Charger runs through it, a teammate walks in.
- **Cooldowns pace the mission.** A loadout is about four powerful verbs on separate timers, so the rhythm is "fire everything, survive the gap".

---

## 2. Friendly fire, ragdoll, spectacular failure

**The decision**
- Friendly fire is always on, with no toggle. It covers bullets, explosions, stratagems, Hellpod drops (landing on someone kills them), and extraction shuttle engines.
- Physics ragdoll sends Helldivers flying from explosions.

**Intent**
- **It follows from consistent rules.** If bullets can kill enemies, "your bullets must also be able to kill your friends" ([PS Blog](https://blog.playstation.com/2024/03/12/helldivers-2-how-arrowhead-turned-the-twin-stick-shooter-original-into-a-bombastic-ps5-sequel/)).
- **It creates the right kind of thinking.** Pilestedt says it produces "a very primal creative problem solving way" of thinking, plus "the dark humor of these situations". (same source)
- **It is permanent.** Turning it off would mean turning off bullet damage against enemies as well; Pilestedt called it "the law" ([PC Gamer](https://pcgamer.com/games/third-person-shooter/helldivers-2-ceo-says-theyll-never-turn-off-friendly-fire-we-would-have-to-turn-off-bullet-damage-against-enemies-as-well)).
- **It shows fragility, and it is funny.** ([PC Gamer, headline](https://pcgamer.com/games/third-person-shooter/helldivers-2s-friendly-fire-and-killer-bugs-show-the-fragility-of-humans-and-are-also-just-funny-creative-director-says))
- **Silly physics beats realism.** On physics bugs killing players: "Realism can suck it." ([PC Gamer, headline](https://www.pcgamer.com/games/third-person-shooter/helldivers-2-creative-director-says-its-a-better-sillier-world-when-physics-bugs-can-kill-players-for-jumping-past-the-wrong-lamppost-realism-can-suck-it))
- **No PvP.** Competitive goals in the past raised toxicity. Friendly fire adds light competition, like comparing stat screens, without making players opponents ([CGM interview](https://www.cgmagonline.com/interviews/helldivers-2-johan-pilestedt/)).

**Cost to the player**
- Deaths you did not deserve, lost reinforcement tickets, and lost samples.
- Griefing risk. Arrowhead added a grief-protection rule in Escalation of Freedom: kicked players finish with full rewards ([wiki: Escalation of Freedom](https://helldivers.wiki.gg/wiki/Escalation_of_Freedom)).
- Ragdoll stunlock was a major complaint and was named a top priority in the 60-day plan:
  - Patch 01.001.004 (Aug 2024) cut the explosion radius of Impaler tentacles and light rockets.
  - Later work let you stim while ragdolled, made you count as prone while ragdolled on the ground, and addressed explosions ragdolling you from behind cover.
  - Sources: [U.GG](https://u.gg/hd2/news/helldivers-2-01-001-004-patch-notes), [Videogamer](https://www.videogamer.com/news/helldivers-2-excessive-ragdolling-fix).

**Why it works**
- **Failure is the content.** Accidents are the stories players retell, and team-kills read as slapstick because the world is satirical and the soldiers are explicitly disposable.
- **The fiction makes it acceptable.** You are a replaceable grunt and a new body drops from orbit.
- **It forces spatial discipline** in co-op: keep crossfire clean, call your throws, don't stand in the beam.
- **The lesson from the ragdoll fixes:** keep the comedy of being thrown, but remove chains of being thrown that you cannot escape. Lose control briefly, never for long.

---

## 3. Mission structure

**The decision**
1. **Drop.** The squad chooses a drop point on the map, and Hellpods kill whatever they land on.
2. **Objectives.** 1 to 4 main objectives, plus optional tactical objectives (up to 5 on a map), outposts/nests, and minor points of interest that hold loot ([wiki: Missions](https://helldivers.wiki.gg/wiki/Missions)).
3. **Extraction.** You call a Pelican and must hold within 50m of the beacon for about 2 minutes ([wiki: Extraction](https://helldivers.wiki.gg/wiki/Extraction)).

Timer:
- Standard missions have a 40-minute timer.
- Blitz and kill-count missions are about 10 to 12 minutes.
- Defense-campaign missions are about 12 to 20 minutes.
- Source: [Dot Esports](https://dotesports.com/helldivers-2/news/all-missions-in-helldivers-2) via search summary.
- When the timer hits 0, the Super Destroyer leaves orbit and the shuttle is called automatically. The wiki's Reinforce page says reinforcement is disabled once the timer is exceeded, and some players report that stratagems go too **[stratagem loss unsourced]**. Anyone who does not extract is left behind with their samples ([wiki: Extraction](https://helldivers.wiki.gg/wiki/Extraction)).

Rewards and operations:
- Main objectives pay 500 requisition and 100 XP. Tactical objectives pay 200 requisition and 50 XP. Extraction is not required for objective rewards.
- An operation is 1 to 3 missions depending on difficulty. Failing one mission fails the operation ([wiki: Missions](https://helldivers.wiki.gg/wiki/Missions), [wiki: Difficulty](https://helldivers.wiki.gg/wiki/Difficulty)).

**Intent**
- **Extraction as a final exam.** You must hold a point under rising pressure at the end of a loose, open-map phase. **[unsourced as a stated intent, but structurally obvious]**
- **Watering holes.** Pilestedt describes designing gathering points so a third-person squad that spreads out comes back together: shared resupply, samples dropped on death, reinforcement placement ([PS Blog](https://blog.playstation.com/2024/03/12/helldivers-2-how-arrowhead-turned-the-twin-stick-shooter-original-into-a-bombastic-ps5-sequel/)).
- **Stealth as a real alternative.** At night, muzzle flash gives you away, and stealth gives solo players another path ([CGM](https://www.cgmagonline.com/interviews/helldivers-2-johan-pilestedt/)).

**Stealth vs loud: the actual mechanics** ([wiki: Stealth Mechanics](https://helldivers.wiki.gg/wiki/Stealth_Mechanics))
- Detection has three states:
  - Suspicion: the enemy searches for 15 to 20 seconds.
  - Alert: a visible warning cue appears.
  - Engaged: the enemy fires and calls nearby enemies.
- Sight depends on posture:
  - A Trooper spots a standing diver at about 50m by day and 40m at night.
  - Prone is least visible and sprinting is most visible.
- Sound ranges:
  - Suppressed weapons are heard within 13m.
  - Autocannon impacts reach about 30m.
  - Hellpods have a huge hearing radius.
- Patrols spawn heading toward the players without knowing where they are. Killing one member alerts the whole patrol.
- Only enemies that are engaged can call reinforcements:
  - Bugs: a "breach", with a cue of orange pheromone mist.
  - Bots: a dropship called by flare.
  - Illuminate: a Watcher cue.
- All calls can be interrupted by killing the caller during its animation.
- **The key rule:** fighting is optional at each moment. Getting spotted escalates the fight, and the escalation is telegraphed and can be stopped.

**Cost to the player:** long missions; a whole operation lost on one failure; and extraction can collapse into a last-minute wipe that costs the samples.

**Why it works**
- **A three-act structure every time:** an insertion ritual (Hellpod cinematic), an open-ended middle, and a hold-out finale with a visible countdown.
- **The timer and the extraction hold give a natural climax** without any authored scripting.
- **Stealth-or-loud is a moment-to-moment risk dial** that players control.

---

## 4. Difficulty tiers (1 to 10)

**The decision:** ten levels from Trivial to Super Helldive. Super Helldive was added on 6 Aug 2024 in Escalation of Freedom ([wiki: Escalation of Freedom](https://helldivers.wiki.gg/wiki/Escalation_of_Freedom)). Data from [wiki: Difficulty](https://helldivers.wiki.gg/wiki/Difficulty):

| Lvl | Name | Missions/op | Medals/mission | Req & XP bonus | Samples | Notes |
|---|---|---|---|---|---|---|
| 1 | Trivial | 1 | 1 | 0% | Common | map radius 250m |
| 2 | Easy | 1 | 2 | 0% | Common | 300m |
| 3 | Medium | 2 | 2/4 | +25% | Common | 350m, Chargers appear (Behemoth) |
| 4 | Challenging | 2 | 3/5 | +50% | +Rare | 400m, heavy outposts |
| 5 | Hard | 3 | 4/6/8 | +75% | | 1 operation modifier |
| 6 | Extreme | 3 | 5/7/9 | +100% | +Super | |
| 7 | Suicide Mission | 3 | 6/8/10 | +150% | | |
| 8 | Impossible | 3 | 7/10/12 | +200% | | 2 modifiers, Alpha Commander, Leviathan |
| 9 | Helldive | 3 | 8/11/14 | +250% | | |
| 10 | Super Helldive | 3 | 9/12/15 | +300% | | giant outposts (fortresses/strongholds) |

**What scales**
- More and larger outposts; heavier enemy types unlock tier by tier.
- More main and side objectives.
- Larger maps.
- Operation modifiers at 5 and 8.
- Shorter enemy reinforcement cooldowns: bug breach cooldowns shrink as difficulty rises ([wiki: Bug Breach](https://helldivers.wiki.gg/wiki/Bug_Breach)).
- Sample tiers gated by level: rare from 4, super from 6.

**Intent**
- **It must be hard.** Helldivers 1 went up to difficulty 15 **[the CGM summary says "difficulty 50", which is likely a summarizer error; HD1's cap was 15, unsourced here]**. Pilestedt says the sequel "needs to be difficult", with solo play challenging but not impossible ([CGM](https://www.cgmagonline.com/interviews/helldivers-2-johan-pilestedt/)).

**Cost to the player and the lesson**
- The top end became a min-max race.
- Pilestedt agreed with a player that the game had drifted from "a fun, chaotic, challenging, emergent experience" toward "challenge and competitiveness" ([GamesRadar, headline](https://www.gamesradar.com/games/third-person-shooter/helldivers-2-creative-boss-agrees-the-game-has-gotten-less-about-a-fun-chaotic-challenging-emergent-experience-and-too-much-about-challenge-and-competitiveness), Aug 2024).
- **Why the tier list works:** players choose their own pain, and rewards scale steeply (+300% requisition, super samples only at 6+). Experts self-select up and everyone else still has a home. The important part is that **progression currencies are gated by tier**, which pulls players upward.

---

## 5. Armour penetration, enemy design, and the balance saga

**The system** ([wiki: Armor Penetration](https://helldivers.wiki.gg/wiki/Armor_Penetration))
- Every enemy body part has an Armour Value (AV) from 0 to 10. Every weapon has Armour Penetration (AP) on the same scale.
  - AP greater than AV: 100% damage.
  - AP equal to AV: 65% damage. This was raised from 50% in the 60-day patch because 50% was "overly punishing" ([Shacknews 1.001.100](https://shacknews.com/article/141454/helldivers-2-version-1001100-patch-notes)).
  - AP lower than AV: ricochet and no damage.
- Impact angle lowers effective AP, so a steep hit bounces.
- Explosions lose 1 AP in their outer radius.
- Parts have **durability**, so weapons split into standard vs durable damage. Explosives deal full durable damage.
- Weak points:
  - Soft spots at AV0, such as Charger rear ends.
  - Breakable plates that must be shot off first.
  - Overpenetration through several parts.
- Tiers in practice:
  - **Light AP2:** standard rifles (Liberator).
  - **Medium AP3:** machine gun, grenade launcher.
  - **Heavy AP4:** autocannon, anti-materiel rifle; these now hurt Chargers, Titans and Hulks.
  - **Anti-tank AP5 to 7:** Railgun, Recoilless, Quasar, Spear, 500kg.
  - **AP8 to 10:** Orbital Precision Strike, Hellbomb, Hellpod impact.

**Enemy roles**
- **Chaff** (Scavengers, Troopers, Voteless) die to anything and exist to make crowds and call reinforcements.
- **Mediums** (Warriors, Devastators, Hive Guards) need aim at weak points or medium AP.
- **Heavies** need a dedicated tool or a stratagem:
  - Bugs: Charger, Bile Titan, Impaler.
  - Bots: Hulk, Tank, Factory Strider.
- Each heavy has a readable counter:
  - Charger: rear end, legs, and dodging the charge.
  - Bile Titan: belly, which after the 60-day rework has a separate health pool that kills when destroyed.
  - Hulk: the eye slit or rear vent.
  - Devastators: the head.

**Intent**
- **Loadouts are role choices.** Heavies force loadout diversity and team role-split (anti-tank vs crowd clear). The stated balance maxim: "Powerful weapons can't be too versatile, versatile weapons can't be too powerful." ([PC Gamer, headline](https://www.pcgamer.com/games/third-person-shooter/helldivers-2-dev-lays-out-arrowheads-strategy-for-buffing-and-nerfing-the-games-guns-powerful-weapons-cant-be-too-versatile-versatile-weapons-cant-be-too-powerful))
- **Third person was chosen partly for this.** It allows targeting specific weak points, like a bot's gun arm ([CGM](https://www.cgmagonline.com/interviews/helldivers-2-johan-pilestedt/)).
- **Weapons should be authentic and different.** "Authentic at least, if not realistic", and the differences between weapon systems should be celebrated (Pilestedt, via [PC Gamer](https://pcgamer.com/games/third-person-shooter/helldivers-2-director-explains-how-its-freedom-and-wacky-guns-were-inspired-by-tabletop-let-the-player-do-the-action-and-youll-see-what-happens) search summary).

**Balance timeline**
1. **Railgun, Breaker and Shield Pack nerfs (01.000.100, March 2024).**
   - Designer Alex Kravchenko said these items had too few downsides and overshadowed the alternatives. He called the patch the first of a "never-ending series of balance changes".
   - Lasota argued a "don't nerf, only buff" policy was a bad idea.
   - Players saw nerfs without matching buffs.
   - Sources: [GamesRadar](https://gamesradar.com/as-helldivers-2-gets-the-first-of-a-never-ending-series-of-balance-changes-devs-say-they-know-having-your-favorite-toy-nerfed-absolutely-sucks), [GamesRadar](https://gamesradar.com/helldivers-2-balance-lead-says-the-dont-nerf-only-buff-approach-is-a-horrible-idea-as-the-community-reacts-to-top-weapon-nerfs).
   - Pilestedt said the Railgun was meant as "a sniper rifle on crack that can also kill you" ([GamesRadar](https://www.gamesradar.com/gamer-weary-helldivers-2-boss-says-we-did-fix-the-railgun-and-it-was-always-meant-to-be-like-a-sniper-rifle-on-crack-that-can-also-kill-you)).
2. **"Too many heavies" (March 2024).**
   - Patch 1.000.102 cut Charger and Bile Titan spawn rates at difficulty 7+ and reduced spawn spikes.
   - Community manager Spitz promised to spread heavies out so they don't arrive in spikes ([TechRadar](https://www.techradar.com/gaming/consoles-pc/the-latest-helldivers-2-patch-reduces-the-spawn-rate-of-chargers-and-bile-titans-on-higher-difficulties), [GamesRadar](https://www.gamesradar.com/helldivers-2-devs-know-youre-getting-wrecked-by-chargers-and-hulks-promise-changes-to-spawn-rates-and-health-pools-so-heavy-enemies-are-easier-to-bring-down)).
3. **Pilestedt admits overcorrection (mid 2024).** He agreed balancing had "gone too far", saying "every time someone finds something fun, the fun is removed". He later reflected "the guns weren't doing what it says on the box" ([PC Gamer](https://www.pcgamer.com/games/third-person-shooter/arrowhead-ceo-says-helldivers-2-balancing-patches-have-gone-too-far-recently-it-feels-like-every-time-someone-finds-something-fun-the-fun-is-removed/), [PC Gamer](https://www.pcgamer.com/games/third-person-shooter/the-guns-werent-doing-what-it-says-on-the-box-johan-pilestedt-reflects-on-helldivers-2-balance-changes-that-disrupted-the-positive-vibes)).
4. **Escalation of Freedom (6 Aug 2024) plus a flamethrower nerf.** This led to backlash and a steep player drop.
5. **The 60-day plan (13 Aug 2024).**
   - Game director Mikael Eriksson said "we didn't hit our target" and named "fundamental inconsistencies" in their balance approach.
   - The headline principle: balance should be fun, not balanced for its own sake.
   - Planned items: re-examine balance, rework Chargers, fix fire damage, reduce ragdolling, improve performance, and talk to players more.
   - Sources: [PC Gamer](https://www.pcgamer.com/games/third-person-shooter/helldivers-2-game-director-says-a-chargers-rework-and-an-update-to-fire-damage-are-part-of-a-60-day-update-plan-what-matters-most-now-is-action-not-talk/), [Destructoid](https://www.destructoid.com/helldivers-2-roadmap-for-balance-refocus-fire-damage-changes-charger-rework/).
6. **The big patch, 01.001.100 (17 Sep 2024)** ([Shacknews](https://shacknews.com/article/141454/helldivers-2-version-1001100-patch-notes)). Stated goals were to stop funneling players into a few kits and to make more weapons useful against armour. Changes:
   - Heavies dropped one armour tier: Hulk, Charger, Titan and Impaler from AV5 to AV4. Charger and Titan bellies went from AV4 to AV2.
   - Flamethrower AP rose from 3 to 4.
   - Anti-tank weapons got large damage buffs, in tiers: Recoilless and Spear most reliable, Commando and Patriot weakest.
   - Railgun durable damage went from 60 to 225.
   - Chargers take 300% damage on exposed flesh and charge less often, but their hits do +50% damage.
   - Rocket Devastators and Gunships now carry limited, visible rocket ammo, and their rocket hitboxes are smaller and easier to dodge.
   - Devastators flinch when hit.
   - Headshot bonus fell from +100% to +50% to smooth out damage spikes.
   - Press summary: keep divers alive longer and kill enemies faster ([GamesRadar](https://gamesradar.com/games/third-person-shooter/first-major-patch-of-helldivers-2s-60-day-plan-is-a-huge-list-of-changes-designed-to-do-two-things-keep-divers-alive-for-longer-and-kill-bots-and-bugs-much-quicker)).
   - The creative director agreed that nerfing is an "unimaginative" way to tune a game ([GamesRadar, headline](https://gamesradar.com/games/third-person-shooter/as-the-first-big-helldivers-2-patch-of-arrowheads-60-day-plan-wins-back-divers-the-shooters-creative-director-agrees-that-nerfing-is-an-unimaginative-way-of-tweaking-a-game)).
7. **Later.** Pilestedt stepped down as CEO and agreed that guns were too weak, armour too boring, and planets too repetitive ([GamesRadar, headline](https://gamesradar.com/games/third-person-shooter/as-helldivers-2s-creative-director-steps-down-as-ceo-he-agrees-guns-are-too-weak-armor-is-too-boring-and-planets-are-too-repetitive)).

**The lesson**
- In a PvE power fantasy, the player's feeling of "the gun does what it says on the box" outranks spreadsheet balance.
- Enemy threat is better tuned through **enemy behaviour and readability** than by weakening player tools: limited rocket ammo, flinch, slower Charger turns, telegraphed attacks.
- Fix overused weapons by **raising the alternatives**, not by removing the fun option.
- The underlying failure was that weapons were treated as game objects instead of as fantasies. Pilestedt said past balance problems came from seeing weapons as "game objects" ([PC Gamer](https://pcgamer.com/games/third-person-shooter/defending-a-kinda-wimpy-killzone-crossover-gun-helldivers-2s-johan-pilestedt-says-the-games-past-balance-woes-were-due-to-weapons-being-seen-as-game-objects-and-that-balance-doesnt-matter), headline).

---

## 6. Resources and progression

**Currencies**

| Currency | Cap | Source | Spent on |
|---|---|---|---|
| Requisition Slips | 50,000 | objectives, extraction, POIs (100 each, small chance of 1,000) | stratagems, ship modules (20k to 35k at higher tiers), weapon attachments ([wiki](https://helldivers.wiki.gg/wiki/Requisition_Slips)) |
| Medals | 250 | POIs 1 to 3, missions 1 to 15 by difficulty, Personal Orders 15, Major Orders 35 to 100 | Warbond pages ([wiki](https://helldivers.wiki.gg/wiki/Medals)) |
| Samples (common/rare/super) | 500 / 250 / 100 | found in the world, tier-gated | ship modules: all 30 cost 3,830 common, 2,920 rare, 305 super ([wiki](https://helldivers.wiki.gg/wiki/Samples)) |
| Super Credits | none | POIs (usually 10, rarely 100), free and premium warbond pages, real money | premium warbonds (1,000 SC), legendary (1,500), superstore ([wiki](https://helldivers.wiki.gg/wiki/Super_Credits)) |
| XP and level | **[cap unsourced; raised over time]** | missions | levels unlock stratagem *availability*; requisition then buys them (e.g. Orbital Laser at level 15 for 10,000 req) |

**Samples as risk-reward pickups**
- Samples are shared by the team and only count if someone is carrying them when they board extraction.
- On death you drop them in a marked container with a minimap icon and a beeping cue ([GGRecon](https://www.ggrecon.com/guides/helldivers-2-how-to-drop-samples/)). Pilestedt names dropped samples as one of the deliberate "watering hole" devices ([PS Blog](https://blog.playstation.com/2024/03/12/helldivers-2-how-arrowhead-turned-the-twin-stick-shooter-original-into-a-bombastic-ps5-sequel/)).
- Samples lost in water or holes are gone, which is a frequent complaint ([Steam thread](https://steamcommunity.com/app/553850/discussions/0/6554498588626178256)).
- Super Credits and Medals are credited to everyone **immediately on pickup**, so they are never at risk ([wiki](https://helldivers.wiki.gg/wiki/Super_Credits)).
- Design pattern: **the upgrade currency is at risk, while the cosmetic and premium currency is safe.**

**Warbonds never expire**
- The official FAQ said Warbonds "will never disappear" and are not "pay-to-win" or "FOMO-driven". Gear simply accumulates.
- Super Credits can be earned by playing.
- Pilestedt: "You have to earn the right to monetize."
- Sources: [Yahoo/PC Gamer](https://www.yahoo.com/tech/helldivers-2-warbonds-not-pay-220436504.html), [PC Gamer](https://pcgamer.com/helldivers-2-creative-director-argues-games-should-earn-the-right-to-monetize-says-its-only-pay-to-win-item-is-a-revolver-thatll-get-you-gold-in-a-cool-gun-competition).
- Pilestedt also promised never to put required content behind a paywall ([CGM](https://www.cgmagonline.com/interviews/helldivers-2-johan-pilestedt/)).

**Ship modules** are permanent upgrades bought with samples and requisition: shorter cooldowns, more Eagle uses, faster call-ins. Examples:
- Eagle Airstrike uses go from 2 to 3.
- Orbital call-in time drops by 1 second with Targeting Software.
- Recoilless call-in drops from 7.75s to 4.75s.
- Sources: [wiki: Eagle Airstrike](https://helldivers.wiki.gg/wiki/Eagle_Airstrike), [wiki: GR-8](https://helldivers.wiki.gg/wiki/GR-8_Recoilless_Rifle).

**Pain points**
- **Sample grind:** an endgame with nothing to spend on once modules are maxed.
- **Low currency caps** (250 medals) frustrate stockpilers.
- Arrowhead later added sample sinks: donations to the Democracy Space Station (DSS) for tactical actions, and a Sample Scanner. Devs say any new sample use must be "meaningful" ([FRVR](https://frvr.com/blog/news/helldivers-2-devs-want-samples-to-have-more-uses-but-every-addition-must-be-meaningful/)).

**Why it works**
- Progression is **mostly horizontal.** You unlock more verbs, and ship modules give modest percentage gains.
- A level-1 diver with a good stratagem still contributes.
- Low caps stop hoarding and push spending.
- Non-expiring battle passes remove dread from logging in.

---

## 7. Galactic War

**The decision**
- All players share one persistent map. Each planet's liberation percentage moves with mission completions and decays every hour when enemies push back ([wiki: Liberation](https://helldivers.wiki.gg/wiki/Liberation)).
- Major Orders are community-wide goals that pay 35 to 100 medals. Personal Orders are 24-hour tasks.
- Defense campaigns, liberation campaigns, and DSS votes add more structure.
- In patch 6.3.0, Major Orders evolved into multi-week "Galactic Campaigns" ([GamesRadar](https://www.gamesradar.com/games/third-person-shooter/helldivers-2-overhauls-major-orders-with-galactic-campaigns-adds-a-new-biome-buffs-exo-suits-and-much-more-in-a-massive-patch/)).

**The Game Master ("Joel")**
- A real Arrowhead employee steers the war like a D&D dungeon master: he buffs enemies on planets falling too fast, grants temporary stratagems, and writes setpieces.
- Arrowhead holds only "predictions" of how things will go, and the conclusion comes from the interplay between players and Joel ([PC Gamer](https://pcgamer.com/we-have-an-actual-person-with-the-title-of-game-master-a-single-helldivers-2-dev-named-joel-is-pulling-the-strings-on-its-galactic-war-like-an-all-powerful-dandd-dungeon-master-war-will-become-more-and-more-sophisticated-over-time), [Game Developer](https://www.gamedeveloper.com/production/helldivers-2-has-a-god-and-his-name-is-joel)).
- Examples: raising Automaton stats to slow a fast capture, and giving a faction free mines for 24 hours.
- Joel is now a team ([PC Gamer](https://www.pcgamer.com/games/third-person-shooter/joel-is-now-a-team-of-people-working-together-helldivers-2s-game-master-has-evolved-into-a-hivemind)) that plans about three months ahead ([CGM](https://www.cgmagonline.com/interviews/helldivers-2-johan-pilestedt/)).
- The point is to avoid a live service that is "just a calendar" of holiday events ([PC Gamer](https://pcgamer.com/games/third-person-shooter/helldivers-2-uses-its-game-master-to-stop-its-live-service-side-from-being-just-a-calendar-with-automated-events-tied-to-major-holidays)).

**Stated intent**
- **"Sandcastles."** Pilestedt and Mauricio Redondo (DICE 2025): "we want the community to be able to build their sandcastles", and for Joel "to stomp on them" ([Videogamer](https://www.videogamer.com/news/helldivers-2-devs-want-players-to-build-sandcastles-so-devs-can-stomp-all-over-them)).
- **Meaningful choices.** Players have chosen between anti-tank mines and a children's hospital (they chose the hospital). Arrowhead wants more "chess pieces" like this.
- **Losses are part of the story.** It is "not as fun of a story" if players simply steamroll the Automatons ([GamesRadar](https://gamesradar.com/helldivers-2-dev-offers-rare-insight-into-how-major-orders-and-the-galactic-war-get-written-its-not-as-fun-of-a-story-if-we-just-steamroll-the-automatons-and-win)).
- **Decay never sleeps.** Pilestedt: "It's a push and pull!" ([PC Gamer](https://pcgamer.com/games/third-person-shooter/youre-waking-up-to-bad-galactic-war-news-in-helldivers-2-because-the-bugs-and-bots-dont-sleep-says-developer-arrowheads-ceo-its-a-push-and-pull)).
- **Planets as characters.** The studio wants planets to become "more of a character" ([Game Developer](https://www.gamedeveloper.com/production/helldivers-2-has-a-god-and-his-name-is-joel)).
- **Players are not funneled.** Arrowhead does not force players onto Major Order planets because it is a casual co-op shooter first. 100% participation would mean every Major Order is won ([GamesRadar](https://gamesradar.com/games/third-person-shooter/helldivers-2-has-a-major-order-problem-but-the-solution-isnt-simple-because-having-100-percent-participation-means-the-mos-will-always-be-won-and-that-introduces-other-issues)).

**Cost to the player:** the impact of one mission is invisible as a number, and players sometimes feel the outcomes are rigged ([GamesRadar on non-scripting](https://www.gamesradar.com/games/third-person-shooter/helldivers-2-communitys-favorite-conspiracy-theory-shut-down-by-arrowhead-ceo-who-says-major-orders-are-not-scripted-and-the-devs-are-as-clueless-as-players-our-predictions-are-often-wrong)).

**Why it works**
- Every 20-minute mission becomes a vote in a shared story, so "why am I doing this mission" always has an answer.
- A human GM keeps the story surprising.
- Losses (Malevelon Creek, planets that fell) become community legend, and the in-fiction propaganda makes failure entertaining.
- The planet screen doubles as matchmaking: you see where the action is ([CGM](https://www.cgmagonline.com/interviews/helldivers-2-johan-pilestedt/)).

---

## 8. Reinforcements

**The decision** ([wiki: Reinforce](https://helldivers.wiki.gg/wiki/Reinforce))
- The squad shares a ticket pool of 5 per player: 20 for a full squad, 24 with the booster.
- A living teammate types the Reinforce code and throws the beacon, and the dead player drops in by Hellpod. The Hellpod can kill enemies, or allies.
- When the pool hits 0, one ticket regenerates every 2 minutes, or 1:30 with a booster.
- If the whole squad dies with tickets left, everyone respawns together.
- Reinforcement is disabled after the timer expires and once someone boards the shuttle. Solo players cannot pre-dial a reinforcement.

**Getting gear back**
- Your support weapon and backpack stay on your corpse, and your samples drop there.
- You choose between running back into danger to recover them, or waiting about 8 minutes to call the support weapon again.
- The wiki notes that a reinforced diver landing near the body can rearm and recover samples.

**Intent:** this is a "watering hole" device. Reinforcement placement and gear recovery pull the squad back together ([PS Blog](https://blog.playstation.com/2024/03/12/helldivers-2-how-arrowhead-turned-the-twin-stick-shooter-original-into-a-bombastic-ps5-sequel/)).

**Why it works**
- **Death is cheap, bankruptcy is expensive.** One death is a funny setback; a draining pool is mounting dread.
- **Your corpse is an objective.** It creates spontaneous rescue missions.
- **Respawn needs a teammate's action,** so being alive has a job.
- The Hellpod drop is itself a weapon and a spectacle.

---

## 9. Camera, controls, handling

**The decision**
- Over-the-shoulder third person, with first-person ADS on many weapons **[ADS first-person toggle unsourced]**.
- Physical weapon handling: real recoil, bullet travel and drop, slow reloads, and two-stage reloads on some weapons (the autocannon's stripper clips).
- **Ergonomics** is how fast the gun re-centres after you turn the camera:
  - Defender SMG: 90.
  - Liberator: 65.
  - Variable: 25.
  - One-handed weapons can be fired on the move; two-handed weapons slow you ([wiki: Ergonomics](https://helldivers.wiki.gg/wiki/Ergonomics)).
- Stamina gates sprinting. You can dive to the prone position. Stims heal 125 HP every 0.25s for 4s and give infinite stamina while active. You start with 2 and carry up to 4 ([wiki: Stim](https://helldivers.wiki.gg/wiki/Stim)).
- Some weapons need a second player: team reload for the autocannon and recoilless.

**Intent**
- **Why third person.** Arrowhead "tried this by pulling down the camera" in Helldivers 1, and "the viscerality of the combat" sold it. A top-down view does not allow more immersive experiences.
- **Third person gives each player a personal view.** It means "each player has their own perception of events" ([PS Blog](https://blog.playstation.com/2024/03/12/helldivers-2-how-arrowhead-turned-the-twin-stick-shooter-original-into-a-bombastic-ps5-sequel/)).
- **Emotion over camera angle.** They had felt "pigeonholed into top-down", treated emotion as the goal, and found slapstick and intensity land better at ground level ([CGM](https://www.cgmagonline.com/interviews/helldivers-2-johan-pilestedt/)).
- **Weapon mechanics are the fantasy.** Pilestedt calls the autocannon "the team's best weapon design" because of its charging handle and clip loading ([GamesRadar](https://www.gamesradar.com/helldivers-2-boss-says-the-autocannon-is-the-teams-best-weapon-design-actually)).
- **Two-person mechanics are fine as flavour.** A dev said it is fine if some mechanics exist just for laughs and roleplay ([GamesRadar](https://gamesradar.com/as-helldivers-2-players-debate-the-value-of-2-person-weapons-dev-tells-them-that-its-fine-if-some-mechanics-are-just-there-for-lulz-and-roleplay)).

**Cost to the player:** handling feels sluggish next to Destiny or Call of Duty, heavy weapons slow you down, and you have less control when swarmed.

**Why it works**
- **Clumsiness is fragility.** You are a human with heavy gear, so being outnumbered feels real and kiting is a skill.
- Slow reloads and heavy guns create moments where you need a teammate.
- It supports the "trainwreck in slow motion" pacing: you see the doom coming and cannot quite turn fast enough.

---

## 10. Squad play (1 to 4)

- **Player count scales enemies.** Patrol spawns scale with player count. A bug made scaling exponential, so solo players got about 1/6 of a four-player squad's patrols. It was fixed to linear: 1 player gets 1/4 of the patrols of 4 players. A cap on simultaneous patrols remains (CM SpitzerFX, [Videogamer](https://www.videogamer.com/news/helldivers-2-devs-explain-how-new-patrol-spawn-increase-works/)).
- **Tickets scale per player:** 5 each.
- **Spawn budget follows the players.** Patch 7.1.0, explained in a video by design director Niklas Malmborg: spawning now weighs "the number of enemies around Helldivers and their distance" when spending the enemy budget. Pressure is spread more evenly when squads split up. Far-away enemies over budget can despawn to make room for more relevant encounters ([FandomWire](https://fandomwire.com/helldivers-2-patch-7-1-enemy-weapon-changes-explain/)).
- **Matchmaking and pings.**
  - The SOS beacon puts your mission at the top of quickplay ([CGM](https://www.cgmagonline.com/interviews/helldivers-2-johan-pilestedt/)).
  - Pings mark enemies, items and locations. The Scout armour passive makes pings reveal enemies ([wiki: Stealth Mechanics](https://helldivers.wiki.gg/wiki/Stealth_Mechanics)).
  - Pings are cheap, contextual and voiced by your character **[voice detail unsourced]**.
- **Shared resources reduce selfishness.** Requisition, medals, Super Credits and samples are shared, and supply boxes come four to a pod. Some players still fight over loot despite many UI hints that resources are shared ([PC Gamer](https://www.pcgamer.com/some-helldivers-2-players-are-inexplicably-killing-each-other-for-resources-despite-a-dozen-different-ui-elements-telling-you-theyre-shared)).
- **Intent:** the game is designed to make players "want to play together" ([PS Blog](https://blog.playstation.com/2024/03/12/helldivers-2-how-arrowhead-turned-the-twin-stick-shooter-original-into-a-bombastic-ps5-sequel/)).

---

## 11. Pacing inside a mission (the spawn director)

What is known, separating Arrowhead's statements from community reverse-engineering:

- **Two spawn layers** ([wiki: Spawn Mechanics archive](https://helldivers.wiki.gg/wiki/Spawn_Mechanics/Archive)):
  - **Static spawns** sit at outposts and points of interest.
  - **Dynamic spawns** are patrols, plus reinforcements (breaches and drops) called by enemies that are engaged.
  - The archive puts patrols at 75 to 150m from players, with a 75m "safety bubble". It is marked outdated and unverifiable.
- **Heat, a community theory only.** Patrol rate rises near objectives through "areas of influence" whose heat falls off with distance, about 50% at 100m. It also scales with difficulty, player count and mission progress ([Destructoid](https://www.destructoid.com/helldivers-2-theorists-dig-into-how-patrol-spawns-work/)). Not confirmed by Arrowhead.
- **Breach cooldowns** are internal and shorten at higher difficulty ([wiki: Bug Breach](https://helldivers.wiki.gg/wiki/Bug_Breach)).
- **Some objectives start spawning when you begin them.** Activating Geological Survey or Flag Raising spawns reinforcements ([wiki: Stealth](https://helldivers.wiki.gg/wiki/Stealth_Mechanics)). The 60-day patch also made enemies spawn during "Spread Democracy" ([Shacknews](https://shacknews.com/article/141454/helldivers-2-version-1001100-patch-notes)).
- **Budget-based director (official, patch 7.1).** A finite enemy budget is placed where it can reach players and redistributed toward squad members under less pressure ([FandomWire](https://fandomwire.com/helldivers-2-patch-7-1-enemy-weapon-changes-explain/)).
- **Heavy spikes were the main complaint.** The fix was to spread heavies out in time ([GamesRadar](https://www.gamesradar.com/helldivers-2-devs-know-youre-getting-wrecked-by-chargers-and-hulks-promise-changes-to-spawn-rates-and-health-pools-so-heavy-enemies-are-easier-to-bring-down)).
- **Spawn-rate whiplash.** At one point Arrowhead reverted spawn-rate changes after player outcry ([GamesRadar](https://www.gamesradar.com/games/third-person-shooter/helldivers-2-will-revert-enemy-spawn-rates-after-player-outcry-but-its-been-so-hectic-that-itll-take-some-time-to-fix)).

**Lulls vs spikes.** Lulls come from:
- travelling between objectives;
- stealth;
- successfully interrupting a caller;
- a stratagem wipe.

Spikes come from:
- reinforcement calls that cascade (a breach brings more callers);
- objective triggers;
- extraction (which also draws patrols to the 50m ring);
- heavies arriving.

**Why the "oh no" moments happen**
1. **Telegraphs.** The orange pheromone mist, the red flare, the dropship engines, the ground rumble before an Impaler or Charger.
2. **Interruptible escalation.** You can see the spike coming and might stop it, so failing to stop it feels like your own fault, and funny.
3. **Near-death, not instant death.** You get ragdolled and knocked down, which gives you the "oh shit" beat (Lasota).
4. **Resources run out together.** Ammo, stims, stratagem cooldowns and the ticket pool tend to bottom out around the same time.
5. **A deadline.** The extraction hold with a timer.

---

## 12. Pain points and how Arrowhead responded

| Pain point | Response |
|---|---|
| Meta weapons nerfed, "fun removed" (Mar–Aug 2024) | 60-day plan, buffs rather than nerfs, "fun over balance for its own sake" (Eriksson); AP partial damage raised from 50% to 65% |
| Too many heavies, spawn spikes | Cut Charger and Titan spawns at difficulty 7+ (1.000.102); spread heavies out; heavies dropped to AV4 and anti-tank buffed (1.001.100) |
| Ragdoll stunlock, rockets through cover | Impaler and rocket explosion radius cut; stim while ragdolled; Rocket Devastator and Gunship rockets limited, visible, and smaller hitbox |
| Enemies shooting through walls or from spawn | Enemies stopped from spawning on the extraction in Evacuate HVA or shooting generators from spawn ([Shacknews](https://shacknews.com/article/141454/helldivers-2-version-1001100-patch-notes)) |
| Solo patrols wrongly scaled | Patrol scaling changed from exponential to linear |
| Squad splits leave one player swamped | Budget and distance-aware spawn director (7.1) |
| Sample grind, nothing to spend on | DSS donations, Sample Scanner, promise of "meaningful" new uses |
| Repetitive planets and objectives | Pilestedt agreed planets were too repetitive; new biomes, Galactic Campaigns, new mission types (e.g. a "Helm's Deep" hold-out) ([PC Gamer](https://www.pcgamer.com/games/third-person-shooter/helldivers-2s-new-mission-type-is-the-glorious-helms-deep-holdout-defense-that-ive-dreamed-of-for-months)) |
| Griefers kicking hosts | Kicked players finish with full rewards |
| Tech debt vs new features | Pilestedt admitted engineers must choose between long-standing issues and new features; the engine was "underinvested" ([GamesRadar](https://www.gamesradar.com/games/third-person-shooter/helldivers-2-devs-underinvested-in-the-shooters-engine-arrowhead-ceo-admits-who-pledges-things-can-will-get-better-despite-recent-improvements/)) |
| Communication breakdown | Discord Q&A where Pilestedt said "the criticism is valid" ([GamesRadar](https://www.gamesradar.com/games/third-person-shooter/helldivers-2-creative-director-holds-surprise-discord-qanda-says-the-criticism-is-valid-and-the-worst-thing-would-have-been-if-we-fked-up-and-no-one-cared)); the 60-day plan promised "action, not talk" |

---

## 13. Quotes on fun, chaos, the fantasy, and failure (all under 15 words)

- "The most important thing when we make games is believability." (Pilestedt, PS Blog)
- "Feeling human is a key part to the Helldivers experience." (Pilestedt, PS Blog)
- "Realism can suck it." (creative director, PC Gamer headline)
- "Trainwreck in slow-motion" and "the tingle in the ass." (Arrowhead designer, Reddit, via GamesRadar)
- "We want the community to be able to build their sandcastles." (Pilestedt, DICE 2025)
- "Every time someone finds something fun, the fun is removed." (Pilestedt, PC Gamer)
- "You have to earn the right to monetize." (Pilestedt)
- "Let the player do the action, and you'll see what happens." (PC Gamer headline)

**Satire.** The original Helldivers pitch: a co-op shooter putting players in the shoes of "'evil side' grunts of pop culture", i.e. Star Wars stormtroopers. Pilestedt confirms the players are the baddies ([PC Gamer](https://pcgamer.com/games/third-person-shooter/helldivers-2-pitch-evil), [GamesRadar](https://gamesradar.com/games/third-person-shooter/helldivers-2-director-confirms-we-are-the-baddies-as-he-says-the-games-original-pitch-was-based-around-a-classic-star-wars-moment)). The "Managed Democracy" propaganda tone turns death and failure into jokes the game itself is in on, such as the cheery death messages and Super Earth blaming "dissidents" for map bugs ([PC Gamer](https://pcgamer.com/games/third-person-shooter/super-earth-finally-admits-flying-bugs-exist-in-helldivers-2-then-blames-galactic-war-map-hiccups-on-dissidents-that-have-been-identified-arrested-tried-and-executed)).

---

## Helldivers 1 to Helldivers 2: what changed

- **Camera.** Top-down twin-stick became third person, after an internal test pulling the HD1 camera down. Reasons: visceral feel, immersion, weak-point targeting, and slapstick at ground level ([PS Blog](https://blog.playstation.com/2024/03/12/helldivers-2-how-arrowhead-turned-the-twin-stick-shooter-original-into-a-bombastic-ps5-sequel/), [CGM](https://www.cgmagonline.com/interviews/helldivers-2-johan-pilestedt/)).
- **Kept:** stratagem codes, always-on friendly fire, a military-sim influence, and the shared Galactic War, "taken to a new level" with a human Game Master.
- **Co-op cohesion.** A shared top-down screen kept the squad together automatically. Third person splits players apart, so HD2 adds watering holes: shared resupply, dropped samples, and reinforcement placement.
- **Production lesson.** HD2 took about 7 years 11 months instead of the 3 planned, because Arrowhead skipped pre-production with a big team. Their next game starts small ([PC Gamer](https://www.pcgamer.com/games/third-person-shooter/johan-pilestedt-warns-that-helldivers-2-took-4-more-years-than-planned-because-arrowhead-skipped-pre-production-and-dove-right-in-always-do-your-homework-before-you-start-spending-millions-and-millions-and-millions-of-dollars-in-making-a-game), [GamesRadar](https://www.gamesradar.com/games/third-person-shooter/helldivers-2-studio-ceo-says-arrowheads-eventual-next-game-will-start-pre-production-with-a-smaller-team-hd2-started-with-a-big-team-and-that-was-baaaaad)).
- **No PvP.** Competitive modes had raised toxicity in their community ([CGM](https://www.cgmagonline.com/interviews/helldivers-2-johan-pilestedt/)).

---

## Numbers (for a systems designer)

Wiki values are patch-sensitive (mostly 2025–2026 builds).

**Mission timing**

| Item | Value |
|---|---|
| Standard mission timer | 40 min |
| Blitz / kill-count missions | about 10 to 12 min |
| Defense-campaign missions | about 12 to 20 min |
| Typical real mission length | **[unsourced]** about 15 to 30 min on standard missions; most squads extract with time left |
| Operation length | 1 to 3 missions (1 at diff 1–2, 2 at 3–4, 3 at 5+) |
| Map radius | 250m (diff 1) to 400m (diff 4) and up |

**Extraction**

| Item | Value |
|---|---|
| Pelican deployment | 2 min (3 min with the call-in modifier; -30% with the extraction booster) |
| Hold radius | 50m; 20s grace to return to 51m |
| Departure countdown | 20s after landing once someone boards or the timer hits 0 |

**Reinforcement**

| Item | Value |
|---|---|
| Tickets | 5 per player (20 for a squad of 4), +1 per player with booster |
| Regeneration at 0 tickets | 1 ticket per 2:00 (1:30 with booster) |

**Stratagems (base values; upgraded values in brackets)**

| Stratagem | Call-in | Cooldown | Uses / notes |
|---|---|---|---|
| Orbital Precision Strike | 4.45s (3.45) | 80s (68.4) | unlimited; free at level 1 |
| Eagle Airstrike | 4.1s | 15s between uses (7) | 2 uses (3); rearm 150s (108) |
| Orbital Laser | 2s (1) | 300s (256.5) | 3 uses per mission; 25s duration; level 15, 10k req |
| Orbital Railcannon | **[call-in not found]** | 180s | |
| Resupply | 8s | 180s, shared across the squad | 4 boxes |
| Support weapons (e.g. Recoilless) | 7.75s (4.75) | 480s (about 410) | Recoilless: 1 loaded + 5 spare shells |
| Backpacks | | 480s | |
| Sentries | | about 90s | limited ammo |
| Exosuit | | 420s | **[uses per mission unsourced]** |
| Hellbomb | | 30s | objective stratagem |

Operation modifiers: +50% call-in, +25% cooldown; historically -1 stratagem slot and scrambled codes.

**Player sustain**

| Item | Value |
|---|---|
| Stims | 125 HP per 0.25s for 4s (≈2,000 HP of healing **[derived]**); start with 2, carry 4 (6 with Med-Kit) |
| Loadout | 1 primary, 1 secondary, grenades, 4 stratagem slots, 1 armour passive, 1 squad booster **[structure unsourced but standard]** |

**Damage model**

| Item | Value |
|---|---|
| AP vs AV | above: 100% damage; equal: 65% (was 50%); below: 0 (ricochet) |
| Headshot bonus | +50% (was +100%) |
| Heavies | AV4 after Sep 2024 (were AV5); Charger and Titan belly AV2 |

**Stealth**

| Item | Value |
|---|---|
| Trooper sight | about 50m day / 40m night, standing |
| Suppressed weapon heard at | 13m |
| Suspicion search | 15 to 20s |
| Patrol spawn distance | about 75 to 150m (archived, unverified) |
| Patrol scaling | linear with players (solo = 25% of a squad of 4); a simultaneous-patrol cap exists |

**Currency caps**

| Currency | Cap |
|---|---|
| Requisition | 50,000 |
| Medals | 250 |
| Common / rare / super samples | 500 / 250 / 100 |
| Super Credits | no cap |

**Sample yields per mission (approx.)**

| Difficulty | Common | Rare | Super |
|---|---|---|---|
| Trivial | 12–15 | — | — |
| Challenging | 21–25 | 12–13 | — |
| Extreme | 30–35 | 20–25 | 2–3 |
| Helldive | about 40 | 35–40 | about 6 |

**Rewards**

| Item | Value |
|---|---|
| Main objective | 500 req + 100 XP |
| Tactical objective | 200 req + 50 XP |
| Requisition/XP bonus by difficulty | +0% (diff 1–2) up to +300% (diff 10) |
| Medals per mission | 1 (Trivial) to 15 (Super Helldive, 3rd mission) |
| Personal Order | 15 medals |
| Major Order | 35 to 100 medals |
| Full ship-module tree | 3,830 common / 2,920 rare / 305 super samples, plus requisition |
| Premium warbond | 1,000 SC, never expires; contains 300 SC, so partly self-funding |

---

### Gaps

- I could not retrieve full-text PC Gamer or GamesRadar articles, which were truncated. Several quotes come from headlines or search summaries. Verify exact wording before publishing externally.
- I found no GDC talk transcript or Helldivers 1 postmortem.
- Nothing from Peter Lindström ("Twinbeard") turned up.
- Official numbers for liberation decay and the Galactic War formula are not public.
