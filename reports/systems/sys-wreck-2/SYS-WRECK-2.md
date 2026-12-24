# SYS-WRECK-2: the wreck half way to the Watcher (proposal, version 2)

**The director has not said yes to any of this.** Nothing is built.
Version 2 follows the Level Designer's correction (`53e16f2a2`): he must get to 300 m from the Watcher, not 820 m.
Picture: `SYS-WRECK-2_sheet.png`. Sums: `sums.py`. Land, stops and cold on the way: `stops.py`.

**Short version:** a small wreck about 20 minutes from the crash, a torn wing before it, and a cold camp after it. **The cold stops him before the Watcher in the clothes he has.** So the wreck gives him a warmer suit. That is the reason to climb.

## 1. Gaps and cons first

- **In made clothes (+6) he dies of cold on the last walk, on all three seeds.** 300 m from the Watcher lies 111 to 213 m above the crash. There it feels like -5 to -11 by day, without wind. He dies 5 to 12 minutes after leaving the wreck.
- **It is a three-day trip, not two.** There and back takes 56 to 63 minutes. From the wreck to the Watcher and then straight home is 37 to 42 minutes, and a day has 20. So he sleeps in the wreck twice.
- **The days have no slack.** Crash to wreck takes 19 to 21 minutes. The wreck to the Watcher and back takes 18 to 21. Load, deep snow and wind are not in these times. Any of them puts him in the dark.
- **On seeds 1 and 2 he may still not see the body.** The Level Designer's log saw it from 300 m on seed 3 only. Then he walks three days for the eye he already sees at home.
- **Seed 2 does not work.** Its way climbs a steep side to 213 m. Even the suit does not save him there. The Level Designer must find a lower way, or that seed needs another rule.
- **One small stop is not enough.** The wreck cuts the empty walk into two halves of 7 to 11 minutes. Each half needs its own stop.
- **He cannot know what is in the wreck before he goes.** Something must call him. I propose a blinking lamp.

## 2. The walk in minutes

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Crash to the last gate | 10 | 13 | 9 |
| Gate to the torn wing | 4.6 | 3.7 | 4.9 |
| Wing to the **wreck** | 6.5 | 3.2 | 4.9 |
| Wreck to the cold camp | 5.2 | 5.1 | 3.6 |
| Cold camp to 300 m from the Watcher | 5.2 | 4.8 | 5.5 |
| **Crash to wreck** | **21** | **20** | **19** |
| **Wreck to 300 m and back** | **21** | **20** | **18** |
| Wreck past the last gate | 11 | 7 | 10 |

- **The place is set by the light.** Both the day before and the day after must fit into 20 minutes. Only a wreck about 20 minutes from the crash does that. It is 7 to 11 minutes past the gate, close to the 8 to 10 of the Level Designer and the Lead. On seed 2 it must stand at 7, or the first day gets longer than 20 minutes.
- **No leg after the gate is longer than 6.5 minutes.** Without the two small stops the longest is 11.
- **Before the gate** seed 2 has its own 13 minutes. That is not solved here.

**The three days**

1. **Day one:** leave at first light, reach the wreck at dusk. Light the fire. Night one.
2. **Day two:** put on the suit, go to the Watcher, come back at dusk. Night two.
3. **Day three:** home, with what he can carry.

## 3. What stops him is the cold

By day, calm, starting warm from the wreck:

| What he wears | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Dead man's coat, +3 | Dead after 7 min | After 4 min | After 6 min |
| **Made clothes, +6** | **Dead after 12 min** | **After 5 min** | **After 10 min** |
| Made clothes, and a 1.5 minute fire at the cold camp both ways | Dead after 15 min | After 9 min | After 12 min |
| The same, and a hot officer's ration | Back, 8 health left | Dead | Back, 18 health left |
| **Flight suit, +9** | **Back, warm** | Dead after 8 min | **Back, warm** |

- **This fits a decided rule:** cold by height is the gate. The wreck holds its key.
- **In the coat alone he does not even reach the wreck.** He dies on day one after 14 minutes. So made clothes come first.

## 4. What the wreck gives him

An older rebel plane that tried the same mission. The machines shot it down too. Nobody lives.

| What | Why there | In the game? |
|---|---|---|
| **The pilot's fur-lined flight suit, +9** | **The reason to climb.** Worn at once, instead of his clothes. It opens the last walk. The ladder is easy to read: +3, +6, +9 | No. A third step beside +3 and +6, and a look for the body |
| **One officer's ration** | Heat for a long trip, as my food page says | No. Food is not built |
| **2 powder** | Two magazines at the bench | No |
| **40 metal,** like every wreck | He can take about 15. The rest is a reason to come back | Yes |
| **2 pieces of wood, no more** | One third of a night | Yes |
| **Half a roof** | The blanket from the crash closes the open side | Part |

- **The shotgun of version 1 is out as the main find.** The suit does more, and it needs no new gun. The shotgun can come later, somewhere else.
- **It must not hold:** a coat, cloth, injectors or matches.
- **Guard:** one sleeping scout at most.

## 5. What he must carry for the nights

**The rule** (decided for the crash): the hull alone freezes him, a fire alone freezes him, the hull and a fed fire save him.

**A fed fire up there without the wreck,** in the night wind of 6 m/s:

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Clothes, +6 | Dead after 8 min | After 6 min | After 7 min |
| Flight suit, +9 | Lives, 70 health | Dead after 8 min | Lives, 25 health |

- **So on night one the rule holds on all three seeds.** He needs the roof.
- **With the suit it does not hold on seeds 1 and 3.** He gets through, hurt. But an open fire burns a wreck piece in 1.3 minutes, not 3.1, so it takes more than twice the wood.
- **On a still night** (1 m/s) a fed fire alone keeps him warm. The rule needs wind.

| For two nights | How many | Weight, of 500 |
|---|---|---|
| **Wreck pieces** from the crash | 12 in all. 2 lie in the wreck. **He brings 10** | **50** |
| Matches | 2. One each evening | 0 |
| Kindling | A handful for each fire | Little |
| The blanket | 1 | In his long-trip pack |

- **Carrying is not the hard part.** Forgetting is. If he brings wood for one night only, the second one kills him.
- **The torn wing holds 4 more pieces.** Who looks there needs to bring only 6.

**What a mistake costs him up there,** 5 minutes into the night:

| | Crash, clothes | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|---|
| Fire fed all night | Warm | Warm | Warm | Warm |
| **Night one, clothes (+6): out for 2 minutes** | - | No health lost | 18 lost | No health lost |
| **Out for 3 minutes** | 25 lost | **75 lost** | **Dead** | **87 lost** |
| No fire at all | Dead after 6 min | After 5 min | After 4 min | After 4.7 min |
| **Night two, suit (+9): out for 3 minutes** | - | 3 lost | 49 lost | 13 lost |
| No fire at all | - | Dead after 7 min | After 5.6 min | After 6.7 min |

**So night one is the hard one, and night two shows him what the suit is worth.** Without a fire the suit still does not save him.

## 6. The small stops

| | What | Good | Bad |
|---|---|---|---|
| **A. The torn wing,** between gate and wreck | The wing of the same plane, stuck in the snow. 4 pieces of wood, 1 powder | It points the way: where a wing lies, the plane is near. Same art as the wreck | A small find |
| **B. The cold camp,** between wreck and Watcher | Three frozen soldiers round a dead fire, behind a rock. Laid wood for 2 minutes of flame, 2 cloth, a flare | Frozen soldiers and fires exist. It says that men froze here on the way he is taking | No big find |

- **If only one can be built: the cold camp.** Its half is higher, colder and has no other mark.
- **Dropped from version 1:** the army sled is too far out to bring home. A dead breaker gives a siege reward for free.
- **On seed 2** the cold camp needs a ledge cut into a 26° slope. Elsewhere there is flat ground on the way.

## 7. Not verified

- **Nobody has walked it in the game.** Times are the Level Designer's formula.
- **The cold is the best case.** It is the game's own 0.06° a metre, on a calm day. In the game the wind also grows with height, and I left that out. So +9 may be too little in wind.
- **The closed cliff line** is itself not decided. Every time here counts on it.
- **Is he safe there?** The wreck lies about 900 m from the Watcher, in its sight. By the decided rules only a core calls it. Whether a fire in its sight does anything is open.
- **Flat ground** was looked for on a grid of 9.8 m.

## 8. Questions for the director

1. **A small wreck half way to the Watcher, about 20 minutes from the crash, where he sleeps twice?** My pick: yes.
2. **Is a warmer flight suit (+9) the reason to climb?** My pick: yes. Without it he cannot reach the Watcher.
3. **A torn wing before the wreck and a cold camp after it?** My pick: yes. If only one, the cold camp.

**For the Level Designer, through the Lead:** a lower way on seed 2, and a point where the body is really seen on seeds 1 and 2.
