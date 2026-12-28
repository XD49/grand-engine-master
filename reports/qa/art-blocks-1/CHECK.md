# Check: ART-BLOCKS-1, the page after my notes

**PASS.** All my notes but one are mended. The last one, doors 2 m high at their edges, waits for the Lead.

Checked 26 Dec at `870aa383a`: the changes since `262d3c072`, `check.py` run again, the post counted again, and the four new pictures opened.

**Holds up:**
- That the daughter grew is now weak point 1, with old and new sizes.
- The post is dug in again: floor 1 m under the snow, four steps down, 3 m high inside, 2 m above the snow. 178 blocks of 7 types and 11,810 triangles, by my count too.
- The losses table has the missing rows. Four are marked open: the way the ore goes in, floors on different levels, the 2 m round the heart, and a second way in.
- The page asks the coder for a full shape and a thin one.
- `check.py` takes metal running any way. The page's stricter rules allow 336 square layouts; 300 were tested here with no fault.

**One new note:**
1. **The post's floor needs a second change in the game.** The page says the game must let a pit be cut. The game also holds a floor only on a wall top, or within 3 floors of one (`GridBuild.cs`, FLOOR-1). The post's floor lies on the ground. ART-SIDES-2 said this ("the game refuses a floor on the ground"); this page does not.

**Not checked:** Unity, the changed `.blend` file, and whether the rail runs across the gate's stairs (the page says the script does not test that).

**For the Lead:** the bigger daughter, the 2 m door edges, the stack height in the main pictures, and the four open rows of the losses table.

---

## Older check

### Check: ART-BLOCKS-1, the looks built from 1 x 1 x 1 m blocks

**PASS WITH NOTES.** Both parts he asked for are there, and the page's numbers repeat. The losses table is not complete, and the daughter has grown without a word about it.

Checked 26 Dec at `262d3c072`, park read to add 379. I ran Art's `check.py` and `count.py`, read the scripts, and opened all pictures but `plan_b.jpg` (most of them small).

1. **The daughter is bigger than the size he said yes to.** The first daughter was 23 x 22 m with its stack (add 326). Layout A is 27 x 28 m and layout B 35 x 28 m. The page gives the sizes but not the change. A pitch of 10 m (weak point 10) would make her bigger still.
2. **The rebel post is no longer dug in.** The post in ART-SIDES-2 had its floor 1 m under the snow and four steps down. This one stands on the snow with earth banked round it (`post_day.jpg`, `rebel_post()` in `modules.py`). The page still calls it "dug-in". `modules.py` places two stair blocks there and then removes them.
3. **The losses table has no rebel row.** The sunken floor, the steps down and the tied door curtain are gone and not listed.
4. **The table also misses machine losses:**
   - The way the ore goes in: the ramps and the trough to the heart's feeding mouth. Nothing on the page says so.
   - Floors on different levels. The second daughter dropped 2 m inside and stood on a slope. Now "the floor is one level".
   - The 2 m free round the heart, in both old daughters. It is 1 m now.
   - The second way in. The gate has the only stairs now.
   - The causeway and the gentle ramps stand under the weak points, but not in the table.
5. **The wall thickness problem is also there for the poured blocks.** The page names only the bolted ones. The game's wall is an arm 0.375 m thick and a post of 0.5 m (`GridWall.cs` line 18). A poured block fills the whole metre. With today's shape, a man or a shot would go about 0.3 m into the concrete. So the coder needs a full shape as well as a thin one.
6. **"The metal reaches every hot mould" is tested for 8 of 12.** `check.py` looks only at floor level. The three hot cells in the press bed and the one on top of the stack are left out.
7. **"The other modules may go anywhere" drops the rule that each step touches the next.** The page says the order melt, pour, press, out carries over. By the new rules the press may stand far from the pour. In both layouts shown it does touch.
8. **`check.py` works only when the metal runs the way it does in A and B.** Turned another way, it stops with an error. A generator needs that mended.
9. **Indoor doors are 2 m high at their edges.** The rule is 2.4 m clear for anything he walks through. The middle 2.2 m of the 3 m door keep it. The page says this openly.

**The three things Art asked about:**
- **The 1 m walk:** it is really free. No loose blank stands in it. In the pour room it runs right beside open hot metal, as it did in one room of the second daughter.
- **Bolted walls against the game's wall:** 0.1 m is right by the script. See note 5 for the other family.
- **The losses table:** not complete, notes 3 and 4.

**Holds up:** 17 types. 748, 165, 1,911, 1,966 and 2,216 blocks with their triangles. No fault in A, B or A with the 30 m stack. The post's door is 3 m high. No written words and no ring that I could see.

**My own swap test:** 449 random 3 x 3 layouts that follow the page's rules, with note 8 mended in my copy. None had a fault. It does not test whether the rail runs across the gate's stairs.

**Not checked:** Unity, the cost of joining 2,000 blocks, the `.blend` files, how it feels to walk.

**For the Lead:**
- Is the bigger daughter all right, or must she go back to about 23 x 22 m?
- Is a door that is 2 m high at its edges all right under the 2.4 m rule?
- The main pictures show a 12 m stack. Your marker pick is about 30 m (add 336), shown in one picture.
