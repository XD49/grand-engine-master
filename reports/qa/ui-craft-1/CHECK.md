# Check: UI-CRAFT-1 version 4, what is in reach of the bench

**PASS WITH NOTES.** It agrees with the director's answer and with CRAFT-1, also in the order pack, ground, chest. Nothing else on the approved bench panel or card changed.

Checked at `902fab2d9`, 26 Dec, park read to add 409: the new block, the script, pictures 1, 3 and 11, and CRAFT-1 at `33a18c54e`. Nothing was run in Unity.

1. **One rule of CRAFT-1 is missing: the bench never takes a coat or gun with good modifiers by itself** (`CRAFT-1.md:59`, Systems' pick). He must put it in his pack first. So such a coat in a chest may not be counted in the first number. The page does not say so. A builder who counts everything in reach would show a number the bench then refuses.
2. **Large numbers are not drawn.** Picture 11 shows one digit each. I measured the line in the picture and worked out a long one: "Pack 12, ground 20, chest 120" would end about where "5 / 3" starts, and a wide number such as "152 / 10" starts further left. So the two may touch. That is an estimate, not a drawing.
3. **The crate has no word.** In CRAFT-1 the box he can lift counts like a chest while it stands within 5 m (`CRAFT-1.md:39`, Systems' pick). The page does not say whether the line then says "chest".
4. **CRAFT-1 words the line in another way.** It says the screen shows "in the chest" beside the number (`CRAFT-1.md:47`). This page has "chest 3" under the name. One of the two pages should follow the other.

**Holds up:**
- **Pictures 1 and 11, compared pixel by pixel.** These differ:
  - in the world: the chest and the loose cloth
  - the panel Worn, there on purpose
  - the word "Cloth", a little higher, with the small line under it
  - the cloth in the pack, 1 and not 5, and the weight, 115 and not 119
  - the label at the top left
- The weight fits: four cloth less is 4 less, at 1 each.
- Pack 1, ground 1 and chest 3 make the 5.
- The picture says on it that it is a mock-up, and that the build has no bench panel, no panel Worn and no chest.
- The page says that he has not seen this picture, and that the small line is the Lead's pick and the UI Designer's.
- **My five older notes are settled** (`cb5d71b10`): two on the colours here, three on UI-MAP-HEAT-1.

**Not drawn, and the page says so:** the grey line when he lacks something.

**For the Lead:** the small line is new on a card the director has approved, so he should see it once. Whether a chest behind a wall counts is still open with him (CRAFT-1, question 1).

---

## Older check

### Check: UI-CRAFT-1 version 3, green and red numbers

**PASS WITH NOTES.** Nothing approved changed besides the colours. Two sentences of the colour rule are too wide.

Checked at `e893fc9ad`, 26 Dec, park read to add 370: the top block, the script, pictures 6, 8, 9 and 10. Nothing was run in Unity.

1. **"Green is used nowhere else on the screen" is not true.** The game's own building ghost is green when a piece fits (`reports/ui/ui-build-cost-1/UI-BUILD-COST-1.md:12`).
2. **"Everywhere else red stays danger only" is not true either.** The pack's weight turns red when he carries too much (`UI-PACK-1.md:46`), and the life bar is always red. The weight stands on the same screen as this comparison. So a red weight and a red number can show together, with two meanings.

**The red exception itself is narrow enough:** only the number under *This* and its mark, only when he compares. It matches his words, "when comparing".

**Holds up:**
- **Nothing else moved.** I compared pictures 6 and 8 pixel by pixel. Only the three numbers, their three marks and the label at the top left differ. The down mark was grey and is now red, as the rule says.
- **His four answers** are as in add 368, chests included.
- **The contrasts are right**, counted again: red on steel 4.3, for eyes weak in red 3.5; the orange-red grade for them 2.5; on black, green 13.6 and red 8.3.
- **Picture 10:** the marks stay readable in all four kinds of eyes.
- Pictures 8 and 9 say on them that they are mock-ups with example numbers. Picture 9 says it is a test.

**Not checked:** whether a colour-blind person can read it. The page says nobody has tried.

---

## Older check

### Check: UI-CRAFT-1 version 2

**PASS WITH NOTES.** Both clashes with the director's decisions are gone. One new sentence about the build is wrong.

Checked at `4bac13471`, 26 December. The five changed pictures (3 to 7) were opened. Pictures 1 and 2 are the same, pixel for pixel. The build facts were read in `survival/sleeper-1` at `fbb1c412a`. Nothing was run in Unity.

## Findings

1. **"Its dead machines drop nothing" is wrong** (page line 7; picture 7: "nothing is dropped by them").
   - In the build a killed swarm machine leaves a small grey scrap in about 1 of 5 kills. He takes it by walking over it (`SwarmLife.cs`, `OnDied` and `Scraps`; `scrapChance` 0.2).
   - It has no name and no light on the ground.
   - My first check said only that they drop nothing with a name. That still holds.
2. **"Stops wind up to 2 m/s" is not in the build, and the page does not say so.** I found no wind rule for clothes in the code: they only add degrees (`SnowRig.cs:303`). It is an approved rule that is not built. It belongs in weak point 1.

## The eight points of the first check

| Point | State |
|---|---|
| 1. Wind rule of the made clothes | Mended on pictures 3, 4 and 6. The found coat's 0 is marked on the page as a guess |
| 2. Weight as a cost of worn clothes | Gone from picture 6 and the page |
| 3. Pack weight with the coat | Mended: 123 with it, 119 without |
| 4. Heat pack on the body | Mended on picture 5, marked as a test model |
| 5. Named drops and the teal rifle | The clash is named. The new wording is finding 1 above |
| 6. Pickaxe price | Mended |
| 7. Bench price | Mended: follows the build, 12 sticks named as open |
| 8. Label on picture 3 | Mended |

## For the Lead

- Which bench price is the game's: 4 thin dead wood or 12 sticks?
- The crash rifle is teal in the build. By the approved drop colours teal is for ammo and materials only. Which one changes?
- The page now leaves it to you whether the bench question goes to the director.

---

## Older check

### Check: UI-CRAFT-1, crafting, gear, a found coat, loot on a heap

**SEND BACK.** Two lines on the pictures go against decisions the director has made: the wind rule of the made clothes, and worn clothes that weigh nothing.

Checked at `2e81d19cf`, 26 December. All seven pictures were opened. The build facts were read in the code of `survival/sleeper-1` at `fbb1c412a`. Nothing was run in Unity.

## Findings

1. **"Wind goes through" is against an approved rule.**
   - Decision: "Clothes keep out light wind: made clothes up to 2 m/s, the flight suit up to 4." (DECISIONS.md, park add 82, card sys-wreck-3.)
   - Pictures 3, 4 and 6 say "Warm clothes: Wind goes through". Picture 6 also says "Wind stopped: 0" for them.
   - The found coat's special line, "stops wind to 2 m/s", is what the made clothes already do by that rule. So the comparison shows a gain that is none.
   - I found no wind rule for clothes in the build's code. The line may be true of the build today, but the pictures show the planned game.
2. **Weight is a cost on the found coat, but worn clothes weigh nothing.**
   - Decision, 23 December, "Yes to all ABC": "worn clothes, two guns and tool weigh nothing" (memory inventory-direction-12-16).
   - Picture 6 compares weight 4 with 9 and marks 9 as worse. Page line 74 gives "warm against heavy is his choice to make" as the reason for having no total score.
   - By the decision there is no such choice once the coat is worn. Weight counts only while it lies in the pack.
   - "Every number is mine" does not cover this. It is a rule, not a number.
3. **The pack weighs 119 with and without the coat.** Picture 6 has the coat of 9 in the pack. Picture 4 has not. Both say 119 / 500.
4. **Gear B shows a body without the heat pack.** Decision: "Every body-UI page must include the heat pack." (DECISIONS.md, ui-ammo-and-stamina-picks.) Page line 64 leaves the heater out because it stays on his body, but picture 5 draws that body without it, and no line says so.
5. **"No named drops" is not quite true of the build** (page line 7, picture 7 "nothing is dropped with a name").
   - The crash rifle lies there with a light beam and the name "RIFLE" over it (`CrashWatchMags.cs`, `LayRifle`).
   - Its beam and name are teal. In picture 7 teal means ammo and scrap, and gear has its grade's colour. The page should name that clash.
   - It is true that no dead machine drops a named thing.
6. **"The other prices are mine" is wrong for the pickaxe** (page line 8). Picture 3 shows 4 metal, 2 sticks and 1 machine part. That is the price in SYS-GEAR-1, marked approved there. The director's yes covers the machine part (park add 81).
7. **The bench price has two sources.** The build asks for 4 thin dead wood, as drawn. SYS-GEAR-1 says 12 sticks and "in the game". This is an old open question to the Lead. The page should say which one it follows.
8. **Picture 3 does not say that things and prices are examples.** Pictures 1 and 2 do.

## Your three questions

1. **Facts:** all hold but "no named drops" (finding 5).
   - One press of F at the built bench makes the clothes.
   - The coat gives 3 degrees and the clothes 6. The clothes take 3 cloth with the coat on.
   - The bench takes 4 pieces of thin dead wood.
   - Dead machines lie 8 s and then are gone. They sink in the last 2 of those 8 s, so "sink away after 8 s" should be "are gone after 8 s".
   - The darkening of 0.70 matches the code: a black layer of 0.55.
2. **Bench B:** clear. The picture and the page both call it a proposal that changes a locked panel. Bench A has the same panel, place and card as UI-BENCH-3.
3. **Examples:** clear on picture 6 for the numbers. Pictures 1 and 2 say "examples". That the list comes from an unapproved page stands only on the page. That is enough if the page goes with the pictures.

## Holds up

- Ten things on the bench, all from SYS-GEAR-1.
- Blue for rare, white for normal, two cuts for rare: as UI-DROP-1.
- Only gear has a name, F stands on one thing, ammo and scrap are teal.
- No gloves, scarf or goggles, and no red for what he lacks.
- 5 cloth less 3 is 2, and 8 and 24 sticks make 32.

## Not proved

- The heap in fog or at night, as the page says itself.
- "Walks away" and "a thing is made" are words only, as the page says itself.

## For the Lead

- Question 1 on the page asks the director again about a panel he has locked. Whether to ask it is yours.
- Which bench price is the game's: 4 thin dead wood or 12 sticks?
