# Gaps: what is missing v01

**GM, 2026-12-03.** For the director's question: "what aspect of the games need to go into details more.. what is missing". This covers the whole game, not just lore. Sources: World Book ch1-11 (with ch11's open list), Systems' pacing and tier specs, Coder notes. **Nothing here is decided;** it is a map of the holes.

**Levels:** Locked = on the Locked list · Decided = picked on the board, not yet Locked · Draft = written, nobody has picked · Missing = not written at all.

## The whole game, area by area
| Area | How complete | What is missing or thin | Who fills it | Director pick? |
|---|---|---|---|---|
| **World** (the cold, heat is life, the gods) | Locked | The core truths are solid. Thin: what is worth exploring past Home (D11); the boiling river exception (D19). | GM, Art | D19 only |
| **Story and the Ancients** | Draft | The five ages are written, but **how the story is told** is not (D6: codex pages, an intro?). Open: the Ancients' own name (D2), why they pushed past the redline (D3), who the Siphons are (D4). No story beat for the ending at all. | GM (words), UI (codex), Sound (Burnout cue) | Yes: D4, D6 (D2, D3 have GM recs) |
| **The Grand Engine** | Decided | Parts, rite and names are set. Open: one engine voice or four (D1); does the crown spin (A8); two clocks, heat stages vs faces (S1). | Sound, Art, Systems | Yes: D1, S1 |
| **Places** | Draft | Regions are named but **not fitted to the 240 m map**. The barrier's form (D5), points of interest and the unfinished works are not drawn; the first nest's spot is still on the old ground (S8). The Warm Crater fuel has no phase (S6). | Level design, Art, Systems | Yes: D5 |
| **Creatures and raiders** | Decided (4 of 5), Draft (Seizer) | The Seizer's look is picked, but the refined sheet is open, its height needs a re-check, and its violet is unpicked (D17). No stage 1 models for the Siphon and Knocker (A15); the Knocker's model is in a test. **No enemies past the Seizer** (only "the Faults" family names). | Art, Systems, GM | Yes: Seizer sheet, D17 |
| **The player and the Master** | **Missing** (beyond one line) | The Master has no sheet (A16), no face or build, and no lore past "you are the Master". There is no "why him", no heat states (PROPOSED), no carry cap (S3), and no clear rule for being downed. The player is on screen all game. | Art (sheet), GM (lore), Systems (rules) | Yes: the look |
| **Factory and tiers** | Decided to tier 3; tier 4 direction only | Tiers 0-3 are named and specced. Tier 4 is "shafts now", **not yet specced as content**. Tier 5+ (trains, far outposts) is an idea only. Batch 3 names are open (Factorio check). The Rack has no job. Research pacing numbers are PROPOSED. | Systems, Coder, GM (names) | Yes: batch 3; later tier 5 |
| **The fight and call-downs** | Decided (names), Draft (feel) | Call-down names are decided, but their **unlock times use the old pacing**. The Knocker's charge has no tell (C4). The reward line is still a casino x3 roll in code (C2). Raid numbers wait on bot runs (S5). Playtest 1 said "enemies feel weak", and no fix has been checked in play yet. | Systems, Coder, Sound | C2 (x3 or flat) |
| **UI words** | Decided (mostly) | The look is D1 Cast plate, but D1's brass rivets clash with the brass rule, and nobody has said if D1 replaces H2. Missing: the "can't build here" line (U1), first-sight hints (U2), the meltdown or cracked words (U4). | UI | Yes: D1 vs H2 |
| **Sound** | Draft | The engine voice waits on D1. **The Sound sections in ch2-5 still say "pending".** Open: reward set A licence (D10), any life at Home (D13), the raid world tell card (A2). | Sound | D1, D10 |
| **The first hour** | Draft, in pieces | The pieces exist (crank start, first raid, first nest, the hour-3 seal), but there is **no single minute-by-minute script** that ties them with the hints, sounds and first-sight moments. The first sounds of the game (D7) are a rec only. | Systems (lead), GM, UI, Sound | Yes: sign the script |
| **The endgame** | **Missing** | Content ends ~280-300 min in, after tier 4 (Systems). **There is no ending**: no win, no last ignition, no crossing of the barrier, no reaching the far gods ("after the ending" is all ch2 says). There is no reason to play again either; the brainstorm ideas (streak, weekly seed, greed ending) were never picked. | Director, Systems, GM | **Yes, first** |
| **Failure and the mend** | Draft vs code | **CLOSED 12-04:** the code matches Locked: cracked to 0% stops all buildings until mended, and the run goes on (C1; `Shift.cs:149`). The mend action has no name. Meltdown words are missing (U4). | Coder, Systems, GM (name) | Yes: the mend's name |
| **The codex (Service Book)** | Draft | The rule is locked (lore lives in the codex), but **no codex page is written** (one page per age, creatures, places). Its screen name is PROPOSED. | GM (text), UI (layout) | Yes: the name |
| **Save and runs** | Draft | The save plan waits for approval (Coder). Not set: is it one long game or runs, and what carries over? | Coder, Systems | Yes: run or campaign |
| **Art pipeline** | Draft | Stage 1 models, the Master, Home's open-ground tiles (A18) and points of interest all need a GPU clearance. Stale old pictures carry retired names (A6). | Art | GPU clearances |

## Top 5 to tackle next
1. **The endgame and ending.** Tier 5+, the barrier, the far gods and the story's last beat all hang on it, and it changes what a "run" is. Director pick first, then Systems and GM draft options.
2. **The first hour, one script.** It is what the director plays every time. It also ties the hints, the first sounds and the "enemies feel weak" fix into one place to check. Systems lead, with GM, UI and Sound.
3. **The Master.** The player is on screen all game and has no sheet and almost no lore. Art makes the sheet; GM writes who he is and why he tends.
4. **Failure and the mend (C1). CLOSED 12-04:** the code does not end the run; it stops everything until mended, as Locked says (Systems, `Shift.cs:149`). This is the game's fail state, so it shapes the first hour and the endgame. Coder builds it; GM names the mend.
5. **D4, who the Siphons are.** It's a cheap director pick that unblocks the Siphon kit, the Seizer's lore, the codex creature pages and Sound's trace.

**Close behind:** D1 (one engine voice), tier 4 as content, and the codex pages.
