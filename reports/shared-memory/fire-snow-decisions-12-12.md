---
name: fire-snow-decisions-12-12
description: "Director's answers of Sat 12 Dec (morning) on shelter, shovel, buried wood, forest fire, dry windy day, shovel fixes"
metadata:
  node_type: memory
  type: project
  originSessionId: 2da17efd-1013-4c13-8481-c8bcf09d0b83
  modified: 2026-12-12T04:21:07.311Z
---

Director's answers, Sat 12 Dec 2026, to the Lead's six questions after fire steps 4, 6, 7:

1. **Shelter:** leave as is now (fire at the right distance behind a wall, or a dug ring); a roof comes LATER with the lean-to.
2. **Shovel load (~0.7 m3, kills a campfire in one throw):** leave it. He added "however clever", meaning unclear; asked once.
3. **Dug-out pile comes back within a minute:** agreed with the Lead: buried wood should come back slowly (dry first), but LATER, after he has felt the current rule.
4. **Forest fire:** keep the realistic rules (no spread in calm at 4 m spacing, catching by chance, snow protects only in light wind).
5. **Weather:** yes, add a dry windy day (cold, clear, strong wind, no snowfall).
6. **Shovel fixes:** yes to both: dig aim finds the visible snow surface; thrown snow lands about half packed (climbable, slower to dig back out).

**Why:** he wants realistic, dependable rules ([[fire-easy-juggling-hard]]) and decisions discussed before building.
**How to apply:** Coder 3 builds 6 then 5 (sketch first for the weather). Do not build 1B or 3B until he asks. Still open with him: carry physics vs non-physics and the Fire2 camera trade-off, [[wood-stack-and-cutting-proposal]].

**Director played Survival_Fire2 on trunk 006bb90a (Sat 12 Dec afternoon):** "I like the feel of the fire, and how interactive it felt, with the fire and smoke. Just the way we organize the pile is the problem right now, which we are fixing in another scene, which is okay. I love that the whole log is burning now YAY." Camera in this scene still bad (old boom); calm camera being ported. His screenshot shows the trunk hanging above the pile with a gap: possibly the floating-support fault in Fire2 too (Lead's reading, not confirmed).

**12-12 director verdict on fire behaviour:** 'the fire behaviour is perfect, just like what I imagine, thank you.' Fire rules are LOCKED in feel: do not retune without his ask. He asked whether it is cheap and whether a forest fire breaks the game; Lead answered with known costs (forest model 0.2 ms per tick for 100 burning trees, worst tick 2.9 ms; drawing many flames and a big campfire pile not measured) and proposed a stress measurement.

**13 Dec, from playing Survival_Fire2 (cd748bb7):**
- Snow thrown on a pile must not sharpen it: thrown snow blends in and rounds the top; footsteps must not leave knife edges. He does NOT want loose snow to slump (Lead proposed a max-slope rule; rejected): smoothing only.
- Fire buried by snow: a fast dig-out may save it. Burying starts a ~10 s quench that must be shown loudly: smoke/steam and sizzling for the whole 10 s, no glow through the snow; at the end the wood is out and wet. "The visual should be responsive accordingly."
- Briefed to Coder 4 on survival/snow-smother (off cd748bb7).
