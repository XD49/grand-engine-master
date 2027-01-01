---
name: selling-cuts-and-tax
description: 12-20 talk on store cut, engine/asset fees and Thai income tax if the game is sold; plan numbers as fully taxed in Thailand
metadata:
  type: project
---

12-20: director asked what share of revenue goes to others if the game is sold now, and about Thai income tax. He said "Ok" to the Lead's position below.

- Lead's answer (from memory, not verified that day): Steam 30% (25% above $10M, 20% above $50M); Unity no revenue share (Pro seats once revenue/funding passes $200k in 12 months); Mixamo free for commercial use; Steam $100 listing fee.
- Position accepted: plan the game's numbers as if the income is fully taxed in Thailand; an accountant decides person vs company and the US withholding credit before the store page goes live.
- He has past experience with music distribution paid via Payoneer abroad and believed no Thai tax applied; the Lead told him that is risky since the 2024 rule change.

**Why:** money planning for the game must not assume untaxed income.
**How to apply:** when revenue, pricing or budget comes up, use after-store, after-tax numbers. Two licences are still unchecked and could block selling: which Tripo plan made the kept models, and the base body mesh licence. Offer to check them; not yet asked for.

**27 Dec:** MIXAMO licence also unchecked: nobody has read Adobe's full terms (Coder 5 read only the first line; Checker note in reports/qa/swim-clips-1/CHECK.md). Covers every Mixamo clip in the game. To settle before the game is sold.

**1 Jan 2027, licences READ by the Lead (director asked if the base model is allowed in the commercial game):**
- BASE MESH (CGTrader, hikkigami890): the model page shows "Royalty Free License (no AI)". CGTrader terms 21A/21B read in full: use in a sold game is allowed as "Incorporated Product" (inside the game's own format, shown in play); modify + derivative works allowed; must take commercially reasonable measures so players cannot get the model out (Unity's packed build counts as a proprietary resource file, Lead's reading); never pass on the downloaded files; no credit demanded by the terms (SOURCE.md says credit the author, keep doing it). NO AI = not for machine learning or training of neural networks incl. generative AI. OPEN RISK (Lead's, not a lawyer's): never feed this mesh or renders of it into Tripo, image generators or any AI model; whether AI agents editing it by Blender scripts counts is a grey area for a lawyer before selling. Terms can change; re-read before release.
- MIXAMO: Adobe's FAQ says characters and animations are royalty free for personal, commercial and non-profit projects. Full Adobe terms still not read.
- Still unchecked: which Tripo plan made any kept model.
