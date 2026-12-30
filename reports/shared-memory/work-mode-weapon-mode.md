---
name: work-mode-weapon-mode
description: 30 Dec DECIDED to try: two modes on one key; work mode = bar of 10 (axe, torch, building, no guns), weapon mode = fixed fight keys, max 2 weapons, short draw time, wake in work mode
metadata:
  type: project
---

Director, 30 Dec 2026 (his own idea, then three answers): the game has TWO MODES switched with one key (he said Tab).

- **Work mode:** today's bar of 10, not rebuilt. Axe, torch (burning stick), sticks, building pieces live here. NO gun may go on the bar. "Yes work mode is right and torch on the bar and axe is also on the bar."
- **Axe can attack** from work mode, as discussed before, but it is not the best way to fight: "Maybe it could work with the swarm. But it wont last the whole game."
- **Weapon mode:** new UI, fixed shortcuts for weapon switch / injector / grenade. Max TWO weapons ("we shouldnt allow more than 2 slot weapon").
- **Short draw time on the switch:** "We can try short draw time" (Lead stand-in 0.5 s).
- **He wakes at the wreck in work mode.**
- "alot of this should be test in the play".

**Why:** the bar and the equipment panel were two systems for the same things; modes keep the bar as built and give the two-weapon limit a home. Torch in hand = no gun, so the head lamp is the light you can fight with.

**How to apply:** first test is cheap and behind a switch (bar hides in weapon mode, fixed keys, gun info as text on the right per [[ui-ammo-and-stamina-picks]]); the big pack rebuild with shaped gear ([[inventory-direction-12-16]]) is separate and not ordered. Check what Tab does today before promising the key. Lead ordered the first test at Coder 6 (Hud).

**30 Dec, key DECIDED:** "I think i want to use tab. It is easy to understand more than other keys." Tab = the mode switch. Tab was the pack (LoopInventory.cs:140, ~40 gate presses) and closed the craft list. Lead's solution, ordered at Coder 6: with play.two_modes ON the pack moves to I, the craft list closes on Esc/F only, Tab does nothing while the pack or a list is open; switch OFF = today (Tab = pack). Lead's first stand-in X is withdrawn. First build: survival/modes-1 d6d821dc9 (compiles, 40/40 Loop tests, laptop run asked).
Director confirmed 30 Dec: the pack on I is right ("Yes. That is right for the pack. For I").
