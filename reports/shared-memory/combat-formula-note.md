---
name: combat-formula-note
description: 12-18 director's note for when combat starts: the X/(X+K) diminishing-returns shape used for armour and hit chance in well-known RPGs
metadata:
  type: reference
---

Director sent a screenshot (18 Dec) as a note "for later when we start combat mechanic". Not a decision.

The shape: percent = X / (X + K). X is the stat (armour, attack rating), K is a constant that sets how fast it flattens. Examples on the screenshot:
- Hit % = 2 x AR / (AR + DR) (attack rating vs defence rating).
- Damage taken = Damage x 100 / (100 + Armour).
- Reduction % = Armour / (Armour + 400 + 85 x Level) (K grows with level).

Properties (Lead's reading): never reaches 100%, each extra point is worth a little less, at X = K the result is 50%, and K is one tuning number; making K grow with enemy tier keeps old gear from staying strong.

**How to apply:** when combat design starts, bring this shape as the first candidate for armour, cold protection of clothing and hit/aim rules; could also fit insulation vs cold ([[cold-zero-rule]]). The saved picture: C:\Users\User\.claude\uploads\26302bd7-326b-494a-aaae-f592ccd27b61\6debed64-image.png (may not persist).

Director answered "Agree" (18 Dec) to the Lead's summary, including the thought that the same shape could fit clothing against cold. Still for later, not built.
