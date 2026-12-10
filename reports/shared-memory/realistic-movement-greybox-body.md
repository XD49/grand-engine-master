---
name: realistic-movement-greybox-body
description: "12-10 director: movement in snow as realistic as possible for player/enemy/vehicle, gameplay comes from that; feel-check on a plain grey mannequin, not the masked character or capsule"
metadata:
  node_type: memory
  type: feedback
  originSessionId: fbdc3e53-c488-491d-a4bb-0098d222fd33
  modified: 2026-12-10T02:55:23.566Z
---

Director, 2026-12-10 (survival rebuild, see [[direction-v4-survival-first]]):
- Knee-deep snow slows player, enemies and vehicles. "Aim for being realistic as possible and create gameplay from that."
- For feel checks use a neutral grey-box character. The masked Tripo character ([[player-character-first-draft]]) has buggy animation and wonky hands and distracts; the capsule is equally bad.

- Later the same day: use the capsule first for the movement rules. Before committing to ANY animation workflow, explore the animation pipeline and find a method that looks right: every attempt so far looked wonky (this game's masked character; his earlier project "Detective Disaster" used Mixamo clips strapped onto our own 3D model, also bad). No mannequin download approved.

**Why:** he judges feel step by step; a distracting body spoils the check. Realism is the source of rules because he has never seen snow ([[director-never-seen-snow]]).

**How to apply:** movement rules (speed, effort by snow depth, slope, ice) are foundation; animation comes right after on a standard Humanoid rig so it moves to the final character. Draft brief: reports/Lead - S0-MOVE brief (DRAFT).md (not approved when written). Bring real-world numbers with every movement proposal.
