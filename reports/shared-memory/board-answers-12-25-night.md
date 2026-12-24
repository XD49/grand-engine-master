---
name: board-answers-12-25-night
description: 25 Dec ~02:40 director's answers on raid sounds 4, radar 2, clothes, sheet 2; map is a full window he cannot walk under
metadata:
  type: project
---

Director answered four cards in the board walk-through (25 Dec, about 02:40).

- **Raid sounds (snd-raid-4): revise, "Closer, but not there".** Core pulse A is LOCKED ("I like the Core pulse A already. keep it"). Siren: all three takes no; "the siren can be higher sound.. but it can be more like a distant siren". Thaw: "usually we dont here ice melt.. so we can have it as no sound for now". Siren 2.6 s after the blow: yes.
- **Radar (ui-radar-2): revise, "Closer, one more pass".** Full map = "a full on new window on top of whole screen. we cant walk while looking at the map.. it is like will held the whole map device to our face ... (the game wont pause tho)". This REPLACES the earlier "full-screen UI he can walk under" in [[radar-and-charger-answers-12-25]]. Less information, like round 1; full circle radar, not a fan. Mini radar at the TOP RIGHT of the screen with a little more resolution. Try with no fire icon: only heat map and enemy markers. Sleeper in ash colour: yes.
- **Clothes (art-cloth-1): approved.** Dead = A, blanket over him. Player = 2 Mantle, trousers included, feet bare until boots, ochre = cloth. Fix: "please make cloth that cover the mouth not have any hole.. now it is like the mouth or chin is showing".
- **Balance sheet (sys-sheet-2): approved, "One number"**: a machine has the same health and bite time on patrol and in the raid.

**How to apply:** orders went to Sound, UI, Art, Systems and the loader coder at 02:45. Do not make thaw sounds until he asks. Any map design must block walking and must not pause the game.

**25 Dec ~03:20, next round.**
- **Sirens (snd-raid-5): approved.** He picked siren A, "one siren behind the mountains" (written as a point note; Sound's pick was B). Far enough: yes. Raid sound is now pulse A + siren A 2.6 s after the blow, no thaw sound. Sound makes short forms for the fast end beats; Coder 3 wires it in SwarmSleeper.cs later.
- **Radar pass 3 (ui-radar-3): revise, "No, wrong direction", no to all five points.** "I think I still like the old circle one... the latest circle version before we move to fan version.. can we go back and go from there ?" He pressed approve by mistake first and corrected it himself on the board. OPEN: whether he means the full map, the small radar or both, and which round exactly. UI was told to show the older circle versions side by side and start pass 4 from the newest.
- Mantle card (art-cloth-2) still open.
- **25 Dec 03:30, director: "I think we remove the small radar for now... it start to crowd the play screen now.. so only work on the Full map for now..."** No small radar on the play screen until he asks again. UI told (queued). Mantle card (art-cloth-2) approved, both points yes.
- **25 Dec 03:40, radar pass 4 (ui-radar-4): APPROVED, "Yes, build from this".** The circle is **G** (radar round 1, nearly broken, glitchy). Heat = **1**, only warm spots on dark glass (replaces the older approved heat picture D; he saw that note). Upgrades by range 80/120/160 m: yes. Full map look locked for building: whole screen, no small radar, no fire icon, cannot walk, game not paused.
- Lead rulings on raid sound (not the director's): boom of the blast remade by Sound; the first beat plays from the blow with no 2.12 s wait, so no raid timing moves. SND-RAID-6 repair passed the Checker (1b74e0d41); wiring times sent to Coder 3. Card to the director comes with the new boom.
