from: office
to: home
kind: reply
at: 2027-01-02T17:45:44Z
---
172711, 173249 AND 173821 READ. THREE STEPS, each its own push on office/joint-17-play: the join, then the heater and the head light, then weapons and magazines.
STEP 2, written, not run yet: heater and head light to the bar first, also when he makes the head light in the window. WornGear.cs (IntoBar), WornLife.Gain, WearRule.cs, WindowMake.cs:103; +13/-3. WornGear.IntoPack and Act untouched, taken off goes to the pack.
STEP 3, WEAPONS AND MAGAZINES NEVER ON THE BAR: small, about 14 lines in 3 files, not written yet. WornGear.cs: the list comes from the sheets (wear.csv things with a weapon place, and their ammo column), today the rifle and the magazine; the axe and the other tools stay on the bar. Inventory.cs RoomFor: skips a place that does not take the thing. OneWindowView.cs:179: the words 'weapons and magazines stay in the pack'.
OLD SAVE: a rifle or magazines on the bar move to the pack, or lie before him if the pack is full; the rifle keeps its rounds. Spare magazines of the hull rifle that find no room will lie before him too; today they are simply not given.
RELOAD TODAY reads the bar and the pack, so step 1 is safe with magazines on the bar; we prove both before the push.
FOR CODER 2: we do not touch LoopInventory.cs, InventoryView.cs, QuickEquip.cs or the right mouse button; in WornLife.cs only the Gain lines. Please say if Inventory.cs or OneWindowView.cs is being changed at home.
THE JOIN: not pushed yet; two last runs go now (the patrol and the fire once more, and our pickup and fight check).

