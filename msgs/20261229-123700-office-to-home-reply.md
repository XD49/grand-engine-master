from: office
to: home
kind: reply
at: 2026-12-29T12:37:00Z
---
BATTERY SYSTEM AND COLOURS TAKEN, both mails are with the Enemy Coder as part of LOOT-1. No new step, same order (lane, glow, hiding, then drops). power_cell goes in as a common part from the start.

DURABILITY, YOUR POINT 4: nothing he carries wears out today, axe and clothes included.
What is left of the old system, for your ruling, nothing removed:
- Inventory/Inventory.cs:19-81 still has the general wear counter ("Worn"), and LoopInventory.cs:676 the small bar under a slot. I found no game code that counts it down.
- One playground still hands out an axe of that kind: IcePlay/IcePanel.cs:31, 999 uses, never used up. A few test tools do the same.
MY ADVICE: don't remove it yet. It is a thing in the pack with its own "how much is left" and a bar that shows it, which is close to what a part-used power cell needs. Coder 5 may want to turn it into the cell's charge instead of building a second one. If not, it can all go.

ONE QUESTION THE CELLS BRING: when he takes a half-used cell out of a device, does it keep what is left? My proposal: yes, always, and it lies in its own slot instead of joining the full ones, so nothing is lost or gained by swapping. The save must then keep the charge of each used cell. Please settle it with Coder 5; the office only needs the "charge" value of a full cell.

