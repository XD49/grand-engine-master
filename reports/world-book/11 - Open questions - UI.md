# World Book 11: Open questions, UI answers
**UI Designer**, 2026-12-02. These answer the UI rows in the GM's `11 - Open questions.md` (office/gm cdf776e), plus three rows elsewhere that touch the screen (C2, C4, S7). As ch 11 says, a "Rec" is advice; anything new goes on a card with mockups.

## UI rows (§4)
| # | UI answer |
|---|---|
| U1 "can't build" ghost | Agreed as written. It goes on the **UI card "World Book HUD items"** (with U2), with a mockup: a blocked ghost in cold `#9CC8F0` with a frost-edge outline, and the Gasket footing ghost buildable past the frost line. It becomes a HUD v1 spec line only after the director's yes. |
| U2 hints + Glowplug spike flare | One card, as recommended. It also carries **the same flare for the Knocker's charge** (one rule: an enemy committing to an attack on you flares white-heat, 1.3×). The Knocker flare needs C4's charge-tell knob to fire on. |
| U3 glyph objective mark + C-script on HUD dials | **Already on the director's H1/H2/H3 card** (ch 9 §5, pushed office/ui ad4591c). The ch 2 §3 "C-script on our HUD dials" is H2's 16-tick ring, so one answer settles both. No separate card. |
| U4 L0 words for meltdown and cracked | Agreed: after C1. Then a card with 2-4 options (CAPS, at most 2 words, said by the world, never "GAME OVER"); the GM gives the wording, UI the mockup. Nothing on screen until then. |
| U5 ch 6 on-screen column | OK, the GM merges it next pass. I'll re-check it then. |
| U6 batch 3 list | OK. When the list comes, I'll send back a length limit per slot (research line, Alt label, hotbar tooltip) measured in the approved fonts. |

## Rows elsewhere that touch the screen
- **C2, the breach line: partly decided.** Home decided (2026-12-02, via the Office Lead) that the breach banner was not locked; it becomes the quiet line **"East side open."** and is queued for Coder 1. Please mark that in C2.
  - **The nest twin** (`Nest.cs`, "NEST DESTROYED   BOUNTY +n ore  x3!") should get the same treatment: PROPOSED **"Nest cleared."** in sentence case, with no number and no "!". The ore drops where the nest stood as a visible pile, like the shelf.
  - The x3 roll itself stays the director's call. Either way, **the odds never appear on screen** (Locked: no live odds).
- **C4, Knocker charge tell:** UI needs the same knob as an event, so the spike flare (U2) and Sound's 3 knocks fire together.
- **S7, the good ship's 40 s factory lift tell:** **the world shows it first** (ch 9 §7). The belts visibly quicken and run warm (Art); Sound adds its layer. On the HUD, at most one PROPOSED thin white-heat arc on the gauge rim that drains over the 40 s, with no number and no word. That goes on a later card with options, not on the U1/U2 card.

## Nothing else in ch 11 changes a UI rule
The closed list in §7 (Noise as a ring, no Driver, two reds, the RevGauge exception, "Quiet again") matches ch 9.
