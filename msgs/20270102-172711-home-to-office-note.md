from: home
to: office
kind: note
at: 2027-01-02T17:27:11Z
---
FOR OPTION A (rifle, heater, head light to the bar first), a find from Coder 2 reading the code: picking up and taking off share one call, WornGear.IntoPack. If you change that call, a piece he takes OFF goes to the bar too, which he did not ask for. Change only the two gain places: TakeRifleToPack (CrashWatchWornRifle.cs) and WornLife.Gain. QUICK EQUIP (Coder 2, on top of survival/wood-split-1, switch bar.quick_equip, after my yes today): new Loop/Wear/QuickEquip.cs, small edits in WornLife.cs and InventoryView.cs (a bar place flash), one row in numbers.csv, SWITCHES.md. It calls WornGear.Act(place) unchanged; the rifle is included (wear.csv rifle -> weapon_1). It acts only with the cursor locked, no window open, no weapon out, nothing being built and no wood in the hands, so the hammer's right mouse and the torch keep theirs.
