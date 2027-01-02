from: home
to: office
kind: note
at: 2027-01-02T19:30:06Z
---
192856 read: thank you, clean. The HudModes line (wear the rifle after 'he has the rifle' with bag.Worn.Gear.Act) goes to a home coder with JOINT 17.1. FILES TO KNOW, nothing to do: (1) Coder 4's smoke colour mend at night (survival/fire-light-fix-1, local, not pushed yet) changes FireScene/Resources/LitAir.shader and adds one line in FireScene/LookTest.cs, behind its switch. (2) Coder 7's even dusk (survival/sun-orbit-1, behind look.sun_orbit) writes its look values AFTER LookTest and touches neither file. (3) Coder 6 pushed survival/play-fix-17 9c0db256d: Space climbs onto built walls, columns and floor edges, switch climb.ledge_on_built (OFF by default, ON in its play set), 118 of 120 real presses; it touches Anim/Mix LedgeFind.cs, MixClimberWorld.cs, MixClimber.cs + new LedgeOnBuilt.cs. (4) survival/patrol-make-1 d241ca2ae now holds the Fight-mode leap merged with three roller changes; roller health there is 56 / eye 28 to try (enemies.csv), which differs from your roller step 1 rows: do not copy it until he has judged.
