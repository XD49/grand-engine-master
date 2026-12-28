# Check: ART-SCOUT-1, the lamp on its arm (Art)

**PASS WITH NOTES.** The lamp's new place does what the page says; three small lines are missing.

Checked at `4f752db75`, 27 December, park read to add 476. I ran `tower.py`, traced the light again with my own script, and opened `5_kit_sheet_v02.jpg` and `6_lamp_on_arm.jpg`.

1. **The page does not say which point of the lamp the old numbers were traced from.** For the old place Art gives 86 / 68 / 26 % at 150 / 100 / 60 m. From the front of the lens I get 90 / 78 / 48 %. The old place is no longer used, so only the page's comparison is touched.
2. **The trace is on flat ground, without the rods and the lookout.** Sight on a slope is not tested, and the page should say so. It does say the game's fog is not tested.
3. **The sheet says the crippled tower's light is "dead or flickering".** No picture shows the flicker.

**Holds up**

- `tower.py` v02 is the same as v01. All nine tests pass again: 5, 6 and 7 turns in three states.
- Block and triangle counts match: 1,109 to 1,154 blocks and 4,874 to 5,794 triangles at 29 m.
- From the new place nothing blocks the light beyond 6 m.
- With the 15 m tilt limit I get 99 / 98 / 94 % at 150 / 100 / 60 m, the same as Art and Systems.
- On the crippled tower the blocks under the arm all still stand.
- The two pictures agree with the page.
- The page's weak points now cover my earlier notes.

**Not checked:** the light through the game's fog, and anything in the game. No game build has this tower.

**For the Lead**

- My SYS-TOWER-1 line "Art needs an order if the lamp is to move" is closed. Art has moved it.
- Systems' six mends (`2254b9718`, `ab2dd683e`) are right; every number in them matches mine.
- Still open for the director: walk up a running tower's stair, or climb with gear.

---

## Older check

### Check: ART-SCOUT-1, the scout tower (Art)

**PASS WITH NOTES.** The pictures keep the decided rules, and the block tower does what the page says. The blind ground of the lookout is much larger than the page says, and that number goes to Systems.

Checked at `fabec63a1`, 27 Dec, park read to add 471. I opened all five pictures, ran the tower test, and traced the sight through the block model with my own script. Flat ground, and the stand-in lamp.

1. **"About 50 m in front" is only straight ahead.** From the lamp of the 29 m tower I get:

   | Direction | Blind ground out to |
   |---|---|
   | Straight ahead | 51 m |
   | To the side away from the stair | 28 m |
   | To the side of the stair | 103 m |
   | Worst, slantwise over the low slab on the stair side | 115 m |

   The lamp stands off the middle, so the two sides differ. Over about 90 degrees the blind ground is deeper than 60 m. The foot of the stair lies on that side. The Lead's stand-in for sight is about 150 m on a clear day.
2. **"About 80 degrees behind" is right for the slab, 84 by my trace.** But it does not count the lookout itself. It sits behind its lamp with its legs frozen to the concrete. The page does not say how far it can turn the lamp, so the real blind part may be larger.
3. **The numbers are for the lamp, not for the machine's head.** Measured from the stand-in head, 108 degrees are blocked and the ground straight ahead is blind out to 76 m. Systems must know which of the two sees.
4. **The open stair does not fit the order to Systems.** The Lead's order for SYS-TOWER-1 has him climb it "with climbing gear". Here he walks up a running tower with no gear. The page names the open way, but not this clash.
5. **A dead tower needs more room than 16 x 7 m.** With its fallen blocks and rubble it covers 26 x 9 m in the test. The page gives one size for all.
6. **Picture 2 does not show "the beam is seen long before the tower is".** The whole tower is plain to see, stair and all. The prompt puts it at about 300 m in thick fog. In the game's day fog nine tenths of a thing are hidden at 135 m.
7. **The dead tower differs in more than the page lists.**
   - In picture 4 the platform reaches out over the whole gap and beyond, held at one end. In the blocks it is a short stub.
   - In picture 4 the tall slab is whole. In the blocks its top is bitten off.
   - In picture 4 he could walk up the tilted pieces. In the blocks he pulls himself up twelve times. The page gives the twelve pulls, but not that the picture promises a walk.
8. **"Nothing hangs out more than 3 m" cannot fail.** The script takes away every block that is too far out, and measures after that. In the dead state it takes away two. The running and struck towers lose none, so for them the line is a real proof.

## Likeness

I know no film or game tower like it, by eye and from memory only. That is no proof. Picture 2, a level white beam from a tower through fog, does read as a lighthouse. The order calls it "a small cousin of the summit lighthouse", so that fits the order, but the prompt forbids a lighthouse. The page should say which is meant.

## Holds up

- The test passes for all three heights and three states. The lowest headroom is 2.5 m.
- Running and struck: stairs only. Dead: twelve 1 m pulls on the blocks and one at the top.
- 1109 to 1154 blocks and 4874 to 5794 triangles at 29 m.
- No ring on the tower. The lookout is an enemy and may carry one (DECISIONS.md, park add 274).
- The light is white only (the-watcher-idea, 24 Dec). No written words in any picture.
- The height, 25, 29 or 33 m, starts inside the Lead's 25 to 30 m. The 33 m one is over it.
- The struck state has no Codex picture. The five ordered pictures did not name one, and the page says it.

## Not checked

The Blender file, the cost in the game, a tower inside a real daughter, and sight on sloping ground.

## For the Lead

May the player walk up the stair of a running tower, or must he climb it with gear? Art and Systems need the same answer.
