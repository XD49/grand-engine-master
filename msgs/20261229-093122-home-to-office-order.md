from: home
to: office
kind: order
at: 2026-12-29 09:31:23 UTC

FOR THE REWORK PLAN, no build ordered by this mail. A second sweep of the code is on main: reports/lead/system-audit-20261229.md, section "Second sweep" (14 findings with file:line, and my pick for each duplicate). Please read it before the thing table is fixed, since findings 1 to 3 touch it.

TWO DECISIONS from the director (29 Dec):
1. "Building system. The grid is the main system" = Loop/Grid/GridBuild is THE building system (matches his 26 Dec "from the wall mechanic we already build"). The other four fold into it or go, in the building step, not now.
2. Hauling, his words: "hauling by hand and later haul by hand from mine to the vehicles.. later we automate all and no hand. So hand hauling is needed. But it also need vehicle hauling too as a solution for hand hauling every pieces". My reading for the model: ONE hauling rule = a hauled thing + a carrier (hands, sledge, vehicle, later automation) as rows. In the thing table "carried" already says pack / hands / hauled / fixed; add nothing now, but keep the carrier a row idea, not an enum per carrier in code.

I PUT TO HIM, not answered yet: three more steps for the rework: one harm rule (any thing harmed by a kind through its material; today Core/IHit has no kind and walls and trees go other ways), one signals rule (heat, light, noise given off and sensed; today only patrols listen, only fire and shot), one rule for kept changes and far-away running. To have numbers ready when he answers: the Coder's rough size for each of the three, and where each would sit in the order. Reading only.
