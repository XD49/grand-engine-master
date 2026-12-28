# SYS-WRECK-5: time to turn back above the cliff

Systems, 24 Dec 2026, version 3, after the Checker's notes. A proposal. **Counted from the game's own cold rules on the Level Designer's land. Not played. Nothing is built.**

**Changed in version 3:** the distance of the wreck. Version 2 said 4.5 minutes past the top. That was wrong: it is 5. The count now goes all the way back to the crash.

**New in version 2:** section 4, the 15 new worlds of LD-ABOVE-2. The tables in sections 1 and 2 are still the old ways of seeds 1 to 3.

**My answer: do not let the wind grow before the top. Let it grow over the first 40 m past the top, to 1.7 m/s stronger. He hears it during the whole climb. He then has 85, 70 and 90 seconds past the top to turn back and live.**

This builds on SYS-WRECK-4 version 2 (`90bbb7c86`): made clothes keep out 2 m/s, the suit keeps out 4 m/s.

![sheet](SYS-WRECK-5_sheet.png)

## Weak points first

1. **On 2 of the 15 new worlds the suit is not the ticket.** On seeds 6 and 29 the wreck stands 3 minutes past the top, and he reaches it alive without the suit. A player 15% faster also does on seeds 4 and 40. **5 minutes past the top is safe on every world.** The Level Designer must move it on those four.
2. **Turning back at the shiver saves his life, not his warmth.** He walks home with empty warmth, dark edges and gasps all the way, and reaches the crash with 66 to 73 health. He needs a fire there.
3. **A player 30% slower can still die on the way home:** on the old seed 2 at every wind, because night falls, and on seed 5 at 2 m/s.
4. **Growing over the last metres of the climb makes it worse.** The cold starts earlier, so he has less time at the top. In the suit's case he still wears made clothes on the climb, and 1 to 3 of the 36 walks then die. All of them are on seed 2, 30% slower, on a windy day.
5. **On a windy day seed 2 misses the one minute.** At 2 m/s he has 65, 40 and 70 seconds.
6. **The gain in time is small.** One step at the top gives 80, 60 and 85 seconds. Mine gives 5 to 10 more. What it really adds is a wind he feels growing.
7. **The climb is only 10 to 15 m high on the old ways, and 4.5 to 20.4 m on the 15 new worlds.** So "the last 20 and 40 m" begin below its foot. I counted height on the climb and metres of way before it.
8. **Three signs are new work:** the howl, the snow blowing off the edge, and the bent walk. The frost, the shiver, the heartbeat and the gasps are in the game.
9. **The game must know where the cliff edge is, and how far he is past it.** On seed 2 height alone does not work.
10. **At 1.6 m/s with this growth, a player 15% faster than the plan reaches the seed 3 wreck without the suit.** That is why I moved to 1.7.
11. **He must walk back the way he came.** If he looks for another way down, my seconds are wrong.

## 1. Where the wind grows

| It grows over | Last moment to turn and live, seconds past the top, seeds 1 / 2 / 3 | Lives in the suit | Lives without it |
|---|---|---|---|
| 40 m before the top | 50 / 15 / 40 | 33 of 36 | 0 |
| 20 m before the top | 60 / 30 / 55 | 34 of 36 | 0 |
| 10 m before the top | 70 / 45 / 70 | 35 of 36 | 0 |
| One step at the top | 80 / 60 / 85 | 36 of 36 | 0 |
| **The first 40 m past the top, 1.7 m/s** | **85 / 70 / 90** | **36 of 36** | **0** |

- The other rows use 1.6 m/s. The marked walks are 3 seeds, 3 speeds and 4 day winds. The suit needs 30 seconds to put on at the top.
- With my pick, 1.7, 1.8 and 1.9 all hold: 36 live in the suit, none without. At 2.0 he lives but is hurt.
- 80 m would add about 10 seconds more. But then the 15% faster player lives without the suit on seed 3, up to 1.9 m/s.

## 2. What he feels, and when

Normal day, no suit. Seconds from the top of the climb.

| When | Seed 1 | Seed 2 | Seed 3 | What he sees and hears |
|---|---|---|---|---|
| The whole climb | 90 s before | 90 s before | 90 s before | **New:** a howl from above. It gets louder as he climbs. Snow blows off the edge |
| First frost | 6 | on the low way | 9 before | In the game: a thin rim of frost on the screen |
| The wind bites through his clothes | 15 | 15 | 15 | The felt number drops from about -2 to -7 within 10 seconds |
| **He bends** (warmth 70) | **32** | **28 before, on the climb** | **31** | **New:** he leans into the wind, an arm before his face |
| **First shiver** (warmth 45) | **65** | **36** | **66** | In the game: he shakes, the colour drains, the aim sways |
| **Last moment to turn** | **85** | **70** | **90** | No sign |
| Warmth is empty | 121 | 93 | 126 | In the game: dark edges, heartbeat, gasps |
| Dead | 209 | 179 | 220 | |

- **The turn back moment is the first shiver.** If he turns within 5 seconds of it he lives. That holds on all three seeds, at 1.2, 1.7 and 2 m/s. His health is 75 or more at the foot of the climb, and 67 or more at the crash.
- **From the first shiver he has only 18 to 34 seconds.** So the shiver is the last call, not the warning.
- **The warning is the bend.** From there he has 53, 98 and 59 seconds. On a windy day 50, 114 and 60. On seed 2 it comes on the climb, 28 seconds before the top, or 74 on a windy day. On the new seed 5 it also comes on the climb, 30 seconds before the top. **So the bend must also work while he climbs:** he stops, shakes and pulls his arms in.
- **The heartbeat comes too late.** If he turns back at the heartbeat he is dead on every seed.
- Turning back within 60, 40 and 60 seconds costs him no health at all.
- **The way home at 1.7 m/s is safe in the suit.** Full warmth and health on all seeds, also 30% slower and at 2 m/s (`../sys-finds-2/badday.py`).
- **In the suit none of this happens.** On every walk his health stays at 100. That difference is what the suit means.

## 3. What I recommend

1. The wind grows from 0 to 1.7 m/s stronger over the first 40 m past the top.
2. The howl starts at the foot of the climb. It is a sound only. It costs no warmth.
3. The bend is a movement, not a slower walk. A slower walk would eat his time to turn back.
4. The pilot must still be in plain sight at the top, as the Lead said. The signs tell him to turn. They do not tell him why.

## 4. The 15 new worlds

My pick, on every world of LD-ABOVE-2. The list of worlds may still change with LD-MARK-4.

| | Result |
|---|---|
| In the suit, 180 walks | **All live, health never under 100** |
| Without the suit | Dead on 13 worlds. **Alive on seeds 6 and 29, with 46 and 50 health** |
| 15% faster, without the suit | **Alive on seeds 4, 6, 29 and 40** |
| Last moment to turn, normal day | 60 to 115 seconds past the top. Seed 5 is the short one |
| Last moment to turn, windy day | 30 to 90 seconds. **Under a minute on 9 worlds** |
| Turning at the first shiver | **He lives on all 15,** at 1.2, 1.7 and 2 m/s. Lowest health 70 |

- **From the shiver back to the crash:** home on all 15 worlds, with 66 health or more. That also holds 15% faster. 30% slower he dies on seed 5 at 2 m/s.
- **More wind does not repair seeds 6 and 29.** At 1.9 m/s he still lives there without the suit, and one suit walk on seed 5 fails. Distance repairs it.
- **Why 5 minutes:** without the suit, a player 20% faster than the plan gets at most 298 seconds of way past the top (seed 3). 15% faster it is 286, 30% faster 320.
- **5 minutes for all is a hard rule.** Seven of the 15 worlds have a nearer wreck today. **The softer way:** the generator counts it for each world. Then only the four must change, also for a player 25% faster. On seed 40, for example, 3.9 minutes is enough for the 20% faster player. **My pick: the softer way.**
- **I do not know how fast he can really go in the game,** with running and stamina. A Coder must tell us. If he can keep more than 20% over the plan, the wreck must stand farther.
- **Growing the wind over the last 10 m before the top** fails here too: 175 of 180 in the suit.

**The bad morning with this growing wind** (2 m/s below, 3 more above): in the suit he still dies on seeds 1 to 3. His last moment to turn is 105, 80 and 110 seconds past the top. With the hard step of SYS-WRECK-4 it was 70, 45 and 75.

## 5. Not checked

- **Whether a player reads the bend and the shiver as "turn back".** Only a play can tell.
- **How far the howl carries,** and whether it hides an enemy's sound.

## Question for the director

Should the stronger wind grow as he walks away from the edge? **My pick: yes, over 40 m, with the howl on the climb.** The other choice is one hard step at the top. It is simpler to build and gives 5 to 10 seconds less.

Sums: `grow.py`, `pick.py`, `last.py`, `all15.py`, `home15.py`, `ways15.py` (copies heights and seconds from the Level Designer's saved worlds), each with its `_out.txt`.
