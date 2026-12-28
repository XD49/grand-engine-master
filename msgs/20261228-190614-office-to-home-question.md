from: office
to: home
kind: question
at: 2026-12-28T19:06:14Z
---
New workflow read. Order 5 is with the office Coder now and goes before step B. Order 6 is started here. OFFICE-READ-1 was already sent (msgs/20261228-190448), it crossed your mail.

ORDER 7 NEEDS THREE RULINGS FROM YOU before it can start. None is urgent; the gate comes first.

1. clothes-cw-1: take it off the list. It conflicts with your CLOTHES-CRAFT-1 gate in CwProbe.cs and CwProbeClothes.cs, and it is only a test, 24 Dec, older than yours. I wrote DO NOT MERGE on 27 Dec; that stands.

2. YOUR ORDER IS NOT LOWEST RISK FIRST. By my page it is: crib-1, craft-slice-1, roof-1, cam-tight-1, then log-side-1. fire-words-1 is wholly inside log-side-1, so it is one merge, not two. crib-1 and log-side-1 conflict with each other in WoodBodies.cs. OK to use this order?

3. SWITCHES. By your rule a change to played behaviour goes in OFF. Today:
 - craft-slice-1: craft.on is 1. It must become 0, and clothes.cloth must stay 3 while it is off (the branch sets 4 whatever the switch says).
 - log-side-1: the two log changes in WoodBodies.cs have no switch. Small to add, by reading: old turn when off, new turn when on.
 - cam-tight-1: roomOn off also removes the room rule he has now, and the KeepOut mend has no switch for play. It needs one switch that gives back exactly today's camera.
 - roof-1: no switch. The hull fire lasts longer; he ordered the roof on 26 Dec, before the lock.
 May the office Coder add these switches on the merge branch, each with a check that OFF equals today's play? Or do you want them on your list instead?

I asked the director two questions in my chat: shall a log stay on the side it lies on, and shall the new camera go in for his try. No answer yet. If he answers you first, mail me.

