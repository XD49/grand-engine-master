# SYS-DIFF-1: where the game differs from what the director decided

Paper only. No number was changed. The game is read at `3c907c0f7`. File paths start at `GrandEngine/Assets/_Survival/`.

![The list](sys-diff-1.png)

## Weak points first

1. **It covers only decisions with a number.** It comes from my number index. A decision about a look, a sound or a rule without a number is not here.
2. **My index was wrong on one line, and I mended it.** It said that the small machine's bite must be one number in raid and patrol. He decided one health and one bite *time*. Those are the same in the game today. The bite's *hurt* is 14 in a raid and 8 on patrol, and no decision says that they must match.
3. **The fog try is built.** I had reported it as not in the code. It is not in the game, but it is on a branch.
4. **"Not found" rests on a word search.** Coal, the falling stone, the suit and the small wreck have no line to show.
5. **The sizes are guesses.** I read the code and built nothing.
6. **Some words are the card's or the Lead's note, not his own.** Each row says whose they are.
7. **Nothing was run in Unity.**

## The count

20 decisions are not in the game as he decided them. They hold all 31 rows that the index marks as decided and not in the crash world.

| Group | Decisions | A number | A few lines | A system |
|---|---|---|---|---|
| A plain mend after the first play | 4 | 0 | 4 | 0 |
| Needs the combined world's next stage | 4 | 0 | 2 | 2 |
| Not ordered yet | 12 | 0 | 0 | 12 |

"A system" in the second group is already built in a playground. The work is to join it.

## 1. A plain mend after the first play (4)

These parts of the game exist today, and they follow an older rule.

| Decision | In words | What the game does today | Where | Size of the mend | Note |
|---|---|---|---|---|---|
| **Wind on high ground** | 24 Dec: "as today to 20 m, +0.05 m/s for each metre to 50 m, then flat"<br>The card. He said yes. `DECISIONS` | The older rule. 3.3% more wind each 10 m, up to double | `One/Settings/OneSnowSettings.asset:101`<br>`One/Settings/OneSnowSettings.asset:102`<br>`Snow/Felt.cs:25` | a few lines | Do it together with the next row. Alone, it only makes high ground colder |
| **Made clothes keep out light wind** | 24 Dec: "Yes to both."<br>He, on a card: made clothes stop wind up to 2 m/s. `DECISIONS` | Clothes only add degrees. They stop no wind | `Snow/SnowRig.cs:303` | a few lines | Same change as the row above |
| **A log burns 7 minutes** | 24 Dec: "a log burning 7 minutes so he feeds the fire once a night: YES"<br>The Lead's note of his yes. `fire-easy-juggling-hard` | About 57 minutes. Wood lasts 3 times as long as in the fire rule | `Camp/CampSettings.cs:22`<br>`Camp/CampRig.cs:41` | a few lines | Set it for logs alone. The one number that exists shortens all wood, and then a thin piece lasts only about 13 seconds (SYS-FINDS-2) |
| **No healing for 5 s after a hurt** | 23 Dec: "after any hurt, fire and food healing wait 5 s (injector does not)"<br>The Lead's note of his yes. `food-and-healing-system` | Health comes back at once while he is warm. Only the food playground waits | `Fire/Cold.cs:85`<br>`Food/FoodRules.cs:137` | a few lines |  |

**Two warnings, not judgements:**

- **The wind and the clothes belong in one change.** SYS-WRECK-3 counted that a wind of 1.4 m/s kills him in made clothes today. On a day with 1.2 m/s, the new curve passes that at about 22 m up. Today's rule passes it at about 50 m.
- **The 7 minutes are for logs alone.** If all wood burns faster, ten thin pieces are gone in about two minutes. The first night needs a new check after the change, wherever it burns logs.

## 2. Needs the combined world's next stage (4)

These are built, but outside the crash world.

| Decision | In words | What the game does today | Where | Size of the mend | Note |
|---|---|---|---|---|---|
| **Fog while he is watched, about 60 m** | 25 Dec: "reduce the visibility only when we are being watched"<br>He, as a question. Then "Agree to all.". `raid-fog-brute-drops` | Nothing closes in, and the waves start 40 to 55 m out | `Swarm/SwarmSleeper.cs:32` | a few lines | Already built on the branch `survival/raidlight-1`, switched off, with the waves at 70 to 90 m. It has to be joined |
| **The injector heals 50 in 2.5 s, one each 15 s** | 23 Dec: "carry 2 injectors, 15 s apart (50 health in 2.5 s)"<br>The Lead's note of his yes. `food-and-healing-system` | He finds injectors in the crash world and cannot use them. The healing is in the food playground only | `CrashWatch/CrashWatchSearch.cs:156`<br>`Food/FoodSettings.cs:37` | a system | The system is built. It has to be joined |
| **Over 500 he is slow, 600 is the top, climbing costs double** | 23 Dec: "over 500 = slow walk, no run / jump / dodge, no stamina regain; hard top 600; climbing still allowed over 500 at double stamina cost"<br>The Lead's note of his yes. `inventory-direction-12-16` | The sign "too heavy" comes on at 500, and nothing else happens. The rule is in the pack playground only | `Hud/World/WorldHud.cs:195`<br>`CrashWatch/CrashWatchSearch.cs:62`<br>`Playground/Pack/PackLoad.cs:42` | a few lines | The rule is built. It has to be joined |
| **Weight on ice adds up over 8 m** | 24 Dec: "Weight on ice adds up over 8 m"<br>The card. He said yes. `DECISIONS` | No ice rule in the crash world. The ice playground has the 8 m | `Loop/IcePlay/IceSettings.cs:12` | a system | The system is built. It has to be joined |

## 3. Not ordered yet (12)

I found no order that is still open for these. The lean-to is the one doubtful row.

| Decision | In words | What the game does today | Where | Size of the mend | Note |
|---|---|---|---|---|---|
| **A big one after every 5 small ones** | 25 Dec: "One off that come in every 5 small swarm"<br>He. `raid-fog-brute-drops` | The waves hold small machines and one charger. No big one, and nothing falls from a machine | `Swarm/RaidClock.cs:13`<br>`Swarm/RaidClock.cs:14` | a system | One after every 5 is his. He approved the idea on card sys-brute-1. Its health, speed and bite are stand-ins, as the card says |
| **Flashbangs: 4 from a core, 2 carried, a 2 s stun** | 20 Dec: "so for 2 seconds everyone stuns and we can run away"<br>He. The 2 carried came on 23 Dec. `flashbang-escape-idea` | Only a weight for it in the pack's list. The core's last blast can already blind the Watcher | `Inventory/Resources/CarrySettings.asset:96`<br>`WatchGaze/GazeRig.cs:82` | a system | It is made at the bench, so it waits for crafting |
| **The lean-to costs 24 sticks** | 24 Dec: "The lean-to is made from 24 sticks, not long poles"<br>The card. He said yes. `DECISIONS` | No lean-to in the crash world. The old fire scene builds it from posts, a ridge and poles | `FireScene/Structures/LeanTo.cs:50` | a system | A new piece for the building tool. The Lead's note of 24 Dec gave Coder 5 this cost, but it is not in the game |
| **Oil on him wears off after 90 s** | 24 Dec: "Oil on him wears off after 90 s"<br>The card. He said yes. `DECISIONS` | Only the sign's name exists. Nothing puts oil on him | `Hud/Top/HudTopLook.cs:10` | a system |  |
| **The oil can holds 10 litres** | 23 Dec: "oil can 10 l"<br>The Lead's note of his yes. `realistic-world-free-player` | No oil can in the crash world. The old fire scene has one of 3 litres | `FireScene/Settings/FireSceneSettings.asset:108` | a system | In the old scene it is a number |
| **A crate of coal lasts three nights** | 24 Dec: "yes yes yes to both"<br>He, on the coal card. `DECISIONS` | No coal in the game that he can find or burn | Nothing found by word search | a system |  |
| **A big falling stone takes 60 health** | 23 Dec: "big stone 60/100"<br>The Lead's note of his yes. `realistic-world-free-player` | No stone falls on him | Nothing found by word search | a system |  |
| **The flight suit keeps out wind up to 4 m/s** | 24 Dec: "the flight suit up to 4"<br>The card. He said yes. `DECISIONS` | No suit in the game | Nothing found by word search | a system | Gear, so it waits for crafting |
| **Ten pieces of wood at the small wreck** | 24 Dec: "Yes to both lead pick"<br>He. `DECISIONS` | No small wreck in the crash world. Art has made one | Nothing found by word search | a system | A place, not only a number |
| **Machine health grows 1.3 times a tier** | 19 Dec: "Yes, let's try this number first."<br>He. `balance-tiers-coop-decisions` | No tiers. Every small machine in the crash world has 20 | `CrashWatch/CrashWatchSettings.cs:137`<br>`Swarm/FirstRaid.cs:20` | a system | Tier 2 and up |
| **Guns step up 1.7 times in tiers 2, 4 and 6** | 19 Dec: "gun step x1.7 damage in tiers 2, 4, 6"<br>The Lead's note of his yes. `balance-tiers-coop-decisions` | One rifle, 10 damage a shot | `Loop/GunPlay/LoopGun.cs:59` | a system | Tier 2 and up |
| **Exploring starts at raid level 1** | 25 Dec: "starts from level 1 and climbs the normal curve"<br>The Lead's note of his words. `raid-never-ends-escape-gym` | No raid levels. Attention counts only after he is found, and it starts at 60 | `WatchGaze/GazeRig.cs:203`<br>`WatchGaze/WatchGazeSettings.cs:26` | a system | Its other numbers are still stand-ins |

## The other 24 numbers that differ between two places

The index has 28. Four are in the tables above: the wind, the log, the big one and the oil can. In the other 24 the game does not break a decision of his.

| Number | Why it is not above |
|---|---|
| Thaw of the first sleeper | 120 s in the crash world, 180 s in an older scene. He has not fixed it |
| Rifle magazines | The game follows him. Only the sheet is behind |
| Magazines at the sleeper | He asked for the box, not for its number |
| Small machine: bite | See weak point 2 |
| Small machine: health | 20 in the game. No decision names a number for tier 1 |
| Machine bite each tier | Not his. The Lead's stand-in |
| Number of tiers | Only the sheet has 8 |
| Set free from the light | The game follows him: 30 and 60 s. Only the raid level table differs |
| Attention when found | 60 in the game. Not his number |
| Waves of a raid | No decision fixes them |
| Price of the bench | He is already asked |
| How far the bench reaches | Not his number |
| Making a thing takes | Not his number |
| Cloth at the crash | Two plans differ |
| A chute crate holds | Two pages differ |
| The dead soldier's camp holds | Two pages differ |
| Cold tin | A page and the food playground differ |
| Cold ration bar | The same |
| Hot ration bar | The same |
| Cold officer's ration | The same |
| Healing from cold food | The same |
| Pond ice at the shore | Two scenes differ |
| Matches in one place | The game has 50. The other number is a spare one |
| Sticks in one place | The game follows him: 50. The other number is a spare one |

## How this was checked

`python -B build.py` stops if a named line does not hold the named text at `3c907c0f7`, if a quoted line is not in its source, or if a decided row of the index is missing here or comes twice. It does not check that my description of the code is right.
