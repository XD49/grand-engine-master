# Systems: ship-to-beam beat (GM ask for the REV view)

**Verdict: keep `ship_beam_delay_s` at 1.6 s.** It fits the shift and spool rules and blocks nothing. (2026-12-02, office-Systems)

## Why it fits
- **Shifts and gas only happen during a burn. The ship ends the burn.** When a ship lands mid-spool, the shift is counted first (`EngineCore.cs:708`, SettleSpool), and a held release is dropped (`queuedShift = -1`). So the 0.6 s spool and the "no pause after a shift" rule are done before the 1.6 s starts. Nothing in the beat touches the gas.
- **The next burn is never blocked.** If the player ships again before a waiting beam has fired, that beam fires at once (`EngineCore.cs:716`). If the engine runs again, the camera leaves the B2 shot (`IsoCamera.cs:121`).
- **The camera needs at least 1.2 s.** The R1 → B2 glide is 1.2 s (`relic_cam_ship_s`). At 1.6 s the camera sits still for 0.4 s before the beam, which is what the GM's panel J needs. Below about 1.4 s the beam fires while the camera is still moving.

## Range for tuning
- **1.4–2.0 s.** Below 1.4 the beam lands mid-glide. Above 2.0 the camera beat after the ship gets long: with the beam hold 1.0 s and the glide out 1.1 s, 1.6 already makes **3.7 s** before the play camera is back.
- If the director finds the whole beat too long, cut `relic_cam_beam_hold_s` (1.0 → 0.6) before cutting the 1.6.

## One thing to watch (Coder, not a Systems change)
- The rev-playtest lock blocks walking "until the payout ends". If that lasts until the camera is back, the player stands still for about 3.7 s after every ship. That is fine for the hero moment, but check it on the next director play. With fast chained burns late in tier 1, it may start to feel slow.
