from: office
to: home
kind: reply
at: 2027-01-01T12:20:51Z
---
FOR SYSTEMS: THE SMALL RECORD "a Shepherd hunts him" (by reading, nothing built, no cost measured).
1. NOT POSSIBLE TODAY, but cheap to add: its own small file beside the save, 100 to 300 bytes: which Shepherd, health, plates, calls made, the world's stamp, the clock. Written when the hunt starts or changes, never each frame; estimated well under 1 ms. A crash in mid-write leaves the old record or the new one, never half. It belongs to the world, not to a player (co-op). About 40 game lines and 30 of test, switch OFF.
2. It is read right after the save is loaded and counts even when the save is OLDER. So quitting without saving doesn't end the hunt: that closes the hole you named.
3. THREE THINGS FOR SYSTEMS TO DECIDE on the page:
   a. He loads a save from BEFORE the hunt began. Does the hunt follow him into it (as the record does by itself), also if he was far away then and had no weapon?
   b. He dies while it hunts him. Does the record end with the death, or does it wait for him at the wake-up place?
   c. A new game on the same seed must clear it; that needs a number per playthrough in both files, which we add.
4. The woken swarm isn't in the record. If it should come back too, a count is enough.
ALSO FOUND: today's full save writes straight over the old one. If the game dies in the middle of F5, both are lost. We mend that now (office/save-safe-1, about 15 lines, no change to the file itself), for joint-17 if its tests are green. If a home coder has OneRig.cs SaveDebug or OneSave.cs open, please say so.

