# Coder 3: WORLD-CW-11 laptop hand-over (the hull night), 2026-12-22

Status when written: code done, NOT committed yet. The 15 nights are running again. Numbers marked (rerun) come from that batch and are filled in at the end of this note when it finishes.
Branch `claude/coder3-crash-watcher-460f05`, on top of `48beb04d2` (base survival/siege-join f7366b7b). The sha goes here when pushed: see the last section.

## What must be pulled
- `Fire/WoodFire.cs` and `Fire/Tests/WoodFireTests.cs`: the softened catch rule (whole game).
- `CrashWatch/` (rig, settings, asmdef, probe): the hull night's real wood.
- No scene, no prefab, no shared settings asset changed. The CrashWatch switch is still OFF on disk.

## How to start it
- Unity menu GE > CrashWatch > "Play the Watcher walk (this Play only)". It opens Survival_Loop and plays with the switch on for that Play only.
- The hull night comes with it (`hullNight = true` in CrashWatchSettings). No extra key.

## What the director meets, step by step (seed 1)
1. He wakes at the crash site in the evening. Clear, about -10 C, almost no wind. No cold danger yet.
2. About 41 m away is the nose of the hull (HULL_Nose). A small fire of two thin wreck pieces burns inside it. It is the only fire within 30 m.
3. Further out the big log fires still burn (seed 1: 40 m, 66 m, 94 m from the hull spot). They last to the morning.
4. About 7 m from the hull spot lies a pile of 8 thin wreck pieces (1.8 cm thick, 1.1 m long), on an old fire place.
5. There are no logs and no loose sticks within about 25 m of the hull fire. The wreck pile is the wood.
6. The hull fire burns down in about 2.5 game hours (about 2 real minutes). When it looks low he walks to the pile, takes wood, walks back, lays it on.
7. At 00:00 the blizzard starts and holds to about 06:00. From then every trip costs warmth: about 10 to 27 points for the 7 m trip, depending on the seed's snow.
8. In the hull beside a fed fire he feels about +3 to +10 C in the blizzard, so warmth comes back slowly. With no fire the hull feels about -25 C and he is dead by 22:06.
9. A full night was 5 feeds in the probe (about 22:36, 23:55, 02:10, 03:45, 05:46 on seed 1), with 3 pieces left in the morning.
10. Morning is 07:12. One game hour is 50 real seconds, so the night is about 9 real minutes.

## Keys
- F: take the piece under the crosshair. F again: add a light piece to the armful.
- Q: set one piece down (aim at the fire to lay it on). Hold Q: lay the whole armful on the fire, or drop it.
- C: match. H: all keys.
- Crash-site debug keys: `.` sliders, `,` next spot, `;` back to the crash site, `/` clear air.

## The three things most likely to feel wrong
1. **He can carry five pieces at once, not one.** The arms count a wreck piece as a light piece (6 of 30 points). Then the pile is two trips and "hold Q" lays five on at once, which makes one big short fire. The probe nights model one piece a trip. This is open with the Lead (a "carried alone" flag needs a grant outside my folder).
2. **A piece laid on the fire can roll off, or burning wood can slide to his feet.** Seed 2's hull floor slopes. In the probe a fed piece came to rest up to 60 cm off the fire, and burning wood under his feet killed him (burn, not cold). The rig now prefers a level floor for the fire; that is not yet proven on all seeds (WORLD-CW-12).
3. **The fire forgives more than planned.** Embers stay hot 2.7 to 3.7 game hours (existing ember rule, not changed), and a fresh piece on them is in flame within 9 to 30 s. Missing one feed may be barely felt. He may never feel he could lose the fire.

Also likely to be noticed:
- The big log fires 40 m and more away are a way round the whole night: at dusk the walk is cheap, and one burning log carried to the hull lasts over six nights. Not changed (it needs `bigFires = 0`, a design call).
- The night is fast: a feed about every two real minutes, a trip 8 to 12 real seconds.
- The wreck pieces are the plain grey "branch" wood at 1.8 cm. There is no wreck-wood model.
- Loose wood near the hull is taken away as the ground becomes real, so wood can vanish at the edge of view within 25 m of the hull fire. Wood he cut or carried himself is never taken.

## The fire rule that changed (whole game)
- New: a fresh, never-burnt piece within 5 cm of another piece's flame (more straight above) is in flame within 15 real s. Touching only hot embers: within 30 real s (36 game minutes).
- It fades with wind at the wood from 5 m/s and is off at 10 m/s. Wet wood (0.7 water and over) and snow-smothered wood still do not catch. Burnt wood gets no help, so two dying pieces do not relight each other.
- Three new values: `sureCatchS 15`, `sureCatchEmberS 30`, `sureGapM 0.05`. No old value changed.
- After the embers are cold the fire is dead as before (a fresh piece never catches; it needs a fire maker).
- Fire tests: 78 of 78.

## Not tested
- No windowed play. Nobody has pressed F and Q on this wood by hand.
- The trips are modelled: the probe puts the body at the pile for the walk time. No bot walks them.
- The probe puts a rolled-off piece back on the fire, as a hand would. Real play has no such help.

## Results and sha
(to be filled when the 15 nights finish)


## Update 12-22 (after the nights): commit 2d7372dbb, branch claude/coder3-crash-watcher-460f05
- Pull 2d7372dbb. Switch still OFF on disk; the menu way in is unchanged.
- CHANGED since the text above: wreck wood is now carried ONE piece at a time (the five-piece armful is gone). "F add to armful" is not offered while he holds one.
- NEW: an axe (120 strikes, orange marker look) lies 2.2 m from where he wakes, a little right of his first view. F takes it. The line reads "took the bundle back (1)".
- The pile lies 6.5 m from the hull fire on all three seeds. The hull fire is about 40 m from where he wakes.
- Nights measured (seeds 1, 2, 3): hull alone dead about 22:05; fire in the open dead 01:26 to 02:14; fed hull fire lives (5 to 6 trips, lowest warmth 77 to 88); one feed missed: warmth dips to about 73, no shivering; two missed: dead 04:07 to 04:44 unless he feeds before about 02:45.
- Most likely to feel wrong now: (1) the axe fells a dead tree 5 m from the hull (seeds 2, 3) in under 35 s, and that one tree ends the wood problem; (2) the axe cuts a wreck piece into two sticks that stack; (3) a fed piece can roll to his feet and burn him (seen once, seed 3) - CW-12 is the fix; (4) the fire forgives a lot: embers take a new piece for about 3 game hours.
- Full report: coder3-world-cw-11-report.md (this folder).
