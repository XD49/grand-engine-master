"""SHEPHERD-12: the CRANE v04 = v03's model exactly (crane_rig3.py is run as it is), with the MOTION at about half speed (director, 2 Jan: "he moves too fast ... it felt weightless").
Same names, pivots and tree. The clips keep their names; their LENGTHS and FRAMES change (see work/crane_rig4.json, which also lists the impact frames).
  WalkHeavy   one cycle 7.0 s (was 3.5), 1.8 m, so 0.26 m/s. The foot is carried forward, HANGS, then falls (0.45 s) and the body sinks LATE (it starts 0.10 s after the foot lands).
  WindUp      x0.5.
  SwingPlant  the twirl x0.5, a hang at the top, the staff's fall at the speed a real fall takes (0.44 s for 0.95 m; it was 0.12 s), the settle x0.5.
  HammerLoop  the haul x0.45, the weight's fall x0.5, the ring-out after each blow only x0.67 so the hit itself stays sharp.
  ArmDead     x0.5.   Stand, Walk (v01's quick walk, kept only as a record) and Crippled: as they were.
Run headless:  blender -b -P crane_rig4.py -- <fbx_out_dir> <work_dir>"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(HERE, 'crane_rig3.py'), encoding='utf-8').read()
def sub(a, b):
    global src
    assert src.count(a) == 1, a; src = src.replace(a, b)
WARP = '''
def warp(segs):
    """times for a clip: segs = [(t0, t1, slow)], played 'slow' times slower than the pose clock. Ends exactly on the last t1."""
    D = sum((b - a) * k for a, b, k in segs); n = int(round(D * FPS)); out = []
    for i in range(n + 1):
        w = D * i / n
        for a, b, k in segs:
            if w <= (b - a) * k + 1e-9: out.append(a + w / k); break
            w -= (b - a) * k
        else: out.append(segs[-1][1])
    return out
'''
sub("NAME = 'PH_ShepherdCrane_s0_v03'", "NAME = 'PH_ShepherdCrane_s0_v04'")
sub("HT, HL, HD, HN = 3.5, 1.8, 0.64, 84", "HT, HL, HD, HN = 7.0, 1.8, 0.64, 168")
sub("HFALL = (0.5, 2.25)", "HFALL = (1.0, 4.5)")
sub("JW = (0.28, 0.62)", "JW = (0.60, 1.50)")
sub("v = (u - HD) / (1 - HD); rel = -HA + 2 * HA * sm(seg(v, 0.14, 0.93))", "v = (u - HD) / (1 - HD); rel = -HA + 2 * HA * sm(seg(v, 0.16, 0.70))                # peeled up first, carried forward, and there by the time it hangs")
sub("lift = 0.50 * (sm(v / 0.56) if v < 0.72 else 1 - ((v - 0.72) / 0.28) ** 2.4)", "lift = 0.50 * (sm(v / 0.50) if v < 0.822 else 1 - ((v - 0.822) / 0.178) ** 2.0)    # hauled up, HELD over the place it will land (0.8 s), then it falls: 0.45 s, the time a real fall takes")
sub("env = lambda x: sm(x / 0.11) * math.exp(-2.2 * max(0.0, x - 0.11))", "env = lambda x: sm((x - 0.10) / 0.24) * math.exp(-1.25 * max(0.0, x - 0.34))       # the body follows LATE: nothing for 0.10 s, then it sinks over a quarter second and comes back slowly")
sub("shud = lambda x: math.exp(-4.5 * x) * math.sin(2 * math.pi * 4.6 * x) if x > 0.08 else 0.0", "shud = lambda x: math.exp(-3.2 * (x - 0.10)) * math.sin(2 * math.pi * 3.2 * (x - 0.10)) if x > 0.10 else 0.0")
sub("swing=_per(lambda x: kick(x, 0.16, 0.34, 1.3, 4.6), q))", "swing=_per(lambda x: kick(x, 0.30, 0.34, 0.9, 3.3), q))")
sub("_clips = _clips.replace(_a,", "_clips = WARPSRC + _clips.replace(\"[2.0 + i / FPS for i in range(37)]\", \"warp([(2.0, 3.5, 2.0)])\").replace(\"[3.5 + i / FPS for i in range(56)]\", \"warp([(3.5, 4.45, 2.0), (4.45, 4.6, 3.5), (4.6, 4.72, 3.7), (4.72, 5.0, 1.5), (5.0, 5.8, 2.0)])\").replace(\"[5.8 + i / FPS for i in range(49)]\", \"warp([(5.8, 6.1, 1.5), (6.1, 7.3, 2.2), (7.3, 7.8, 2.0)])\").replace(\"[i / FPS for i in range(25)]\", \"[i / FPS / 2 for i in range(49)]\")\n_clips = _clips.replace(_a,")
sub("\"'crane_rig3.json'\" if not EIGHT else \"'crane_rig3_8.json'\"", "\"'crane_rig4.json'\" if not EIGHT else \"'crane_rig4_8.json'\"")
sub("'crane_piv3.json'", "'crane_piv4.json'")
# the impact frames, for the Coder's shake and sound and for the clip
EV = ("TIMES = {c: t for c, t, _ in CLIPS}; R0 = {c: a for c, a, b, s in RANGES}; near = lambda c, t: R0[c] + min(range(len(TIMES[c])), key=lambda i: abs(TIMES[c][i] - t))\n"
    "INFO['events'] = dict(staff_plant=near('SwingPlant', 4.72), staff_top=near('SwingPlant', 4.6), hammer_first=R0['HammerLoop'], hammer_loop_end=R0['HammerLoop'] + len(TIMES['HammerLoop']) - 1, weight_starts_up=near('HammerLoop', 6.1), weight_starts_down=near('HammerLoop', 7.3), footfall_left=near('WalkHeavy', HFALL[0]), footfall_right=near('WalkHeavy', HFALL[1]), body_sinks_after_footfall_s=0.10, walk_speed_m_s=round(HL / HT, 3), walk_cycle_m=HL)\n")
sub("exec(_clips.replace(", "exec(_clips.replace(\"json.dump(INFO, open(\", EVSRC + \"json.dump(INFO, open(\").replace(")
exec(compile(src, 'crane_rig3_as_v04', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'crane_rig3.py'), WARPSRC=WARP, EVSRC=EV))
