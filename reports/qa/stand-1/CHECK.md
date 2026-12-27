# Check: STAND-1, what holds him at the hull's mouth with W held (Coder 6)

**PASS WITH NOTES. The cause of the jam is shown at three spots, and the page's numbers match its logs. The page leaves out that S alone did not free him at two of the three spots. The proposed mend is a trial on a body, not yet a mend.**

Checked at `d4b2c3a13` (`survival/stand-1`), 28 December, park read to add 511. I read the page, the five logs and how the test measures. I recounted all 188 walks, 81 open ground walks and every mend try. I ran no Unity.

1. **At places 2 and 3, S alone left him there after 6 s** (0.63 and 0.62 m moved). The page gives the keys for place 1 only, where S takes him 1 m off in 1.2 s.
   - W, W with Shift, and Ctrl then W do the reverse: they fail at place 1 and work at places 2 and 3.
   - D, a jump with W, and W with the view 45 degrees to the right are the only tries that took him 1 m off at all three.
   - At places 2 and 3 he was no longer held when put back, as the page says. So this is not a jam S fails to break. But "S frees him" is shown at one place only.
2. **Only place 1 is shown to hold him longer than 1.5 s.** The test calls it a stand after 1.5 s without moving and stops the walk there. At place 1 he stayed for 6 s when put back. At places 2 and 3 he walked off with W in 0.5 to 0.7 s.
3. **At places 2 and 3 a turn of 5 degrees to the right frees the body** (0.00 m at 0 degrees, 2.60 m at 5). At place 1 even 30 degrees gives only 0.17 m. The page does not say how thin the jam is at two of its three spots.
4. **The 5 mm steps are not free of cost on a wall.** At place 1, 90 degrees to the left, they worked in 41 of 60 frames and gained nothing: 0.50 m with and without. The page names this cost in words but not this number, which it already has.
5. **It is one corner on one seed,** the mends were not tried in a walk, and the second kind of stand and seed 2's 13 stands are not explained. The page says all of this.

**Holds up**

- At all three spots he touches the ramp and the steel. With either one taken away the body goes 2.45 to 2.60 m in 1 s.
- In the jam he wants 2.76 to 2.86 m/s, sprint is allowed, and neither the climb nor the hang mend is at work. So worn-out legs are not the cause.
- Walks in: 48 one way only, no stand. In both directions 40 with 3 jams and 30 with the one other stand, so 3 jams in 70.
- The mends: 20 mm and 10 mm steps leave some ways stuck. 5 mm steps free every stuck way at all three spots at 30 and 60 frames a second, in 1 to 3 frames, with no rise. The slope limit of 75 lifts him up to 0.48 m, and 5 cm up lifts him up to 0.17 m.
- After a key at place 1 he got into the hull 7 times of 7, in 7.7 to 9.1 s, with no health lost.
- Open ground: 81 walks, worn out in 54, never still.
- No game code is changed.

**Not proved:** the mend in the walker, in a walk, against walls and steep faces, and its time in a frame.

**For the Lead**

- Coder 6 asks for leave to change `Core/Walker.cs`. That file moves him everywhere, so the page's own list of proof should be run in full before it goes on any play branch.
