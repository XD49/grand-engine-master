# Reward set: engine and steel only (drop-in)
Director approved (2026-12-01): engine and steel reward sounds, to be tried in the game first. The old files stay; nothing is deleted.
Same file names, format (44.1 kHz, mono, 16-bit WAV) and similar length as the old ones, so the Coder can load either folder behind a switch. Made by our own synth, so no licence log row is needed.

| New file | Replaces (Resources/Sfx) | Event | Notes |
|---|---|---|---|
| bell.wav | bell.wav | Good shift (ShiftSounds r==1) | Dull steel clang, 0.76 s. The code still plays its own bang before it. |
| bonus-2.wav | bonus-2.wav | Perfect shift, variant 1 | Whine swell, crackle, steel, 1.5 s. Code pitches it a semitone per perfect in a row (max an octave). |
| bonus-3.wav | bonus-3.wav | Perfect shift, variant 2 | Longer swell with engine pulses and a low roar, 1.9 s. Same pitching. |
| fail.wav | fail.wav | Missed shift | Dead thud and short grind, 0.9 s. |

Not replaced (kept as they are): gear-1, gear-2, gear-3 (shift clunk), the relay ticks, and the code's own bang.
Suggested switch: a bool such as `ShiftSounds.EngineSet` that picks the folder `Sfx` or `Sfx_engine`. Keep the same volumes (0.6 for bell and fail, 0.95 for bonus).
