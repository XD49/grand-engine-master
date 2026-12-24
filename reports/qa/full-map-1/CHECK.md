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
