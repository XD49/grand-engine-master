# UI Designer: final push HUD + Valheim navigation, mockups v01 (6 Dec)
Read with: `reports/explore/Systems - Final push v02 (director's design).md` and §0 of `GM - Storyline v07 (roadmap).md`.

Pictures (in this folder, made by `tools/ui-mockups/push_nav_v01.py`) are 1080p, third person. The backgrounds are grey-box renders, upscaled. The screen uses engine words only and no casino words. Red marks danger only: the deep shift steps and a low hold ring.

## 1. The final push HUD
**Pictures:**
1. `UI - Final push HUD 1 lever v01.png`: at the lever, revving. Step 4 (x1.4), the strain bar climbing, the hold ring full (0:50).
2. `UI - Final push HUD 2 wall v01.png`: out on the wall, fighting. The hold ring is low (0:07) and turns red. The whistle-tone rises in the last 10 s (Systems §1d), and step 4 still holds.
3. `UI - Final push HUD 3 stall v01.png`: a stall. The shift steps are gone (x1.0) and the ring is empty. A STALL band shows the crank rhythm bar (3 / 10 s), and a toast says "West face scarred: −5% for this push".

**One plate at the top centre, 3 rows:**
- **TURNOVER:** the 6-minute bar, with "m:ss to go" at the current rate.
- **RATE:** a 0-125% scale with a bone mark at 100. The needle is green at or above 100 and amber below, with the % on the right.
- **SHIFT:** 8 pips; 1-2 are yellow (the safe edge), 3-4 orange, 5-8 red. Unlit pips keep a faint colour line, so you can see where the red starts. Then "x1.4".
  - **STRAIN** is a small bar to the right that fills to 30, where a face knocks. It shows only at the lever and during the stall; on the wall the plate drops it to stay short.
- **The hold ring** (Systems calls it the bonus timer) sits under the plate: an 84 px ring round the lever glyph, with the seconds inside and "HOLD" below.
  - Yellow while the time drains; red under 10 s, together with the tone.
  - When it hits 0 the steps fall one pip every 5 s, and you see each pip go out.
- **The rest of the HUD:**
  - Push-only: the stall band, and the scar toast at the bottom left.
  - Unchanged: the hotbar, the held-item line, ROUNDS and BODY.
  - Hidden during the push: the tray plate and the corner heat gauge. The push plate replaces them, and you are at Home anyway.
  - There is no objective text and no markers.

**Choice: where the hold ring lives** (`UI - Final push hold ring options v01.png`)
- **A (pick): a ring at the top centre, under the plate.**
  - It is one place to look for everything about the push. It keeps clear of the crosshair, which has 60+ Swarf to aim at, and it is big enough to read from the walls.
  - The tone carries the last 10 s, so you don't need to look.
- B: a thin arc round the crosshair. You can't miss it, but it covers the aim and fights with the hit marks. It's an option for accessibility.

## 2. Navigation, the Valheim way
**The map (M):**
- It shows explored ground only; everything else is dark fog.
- Pins are placed and named by the player: right click, then type a name.
  - 4 pin shapes: dot, cross, pick, triangle.
  - Click a pin to rename or remove it.
- **Home is always shown** (the Engine glyph, in yellow).
- It also shows the player arrow and north.
- There are no objective markers, no quest icons and no auto pins for ore or nests: you pin what you found.

**Choice: the map's look**
- **A (pick): ink on bone paper** (`UI - Navigation map A v01.png`). Water, land and hills read at a glance, and the edge of the fog reads as "drawn as far as I've walked", which is the Valheim feel and fits the lonely tone.
- B: an etched cast-steel plate (`UI - Navigation map B v01.png`). It matches the HUD plates, but water and land are hard to tell apart, and pins are harder to read.

**Choice: the compass** (`UI - Navigation compass options v01.png`). It shows Home's direction only, as a yellow square tick. There are no metres (metres only as an accessibility option, Lead call 12). Nothing else is shown on it: no pins, no markers.
- **A (pick): a strip at the top centre** (640 px, 160° shown, N/E/S/W and ticks). Your eyes are already up there while you walk, and it hides inside Home during the push, where the push plate takes the top centre.
- B: a small dial at the bottom left above BODY. It is quieter, but you have to look down to read Home while you run.

## 3. Picks in one line
Push ring **A** (centre top); map **A** (ink on bone paper); compass **A** (top strip). The names are working names; the GM names them.

## 4. v02 (6 Dec, after the Lead's review). Lead calls: ring A, map A, compass A; the director can overrule
Script: `tools/ui-mockups/push_nav_v02.py`. The v01 helpers got a style "C" and ring width options; the v01 pictures are unchanged.
1. **Map A, colder:** `UI - Navigation map A v02.png`.
   - The paper is a step greyer (#C0BFB9) and the ink is cold grey.
   - The lakes are frozen: pale ice (#DEE4E6) with thin crack lines, no blue water.
   - The tree glyphs are now **Stems**, thin ink rods.
   - The fog is colder and darker. It reads as a lonely survey sheet, not a treasure map.
2. **The hold ring on bright snow:** `UI - Final push ring on snow check v02.png`, v01 and v02 side by side at 0:07.
   - The v01 ring already read, because its dark disc carries it on snow.
   - v02 makes it safer anyway: a 14 px arc (was 10) and a near-solid back-plate (alpha 245, was 200).
   - The wall moment is re-rendered with it: `UI - Final push HUD 2 wall v02.png`.
3. **The stall band shows beats, not seconds:** `UI - Final push HUD 3 stall v02.png`.
   - Systems §1c says "8-12 s of rhythm cranking (S1.3)", knob `stall_crank_s`.
   - In S1.3, progress only moves when a crank lands on the beat, so the band shows **one pip per beat landed** (3 of 10), with no number and no "s".
   - The pip count = `stall_crank_s` at about one beat per second. If Systems changes the beat rate, only the pip count changes.

## 5. Open question (not solved here; the Lead takes it to the GM and the Level Designer)
**A fully explored map would show that the world is one Engine before the ending's pull-back reveals it.**
- Possible ways out:
  - a zoom limit, so you never see the whole map at once;
  - a hand-drawn roughness that blurs the big shape;
  - the map only drawn around pins and paths;
  - fog that comes back far from Home.
- The UI can do any of these. The choice belongs to the GM and the LD.
