# PC1 quick load: survival/night1 e19305f1 (2026-12-13)

## Cons
- Console warning spam: "Light.shadowResolution is compatible only with the Built-In Render Pipeline"
  (FireScene/FireLampShadows.cs:71). 256 warnings in the console after the first 60 s.
- The director started playing during the key check, so F/Q/C are shown by the game lines of their play
  (game_lines.txt), not by a controlled test. I sent one F, one Q and one C press before noticing.

## Results
| check | result |
|---|---|
| batch compile | 0 "error CS" |
| Play Survival_Night1, first 60 s | 0 console errors, 0 exceptions |
| scene | fire lit and snow visible |
| F take / Q down / C match | respond: "took the log", "set the log down ...", "a match will not light a log: put twigs under it" |
