# Systems: wall v3 (one breakable wall, Factorio-style), spec for the Coder

Systems Designer, 2026-12-01. **The director's pick (on sys-wall-v2, "revise, simpler"):** "Let's try only 1, the same as Factorio first: a medium wall that can break (try the same rate as Factorio), and all enemies breach in. It can be higher, 4 metres. Later we can build a wall we can walk on. Let's note it as 2 options first."
This replaces v2 (the family) and v1. The camera fixes from v1 stay.

## Option 1 (build now): one wall, 4 m, breaks like Factorio's stone wall
**Factorio's rate, from its wiki values; approximate, so check them in playtest:**
- A stone wall has 350 hp. A small biter bites for 7 physical every ~0.58 s.
- After the wall's resistance, one small biter does about 5 hp/s, so **it needs about 60–70 s alone** to break a wall.
- A pack of 10 takes about 6–7 s. A medium biter is about 3× faster.
- So a wall never stops a pack: it only makes the pack stop and chew for a few seconds.

**The same rate in our numbers:**
- A Siphon bites 1 hp/s and a Knocker 5 hp/s (`Gleaner.cs`).

| Knob | Today | **v3** | Result |
|---|---|---|---|
| `wall_hp` | 30 (const `Fight.WallHp`) | **60** (make it a knob) | one Siphon ~60 s alone, a pack of 8 ~8 s, a Knocker ~12 s (its 12-point charge cuts that to ~10 s) |
| `wall_h` | 1.5 m | **4.0 m** | you can't see or shoot over it. That's intended: the fight starts when they break in |
| build cost | today's | **keep** | cheap, like Factorio: you place lots of it |

**Behaviour to build:**
1. **All raiders break in.**
   - Raiders go for their target as now.
   - If a wall tile is in the way, they chew it (they already do: `Gleaner.cs` bites what blocks it).
   - The rest of the wave crowds through the first hole, like biters.
   - A gap in the wall is used as a way in. That's fine: a gap is a choke point you chose.
2. **A break-in alarm:** the first wall tile to break in a raid gives a sound and a map/HUD marker at the hole, so you know where to go.
3. **Camera:**
   - The camera fade is a dithered clip of the walls between the camera and the Driver, about half a day (the Coder's own estimate).
   - The camera's sphere cast skips the wall layer.
   - At 4 m these are required, not nice-to-have.
4. **Repair:** keep today's "walk past wrecks to mend". The hole is a wreck like any other.

**Pass check (next bot run with walls):**
- The bot rings its base with walls by ~0:10 (one ring, one gap allowed).
- Every raid breaks in. The first hole opens within 15 s of the first wave reaching the wall.
- Raid held and downs bands are unchanged (retune 5). Walls add a few seconds of chew and a choke point, so expect more held raids. If held goes over 85%, raise `raid_size_scale` 2.2 → 2.4.

**Player text:** "break-in" for a hole (the east "breach" stays its own event). Hint text: "Wall: slows raiders; they will break through. Go where they break in."

## Option 2 (later, noted only): a wall you can walk on
- Ramp tiles up, a walkable top, and you shoot down at the crowd chewing below.
- New movement (ramps, edges, falling off), so it's a later tech, likely with turrets in tier 2.
- No work now.

## Update after the first build (Coder flag, 2026-12-01)
**Problem:** the first hole opened about 35 s after the wave reached the wall (target: 15 s). Raiders spread along the wall and each chewed alone at 1 hp/s.

**Pick: raiders gather on one tile (small AI change). `wall_hp` stays 60.** Factorio's rate comes from packs chewing together. One weak tile would make every wall paper.
- **The wave picks one breach tile:**
  - Draw a line from the wave's spawn centre to its target, and take the first wall tile on that line.
  - Every raider in that wave goes to that tile and chews it.
  - Up to `wall_chew_max` 6 raiders chew one tile at once. The rest queue within 3 m, and they chew the tile beside it if it's full.
- **Raiders already at the wall join a tile being chewed within `wall_gather_m` 6 m**, rather than starting their own.
- **Result:**
  - 6 Siphons: 60 hp ÷ 6 per second ≈ 10 s.
  - A Knocker plus 3 Siphons: about 8 s.
  - The first hole lands at about 10–15 s.
- Hunters (#36, if approved) don't chew: they wait at the breach tile and come through the hole first.
- **Fallback, only if the AI change slips:** `wall_hp` 25 (gives about 25 s with today's spreading). It's a weaker wall, so it's a stopgap only.
