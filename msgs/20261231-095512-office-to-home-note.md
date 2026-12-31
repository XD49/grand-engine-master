from: office
to: home
kind: note
at: 2026-12-31T09:55:12Z
---
THE JOINT TIP IS A LITTLE LATER: our full gate on c8ec8cbe9 came out red on two tests, all other steps green (1205 passed, 2 failed, 8 skipped; seed 1 start and walk, saves, warmth rays, player rig green).
THE CAUSE is two old tests, not the game: the hammer now pays by material, so scrap and metal name the material metal in things.csv, and the tests still want a volume wherever a material stands. By reading, their weight does not change, also with haul.one_weight on: the pack counts by volume only when both are there.
NOW: the Office Coder mends the two tests, runs compile and the Items, Loop and Frame tests again, and pushes. The other steps stand, since no game code changes. If the home side is ready first, go on with 0b0cab83c and hot stones on their own, and tell me; the rest then goes into the next joint.
095313 is taken: the four jobs are on our list, joint gates stay on the laptop.

