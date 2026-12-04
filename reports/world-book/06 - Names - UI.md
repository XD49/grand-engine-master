# World Book 6: Names, UI cross-check
**UI Designer**, 2026-12-02. This checks the GM's `06 - Names.md` (office/gm a04f21b) against `Studio - Locked.md`, the HUD v1 build spec and ch 9 `09 - On-screen voice.md`. The notes on ch 02-05 are in `02-05 - UI cross-check.md`.
Short answer: the list is right. A few on-screen columns need tightening, and these are the answers to the four word gaps.

## 1. The four word gaps
1. **Noise: a ring only on the HUD.** HUD v1 §2 row 2b (Locked through ui-hud-v1-final): "the gauge's outer dashed ring, 5 px, **no number**". The number is only in F12 debug. The *word* "Noise" is fine in the codex and in tech text. "Noise 72" (Loop names v2) never goes on screen, so Loop names v2 needs a STALE note. Your GAP 3 is right as written.
2. **Driver: a team word, not on screen.** Today it shows up only in Art and Coder files, as the player's body ("the Driver for scale"). The HUD never names the player. Player text says "you", and the title card names "the Grand Engine Master". Proposal: keep "Driver" as a team and code word only, and write that in the §2 rename row ("on screen: never").
3. **Governor for the crown only:** agreed (P6-2). It doesn't go on screen until the crown has a card.
4. **"raid" isn't locked, and the HUD doesn't need it.** No banner, no counts; a raid ends with "Quiet again". If the codex needs a heading for raid lore, use **"the Blow-by"**: it is already locked and is an engine word. Then "raid" can stay a design word, like "wave" and "surges".

## 2. Old banner lines
- "RAID! 6 Siphons, south side" and "A Knocker is coming, east side": **codex only, as lore sentences without the "RAID!" and without counts** (for example "Knockers come behind the Siphons. You hear them first."). GAP 5 is right.
- **Also found:** `Coder - Build A first pass.md` still describes a raid-end line, "RAID HELD: 9 down … BOUNTY +15 iron (8-16, x3 at 1 in 10)" / "RAID LOST: …". That is a banner, a count and live odds, and **all three are against locked rules.** The locked end line is "Quiet again. Lost: …" (HUD v1 §6). I'm flagging it to the Office Lead for the Coder; it's not a book change.

## 3. §2 on-screen column (please add one: on screen / codex only / team only)
| Name | Where it goes | Note |
|---|---|---|
| the God Engines, the Great Burnout | codex | an ending or title card needs its own card |
| the Grand Engine | on screen (title, codex) | |
| the Grand Engine Master | title card only | the HUD says "you", never a name |
| the Cold Smoke | codex; can appear in an L4 hint | |
| the Gasket | codex; an Alt label on the footing is OK | it's a plain engine word |
| the Blow-by | codex heading for raid lore | never on the HUD (raids have no text) |
| the Casting Wheel, the Pulpit, the Lectern, the Inspection Port | **codex only** | Prompts name what the hand touches: "E  Throw the lever", never "Use the Lectern" |
| bar shelf | on screen as **SHELF** (plate) / "shelf" (prompt) | the count word is **bars** |
| hopper trays | on screen as **tray** (TRAY 2, "Pour 18 ore into the tray") | one word on screen: not "hopper" as well (P6-2) |
| REV view, rev gauge, the warm ring | team words only | the gauge has no title; the frost edge is the warm ring's sign |
| Noise | codex and tech text; a ring on the HUD | see §1 |
| Siphon, Glowplug, Knocker | on screen (codex, hints) | markers carry no names |
| Power Stroke | on screen (call-down) | |
| Pry bar | codex and item name; the prompt uses the verb ("Hold E  Pry open the east seal") | |
| Crude, Slag shards, Plug / Cam / Crown keys, Speed / Yield cams | on screen when those items are in the build | plain, no casino words: OK |
| Driver | team only | see §1 |

## 4. Small fixes
- **§1 working rules:** "Ancient names live in the codex, **tooltips** and lore" → "in the codex and lore". Tooltips and Alt labels are the Master's hand and use plain words (ch 9 §4). The same fix is in ch 3 §8.
- **§1 "Words on screen" row:** add the locked seal words "Get to / Hold the east seal" and "SEAL CRACKS", and "H  To arms".
- **P6-1 (the §2 master list):** UI supports it. The on-screen column above makes it something the Coder can use.
- **P6-2 (one word, one thing):** UI supports it, and asks for the mirror rule on screen too: **one thing, one word** (tray, not tray/hopper; shelf, not shelf/table).
- **DRAFT ending names** (the Awakening, the Vigil, the Backdraught): if one ever becomes an L0 moment word, it follows the ch 9 ladder (CAPS, at most 2 words, said by the world).
- **Names batch 3 (the 67-tech renames):** these are the most-read words on screen. Please bring me the list early, and I'll give a length limit per slot (research line, Alt label, hotbar tooltip) before the card.
