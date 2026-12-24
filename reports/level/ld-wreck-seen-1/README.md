# LD-WRECK-SEEN-1: how he finds the small wreck without a marker

**Counted on the new 8 km land, on 1 m ground. It is not in the game yet.** A proposal. Nobody has played it.

**My pick, in this order:**

1. **Change the place rule.** The wreck lies at the good place he reaches soonest **from the pilot**, not from the crash. This costs no art. On seed 2 the walk from the pilot drops from 10 to 3 minutes, and the wreck stands in sight against the sky.
2. **Where he still cannot see it, let torn pieces of the aircraft lie along the line** from the pilot to the wreck. Seed 1 needs three, seed 3 needs two, seed 2 none.
3. **Keep the dead gunner's footprints as a second try,** if the pieces are not enough.

![maps](maps.png)

## Weak points first

1. **No place on seeds 1 to 3 is flat enough for the wreck as Art built it.** Art says now: humps of 0.15 m at most. The flattest places have 0.37, 0.33 and 0.44 m. Of 40 seeds only 11, 15 and 34 have a place that flat. So the wreck needs a deeper snow foot, about 0.6 m. This is true with the old rule too.
2. **He gets there earlier and colder.** On seed 2 he reaches the wreck with 35 warmth, before 81. On seed 3 with 62, before 76. In a wind of 2 m/s he arrives on seed 2 with no warmth and 42 health.
3. **He must wait longer for the night.** With two pieces of wood on arrival and eight at 20:00, he lives through the night on seeds 1 to 3. On seeds 22 and 23 he freezes before 20:00. There he must go home the same day, or bring more wood.
4. **The wreck lies farther from the crash:** 8.1 minutes in the middle of 40 seeds, before 6.4.
5. **Seeds 24 and 38 get worse.** There the old place must stay.
6. **"He notices it" is my guess:** 15 lines tall on a 1080-line screen, with 40 % of its darkness left in the fog. The fog is my model, not measured in the game.
7. **Seeds 1 and 3 are close to that line.** The hull is 10 lines tall and about 40 % clear. A careful player may find it without any piece, but it could pass for a rock.
8. **Trees, rocks and falling snow are not in the count.** They can hide the pieces and the wreck.

![view](view_from_pilot.png)

You wrote that the wreck is nearly hidden on seeds 2 and 3. My numbers for today's place, seen from the pilot: 39 % clear on seed 1, 8 % on seed 2, 41 % on seed 3. So seed 2 is the bad one.

## Should the wreck prefer the pilot's side? Yes

I would not add a rule about sides. "Soonest from the pilot" does it by itself, and it is one simple rule.

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Today: from the pilot | 6.3 min | 10.3 min | 7.6 min |
| **My pick: from the pilot** | **6.3 min, same place** | **3.2 min** | **5.4 min** |
| My pick: wreck to crash | 6.0 min | 7.4 min (6.2 today) | 9.4 min (7.5 today) |
| Up and home in one go, today | 18.3 min | 23.4 min, he dies | 21.4 min |
| Up and home in one go, my pick | 18.3 min | 17.5 min, home before dark | 21.2 min |
| Place, east and north of the crash | 274, 352 | -518, -42 | -688, 232 |

A day has 20 minutes of light. A strict "same side" rule (within 45°) would leave seed 1 with no place at all.

**On all 40 seeds:**

| | Today's rule | Soonest from the pilot |
|---|---|---|
| Pilot to wreck, the middle one | 9.0 min | 5.1 min |
| Wreck more than 120° round from the pilot | 16 seeds | 3 seeds (19, 27, 38) |
| He notices the wreck from the pilot | 2 seeds | 9 seeds |
| Home before dark in one go | 14 seeds | 27 seeds |
| Dies on the way home in one go | 8 seeds | 4 seeds (19, 24, 32, 38) |

## The three ways, counted

| | Seed 1 | Seed 2 | Seed 3 | Cost |
|---|---|---|---|---|
| **A. Torn pieces on the line** (new place rule) | 3 pieces, walk 0.6 min longer | none needed | 2 pieces, 0.1 min longer | A rule that places them. One or two new pieces of the hull from Art |
| A, with today's place | 3 pieces | 5 pieces | 2 pieces | the same |
| **B. The wreck against the sky, near enough to notice** | no such place | yes, the pick itself | no such place | Nothing, but it cannot be a rule |
| **C. The gunner's footprints** | 445 m | 241 m | 430 m | Prints laid before he arrives, and new snow must not fill them |

**A. Torn pieces.**
- Each piece is in sight from the one before, and the wreck from the last one.
- I counted with things as tall as the torn wing (3.7 m) and the chute (5 m), in turn.
- On seed 1, piece 1 lies 32 m from the pilot and piece 3 lies 29 m from the wreck. Piece 2 does most of the work.
- Weak: he will look for loot in every piece. They also mix with the crash field if the first one lies too near it.
- Weak: a falling aircraft drops things in a line. On seed 1 the wreck, the pilot and the crash make a sharp bend. The aircraft must have turned as it fell, or the wreck is a sister ship's.

**B. Against the sky.**
- In this fog the sky and a far hill look nearly the same. Being near helps more than having sky behind.
- With the new rule nine seeds get both for free.

**C. Footprints.**
- The dead gunner in the wreck walked there from the pilot. That is a story without a word.
- It is about 590, 320 and 570 prints, at 0.75 m a step.
- Weak: he sees prints from perhaps 15 m (a guess), so he must stumble on them at the pilot.
- Weak: new snow and wind fill prints in the game. They would have to be kept open until he has been there.

## To decide

1. Place the wreck soonest from the pilot, and keep the old place where that is nearer (seeds 24 and 38)?
2. Ask Art for a snow foot 0.6 m deep on the new small wreck?
3. Try A first, and C only if A is not enough?

## Files

- [wreck_places.json](wreck_places.json): both places, the pieces and the trip for all 40 seeds.
- To repeat: `tools/level/ld_gen8/wreck_seen.py` and `wreck_draw.py`. The trip and the night come from `trip1.py` on the new places.
