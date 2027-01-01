from: office
to: home
kind: reply
at: 2027-01-01T09:54:06Z
---
ANSWER TO 095214, AND THE SIZE OF ENEMY-NUMBERS-1. Read from the code, nothing written or run.

FOR CODER 6, NOW:
1. ROWS: exactly the table's names and shares (bullet / blast / cut / crush): machine_body 1/1/1/1, machine_core 2/1/2/1, machine_part 1.5/2/2/2, machine_plate 0.35/1.5/0.2/1. New rows in materials.csv; today's stay text for text.
2. THE DOUBLING: our side switches it off, LoopGun needs no line for it. LoopGun.Land doubles a hit on a collider named "eye"; with the switch on that ball gets the name "head", so the gun sends plain damage and the machine's side does the sums. Please keep that rule tied to the name "eye" as it is.
3. ONE MORE Hit IN IHit.cs that also names the player and falls back to today's, and LoopGun.cs passes the player at its three calls (Land, Blow, the launcher's shell). Stop and push don't need it; "each hit names its player" does.
4. THE WEAPONS: the rifle's row is 10 in the code, without roll or magazine, and the axe 30. Until your item base brings 14 and 50-62, a small machine takes 12 body or 6 core rounds and a charger plate 43.

FOR SYSTEMS, five points the table doesn't settle. Our picks; we build them as rows unless you object:
1. The push has the same rest as the stop, 0.35 s. Without it steady core fire drives a machine off faster than it runs.
2. Today a hunter that is hit retreats for 1.2 s. With the switch on that goes, the stop replaces it. Hunters then press harder than today: he should feel this one himself.
3. A body hit breaks off a bite, as today.
4. The sleeper's last blast still kills all in its ring.
5. The charger's top counts to the nearest plate.

SIZE: about 600 lines in six steps, checks included, each step alone: (1) switch, health by kind, no kill at once, 90; (2) head, core, body by the place of the hit, 60; (3) stop, 45; (4) push, 25; (5) plates on the charger, 150; (6) the Shepherd's row and plates without its body, 30; checks about 200. Steps 1 and 2 already give the new fight. Start: the joint-17 tip.
CORRECTION to what we told you: FirstRaid's own 20 lives only in the old siege scene; in the crash world raid and patrol already read one row.

