# WORLD-CW-11 report (Coder 3, 12-22)

Commit 2d7372dbb, branch claude/coder3-crash-watcher-460f05 (pushed). Base survival/siege-join f7366b7b. Switch still OFF on disk. Laptop not touched. No windowed play.

## Gaps first
1. THE AXE BREAKS THE NIGHT'S WORK. Dead trees stand 5 m from the hull fire on seeds 2 and 3 (seed 1: 40 m from the hull, 11 m from the wake spot). One is felled in 10 to 21 strikes (16 to 34 s). Its stem holds 80 to 220 kg = 570 to 1,580 wreck pieces by weight. By the burn rule a piece as thick as its butt flames for hundreds of game hours. "5 to 6 wreck-wood trips" does not hold once he has the axe. Not measured: hauling and bucking the stem, and whether a thick length catches on the small hull fire.
2. The axe also cuts a wreck piece (1.1 m) into 0.7 m + 0.4 m in one swing. The halves are "sticks": ten to an armful, and they fit the inventory. That is a second way round "one piece a trip".
3. Fed wood can still roll to his feet. Seed 3, miss-one rerun: dead of the FIRE at 23:19 (feet in the flame 46 s) after the first feed. The same seed's other four runs were clean. This is CW-12's job.
4. Miss one is softer than the target: lowest warmth 71 to 75, never shivering (target was a shivering spell).
5. Embers stay hot 2.7 to 3.7 game hours (longer than the 1 to 2 expected). It is the old ember rule, not changed. So the fire is never truly lost in the night; the body is lost first.
6. Big log fires still burn 40 m+ off (the wake-spot fire among them). He wakes at +18 C felt, by a lit fire.
7. The length rule was not shipped; the "carried alone" flag was. Blocked by: felled thin stems and tops (WoodAxe, e.g. a 3 cm top 2 m long is a "stick" in the armful today) and hand-cut lengths (WoodFireHands). Also FireScene cannot read the Loop's one-hand length.
8. The Alone flag is not saved in the freeze, and a cut piece loses it.
9. Sure catch is for fresh wood only, fades in strong wind, and wet wood (0.7+) still will not catch. Wood stored within 5 cm of flame also always catches.
10. Trips are modelled (the body is put at the pile for the walk time). The probe puts rolled-off pieces back; real play has no such help.
11. Seed 3 first batch was wrong (pile 4.1 m from the fire, in its warmth; a boulder pushed him off his place). Fixed: pile never nearer than 6 m (pileMinM). Seed 3 rerun below. Seed 3's open spot still pushes him (boulder), result unchanged (dead).
12. One fire test (ForestStand cost, a timing test) failed once under load (0.25 ms against 0.2), passed on the rerun. Not my code.
13. The axe's look is the model's orange marker; the take line reads "took the bundle back (1)".
14. FireScene/Tests/ArmfulAloneTests.cs is a new file outside my grant list (the ordered test needs ArmfulSettings).

## Fire/ values (Part A)
New, no old value changed: sureCatchS 15, sureCatchEmberS 30, sureGapM 0.05. New field WoodPiece.Alone, WoodSeg.HotTouch. ArmfulSettings.CostOf returns 0 for an Alone piece.
Numbers that moved: a round on embers alone: never -> catches in 41 s. Crash fires F6, F7 are no longer laid (hull night). Big fires F1-F5, F8 unchanged (0.1 kW, 1 % wood).
Ember time (stated, not changed): wind 0: flames 3.8 game h, embers hot 3.7 h more; wind 1.5: 3.2 h; wind 4: 2.7 h. A fresh piece half way catches in 9 s; after the embers are cold, never.
Double feed at 4.5 kW: both catch in 3.7 s, lowest 4.4 kW, then 10.5 kW.
Tests: Fire.Tests 78/78. New: AFreshPieceOnHotEmbersAlwaysCatchesOnADeadFireNever, EmbersStayHotAFreshPieceBringsTheFireBackADoubleFeedDoesNotKillIt, WreckWoodInEmptyArmsIsOnePiece, ANormalArmfulOfKindlingAndSticksIsUnchanged. Changed: ABiggerFireCatchesALogFasterEmbersAloneMayNotCatchARound.

## Part B as built
Two lit wreck pieces (1.8 cm x 1.1 m) in HULL_Nose, 1.3 m from his place. A pile of 8 at 6.5 m from the fire (7.0 to 7.7 m from his place). No site fire within 30 m, no loose wood within 25 m. The hull fire is 39 to 41 m from where he wakes. The axe (120 strikes) lies 2.2 m from the wake spot, 25 degrees off his first view (the model's own axe point is 4.1 m off). F takes it; the Loop's aim names it from where he wakes.
Carried alone: "hold Q" shows only with two or more pieces; "F add to armful" is not offered while he holds a wreck piece.

## Part C, the nights (facts11*_seed{1,2,3}.txt)
| Case | Seed 1 | Seed 2 | Seed 3 (rerun) |
|---|---|---|---|
| Hull alone | dead 22:06 | dead 22:04 | dead 22:06 |
| Fed fire in the open | dead 02:14 | dead 01:26 | dead 01:51 |
| Fed fire in the hull | lives, lowest 88, 5 trips | lives, lowest 81, 5 trips | lives, lowest 77, 6 trips |
| Miss one | lowest 71, no shiver | lowest 75, no shiver | dead of the FIRE 23:19 (gap 3) |
| Miss two | dead 04:07 | dead 04:44 | dead 04:24 |
The 15 nights stay valid as modelled: one piece a trip, now true in the game by the Alone flag (tests above).

Miss one, seed 1 (clock | warmth | fire): 00:00 100, 5.5 kW, feed MISSED | 01:00 100, 3.7 | 01:30 100, 3.1 | 01:54 97, 2.6, he goes | 02:03 back at 74 (felt -29 on the trip) | 02:30 78, 6.1 | 03:00 87 | 04:00 92 | 04:30 100.
Miss two, seed 1: 00:02 100, 5.5 kW, MISSED | 01:56 96, 2.6, MISSED | 02:30 79, 1.5 kW, flames out | 03:00 48 | 03:30 6 | 03:33 warmth 0 | 03:50 he goes, fire 0.6 kW embers | 03:59 back, health 24, the piece is on | 04:07 dead (flames were back by 04:30).
Where the fire is lost: never in the night. Embers took a piece at 0.4 to 0.6 kW, four game hours after the last feed. After two misses he has from 01:56 to about 02:45 to act and stay above shivering; acting at warmth 0 is too late on all three seeds.
Two missed does not recover by itself, so I propose no value change.

## The axe (order of 12-22)
Nearest tree he can fell, from the hull fire: seed 1 40 m (burnt, 9 cm), seed 2 5.0 m (dead tree, 28 cm), seed 3 5.1 m (26 cm). From the wake spot: 11 m, 8.8 m, 38 m.
Felling: burnt 9 cm 4 strikes = 6 s; dead 26 to 37 cm 10 to 21 strikes = 16 to 34 s (19 to 40 game minutes). Rests not counted.
In the night blizzard the open feels about -29 C: warmth 100 lasts about 33 s. A tree 5 m from the fire is felled inside that. In the evening (about -17 C felt) he has about 55 s.
Worth: 9 cm burnt stem 6 kg = 44 wreck pieces; 26 cm dead tree 80 kg = 570 pieces.
Hull parts, crates, drums, seats: the axe does nothing to them.
Plainly: with the axe and trees this near, the wreck-wood trips are not the night's work. Options for the director are in the questions below. Not rebalanced.

## CW-13 proposal (no rebuild done)
1. Today the wreck holds nothing to take but my pile and the axe. All markers (crew, lockers, bench, logs) are looks with no collider.
2. Parts by distance from the hull fire (seed 1; seeds 2, 3 within 1.5 m): nose cabin 1-6 m (bunk, rack, seats, console, crew 06 + 07, loot point); debris strip 7-22 m (panels, prop blade, wheel, seats, drum); mid hull 26-33 m (seat rows, jams, crate, supply locker, bench crates, crew 02 + 03, loot point); wing stub and engine stub 34-39 m; wake spot 41 m (axe, crew 01); engine nacelle 57 m; tail 69-77 m (tail crate, shelf, ammo locker, loot point); far debris 83-110 m.
3. Spread I would build: fire in the nose; wood in six places, one or two trips each: panels 9 m, seats 17-19 m, mid seat rows 27-31 m, wing stub 34 m, nacelle 57 m, tail 72 m. Each a different walk; the last three are out of sight of the fire.
4. One big fire, by the rules: 5 kW is warm and lit to 4.1 m, 9 kW 4.6 m, 18 kW 5.5 m, 36 kW (eight pieces at once) 6.8 m, 72 kW 8.7 m. A wreck piece flames 3.8 game hours whatever the fire's size. So a big fire is wider and hotter, not longer. It buys about one more game hour before it falls under 5.5 kW, and 2 m more warm ground. Only thicker wood burns longer: a 4 cm piece would last about 13 game hours and end the trips.
5. Dark, wind, cold: the fire lights nothing past 5 to 7 m. A burning piece in the hand is already a torch (existing rule). In the blizzard he has about 33 s away from the fire = about 45 m out and back at 2.7 m/s. The tail (72 m) cannot be reached in the blizzard; it is an evening trip (55 s, about 75 m one way) or needs a second warm stop.
6. Needs from LD: a stash point per wreck part (6), corpses kept at the seven crew points, trees cleared or kept (question 1). From Art: wreck wood piece, corpse, axe, locker, crate. From code: a hook to lay dead crew (Camp's own code is private).

What exists as an item or pickup:
| Thing | State |
|---|---|
| Wreck wood | works (CW-11) |
| Axe | works (Loop item, 120 strikes) |
| Cloth scraps, first clothes | works: a dead soldier gives 1-2, three at the bench make clothes (+4 C). Laid by Camp code only |
| Metal scrap | same item id as cloth ("scrap"); no metal item |
| Matches | works |
| Bench | works; the model has a bench point |
| Buried box | works (hold F to dig) |
| Core | inventory item only |
| Ammo | the gun's own pile, not a lootable item |
| Pistol, rifle | gun frames in gun play, not world items |
| Flashbang or parts | does not exist |
| Food | does not exist |

| Wreck part | From the fire | Holds | Why go |
|---|---|---|---|
| Nose cabin | 1-6 m | 2 crew (cloth scraps), a little wood | tonight: first scraps |
| Debris panels | 9-13 m | wood, 2 trips | tonight |
| Seats and drum | 17-19 m | wood, 1 trip | tonight |
| Mid hull | 26-33 m | wood 2 trips, 2 crew (scraps), bench crates, supply locker (matches) | tonight: wood; tomorrow: bench, clothes |
| Wing and engine stub | 34-39 m | wood 1 trip, metal (new item) | tomorrow |
| Wake spot | 41 m | axe, 1 crew | he starts here |
| Tail | 69-77 m | ammo locker, tail crate | tomorrow, by day |

Questions for the director:
1. The axe and the trees. Dead trees stand 5 m from the hull. Clear trees round the wreck (how far?), or no felling on night one, or accept that the axe ends the wood problem?
2. May the axe cut wreck wood into sticks that stack? Today it can.
3. Big fire: is "wider and hotter, not longer" the picture, or should the wreck also hold thick pieces that burn for hours?
4. Metal scrap: its own item, apart from cloth?
5. Ammo, rifle, food, flashbang parts are not items. Which belong in the wreck on night one?
6. The tail is out of reach in the blizzard. Wanted as a day-two place?
