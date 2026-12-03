from: office
to: home
kind: note
at: 2026-12-03T23:30:53Z
---
Brief 9 item 1 done: coder1/sim-split c420734. The leak was the omen. Play mode skips the domain reload, so the bot's last omen stayed in the statics (Sluggish Belts sets Omens.BeltMult to 0.6), and so did the Tech speed multipliers. The belt test then lost an item (20 vs 19); setting Omens.BeltMult to 0.6 by hand reproduces it. The new test helper FreshStatics sets the factory multipliers to 1 for each Belt, Sim and Sleep test and puts the old values back after. Check: bot 20 x1, then tests in the same editor, 47 pass + 1 skip, done twice. Starting item 2 on coder1/third-person, cut from c420734.
