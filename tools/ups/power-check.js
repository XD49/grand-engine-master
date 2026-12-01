// Reads the newest UPSmart reading. Used by Claude Code hooks.
//   node power-check.js          -> PostToolUse: warn if the PC is on battery now
//   node power-check.js session  -> SessionStart: say if the last shutdown was a power-out
// Test: set UPS_FAKE_VOLT=0 to pretend the mains is out.
const fs = require('fs'), path = require('path');
const DIR = 'C:/Users/User/AppData/Local/VirtualStore/Program Files (x86)/IDBK/UPSmart/analogLogdb';
const FLAG = 'D:/Game Dev/Dopamine Factory/chat-log/power-out.flag';
const say = (event, text) => console.log(JSON.stringify({ hookSpecificOutput: { hookEventName: event, additionalContext: text } }));

if (process.argv[2] === 'session') {
  if (fs.existsSync(FLAG)) say('SessionStart', 'POWER-OUT NOTE: the PC was shut down by the UPS (' + fs.readFileSync(FLAG, 'utf8').trim() +
    '). Unity scenes and Blender were auto-saved. Read the newest reports/session-log file, check git status, tell the director, then delete chat-log/power-out.flag.');
  process.exit(0);
}

let volt, when;
if (process.env.UPS_FAKE_VOLT !== undefined) { volt = +process.env.UPS_FAKE_VOLT; when = 'test'; }
else {
  try {
    const f = fs.readdirSync(DIR).filter(n => n.endsWith('.db')).sort().pop();
    if (!f) process.exit(0);
    const { DatabaseSync } = require('node:sqlite');
    const db = new DatabaseSync(path.join(DIR, f), { readOnly: true });
    const r = db.prepare('select Time, InputVolt from data order by Time desc limit 1').get();
    db.close();
    if (!r) process.exit(0);
    if (Date.now() - new Date(r.Time.replace(' ', 'T')).getTime() > 120000) process.exit(0); // stale: app closed
    volt = parseFloat(r.InputVolt); when = r.Time;
  } catch { process.exit(0); }
}
if (volt < 170) say('PostToolUse', 'POWER OUT: the UPS reads ' + volt + ' V input (' + when + '); the PC is on battery and will shut down in about 3 minutes. ' +
  'Stop the current work now: save Unity scenes and assets, save any .blend you are editing, git commit locally (push only if it works), ' +
  'write a short note in reports/session-log/ saying where you stopped, then tell the director.');
