"""SHEPHERD-20: the CRANE v10 = the approved v06 body (crane_rig6.py; NO waist turn, no cut, no SlewRing) + three GROUND STRIKES in place of the swings.
Director, 2 Jan: "So no swinging anymore." The hammer drops on the ground: a CALL slam (calls the rollers), a PULSE on a beat (pile-driver), a CHARGED slam when a player stays close (ring about 5.7 m round where the hammer lands).
Every strike is a raise and a drop in the machine's own upright plane, so nothing turns. Old clips keep frames 0 to 570; the Ground clips follow.
Numbers for the game: work/crane_rig10A_8.json, key 'combo' (do NOT pass that file to check10.py: it writes its own json there).
Run headless:  EIGHT=1 STYLE=A PAINT=W blender -b -P crane_rig10.py -- <fbx_out_dir> <work_dir>"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
r6 = open(os.path.join(HERE, 'crane_rig6.py'), encoding='utf-8').read(); r6 = r6[:r6.rindex("exec(compile(src, 'crane_rig3_as_v06'")]
exec(compile(r6, 'crane_rig6_head', 'exec'))                    # src = v06's whole build; sub(), STYLE, TAG, WARP, EV
COMBODEF = r'''
# ================================================================== v10: three ground strikes. Keys are (frame, value, ease into it); 24 frames a second. One 'ground time' g runs through all of them.
_P0 = p_at(2.45); _H0 = _P0['H']; _GL = _P0['gl']; _WB = _GL - 1.70; _FL, _FR = _P0['feet'][1][0], _P0['feet'][-1][0]; _S0 = _P0['sp']; _Z0 = _P0['hz']; _PH0 = _P0['ph']
def _phg(Hz, ez=0.0): return -180.0 - math.degrees(math.asin((Hz - ez) / _GL))          # the staff angle that puts its end ez metres above the snow, in front
def _ch(f, keys):
    if f <= keys[0][0]: return keys[0][1]
    for k0, k1 in zip(keys, keys[1:]):
        if f <= k1[0]:
            u = (f - k0[0]) / (k1[0] - k0[0]); e = k1[2] if len(k1) > 2 else 's'
            u = sm(u) if e == 's' else u ** 1.6 if e == 'a' else u ** 2 if e == 'A' else u ** 2.6 if e == 'G' else 1 - (1 - u) ** 2 if e == 'd' else 1 - (1 - u) ** 3 if e == 'D' else u
            return k0[1] + (k1[1] - k0[1]) * u
    return keys[-1][1]
# the two poses the hammer rests in:  Q = planted far in front (after the call, between pulses)   Z = driven in close (after the charged slam)
_Q = dict(X=0.06, hz=1.76, sp=47.0, Hx=1.45, Hz=3.79, ph=_phg(3.79), w=_WB, fl=_FL + 0.10, fr=_FR - 0.26)
_Z = dict(X=0.12, hz=1.70, sp=45.0, Hx=0.85, Hz=5.20, ph=_phg(5.20), w=_WB, fl=_FL + 0.10, fr=_FR - 0.26)
_ST = dict(X=_P0['X'], hz=_Z0, sp=_S0, Hx=_H0[0], Hz=_H0[1], ph=_PH0, w=0.8, fl=_FL, fr=_FR)
def _seg(K, steps=(), thud=(), bounce=(), tug=(), kicks=()): return dict(K=K, steps=steps, thud=thud, bounce=bounce, tug=tug, kicks=kicks)
_q, _z, _s = _Q, _Z, _ST
CALL = _seg(dict(                                   # 0 stop and brace, 14 to 66 the raise, hang, 76 to 88 the drop, hit at 88, the weight arrives at 91
    X=[(0, _s['X']), (8, 0.02, 'd'), (16, -0.06), (66, -0.20), (76, -0.24), (88, 0.14, 'G'), (100, 0.04), (112, _q['X'])],
    hz=[(0, _s['hz']), (16, 1.80), (66, 1.94), (76, 1.96), (88, 1.66, 'G'), (92, 1.60), (102, 1.80), (112, _q['hz'])],
    sp=[(0, _s['sp']), (8, _s['sp'] - 1), (16, _s['sp'] + 2), (66, 60), (76, 61), (88, 45, 'G'), (92, 42), (102, 48), (112, _q['sp'])],
    Hx=[(0, _s['Hx']), (8, _s['Hx'] + 0.06), (16, _s['Hx']), (40, 1.85), (66, 1.70), (76, 1.70), (88, _q['Hx'], 'a'), (112, _q['Hx'])],
    Hz=[(0, _s['Hz']), (16, _s['Hz']), (40, 3.40), (66, 3.90), (76, 3.92), (88, _q['Hz'], 'a'), (112, _q['Hz'])],
    ph=[(0, _s['ph']), (16, _s['ph']), (40, 12, 'a'), (66, -52, 'd'), (70, -54), (76, -52), (88, _q['ph'], 'G'), (112, _q['ph'])],
    w=[(0, 0.8), (81, 0.8), (91, _WB, 'l'), (112, _WB)],
    fl=[(0, _FL), (92, _FL), (102, _q['fl']), (112, _q['fl'])], fr=[(0, _FR), (2, _FR), (13, _q['fr']), (112, _q['fr'])]),
    steps=[(-1, 2, 13, 0.24), (1, 92, 102, 0.22)], thud=[(13, 0.05), (88, 0.10), (91, 0.08), (102, 0.05)], bounce=[(88, 2.0)], kicks=[(88, 1.0)])
PULSE = _seg(dict(                                  # one beat, 40 frames: hauled up for 26, hangs, drops in 4, hit at 33, settles. Loops: frame 40 = frame 0 = Q
    X=[(0, _q['X']), (26, -0.10), (29, -0.11), (33, 0.10, 'G'), (40, _q['X'])],
    hz=[(0, _q['hz']), (26, 1.90), (29, 1.91), (33, 1.72, 'G'), (40, _q['hz'])],
    sp=[(0, _q['sp']), (26, 53), (29, 53.5), (33, 45, 'G'), (40, _q['sp'])],
    Hx=[(0, _q['Hx']), (26, 1.05, 'a'), (29, 1.05), (33, _q['Hx'], 'a'), (40, _q['Hx'])],
    Hz=[(0, _q['Hz']), (26, 4.34, 'a'), (29, 4.36), (33, _q['Hz'], 'a'), (40, _q['Hz'])],
    ph=[(0, _q['ph']), (26, _phg(4.34, 1.10), 'a'), (29, _phg(4.36, 1.14)), (33, _q['ph'], 'G'), (40, _q['ph'])],
    w=[(0, _WB), (22, _WB - 0.55, 'a'), (30, _WB - 0.55), (35, _WB, 'l'), (40, _WB)], fl=[(0, _q['fl']), (40, _q['fl'])], fr=[(0, _q['fr']), (40, _q['fr'])]),
    thud=[(33, 0.07), (35, 0.04)], kicks=[(33, 0.5)])
CHARGE = _seg(dict(                                 # 0 a tug, wrenched out, 30 to 96 hauled up and over, 96 to 108 held at the top, 108 to 121 the drop, hit at 121, the weight arrives at 124, stuck, rest from 150
    X=[(0, _q['X']), (30, -0.06), (60, -0.26), (96, -0.38), (108, -0.40), (121, 0.20, 'G'), (134, 0.08), (150, _z['X']), (186, _z['X'])],
    hz=[(0, _q['hz']), (30, 1.84), (60, 1.98), (96, 2.12), (108, 2.15), (121, 1.62, 'G'), (126, 1.56), (140, 1.76), (150, _z['hz']), (186, _z['hz'])],
    sp=[(0, _q['sp']), (30, 52), (60, 64), (96, 74), (108, 75.5), (121, 43, 'G'), (126, 39), (140, 47), (150, _z['sp']), (186, _z['sp'])],
    Hx=[(0, _q['Hx']), (30, 1.25), (60, 1.55), (96, 1.15), (108, 1.12), (121, _z['Hx'], 'a'), (186, _z['Hx'])],
    Hz=[(0, _q['Hz']), (30, 4.25), (60, 4.10), (96, 4.70), (108, 4.74), (121, _z['Hz'], 'a'), (186, _z['Hz'])],
    ph=[(0, _q['ph']), (10, _q['ph']), (30, -204, 'a'), (60, -160, 'a'), (96, -84, 'd'), (108, -82), (121, _z['ph'], 'G'), (186, _z['ph'])],
    w=[(0, _WB), (58, _WB), (68, 0.8, 'A'), (114, 0.8), (124, _WB, 'l'), (186, _WB)],
    fl=[(0, _q['fl']), (34, _q['fl']), (46, _FL - 0.12), (121, _FL - 0.12), (131, _z['fl']), (186, _z['fl'])], fr=[(0, _q['fr']), (186, _q['fr'])]),
    steps=[(1, 34, 46, 0.24), (1, 121, 131, 0.26)], thud=[(46, 0.05), (68, 0.06), (121, 0.13), (124, 0.11), (131, 0.05)], bounce=[(121, 1.2)], tug=[(2, 10), (134, 142)], kicks=[(68, 0.5), (121, 1.2)])
TOPULSE = _seg(dict(                                # from the close pose Z: wrenched out, swung forward, set down at Q with a small knock at 30
    X=[(0, _z['X']), (16, -0.08), (30, 0.10, 'a'), (36, _q['X'])], hz=[(0, _z['hz']), (16, 1.88), (30, 1.72, 'a'), (36, _q['hz'])], sp=[(0, _z['sp']), (16, 53), (30, 45.5, 'a'), (36, _q['sp'])],
    Hx=[(0, _z['Hx']), (16, 1.00), (30, _q['Hx'], 'a'), (36, _q['Hx'])], Hz=[(0, _z['Hz']), (16, 4.80), (30, _q['Hz'], 'a'), (36, _q['Hz'])],
    ph=[(0, _z['ph']), (16, -213, 'a'), (30, _q['ph'], 'a'), (36, _q['ph'])], w=[(0, _WB), (36, _WB)], fl=[(0, _z['fl']), (36, _q['fl'])], fr=[(0, _z['fr']), (36, _q['fr'])]),
    thud=[(30, 0.06)], tug=[(1, 7)], kicks=[(30, 0.4)])
RECOVER = _seg(dict(                                # from Q back to the stand: the end goes up in front, over the top and down behind; the feet square up
    X=[(0, _q['X']), (30, -0.14), (72, _s['X'])], hz=[(0, _q['hz']), (30, 1.92), (72, _s['hz'])], sp=[(0, _q['sp']), (30, 58), (72, _s['sp'])],
    Hx=[(0, _q['Hx']), (14, 1.62), (30, 1.80), (54, 1.98), (72, _s['Hx'])], Hz=[(0, _q['Hz']), (30, 3.70), (54, 3.40), (72, _s['Hz'])],
    ph=[(0, _q['ph']), (6, _q['ph']), (30, -120, 'a'), (54, -20), (72, _s['ph'], 'a')], w=[(0, _WB), (22, _WB), (38, 0.8, 'A'), (72, 0.8)],
    fl=[(0, _q['fl']), (56, _q['fl']), (68, _FL), (72, _FL)], fr=[(0, _q['fr']), (40, _q['fr']), (52, _FR), (72, _FR)]),
    steps=[(-1, 40, 52, 0.22), (1, 56, 68, 0.20)], thud=[(38, 0.04), (52, 0.04), (68, 0.04), (72, 0.03)], tug=[(1, 6)])
def _bump(f, t0): return math.exp(-(f - t0) / 7.0) * (1 - math.exp(-(f - t0) / 1.2)) if f > t0 else 0.0
def _chan(S, f):
    c = {k: _ch(f, v) for k, v in S['K'].items()}; c['ll'] = c['lr'] = 0.0
    for s_, a_, b_, h_ in S['steps']:
        if a_ < f < b_: c['ll' if s_ == 1 else 'lr'] = h_ * math.sin(math.pi * ((f - a_) / (b_ - a_)) ** 0.7)              # hauled up slowly, comes down hard
    c['hz'] -= sum(d_ * 1.9 * _bump(f, t_) for t_, d_ in S['thud'])
    for t_, k_ in S['bounce']:
        tau = (f - t_) / FPS
        if tau > 0: c['ph'] += k_ * math.exp(-5.0 * tau) * abs(math.sin(14.0 * tau))                   # the staff bounces once or twice where it lands
    for a_, b_ in S['tug']:
        if a_ < f < b_: c['ph'] += 1.2 * math.sin(math.pi * (f - a_) / (b_ - a_)); c['X'] -= 0.05 * math.sin(math.pi * (f - a_) / (b_ - a_))       # a tug that does not free it
    if S is CHARGE and 96 < f < 108: c['ph'] += 0.5 * math.sin((f - 96) * 2.6) * (f - 96) / 12; c['hz'] += 0.008 * math.sin((f - 96) * 2.6)          # it trembles under the load at the top
    c['swing'] = sum(kick(f / FPS, t_ / FPS, a_, 1.4, 5.0) for t_, a_ in S['kicks']); return c
def _mk(c):
    S_ = (c['X'] + V['Lt'] * 0.9 * math.cos(R(c['sp'])), c['hz'] + V['Lt'] * 0.9 * math.sin(R(c['sp'])))
    return dict(_P0, X=c['X'], hz=c['hz'], sp=c['sp'], S=S_, H=(c['Hx'], c['Hz']), ph=c['ph'], wf=_GL - c['w'], swing=c['swing'], feet={1: (c['fl'], c['ll']), -1: (c['fr'], c['lr'])})
G_CALL, G_PULSE, G_CHARGE, G_TOPULSE, G_RECOVER, G_END = 0, 112, 152, 338, 374, 446            # where each part starts on the ground time g
def p_ground(g):
    for S, a_ in ((RECOVER, G_RECOVER), (TOPULSE, G_TOPULSE), (CHARGE, G_CHARGE), (PULSE, G_PULSE), (CALL, G_CALL)):
        if g >= a_ + (0 if S is CALL else 1e-9) or S is CALL: return _mk(_chan(S, g - a_))
GLOW = [(0, 1.0), (16, 1.2), (66, 2.6), (76, 3.2), (88, 5.0), (100, 1.4), (112, 1.2), (138, 2.0), (145, 3.0), (150, 1.2), (152, 1.2), (182, 1.6), (248, 3.6), (260, 5.0), (273, 7.0), (286, 1.2), (302, 0.6), (338, 0.6), (374, 1.2), (446, 1.0)]       # core brightness for the game and the renders
COMBO = [('Ground_CallWindUp', 0, 76), ('Ground_CallStrike', 76, 112), ('Ground_PulseLoop', 112, 152), ('Ground_ChargeWindUp', 152, 260), ('Ground_ChargeStrike', 260, 302), ('Ground_ChargeRest', 302, 338), ('Ground_ChargeToPulse', 338, 374), ('Ground_Recover', 374, 446)]
COMBO_CLIPS = [(n_, [a_ + (1e-6 if i == 0 and a_ else 0) + i for i in range(b_ - a_ + 1)], p_ground) for n_, a_, b_ in COMBO]
_tz = []; _rc = []
for _n, _ts, _fn in COMBO_CLIPS:
    for _t in _ts: _p = _fn(_t); _tz.append((_p['H'][1] - _GL * math.sin(R(_p['ph'])), _n, round(_t))); _rc.append((math.hypot(_p['H'][0] - _p['S'][0], _p['H'][1] - _p['S'][1]), _n, round(_t)))
def _end(g): p_ = p_ground(g); return [round(p_['H'][0] - _GL * math.cos(R(p_['ph'])), 2), round(p_['H'][1] - _GL * math.sin(R(p_['ph'])), 2)]
print('GROUND reach under 0.80:', sorted(set(n_ for r_, n_, t_ in _rc if r_ < 0.80)), len([1 for r_, n_, t_ in _rc if r_ < 0.80]))
print('GROUND lowest staff end m:', min(_tz), ' highest:', max(_tz), ' arm reach m:', min(_rc), max(_rc), '(allowed 0.80 to %.2f)' % (V['L1'] + V['L2'] - 0.05))
print('GROUND ends: call top', _end(76), 'call hit', _end(88), 'pulse top', _end(G_PULSE + 29), 'pulse hit', _end(G_PULSE + 33), 'charge top', _end(G_CHARGE + 108), 'charge hit', _end(G_CHARGE + 121), 'stand', _end(G_END), 'loop', _end(112), _end(152))
'''
def COMBOFIX(c):
    def rep(a, b):
        nonlocal c
        assert c.count(a) == 1, a; c = c.replace(a, b)
    rep("CLIPS = [('Stand'", COMBODEF + "CLIPS = [('Stand'")
    rep("p_heavy)]", "p_heavy)] + COMBO_CLIPS")
    return c
EV8 = ("_o = {n_: R0[n_] - a_ for n_, a_, b_ in COMBO}; _toe = round(_Q['fl'] + 0.97, 2)\n"
       "def _f(g, n_=None): n_ = n_ or [k_ for k_, a_, b_ in COMBO if a_ <= g < b_ or g == b_ == G_END][0]; return _o[n_] + g\n"
       "def _land(g): e_ = _end(g); return dict(forward_of_root_m=e_[0], right_of_root_m=1.56, forward_of_front_toe_m=round(e_[0] - _toe, 2))\n"
       "INFO['combo'] = dict(fps=FPS, note='ground strikes, no swings, nothing turns: every strike is in the upright plane through the right shoulder, 1.56 m to the right of the root. Frames are FBX frames.', "
       "swings=[dict(name='call slam', windup=[_f(0), _f(76, 'Ground_CallWindUp')], windup_s=round(76 / FPS, 2), held_from=_f(66), strike=[_f(76), _f(88)], strike_s=round(12 / FPS, 2), hit_frame=_f(88), weight_hits=_f(91), settle_to=_f(112, 'Ground_CallStrike'), arc_deg=[0, 0], end_at_windup=_end(76), end_at_hit=_end(88), lands=_land(88), top_of_hammer_m=_end(76)[1]), "
       "dict(name='pulse, loops', loop=[_f(112), _f(152, 'Ground_PulseLoop')], beat_s=round(40 / FPS, 2), windup=[_f(112), _f(141)], windup_s=round(29 / FPS, 2), strike=[_f(141), _f(145)], strike_s=round(4 / FPS, 2), hit_frame=_f(145), weight_hits=_f(147), arc_deg=[0, 0], end_at_windup=_end(141), end_at_hit=_end(145), lands=_land(145), top_of_hammer_m=_end(141)[1]), "
       "dict(name='charged slam', windup=[_f(152), _f(260, 'Ground_ChargeWindUp')], windup_s=round(108 / FPS, 2), held_from=_f(248), strike=[_f(260), _f(273)], strike_s=round(13 / FPS, 2), hit_frame=_f(273), weight_hits=_f(276), stuck_to=_f(302, 'Ground_ChargeStrike'), settle_to=_f(302, 'Ground_ChargeStrike'), ring_radius_m=5.7, arc_deg=[0, 0], end_at_windup=_end(260), end_at_hit=_end(273), lands=_land(273), top_of_hammer_m=_end(260)[1])], "
       "rest=[_f(302), _f(338, 'Ground_ChargeRest')], to_pulse=[_f(338), _f(374, 'Ground_ChargeToPulse')], recover=[_f(374), _f(446)], "
       "steps=[dict(foot='left' if s_ == 1 else 'right', lifts=_f(a0_ + a_), lands=_f(a0_ + b_)) for S_, a0_ in ((CALL, G_CALL), (CHARGE, G_CHARGE), (RECOVER, G_RECOVER)) for s_, a_, b_, h_ in S_['steps']], "
       "thuds=[_f(a0_ + t_) for S_, a0_ in ((CALL, G_CALL), (PULSE, G_PULSE), (CHARGE, G_CHARGE), (TOPULSE, G_TOPULSE), (RECOVER, G_RECOVER)) for t_, d_ in S_['thud']], "
       "front_toe_forward_of_root_m=_toe, core_glow_combo_time=GLOW, combo_frame_of=_o)\n")
sub("NAME = 'PH_ShepherdCrane_s0_v06_%s'" % TAG, "NAME = 'PH_ShepherdCrane_s0_v10_%s'" % TAG)
sub("exec(_clips.replace(\"json.dump(INFO, open(\", EVSRC + \"json.dump(INFO, open(\")", "exec(COMBOFIX(_clips).replace(\"json.dump(INFO, open(\", EVSRC + \"json.dump(INFO, open(\")")
src = src.replace("crane_rig6%s" % STYLE, "crane_rig10%s" % STYLE).replace("crane_piv6%s" % STYLE, "crane_piv10%s" % STYLE)
exec(compile(src, 'crane_rig3_as_v10', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'crane_rig3.py'), WARPSRC=WARP, EVSRC=EV + EV8, COMBOFIX=COMBOFIX))
