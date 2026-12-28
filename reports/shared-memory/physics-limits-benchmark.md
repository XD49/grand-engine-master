---
name: physics-limits-benchmark
description: 12-15 director wants measured physics limits (sticks, logs, rolling rocks) before designing more physics items; keep everything physics-based and terrain-using, but design inside known numbers
metadata:
  type: project
---

Director, Tue 15 Dec 2026 ~05:45: "we have a lot of physics for the item... a lot of stick laying under the trees too, and if we have moving rocks, moving log, I want to know how much we can do so I don't over expect, and we can design things based on what we can do. I love that it's all physics based and use the terrain... But I want to know our limit."

**Why:** the valley plan multiplies wood and adds movers (log push, logs on river ice, rolling rocks); he wants design to follow measured limits.
**How to apply:** job PHYS-BENCH-1 briefed to Coder 4 (resting wood, awake wood, boulders, logs on ice, mixed worst case, far pages, fire-scan cost; table of safe / tight / too much on the laptop and home PC). Quote its numbers, not guesses, in any later design that adds physics things. Related: [[stamina-verdict-and-next-12-14]] (PUSH-1, log driving), [[beat-rule-and-terrain-v2-12-14]] (BIOME-1), [[systemic-game]].

## What is known before the bench (Coder 4, 15 Dec; laptop PC1 = Ryzen 5600H, RTX 3060)
- Measured: 100 lying trunks 9.7 ms frame; 500 trunks 14.6 ms (p95 23.6). 542 sleeping bodies cost 0.1-0.2 ms of physics. The cost is the FIRE MODEL scanning every segment (7.3 ms a wood step at 500 trunks, even cold).
- Measured burning: 50 pieces in a bonfire fine (10.5 ms); 100 burning trunks 28 ms, p95 61 ms (over the 50 ms gate); 500 burning 165 ms.
- Estimate: 1,000-1,500 lying pieces is the edge on the laptop today.
- Unknown: many pieces moving at once, boulders, logs on ice. Wood does not touch a terrain collider today (own physics scene, pads under awake pieces), so rolling far downhill and sliding on ice need new code.
- Bench accepted: 1.5 days right after step 1b; first walk moves to about 23-24 Dec.

## Fire step rule (director, Tue 15 Dec ~06:15, DECIDED as direction)
- He asked whether fire can be calculated only when the fuel changes; Lead: cold wood yes (event-driven), burning wood needs steps but slower.
- His decision: "we can update it every 1 second except kindling.. since kindling is the only fire need to be responsive.. or we lose the match and die".
- Briefed to Coder 4 inside PHYS-BENCH-1: cold wood free until an event; burning wood steps ~1 s (live); kindling / lighting and anything the player just acted on stay fast; visuals interpolate. Measure before/after. The full rework is a separate job after the numbers.
- Director agreed (15 Dec ~06:50): any piece the player just acted on also stays on the fast step for a few seconds, not only kindling.

**12-17, director decided:** do NOT use Jolt physics for this project (he asked after hearing it is free; Lead explained Unity = PhysX, a swap costs weeks). Do not raise Jolt again; stay on Unity's physics and measure its limits as planned.
