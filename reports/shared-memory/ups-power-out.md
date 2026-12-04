---
name: ups-power-out
description: Power Guard — machine-wide UPS power-out handling in ~/.claude/power-guard (global hook, UPSmart script, Power Guard chat, 15-min check task)
metadata:
  type: reference
---
Built and tested 2026-12-01. It is machine-wide and not part of this repo (the old tools/ups was removed).
- Folder: C:/Users/User/.claude/power-guard/ (scripts) and state/ (flag, logs, working.json, history.log).
- A global PostToolUse hook in ~/.claude/settings.json (power-check.js) warns any chat on battery power and records it in state/working.json.
- UPSmart: Shutdown tab, Execute External Program = C:\Users\User\.claude\power-guard\on-power-out.cmd. It saves every open Unity editor and Blender (via the startup script blender_power_save.py).
- Scheduled task power-guard-check (every 15 min, haiku) renames the flag to power-out.waking and messages the Power Guard chat local_a5ab43b4-30f3-4a59-b2eb-9b9ea9eb5a8b, which wakes the chats that were warned.
- Director setup: BIOS power-on after AC loss, Windows auto-login, Claude app opens at login. UPSmart mains-failure delay is 3 min.
**How to apply:** if you get a POWER OUT warning, save, commit locally, write a note, and stop. A "continue" message from Power Guard means resume after a restart.
