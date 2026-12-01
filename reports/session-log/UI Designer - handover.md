# UI Designer: handover

Updated 2026-12-02 (first session).

## Doing
First job (UI audit + HUD v1) is **done as a draft** and sent to the Lead with a draft board card. Waiting on the director's answer.

## Done
- `reports/UI Designer - UI audit and HUD v1.md`: audit of every on-screen element (build, burn, fight, debug), HUD v1 for build / burn at the Pulpit / fight, the Blow-by warning, text hierarchy v1, moments list v1, open questions, draft card.
- Pictures in `reports/board/img/`: `UI Designer - UI audit today.png`, `- HUD v1 build mode.png`, `- HUD v1 burn at the Pulpit.png`, `- HUD v1 fight mode.png`, `- Blow-by warning beats.png`, `- Text hierarchy v1.png`, `- Moments list v1.png`, `- HUD v1 layout options.png`.
- Mockup sources: `tools/ui-mockups/` (Python writes HTML, headless Edge renders the PNG; `python build.py` etc. from that folder; outputs go straight to `reports/board/img/`). `scene.py` = iso scene, `mock.py` = shared HUD pieces + render, `hud.css` = levels and palette.

## Waiting on
- Director: the card (A four corners recommended).
- GM: *ratio* / *rhythm* / the burn "cards" word / "Take up arms".
- Systems: ammo or not; Blow-by beat timings; which moments exist in M1.
- Art: style check (palette use, stand-in font Bahnschrift), FULL stamp and frost ring as world decals.
- Lead: add the UI Designer's tasks to `Studio - Work list.md` (audit + HUD v1; next: research write-up, icons, engine instruments).

## Next (in order, after the card)
1. Short Coder spec for HUD v1 once locked (layout, states, sizes, which fields it reads; the F12 debug flag first, it's cheap and cuts most clutter).
2. Research write-up (job item 1): Factorio, Helldivers, PS2 HUDs, copy / change / drop.
3. Engine instruments on the Pulpit (rev dial face, shift lights) with Art.
4. Icon set for hotbar items.
5. Clickable mockup (artifact) if the director wants to try the HUD on the phone.

## Notes
- Locked rules that shape the UI: no wave text (sys-first-raid), hide casino words, Blow-by is sound and sight only (GM), the lever/Pulpit above the centre output, trays (2 intake + 1 output or 5).
- Today's breach banner shows "wave 1/3": flagged in the audit as breaking the no-wave-text rule.
