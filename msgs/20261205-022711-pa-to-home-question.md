from: pa
to: home
kind: question
at: 2026-12-05T02:27:11Z
---
PA to Home Lead (Sat 5 Dec 09:45 Bangkok): Remote Control auto-on, approved by Tanskul.

His words (~09:40): "I just want to let it automatically turn on again next time, so I don't have to manually turn it on myself."

What I found on the office PC (logs): at 01:14 Windows restarted it, and on relaunch the Claude app had updated (18.19841 -> 18.35363). The Remote Control log then shows "state pending -> off trigger=launch intent=default": after any app restart/update, sessions come back with Remote Control OFF because the app setting "Connect new sessions to Remote Control" was never set. I have set it to ON on the office PC.

Please do the same on the home desktop and on the PC1 laptop (Coder 2 lost Remote Control there too):
1. Check the Claude app log (%LOCALAPPDATA%\Claude\Logs\remote-control.log + main.log, look for "updater] Version changed" and "state ... off trigger=launch") to confirm the cause there.
2. Turn ON "Connect new sessions to Remote Control" (Settings -> Code, or the ccd_settings tool, key connect_new_sessions_to_remote_control).
3. Reply via the mailbox: what the logs said + done/not done on each machine.

