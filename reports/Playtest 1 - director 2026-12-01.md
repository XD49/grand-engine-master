# Playtest 1: the director plays Build A (2026-12-01)

PC1, branch `night/engine-draft1-unity`, commit 82d7b57 (retune 5), scene `Graybox.unity`. Notes relayed word for word by Playtester (PC1); grouped here by the Lead. Log: `reports/playtest/PC1_director_2026-12-01.jsonl` (when it arrives).

**Headline:** the first 5–10 minutes are really bad (unclear what to do, unbalanced, mining feels bad). It gets better after a few minutes: combos, the drill "ore slot machine", enemies exploding with the lucky beam are very nice. **Keep and explore those.**
Director also asked: "What was the Coder doing the whole day? It's the same as yesterday." (Answer: the day went into bot test runs and raid tuning, which don't change what you see. See the Lead's note.)

## A. First minutes: crank, fuel and ignition (Systems owns the numbers, Coder builds)
1. "We have 10 seconds to keep the engine alive? Can't even mine coal by hand that fast."
2. Fuel is very low, so engine time is tiny: you hand-mine for many minutes, then ignition is over very fast and the engine stops in ~10 s. Felt really bad.
3. Give people a longer baseline for the first ignition; fine-tune a lot in the first few minutes.
4. The feeling of mining is bad.

## B. Controls and bugs (Coder)
5. Space should not work once you ignite: an accidental Space press failed a gear shift.
6. F at the engine to start ignition should work from third person too; it can't now, and an ignition failed because of it.
7. The engine needle when pushed still isn't the right graph; feels really bad.
8. The engine edge doesn't align with the last buildable tile, so inserters hover over nothing.

## C. Sound (Sound + Coder)
9. When the engine starts there should be a rumble; after ignition it just goes quiet.
10. The engine's base sound is lost: pitch rising with heat. (Was in an earlier version.)
11. Gun: no sound. Mining: no sound.

## D. Engine look and feel (Art, GM, Coder)
12. Lost: the engine glowing hot and camera shake. (Was in an earlier version.)
13. The engine still looks small; it should look like a factory. Maybe 2× bigger. GM + Art to explore.
14. Likes the engine throwing the bar out, but it needs an actual mechanism, and later a way to collect bars automatically.

## E. Map and ore (Systems, Coder)
15. Ore is too close to the engine: one belt is enough. Move it a bit further.
16. Ore sits higher than the floor. Ore patches should be flush with the ground, so anything can be built on top and they don't block expansion.

## F. Enemies and rewards (Systems, Art, GM)
17. Enemies are too easy: health too low, size too small. Reference: Helldivers' bug swarm.
18. Likes that they try to steal your stuff ("nooo don't do that").
19. Likes the big reward explosion pillar and coin burst when they die. Keep it, but fit it into the lore without making it bland: explain what's happening, and the objects must not be coins. (GM)
20. Likes the drill "ore slot machine" and combos. Explore more.

## Lead's triage (proposal, needs the director's yes before building)
- **Now (Coder, small fixes):** 5, 6, 8, 11 (hook up existing gun/mining sounds), and find out why 10 and 12 were lost (regression check against the old version).
- **Systems, first-10-minutes pass:** 1–4, 15–17 as one "first 10 minutes" retune with numbers, then a short card.
- **Sound:** 9–11 specs (rumble at start, idle pitch with heat) for the Coder.
- **GM + Art:** 13 (engine 2× scale study on the pyramid), 14 (bar-throw mechanism), 19 (what the reward burst is in the lore, not coins).
- **Coder after that:** 7 needle graph, 16 flush ore.

## Log summary (from Playtester PC1; raw file stays on PC1 until the director OKs pushing it)
File on PC1: `GrandEngine\PlaytestLogs\session_2026-12-01_21-46-28.jsonl`, build graybox-v8.2-draft1, ~39 min of game time.
- **Burns:** 29 ignites. Early ignite loads were tiny: coal 12, 12, 1, 3, 1, 5, 4, 6 (0:01:28–0:07:57), each a flameout of 1.5–12 s with 0–3 pushes. **11 flameouts in stage 1, 0 ships; first ship at 20:41.** 9 ships and 17 flameouts total. 2 meltdowns (integrity 100→73→43). Ship payouts 129–1026, max mult 5, max 10 pushes.
- **Gear shifts:** 126: clean 61, perfect 50, over-rev 9, short 6 (rev cancels 23). Shifting itself works.
- **Stages:** S1 done at 13:32 (2040/2000). S2 at 23:44 (6010/6000). S3 not met (8630/18000).
- **Research:** first started at 14:30. 5 done.
- **Build:** first inserter 5:43, belt 5:50, drill 6:19. End: 13 belts, 4 drills, 8 inserters, no assembler. Hand-mined 148.
- **Fight:** **only 1 raid in 39 min**; 17 kills, 1 escape; 6 surges.
- **Stuck points:** stage 1 took 13.5 min of tiny burns. Matches the director's note: very little fuel, the engine ends in seconds.
