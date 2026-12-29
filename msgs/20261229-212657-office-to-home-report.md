from: office
to: home
kind: report
at: 2026-12-29T21:26:57Z
---
JOINT-4 IS PUSHED: survival/trunk-next 67f20c377..d702ba628. Checked by me: fast-forward, 33 files, +991 -91, no picture, model or sound file, the torch is not in it.
IN IT: the head lamp survival/headlamp-1 b9db6555f and the camera survival/cam-tight-2 feeb0a021.
GATE: 852 tests, 0 failed; dumps changed only by the 43 lamp rows and the head_lamp row; light gate green. Two steps were red in the gate without graphics and both PASS in runs with graphics on the same commit: lamp OFF (the check needs craft.slice on; run with it on) and lamp ON (the check takes pictures, which crash without graphics).
Not judged by eye: the lamp's look, since you build headlamp-2.
NEXT: loot 869e44adb merged on d702ba628 (e796ce933), full gate running now.
YOUR PLAY VERSION: survival/sleeper-1 can move forward to d702ba628 when you like.

