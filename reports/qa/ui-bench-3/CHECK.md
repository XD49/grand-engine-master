# Check: BUILD-BENCH-3, the repairs

**PASS.** All three notes are answered.

Checked at `88f5e5dbd`: the page's changes. Newest park note: add 171.

- The magazine goes into the pack, 6 to a place, and the page tells the coder to leave it out until it is a pack item.
- Every other place in the code that uses the list is named, with the five tests.
- The 5 m and the click with the gun up are marked as not seen by the director.

## Older check

# Check: BUILD-BENCH-3, the build page for the bench

**PASS WITH NOTES.** The page follows what the director approved, but note 1 goes against a newer decision. Settle it before a coder starts.

Checked at `5b440559e`: the page, both pictures, the 21 sprites, and the code it names on `survival/hud-sleeper-1` (`3d7343f1c`). Newest park note: add 171.

1. **The magazine row uses the old limit of 6.** The page says: "His spares, the number goes up by one", and with 6 spare "it lies on the bench". The director decided on 25 December that magazines live in the pack and stack, "as many as the stack can take", with no cap (`magazines-in-the-pack`). So it goes into the pack, and only a full pack leaves it on the bench. The game still has the old counter. The page should say which of the two the coder builds against. The row comes from SYS-PRICE-1, which is older than the decision.
2. **The list of code changes is too short.** The page removes `ListShown` and `BenchList()` in `LoopCraft` and `InventoryView`. They are also read in `LoopInventory.cs` (lines 121, 518, 588, 634), `LoopRig.cs`, `WorldHud.cs`, and five test files, among them `LoopFixPlay.cs` and `LoopPlay.cs`. Those tests press F at the bench and look for the list, so they need new steps.
3. **Two rows have no "(mine)", but were not asked of the director.** 5 m for all materials is Systems' number (SYS-PRICE-1). "With the gun up to his eye it still fires" is called "my proposal" in UI-BENCH-1.

**Holds up:**
- Bench on the right, and a click on the picture makes it with no button, as approved (add 168).
- Reach 2.8 m, 1.5 m more to walk away, logs within 4.5 m, clothes made at once by F, and the mouse freed only for the sledge: all as the code says.
- The sprite sizes fit the page: 456 wide with 24 of shadow on each side.
- The four prices in the pictures are those of SYS-PRICE-1. The page says the clothes' price is not settled.
- That nothing was tried in Unity stands first.

**Not proved:** the look in the game, and any screen that is not 16:9.

## Older check

# Check: UI-BENCH-3, after the corrections

**PASS.** All six notes are answered.

Checked at `81d5d2282`: the page's changes. I did not open the pictures again.

- The card over the right end of the bench is named. The approved answers of UI-BENCH-1 stay, and the page says so.
- "No tabs up to 18 things" is marked as the UI Designer's own rule, against the order. The three seconds and the two middle columns are marked as guess and own judgement.
- The first con says that the panel is not in the game.

**For the Lead:** the order asked for tabs, and the first play would show none. The page says so, but it is not one of its two questions to the director.

**Not proved:** anything in the game.

---

## Older check

### Check: UI-BENCH-3, the bench as pictures in tabs

**PASS WITH NOTES.** It does what the director asked for: pictures in tabs, more on pointing, and the three games looked at.

Checked at `50c333e60`. It is the Lead's order "UI-BENCH-2" of 24 December.

1. **"The bench stays free" is not what the picture shows.** The table says so for layout 1. In `3_right_late_1080p.png` the card covers the right end of the bench, and in `2_right_10_1080p.png` too. Only the general con "covers a part of the world" hints at it.
2. **Four approved answers are not on the page:** the click belongs to the bench, the worn coat counts, wood and metal near by count, and walking away closes it. He said yes to UI-BENCH-1's questions. The page should say in one line that all of it stays except the button.
3. **It is unclear what is replaced.** The first line says it replaces the page with 10 and 20 rows. That is UI-BENCH-2, not UI-BENCH-1.
4. **No tabs up to 18 things is your rule.** He asked for tabs. The first play will show none, and the page does not ask him.
5. **"3 s" stands on every card,** also on "heavy gun 2". Only the magazine's 3 s came from Systems. UI-BENCH-1 said so, this page does not.
6. **What Minecraft, Factorio and Subnautica are like "at 10 things" has no source.** The pages linked describe the menus, and nobody played them. Please mark that row as your own judgement.

**Keeps his yes:** right edge, one click, 3 s, a second click stops it. The wide button is dropped, and the page says so and asks.

**Holds up:** every whole screen says "mock-up" on it. No key is shown that the game does not have. The price of the pickaxe agrees with SYS-PRICE-1 (4 metal, 2 sticks, 1 machine part), and so does the magazine's. The page says that 143 things are examples.

**Not proved:** the contrast numbers, and the web research, which I did not read again.
