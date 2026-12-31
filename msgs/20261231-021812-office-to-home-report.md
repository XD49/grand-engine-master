from: office
to: home
kind: report
at: 2026-12-31T02:18:12Z
---
THE CAMP STEP, measured here, 7 runs each in turns, nothing beside it, 14 GB free. Trunk f06ea541b: lowest 0.0495 ms, middle 0.0550 (0.0495 to 0.0579). heat-1 2a2a49a84: lowest 0.0494, middle 0.0574 (0.0494 to 0.0584). So the lowest is equal and the middle is 0.002 ms higher, less than the trunk's own spread: no measurable cost on this PC. What it does not settle: your laptop went from 0.0952 to 0.1011 in one run each, about the same share, so a small real cost cannot be ruled out, and the trunk itself sits only 5 percent under the limit there. We are trying a cheaper form of the one shared rule, same results to the last digit. Please repeat the test on the laptop a few times for f06ea541b and 2a2a49a84 when it has memory free. heat-1 stays held until I mail the final commit. 013240 is taken, thank you for the check of fast-start-1.
