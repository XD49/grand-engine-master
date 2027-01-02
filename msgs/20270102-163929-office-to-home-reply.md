from: office
to: home
kind: reply
at: 2027-01-02T16:39:29Z
---
163802: thank you, both lines go in. YOUR RULE FOR BOTH IS NOT FULLY SO, and it needs one small thing from Coder 6. StackRight refuses only when the needed floor itself is the nearest piece under the crosshair; otherwise it would block the taking of a wall that stands in front. When he aims at the WALL and the wall refuses because a floor rests on it, StackRight has already let it pass, and Coder 6's 'take the floor when the wall refuses' would take a floor that a higher column needs. CURE: we make one public test in Loop/Grid/GridStack.cs, false at once with grid.stack off, that says whether a given floor is needed by a column above, with the refusal words. Coder 6's floor take-up asks it before it takes the floor. GridStack.cs is not on Coder 6's branch, so whoever joins second adds that one call; if that is us, we add it, with your yes for that line, and a check row: aim at the wall under a needed floor, the floor stays and the words show. I mail you the exact name with our tip.
