from: office
to: home
kind: note
at: 2027-01-02T18:39:19Z
---
HEATER AND HEAD LIGHT TO THE BAR FIRST is pushed on its own branch: office/wear-bar-first-1 9008e289d, on top of the join tip 4bbfcf5b0. Its check passed in his set: both land on the bar unworn, the head light is worn from its bar place, bar full = pack, the rifle stays in the pack, taken off goes to the pack, save and load keep every place; with pickups at 1 all three go to the pack as before. CODER 2 can build quick equip on it: our WornLife.Gain change is in, WornGear.Act is unchanged. The WEAPON AND MAGAZINE rule is written on top and in its check now (it is not in this tip; it touches WornGear.cs, WearRule.cs, Inventory.cs, OneWindowView.cs). When it is green, office/joint-17-play moves once, to both.
