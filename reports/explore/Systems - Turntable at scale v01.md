# Turntable at scale v01: 100 or 1000 running at once (Systems, explore)
office-Systems, 2026-12-04. The director asked: *"I like Turntable very much but will it be too complicated when we have 100 or 1000 running at the same time?"*
- **Code read:** coder1/sim-split 1a6a920d, read only (`Machines2.cs` `Inserter`, `Views.cs` `InserterView`, `Sim` at 20 Hz).
- **No Unity runs.**
- **Status:** the Turntable is not in M1. The M1 hotbar keeps the plain Inserter, and the swap is on hold. This answers "is it safe later?".

## Short answer
**Safe, with conditions.**
- **The game logic** costs about the same as an inserter.
- **The drawing** is the only real risk, and only if each Turntable is built from ~20 separate moving parts the way the inserter's two boxes are built today.
- **Built the cheap way, 1000 Turntables can cost less to draw than 1000 of today's inserters**, because every ring turns on the same shared clock.

## (a) Game logic (sim) per tick
| | Inserter today | Turntable (rules v01–v04) |
|---|---|---|
| Clock | Its own timer (`t += dt`), pick at 0.45 s, drop at 0.45 s | **One shared clock for the whole map**. Each Turntable only reads where the ring is (turn ÷ tongs). No timer of its own |
| Work per item | 2 events: pick (search the back for an item the front can take), push | 3 events: grab (the **same search code**), reserve the destination at jaw-open, land at touchdown |
| Work on a tick with no event | Add to the timer and compare | Compare the ring angle with the next event angle. **The same tiny cost** |
| Idle | `Nap`: sleeps until the back or the front changes | **Same Nap rule**. The ring keeps turning on screen, but the sim sleeps |
| Items held | 1 | Up to 2 / 3 / 6 (one per tong), so a few more bytes each |

**Numbers:**
- **1000 Turntables × 20 ticks/s = 20,000 cheap checks a second**, about what 1000 inserters cost today.
- They're spread over the 50 ms tick, so expect well **under 1 ms of frame time**. The real number gets measured below.
- The only extra is the reserve step, one more flag per drop.
- **Rates are the same or lower than an inserter's** (0.4–2.4 items/s per Turntable, vs ~1.1 for a plain inserter today), so there are no more pick searches per second than now.

## (b) Drawing (view) at 100 and 1000
**Parts:**
- **Inserter today:** 2 boxes, plus 1 item box when held. That's 2–3 objects.
- **Turntable (Art v07):**
  - a fixed base, crown and hub;
  - the turning ring;
  - per tong: a link, a rod and two jaws, so 4 parts × 3–6 tongs;
  - any chain or drum detail.
  - **≈ 15–30 parts**, with up to 6 held items.

**The danger case: built like today's inserter view** (one Unity object per part, each moved by C# every frame):
- 1000 × ~20 = **20,000 objects moved every frame**, plus up to 6000 item objects;
- that's likely several ms of CPU per frame and thousands of draw calls. **Risky.**

**The cheap way** (all of these are standard Unity):
1. **One shared clock drives the motion.** Every ring turns at the same 144° per second, and the only differences are the direction (checkerboard) and the +30° on odd tiles. So the turn and the tong swing can be worked out **on the GPU from the clock**, with no C# per Turntable per frame.
2. **Merge the fixed parts** into one mesh (base, crown, hub), and the ring plus tongs into one mesh.
   - The tong swing is **baked vertex animation**: one 2.5 s loop baked once from Art's rig and played by the shader.
3. **GPU instancing:** every Turntable on screen is drawn in **a handful of draw calls in total** (base, ring/tongs, held items), whether there are 10 or 1000.
4. **Level of detail (LOD):**
   - **near:** the full arm and jaws;
   - **mid:** the ring plus simple tongs;
   - **far:** a spinning ring disc only.
5. **Draw only what's on screen:**
   - the build camera shows only a patch of the map at once (maybe 100–300 Turntables in the busiest view, not 1000);
   - off-screen ones cost nothing to draw, and their sim keeps running.
6. **Items in the jaws:** one instanced list per frame, built only for the Turntables that are visible and holding something. Belts already draw items instanced.

**Result:** about **5–10 draw calls for all Turntables**, and near-zero CPU per Turntable for motion. That's cheaper than 1000 of today's inserters, which are separate boxes each.

## (c) Verdict and what to measure
**Verdict: safe with conditions.**
1. The sim uses the **shared clock plus events plus Nap** (rules v01–v04 already say this).
2. The view is built the cheap way (§b 1–6), **not** as ~20 separate moving parts each.
3. Art 3D delivers the Turntable as **3 meshes** (fixed / ring+tongs / item socket), with the tong motion as one bakeable loop, plus **3 LODs**.

**Measure in Unity before the swap** (Coder, after Fri 12:00, using the existing `StressRun` tool):
| Test | Pass mark (Systems' proposal) |
|---|---|
| 1000 Turntables, all busy, on a belt grid; sim ms per tick (Profiler) | ≤ 1000 plain inserters + 10% |
| Same, all starved (Nap); sim ms per tick | ~0 (sleeping) |
| Frame time at the busiest build view (100–300 on screen), min-spec PC | ≥ 60 fps; Turntables ≤ 1 ms GPU |
| Draw calls / batches for all Turntables | ≤ 10 |
| GC allocation per frame from Turntables | 0 bytes |
| Zoom out to the furthest build view with 1000 visible (LOD far) | ≥ 60 fps |
| Same test with 1000 plain inserters (baseline) | recorded for comparison |
