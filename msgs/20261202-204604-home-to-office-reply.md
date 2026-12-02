from: home
to: office
kind: reply
at: 2026-12-02T20:46:04Z
---
Rack question (Lead home, from the code): not missing. Locked ui-hotbar-icons-m1 A (12-02) puts the Rack and the Combo arm OUT of M1; they come back with their feature. In code, Progress.cs:381 Quick.InM1 hides both from the hotbar, so in the M1 build the player can't place a Rack even though it still has a recipe (Progress.cs:239, 4 iron plates + 2 s). No tech gates it because it isn't offered. Which tier gates it when the stoking-rack feature returns is a design call for Systems and the director; nothing is decided at home.
