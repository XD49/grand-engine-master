# Check: UI-NEEDS-1 version 2, what the first clothes still need

**PASS WITH NOTES.** All six findings are repaired. The page now names both of his approved rules and what is not settled.

Checked at `14f2f4d16`. I opened all five pictures and ran the script again. Newest park note: add 163.

1. **"Nothing new" about the plate by the ghost is not right** (sheet 1). In UI-BUILD-COST-1, which he approved, "1/3" is the number of sticks he HAS. Here "5/12" is what already lies on the bench. It is the same plate with another meaning. The page says what it counts (line 30), but not that this differs from the wall and the floor.
2. **The second question is half answered already.** "The bench costs sticks" is in the numbers of 18 Dec that he said yes to (`wood-and-building-rules-12-18`). What he has not decided is how many. The question does not ask that.

**Holds up:**
- The wood is sticks. Page, sheet and pictures 3 and 4 say that the game takes 4 dead wood today and that 12 is not approved.
- The wood stands by the ghost, as he chose. The page names the con of the row over the slots.
- Both prices of the clothes have their source.
- The order does not matter any more: each count has its own place.
- The cloth has the low teal light, and the sheet says that it is only proposed.
- All pictures say "Mock-up, not the game". Pictures 3 to 5 say what he looks at.
- The contrast is the same in my run: 9.8, 9.8 and 10.7.

**For the Lead:** which bench the play world gets is still open: sticks (how many?) or the 4 old pieces. Coder 4 needs it for CLOTHES-CRAFT-1.

**Not proved:** that a new player reads it right. Nothing is in the game.

## Older check

# Check: UI-NEEDS-1, what the first clothes still need

**SEND BACK.** The row goes against two things the director has approved, and the page does not tell him. The drawing itself is clean and the numbers are right.

Checked at `55f9b50ce`. I opened all four pictures, ran the script again and read the code on `survival/sleeper-1`. Newest park note: add 163.

1. **The wood in the row breaks his wood rules.** His design of 18 Dec says that a stick is the "gold standard of wood" for all crafting, and that there are three kinds: log, stick, kindling. The first numbers he said yes to have "bench costs sticks" (`wood-and-building-rules-12-18`). The row shows 4 pieces of dead wood. The page calls 12 sticks "the other rule in the code". It does not say that sticks are the approved rule and dead wood is the old one.
   - The play world still takes the 4 pieces today: the switch for the wood rules is not set there. So Coder 4's number is true for today's build.
   - Only the use of sticks was in those numbers. I found no yes from him on the 12.
2. **He chose the other place for a cost.** He approved "the build cost by the ghost" (`board-answers-12-24-afternoon`). The way he did not choose was "always above the item bar". The con of UI-BUILD-COST-1 for that place: "he has to look down for every piece, and it covers his body". This row stands in that place, also while the bench is a ghost. The page names neither the choice nor the con.
3. **The price of the clothes is only half told.** 3 cloth is what the code takes today (`FrozenDead.cs`, line 23). SYS-CLOTHES-CRAFT-1, not yet approved, says the coat + 3 cloth, or 6 cloth without a coat. The page names neither source. The coat in front can then be read as "you have the coat".
4. **Wood first is not covered.** He can lay wood on the ghost before he has 3 cloth. By the table the row then shows cloth, while the number that changes is the wood.
5. **The cloth on the snow has no light.** Agreed: "Every drop has a light that reads through fog" (`raid-fog-brute-drops`). UI-DROP-1 gives materials a low teal light. Pictures 1 to 4 show the sign only.
6. **Pictures 3 and 4 show the wood and the bench with no bench in view.** The page allows it for 3 seconds. The pictures do not say so.

**Holds up:**
- It says first that it is new and only a proposal. Nothing approved moves.
- All four pictures say "Mock-up, not the game".
- The contrast is the same in my run: 9.8 by day, 10.9 at night.
- It ends at 943. In UI-BUILD-1 the message box starts at 944.5, so they do not touch.
- The stand-in pictures are named. The two other ways are shown, each with a con.

**For the Lead:** which bench does the play world get, 12 sticks or the 4 old pieces? CLOTHES-CRAFT-1 needs that answer before this row can be drawn right. My pick: sticks, because that is his rule.

**Not proved:** that a new player reads the row right. Nothing is in the game.
