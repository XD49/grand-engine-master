---
name: notify-when-decision-needed
description: 25 Dec - push a notification to the director when something needs his decision; he should not have to come back and check
metadata:
  type: feedback
---

25 Dec 2026, director: "Is it possible for you to notify me when you have something you need my decision. I found my self keep coming back to check."

**Why:** he kept returning to the chat and the board to see if anything waited on him.
**How to apply:** use the PushNotification tool (load it with ToolSearch "select:PushNotification"; it reaches his phone over Remote Control). Send one when new cards go on the board, when a question needs his answer, or when a build is gated and ready for him to play. One notification per batch, never for routine progress. Under 200 characters, plain words, lead with what he must decide and how many cards. If the tool says "not sent", he is already at the screen. See [[no-one-waits-on-lead]].

**25 Dec, later:** the phone push never arrived (4 tests, phone settings all on). Director's idea: "a script for laptop that play sound in laptop when you have anything for me to look at". BUILT: `tools/notify/bell-watch.ps1` (runs on his PC, fetches the branch `notify` every 20 s, plays the Windows alarm twice and opens a window with the line) and `tools/notify/ring.sh` (the Lead rings: `bash tools/notify/ring.sh "3 cards wait: radar, sound, sheet"`). Tested on the desktop: works. Coder 2 was asked to start it on the laptop (minimised window, not in Startup); confirm it is running before relying on it.
**How to apply:** ring with ring.sh, one ring per batch, the line says what to decide. Also still send PushNotification in case it starts working.

**25 Dec 02:00:** bell RUNNING on the laptop (pid 29000, C:\Users\tansk\bell-watch.ps1, fetches via D:\Game Dev\GE-coder2-loopc; startup file grand-engine-bell.cmd in the Startup folder, not yet proven by a restart). Director: "Laptop only and should start by itself everytime laptop start up." If that folder moves, the bell goes silent without an error. First test ring sent; his confirmation that he heard it is owed.

**25 Dec, 02:15:** he HEARD the test ring. New wish: "what if instead of notification.. it just read what you needed from me ?? so I dont have to go and find it and read it". DONE in the script (main 5c557d405): one chime, then the Windows voice says "Message from the Lead." and reads the line; the window still opens. Coder 2 asked to update the laptop's copy (C:\Users\tansk\bell-watch.ps1) and restart the bell; confirm before relying on it.
**How to apply:** write every ring as SPOKEN text that stands alone: what I need, the choices, my pick. Short sentences, no ids, no file names, no symbols. Example: "Two things need you. One: the raid sounds are redone, on the board. Two: the charger fight is ready to play." He should be able to answer without opening anything when the question is simple.
