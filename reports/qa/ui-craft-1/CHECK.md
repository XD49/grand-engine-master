# Check: UI-CRAFT-1, crafting, gear, a found coat, loot on a heap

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
