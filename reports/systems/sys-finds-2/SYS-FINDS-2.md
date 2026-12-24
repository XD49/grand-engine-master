# SYS-FINDS-2: the wood in the small wreck

Systems, 24 Dec 2026, version 3, after the Checker's notes. A proposal. **Counted from the game's own cold rules, in the flight suit, with the stronger wind (1.7 m/s, SYS-WRECK-5). Shelter numbers from Art's 1.3 m door (ART-WRECK-S2). Not played. Nothing is built.**

**My answer: the Lead's 10 is the right number, but only if the wreck splits it. Two pieces lie loose by old ashes. Eight are tied in a bundle under the bed. More wood alone does not help.**

![sheet](SYS-FINDS-2_sheet.png)

## Weak points first

1. **Ten pieces do not save a player who burns them all on arrival.** He dies on seeds 1 and 3. Twelve still fail on seed 3. He would need 14, 11 and 15. **On the 15 new worlds ten fail on 12 worlds, and in the worst wind on all 15.**
2. **Nothing makes him wait.** The bundle is a hint. If he unties it at once, he is back at point 1.
3. **If he never sees the bundle he dies** at about 23:00 to 23:30. So it must be in plain sight from the fire, not in the dark locker.
4. **He must light a second fire at about 20:00.** At 22:00 seed 1 already costs him a little health. After that it goes fast.
5. **Eight pieces in all (2 and 6) are too tight.** In the worst wind, beside the fire instead of on the bed, he dies on seed 1 at 05:31.
6. **The bundle is a new thing** for Art to make and a coder to build.
7. **I count that he feeds the fire until the wood is gone.** A player who stops when warm does better than my numbers.

## 1. When he lights it

Dead at, or lives. Usual wind side / worst wind side, on the bed. Seed 3 is the nearer wreck.

| Pieces | Lit | Seed 1 (arrives 13:36) | Seed 2 (15:46) | Seed 3 (12:01) |
|---|---|---|---|---|
| 8 | on arrival | dead 01:40 / 00:22 | dead 05:23 / 03:59 | dead 23:35 / 23:30 |
| 10 | on arrival | dead 04:33 / 03:04 | lives / lives, 48 health | dead 02:21 / 00:45 |
| 12 | on arrival | lives / dead 05:16 | lives / lives | dead 05:17 / 03:25 |
| 8, 10 or 12 | at 19:00 | lives / lives | lives / lives | lives / lives |
| 8, 10 or 12 | at 20:00 | lives / lives | lives / lives | lives / lives |

- The least that works at 19:00 is 6, or 7 in the worst wind. At 20:00 it is 5, or 6.
- **So the time he lights it matters more than how much he has.**
- On seed 3's farther wreck he arrives at 16:50. There 8 on arrival is enough on the usual side and dead at 06:01 in the worst wind.

## 2. Does he arrive cold?

**In the suit, no.** He arrives with 100, 82 and 100 warmth and full health. The first frost shows under 83, so on seed 2 he sees a thin rim. The Lead's worry still holds: a player may light a fire because it is there.

**By day the wreck needs no fire.** On the bed it feels like 0, 1 and 1 degrees. At 19:00 he still has 97 to 100 warmth. At 20:00 he has 88 to 97. Then it falls fast: about -9 at 21:00 and -12 at 23:00.

## 3. The cheaper way: the wreck tells him

**Two loose pieces by old ashes. Eight tied under the bed.**

- The loose ones say "now". He burns them on arrival, sees fire, and gets his small comfort.
- **The second match and the second kindling are tied into the bundle.** So the first fire cannot use them up. Loose by the ashes lie one match and one handful of kindling. If he brings more matches, he can still do it wrong.
- **This list replaces the wood places in SYS-FINDS-1** (4 inside, 4 outside). All 10 pieces now lie inside. The trips outside for wood are gone, and with them that bit of work.
- The tied ones say "later". Untying takes a moment, so it is a second choice.
- **Two on arrival and eight at 20:00: he lives all 12 nights I counted, with 100 health.** Three seeds, both wind sides, on the bed or beside the fire.
- He may light the eight as late as 21:00 on every seed and lose nothing.

**What else tells him, for free:** by day there is no frost on his screen and no shiver. If the planned weather piece shows the felt number, it reads about 0 by day and starts to fall at 19:30.

**What I looked at and dropped:**
- *Wood that burns slower.* At 60% of today's speed, 8 on arrival still dies on seed 3 in the worst wind. It also touches the burn time, which waits for the coal card.
- *Hiding eight in the locker.* It sits in the dark corner. If he misses it he dies.
- *A written note.* He should learn it from the place.

## 3b. The 15 new worlds

The same count on every world of LD-ABOVE-2. He arrives between 11:33 and 15:19, with 64 to 100 warmth.

| Wood | On the bed, usual / worst wind | Beside the fire, worst wind |
|---|---|---|
| 8, all on arrival | dies on all 15 / 15 | dies on 15 |
| 10, all on arrival | dies on 12 / 15 | dies on 15 |
| 12, all on arrival | dies on 5 / 9 | dies on 13 |
| 2 and then 6 | lives on all | **dies on 4** (seeds 1, 5, 6, 40) |
| **2 and then 8, at 20:00 or 21:00** | **lives on all, 100 health** | **lives on all, 100 health** |

**The way home** in the suit is safe on all 15, also 30% slower and at 2 m/s. He must leave by 10:59 on seed 21 to be home at 19:00, later on all others.

## 4. Is there a light gun in the crash world?

**No. The code has a pistol, but the crash world does not allow it.** I only read the code, on `origin/survival/one-1`.

- The pistol is in the gun playground: 14 shots, and a plain dummy falls in 2 hits.
- The crash world switches on "rifle only" (`CrashWatchPatrol.cs`, lines 147 and 151). Every frame the gun code then changes any other gun back to the rifle (`LoopGun.cs`, line 417). It also blocks the keys for the other guns (line 418).
- **So a pistol find is not only a pickup.** A coder must loosen that rule, let him choose between two guns, and give pistol ammo a place in the finds. I have not sized that work.
- **My pick: leave the gun out of the first build of the wreck.** Put a rifle magazine in its place. Add the pistol when two guns are wanted anyway.

## 5. Not checked

- Whether a player reads "loose" and "tied" as "now" and "later".
- Whether eight pieces fit under Art's bed. A piece is 1.1 m long.
- What the finds on the 15 new worlds hold. Five worlds have no find on the way. The page SYS-FINDS-1 is for the old ways.

## Questions for the director

1. Ten pieces, two loose and eight tied? **My pick: yes.** The other choice is 15 loose pieces. On seed 3 that is exactly what the worst wind needs, with nothing over, and it is not counted on the new worlds, but then the night asks nothing of him.
2. A pistol in the small wreck now, or later? **My pick: later.**

Sums: `wood2.py`, `more.py`, `all15.py`, `badday.py` (a bad morning in the wreck and the way home), each with its `_out.txt`.
