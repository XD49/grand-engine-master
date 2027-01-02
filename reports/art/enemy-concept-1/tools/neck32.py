"""SHEPHERD-32: three neck MOODS as clips, with a motor feel. neck30.py plus three neck-only clips after frame 1840 (body still, frame-1200 pose): Neck_Searching, Neck_Curious, Neck_Angry.
Director, 2 Jan: "Neck motion can it feel more like ik mechanical joint ? ... the movement should state character or the shepherd emotion.. curious ? Searching ? Angry (been attacked). The head can do that. But dont need to be fast. Can be slow"
Each move goes from one held pose of moods32.py to the next. Every joint is its own motor: it turns about one axis at a steady top speed, eases in and out, and settles with one small tick.
The joints start one after the other: the eye first, then the lamp link (the tip), then the second boom, the root boom last. No springs, no swing.
  [FOL=0.7 the lamp link follows a jolt of its pivot: the cheap fix tried for the plant-hit jerk]  NOFBX=1 NAME=neck32 blender -b <v13c play.blend> -P neck32.py -- <scratch dir> <scratch dir>
The mood clips are not exported to the game: v14 stays as it is until the motion is approved.
v14b (the jolt fix only):  NOMOOD=1 FOL=0.7 NAME=PH_ShepherdCrane_s0_v14b_play blender -b <v13c play.blend> -P neck32.py -- <fbx dir> <work dir>"""
import os
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'neck30.py'), encoding='utf-8').read()
def rep(a, b):
    global src
    assert src.count(a) == 1, a; src = src.replace(a, b)
MOOD = r'''
exec(open(os.path.join(HERE, 'moods32.py'), encoding='utf-8').read())
CH = ('e', 'az3', 'el3', 'az2', 'el2', 'el1', 'az1')          # the motors, in the order they start: eye, lamp link (twist, bend), second boom (twist, bend), root boom bend, root turn
SPEED = dict(e=90.0, az3=45.0, el3=40.0, az2=30.0, el2=28.0, el1=20.0, az1=22.0); DELAY = dict(e=0, az3=5, el3=5, az2=12, el2=12, el1=20, az1=20); MINF = dict(e=8, az3=12, el3=12, az2=14, el2=14, el1=16, az1=16); TICK = 0.02          # degrees a second; frames after the eye; shortest move in frames; size of the settle
def prof(fr, dur):
    if fr <= 0: return 0.0
    u = fr / float(dur)
    if u < 1: return u * u * u * (u * (6 * u - 15) + 10)
    t = fr - dur; return 1.0 + TICK * math.exp(-t / 4.0) * math.sin(t * 0.9)
def azel(v):
    az = math.degrees(math.atan2(v.x, -v.y)); el = math.degrees(math.asin(max(-1, min(1, v.z))))
    if abs(az) > 90: az = az - 180 if az > 0 else az + 180; el = 180 - el
    return az, el
EYE0 = Vector((0.5, -2.5, 5.0)); WAZ = [azel(v) for v in W0['d']]; WATCH = dict(e=W0['e'].copy(), **{'az%d' % (i + 1): WAZ[i][0] for i in range(3)}, **{'el%d' % (i + 1): WAZ[i][1] for i in range(3)})
def mood(name, first, seq):          # seq: (pose name or None for the watching pose, frames held after arriving, speed scale, delay scale)
    cur = dict(WATCH); segs = {k: [] for k in CH}; T = first + 6; marks = []
    for pose, hold, sp, dl in seq:
        tg = dict(e=Vector(MOODS[pose][1]), **{'az%d' % (i + 1): MOODS[pose][0][i][0] for i in range(3)}, **{'el%d' % (i + 1): MOODS[pose][0][i][1] for i in range(3)}) if pose else dict(WATCH); end = T
        for k in CH:
            ang = math.degrees((cur[k] - EYE0).angle(tg[k] - EYE0)) if k == 'e' else abs(tg[k] - cur[k]); dur = max(MINF[k] if k == 'e' else int(round(MINF[k] / max(sp, 1.0))), int(round(ang / (SPEED[k] * sp) * FPS))); st = T + int(round(DELAY[k] * dl))
            if ang > 0.05: segs[k].append((st, dur, cur[k], tg[k])); end = max(end, st + dur)
        marks.append((pose or 'watch', end)); cur = tg; T = end + hold
    last = T
    def val(k, f):
        s_ = [s for s in segs[k] if s[0] <= f]
        if not s_: return WATCH[k]
        st, dur, a, b = s_[-1]; return lerp(a, b, prof(f - st, dur))
    for f in range(first, last + 1):
        el1 = val('el1', f); el2 = min(max(val('el2', f), el1 - 79.0), el1 - 21.0); el3 = min(max(val('el3', f), el2 - 139.0), el2 - 41.0)          # a motor stops at its joint stop: the link then rides the stop until the boom below has caught up
        REC[f] = dict(Bm=B0, d=[dvec(val('az1', f), el1), dvec(val('az2', f), el2), dvec(val('az3', f), el3)], e=val('e', f), psi=val('az1', f))
    CLIPS.append((name, first, last, None, None, None)); print('MOOD', name, first, last, 'poses reached at', marks); return last
e1 = mood('Neck_Searching', 1850, [('search1', 36, 1, 1), ('search2', 66, 1, 1), ('search3', 36, 1, 1), (None, 12, 1, 1)])
e2 = mood('Neck_Curious', e1 + 10, [('curious1', 14, 1, 1), ('curious2', 30, 1, 1), ('curious3', 30, 1, 1), ('curious4', 44, 1, 1), (None, 12, 1, 1)])
e3 = mood('Neck_Angry', e2 + 10, [('angry1', 8, 3, 0.15), ('angry2', 26, 1.6, 0.7), ('angry3', 6, 2.4, 0.6), ('angry4', 60, 1, 1), (None, 12, 1, 1)])
LAST = e3; MOODCLIPS = [c[:3] for c in CLIPS[-3:]]
'''
rep("LAST = 1840\n", MOOD if os.environ.get('NOMOOD') != '1' else "LAST = 1840; MOODCLIPS = []\n")          # NOMOOD=1 FOL=0.7 = v14 again with only the jolt fix (that is v14b)
rep("piv = p0 + L * (s.d1 + s.d2); pv = (piv - s.piv) / DT; s.piv = piv; k = c['k']", "piv = p0 + L * (s.d1 + s.d2); pv = (piv - s.piv) / DT; s.piv = piv; k = c['k']; s.x += float(os.environ.get('FOL', 0)) * c.get('fol', 0) * k * pv * DT")
rep("return dict(Bm=Bm, t1=nz(lerp(i1, W[0], a1))", "return dict(fol=1 - ramp(f, 1040, 1056), Bm=Bm, t1=nz(lerp(i1, W[0], a1))")
rep("W1, Z1, K1 = 2.6, 0.9, 0.1;", "W1, Z1, K1 = 2.6, 0.9, float(os.environ.get('K1', 0.1));")
rep("hd = d[0] + d[1] + d[2]; hd = nz(hd - bz * hd.dot(bz)); tx = nz(bz.cross(hd)); m = {'Neck_Root': frame_of(tx, bz, Rw)}; h = tx; p = P0; prev = bz; bends = []\n    for i, nm in enumerate(('Neck_1', 'Neck_2', 'Neck_3')):\n        cr = prev.cross(d[i])\n        if i and cr.length > 0.05: h2 = nz(cr)", "hd = dvec(r['psi'], 0) if 'psi' in r else d[0] + d[1] + d[2]; hd = nz(hd - bz * hd.dot(bz)); tx = nz(bz.cross(hd)); m = {'Neck_Root': frame_of(tx, bz, Rw)}; h = tx; p = P0; prev = bz; bends = []\n    for i, nm in enumerate(('Neck_1', 'Neck_2', 'Neck_3')):\n        cr = prev.cross(d[i])\n        if i and cr.length > 0.05: h2 = nz(cr)")
rep("for f in [0] + sorted(REC):\n    ff = 402 if f == 0 else f; m = M[ff]", "STEPF = {}\nfor f in [0] + sorted(REC):\n    ff = 402 if f == 0 else f; m = M[ff]")
rep("e = step.setdefault(o.name, [0, 0]); e[:] = [a, f] if a > e[0] else e", "e = step.setdefault(o.name, [0, 0]); e[:] = [a, f] if a > e[0] else e; STEPF[(o.name, f)] = a")
rep("for f in sorted(REC): M[f], NUM[f] = mats(REC[f])", "for f in sorted(REC): M[f], NUM[f] = mats(REC[f])\nif os.environ.get('DUMP'): import json as _j; _j.dump({str(f): [round(x, 2) for x in NUM[f]] for f in NUM if f >= 1850}, open(os.environ['DUMP'], 'w'))")
rep("sc.frame_end = LAST", "sc.frame_end = LAST\nfor nm_, a_, b_ in (('plant hit 705-722', 705, 722), ('charged drop 950-966', 950, 966), ('pull-out 1050-1200', 1050, 1200), ('moods', 1850, LAST))[:3 + bool(MOODCLIPS)]: print('STEPIN', nm_, {o.name: max((round(STEPF.get((o.name, f), 0), 1), f) for f in range(a_, b_ + 1) if f not in [c[1] for c in MOODCLIPS]) for o in KEYED})")
__file__ = os.path.join(HERE, 'neck30.py'); exec(compile(src, 'neck30.py', 'exec'))
