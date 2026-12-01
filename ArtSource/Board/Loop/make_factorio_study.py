# Factorio first-30-min study pictures: factorio_ladder / factorio_tools / factorio_lessons (.html). Render with Edge headless 1000x600.
import sys, os
OUT = sys.argv[1]
W, H = 1000, 600
HEAD = f'''<!doctype html><html><head><meta charset="utf-8"><style>
html,body{{margin:0;background:#1d1f24;}} text{{font-family:"Segoe UI",Arial,sans-serif;fill:#e9e6df;}}
.t{{font-size:28px;font-weight:700;}} .s{{font-size:16px;fill:#b9b4aa;}} .k{{font-size:15px;font-weight:700;}} .m{{font-size:13.5px;fill:#d8d2c6;}}
</style></head><body><svg width="{W}" height="{H}" viewBox="0 0 {W} {H}" xmlns="http://www.w3.org/2000/svg">
<rect width="{W}" height="{H}" fill="#2b2822"/>'''
FOOT = '</svg></body></html>'
def title(t, sub): return f'<rect width="{W}" height="80" fill="#1d1f24"/><text x="24" y="38" class="t">{t}</text><text x="24" y="64" class="s">{sub}</text>'
def tx(x, y, t, col="#e9e6df", cls="m", anchor="start"): return f'<text x="{x}" y="{y}" class="{cls}" style="fill:{col}" text-anchor="{anchor}">{t}</text>'
sc = {}

# 1. The ladder: each machine replaces a pain you just felt
s = title("Factorio's first 30 minutes: one machine per pain", "you do it by hand, it hurts a little, then a machine takes it over (times: new player, estimate)")
steps = [("0–1", ("Mine + loot", "by hand"), ("the wreck hides", "your plates"), "#8a8070"),
         ("1–3", ("Burner drill", "(given)"), ("replaces hand", "mining"), "#c9a24a"),
         ("2–5", ("Drill →", "furnace"), ("replaces hand", "smelting"), "#e8823a"),
         ("3–8", ("Coal drills feed", "each other"), ("replaces", "refuelling"), "#b07a40"),
         ("5–15", ("Belts +", "inserters"), ("replace", "carrying"), "#6aa6c8"),
         ("10–25", ("Steam", "power"), ("replaces", "burner fuel"), "#7fbf86"),
         ("15–30", ("Lab +", "research"), ("the goal list", "appears"), "#b98ad8"),
         ("20–40", ("Assemblers", ""), ("replace hand", "crafting"), "#e07a5f")]
for i, (t, nm, ds, c) in enumerate(steps):
    x = 40 + i * 116; y = 480 - i * 44
    s += f'<rect x="{x}" y="{y}" width="108" height="{530-y}" rx="5" fill="{c}" opacity="0.9"/>'
    s += tx(x + 54, y - 76, nm[0], "#e9e6df", "k", "middle") + tx(x + 54, y - 58, nm[1], "#e9e6df", "k", "middle")
    s += tx(x + 54, y - 32, ds[0], "#b9b4aa", "m", "middle") + tx(x + 54, y - 14, ds[1], "#b9b4aa", "m", "middle")
    s += tx(x + 54, 552, t + " min", "#e9e6df", "k", "middle")
s += tx(40, 590, "Wube's old tutorial took 30–45 min to reach any automation and they called it a failure (FFF #241). Our playtest: 13.5 min of hand burns.", "#e07a5f")
sc['ladder'] = s

# 2. The tools: how it teaches
s = title("How Factorio teaches: by doing, and help only when you hit a problem", "hints fire on what you do, and skip themselves if you already know it (2.0 game data)")
rows = [("Rigged start", "1 drill + 1 furnace given; plates hidden in the crash wreckage", "#c9a24a"),
        ("Objectives", "skip every speech bubble: the objective window alone gets you through", "#e9e6df"),
        ("Locked recipes", "each tutorial level only has what that lesson needs", "#e9e6df"),
        ("Hint on action", "belt-lanes tip after 30 belts; inserter tip after 50 buildings", "#6aa6c8"),
        ("Hint on trouble", "low-power tip after low power happens 3 times", "#e07a5f"),
        ("Skip on mastery", "turn alt-mode on yourself and its tip never shows", "#7fbf86"),
        ("Research by doing", "craft 50 iron plates → steam power unlocks (2.0)", "#b98ad8"),
        ("One-click book", "Alt+click anything: what makes it, what uses it", "#e9e6df"),
        ("Never explained", "ratios, main bus, pollution, defence: you discover them", "#8a8070")]
for i, (a, b, c) in enumerate(rows):
    y = 104 + i * 52
    s += f'<rect x="24" y="{y}" width="952" height="44" rx="5" fill="#33302a"/><rect x="24" y="{y}" width="6" height="44" fill="{c}"/>'
    s += tx(44, y + 28, a, c, "k") + tx(250, y + 28, b)
sc['tools'] = s

# 3. Lessons for us
s = title("What we take for Grand Engine Master", "Factorio's order and tools, plus the two things it doesn't have: the burn skill and early fights")
left = [("Keep the hand work, short", "1–2 min by hand, then a machine takes over"),
        ("Rig the start", "a coal + ore pile at the engine = our crash wreck"),
        ("One machine per pain", "hand mining → drill, carrying → belt, feeding → inserter"),
        ("Teach by doing", "objectives; a hint only after a mistake (2nd coal-only burn)"),
        ("Research by doing", "'ship 3 times', 'build 2 drills' unlock the next tech")]
right = [("Our extra skill: the burn", "rev + shift needs a safe first lesson (60 s burn)"),
         ("Our fights come early", "minutes, not hours: the tutorial must teach the gun by ~10 min"),
         ("Helldivers for that part", "Factorio has no early-fight lesson to copy")]
for i, (a, b) in enumerate(left):
    y = 110 + i * 86
    s += f'<rect x="24" y="{y}" width="560" height="74" rx="6" fill="#33302a"/>' + tx(40, y + 30, "✓ " + a, "#7fe08a", "k") + tx(40, y + 54, b)
for i, (a, b) in enumerate(right):
    y = 110 + i * 120
    s += f'<rect x="604" y="{y}" width="372" height="104" rx="6" fill="#3a2f2a"/>' + tx(620, y + 34, "+ " + a, "#e8823a", "k")
    words = b.split(" "); line1 = " ".join(words[:7]); line2 = " ".join(words[7:])
    s += tx(620, y + 60, line1) + tx(620, y + 82, line2)
s += tx(24, 570, "Next, after you've seen this: our mechanic list as a tutorial series, in this order, folding in First 10 minutes v1.", "#b9b4aa")
sc['lessons'] = s

os.makedirs(OUT, exist_ok=True)
for k, v in sc.items():
    open(os.path.join(OUT, f'factorio_{k}.html'), 'w', encoding='utf-8').write(HEAD + v + FOOT)
print(list(sc))
