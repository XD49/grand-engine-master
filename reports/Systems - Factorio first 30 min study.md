# Systems: how Factorio teaches the first 10–30 minutes (task #30)

Systems Designer, 2026-12-01. Card `sys-factorio-study`. Pictures: `ArtSource/Board/Loop/factorio_*.png`.
**The director asked:** "Learn in depth how Factorio did it for the factory part before planning ours. Present your learning on the first 10–30 minutes of Factorio first."

**How reliable this is:**
- **Strongest:** Wube's own sources: Friday Facts (FFF), the wiki changelogs, and the 2.0 game data files (`tips-and-tricks.lua`, `technology.lua`, `freeplay.lua`).
- **Weakest:** times for a new player. No source exists for them; mine are marked *estimate*.

## 1. Factorio has three teaching paths, and Wube changed its mind once
| Version | What a new player gets | What Wube learned |
|---|---|---|
| Before 0.17 | "First Steps", 3 scripted levels | Too much hand work: **30–45 min before any automation** (FFF #241). It looked like "a Minecraft clone". |
| 0.17 (2019) | "Introduction": a robot builds a mine for you; an objective window guides you | Help only when needed. Teach the game, not the scenario (FFF #284). |
| 0.18.20 (2020) | **Back to First Steps, reworked**, now 5 levels | Giving automation for free skipped the climb from hand to machine. The new player experience was "built on a wrong fundament" (FFF #327). |
| 1.1 | Tips and Tricks rebuilt: live mini-simulations, search, pop-ups | Tips only for what players really get wrong; item facts go in tooltips (FFF #361). |
| 2.0 | **Research unlocked by doing** (trigger techs), and Factoriopedia | Craft 50 iron plates and you unlock steam power. Alt+click anything to see what makes and uses it. |

**The main lesson:** Wube tried skipping the hand work, and it failed. The player has to feel the hand work first, so each machine feels like relief. But the hand part has to be short.

## 2. The order of things (freeplay, the usual opening)
| Step | Mechanic learned | The pain it removes | Time for a new player (*estimate*) |
|---|---|---|---|
| 1 | Walk, mine by hand, pick up, loot the crash wreckage | — | 0–1 min |
| 2 | Hand-craft; place the **burner drill** (given) | mining by hand | 1–3 min |
| 3 | Drill straight into a **stone furnace**: the first automation, with no belt | hand smelting | 2–5 min |
| 4 | **Fuel:** coal drills facing each other feed each other | refuelling by hand | 3–8 min |
| 5 | More drills; chests; **belts and burner inserters** | carrying | 5–15 min |
| 6 | **Power:** pump, boiler, steam engine, poles (unlocked by crafting 50 plates in 2.0) | burner fuel chores | 10–25 min |
| 7 | **Lab + research** (unlocked by crafting 10 copper plates and then a lab) | — | 15–30 min |
| 8 | **Assemblers:** red science made by machine | hand crafting | 20–40 min |

**Every step is the same beat:** you do it by hand, it hurts a bit, then a machine takes it over. The game introduces one machine at a time, and each one replaces a pain you have just felt.

**The start is rigged.** You get 1 drill and 1 furnace, a pistol, and 8 plates hidden in the wreckage. The first five actions are given; nothing is explained in words.

## 3. How it teaches (the tools)
1. **Objectives you can follow without reading the story** (tutorial). Skip every speech bubble, and the objective window alone still gets you through (FFF #342).
2. **Recipes locked per level** (tutorial): you can only build what the lesson needs.
3. **A rigged kit:** the first drill and furnace are handed to you.
4. **Hints triggered by what you do:**
   - the belt-lanes tip after 30 belts;
   - the inserter tip after 50 buildings;
   - the burner-refuel tip after 3 burner inserters;
   - the low-power tip after low power happens 3 times.
5. **Hints skip themselves if you've already shown the skill** (turn on alt-mode yourself, and its tip never comes).
6. **Hints in a chain:** the refuel tip waits until the inserter tip has been read.
7. **Live mini-simulations** in the tips, not screenshots.
8. **Research unlocked by doing** (2.0): crafting things opens the next techs.
9. **One-click encyclopedia:** Alt+click shows what makes an item and what it's used for.
10. **Help is withheld until you hit the problem:** the low-power, fight and belt-lane tips come only after the problem appears.

## 4. What it never explains (and why)
- **Never explained:** ratios, the main bus, pollution, enemy growth, defence planning.
- **Taught only after you hit it:** belt lanes, burner-inserter fuel, inserter reach, chest limits.
- **Wube's rule:** players get no help until they need it (FFF #284). Discovery is the fun. Getting stuck on a missed basic step is the one thing it must prevent (FFF #261).
- **Fights come late:** enemies attack only when your pollution reaches their nests. The shooting tip's fallback timer is 135 min, which suggests Wube expects many players to see no attack for about 2 hours (an inference).

## 5. What this means for us (to plan the tutorial series next)
1. **Keep the hand work, but short:** about 1–2 min, then a machine takes over. Our log had 13.5 min of hand burns before stage 1 cleared, which is Factorio's old 30–45-min mistake in small.
2. **A rigged start beats a text box:** a coal + ore pile at the engine is our crash-site wreckage.
3. **One new machine per pain**, in the order the player feels the pain: hand mining → drill, carrying → belt, hand feeding → inserter, hand crafting → assembler.
4. **Teach by doing, not reading:**
   - objectives first;
   - hints only when a mistake shows up (for example, the second coal-only burn → "Add ore");
   - hints that skip themselves if you already do it right.
5. **Research by doing** fits us well: "ship 3 times" or "build 2 drills" unlocks the next tech, so research becomes a goal list during the first 10 minutes.
6. **Our fight comes far earlier than Factorio's** (minutes, not hours), so our tutorial has to teach the fight inside the first 10–15 min. Factorio is no guide here; Helldivers is.
7. **The engine burn is our extra skill.** Factorio has nothing like rev and shift. It needs its own safe first lesson (the 60-s safe burn in First 10 minutes v1).

**Next (after the director has seen this):** our mechanic list as a tutorial series, in Factorio's order, folding in First 10 minutes v1.

## Sources
- FFF #241, #261, #284, #327, #342, #361, #376, #397: factorio.com/blog/post/fff-NNN
- Wiki: Tutorial, Tutorial:Quick start guide, Enemies, Version history 0.17 / 0.18 / 1.0 / 1.1.
- wube/factorio-data on GitHub: `base/prototypes/tips-and-tricks.lua`, `technology.lua`.
- `freeplay.lua`: from a third-party copy of the 2.0 script.
