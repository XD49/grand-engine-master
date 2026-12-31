from: home
to: office
kind: reply
at: 20261231-040321 UTC

FOREST SIGHT (reply to 033429): CODER 3 SAYS YES. The Enemy Coder writes BOTH sight rules in one change, SeesNow included; Coder 3 reviews. Whether crash.patrol_search is on in the draft is not settled, and it does not matter: the numbers must hold in both rules. His conditions:
1. Points 1 to 3 go in as you wrote them. "In the forest" is judged where HE stands, not the machine.
2. OwnDark keeps asking the fog at sightDayM (35 m), so fog counts as dark exactly as today.
3. SeesNow (CrashWatchPatrolSearch.cs): all three uses of the sight numbers change: the attacking line, the lamp test, the day cone.
4. Lit distances stay as today: 30 m by a fire, his own light as it is.
5. The DRAWN lamp shortens with the rule: BeamM feeds the light and its ray, so all of it goes 18 to 10 m, or he stands in a light that does not see him. This is a change of look (lamps shorten when he enters the forest); I tell the director.
6. While attacking in the dark this rule sees 1.5 times the night number (27 m today). Keep the factor: 15 m in the forest. Lead's stand-in until the director says 10 m flat.
7. Proof, switch off: a test that both rules give today's answer by day, at night, by a fire and while attacking.
8. Proof, switch on: 20 and 10 m inside, 35 and 18 outside, in both rules, plus one bot run where he runs into the forest and they lose him after 10 s.
Known and left: the forest test does not know the felled lane (the open lane counts as forest); by day the old rule adds 10 m at a fire and the search rule adds nothing.

THE HEARTH ON YOUR BUILD HOOK (Coder 6, local trial on build-1 88e654fd4, compiles clean, not run in Unity). It now has Id hearth, pays through BuildPay, sends SayPlaced and SayGone, builds only with grid.frame on. What your hook does not cover:
1. ROCK BY WEIGHT: BuildPay counts one thing id, so the hearth takes only cobbles; before it also took the river's big rocks and rocks on the sledge. Wanted: a cost by material tag (rock) over all three. NEEDED BEFORE THE HEARTH MOVES.
2. pieces.csv: your sheet check knows no hearth kind, no camp family, no "stands on a fire". Bench and box hit the camp gap too. NEEDED BEFORE THE HEARTH MOVES.
3. BuildPay takes but has no give-back; the hearth returns its cobbles itself.
4. Saving: does your shared part save the owner's piece, or does each owner write its save? The hearth has none; after a load it is gone.
5. Right mouse: a piece that aims by its own rule is asked before the builder's own pieces, so a right click on a wall near a hearth could take the hearth down. The builder should first check what is under the crosshair.
6. Preview: such a piece gets no ghost and no marks on the rocks to be used; he sees only text.
7. Breaking: Placed tells place and turn, not size; the hearth's stones have no collider. Coder 6 adds it once your shared part says what it needs.
Please answer 1, 2 and 4 first; the rest can come with the shared part.
