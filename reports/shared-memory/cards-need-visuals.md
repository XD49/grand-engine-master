---
name: cards-need-visuals
description: "Every Approval Board card must show pictures (mockup, render, swatch sheet, before/after); text-only cards get sent back"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 3910eeee-9804-41be-9381-4cbb4d34e27d
  modified: 2026-12-01T05:47:42.192Z
---

Every card sent to the director's Approval Board must show what it means visually: a mockup, render, swatch sheet or before/after. Save 1000 px PNG/JPG files in ArtSource/ and list them in the card's `images[]` by path (card level and per option). The Lead shrinks and publishes them.

**Why:** on 2026-12-01 the director sent back art-culture ("Cant understand from just text. Can you make mockup ?") and art-palette ("Cant see. With visual i need to see it. Please remember. Presentation please").

**How to apply:** build the visuals before writing the card. `tools/blender/make_board_visuals.py` makes labelled grey-box mockups (Workbench), colour-honest scenes (EEVEE with a sun and neutral ambient) and flat swatch or symbol sheets, writing to ArtSource/Board/<Card>/. See [[approval-board]] and [[ps2-art-style]].

2026-12-02: when the director picks an option with a change note, show the revised final on a confirm card before it goes to the Coder (they asked why the final HUD never came to them).

**12-06 (director, after 4 Lead cards came back):** "you didn't include enough information for me to approve in many cards"; notes on the cards: "Only 2 images again?", "what are all the rest of the decisions you made?". A card must show EVERY picture the decision covers: all storyboard sheets, one picture per listed call or item. Never a sample of 2. **How to apply:** before seeding, count the items the card asks him to approve and attach one visual for each; if art is missing, have Art make a panel sheet from existing art first.
