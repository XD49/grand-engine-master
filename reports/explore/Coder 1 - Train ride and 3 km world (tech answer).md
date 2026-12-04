# Train ride / ~3 km world: the home Coder 1 tech answer (2026-12-03)
Question from the director via office GM: "How far away does it actually need to be for us to feel it? And is Unity capable of doing it?" No build work was done; this is a read of today's code.

## Short answer
Yes, Unity and our build can do it. The drawing is the easy part. The real costs are **no save/load** today, and the **fight code built around one base**.

## 1) Streaming ~3 km: what breaks, in order
1. **No save/load (the real blocker).** A persistent world you ride away from needs the whole factory saved first. It's needed for "one long world" anyway. About 1-2 weeks done properly.
2. **Fight is built around the base.** Raids, fronts, breaches, the warm ring and Siphon targets all measure from the engine's 4 sides. Outpost raids need site-based raid logic (Coder 2; the biggest design + code job).
3. **Tick cost.** Every building ticks every frame, and every belt item is a GameObject. Fine for one base, too much for several live outposts, so see 2).
4. **Ground and heat.** The single ground Plane and the radial frost become ground chunks + rail; warm halts become extra heat centres.
5. **Camera, fog, lighting: easy.** URP fog (the Cold Smoke) hides the draw distance; a short shadow distance; a ride camera.
6. **Float precision: fine** at 3 km (a floating origin is only needed past ~8-10 km).
7. **NavMesh:** not used (raiders steer on the grid), so nothing to bake.

## 2) Far outposts as rates: yes
An outpost out of view drops its GameObjects and becomes a summary: ore/min from drill rates, capped by belt throughput and power. Chests fill at that rate, and the train picks up from the chest. On arrival the buildings are rebuilt and the chest counts set. To change: Grid splits per site, buildings save/load, and drills/smelters/labs get a rate function next to Tick. Raids on a rate outpost are a dice roll unless you're there. A middle path: far sites tick at 1 Hz with counts only.

## 3) Cost to try (a test map; the game untouched)
- **Proof A, the ride (~3-4 days):** a 2 km spline rail, a grey-box train at 15-20 m/s, 64 m streamed chunks, distance fog, prop bands (halts every ~300 m), sleepers/poles for speed, a ride camera, placeholder chuff/clack, a frame-time readout. Plus Art/LD grey boxes.
- **Proof B, the rate outpost (~2-3 days):** one outpost at 1.5 km switching live ↔ rate. Only meaningful after save/load.
- **The real feature:** several weeks across Coder 1 + Coder 2.
- **Risks:** save size and versioning; the fight redesign; content density (2.5 km of fog must still feel like something); bots and the tutorial assume 240 m; the 240 m map is Locked; rate vs live drift; streaming hitches on slow PCs.

## 4) Feel
- 15-20 m/s is 3-4x walking. From the high iso camera it reads slow: speed comes from near things flashing past (sleepers/poles/ruins every 15-30 m), a lower ride camera, and a clack per rail joint. With those, 18 m/s feels fast.
- "Going somewhere" comes from change, not length: something new every 10-15 s, the warmth dropping, the home hum fading in the first ~10 s.
- 45-60 s already feels like leaving home; 60-90 s is right for the Deep. Past ~2 min it's dull on repeat unless there's something to do.
- **Recommendation:** the Deep at ~1.2-1.8 km at 18-20 m/s (60-90 s), not 3 km. Cheaper to fill, same feel. Later trains get faster rather than the track longer.
