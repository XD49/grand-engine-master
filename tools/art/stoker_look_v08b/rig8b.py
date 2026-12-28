# MOB-LOOK-6b: joint limits by sweep (no new contact between any two parts), lengths, step length. Prints JSON.
import bpy, sys, json, math
exec(open("D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v08b/riglib8b.py", encoding="utf-8").read())
OUTJ = sys.argv[sys.argv.index("--") + 1]
CAP = {"thigh": (-130, 60), "shin": (-10, 150), "ankle": (-60, 60), "foot": (-30, 30), "toes": (-70, 20), "hip": (-60, 60),
       "upper_arm": (-180, 90), "forearm": (-150, 70), "hand": (-120, 120), "finger": (-80, 80), "thumb": (-80, 80),
       "head": (-150, 150), "core_drum": (-150, 150), "hatch": (-120, 120)}
def cap(n):
    for k, v in CAP.items():
        if n.startswith(k): return v
    return (-90, 90)
LIM = {}
for o in ROT:
    st = subtree(o); others = {x.name for x in SOLID} - st
    pairs = {tuple(sorted((a, b))) for a in st for b in others}; rest_of(pairs)
    lo, hi = cap(o.name); res = {}
    for sgn, end in ((1, hi), (-1, lo)):
        last, why = 0, "cap"
        a = 0
        while True:
            a += sgn * 5
            if (sgn > 0 and a > end) or (sgn < 0 and a < end): break
            setj(o, a); bad = new_hits(pairs)
            if bad: why = sorted(bad.items(), key=lambda kv: -kv[1])[0]; break
            last = a
        res[sgn] = (last, why)
    setj(o, 0)
    LIM[o.name] = [res[-1][0], res[1][0]]
    print("LIMIT", o.name, o["joint_axis"], res[-1][0], res[1][0], "| lo stop", res[-1][1], "| hi stop", res[1][1])
json.dump(LIM, open(OUTJ, "w"), indent=1)
