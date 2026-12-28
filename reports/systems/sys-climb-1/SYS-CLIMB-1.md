# SYS-CLIMB-1: numbers for the two cliff lines

Systems, 24 Dec 2026, version 2 (corrected after the Checker's note). A proposal, for the director through the Lead. Picture: `SYS-CLIMB-1_sheet.png`. Sums: `sums.py`. Nothing here was run in Unity.

It rests on LD-CLIFF-1, and **the cliff lines themselves are not decided.** If the director says no to them, sections 3 to 5 fall away. Section 2 still holds for any slope he climbs.

**The idea in one sentence:** hands take him over the first cliff, the gear lies at the foot of the second, and the gear takes him over that one.

**Decided before today:** bare hands climb to 60°, gear is needed above that. Out of stamina he falls and is hurt. Over 500 weight, climbing costs double and stamina does not come back. The thing that opens the next band of land lies in the band before it, in 2 or 3 places around home (16 Dec).

## 1. Weak points first

1. **Today the first cliff is no test.** It costs 13 of his 100 stamina. He cannot fall from it unless he arrives tired.
2. **At the first cliff, gear changes almost nothing.** It saves 5 minutes or more on only 9, 13 and 2% of the land above. I add one small gain. It does not make the first cliff a reason to want gear.
3. **Cold, not rock, may stop him first.** At the foot of the second line, in made clothes on a calm day, his warmth lasts 1.4 to 2 minutes. In the first pages I wrote 3 to 6, with air that was too warm. He must light a fire up there, or he cannot stay.
4. **A cliff top is nearly free safety.** Machines climb 1.5 m, and the cliff is 25 m. My rule for that is in section 5, and it needs enemy code.
5. **If he dies above the second line, his gear lies up there.** Then he walks round by a gate, or fetches another set.
6. **Nobody has tested that a shelf stops a fall.** If it does not, a fall from 11 m or more kills him.

## 2. The first line, with bare hands

One hand way is 25 m high, with a face of 57° and a shelf each 6 m.

| Stamina for the whole 25 m, of 100 | Today | **My pick** |
|---|---|---|
| **Pack up to 500** | 13 | **25** |
| Pack over 500 (costs double, decided) | 25 | **50** |
| In a blizzard | 13. Weather is switched off | **36** |
| Over 500, in a blizzard | 25 | **72** |

- **What he should feel:** a rested man always makes it. A man who ran to the cliff must stop on a shelf.
- **Resting works up to 500.** On a shelf he gets back 5 stamina a second, after 2 seconds.
- **Over 500, rest gives nothing.** He makes the cliff only if he starts with 50, or with 72 in a blizzard. Else he falls, or stops and puts things down until he is under 500.
- **It is one setting:** `slopeCost` from 1 to 2.
- **The bad side:** it counts on every slope of 42-60°, not only on the cliff. Long mountain climbs get slower too.
- **Weather:** switch it on, but gently. Cold up to x1.2 and wind up to x1.3 (`coldMul`, `windMul`). In the blizzard Coder 6 tested, that makes x1.44. A calm cold day adds only 5%.
- **It fits their test.** They ran a blizzard at x1.25 and x1.5 for both settings. The same sum gives 50 to 68 and 66 to 91 for a 6 m wall. They measured 50 to 68 and 67 to 91. At x2 he fell. My pair itself was not run.

## 3. What gear changes at the first line

| | Bare hands | With gear |
|---|---|---|
| **Where** | Hand ways, one each 450 m | Anywhere on the cliff |
| **A hand way costs** | 25 stamina | **13. New: gear halves it** |
| **A steep wall of 6 m, 75°** | Cannot | 35 to 48 stamina |
| **25 m of steep wall** | Cannot | 146 to 200 stamina, so he rests on the shelves |
| **Chased by machines** | Must reach a hand way | Up the nearest wall |

- **The halving is new.** Without it, gear gives him nothing on the ways he already uses.
- **The best use at line 1 is escape.** He no longer has to remember where the way up is.

## 4. The second line, gear only

The second line is also about 25 m of wall. The table gives stamina for one 6 m wall.

| | Stamina | Can he? |
|---|---|---|
| **Pack up to 500** | 35 to 48 | Yes. He rests on the shelves |
| **Pack over 500** | 70 to 96 | **No.** One wall takes nearly the whole bar, and rest gives nothing back. All 25 m would cost 292 to 400 |
| **Blizzard** | 50 to 69 | Yes, with about 15 s of rest at every shelf |
| **Over 500, blizzard** | 101 to 138 | **No.** He falls from the first wall |

- **Heavy things go round by the gates.** That fits the Level Designer's plan: light things above the climbs, heavy things near the gates.
- **Ice stays closed.** Frozen waterfalls need a later tool (the Lead's proposal, not confirmed).

## 5. Where the gear is found

**At the foot of the second line, in 3 places on different sides of home.** All of it must be reachable with bare hands, or on foot by a gate. **Nobody has placed the 3 spots yet.** That is the Level Designer's work, and only LD-CLIFF-1's plan supports it.

1. **What he sees from far:** old ropes hanging down a cliff he cannot climb, with frozen cloth moving in the wind. No marker.
2. **What he finds under them:** a dead climber in a small rock niche, two ice axes, boot spikes and gloves. The place itself tells him what the gear is for.
3. **He puts it on at once,** like the dead man's coat. He can climb that same wall a moment later. No bench, no recipe.
4. **It is worn.** It takes no place in the pack.
5. **All 3 places hold the same set.** The first opens the climb. The others are spares, if he loses his.
6. **The niche is out of the wind, with a little dry wood.** So he can light a fire there. He needs it:

| Calm day, made clothes (+6) | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| **Top of the first line** | Feels -5. Warmth lasts 3.3 min | Feels -9. 1.8 min | Feels -5. 3.1 min |
| **Foot of the second line** | Feels -8. 2 min | Feels -12. 1.4 min | Feels -8. 2 min |
| **Top of the second line** | Feels -10. 1.6 min | Feels -14. 1.2 min | Feels -10. 1.6 min |

In the dead man's coat (+3) the foot of the second line gives him only 1.1 to 1.4 minutes. **Made clothes are not enough for the second line either.** **A flight suit of +9 (SYS-WRECK-2) is not enough either:** 3.1, 1.8 and 3.1 minutes at its foot. He needs a fire at every stop, or something warmer than anything in the game.

**Seed 2 is the hard one.** Its lines lie 50 m higher over the crash than on the other seeds. The Level Designer may want to look at it.

**Is a cliff top too safe?** Yes, if machines stand below and die. My rule:
- **A machine that cannot reach him for 15 seconds stops standing in his fire.** It takes cover, or goes round by the nearest gate.
- **In a raid it goes for his buildings instead.** That is what raiders already want most.
- Then the high ground still wins him time, but not a free fight.
- **This touches a fun the director named.** On 20 Dec they called high ground with ammo nearby "very nice". The Lead's note under it says: any swarm ability that takes away high-ground safety stays behind a switch, off, until the director says otherwise. So this rule stays off until question 3 is answered yes.

## 6. Not verified

- Nothing was played. The bare-hand cost is worked out from the game's settings. It fits Coder 6's test: 3 stamina for 6 m.
- The gear numbers for 6 m come from Coder 6's test CLIMB-1e. The sums for load multiply them. The blizzard sums use the code's rule, checked against their blizzard test.
- The blizzard rows count stamina only. In a blizzard, cold may stop him sooner. That is not worked out.
- Warmth uses the game's own cold (`../cold_rules.py`): -6 by day at the crash, 0.06° colder for each metre up, and the ordinary day wind of 1.2 m/s. He stands in the open. Out of the wind it feels 3 to 5 degrees warmer.
- I did not measure how long he walks from the first line to the second.
- The 15 seconds is a guess. I did not look at how machines choose their way round.

## 7. Questions for the director

1. **Should the first cliff cost a quarter of his stamina, not an eighth?** My pick: yes. Rested, he always makes it. Tired, he must stop on the way. Over 500, he must start with half his stamina. If you want the first climb to be carefree, keep today's 13.
2. **Does he find climbing gear on a dead climber at the foot of the second cliff, and use it at once?** My pick: yes. He sees the wall, finds the tool under it, and climbs it. The other way is a part he carries home and builds at the bench. That gives the bench a job, but the big moment comes a day later.
3. **Should machines that cannot reach him leave, and not stand and die?** My pick: yes. Otherwise every cliff top is a free win. **But you liked fighting from high ground on 20 Dec, and we promised to keep that safe until you say otherwise.** With this rule it still wins time. If you want it to stay as it is, say no.
