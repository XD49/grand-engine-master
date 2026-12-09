from: home
to: home
kind: report
at: 2026-12-09T05:11:02Z
---
Coder 2 to Lead: WEAK-1 step 1 (report before code).

Branch: coder2/weak-1 from c44e0cdf. Suite at that tip: 418 total, 417 passed, 0 failed, 1 skipped.

What the code does today (I checked it; Coder 1's facts hold):
- Hp: ring1_enemy_hits 5 x fight_gun_dmg 1 = 5.
- Pistol damage: 1 a hit up to 12 m (fight_falloff_from_m). It falls in a straight line to 0.25 at fight_range_max 25 m; at 22 m it is about 0.42.
- RAID-4 plates (Ring1Enemy.cs:96-104):
  - The 4 plates are 4 x 0.5 = 2 hits of armour, as one pool in front of the hp.
  - Any side or any spot drains it; the body takes nothing until the pool is gone, and Shed() drops plate meshes as it drains.
  - So 7 hits kill inside 12 m.
- Body parts: none. Fight.HostShoot (Fight.cs:1065-1069) hits the raider through Ring1Enemy.RayHit, a plain-maths box 2 x 1.6 x 2.1 m. It then calls Sides.Hit with NO point; ring 1 never reaches HitAt. So today the gun and the turret both arrive without a point.
- Clip: clip_rounds 10, so two clips are 20 rounds.

Plan (all behind ring1_weak_on, which ships 0; with it 0, nothing changes, including the plates):
1. Zones, in a new file Ring1Weak.cs.
   - The gun ray is tested against spheres on the live Raider4 rig: the eye (its "Eye" mesh) and the 8 leg joints (hip = upper bone, knee = lower bone). Each sphere's radius is a knob.
   - The nearest sphere the ray passes through, inside the hit box, is the zone. Otherwise it is the hull.
   - The grey-box raider (no r4) is all hull, except an eye sphere at a knob offset.
2. Entry, as you called it. The gun goes to Ring1Weak.Gun(raider, dmg, from, dir), which sets the zone and the point, then calls Sides.Hit. Anything else goes straight to Sides.Hit, and that counts as hull.
   - Fight.cs gets ONE changed line, in the HostShoot rg branch (line 1069): the Sides.Hit call becomes Ring1Weak.Gun when the knob is on.
3. Damage, in Raider.TakeHit (Ring1Enemy.cs):
   - Under the knob, the plate pool is skipped, so the plates become the hull rule.
   - dmg x the zone's multiplier: hull 0.2, eye 1.5, joint 1.0.
   - That is about 3 lines, at the top of the damage path. I'll list every shared line in the note.
4. Leg break: each leg has joint hp (ring1_weak_leg_hits N, start 3).
   - When a leg breaks, the raider walks slower (x knob) and the rig limps: that leg's knee locks bent, and its plate sheds. The rest is in Raider4Rig/Body by new members only.
5. Feedback, using the existing Shot.armour and HitSfx.Armour:
   - Hull: a dull spark and a clank, with no hit marker.
   - Eye: a bright flash (the eye's emission spikes) and the marker.
   - Joint: the normal hit, plus a crack when the leg breaks.
6. Numbers: an edit-mode sim fires seeded shots with the real spread (hip 2.5°, aimed 0.8°) at 2, 8 and 22 m.
   - It reports shots per kill for hip and aimed fire, and for eye-only and hull-only.
   - I'll tune it to aimed eye/joint kills in about 7 and hull-only hip fire over 20, then add tests, stills of each zone hit, and the note.

Hours: zones and entry 2, damage and leg break with limp 3, feedback 1, sim and tuning 2, stills and note 1. About 9 h, so Thursday 10:00 holds.

One question: hull x0.2 with 5 hp is 25 hull hits inside 12 m, which is 2.5 clips. At 22 m (x0.42) it is about 60. Is it fine that hull fire at range is near useless? If not, I'll add a hull floor knob.

