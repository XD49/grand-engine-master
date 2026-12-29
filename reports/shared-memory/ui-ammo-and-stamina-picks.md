---
name: ui-ammo-and-stamina-picks
description: 12-23 director picked UI 1A (climb stamina line beside him) and 2A (ammo on the belt + by the aim point) with a glowing line on magazines
metadata:
  type: project
---

12-23, director, on the UI Designer's UI-NIGHT-1 mock-ups (`reports/ui/ui-night-1/`):
- Climb stamina: "1A agree. For climbing" = a thin line beside him, red below 30. Ordered from Coder 6 with panel sliders.
- Ammo: "I think i like 2A too. However we would need alot of design solution to make it work. Maybe magazine has a glowing line." = spare magazines on his belt + rounds shown near the aim point; his idea is a glowing line on each magazine so it reads in the dark.

Lead's reading (mine): he likes information carried on the body, near where the eyes are, and lit so it works in the dark (fits [[dark-world-light-is-the-tool]], [[no-comic-gauges]], [[lead-judges-ui-information]]). The glow line could also show rounds left in the loaded magazine.

**How to apply:** 2A is NOT ordered for building yet. UI Designer runs UI-AMMO-2 (design solutions with the glowing line, three versions to pick from, `reports/ui/ui-ammo-2/`). Bring him that before any coder builds ammo UI. Belt and magazines need Art and fit [[modular-character-equipment]].

**12-23 (director, on the fed/injector body-light pages):** "UI. Dont forget the heater too ? I still like the design. Dont know if we take it from firemaker or not. But the design is still there." So every body-UI page must include the heat pack on his back ([[pack-is-a-kin-corpse]], [[cold-hurts-and-back-gauge]]); its origin (fire maker corpse or not) is open, the design is kept. UI Designer ordered UI-BODY-1 (`reports/ui/ui-body-1/`): all lights on him with the heater worn, merge to stay under ~4 light sets, one colour rule. Fed display pick (wick etc.) waits for that page.

**12-23 evening, REPLACES 2A and the glowing-line idea (director, after seeing the body-light pages):** "I dont like the idea of magazine and things on the body now. I like only the heater. Can we have the right side as the information of guns and ammo and injector instead ?" So: body = heater ring only. Screen: left bottom = life bar + state row (Fed/Heated/Sheltered, no names, detail in inventory); right bottom = gun, ammo, injectors. Stamina 1A line beside him stays. UI Designer ordered UI-HUD-1 (`reports/ui/ui-hud-1/`). See [[practical-ui-first]].

**12-23 on UI-HUD-1 (`reports/ui/ui-hud-1/`):** "gun can be to the most right. And injector can be on top and have countdown number sit above that." Gun block at the far right edge, injector square above it, its wait countdown above the square. Being redrawn.

**12-23 (director):** "I like the current layout of the whole screen right now (not the look yet, its too clean)". Layout APPROVED (state row bottom left above life bar, item bar, gun far right, injector above it, countdown above). Look is open: UI-LOOK-1 ordered (three looks, worn field equipment, Frontier v01 mood).

**12-23 look PICKED (director):** "I like B Cold tube the most.. lets just go with it first.. I might want the radar I was telling you since the beginning as the map next too." HUD look v1 = B cold tube (CRT readout); the old scope rule (one glow colour, no typed text) gives way for the HUD. UI-TUBE-1 ordered: B across the whole layout + CRT radar map ([[fog-and-crt-map]]).

**12-23 DECIDED (director):** "we can remove the minimap... only open full map when press m". No corner radar/minimap; the CRT radar is the full map only, on M.

**12-23 late, look CHANGED (director, after seeing UI-TUBE-1):** "cold tube only work for the gun and injector. For the shortcut tools bar the old metal looks fits more. Can we try direction with all UI have metal bracket (same as the old health bar with ice i approve, not this current one)... some cold tube slot in there for certain things, like the guns and injector amount. But for items in shortcut we would need real image of the item, so it easy to recognise." So: metal brackets everywhere (old approved iced life bar family), cold tube only as inset windows (rounds, injector), item bar shows real item pictures. A TRY, not decided: UI-FRAME-1 ordered. Full-tube B is superseded.

**12-23 night verdict on UI-FRAME-1 (metal brackets try):** "I still dont like it.. it looks like cheap graphic". He wants a layered Photoshop file (background + each UI part as a movable layer) to adjust himself and hand back: UI-PSD-1 ordered, with a script to read his edited file back. Item icons "looks fine", wait for real objects; kindling = a crumbled pile, not neat, icon AND ground model (ART-KINDLING-1). HUD look is still OPEN.

**12-23 night direction (director, with a Diablo II inventory screenshot as reference, saved at reports/ui/ui-3d-1/director_reference_rendered_frame.png):** "I want it to be more realistic.. can we try the more realistic look and design how the screen will look with the metal bracket with real 3D?" HUD hardware to be modelled in 3D and rendered to sprites (frame as a real object, slots as recesses), in our frozen bolted steel, not the reference's gothic style. ART-HUD-1 ordered from Art; UI Designer swaps the rendered sprites into the layered PSD (v2). A try, not decided.

**12-23 night DECIDED (director):** "I also want the shortcut UI to be align to the bottom... now it have a little bit of gap and it make it feel like it blocking more of the view." Item bar flush on the bottom screen edge, no gap; my reading (Lead): anchor other edge parts to their edges too, shown for his check.

**12-23 night, the HUD quality bar (director):** "The UI need to be detailed and real grimes looks and felt like it belong in this world". Judge every HUD try against this: detailed, real grime with a cause, same material and wear as the world's wrecks; drawn/clean = "cheap graphic".

**12-23 standing verdict (director):** "Currently everything looks too clean. That is all I ask." Nothing in UI or art may look clean or new. Radar glitches are an upgrade path (better tube = fewer glitches) but even the best "still needs to look not too clean".

**12-23 night verdict on ART-HUD-1 (rendered 3D metal, dirt pass):** "I like the look of dirt pass full", "the looks is quite right now" = LOOK accepted, full version. NOT accepted: layout, "so many heights and no alignment... It needs alignment" (UI-GRID-1 + ART-HUD-2 ordered). New idea to try: bars "more like a barometer... a glass container", combine glass + gauge + old metal + screen (glass tube with a level, not a needle dial). Injector count same size/style as other item counts. Ten slots kept.

**12-23 late, director on UI-PSD-1 v4 (c3e51e463):** "I like All look. Looks is really nice." Look APPROVED (do not change it without him). Stamina = **Option B** (glass by his hands; replaces the 1A line). His idea, to TRY: "gun can get its own double height space and we can move the injector inside instead" (sketch: reports/ui/ui-psd-1/director_sketch_gun_block_12-23.png). Lead agreed to try it, with cons: taller block covers more lower-right view; needs a no-gun state; countdown needs a place.

**12-24 DECIDED:** cold on the HUD = the second AMBER warmth bar under the red life bar ("I like the new amber bar"). This REPLACES the 12-14 rule "ice creeps over the red life bar". Gun block: taller versions A and B both rejected: "I like 'today approved' the most. So no to A and B." The v4 gun block + separate injector above it STAYS; the double-height idea is closed.

**12-24 director idea (to draw, UI-TOP-1):** an EYE at top centre whose opening is the Watcher's attention / wanted meter ("gives a sense of being watched"); feels-like must move elsewhere and wants an analog barometer-style read. Lead's picks proposed: eye hidden until the Watcher is aware; glass spirit thermometer with a zero line by the amber warmth bar; wind as a cloth strip; frost on HUD glass. Not decided.

**12-24 UI-TOP-1 REJECTED: "I think the UI is not going well this pass. Can we retry again."** His three points: (1) feels-like + wind direction go BACK to top middle, combined into ONE element if possible; (2) the eye (Watcher attention) presented another way, "maybe it is not mechanical", wants ideas; (3) the state row must hold many more than 3-4 states (wet, oiled...): how does it fit. Mechanical eyes A/B/C and corner temperature A-E dropped. Retry = UI-TOP-2 (UI Designer). Lead's ideas given to him: number in a wind ring; the Watcher's own white light / light from the screen edge as the eye; states that explain the temperature live on the weather element, body states in the row, full list in the pack.

**12-24 UI-TOP-2 picks (88c0e608b, reports/ui/ui-top-2/):** weather = A, a ring round the feels-like number at top centre (tooth = wind side, more blocks = stronger): "I like A". Watcher attention = 5, the white halo closing round the ring: "I like it (can make the wanted line a bit thicker)". States: "Actually I like it at the top more. Smaller and just for us to know we have something. I don't like to have it crowd in the bottom left. Is it possible to move all to the top?" -> all states to the top, small; bottom left keeps life + amber bar only. Layout mock-ups ordered as UI-TOP-3 (risk: halo rays cover the signs; timers too small).

**12-24 DECIDED (UI-TOP-3, main 4f98a6bea; director: "For UI i like all your pick"):** all states at the top on thin rail C clear of the halo; wanted line 8 px; state times shown as a shortening line, not numbers; what hurts him stands nearest the ring, bad left, good right. Weather ring A + halo 5 from UI-TOP-2 stay. The four SYS-STATE-1 rule questions are still open.
