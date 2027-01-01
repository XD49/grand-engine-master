"""SHEPHERD-16: the CRANE v08 = v06 (crane_rig6.py) + the close attack as a THREE-SWING COMBO with THREE DIFFERENT RHYTHMS (director, 2 Jan: "It shouldnt be too rigid same rhythm or else it is too easy to dodge").
Replaces v07 (crane_rig7.py: same beat three times, 8 m reach). The BODY SLEWS at the waist (a turn about the upright axis on the object 'Body', in the combo clips only).
The staff is held high and steep so its end reaches about 5.6 m from the root, not 8 m.
  Combo1_WindUp       1.5 s    staff over the top, laid out to the RIGHT with its end in the snow; body turned right, sunk
  Combo1_Strike       5 frames flat sweep right to left along the ground, + 7 frames follow-through
  Combo2_WindUp       0.9 s    quick: body coils further left and rears, the staff's end is lifted HIGH on the left
  Combo2_Strike       5 frames back-hand, left to right, coming DOWN across, + 7 frames follow-through
  Combo3_WindUp       2.2 s    body square and risen, staff UPRIGHT overhead, reached after 1.25 s and HELD 0.95 s
  Combo3_Strike       5 frames overhead slam straight ahead; the weight lands 2 frames later; + settle
  Combo_Rest          1.5 s    sagged on the staff, open to attack
  Combo1_WindUpAgain  1.5 s    from the end of Combo_Rest to the end of Combo1_WindUp: round again while a player is in range
  Combo_Recover       3.0 s    from the end of Combo_Rest back to the carry pose (= Stand)
Frames, hit frames and a core glow curve for the game: work/crane_rig8<STYLE>[_8].json, key 'combo'. Same names, pivots and tree.
Run headless:  EIGHT=1 STYLE=A blender -b -P crane_rig8.py -- <fbx_out_dir> <work_dir>"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
r6 = open(os.path.join(HERE, 'crane_rig6.py'), encoding='utf-8').read(); r6 = r6[:r6.rindex("exec(compile(src, 'crane_rig3_as_v06'")]
exec(compile(r6, 'crane_rig6_head', 'exec'))                    # src = v06's whole build; sub(), STYLE, TAG, WARP, EV
COMBODEF = r'''
# ================================================================== v08: the three-swing combo. Keys are (frame, value, ease into it); 24 frames a second.
_P0 = p_at(2.45); _H0 = _P0['H']; _GL = _P0['gl']; _WB = _GL - 1.70
def _ch(f, keys):
    if f <= keys[0][0]: return keys[0][1]
    for k0, k1 in zip(keys, keys[1:]):
        if f <= k1[0]:
            u = (f - k0[0]) / (k1[0] - k0[0]); e = k1[2] if len(k1) > 2 else 's'
            u = sm(u) if e == 's' else u ** 1.6 if e == 'a' else 1 - (1 - u) ** 2 if e == 'd' else u
            return k0[1] + (k1[1] - k0[1]) * u
    return keys[-1][1]
_K = dict(
    yaw=[(0, 0), (30, -80), (36, -84), (41, 60, 'a'), (48, 70, 'd'), (64, 80), (70, 82), (75, -55, 'a'), (82, -66, 'd'), (112, 0), (260, 0)],
    ph=[(0, _P0['ph']), (30, -214), (36, -217), (48, -217), (64, -172), (70, -170), (75, -217, 'a'), (82, -217), (112, -80), (135, -76), (140, -219.2, 'a'), (188, -219.2), (235, -40), (260, _P0['ph'])],
    Hx=[(0, _H0[0]), (14, 1.9), (30, 0.8), (36, 0.8), (41, 0.9, 'a'), (48, 0.8), (64, 0.9), (70, 0.9), (75, 0.9, 'a'), (82, 0.8), (97, 1.45), (112, 1.45), (135, 1.4), (140, 1.3, 'a'), (188, 1.3), (235, 2.0), (260, _H0[0])],
    Hz=[(0, _H0[1]), (14, 3.9), (30, 4.0), (36, 4.0), (41, 3.9, 'a'), (48, 4.0), (64, 4.4), (70, 4.45), (75, 3.9, 'a'), (82, 4.0), (97, 4.3), (112, 3.6), (135, 3.7), (140, 3.8, 'a'), (188, 3.8), (235, 3.5), (260, _H0[1])],
    X=[(0, _P0['X']), (30, -0.20), (36, -0.22), (41, 0.20, 'a'), (48, 0.10), (70, -0.15), (75, 0.20, 'a'), (82, 0.05), (112, -0.30), (135, -0.36), (140, 0.10, 'a'), (152, 0.08), (188, 0.05), (260, _P0['X'])],
    hz=[(0, _P0['hz']), (30, 1.74), (36, 1.72), (41, 1.86, 'a'), (45, 1.76), (48, 1.80), (64, 2.02), (70, 2.04), (75, 1.80, 'a'), (79, 1.72), (82, 1.80), (112, 2.12), (135, 2.13), (140, 1.72, 'a'), (144, 1.62), (152, 1.74), (170, 1.66), (188, 1.80), (260, _P0['hz'])],
    sp=[(0, _P0['sp']), (30, 48), (36, 47), (41, 42, 'a'), (48, 46), (64, 64), (70, 66), (75, 42, 'a'), (82, 48), (112, 70), (135, 72), (140, 44, 'a'), (145, 40), (152, 44), (188, 44), (260, _P0['sp'])],
    w=[(0, 0.8), (24, 0.8), (33, _WB, 'a'), (86, _WB), (102, 0.8, 'a'), (140, 0.8), (142, _WB, 'l'), (210, _WB), (228, 0.8, 'a'), (260, 0.8)])
GLOW = [(0, 1.0), (36, 3.0), (41, 5.0), (48, 1.5), (70, 3.0), (75, 5.0), (82, 1.5), (112, 2.5), (135, 4.0), (140, 6.0), (152, 1.0), (188, 0.6), (260, 1.0)]       # core brightness for the game and the renders: builds in each wind-up, flashes on the strike, dim in the rest
def _mk(c):
    S_ = (c['X'] + V['Lt'] * 0.9 * math.cos(R(c['sp'])), c['hz'] + V['Lt'] * 0.9 * math.sin(R(c['sp'])))
    return dict(_P0, X=c['X'], hz=c['hz'], sp=c['sp'], S=S_, H=(c['Hx'], c['Hz']), ph=c['ph'], wf=_GL - c['w'], swing=c['swing'], yaw=c['yaw'])
def _chan(f):
    c = {k: _ch(f, v) for k, v in _K.items()}; tau = (f - 140) / FPS
    if tau > 0: c['ph'] += 2.0 * math.exp(-5.0 * tau) * abs(math.sin(14.0 * tau))                      # the staff bounces once or twice on the ground
    c['swing'] = kick(f / FPS, 41 / FPS, 0.9, 1.6, 5.0) - kick(f / FPS, 75 / FPS, 0.9, 1.6, 5.0) + kick(f / FPS, 140 / FPS, 1.0, 1.4, 5.0); return c
def p_combo(f): return _mk(_chan(f))
def p_again(u):                                  # from the rest pose to the loaded-right pose: the staff's end is dragged round through the snow as the body slews
    a, b = _chan(188), _chan(36); e = sm(seg(u, 0.0, 0.84)); return _mk({k: a[k] + (b[k] - a[k]) * e for k in a})
COMBO = [('Combo1_WindUp', 0, 36), ('Combo1_Strike', 36, 48), ('Combo2_WindUp', 48, 70), ('Combo2_Strike', 70, 82), ('Combo3_WindUp', 82, 135), ('Combo3_Strike', 135, 152), ('Combo_Rest', 152, 188)]
COMBO_CLIPS = [(n_, list(range(a_, b_ + 1)), p_combo) for n_, a_, b_ in COMBO] + [('Combo1_WindUpAgain', [i / 36 for i in range(37)], p_again), ('Combo_Recover', list(range(188, 261)), p_combo)]
_tz = []; _rc = []; _rr = []
for _n, _ts, _fn in COMBO_CLIPS:
    for _t in _ts:
        _p = _fn(_t); _tz.append((_p['H'][1] - _GL * math.sin(R(_p['ph'])), _n, _t)); _rc.append((math.hypot(_p['H'][0] - _p['S'][0], _p['H'][1] - _p['S'][1]), _n, _t))
        if _tz[-1][0] < 2.0 and _n != 'Combo_Recover' and not (_n == 'Combo1_WindUp' and _t < 24): _rr.append(_p['H'][0] - _GL * math.cos(R(_p['ph'])))
REACH = max(_rr); print('COMBO lowest staff end m:', min(_tz), ' arm reach m:', min(_rc), max(_rc), '(allowed 0.80 to %.2f)' % (V['L1'] + V['L2'] - 0.05), ' reach from the root where the staff end is under 2 m high, m: %.2f' % REACH)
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
EV8 = ("_c = lambda n_: R0[n_]\n"
       "INFO['combo'] = dict(fps=FPS, slew='the object Body turns about its upright axis in the Combo clips only', reach_m=round(REACH, 2), "
       "swings=[dict(name='flat sweep, right to left', windup=[_c('Combo1_WindUp'), _c('Combo1_WindUp') + 36], windup_s=1.5, strike=[_c('Combo1_Strike'), _c('Combo1_Strike') + 5], strike_s=round(5 / FPS, 2), hit_frame=_c('Combo1_Strike') + 4, arc_deg=[-84, 60], end_height_m=[0.4, 0.3], follow_through_to=_c('Combo1_Strike') + 12), "
       "dict(name='back-hand, left to right, coming down', windup=[_c('Combo2_WindUp'), _c('Combo2_WindUp') + 22], windup_s=0.92, strike=[_c('Combo2_Strike'), _c('Combo2_Strike') + 5], strike_s=round(5 / FPS, 2), hit_frame=_c('Combo2_Strike') + 4, arc_deg=[82, -55], end_height_m=[5.5, 0.3], follow_through_to=_c('Combo2_Strike') + 12), "
       "dict(name='overhead slam', windup=[_c('Combo3_WindUp'), _c('Combo3_WindUp') + 53], windup_s=2.21, held_from=_c('Combo3_WindUp') + 30, strike=[_c('Combo3_Strike'), _c('Combo3_Strike') + 5], strike_s=round(5 / FPS, 2), hit_frame=_c('Combo3_Strike') + 5, weight_hits=_c('Combo3_Strike') + 7, arc_deg=[0, 0], end_height_m=[9.5, 0.0], settle_to=_c('Combo3_Strike') + 17)], "
       "rest=[_c('Combo_Rest'), _c('Combo_Rest') + 36], again=[_c('Combo1_WindUpAgain'), _c('Combo1_WindUpAgain') + 36], recover=[_c('Combo_Recover'), _c('Combo_Recover') + 72], "
       "core_glow_combo_time=GLOW, combo_frame_of=dict({n_: _c(n_) - a_ for n_, a_, b_ in COMBO}, Combo_Recover=_c('Combo_Recover') - 188))\n")
sub("NAME = 'PH_ShepherdCrane_s0_v06_%s'" % TAG, "NAME = 'PH_ShepherdCrane_s0_v08_%s'" % TAG)
sub("exec(_clips.replace(\"json.dump(INFO, open(\", EVSRC + \"json.dump(INFO, open(\")", "exec(COMBOFIX(_clips).replace(\"json.dump(INFO, open(\", EVSRC + \"json.dump(INFO, open(\")")
src = src.replace("crane_rig6%s" % STYLE, "crane_rig8%s" % STYLE).replace("crane_piv6%s" % STYLE, "crane_piv8%s" % STYLE)
exec(compile(src, 'crane_rig3_as_v08', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'crane_rig3.py'), WARPSRC=WARP, EVSRC=EV + EV8, COMBOFIX=COMBOFIX))
