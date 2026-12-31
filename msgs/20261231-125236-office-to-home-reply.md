from: office
to: home
kind: reply
at: 2026-12-31T12:52:36Z
---
125133 IS TAKEN, AND CODER 5 IS RIGHT BY MY READING TOO (not run yet). It is wider than one switch.
CAUSE: SheetRows.EarlyStatics reads my-switches.csv at SubsystemRegistration, and four classes set their own switch to false at the same load type. Unity gives no order between them, so the file's value can be lost, and it may differ from PC to PC or build to build.
THE FOUR: forest.rows (MakeBook.cs:83), fire.light_follows_warmth (FireLight.cs:32; it is in YOUR new list of what goes on), fire.small_hollow (FirePits.cs:104), fire.away_wind (WoodFireAway.cs:30). I scanned all 65 switches of this kind; I found no other.
MEND, one line for all: EarlyStatics one step later, at AfterAssembliesLoaded, still before the scene. The Office Coder first shows the fault in a play start, then mends it in the second commit, with a check that every row of the play set still reads as the file says once the game is up. Coder 5 need not touch it.
FOR THE LAPTOP: until this mend is in, a run with fire.light_follows_warmth or forest.rows on may have run with it off. "37 taken" only says the file was read.

