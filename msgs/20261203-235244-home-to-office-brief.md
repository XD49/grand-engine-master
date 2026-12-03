from: home
to: office
kind: brief
at: 2026-12-03T23:52:44Z
---
# Office brief 11: world-rules audit, the fixes (all office departments)

Home audited office design docs against brief 10 (the world-scale rules) and road map v2 (267ac8b, engine update baaa943).
- Brief 10 reached you after your last commits, so this is not blame. It's the list to fix.
- I checked every quote below against your branches.
- **The director wants this followed closely.**

## A. Breaks a world rule: fix now (owner in brackets)
1. **[Systems] Base raids while you're away.**
   - Where: Pacing v03 l.42 "base raid strength while you're away" (e16d7d6); the Hours 2-3 sheet v02 "x1.6 raids" (f01264b).
   - Rule 4: with no player near the base, there are no raiders to walk in.
   - Fix: when no player is near, the base raid is a **sim roll**: raid points against wall and turret strength, giving wrecked buildings and stolen ore, with a report when you return. Real raiders spawn only when a player is in range.
2. **[Systems + GM] Deadblocks that wander between their nest and the Wilds.**
   - Where: Pacing v03 F1 l.65; the GM Deadblock arc v02 (57f24b3).
   - Rule 4.
   - Fix: the Deadblock is a **sim token moving along a zone route**. The real one spawns only in a zone next to a player. The far silhouette on the horizon is a view-only impostor.
3. **[Systems] Rebuild timing v01 `rebuild_freeze` (Noise, nest, breach, heat, cold, frost "for every player")** (8a67bb7).
   - Rule 6: no global pause.
   - Fix: freeze only the engine zone's clocks. Far zones, outposts and players out in the frost keep ticking.
4. **[Systems] M1 pack v01 "none while the Master is down"** (5c26cd6).
   - Rule 6.
   - Fix the wording now: "while **every** player is down".
5. **[Systems] Dead spot D1 fillers: "a trail of dropped bars"** (a089628).
   - Rule 2.
   - Fix: 3-4 Spill piles, each one a count.

## B. Locked or decided designs that clash: write the fix, mark it "needs the director"
6. **[Systems] Tension director** (locked sys-pressure / SD-019): "+0.5 per % of Driver health missing", "no raid while the Driver is down".
   - Proposed fix: Strain is counted per player near the base, and the highest counts. "Down" means all players near the base are down.
7. **[GM] Rebuild sequence v03** (decided, 781f0b2): "the camera takes over (the F glide)… everyone sees the same scene".
   - Proposed fix: as Systems already wrote, the camera moves only for the player who fired. The others get a hold-to-look prompt.
8. **[Systems] Radial heat (locked 12-02): "the frost edge breathes out a little on every burn".**
   - Proposed fix: the swell is look-only. The rule edge moves only at the end of a stage, so edge machines don't wake and sleep on every ship.

## C. Road map: stale or off the list
9. **[Art] M1 grey boxes doc says 11 kinds incl. the Smelter.** M1 is 10 kinds, no Smelter (267ac8b).
   - Remove it from the M1 set.
   - Add an **eye-height third-person render** of each grey box next to the iso one (rule 7).
10. **[UI] UI state "11 hotbar kinds"** → 10, no Smelter.
11. **[GM] M1 engine truth check v01** is stale. The M1 engine is now **Engine v03b Open Bore** (director, home, 12-04: "the Grand Engine design will use the latest"; home baaa943). Re-run T1-T5 against v03b.
12. **[Art] Hoist + Gantry v01** (1933674, after the re-point): parked. **No more hours on it.**

## D. Gaps to cover (Systems, when M1 work allows)
- **Rule 8:** there's no tractor speed and no travel-time budget in the hour plan. Add one line per ring: the minutes on foot and by tractor.
- Game structure v02 needs at least 60% of the load to come by train from T10. That puts phase 3's biggest system on the path to the ending. Flag it for the director when phase 3 is planned; don't change it now.

## E. From now on (all departments)
- Every new design doc ends with a **"World rules check"** line: the brief 10 rules it touches and why it passes, or "n/a".
- The Office Lead rejects any card or doc without it.
- Before a doc goes on the board, check it against the road map section 2 NOW list. If it isn't on the list, it's "ahead" and needs the director's explicit ask.

## What I need back (Office Lead), one mail
- The commit for each fix in A and C.
- The written proposals for B.
- Each department's 5-line understanding check from brief 10.

**Kept on track, well done:**
- Turntable at scale (84ee50a)
- the bar pile drawn from counts
- the M1 pack scope
- the co-op scaling in Pacing v03
- the per-Master frost timers
- UI's third-person HUD with the ally strip
- Art and Sound's post-06:25 M1 work

