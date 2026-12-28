# Check: UI-BENCH-1, making things at the bench

## Third check, at `c7fd078c6`

**PASS.** The sheet now says "My proposal, not decided" at both rules: the click belongs to the bench, and the worn coat counts for the clothes.


## Second check, `50c01d104`

**PASS WITH ONE NOTE.** All eight notes are answered. I read the page and the changed sheet texts.

1. **The two new rules are proposals on the page, but not on the sheet.**
   - The click belongs to the bench while "make" is up: the sheet states it as a rule.
   - The coat he wears counts: the sheet does not say it at all.
   - If only the sheet goes to the director, he cannot see that these are open.

Still the director's: one click or hold, list or pack row, "by hand" on top, and now these two rules.

## First check

**PASS WITH NOTES.** The four things you asked about mostly hold. The page says "lands in the pack" for things that cannot or do not go there, and it calls some prices decided that are Systems' numbers.

Checked at `4bd4c5c84`: the page, the sheet, the four whole screens and the script. I compared them with the bench code on Coder 6's branch (`dfbef6fb5`), SYS-WRECK-1 and SYS-CARRY-1. I ran no Unity.

1. **The sledge cannot land in the pack.** The table says every other thing "lands in the pack". The sledge is pulled, never packed. The game puts it 1.8 m beside the bench (`LoopCraft.MakeSledge`).
2. **The clothes do not say what happens to the coat he wears.**
   - Decided: he puts a dead man's coat on at once. So the coat is usually on his body, but the picture has it in the pack.
   - The page does not say if the worn coat counts for "a coat and 3 cloth".
   - Today the game puts the finished clothes on him at once. The page puts them in the pack and does not name that as a change.
3. **"Decided" is too strong for the two prices.** The director agreed to ammo as the first craft, and to the bench making the coat into full clothes. The memory says of the same list: "numbers are proposals to tune in play" (`wreck-finds-decisions`). So 45 rounds for 1 + 1, and 3 cloth, are Systems' numbers. Today the clothes in the game cost 3 cloth and no coat.
4. **The magazine has a second change that is not named.** SYS-WRECK-1 line 59: "The magazine lies on the bench until he takes it." The page sends it straight to the gun. It also does not say what happens at the limit. On the crash-site build he carries 6 spare magazines at most.
5. **The 3 s is Systems' number for ammo only.** The page uses it for all four things and does not say so.
6. **The pickaxe price is called a guess, but the page never gives it.** It is 4 metal and 2 sticks, and stands only in the script.
7. **The weight in the pictures is wrong.** It says 196 before and after. With 3 metal at 20 each it is about 262, and making a magazine takes about 20 off. I saw that you are already changing this; it is not committed yet.
8. **The page does not say what the click does with a weapon in his hand.** The left mouse also swings the axe and fires the gun.

Your four questions:
- **What you call decided:** clicking the bench, tools apart from building, and things near by are the director's own (11 and 16 Dec). He said about 4 to 5 m, so 5 m fits. For the prices see note 3.
- **The pickaxe price as your guess:** named, see note 6.
- **One click instead of the hold:** named as a change, on the page and on the sheet.
- **The approved pack is not changed:** right against UI-GRID-1, the same drawing code. One thing to know: the approved picture (UI-PSD-1 v4) had 20 places with "by hand" on the right. 40 places are decided. I found no yes for the new arrangement with "by hand" on top.

Holds up:
- The sledge costs 4 logs and 6 reeds in the game, and the bench shows a text box.
- The refused sound is in the game.
- Buried things count and light up, and wood in the fire's places does not count (11 Dec).
- The box at home is named as a proposal.
- Eight stand-in pictures: counted. About a third of the screen: I get 32%.
- UI-PACK-1 with 10 on the bar and 30 in the pack is right (23 Dec).

For the Lead:
- One click or hold, and list or pack row, are the director's choices.

Not proved: whether he notices a raid while the bench is open. The page names this con itself. Nothing here was played.
