# Raid 1: what is at stake v02 (Systems)
Systems, Sun 6 Dec 2026. **PROPOSAL.**
- **Why this note:** Coder 2's bot ran raid 1 (24/2/16): 0 lost, 0 down, and 29 Siphons left empty.
- **Locks checked:**
  - lead-enemy-attacks-v01: the Siphon is a thief that "rushes the coal, fills the sack, runs home" and never hunts the Master;
  - systems-warm-ring-v01: coal in the chamber stays, and no save can die;
  - the tray rows: the chamber is 12 fuel, the ore hopper 24 (tray_cap 50 with the smelter on).
- **`siphon_skip_hopper` is NOT a Locked row.** It was my v02 guard, and the Lead took it.

## 1. My v04 number was wrong
- v04's "~48 coal lost in raid 1" assumed **coal heaps on the ground**. A real yard has almost none.
- **The pack holds 40 slots × 50 coal = 2,000.** Everything you hand-mine goes into the pack, and from the pack into the Engine. Nothing makes you put it down.

**Where coal sits at minute 12 (first-timer: hand-fed, 1 drill, 14 belts):**

| Store | Holds | Stealable today | Stealable if loaded belts are added (Coder 2, as the lock says) |
|---|---|---|---|
| The pack | anything up to 2,000 | no (Siphons never hunt the Master; a down spills it, but that's the Kindlers' job) | no |
| The fuel chamber | 12 | no (`siphon_skip_hopper`) | no |
| The ore hopper / trays | 24-50 | no | no |
| The drill's buffer | a few (it backs up when the chamber is full) | yes | yes |
| 14 belts, backed up | ~2-4 a tile ≈ **28-56** (Coder 2 to confirm the per-tile number) | no | **yes** |
| Spills / chests | ~0 (a tidy player has none) | yes | yes |

- **A first-timer has ~5-60 coal at stake** in raid 1, depending on whether his belt is backed up. A tidy player has ~5.
- **Raid 2 (~20 min, 1-2 drills, ore on the line):** ~40-100 on belts and buffers. Still nothing in the pack, the chamber or the hopper.

## 2. Is "everything in the hopper" a free answer? **Yes. It's really "everything in the pack"**
- With the pack untouchable, a tidy player can clear his belts before the raid (hand-pick) and lose nothing. The raid then threatens only his body, through the 2 Kindlers.
- That breaks the director's 12-01 rule: a raid needs one kind that **steals** and one that **kills**. Today the thief has nothing to steal.

## 3. The ideas, judged
| Idea | Verdict | Why |
|---|---|---|
| **A hopper cap that forces heaps** | **No, by itself** | The chamber is already capped at 12. The leak is the pack, not the hopper. Capping the pack small (a carry cap) would fight Factorio-style hand logistics in every minute that isn't a raid |
| **Drill buffers + loaded belts as the stealable store** | **Yes: take it (it's already the lock)** | This is Factorio: the line is what's at risk. But it only bites once the line backs up, so it's ~0 for a tidy player in raid 1 |
| **Siphons take from the trays (the ore hopper, the outer half)** | **YES: the main fix** | The ore half of every twin tray (outside, 2 m off the face) is in reach. The fuel chamber (the inner half) stays untouchable, so the warm ring lock's "coal stays in the chamber" and the jump start still hold. The ore is what becomes bars and clips: losing it hurts the next ship and the next raid. **Fits the lock:** "rushes the coal" becomes "rushes what the Engine eats". The Lead calls whether ore counts as "the coal" in the lock's words |
| **A small Engine-side theft** (a kneeling Siphon drinks warmth) | **No** | The kneel is locked as a 5 s shooting window, and a hit doesn't break it. Making it drain the COLD timer turns it into a second Kindler. It would also clash with "no kneel when COLD" (it would kick a cold Engine while it's down) |

## 4. The fix (inside the locks)
1. **Siphon loot order:** spills and chests → **the ore tray (the outer half of a twin tray)** → drill buffers → loaded belts. Never the fuel chamber, never the pack.
2. **Knobs:**
   - `siphon_skip_hopper` 1 → it now means "skip the fuel chamber";
   - new `siphon_take_ore_tray` 1;
   - `siphon_carry` 8 (kept).
3. **What raid 1 then costs** (ore tray ~24 at minute 12, plus the belt):
   - **A tidy player who doesn't defend the face:** ~24 ore + the belt.
   - **The optimum player:** 0, by holding the face.
   - **A first-timer** (~6 Siphons get through, v04 §8): **~24 ore (the whole tray) + ~20 off the belt**. That's ~2-3 ships' worth of ore, which is ~5 lost clips. **Hurt, not wiped:** the chamber still burns, and the ore veins are endless by hand.
4. **Where the fight goes:** the Siphons come to the Engine face, where the Master stands to feed and rev, so both raider kinds meet him in one place. That's the core-loop pull v04 §4 asks about.
5. **v04 §8 fix:** "coal lost" becomes **"ore + coal lost: ~45 (raid 1), ~60-120 (raid 2)"**. The clip maths is unchanged.

**Lead call needed:** does "rushes the coal" (lead-enemy-attacks-v01) cover the ore tray? If not, the fallback is **belts + buffers only**: raid 1 is then a Kindler fight, and the thief starts to bite from raid 2.

## 5. v02: the yard (LD - Playtest A yard check v01, points 1 and 6)
**(1) The first wall can't close the S port. Expected; leave it.**
- **Where the port is:** 73.5 m from the centre. The ring is 50 m at stage 0 and 65 m after stage 1 (~0:07), so the port only comes inside it with stage 2 (R 80, ~0:20).
- **When the wall arrives:** it unlocks at 10 kills, so after raid 1. The first wall (between raids 1 and 2) is therefore a **choke line across the lane at 45-60 m from the centre, ~10-15 m in front of the pile and the drill**, inside the stage-1 ring. Walls don't freeze when the ring falls (integrity-0 rule).
- **Closing the port** is the reward of stage 2, which lands with raid 2. That's "earn the port" and fits v04 §3 ("a wall on the smoke side").
- **v04 wording fix:** "a wall across the raid lane"; the port wall comes with stage 2.
- **Knob: leave it.**

**(6) One ~25 m lane through the drill, the belt and the pile: intended pressure, not a flaw. Leave it.**
- **Why it's right:**
  - It's exactly what §4 needs: the thief's path runs over what can be stolen (the belt, the buffer, the ore tray).
  - The Master can read the first raid: it comes from one direction.
  - One lane is a choke for the pistol (13 s from the front at 6.5 m/s).
- **What a first-timer learns:** don't build the line in the lane. In playtest A that lesson is the point.
- **The only guard** (LD's own note): the first Ground Shaft must not leave the S face centre, or it fences the lane. That's after playtest A anyway.
- **Knob: leave it.**
