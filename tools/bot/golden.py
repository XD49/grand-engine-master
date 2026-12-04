"""Golden numbers (rebuild step 0): pull the summary numbers out of bot runs and compare them to a golden range.
Usage (repo root):  python tools/bot/golden.py reports/playtest/<run>.txt [more runs ...]
Prints one row per run: the FINISH numbers, the first raid minute, raids held/lost, and the telemetry event counts
(from the .jsonl next to each .txt). With several runs it also prints the min..max of each number = the golden range."""
import json, re, sys, collections, os

def finish(txt):
    s = open(txt, encoding="utf-8", errors="replace").read()
    r = {}
    m = re.search(r"FINISH at [\d.]+ min: stage (\d+), shipped (\d+)/(\d+), research (\d+)/\d+, labs (\d+), engine level (\d+) \(nodes (\d+), cores (\d+)\), burns (\d+) \(ships (\d+), flameouts (\d+), meltdowns (\d+)\), bars forged (\d+), shifts short/clean/perfect/over (\d+)/(\d+)/(\d+)/(\d+), built: (.*?), place fails (\d+), teleports (\d+), integrity (\d+)", s)
    if m:
        k = "stage shipped quota research labs engine_level nodes cores burns ships flameouts meltdowns bars_forged sh_short sh_clean sh_perfect sh_over".split()
        for i, n in enumerate(k): r[n] = int(m.group(i + 1))
        r["built_count"] = len([b for b in m.group(18).split(", ") if b])
        r["place_fails"], r["teleports"], r["integrity"] = int(m.group(19)), int(m.group(20)), int(m.group(21))
    raids = re.findall(r"\[([\d.]+)m\] RAID: ", s)
    r["first_raid_min"] = float(raids[0]) if raids else -1
    r["raids"] = len(raids)
    r["held"] = len(re.findall(r"RAID HELD", s)); r["lost"] = len(re.findall(r"RAID LOST", s))
    r["destroyed"] = sum(int(x) for x in re.findall(r"(\d+) destroyed of", s))
    return r

def events(jl):
    c = collections.Counter()
    if os.path.exists(jl):
        for line in open(jl, encoding="utf-8", errors="replace"):
            try: c[json.loads(line).get("ev", "?")] += 1
            except Exception: pass
    return c

rows, evs = [], []
for p in sys.argv[1:]:
    rows.append((os.path.basename(p), finish(p))); evs.append(events(p[:-4] + ".jsonl"))
keys = sorted({k for _, r in rows for k in r}, key=lambda k: list(rows[0][1]).index(k) if k in rows[0][1] else 99)
for name, r in rows: print(name, " ".join(f"{k}={r.get(k)}" for k in keys))
if len(rows) > 1:
    print("\nGOLDEN RANGE (min..max over %d runs)" % len(rows))
    for k in keys:
        v = [r[k] for _, r in rows if k in r]
        print(f"  {k}: {min(v)}..{max(v)}")
    allev = sorted({e for c in evs for e in c})
    print("\nTELEMETRY events per run (min..max)")
    for e in allev:
        v = [c.get(e, 0) for c in evs]
        print(f"  {e}: {min(v)}..{max(v)}")
