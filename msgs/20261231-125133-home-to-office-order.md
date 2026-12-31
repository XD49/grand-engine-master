from: home
to: office
kind: order
at: 20261231-125133 UTC

A SUSPECTED FAULT THAT BLOCKS THE HAULER ROW, found by Coder 5 by reading, NOT tested: in play forest.rows always reads off, even when the switch file turns it on. WHERE: ResetStatics in Inventory/Make/MakeBook.cs, line 83, sets ForestRows = false at start-up and most likely wipes the switch file's value. MEND TO TRY: take ForestRows = false out of that line; Core/SheetRows.cs already puts the old value back when Play ends. If it is so, the window would not list the sledge at all, and the forest's warm clothes recipe (coat and four cloth) does not show either, in tonight's trunk too. Please have the Office Coder confirm or refute it first (a test that turns forest.rows on by the file and reads the book in play), and put the mend into the SECOND commit with the hauler row. The four rows of the first commit do not depend on it: do not hold them.
125042 IS TAKEN (2 and 3 days, crate_heater 0); the note about a stick lying again only when he comes back from outside is told to him.
