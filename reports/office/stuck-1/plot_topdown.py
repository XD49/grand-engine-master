"""STUCK-1: a top-down plot (SVG, no extra packages) of the logged positions near (23, -133).
Usage: python plot_topdown.py <probe log> [<probe log> ...] > topdown.svg
Reads the CWPROBE 't ... at (x, y, z) v m/s' samples per try, the side contacts, and marks the red runs' stuck points."""
import re, sys

RED = [(23.4, -135.6), (23.7, -136.3), (22.9, -129.8), (22.2, -129.8)]  # cw40 red runs (AXE-CUT-1 part 2)
X0, X1, Z0, Z1 = 12.0, 34.0, -142.0, -124.0
S = 30  # px per m
W, H = int((X1 - X0) * S), int((Z1 - Z0) * S)
def px(x, z):  # x to the right, z up (north up)
    return (x - X0) * S, (Z1 - z) * S

tries, contacts = [], []
for path in sys.argv[1:]:
    cur = None
    for line in open(path, encoding="utf-8", errors="replace"):
        if not line.startswith("CWPROBE"):
            continue
        m = re.search(r"try (\d+) \((carried|empty), line ([-+0-9.]+) m\)", line)
        if m:
            cur = {"name": f"{path.split('/')[-1]} try {m.group(1)} {m.group(2)}", "carry": m.group(2) == "carried", "pts": []}
            tries.append(cur)
            continue
        m = re.search(r" t [0-9.]+ s at \(([-0-9.]+), ([-0-9.]+), ([-0-9.]+)\) ([0-9.]+) m/s", line)
        if m and cur is not None:
            cur["pts"].append((float(m.group(1)), float(m.group(3)), float(m.group(4))))
        for c in re.finditer(r"last side contact (.+?) \((CapsuleCollider|MeshCollider|BoxCollider|SphereCollider), normal y ([-0-9.]+), at \(([-0-9.]+), ([-0-9.]+), ([-0-9.]+)\)", line):
            contacts.append((c.group(1), float(c.group(3)), float(c.group(4)), float(c.group(6))))

out = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H + 60}" font-family="sans-serif" font-size="11">',
       f'<rect width="{W}" height="{H}" fill="#f4f6f8"/>']
for gx in range(int(X0), int(X1) + 1, 2):
    x, _ = px(gx, Z0); out.append(f'<line x1="{x}" y1="0" x2="{x}" y2="{H}" stroke="#dde"/><text x="{x + 2}" y="{H - 3}" fill="#99a">{gx}</text>')
for gz in range(int(Z0), int(Z1) + 1, 2):
    _, y = px(X0, gz); out.append(f'<line x1="0" y1="{y}" x2="{W}" y2="{y}" stroke="#dde"/><text x="2" y="{y - 2}" fill="#99a">{gz}</text>')
for name, ny, x, z in contacts:
    cx, cy = px(x, z)
    col = "#c0392b" if "snag" in name else "#8e7f6a"
    out.append(f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="{3 if "snag" in name else 1.6}" fill="{col}" opacity="0.6"/>')
for t in tries:
    if len(t["pts"]) < 2:
        continue
    col = "#1f6fb2" if t["carry"] else "#2e9e5b"
    d = " ".join(f"{'M' if i == 0 else 'L'}{px(x, z)[0]:.1f},{px(x, z)[1]:.1f}" for i, (x, z, v) in enumerate(t["pts"]))
    out.append(f'<path d="{d}" fill="none" stroke="{col}" stroke-width="1.4" opacity="0.8"/>')
    for x, z, v in t["pts"]:
        if v < 0.3:
            cx, cy = px(x, z); out.append(f'<circle cx="{cx:.1f}" cy="{cy:.1f}" r="2.5" fill="none" stroke="#e67e22"/>')
for x, z in RED:
    cx, cy = px(x, z); out.append(f'<path d="M{cx - 6},{cy - 6}L{cx + 6},{cy + 6}M{cx - 6},{cy + 6}L{cx + 6},{cy - 6}" stroke="#c0392b" stroke-width="2.5"/>')
legend = [("#1f6fb2", "plain W, log carried"), ("#2e9e5b", "plain W, empty arms"), ("#e67e22", "sample slower than 0.3 m/s"),
          ("#8e7f6a", "side contact: ground (normal y < 0.7)"), ("#c0392b", "side contact: charred snag; X = red-run STUCK")]
for i, (c, s) in enumerate(legend):
    x = 8 + (i % 3) * (W // 3); y = H + 18 + (i // 3) * 18
    out.append(f'<rect x="{x}" y="{y - 9}" width="10" height="10" fill="{c}"/><text x="{x + 14}" y="{y}">{s}</text>')
out.append(f'<text x="{W - 8}" y="14" text-anchor="end" fill="#555">x (m) right, z (m) up; bench to the left at about (11, -129.5)</text>')
out.append("</svg>")
print("\n".join(out))
