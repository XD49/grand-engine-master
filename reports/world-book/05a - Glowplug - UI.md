# World Book 5a: the Glowplug, UI cross-check (+ chapter 1 words)
**UI Designer**, 2026-12-02. This checks GM's sample chapters `01 - The world in one page.md` §6 and `05a - Glowplug (sample entry).md` §7 (wt-gm, uncommitted). The checks are against `Studio - Locked.md` and the HUD v1 build spec (locked through ui-hud-v1-final).
Tags as in the book: Locked / PROPOSED / GAP.

## 1. Does the raid banner show? **No.**
- **Locked:** no wave text, and raids must feel natural, not like a game announcing "wave 2" (sys-first-raid). The Blow-by HUD beats are in the HUD v1 spec, §6:
  - far: the Noise ring glows and thin haze builds on that screen edge;
  - near: thicker haze and **"H  To arms"** in the prompt band;
  - here: spiked red markers.
  - "No text other than the prompt."
- "RAID! 6 Siphons and 2 Glowplugs out of the Cold Smoke, south side" breaks this three ways. It is a banner, the count turns the raid into a wave tally, and "south side" says what the haze already shows.
- **The line can live on as lore.** A codex or World Book sentence is fine: "Siphons come out of the Cold Smoke with their Glowplugs." It just never goes on the HUD.
- **For the book:** in §7, write the raid line as *"No banner (Locked: HUD v1 §6 Blow-by beats)"*, and close GAP 4.

## 2. First-sight hint (PROPOSED wording)
- **Where it goes:** the tutorial hint slot under the objective line (HUD v1 §2, row 1c). That is L4, 18 px, at most 2 lines, shown for 1.5 s + 0.3 s per word (at least 3 s). It shows once, after the first pounce hit, as the GM wrote.
- **Wording:** **"Glowplugs hunt you. When a head glows, dash aside [dash key]."**
  - No capitals for shouting. Hierarchy and colour carry the stress; L4 hints are sentence case.
  - "Dash aside" names the move the player has. "Dodge" isn't a control we have.
  - The key cap uses the real dash binding, drawn the same way as the prompt band key caps.
- **Optional second hint, PROPOSED:** once only, after the first pounce the player dodges: **"It's stuck. Shoot now."** This teaches the 1.5 s stuck window. Keep it only if playtests show players miss that window.

## 3. Off-screen marker
- **Locked:** every enemy marker is the same **spiked 4-point star in danger red**, over the raider or at the screen edge. Art's fix 2 set this, and it is in HUD v1 §4. A separate "red head icon" per enemy type is not in the spec. It would also make the screen edge busy during a swarm.
- **PROPOSED instead:** the Glowplug uses the same spike. **During its 0.5 s tell, its edge spike flares white-heat `#FFD98A` and grows 1.3×**, timed with the hiss. That way the tell reads off-screen too: you hear it, the spike flares, you dash. It adds nothing new to learn, and red stays the danger colour.
- It still works with the live knobs: up to 2 may pounce, 0.35 s apart, so each spike flares on its own beat. The hint says "a head" for the same reason.
- The Power Stroke charge from a kill (0.03) is shown only by the bars filling (HUD v1 §4). No "+" number pops up, matching the "visual only, not healing" note.
- This needs a director card if wanted. Until then, Glowplugs use the plain spike.

## 4. Chapter 1, §6: on-screen words
- **Siphon, Glowplug, Knocker, the Cold Smoke:** plain and casino-free. OK.
- **Noise:** OK as a word. On the HUD it is only the ring with no number; the number is in F12 debug (HUD v1 §2). So "Noise" appears in tech and codex text, not on the HUD.
- **"wave / lull (never surge)" needs fixing:**
  - **"wave" is never on screen** (Locked, sys-first-raid). It appears only in F12 debug and in code. The fight lessons teach by waves, but the player never reads the word.
  - **"lull" is not an on-screen word.** The M1 moment for the end of a raid is **"Quiet again"** ("Quiet again. Lost: …", HUD v1 §6). Use that.
  - **"Surge" IS an on-screen word, but it means the hand-mining burst ("SURGE!", the old jackpot word, approved 11-30).** So the rule is right but the reason is missing: raids are never called a "surge" on screen, *because* "Surge" already means the hand-mining burst. "Surges and rests" (sys-pressure) stays a design word.
  - Suggested line: *"On screen: Siphon, Glowplug, Knocker, Noise (codex), the Cold Smoke, 'Quiet again'. Never on screen: wave, lull, raid counts; 'surge' only for the hand-mining burst."*
- **§2, the story:** "crank, feed, shift, ship" and "redline" are plain engine words, and "ship" is the approved word for cash-out. Nothing reads like a casino.
- **P1-1 opening line:** plain, and it works as on-screen text (title card or loading line). No UI objection.

## 5. GAP for UI
- **"RAID!" as a word:** "raid" is used everywhere in the design but never locked as player text. With no banner, the HUD doesn't need it now. If a later screen does (codex, stats), the GM names it in an engine word or approves "raid".
