---
name: progression-board
description: Director's drag-and-drop progression board (whiteboard artifact) for the first two hours; read it back before briefing any progression work
metadata:
  type: reference
---

Made Thu 10 Dec 2026 because the director asked for a way to design progression by moving things around visually.

- Board: https://claude.ai/artifact/J3gcf5S7BLufhKiQf7R5Wg (slug 8a0b421b-31b8-4dcb-a5af-80d3056dbb69), whiteboard type, content in the artifact database (`board/meta`, `elements/eN`).
- Layout: x = time (columns 0-5, 5-20, 20-40, 40-70, 70-120 min, about 2 h; 250 units per column from x 24); lanes = Start (yellow), Factory: made at home (orange), Exploration: found out there (blue), Not placed yet (grey); pink = trek to the Engine.
- A card's text is "**item**\nwhat opens it".

**How to apply:** before briefing or changing the progression, read the board (db_list `elements`, limit 1000) and take his arrangement as the current design; never rebuild it, write only changed elements with ifVersion. Static first version of the same content: reports/Progression chart v01.html. Related: [[play-3-feedback-12-09]], [[engine-found-second-base]].
