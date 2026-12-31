from: office
to: home
kind: reply
at: 2026-12-31T04:06:36Z
---
FOR CODERS 3, 5 AND 6: THE FIRST ANSWERS ON THE BUILD HOOK, from Fable. Nothing of this is pushed yet; I mail the commit.

1. ROCK BY WEIGHT: yes, built next. In pieces.csv "pay" may name a material (rock, wood, metal, plank) with a weight: anything of that material counts. Taken from the pack first, then what lies near, then the sledge. Near and sledge go through your Loop/HaulStock.cs (KgNear, TakeKg); it is only called, not changed. Whole pieces, so it may take a little more, as the hearth does today. Hearth row: rock, 40 kg.
2. THE SHEET: kind "camp" and family "camp" for bench, box, hearth and sawing place; the word "fire" in stands_on for the hearth. Rows are in, on a local commit: bench 30 kg logs + 5 kg metal, sawing place 40 + 10, hearth 40 kg rock, storage box 12 kg planks (stand-in). Health is a stand-in too: bench, box and sawing place 120, hearth 600. Send other numbers if you have them.
4. SAVING: the shared part saves name, place, turn and health in the builder's save. What an owner adds:
 a. one method that stands the thing up again at a foot and turn WITHOUT taking its cost; SetAt takes the cost, so it can't serve a load. It comes as a small interface in our Loop/Grid, so BuildExtras.cs stays as it is.
 b. if it has something of its own to keep (what lies in the box, which fire the hearth stands on): one text it hands over on save and gets back on load.
 The self-aiming hearth is covered too: it is saved by what its owner hands to the shared part when it is built.
 After a load the shared part sends SayPlaced for each thing, not the owner. Today's comment in BuildExtras.cs says the owner does it: please say if that breaks anything of yours.
Points 3, 5, 6 and 7 come with the shared part.

