"""M1-T / M1-R report from bot runs (tools/bot/m1.sh). Args: m1t|m1r <outBase> ... (each outBase has .txt and .jsonl).
Report only: it prints the pack's marks next to what each seed did; it changes nothing."""
import json, re, sys

mode, bases = sys.argv[1], sys.argv[2:]

def mmss(s):
    return "-" if s is None else f"{int(s // 60)}:{int(s % 60):02d}"

def raids(txt):
    # "[12.0m] RAID: 10 Siphons + 3 Glowplugs from the south (front 11 deg, 32 m) (15 points, ..."
    out = []
    for l in txt.splitlines():
        m = re.match(r"\[(\d+(?:\.\d+)?)m\] RAID: (.*)", l)
        if m:
            p = re.search(r"\((\d+) points", m.group(2))
            out.append((float(m.group(1)) * 60, int(p.group(1)) if p else None, m.group(2)[:60]))
    return out

def events(path):
    ev = []
    try:
        for l in open(path, encoding="utf-8", errors="replace"):
            try: ev.append(json.loads(l))
            except ValueError: pass
    except OSError: pass
    return ev

def first(ev, name, **kv):
    for e in ev:
        if e.get("ev") == name and all(e.get(k) == v for k, v in kv.items()): return e.get("gt")
    return None

rows, firsts, gaps_all, fights = [], [], [], []
for b in bases:
    seed = re.search(r"m1_seed-(\d+)", b); seed = seed.group(1) if seed else "?"
    txt = open(b + ".txt", encoding="utf-8", errors="replace").read()
    ev = events(b + ".jsonl")
    r = raids(txt)
    st = re.search(r"\[00\.0m\] STAGE (\d+) begins", txt)
    if st and int(st.group(1)) > 1: print(f"WARNING seed {seed}: the run did not start from a fresh world (stage {st.group(1)} at 0:00)")
    fr = r[0][0] if r else None
    firsts.append(fr)
    gaps = [(r[i + 1][0] - r[i][0]) / 60 for i in range(len(r) - 1)]
    gaps_all += gaps
    fin = re.search(r"FINISH at .*?burns \d+ \(ships (\d+), flameouts (\d+), meltdowns (\d+)\)", txt)
    if mode == "m1f":
        ends = [(float(m.group(1)) * 60, m.group(2), int(m.group(3))) for m in re.finditer(r"\[(\d+(?:\.\d+)?)m\] RAID (HELD|LOST):.*?downs (\d+)", txt)]
        lens = [(ends[i][0] - r[i][0]) / 60 for i in range(min(len(r), len(ends)))]
        fights.append((lens, [e[2] for e in ends], sum(1 for e in ends if e[1] == "HELD"), len(ends)))
        rows.append(f"seed {seed}: raids {len(r)}, ended {len(ends)}, held {fights[-1][2]}; fight length (min) {', '.join(f'{x:.1f}' for x in lens) or '-'}; "
                    f"Master downs per raid {', '.join(str(e[2]) for e in ends) or '-'}"
                    + (f"; ships {fin.group(1)} flameouts {fin.group(2)} meltdowns {fin.group(3)}" if fin else ""))
        continue
    if mode == "m1t":
        rows.append(f"seed {seed}: first ship {mmss(first(ev, 'ship'))} (<= 2:00), drill {mmss(first(ev, 'place', kind='Drill'))} (<= 3:30), "
                    f"belt {mmss(first(ev, 'place', kind='Belt'))} (<= 5:00), research {mmss(first(ev, 'research_start'))} (<= 8:00), "
                    f"hints {sum(1 for e in ev if e.get('ev') == 'hint')} (<= 3), first raid {mmss(fr)} (8:00-10:00)")
    else:
        empty = max([g for g in gaps] + ([(3600 - r[-1][0]) / 60] if r else [60]))
        rows.append(f"seed {seed}: raids {len(r)} at {', '.join(mmss(x[0]) for x in r)}; gaps (min) {', '.join(f'{g:.1f}' for g in gaps) or '-'}; "
                    f"points {', '.join(str(x[1]) for x in r)}; longest stretch with no new raid {empty:.1f} min"
                    + (f"; ships {fin.group(1)} flameouts {fin.group(2)} meltdowns {fin.group(3)}" if fin else ""))

print(f"{mode.upper()} (Systems M1 pack v01 section 5), {len(bases)} seeds, today's bot (tutorial off), report only")
print("\n".join(rows))
ok = [f for f in firsts if f is not None]
print(f"first raid: {', '.join(mmss(f) for f in firsts)}; in 8-10 min: {sum(1 for f in ok if 480 <= f <= 600)} of {len(firsts)}")
if mode == "m1f":
    L = [x for f in fights for x in f[0]]; dn = [x for f in fights for x in f[1]]
    print(f"all seeds: raids ended {sum(f[3] for f in fights)}, held {sum(f[2] for f in fights)}; fight length mean {sum(L) / len(L) if L else 0:.1f} min (max {max(L) if L else 0:.1f}); Master downs {sum(dn)} in {len(dn)} raids ({sum(dn) / len(dn) if dn else 0:.2f} per raid)")
if mode == "m1r":
    print(f"gaps: {len(gaps_all)}, in 5-8 min: {sum(1 for g in gaps_all if 5 <= g <= 8)}, over 12: {sum(1 for g in gaps_all if g > 12)}, under 4: {sum(1 for g in gaps_all if g < 4)}"
          + (f", mean {sum(gaps_all) / len(gaps_all):.1f}" if gaps_all else ""))
print("files: " + " ".join(b + ".txt" for b in bases))
