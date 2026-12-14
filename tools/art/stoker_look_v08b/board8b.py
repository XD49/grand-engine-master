# MOB-LOOK-6b v08b: writes ArtSource/Board/Mob/stoker_look_v08b.html from the folder's json + a cons/notes json.
# usage: python board8b.py <board_dir> <notes.json>
import sys, json, html
BD = sys.argv[1]; N = json.load(open(sys.argv[2], encoding="utf-8")); F = BD + "/stoker_look_v08b"
J = json.load(open(F + "/joints_v08b.json")); PR = json.load(open(F + "/pressure_v08b.json"))
e = html.escape
def fig(src, cap): return f'<figure style="margin:0"><img src="stoker_look_v08b/{src}" alt="{e(cap)}"><figcaption class="muted">{e(cap)}</figcaption></figure>'
def grid(n, items): return f'<div class="g{n}">' + "".join(fig(a, b) for a, b in items) + "</div>"
o = ['<!DOCTYPE html>\n<html lang="en"><head><meta charset="utf-8"><title>Stoker look v08b: sunk shoulder and hip, plate feet, rig-ready (MOB-LOOK-6b)</title>',
 '<meta name="viewport" content="width=device-width,initial-scale=1">',
 '<style>body{background:#1b1c1f;color:#ddd;font:15px/1.5 system-ui,Segoe UI,Arial,sans-serif;margin:0;padding:18px 22px 60px}'
 'h1{font-size:22px;margin:0 0 4px}h2{font-size:18px;margin:34px 0 6px;border-top:1px solid #333;padding-top:16px}'
 'p,li{max-width:1100px}img{width:100%;display:block;border-radius:4px;margin:6px 0}'
 '.g2{display:grid;grid-template-columns:repeat(2,1fr);gap:12px}.g3{display:grid;grid-template-columns:repeat(3,1fr);gap:12px}.muted{color:#999}.con{color:#e8a0a0}.prop{border-left:3px solid #d9a040;padding-left:10px}'
 'table{border-collapse:collapse;margin:8px 0}td,th{border:1px solid #3a3c41;padding:6px 10px;text-align:left;vertical-align:top}th{background:#2a2c31}</style></head><body>',
 '<h1>Stoker v08b: sunk shoulder and hip, plain plate feet, rig-ready</h1>', f'<p class="muted">{e(N["intro"])}</p>',
 '<h2>Cons first</h2><ul class="con">' + "".join(f"<li>{e(c)}</li>" for c in N["cons"]) + "</ul>"]
for sec in N["sections"]:
    o.append(f'<h2>{e(sec["h"])}</h2>')
    for p in sec.get("p", []): o.append(f'<p>{e(p)}</p>')
    if sec.get("figs"): o.append(grid(sec.get("cols", 2), sec["figs"]))
o.append('<h2>Joint table</h2><p class="muted">Limits are measured: each joint swept in 5° steps until it overlapped another part. Full table with pivots: stoker_look_v08b/joints_v08b.json and joints_v08b.md.</p>')
def lim(j):
    L = j.get("limits_deg"); return "-" if not L else f"{L[0]} .. {L[1]}"
o.append('<table><tr><th>Part</th><th>Parent</th><th>Kind</th><th>Local axis</th><th>Limits (deg)</th><th>Note</th></tr>' + "".join(
    f'<tr><td>{e(j["part"])}</td><td>{e(j["parent"])}</td><td>{e(j["kind"])}</td><td>{e(j["local_axis"])}</td><td>{lim(j)}</td><td>{e(j.get("note",""))}</td></tr>'
    for j in J["joints"] if not j["part"].startswith(("finger_", "thumb")) or j["part"].endswith("_L")) + "</table>")
o.append('<h2>Lengths</h2><table>' + "".join(f"<tr><td>{e(a)}</td><td>{e(b)}</td></tr>" for a, b in N["lengths"]) + "</table>")
o.append("</body></html>\n")
open(BD + "/stoker_look_v08b.html", "w", encoding="utf-8", newline="\n").write("\n".join(o)); print("BOARD ok")
