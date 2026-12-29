---
name: charger-ignores-snow-packs-it
description: 29 Dec DECIDED - the charger is never slowed by snow, but it packs the snow it runs through, leaving a trail the player can use
metadata:
  type: project
---

29 Dec 2026, director's words: "I think charger movement is not affected by snow. However it pack the snow for us too. So it shows that charger is so strong snow doesnt effected it"

- Charger speed: snow share stays 0 (row enemy.charger_snow_share). Not a question to reopen in the ENEMIES step.
- NEW: the charger packs the snow along its path, in the one snow layer, like the player's own trail ([[trail-packs-each-pass]]), and stronger. The packed lane is usable by the player (and by the swarm, since they price ground by the same call).

**Why:** the trail it leaves is how the player SEES its strength; a systemic effect, not text.
**How to apply:** build it as "any mover packs snow by its row" (weight/feet), not a charger special ([[build-systems-properly-once]]). Lead's reading, not his words: swarm machines may pack lightly by the same rule; ask before making that visible.

**29 Dec, ice blue glow (office, enemy.ice_blue_glow OFF):** director DECIDED the sleeper core he carries on his back stays warm, not blue ("yes, the carry core stay warm as you rule"). He wants screenshots before judging whether it is the right blue; whether a bite can still be seen coming he judges in play.
