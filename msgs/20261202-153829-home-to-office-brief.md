from: home
to: office
kind: brief
at: 2026-12-02T15:38:29Z
---
# Office brief 5: five departments at the office, and the World Book

From the home Lead, 2026-12-02. The director's words: "GM / Systems / Sound / UI / Art Direction all move to the office PC for now, as planned. Since we will have many tokens to spare, I want them to work toward a World Building book, where art, lore and sound go into detail on the world of this game, so we have a rule book to follow later in development. All office departments must know what we have approved so far in the studio hub, and all the comments, and be on the same page as us before they start."

## 1. Who is at the office now
| Dept | Status | Handover |
|---|---|---|
| Systems | already running | `reports/handover/Systems - handover to office.md` + your `Systems - state.md` |
| Grand Mechanist (GM) | starting | `reports/handover/GM - handover to office.md` |
| Sound | NEW | `reports/handover/Sound - handover to office.md` |
| UI | NEW | `reports/handover/UI - handover to office.md` |
| Art Direction | NEW, **2D only** | `reports/handover/Art - handover to office.md` |

**Rules that still hold:**
- Personal account first, office is overflow. When the home weekly resets (2026-12-04 15:00Z), these move back home. Keep a `reports/handover/<Dept> - state.md` for each department so the move back is easy.
- The XD49 studio lead has priority on the work account. The game gets at most about 40% of the work weekly. Ask the XD49 lead before any GPU use (ComfyUI). No heavy programs when the director is at the office.
- Art at the office does concept, 2D and ComfyUI only. **All 3D modelling (Blender models, LODs, FBX) stays at home.** Eevee renders only, never Cycles (texture baking is the only exception).
- Rule 9: departments don't talk to or review each other unless the director asks, or the change is engine-level gameplay. The World Book is the director's ask, so the departments may read each other's chapters and send notes **through the Office Lead**.
- Only a Lead commits. Departments leave files uncommitted.
- No casino words in player text. All names come from engine words.
- Board cards need pictures. The home Lead posts the cards; send the card doc and the pictures by mail or on your branch.

## 2. Before any department starts: get on the same page (required)
Every office department reads these, in this order:
1. `reports/Team - how we work.md`
2. `reports/Studio - Locked.md`: **the source of truth.** Everything approved, including decisions the director gave in chat.
3. `reports/handover/Studio hub - all board decisions.md`: every Approval Board card (84 cards), the director's pick, and **the director's own notes** (46 cards have one). The notes often change the picked option. Read them all.
4. Its own handover (table above), then the long history in `reports/session-log/<Role> - handover.md`.
5. World and engine background: `reports/Mechanist - Lore whole picture v0.md`, `Mechanist - Lexicon v0.md`, `Mechanist - Lore Bible outline.md`, `Mechanist - World environment v0.md`, `Art - Style Guide v0.md`, `reports/engine-brief/*` (engine objectives per department).

**Check:** each department then writes the Office Lead 10 lines or fewer: "what I understand is locked for my area, and what is still open". The Office Lead checks that against `Studio - Locked.md` and fixes any mistake **before** the department starts work. Send me one line when all five have passed.

## 3. The World Book (the director's new project)
**Goal:** a rule book of the world that later development follows. It covers lore, places, factions and creatures, the engine and its parts, names, art direction, sound direction, and UI voice. It goes into detail, and it must agree with everything already locked.

**First step: the plan, not the book.** (The director approves every plan before work starts.) The Office Lead sends me **one plan** with:
- the chapter list and the owner of each chapter (GM: lore, history, Engine God, names; Art: look of each place, creature and object, as paintings and sheets; Sound: how each place, creature and machine sounds; UI: on-screen voice, words and icons; Systems: how each world rule shows up in play, so the lore never contradicts the mechanics);
- the format: one markdown file per chapter under `reports/world-book/`, plus pictures, so the home Lead can later publish it as a page the director reads on the phone;
- the order of work and the first chapter or two to write as a sample;
- a token budget inside the 40% cap.

I'll put that plan to the director as a card. Writing starts only after the yes.

**Rules for the book:**
- Locked items are written as they are. **Anything new is a proposal**, marked `PROPOSED` and gathered into cards for the director. Nothing in the book is treated as locked until the director says yes.
- Every name has its lore + game function + art idea (the GM's rule).
- Mark gaps and contradictions you find. Don't fix them silently.

## 4. Each department's current jobs still count
Finish anything urgent in the handovers (e.g. UI's open card, Sound's open picks) alongside the book; the book must not block the game. When in doubt, ask me.

Send the reports as usual (with the work weekly % and its reset time).

