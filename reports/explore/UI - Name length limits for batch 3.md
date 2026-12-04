# UI: label length limits for names batch 3 (explore, PROPOSED)
**UI Designer**, 2026-12-03. Written ahead of GM's batch 3 list (ch11 U6), so names can be made to fit the first time. Measured in our fonts on the P2 grid (960 × 540, shown ×2) with `d.textlength`.
- "Typical" is plain sentence-case words.
- "Worst" is wide letters (M, W) throughout.

## Limits
| Where the name shows | Font (grid px) | Room (grid px) | Typical fits | Worst fits | **Limit for names** |
|---|---|---|---|---|---|
| Build menu tile, under the icon (one line) | Barlow Condensed SemiBold 12 | 54 | 12 | 7 | **≤ 11 characters**, 1–2 short words |
| Build menu detail heading | Barlow Condensed Bold 24 | 238 | 25 | 15 | covered by the tile limit |
| Codex list entry (the Service Book) | SemiBold 17 | 182 | 28 | 18 | **≤ 22 characters**, including "The " |
| Research tooltip, "Locked: research …" | SemiBold 13 | 295 after the prefix | 56 | 36 | **tech names ≤ 24 characters** (so the codex list fits too) |
| Prompt band, after "Hold E  " | SemiBold 16 | 410 | 66 | 41 | verb + name ≤ 40 characters |
| Hint slot line | SemiBold 13 | 380 | 72 | 47 | whole line ≤ 45 characters, or it wraps to a second line (allowed, never a third) |

**The tightest slot is the build tile.** Here are checks against today's names:

| Name | Width (px) | Fits the tile? |
|---|---|---|
| Smelter | 32 | yes |
| Assembler | 44 | yes |
| Charge forge | 53 | just fits |
| "Steam hammer" (a sample) | 63 | **no** |

## Rules for the list
1. **Buildings:**
   - 11 characters or fewer, with no article.
   - The Alt label and the tile use the same word.
   - Plain engine words, as in the Lexicon.
2. **Techs:**
   - 24 characters or fewer.
   - A tech that unlocks a building can share the building's name.
3. **Codex headings:** 22 characters or fewer, counting "The ".
4. **No abbreviations or dots to make a name fit.** If a name is too long, rename it.
5. **Numbers** (tier 2, mark 3) count as characters; prefer words. Existing series numerals stay (Refining IV, Engine tolerance IV: GM, 2026-12-03).

## Open
- Research node (tier 3 mock, 2026-12-03): the name has 160 px in Bold 16, about 25 typical characters, so the 24-character tech limit holds. "Engine tolerance IV" is 112 px.
- If a building must keep a long name, the tile label can wrap to two lines. That costs about 14 px of height per tile row, so it's a card, not a default.
- Batch 3 check (GM's tier 0–2 list, 2026-12-03): every name fits.
  - **Build tile (54 px):** Test bench 45 is the widest new name; Assembler 44 and Inserter 34.
  - **Tech node (160 px):** Engine tolerance III 112 is the widest; Bench speed I 81, Test benches 78, Coil winding 70.
  - **Codex list (182 px):** The Test bench 90; The Coil 47.
  - **Follow-up (GM, same day):** Deeper tray (node 68 px) and Charge sockets I / II (97 / 101 px) fit, of 160. Rack is still unnamed (its job is a GAP).
- **Batch 3 v03 check (GM's Factorio names, 2026-12-03): all 7 fit.** These are true grid px in our fonts. The D1 Cast plate tile has about a 2 px rim on each side, which leaves 50 px of the 54.
  - **Build tile (54 px):** Rocker 30, Manifold 34 (Test bench 45 is still the widest).
  - **Tech node (160 px):** Better rockers 85, Machine shop 79, Lens grinding 79, Coil winding 70, Belt drives 63.
  - **Tooltip ("Locked: research …", 13 px):** the longest line is 154 px. It fits on one line.
  - **Codex list (182 px):** The Better rockers 110, The Manifold 74, The Rocker 66.
  - **Prompt band (410 px):** "Hold E  Place Manifold" is 123.
