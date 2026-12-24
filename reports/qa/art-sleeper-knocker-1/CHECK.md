# Check: ART-SLEEPER-KNOCKER-1, the Knocker as the first sleeper

**Update at `b66ffdfcd`: PASS.** All five notes to Art are repaired, and I opened the new sheet. It can go to the director.

- The new row shows whole ice from 30 m. C's raised hammer stands over the ice there. A and B are low heaps.
- Both 30 m rows now name their ice stage. The page says that his fire is lit in them. A first sight without a fire is not drawn.
- The old size, 5.0 x 4.2 m, is on the page, and the three comparisons with it are right.
- B's hammer, the arm out of the ground and "Elden Ring cyberpunk" are each named.

**Still open for the Lead:** note 1 below. Today a charger already comes in the first raid.

## Older check

**PASS WITH NOTES.** The sizes and the source hold. One problem outside Art's work decides whether the idea can do its job, and one claim for C is shown on the wrong picture.

Checked at `d66922cb8` (page, sheet, scripts), the code at `923aeb373`. I ran `knocker.py` in Blender.

1. **For the Lead: today the charger already comes in the first raid.** The director's idea is that the first sleeper shows the enemy of the next stage (memory `sleeper-play-1-12-24`). In the played build one wall breaker may come from 75% thaw (`CrashWatchSettings.cs`, `sleeperBreakerFrom` and `sleeperBreakersMax`). The raid clock also sends one with wave 8 (`RaidClock.cs`). So he can meet the charger while the sleeper still thaws, not in the next zone. This also stands against an older rule, "the first sieges send one breaker" (`balance-tiers-coop-decisions`). The page says the two bodies must match before the next zone. It does not say that the charger comes earlier.
2. **The 30 m pictures do not show the first sight.** `render_knocker.py` draws them half thawed, with the core glowing and the fire burning. The label does not say so. The page's first reason for C is "he can tell it from a rock at 30 m". That matters while the ice is whole, and there is no such picture. Please add it, or write "half thawed" on the three.
3. **"The hammer stands out of the ice from the start" is not only true of C.** In the sheet's first row B's hammer also stands outside the whole ice, at the left.
4. **Line 22 sends the reader to a table that lacks the number.** It says that no pose fits the old place, "see the table". The table has no size for the old place. By ART-SLEEPER-SITE-1 the old body is 5.0 x 4.2 m.
5. **One weak point of C is only on the sheet:** "An arm out of the ground is a picture other games use too."
6. **The drawing is older than two later directions.** It is from 6 December. The page names the Frontier metal look. It does not name "Elden Ring cyberpunk" of 8 December (memory `elden-ring-cyberpunk`), which is about enemies. I cannot tell whether the director still wants that for this machine.

**Answers to the three things Art asked:**

- **Which Knocker:** the crop is the right figure. Sheet 01 of that family names it "Knocker (5 m)" and says "rough, nothing locked". The larger one beside it is the Old Knocker (7 m). In the drawing itself the Knocker is only about 1.9 times the man, so 3.4 m. The 5 m comes from the caption. The red one was dropped on 6 December, as the page says.
- **Sizes:** all twelve cells of the table match my run. So do 5.3 m standing and about 6,700 triangles. The stand-in's 1,130 is in ART-SLEEPER-ICE-1.
- **The low back of C:** 1.8 m holds, the body's top is at 1.78 m. A is 2.50 m and B 2.66 m. The page's warning is fair, because the director said people will stand on it.

**Holds up:** weak points come before the reasons for the pick. The sheet says that it is Blender and not the game. The core may still be taken only when the ice is gone, as decided. The vent idea is marked "not decided".

**Not proved:** Unity, climbing, night and movement, as the page says. I did not check how the ice stands on sloping ground.
