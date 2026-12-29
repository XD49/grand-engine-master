---
name: approval-board
description: "Director's Approval Board v2 (made 12-24): artifact with decision cards (approve/revise/discard/hold), zoomable pictures, all media, and a Studio tab of department status"
metadata:
  node_type: memory
  type: reference
  originSessionId: a1ad31e0-f544-499d-bc64-9eb1717f682b
  modified: 2026-12-23T21:29:48.800Z
---

**New board, made 2026-12-24 on the director's request** ("start new Approval Board… all department status and zoomable picture… approve / revise / discard / hold… support all kind of media… Dont need to use the old one"). It replaces the old board (AvbqHcKtgsFCEREF2atYXv, studio-board/approval-board.html) and, by my reading, the Ultimate Board Sheet route for GE cards ([[ultimate-board-sheet]]); he did not name the Sheet, ask if it matters.

- URL https://claude.ai/artifact/CkCdET6ZBkZ8vv3gSPWPjL, slug `5f1cabdc-d3b1-42cd-8bc7-0612290f48f7`, private to him. Source: `studio-board/board2/index.html` (+ `img/ snd/ vid/ mdl/` beside it, not in git). Republish with publish_files (slug + base_version); new media files go in the same call. Capability `db:{}` declared.
- The browser pane is not signed in, so I cannot see the live page; nobody but him has seen it render (script only syntax-checked).

**Cards** = db collection `cards`, one doc per decision (db_write `set`; later edits need ifVersion):
- dept (display text), order, status `open|approved|revise|discard|hold`, sha, title, question, cons[] (shown red, first), summary[], report
- images[{src:"img/x.png",caption}] (zoom viewer: pinch, drag, double-tap, buttons), audio[{src:"snd/x.wav|mp3",caption}], video[{src:"vid/x.mp4|webm"}], models[{src:"mdl/x.glb"}] (model-viewer, plain glb only), docs[{title,text}], links[{label,url https}]. File names: letters, digits, `_ . -` only.
- options[{id,label,tag,detail}] = pick one (Approve needs a pick); items[{q,pick}] = yes/no per question, default yes.
- The page writes status + answer{action, note, option, optionLabel, items["yes"|"no"], at}. Revise requires a note.

**Studio tab** = collection `depts` (name, order, state `working|waiting|blocked|idle`, job, next, last, blockedBy, at ms) + doc `status/usage` {percent, resets, checkedAt}. The Lead updates these when handing out or receiving work.

**Workflow:** read `cards` with db_list before saying anything is open; relay each answer (and note) to the department; revise → department fixes, card set back to `open`. [[cards-need-visuals]] still holds: every picture the decision covers, opened by the Lead first ([[look-before-sending-stills]]).

**12-24, director:** "I felt text overwhelmed in the approval board." Lead's fix: the page now shows only the question, the first 2 weak points, the pictures and short picks; the rest sits behind a "More detail" button (opens by itself for Read aloud). **How to apply when writing a card:** worst weak point FIRST, then the second worst; at most about 6 weak points in all; the first two must stand alone. One question per card where possible. Long history belongs in the report, not on the card.

**12-24, director:** "if the card need chain of approval... Please put those that need to be decide first on top please". Board now sorts by `order` with the gating cards first, and the page shows two optional card fields: `after` ("Decide first: ...") and `unlocks` ("Others wait on this: ..."). **How to apply:** every new card gets an `order` by its place in the chain (1 sleeper road; 2 cliff line; 3 first trip; 4-6 depend on the cliff; 7-10 depend on the first trip; 20+ independent home/fire; 30+ UI; 40+ vehicles) and an `after` line when it waits on another card.
