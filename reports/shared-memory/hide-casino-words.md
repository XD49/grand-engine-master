---
name: hide-casino-words
description: "Player-facing text never says casino words (jackpot, spin, pot, chips); design docs may, and every system is still designed as a casino mechanic"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 47bb8d65-1836-4434-bae2-1a5d56395a0e
  modified: 2026-11-30T08:26:36.643Z
---

Grand Engine is designed with casino mechanics everywhere (rolls, jackpots, progressive pot, near-honest odds), but the player never sees casino words. In-game text, HUD, banners and store copy use engine and world-building words. Design docs and plans can use casino terms for clarity.

**Why:** the director (2026-11-30) doesn't want the game to say outright that it is built to deliver dopamine; the appeal should come through the engine fiction.

**How to apply:** when writing any player-facing string, map casino terms through the glossary in `reports/Design - casino factory.md` (Words section). Keep odds honest and shown, just phrased in engine words. Flag any casino word you find in player text. Related: [[grand-engine-project]], [[plan-needs-approval]].
