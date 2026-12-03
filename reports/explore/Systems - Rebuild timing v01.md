# Rebuild timing v01: where the engine's rebuild sits in play (Systems)
office-Systems, 2026-12-04. **PROPOSED.**
- **The look and the beats come from GM:** `office/gm` 3ad6c12, `world-book/Rebuild sequence v02.md` (v01 was 76b4109).
- **This page sets** the triggers, lengths and play rules. It builds on pacing v03 and heat carry-over A1.
- **Face order is free (signed, game structure 12-03), and south is always first.** "Side 4" means the fourth face woken. This matches the signed cards: structure v01/v02 make side 1 the start face (south), and the first-hour script's first fire is at the south face. Nothing to flag.

## 1. When each rebuild triggers
- **The trigger is a face's first ship** (its arm fires) after its side is open. That's the first ship for the start face.
- **⚠ Changed from GM's "first time the arm runs at load":** in structure v02, "at load" is the endgame load gauge (600 in / 240 out per min, mostly by train), which a face first reaches at ~15 h. Faces would stay ruined until the Vigil. **A first ship lands minutes after a side opens**, so the reward sits right after the breach raid that earned it.
- **The type goes by how many faces are awake, not which face.** That fits the free order:

| Faces awake | Type | When (structure v02) | Length |
|---|---|---|---|
| 1st (the start face) | **First fire** | ~0:02, the tutorial's first ship | **10 s** (GM terraces spec c25d8e6; was 8) |
| 2nd | **A face wakes** | ~3 h (side 2, after its breach raid) | **15 s** |
| 3rd | **A face wakes** (+ the Hands' rope lines, T7+) | ~8 h | **15 s** |
| 4th | **A face wakes, then the crown** | ~13 h | **15 s + 10 s = 25 s** |

- South is always the 1st. The crown comes with whichever face wakes 4th.
- Inside every rebuild, the lifts keep the 1-3-4-2 beat.
- **The hidden bonus** (GM v02, PROPOSED): wake the faces in firing order (south, east, north, west), and the crown lifts in one unbroken bar and the dots flash.
  - **Gameplay reward: no new one.** It **is** the structure v02 §3 easter egg (a free first mark, ×1.25 with no risk at the final turn, plus the hidden codex page). The crown scene is how the player learns they've earned it.
  - Its trigger becomes "the 4 faces woken in 1-3-4-2 order", checked at the 4th wake (`bonus_wake_order` 1,3,4,2).
  - The crown stays 10 s either way. The unbroken bar trades the pauses between pieces for a hold on the flash.
- **Each type plays once per save.** The whole game spends ~65 s on rebuilds in ~18 h.

## 2. Lengths: GM's are right for play
- They're short enough that nothing in the factory breaks.
- They're long enough to be a reward. At ~3–5 h apart, they're nowhere near annoying.
- **Keep them.** Systems only fixes the crown's split: the face's 15 s, then the crown at 10 s (4 pieces × 1 bar at the idle beat, plus the spin-up).

## 3. What play does during it
| | Rule | Why |
|---|---|---|
| **Camera** | Takes over for **the player who fired the ship** (the F glide). **Co-op (1–4):** the other players keep control and get a "look" prompt (hold to watch from where they stand) | A 15–25 s lock on three other players in the middle of a build is bad. The glide is the firer's reward |
| **Raids** | **No new raid, stray or nest dig-in starts.** In **the firing engine's zone only** (brief 11 A3), the Noise meter, the nest timers and the breach quiet timer **freeze** | GM's "raids pause", kept |
| **A raid already on** | **The rebuild waits until the field is clear** (no raiders inside the warm ring). Then it plays on its own. While it waits, the face is lit and the tower glows: "ready" | Freezing live enemies looks wrong, and a cut mid-fight costs the player hits |
| **The factory** | Keeps running (belts, drills, jibs) | The engine waking while the factory moves looks alive. 15–25 s of output doesn't matter |
| **Engine heat** | **The heat and cold timers freeze** (A1 carry-over, the cooling warning, the meltdown count). Ship heat is where it was when the rebuild ends | Without the freeze, the 10 s first fire eats into the tutorial's first Hot window, and a 25 s crown can tip a hot engine to cold (first-hour flag S1) |
| **The frost timer** | Frozen only for players inside the engine zone (brief 11 A3); players out in the frost keep ticking | Anyone out in the frost isn't punished for the scene |
| **Skip** | **Never skippable the first time on a profile.** On NG+ or a later save, hold to skip | Each type plays once per save, so "after seen once" only means a new save. That's the director's "don't cut to fixed" |

## 4. Fit with pacing v03 and heat carry-over
- **Hour 1:** the 10 s first fire at ~0:02 is the tutorial's first ship (step 5). The heat freeze keeps flag S1 unchanged. There's no other rebuild in side 1, so the v02/v03 minute lines don't move.
- **Each side (2–4):** the breach raid opens the side, the player feeds the new face, and the first ship there plays the rebuild. If it lands inside `breach_quiet_s` (180 s, nests paused), the quiet timer freezes too, so the player still gets the full 180 s of quiet afterwards.
- **The crown (~13 h)** comes before the Vigil (T12, ~17 h), as GM wants, and never during it. The Vigil and the final turn have no rebuilds. Big nests, Deadblocks and the push ladder are untouched.
- **Heat carry-over A1:** the freeze is the only rule needed. There's no heat gain or loss from a rebuild, so nothing new to balance.

## 5. Rules UI and Sound will need later
- **UI:** the HUD hides for the watching player. The "rebuild ready" tell shows while a raid holds it. There's a hold-to-skip prompt (only where allowed) and a co-op "look" prompt. That face's dot on the 1-3-4-2 row lights at the end.
- **Sound:** the lifts lock to the engine beat (one block per firing beat, 1-3-4-2). Raid music must stop cleanly, since no raid starts during it. There's a ready drone while a raid holds it, and a bigger cue for the crown.
- **Knobs:** `rebuild_first_s` 10 · `rebuild_face_s` 15 · `rebuild_crown_s` 10 · `rebuild_trigger` = first ship · `rebuild_wait_clear` 1 · `rebuild_freeze` = Noise, nest, breach quiet, heat, cold, frost (**engine zone only**) · `rebuild_freeze_zone_r` 150 · `rebuild_skip_after_profile_seen` 1 · `rebuild_coop_camera` = firer only

**For the director:** nothing new to pick. **The trigger change (first ship, not "at load")** should be shown on the card, since it differs from GM's note.

## World-rules fix 12-04 (brief 11 A3): no global pause
- **Rule 6:** the freeze covers **only the clocks of the firing engine's zone** (within `rebuild_freeze_zone_r` 150 m): its Noise, the nests counted against that base, its breach quiet timer, its heat and cold, and the frost timer of players standing inside it.
- **Everything else keeps ticking:** far zones, outposts, trains, tokens (the Deadblock), and any player outside the zone, frost included.
- The camera stays firer-only (other players get the hold-to-look prompt), as above.
- M1 is unaffected: there's one engine, the 240 m map is one zone, and M1 has no rebuild after the first fire.
