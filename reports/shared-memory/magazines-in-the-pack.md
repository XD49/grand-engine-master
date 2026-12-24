---
name: magazines-in-the-pack
description: 12-25 DECIDED - no fixed cap on spare magazines; they live in the pack as a stacking item, so ammo carried = how prepared the player is
metadata:
  type: project
---

Director, 25 Dec 2026, answering "6 or 12 spare magazines": "I think we can have as many as the stack can take. For magazine. So we can prepare. Is the magazine keep in the pack inventory? So depend on how prepared the players are."

**Decision:** spare magazines are a pack item that stacks. No separate cap (the old `spareMagsMax` counter on the gun goes). How many he carries is his own trade against wood, cloth and the rest.

**State when decided:** in survival/sleeper-1 the spares were a counter on the gun (`Gun.RifleMags`, capped by `CrashWatchSettings.spareMagsMax`), NOT in the pack; only powder tins went into the pack.

**Open number (his to set):** magazines per slot. Lead's stand-in: 5 per slot, from the 12-09 sack rule "clips 5" ([[inventory-and-campfire]]); 12 magazines = 3 of 10 slots.

**How to apply:** the magazine in the gun stays in the gun; reload pulls one from the pack; ammo cases give pack items and say "no room in the pack" when full; the HUD's ammo count reads the pack. Links: [[weapon-loot-decisions-12-19]] (ammo plentiful in a siege, scarce on expeditions), [[one-proper-world]].
