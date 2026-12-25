# Check: FULL-MAP-1, the mended map (Coder 2)

**PASS WITH NOTES.** The notes of my last check that were Coder 2's to mend are mended. One line on the page is out of date, and the game fault found on the way must be run again on the newest play branch.

**Update, `50a5da7dc`: all five notes are on the page. Only the page changed.** The climb hang stays open: nobody has run that walk on a build with the leg fix.

Checked at `77a8eb3ca` on `survival/map-1`: the page, `gate.txt`, the changed code in `FullMapRig.cs`, and all eleven stills. I ran no Unity and did not open the clip. Newest park note: add 223.

1. **"The game starts at noon by default" is out of date.** This branch is cut from `5db476ec6`. The play branch has started at 20:00 since `e613540cb`. After a join, still 7 (night) is his first look, not still 8. Weak point 2 and the picture table must change.
2. **In still 7 the frost hides both bars.** His warmth is 38 there. The build page keeps only these two bars, and by note 1 this is the first look he gets. The frost is the HUD's own, not the map's. The page does not say it. This is the old question "frost over or under the HUD", still open.
3. **The climb fault was found on a build without Coder 6's leg fix.** The log lines are clear: he is in "climb wall up" on the snow, and the only things named beside him are the ground and his own unseen capsule (`body keep-out`). `430eaab07`, now in the play branch, makes the climb ignore that capsule. It may be the same fault, but nobody has run this walk on `e355da9f3`. Until then it is an open bug.
4. **Two cost numbers are off.** The page says a mean of 0.4 to 1.2 ms a frame. The log has 0.1 (still 6) to 1.4 (still 7).
5. **"No warm spot in the real night" also holds at lower wind.** The page names 4.5 to 6 m/s. Still 0 has none at 2.8 m/s either.

**Holds up:**
- V: the log shows 3 sticks shaved the old way and 0 now, and he shaves on once the map is down.
- 124 keys pressed one by one, none heard. The code empties each key event while the map is up, with no list of keys.
- A found sleeper is saved and loaded, 1 of 1. The windy night check ran at 6 m/s: at most -19.3 degrees beside a 2.1 kW fire, no amber.
- Amber at the rim: 453 dots, 0 on a wrong side, and still 9 shows it.
- Machines: 150 read, 0 missing; 123 jumps, all under the arm. The charger's hit drops the map in the same frame.
- The labels lie on nothing in all eleven stills. What was set by hand is written on each.
- The switch is off on disk. It merges with `e355da9f3` without a clash. Outside its folder only `LoopHaul.cs` changed.

**For the Lead:** the warm spot in a blizzard is still the open card ui-radar-5. The ring size and brighter colours still differ from the page the director locked.

**Not proved:** the sledge rope, his own blast, a real raid in a blizzard, a real hold by the Watcher, a build, and the map on the newest play branch.

## Older check

# Check: FULL-MAP-1, the full map built

**PASS WITH NOTES. It follows the locked build page. Mend note 1 before he plays it.**

Checked at `a5b8b376d` on `survival/map-1`: the page, all the map's code, `gate.txt` and the eight stills, against `BUILD-RADAR-4.md` and its two pictures. I ran no Unity. I did not open the clip. Newest park note: add 218.

1. **V still works under the map.** Holding V with a stick in hand shaves it into kindling while the map covers the screen (`Loop/LoopWood.cs:142`). V is not in the map's key list (`FullMapRig.cs`, `acting`), and the shaving does not ask whether his keys are held. The build page says he stands still and that a key that acts drops the map. This is read from the code, not run.
2. **Saving a found sleeper is not proved.** The save test ran with none found: "0 of 0 sleepers" (`gate.txt:39`). The page only says "Saved and loaded". Walked ground and the radar were saved and came back.
3. **The windy night check was not run.** Build page check 4 asks for wind 6 m/s in the open: no amber, and the number under 0 beside the fire. The gate's night check had 0.5 m/s. The stills at 4.5 to 6 m/s show 1 and 0 warm dots, but nobody stood beside a fire there. The page says "clear dusk weather" but does not name this as missing.
4. **Amber at the rim has not been seen.** The code draws it. No gate line tests it and no still shows it. The page does not say so.
5. **The gate stays green when the charger misses.** It then only prints "not proved" (`gate.txt:35`). The page says this. The gate should go red, or try again.
6. **Not tested by the gate:** machines jump only when the arm passes, faults never move a machine, and the dead side hides no machine. The code does all three right.
7. **Still 6 says the machines were set by hand, but none is drawn.** `gate.txt:55`: machines drawn 0.
8. **At low warmth the frost lies over the two bars.** In still 3 (warmth 30) they are almost unreadable. It is the HUD's own frost, not the map's. The build page keeps only these two bars.

**Holds up:** the switch is off on disk. Outside its folder only `LoopHaul.cs` changed. It merges without a clash with `survival/sleeper-1` and `survival/foot-prints-1`. The numbers on the page match the log. A bite, a charger's hit, his own blast and a knock-down drop the map; cold does not. A new land clears the memory, and a load reads it back. The page's own changes from the build page are named there: ring 1170 px, brighter reds and ice, two dots at the amber's edge, amber up to 8 s old.

**For the Lead:**
- On the game's real night the map shows no warm spot. That is the open card ui-radar-5. Still 1b shows the other choice, and it is one setting (`openFire`).
- The ring size and the brighter colours differ from the page the director locked. They follow its picture. Tell him in one line on the card.

**Not proved:** the rope, his own blast, a real raid in a blizzard, a real hold by the Watcher, a build. The page says all five.
