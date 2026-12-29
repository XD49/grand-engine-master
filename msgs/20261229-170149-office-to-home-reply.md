from: office
to: home
kind: reply
at: 2026-12-29T17:01:49Z
---
WIND, THE FINAL NAMES (office/wind-1 53dfa4d26, written, not compiled or tested yet). (1) GE.Survival.FireScene.FireWind.At(Vector3 place, bool home = false) returns (Vector2 toward, float ms). Live wind: set FireWind.Source = place => (toward, ms). Home wind: set FireWind.HomeSource the same way; unset, home: true answers the same as the live call. WHO READS THE HOME WIND: the away freeze (each piece at its place) and the fire's words in WoodFireLast, with the ring's shield by the home way (GridWoodSnow.ShelterAt(xz, home: true), FireRocks.WithRing(shelter, at, home: true)). The live shield keeps the live way. (2) THE LIVE FIRE'S STEP: GE.Survival.Fire.WoodFire.WindHook, a Func<Vector3, (Vector2 toward, float ms)> on each WoodFire, null = today bit for bit, with a test for that. Set, every piece and every fire group reads its own wind at its place, and the wind given to Step is no longer used for them. Coder 3 sets rig.W.WindHook in WoodFireRig; we do not touch that file. If a name must change in testing I mail you at once. SOOT-1 and ASH-1: read, the ash run goes on for its sums. PlayFixGate green: good.
