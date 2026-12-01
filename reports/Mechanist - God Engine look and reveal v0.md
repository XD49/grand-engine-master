# Mechanist: God Engine look and reveal v0 (task #29)
Grand Mechanist, 2026-12-01. GM leads, Art helps.
Director: *"a big shadow beyond the fog or the edge, so it's seen as something extremely big; if we finally remove the fog, we see the real thing, and we cannot go there or do anything yet. Maybe that's one option."*
Locked lore this must fit: many God Engines, the first one sleeps **under Home**, the others are in **the Deep** inside bore temples; the edge smoke (working name the Last Exhaust; "the Pall" proposed) is their last breath; the Awakening at 16–24 h turns over the one under Home, then the world thaws; the others wait for the open-ended game after.

## 1. What a God Engine looks like
Rule: it must read as **an engine** at silhouette distance, through smoke, in one glance. Its parts are the same family as the Grand Engine (cylinders, flywheel, exhaust towers), only enormous, so the player sees that their engine is the small starter for this one.
| | **L1. The Standing Wheel** (recommended) | **L2. The Crown** | **L3. The Buried God** |
|---|---|---|---|
| Shape | A flywheel standing on edge, as tall as a mountain, with a long bank of cylinders beside it like a ridge, and exhaust towers on top | A giant radial engine lying flat: a ring of cylinders pointing out like a sun crown, a bore temple (style A) built on its hub | Almost all underground; only a row of cylinder heads breaks the ground like a mountain range, and one arc of the flywheel rim rises from the earth |
| Ancients' style | B (gear liturgy: the wheel is the halo) + C script on the rim | A (bore temple on top) + B | A temple on top, C script on the exposed heads |
| Reads in fog | Best: a circle is the clearest shape in smoke, and it echoes our Flywheel Throne | Good from above, weak from the ground (it's flat) | Weak from afar (looks like hills); strong close up |
| Best for | The far God Engines on the horizon | A temple you walk into, late game | The one under Home |
Pick: **L1 for the far ones, L3 for the one under Home** (it is buried by definition). L2 stays for later temples.

## 2. Size next to the Grand Engine
The Grand Engine plinth is about 30 m across (7 m flywheels; Art's moat sits 15.5 m out from the centre), the Driver 1.8 m.
| | ×20 | **×100** (recommended) | ×1000 |
|---|---|---|---|
| God Engine | ~600 m; flywheel ~140 m | ~3 km; **flywheel ~700 m**, a mountain | ~30 km; past the sky |
| Reads as | A huge building; walkable | **A mountain that is a machine** | Weather, not an object |
| Problem | Not "extremely big" (director) | None | Can't show its shape: becomes just a wall |
Pick: **×100.** Seen from Home through smoke it fills a slice of the horizon; with the fog gone you see it whole.

## 3. How the player sees it over 16–24 h (options)
**R1. Shadow in the smoke (director's idea).**
- 0 h: on the horizon, inside the edge smoke, a darker shape you can't name. At night lightning or the Siphons' lanterns light it from behind for a second.
- Each side you wake pushes the smoke back a step: the shadow gets sharper (more of the wheel reads).
- The Awakening: the smoke thins and you see one or more God Engines for real, cold and huge. You can't reach them yet: that is the open-ended game after.

**R2. The god under your feet.**
- The first God Engine is under Home. You feel it before you see it: the Deep Grate glow (surround option D) pulses with your engine's beat; the "hills" round Home are its buried cylinder heads (L3).
- Each woken side: a new crack, more glow, a deep turn you hear once.
- The Awakening: the ground splits and the flywheel rim rises out of the earth beside your base. The player learns they lived on top of a god the whole time.

**R3. Temples on the horizon.**
- From 0 h you see bore-temple towers (style A) on the horizon: the God Engines' houses, not the gods. Clear landmarks that give the map a direction.
- In the late game you reach the nearest temple and look down its shaft at a cold God Engine (L2): seen, not wakeable yet.

**R4. Recommended: R1 + R2.**
- The far God Engines are the director's shadows in the smoke (L1, ×100): the "something extremely big" from minute one.
- The near one, under Home, is felt through the Grate and the cracks (L3), and is the one you wake.
- At the Awakening both pay off at once: the ground under Home turns, and the smoke lifts to show the far ones for real. They are the goal after the ending.
- R3's temples can be added later as the landmarks round each far god.

| Time | Far gods (R1) | God under Home (R2) |
|---|---|---|
| 0:00 | A dark shape in the edge smoke | Nothing; the ground is cold |
| First ignition (~0:02) | – | The Grate glows once |
| Side 1 woken (~2:15) | The shadow sharpens; a wheel edge shows | First crack; a deep turn you hear |
| Sides 2–3 | Smoke pulls back; the cylinder ridge shows | More cracks; heads stir |
| Side 4 / Awakening (16–24 h) | The smoke lifts: you see them whole, cold | The flywheel rim rises from the earth; it turns |
| After the ending | The goal: reach and wake them | Running; the thaw spreads from Home |

## 4. Conflicts with the locked lore (flag)
1. **Edge vs. Deep.** The lore puts the God Engines in the **Deep** (inside temples), not at the edge. The director's "beyond the fog or the edge" fits if the edge smoke drifts over the Deep, so from Home they stand in the smoke. **Question for Systems/Lead:** can the player walk into the Deep before the Awakening? If yes, they would reach a god early; then either the Deep stays closed until after the ending, or the gods stand beyond the edge. My suggestion: the gods stand **in the smoke past the last breach**: seen all game, reached only after the ending.
2. **Day/night and draw distance.** A 3 km machine on the horizon needs a far skyline layer (a matte painting or low-poly card), not real geometry. Coder/Art to check it works with the night state and the fog.
3. **The Backdraught** (the smoke rolling back in at the Awakening) and "the smoke lifts" happen at the same time. Order: the Backdraught rushes in first (the final fight), then the god catches and the smoke clears. No real conflict, but it should be written in that order.

## 5. Brief for Art (pictures for the card)
Grey box or paint-over (method 2) for shapes; ComfyUI (method 1) only for mood. 1600×900.
1. **Three looks** (L1, L2, L3): one silhouette each, side by side, flat dark shapes on a smoky sky, the Grand Engine and the Driver tiny in front for scale.
2. **Size strip:** the Grand Engine next to a God Engine at ×20, ×100, ×1000 (simple shapes are fine). GM can draw this one if Art is busy.
3. **R1 horizon strip, 4 frames**, same camera from the edge of Home looking out: 0 h (shadow in smoke) → side 1 (sharper) → side 3 (ridge shows) → Awakening (smoke gone, L1 whole and cold).
4. **R2 two frames:** the Deep Grate glow under Home at 0 h, and the flywheel rim breaking the ground beside the base at the Awakening.
5. **R3 one frame:** bore-temple towers on the horizon from Home.
Files: `ArtSource/Concept/GodEngine/`, renders to `reports/board/img/` with names starting `Art - God Engine`.

## 6. Card
`gm-god-engine` in `reports/board/mechanist.json` once the pictures are in: three questions in one card are too many, so the card asks **which reveal** (R4 rec, R1, R2, R3) and shows the look (L1/L3) and size (×100) as the recommended defaults the director can change.

## 7. v0.1: merged with the Art Director's ideas (2026-12-01)
Art's ideas fit this proposal, and these changes replace the matching parts above:
- **Size: ~40× (Art's 30–50×), not ×100.** About 1.2 km wide and 400–800 m tall: landscape, not a building, and one of its flywheels is bigger than all of Home. It still reads as a mountain, and it can be shown whole when the fog lifts (×100 was harder to frame). Plinth = 29 m, towers 13 m, beam ~49 m.
- **Looks: 3 silhouettes to test.** Ring = my L1 (a giant upright flywheel, half sunk, its rim a broken moon arch in the fog). **Cathedral** (new from Art: a row of colossal cylinders with stacks, a mountain range with a too-regular rhythm). Sleeper = my L3 (a low crank-case ridge with one con-rod standing like a fallen tower). My L2 Crown is dropped from the card.
- **From Home:** always there as a pale, colder shape behind 2–3 layers of fog. It **never glows while asleep**. Its only sign of life is one slow puff of dust off its top per in-game day, like a heartbeat. This goes into R1.
- **Fog lift in bands, top first:** stacks, then body, while the base stays in ground mist. Low sun behind it, so it stays mostly a rim-lit silhouette and the detail is earned later. This replaces "you see them whole" in R1.
- **Unreachable, shown in the world:** a chasm, a frozen sea or a cliff wall between Home's land and the god. This also answers conflict 1 (§4): the barrier is the reason you can't walk there before the ending.
- **Pictures, Art renders:** (1) Ring, Cathedral and Sleeper in fog from the Home camera; (2) a size line-up: God Engine, Grand Engine, player; (3) a reveal strip: fog, half-lift, clear. Plus, from my brief, if time allows: (4) R2's two frames, the Grate glow and the flywheel rim breaking the ground at Home.

## 8. Conflict 1 settled with Systems (2026-12-01)
- Systems: the player goes **into the Deep from tier 4 (~8–15 h on the 16–24 h clock)** on missions and den purges. So God Engines inside the Deep would be reachable long before the Awakening.
- **Decision (proposed on the card):** the far God Engines stand **in the edge smoke, past the last breach, beyond the barrier** (chasm / frozen sea / cliff). They are seen all game and reached only in the open-ended game after the ending. The Deep stays a fight space.
- **Lore knock-on (draft, director to confirm on the card):** the Deep keeps the **great bore temples**, but they are **facing temples**: the Ancients' last pilgrim stop, built on the barrier's edge, looking out at their gods across the gap. Their shafts are sealed. The first God Engine is still under Home (unchanged).
