"""SHEPHERD-15: the CRANE v07 = v06 (crane_rig6.py) + the close attack as a THREE-SWING COMBO (director, 2 Jan: "slow and large swing (elden ring style). A lot of anticipation. And very fast swing. 3 combo").
The rig so far moved in one plane. New here: the BODY SLEWS at the waist like a crane (a turn about the upright axis on the object 'Body', in the combo clips only), so the staff can sweep sideways.
  Combo1_WindUp       3.0 s   staff goes over the top and is laid out to the RIGHT, body turned right and sunk, then hangs
  Combo1_Strike       6 frames right-to-left sweep, then follow-through
  Combo2_WindUp       2.2 s   body coils further LEFT and rears, the staff's far end is lifted HIGH on the left, hangs
  Combo2_Strike       6 frames left-to-right back sweep, then follow-through
  Combo3_WindUp       2.6 s   body turns to the front and rears up, staff goes UPRIGHT overhead, hangs
  Combo3_Strike       5 frames overhead slam onto the ground ahead, the weight lands 2 frames later, then it settles
  Combo_Recover       3.5 s   the staff is hauled back over the top to the carry pose (= Stand)
  Combo1_WindUpAgain  2.6 s   from the end of Combo3_Strike straight to the end of Combo1_WindUp: the combo goes round again without the recovery
Each clip ends on the pose the next one starts on. Frames and hit frames: work/crane_rig7<STYLE>[_8].json, key 'combo'. Same names, pivots and tree.
Run headless:  EIGHT=1 STYLE=A blender -b -P crane_rig7.py -- <fbx_out_dir> <work_dir>"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
r6 = open(os.path.join(HERE, 'crane_rig6.py'), encoding='utf-8').read(); r6 = r6[:r6.rindex("exec(compile(src, 'crane_rig3_as_v06'")]
exec(compile(r6, 'crane_rig6_head', 'exec'))                    # src = v06's whole build; sub(), STYLE, TAG, WARP, EV
COMBODEF = r'''
# ================================================================== v07: the three-swing combo. Keys are (frame, value, ease into it); 24 frames a second.
_P0 = p_at(2.45); _H0 = _P0['H']; _GL = _P0['gl']
def _ch(f, keys):
    if f <= keys[0][0]: return keys[0][1]
    for k0, k1 in zip(keys, keys[1:]):
        if f <= k1[0]:
            u = (f - k0[0]) / (k1[0] - k0[0]); e = k1[2] if len(k1) > 2 else 's'
            u = sm(u) if e == 's' else u ** 1.6 if e == 'a' else 1 - (1 - u) ** 2 if e == 'd' else u
            return k0[1] + (k1[1] - k0[1]) * u
    return keys[-1][1]
_K = dict(
    yaw=[(0, 0), (46, -70), (60, -80), (72, -84), (78, 55, 'a'), (87, 68, 'd'), (100, 62), (140, 72), (152, 75), (158, -60, 'a'), (167, -72, 'd'), (180, -66), (218, 0), (360, 0)],
    ph=[(0, _P0['ph']), (46, -150), (60, -187), (100, -187), (140, -158), (152, -156), (158, -188.5, 'a'), (180, -188.5), (218, -82), (230, -78), (242, -76), (247, -191.8, 'a'), (276, -191.8), (290, -185), (330, -40), (360, _P0['ph'])],
    Hx=[(0, _H0[0]), (46, 1.9), (60, 2.1), (72, 2.1), (78, 2.3, 'a'), (100, 2.1), (140, 1.8), (152, 1.8), (158, 2.3, 'a'), (180, 2.1), (218, 1.5), (242, 1.45), (247, 2.3, 'a'), (276, 2.3), (330, 2.3), (360, _H0[0])],
    Hz=[(0, _H0[1]), (46, 2.7), (60, 1.7), (72, 1.7), (78, 1.6, 'a'), (100, 1.7), (140, 2.5), (152, 2.55), (158, 1.9, 'a'), (180, 1.9), (218, 3.5), (242, 3.6), (247, 1.25, 'a'), (276, 1.25), (330, 3.5), (360, _H0[1])],
    X=[(0, _P0['X']), (60, -0.25), (72, -0.28), (78, 0.30, 'a'), (100, 0.10), (152, -0.15), (158, 0.25, 'a'), (180, 0.0), (230, -0.35), (242, -0.38), (247, 0.45, 'a'), (276, 0.35), (360, _P0['X'])],
    hz=[(0, _P0['hz']), (60, 1.72), (72, 1.70), (78, 1.86, 'a'), (83, 1.74), (100, 1.85), (140, 2.02), (152, 2.04), (158, 1.80, 'a'), (163, 1.74), (180, 1.90), (230, 2.12), (242, 2.13), (247, 1.72, 'a'), (252, 1.62), (276, 1.78), (360, _P0['hz'])],
    sp=[(0, _P0['sp']), (60, 48), (72, 47), (78, 40, 'a'), (100, 46), (140, 64), (152, 66), (158, 40, 'a'), (180, 50), (230, 70), (242, 72), (247, 36, 'a'), (253, 32), (276, 42), (360, _P0['sp'])],
    w=[(0, 0.8), (48, 0.8), (59, _GL - 1.70, 'a'), (200, _GL - 1.70), (216, 0.8, 'a'), (247, 0.8), (249, _GL - 1.70, 'l'), (306, _GL - 1.70), (324, 0.8, 'a'), (360, 0.8)])
def _mk(c):
    S_ = (c['X'] + V['Lt'] * 0.9 * math.cos(R(c['sp'])), c['hz'] + V['Lt'] * 0.9 * math.sin(R(c['sp'])))
    return dict(_P0, X=c['X'], hz=c['hz'], sp=c['sp'], S=S_, H=(c['Hx'], c['Hz']), ph=c['ph'], wf=_GL - c['w'], swing=c['swing'], yaw=c['yaw'])
def _chan(f):
    c = {k: _ch(f, v) for k, v in _K.items()}; tau = (f - 247) / FPS
    if tau > 0: c['ph'] += 3.0 * math.exp(-4.0 * tau) * abs(math.sin(14.0 * tau))                      # the staff bounces once or twice on the ground
    c['swing'] = kick(f / FPS, 78 / FPS, 0.9, 1.6, 5.0) - kick(f / FPS, 158 / FPS, 0.9, 1.6, 5.0) + kick(f / FPS, 247 / FPS, 1.0, 1.4, 5.0); return c
def p_combo(f): return _mk(_chan(f))
def p_again(u):                                  # from the slam's last pose to the loaded-right pose: the tip is lifted first, then the body slews
    a, b = _chan(276), _chan(72); e1, e2 = sm(seg(u, 0.0, 0.40)), sm(seg(u, 0.12, 0.88))
    return _mk({k: a[k] + (b[k] - a[k]) * (e1 if k in ('ph', 'Hx', 'Hz') else e2) for k in a})
COMBO = [('Combo1_WindUp', 0, 72), ('Combo1_Strike', 72, 100), ('Combo2_WindUp', 100, 152), ('Combo2_Strike', 152, 180), ('Combo3_WindUp', 180, 242), ('Combo3_Strike', 242, 276), ('Combo_Recover', 276, 360)]
COMBO_CLIPS = [(n_, list(range(a_, b_ + 1)), p_combo) for n_, a_, b_ in COMBO] + [('Combo1_WindUpAgain', [i / 62 for i in range(63)], p_again)]
_tz = []; _rc = []
for _n, _ts, _fn in COMBO_CLIPS:
    for _t in _ts: _p = _fn(_t); _tz.append((_p['H'][1] - _GL * math.sin(R(_p['ph'])), _n, _t)); _rc.append(math.hypot(_p['H'][0] - _p['S'][0], _p['H'][1] - _p['S'][1]))
print('COMBO short reach:', [(n_, t_, round(r_, 2)) for (z_, n_, t_), r_ in zip(_tz, _rc) if r_ < 0.80][::4]); print('COMBO S H at keys:', [(f, [round(x, 2) for x in p_combo(f)['S'] + p_combo(f)['H']]) for f in (0, 46, 60, 72, 78, 100, 152, 158, 218, 242, 247)])
print('COMBO lowest staff tip m:', min(_tz), ' arm reach m: %.2f to %.2f (allowed 0.92 to %.2f)' % (min(_rc), max(_rc), V['L1'] + V['L2'] - 0.05))
'''
def COMBOFIX(c):
    def rep(a, b):
        nonlocal c
        assert c.count(a) == 1, a; c = c.replace(a, b)
    rep("CLIPS = [('Stand'", COMBODEF + "CLIPS = [('Stand'")
    rep("p_heavy)]", "p_heavy)] + COMBO_CLIPS")
    rep("p = fn(t); spin =", "p = fn(t); yaw_ = p.pop('yaw', 0.0); spin =")
    rep("o.rotation_euler = (th - thp, 0, 0)", "o.rotation_euler = (th - thp, 0, R(yaw_) if k == 'Body' else 0)")
    rep("CHECK.append((frame,", "cname.startswith('Combo') or CHECK.append((frame,")
    return c
EV7 = ("INFO['combo'] = dict(fps=FPS, slew='the object Body turns about its upright axis in the Combo clips only', "
       "swings=[dict(name='right-to-left sweep', windup=[R0['Combo1_WindUp'], R0['Combo1_WindUp'] + 72], hang_from=R0['Combo1_WindUp'] + 60, strike=[R0['Combo1_Strike'], R0['Combo1_Strike'] + 6], follow_through_to=R0['Combo1_Strike'] + 28), "
       "dict(name='left-to-right back sweep', windup=[R0['Combo2_WindUp'], R0['Combo2_WindUp'] + 52], hang_from=R0['Combo2_WindUp'] + 40, strike=[R0['Combo2_Strike'], R0['Combo2_Strike'] + 6], follow_through_to=R0['Combo2_Strike'] + 28), "
       "dict(name='overhead slam', windup=[R0['Combo3_WindUp'], R0['Combo3_WindUp'] + 62], hang_from=R0['Combo3_WindUp'] + 50, strike=[R0['Combo3_Strike'], R0['Combo3_Strike'] + 5], staff_hits_ground=R0['Combo3_Strike'] + 5, weight_hits=R0['Combo3_Strike'] + 7, settle_to=R0['Combo3_Strike'] + 34)], "
       "recover=[R0['Combo_Recover'], R0['Combo_Recover'] + 84], again=[R0['Combo1_WindUpAgain'], R0['Combo1_WindUpAgain'] + 62])\n")
sub("NAME = 'PH_ShepherdCrane_s0_v06_%s'" % TAG, "NAME = 'PH_ShepherdCrane_s0_v07_%s'" % TAG)
sub("exec(_clips.replace(\"json.dump(INFO, open(\", EVSRC + \"json.dump(INFO, open(\")", "exec(COMBOFIX(_clips).replace(\"json.dump(INFO, open(\", EVSRC + \"json.dump(INFO, open(\")")
src = src.replace("crane_rig6%s" % STYLE, "crane_rig7%s" % STYLE).replace("crane_piv6%s" % STYLE, "crane_piv7%s" % STYLE)
exec(compile(src, 'crane_rig3_as_v07', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'crane_rig3.py'), WARPSRC=WARP, EVSRC=EV + EV7, COMBOFIX=COMBOFIX))
