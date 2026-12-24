# Check: BUILD-PACK-3, the repairs

**PASS.** Both notes are answered.

Checked at `88f5e5dbd`: the page's changes. Newest park note: add 171.

- The clash between dropping and walk-over pickup is named, and the page says not to build both before the answer.
- Magazines have their limit of 6 in the stack, Shift + left and double left.

**For the Lead:** how do dropped things stay on the ground? The UI Designer's pick: what he dropped himself is taken with F only.

## Older check

# Check: BUILD-PACK-3, the build page for the clicks in the pack

**PASS WITH NOTES.** The two tables match the one the director approved. Two newer decisions are missing.

Checked at `5b440559e`: the page, UI-PACK-3, and the code it names on `survival/hud-sleeper-1` (`3d7343f1c`). Newest park note: add 171.

1. **Dropped things may jump straight back into the pack.** The page lets Q and a click outside drop things right before him, "as today". The director agreed on 25 December that materials and ammo are picked up by walking over them (`raid-fog-brute-drops`, add 159). Then he takes back what he just dropped at his next step. UI-PACK-3 still says a dropped thing lies there "until he takes it with F". The page must name this clash. Who settles it is the Lead's word.
2. **Magazines are not on the page.** They become a pack item, 6 to a place (`magazines-in-the-pack`). The only stack limit named is "50 sticks". Double left and Shift + left both need the limit of 6.

**Holds up:**
- Every click of the approved table is there, with the same meaning.
- Five things it says about today's code are right: right click takes the stack back, half is rounded up, half a stack on another thing goes back, a click on "by hand" makes the thing also with a stack on the mouse, and `Refused` has no listener in `WorldHud`.
- The keys 1 to 4 in `LoopGun` do not ask if the pack is open. In the crash world they are off anyway (`RifleOnly`), so there the fault does not show.
- The stop at 600, the slow walk and the box are named as missing.

**Not proved:** nobody has played these clicks.

## Older check

# Check: UI-PACK-3, after the corrections

**PASS.** All seven notes are answered.

Checked at `81d5d2282`: the page's changes and the three whole screens.

- "Played now" and "new screen" are two things now, each with its branch.
- Each screen names what is new in it: Shift + left, right click one by one, Q over a thing.
- Going past 500, Q over nothing, Q with a stack on the mouse and the box key are answered.
- The stop at 600 and the slow walk are marked as not built.

**Still for the Lead:** which pack is the game's, the one on `survival/sleeper-1` or Coder 6's?

**Not proved:** nobody played it. The page says so.

---

## Older check

### Check: UI-PACK-3, the pack's mouse and keys next to Minecraft

**SEND BACK.** The column "Today" is not the game the director plays, and three stills show keys that the game lacks without saying so.

Checked at `4bdf1dcf7`: the page, all sheets and stills, SYS-CARRY-1, and the pack code on three branches. I ran no Unity.

1. **"Today" is wrong for the play branch, `survival/sleeper-1`.** There the pack reads only the left button (`Loop/LoopInventory.cs` lines 547-553). There is no right click, no half, no take-back and no drop outside.
2. **Those clicks exist only on Coder 6's branch** (`claude/coder6-freeclimb-0f9443`, `Hud/World/WorldHud.cs` lines 138-141), and in the pack playground. So "The same" is not true for him in lines 22, 28 and 29. The page must name the branch.
3. **Stills 2, 3 and 4 do not say that their keys are not in the game.** Shift + left, one by one with right, and Q over a thing are new. The label says only "MOCK-UP, not a game screen" and "White key labels: for this page only". The rule (`fire-status-and-forecast`): "no mock-up may show a key or system the game does not have without a line saying so".
4. **Shift + left may go past 500, but SYS-CARRY-1 stops hold F at 500, "so he goes over only by choice".** The page (line 53) stops only at 600. It does not name this difference, or what happens over 500.
5. **The stop at 600 and the slow walk are not built in the world.** UI-PACK-1 says so. This page does not.
6. **Q is not fully answered.** The page does not say what Q does with the pack open and the mouse over nothing, or with a stack on the mouse. Today Q puts down what is in his arms, also with the pack open (`LoopInventory.cs` lines 90-92).
7. **SYS-CARRY-1's box has one key that puts away everything the box already holds.** The page moves "all of one kind" to Later and does not mention that key.

**My own miss:** UI-PACK-1 says "These clicks are in the code today". I passed over that in my UI-PACK-2 check. The same fault is there.

**Holds up:**
- 500 and 600, metal 20 and coal 5 agree with SYS-CARRY-1.
- 517 to 497 with 15 to 14 metal is right.
- Pick up, put down, fill up and swap with the left button are true on every branch.
- "By hand" on top is approved. The point from memory is marked.

**For the Lead:** which pack is the game's? The one on Coder 6's branch is not in the play branch.

**Not proved:** nobody played any of it. The page says so.
