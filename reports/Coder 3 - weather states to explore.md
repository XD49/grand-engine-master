# Weather states to explore (Coder 3, Wed 9 Dec)

**For the director.** Weather is one table: each weather is a row of numbers, and one owner blends the rows. Day, night and blizzard are in now (WX-1, not compiled yet). Below are eight more weathers it could grow into. Each one changes play only through cold, sight and sound. There are no special rules per weather.

**One cost first, shared by all of them: a weather picker, about 5 h.** Today the weather is the clock (day or night) plus STORM-1's storm timer. More weathers need a small "what comes next" table: for each weather, the chance of each one after it, by day and by night, saved with the world. Every hour count below is on top of this.

| # | Weather | What the player sees | What it does to play (cold, sight, sound) | Table cost | Hours |
|---|---|---|---|---|---|
| 1 | **Clear cold dawn** ★ | A hard blue-white morning; the colossus and far hills sharp at 200 m+; long low shadows | Sight opens: you can scout far sites and see raiders coming from far. Cold 1.5x: a good day to go out, but you pay in warmth | None (existing columns: sight, sun, shadow, cold) | 2 |
| 2 | **Deep-freeze still night** ★ | No wind, no snow, a black sky, breath hangs; the fires look small | Cold 2.5x, stoves burn 1.5x as fast: survival pressure without darkness tricks. Sound carries: you hear a raider's steps and a far call from twice as far | 1 new column: how far sounds carry | 3 |
| 3 | **Ice fog** ★ | Grey-blue still air, no snow falling; things appear 15 m out as shapes, then solid | Sight about 15 m all round, by day too, with no wind to tell direction. Sound is muffled: far calls are dull and late. The dread weather. Cold 1.3x | 1 new column: muffle (cut the high sound in the world) | 3 |
| 4 | **Sleet that ices machines** | Wet grey snow, a rattle on iron; machines frost over white | Cold reaches machines: outside a heat field they slow, then stop, until you warm them (fire, burner) or chip them. The most new play, and a real factory pressure | 1 new column (icing rate) **plus a new sim rule**: machines take cold and heat melts it | 8 to 12 |
| 5 | **Ground drift** | Snow streams along the ground knee-high; the land "flows"; you see over it | Sight high stays open, but anything low (legs, ore on the ground, belts, a crawling raider) hides in the drift. Cold 1.3x, wind sound | 1 new column (drift height) and a low snow layer | 5 |
| 6 | **Blizzard eye** | In a long blizzard, the white thins, the sky opens for 1 to 2 min, then the wall comes back | A window: sight opens briefly mid-storm, a chance to run home or get one load in. Same cold as the blizzard | None (a storm with a calm middle: picker timing) | 3 |
| 7 | **Whiteout (flat light)** | No shadows and no horizon; snow and sky the same white; still air | Sight 30 m on paper, but with no contrast, ground shapes and drop-offs vanish. Play: you get lost. Cold as day | None (existing: shadow 0, ambient, air = ground) | 2 |
| 8 | **Snow-hush after a storm** | Big slow flakes, no wind, everything soft and quiet | Muffled sound (like ice fog), normal sight, cold as day. A breather after a blizzard | Uses the muffle column from #3 | 1 |

## Frank: which ones are only a look

- **#7 whiteout and #8 snow-hush are mostly a look.** Whiteout plays only if the ground has edges to lose (terrain, not today's flat base). Snow-hush is a mood beat.
- **#6 blizzard eye is timing, not a new weather.** It is cheap and makes storms less samey, but it adds no new pressure.
- **#5 ground drift** plays only if things that matter sit low. Today that is ore and belts. Mostly a look until raiders crawl.
- **#4 sleet is the real system** (machines in the cold), and the dearest. I would only build it after the turret and the factory loop are settled, because it changes the factory.
- **#1, #2 and #3** change play through what is already in the world: how far you see, how cold it is, how far you hear.

## The three I would build first (about 13 h with the picker)

1. **Clear cold dawn**, because it is almost free and it is the reward weather. The player finally sees the world they live in, so the fog and the blizzard feel like a loss. It also showed the best frame in WX-0 (the white-day hill top with the colossus).
2. **Ice fog**, because it is the dread you asked for beyond the fog. It is the opposite of the dawn: close, quiet, blind. One new column (muffle), which snow-hush reuses later.
3. **Deep-freeze still night**, because it is pure survival pressure (cold and fuel) without more darkness. The sound column gives a second skill: listening for raiders.

Not checked by playing: none of these has been built; all hours are estimates. WX-1 itself is still uncompiled (waiting for Unity to be free).
