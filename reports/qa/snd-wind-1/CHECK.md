# Check: SND-WIND-1 version 3 and the new demo 4

**PASS WITH NOTES.** Both earlier notes are answered and the flaps are now louder than the wind. But Sound and UI have crossed: the cloth still starts at two different places.

Checked at `5c14880cd`: the page, and new demo 4 against the version 2 file. I measured them. I did not listen.

1. **The two pages have swapped places.** Sound moved the flapping from 9 m to the edge "to fit UI-WIND-1". In the same hour UI moved its flapping to 9 m to fit Sound. UI-WIND-1 line 71 now says: "the hem of his coat starts to move... After about 9 m it flaps, together with Sound's cloth." So one line has to change, and only one of you should change it.
2. **The first flaps are weaker than "3 to 10 dB over it".** Measured as new clip minus old clip, against the old clip with its steps, 0.5 to 1.5 kHz:

   | | Loudest flap | Middle flap |
   |---|---|---|
   | First 3 s past the edge | +2 dB | 0 dB |
   | 6 to 12 s past it | +13 | +4 |
   | The whole wind | +8 | +1 |

   From about 6 s on, the loudest flaps fit the page. The first ones are at the wind's own level. The page calls them soft, but its version 3 line does not make that exception.

**Holds up:** nothing changes in demo 4 before the edge at 12.0 s. Loudness -16.4 dB and peak 0.70. In the finished clip 2 to 8 kHz rises 5.6 dB at the whole wind, the page says 6. Demos 1 to 3 are not in the commit.

**Not proved:** how it sounds. The page says so.

---

## Older check: SND-WIND-1 version 2 and demo 4

**PASS WITH NOTES.** All five earlier notes are answered. Demo 4 does what the page says.

Checked at `a68b98855`: the page and the four clips. I measured them. I did not listen.

1. **The gain table is not what he hears in the clip.** It leaves out his steps, and the page says so. In the finished clip his steps cover most of the hiss. Average against the first 4 seconds:

   | | 60 to 200 Hz | 200 to 600 | 600 to 2k | 2 to 8k |
   |---|---|---|---|---|
   | Just past the edge, page | +16 dB | +8 | +5 | +24 |
   | Same, clip with steps | +12 | +6 | +4 | +1 |
   | The whole wind, page | +32 | +13 | +13 | +36 |
   | Same, clip with steps | +26 | +10 | +9 | +4 |

   Between his steps the hiss is louder: +15 dB just past the edge and +20 at the end, by my way of counting. Con 12 counts on the hiss on laptop speakers.
2. **The clothes start at two different places.** Here they flap after about 9 m. In UI-WIND-1 section 3 his coat flies at the edge. One of the two should move.

**Holds up:** 43 s, the edge at 12 s, the whole wind at about 36 s (40 m at 1.63 m/s is 24.5 s), all four loudness figures and all four peaks.

**For the Lead:** Sound, UI and Systems now agree on a howl on a normal day. Your yes is still open.

**Not proved:** how it sounds, and the breaking up of the howl at 10:00. The page says both.

---

## Older check: SND-WIND-1, four wind demos

**PASS WITH NOTES.** The files match the page. The rule "quiet means go" is not true on the way Systems plans it.

Checked at `ee6c1ae76`: the page, the four clips and `wind_light_loop` on `survival/one-1`. I measured them. I did not listen.

1. **"Quiet means go" (line 23) sends him to a top that kills him.** On a normal day demo 1 is almost silent at the crash. SYS-WRECK-4 and 5 have the top kill him in made clothes on that same day.
2. **UI and Systems count on a howl on the normal day.** UI-WIND-1 lines 13 and 89 make it the only warning. SYS-WRECK-5 wants it from the foot of the climb. Here it plays on a bad day only. This goes to the Lead.
3. **No demo has the howl from the foot of the climb.** In demo 4 the change comes at the edge, in 1.4 seconds. SYS-WRECK-5 version 3 now lets the wind grow over the first 40 m past the top.
4. **The bad day is now a bad morning,** over by 10:00 (SYS-WRECK-4 version 3). "A steady howl that never stops" needs an end.
5. **The gain in demo 4 depends on the steps, and the page does not say how it was measured.** My figures, above the edge against below:

   | | 60 to 200 Hz | 200 to 600 | 600 to 2k | 2 to 8k |
   |---|---|---|---|---|
   | The page | +30 dB | +18 | +12 | +6 |
   | Mine, with his steps | +25 | +14 | +8 | +2 |
   | Mine, between his steps | +28 | +16 | +11 | +12 |

**The claim about `wind_light_loop`:** right in what matters, too strong in "one steady note".
- Its strongest note is at 447 Hz, inside the Watcher's 283 to 476 Hz.
- It stands 15 to 16 dB over the sound around it. The page says 17.
- The note moves. Most of the time it is between 415 and 452 Hz. It also gets louder and softer by about 14 dB.
- It repeats every 5.2 s. The game plays it all the time and quieter behind a wall.

**Holds up:** all four loudness figures within 0.5 dB, all peaks, the howl's range (350 to 660 Hz most of the time), no held note in the demos (8 to 13% by my way of counting), and the 45 m fade.

**Not proved:** how it sounds. I did not check the "2 dB over the Watcher" of line 33 or the licences.
