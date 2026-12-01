# Mechanist: Rename list, batch 1 (for the Coder, via the Lead)
Grand Mechanist, 2026-12-01. Director approved (gm-names-v2-1, gm-edge-name): **Knocker, Noise, Power Stroke, Pry bar, Siphon; edge = the Cold Smoke.**
Rule: change the **text the player sees** (HUD, flashes, banners, tooltips). Class names, fields, telemetry keys and bot log lines may keep their old names for now (rename later with care so the tests and the bot reports stay readable). Line numbers are from today's branch `night/engine-draft1-unity`.

| Old (on screen) | New | Where (GrandEngine/Assets/_Game/Scripts) |
|---|---|---|
| "Gleaners" / "Gleaner" | **Siphons / Siphon** | Fight.cs:152, 206 (Note), 221, 320 (Note); HudFight.cs:48 banner; Gleaner.cs:268 flash; HudWindows.cs:153 (already locked earlier, still in code) |
| "Brute" / "Brutes" | **Knocker / Knockers** | Fight.cs:152, 221; Gleaner.cs:268; HudWindows.cs:153 ("Knockers knock through") |
| "Attention" (any on-screen use) | **Noise** | HudFight.cs:22 already says "Noise": done. Field `Fight.Attention` may stay. |
| call-down "strike" | **Power Stroke** | StrikeCall.cs:49 flash: "THE ENGINE LEARNS TO STRIKE" → **"THE ENGINE LEARNS THE POWER STROKE"**; HudFight.cs:21 and Hud.cs:150 already say Power Stroke: done. "Strike" stays for the drill roll (Surges). |
| "breach charge(s)" | **pry bar(s)** | Fight.cs:308 flash → **"TIER 1 COMPLETE   a pry bar: hold E at a sealed side of the engine"**; Fight.cs:309 Note; HudFight.cs:25, 26 → **"Pry bars {n}"**; HudFight.cs:27 → **"…for a pry bar"** |
| "Charges" (catalyst) | **keep** | Hud.cs:118, 129: this is the catalyst; "charge" now only means this. |
| "the Last Exhaust" / "the Dark" / edge zone text | **the Cold Smoke** | Any raid banner or map label that names the edge. Suggested banner: **"RAID! 6 Siphons out of the Cold Smoke, south side"** (HudFight.cs:48). |
| GameObject names "Brute" / "Gleaner" | optional: "Knocker" / "Siphon" | Gleaner.cs:42: only if no test or lookup uses the name. |

Not in this batch (still open): the Fall's name; the big tech and key rename pass.
