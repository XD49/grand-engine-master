"""SHEPHERD-18: the CRANE v09 = v06 (crane_rig6.py) + a TURNING RING at the waist + the three-swing combo as a WEIGHT pass, A mecha only.
Director, 2 Jan: "The animation should show that the hammer is really heavy.. and it if need to be slow then slow. To show the weight and scale. Keep the staff long."
- New object SlewRing (child of Hips, parent of Body): the combo's turn is keyed on it. The body's bottom is pushed up above the hip parts, the walk drive
  exhaust is cut to a stub, the rags hang from the front edge, the core sits 0.07 m higher.
- The combo: the time the mass needs (wind-ups 3.2 / 1.3 / 4.6 s), body first and staff after, brace steps and catching steps, a rebound for the back-hand,
  the slam sticks in the ground. Same nine clip names as v08, frames 571 to 1109. Old clips keep frames 0 to 570.
Numbers for the game: work/crane_rig9A_8.json, key 'combo' (do NOT pass that file to check10.py: it writes its own json there).
Run headless:  EIGHT=1 STYLE=A PAINT=W blender -b -P crane_rig9.py -- <fbx_out_dir> <work_dir>"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
r6 = open(os.path.join(HERE, 'crane_rig6.py'), encoding='utf-8').read(); r6 = r6[:r6.rindex("exec(compile(src, 'crane_rig3_as_v06'")]
exec(compile(r6, 'crane_rig6_head', 'exec'))                    # src = v06's whole build; sub(), STYLE, TAG, WARP, EV
COMBODEF = r'''
# ================================================================== v09: the three-swing combo as a WEIGHT pass. Keys are (frame, value, ease into it); 24 frames a second.
_P0 = p_at(2.45); _H0 = _P0['H']; _GL = _P0['gl']; _WB = _GL - 1.70; _FL, _FR = _P0['feet'][1][0], _P0['feet'][-1][0]; _S0 = _P0['sp']; _Z0 = _P0['hz']
print('COMBO rest: feet', _P0['feet'], 'X', _P0['X'], 'hz', _Z0, 'sp', _S0, 'H', _H0, 'S', _P0['S'])
def _ch(f, keys):
    if f <= keys[0][0]: return keys[0][1]
    for k0, k1 in zip(keys, keys[1:]):
        if f <= k1[0]:
            u = (f - k0[0]) / (k1[0] - k0[0]); e = k1[2] if len(k1) > 2 else 's'
            u = sm(u) if e == 's' else u ** 1.6 if e == 'a' else u ** 2 if e == 'A' else u ** 2.6 if e == 'G' else 1 - (1 - u) ** 2 if e == 'd' else 1 - (1 - u) ** 3 if e == 'D' else u
            return k0[1] + (k1[1] - k0[1]) * u
    return keys[-1][1]
T_S1, T_S2, T_S3 = 76, 146, 294                  # first frame of each strike
_K = dict(
    yaw=[(0, 0), (12, 0), (40, -45), (60, -72), (72, -86), (76, -84), (94, 44, 'A'), (106, 94, 'D'), (114, 88), (136, 92), (146, 92), (164, -40, 'A'), (176, -88, 'D'), (184, -84), (190, -84), (228, 0), (460, 0)],
    ph=[(0, _P0['ph']), (12, _P0['ph']), (30, 10, 'a'), (50, -80, 'a'), (60, -215, 'a'), (62, -217), (98, -217), (136, -170, 'd'), (146, -168), (160, -217, 'a'), (228, -217), (266, -80), (294, -72), (306, -219.2, 'G'), (326, -219.2), (336, -213), (346, -219.2), (382, -219.2), (430, -40), (454, _P0['ph'])],
    Hx=[(0, _H0[0]), (20, 1.9), (50, 1.2), (60, 1.0), (76, 1.0), (86, 0.85), (94, 1.5, 'a'), (106, 1.2), (114, 1.0), (136, 0.9), (146, 0.9), (154, 0.85), (164, 1.5, 'a'), (176, 1.2), (184, 1.0), (228, 1.0), (246, 1.45), (266, 1.45), (294, 1.35), (306, 1.75, 'a'), (382, 1.75), (430, 2.0), (454, _H0[0])],
    Hz=[(0, _H0[1]), (20, 3.9), (50, 4.3), (60, 4.05), (76, 4.05), (86, 4.0), (94, 3.9, 'a'), (106, 3.95), (114, 4.0), (136, 4.45), (146, 4.5), (154, 4.4), (164, 3.9, 'a'), (176, 3.95), (184, 4.05), (228, 4.05), (246, 4.3), (266, 3.6), (294, 3.75), (306, 3.8, 'a'), (382, 3.8), (430, 3.5), (454, _H0[1])],
    X=[(0, _P0['X']), (10, -0.10), (50, -0.32), (60, -0.18), (76, -0.26), (94, 0.16, 'A'), (106, 0.26, 'D'), (114, 0.10), (136, -0.18), (146, -0.22), (164, 0.16, 'A'), (176, 0.26, 'D'), (184, 0.08), (228, -0.10), (266, -0.30), (294, -0.38), (306, 0.10, 'G'), (326, 0.10), (336, -0.12), (346, 0.05), (382, 0.05), (454, _P0['X'])],
    hz=[(0, _Z0), (10, 1.84), (50, 1.90), (60, 1.74), (76, 1.72), (94, 1.80, 'A'), (106, 1.74), (114, 1.80), (136, 1.98), (146, 2.00), (164, 1.78, 'A'), (176, 1.72), (184, 1.78), (228, 1.80), (266, 2.12), (294, 2.14), (306, 1.70, 'G'), (310, 1.60), (326, 1.68), (336, 1.86), (346, 1.78), (364, 1.74), (382, 1.80), (454, _Z0)],
    sp=[(0, _S0), (12, _S0 + 2), (50, 60), (60, 54), (76, 56), (94, 51, 'A'), (106, 55), (114, 56), (136, 62), (146, 62), (164, 51, 'A'), (176, 55), (184, 54), (228, 56), (266, 72), (294, 74), (306, 44, 'G'), (310, 40), (326, 43), (336, 50), (346, 44), (382, 44), (454, _S0)],
    w=[(0, 0.8), (46, 0.8), (58, _WB, 'a'), (118, _WB), (134, 0.8, 'a'), (153, 0.8), (163, _WB, 'a'), (238, _WB), (252, 0.8, 'a'), (300, 0.8), (309, _WB, 'l'), (398, _WB), (420, 0.8, 'a'), (460, 0.8)],
    fl=[(0, _FL), (136, _FL), (146, _FL - 0.32), (166, _FL - 0.32), (178, _FL + 0.10), (210, _FL + 0.10), (222, _FL), (460, _FL)],                # left foot: braces back before the back-hand, catches it after, squares up for the slam
    fr=[(0, _FR), (2, _FR), (12, _FR - 0.34), (96, _FR - 0.34), (108, _FR + 0.10), (192, _FR + 0.10), (204, _FR), (460, _FR)])                   # right foot: braces back at the start, catches the sweep, squares up
_STEPS = [(-1, 2, 12, 0.24), (-1, 96, 108, 0.30), (1, 136, 146, 0.24), (1, 166, 178, 0.30), (-1, 192, 204, 0.20), (1, 210, 222, 0.20)]           # side, lifts off, lands, how high
_THUD = [(60, 0.10), (108, 0.09), (134, 0.04), (178, 0.09), (309, 0.12)] + [(b_, 0.05) for s_, a_, b_, h_ in _STEPS if b_ not in (108, 178)]        # the body drops a little when the staff lands, when a foot lands, when the weight arrives
GLOW = [(0, 1.0), (60, 2.5), (76, 3.2), (90, 5.0), (100, 1.6), (146, 3.2), (160, 5.0), (170, 1.6), (228, 2.0), (266, 3.0), (294, 4.5), (306, 6.0), (318, 1.2), (346, 0.6), (382, 0.6), (454, 1.0)]       # core brightness for the game and the renders
def _mk(c):
    S_ = (c['X'] + V['Lt'] * 0.9 * math.cos(R(c['sp'])), c['hz'] + V['Lt'] * 0.9 * math.sin(R(c['sp'])))
    return dict(_P0, X=c['X'], hz=c['hz'], sp=c['sp'], S=S_, H=(c['Hx'], c['Hz']), ph=c['ph'], wf=_GL - c['w'], swing=c['swing'], yaw=c['yaw'], feet={1: (c['fl'], c['ll']), -1: (c['fr'], c['lr'])})
def _bump(f, t0): return math.exp(-(f - t0) / 7.0) * (1 - math.exp(-(f - t0) / 1.2)) if f > t0 else 0.0
def _chan(f):
    c = {k: _ch(f, v) for k, v in _K.items()}; c['ll'] = c['lr'] = 0.0
    for s_, a_, b_, h_ in _STEPS:
        if a_ < f < b_: c['ll' if s_ == 1 else 'lr'] = h_ * math.sin(math.pi * ((f - a_) / (b_ - a_)) ** 0.7)              # hauled up slowly, comes down hard
    c['hz'] -= sum(d_ * 1.9 * _bump(f, t_) for t_, d_ in _THUD)
    for t_, k_ in ((60, 2.0), (306, 2.0)):
        tau = (f - t_) / FPS
        if tau > 0: c['ph'] += k_ * math.exp(-5.0 * tau) * abs(math.sin(14.0 * tau))                   # the staff bounces once or twice where it lands
    if 316 < f < 324: c['ph'] += 1.2 * math.sin(math.pi * (f - 316) / 8); c['X'] -= 0.05 * math.sin(math.pi * (f - 316) / 8)       # one tug that does not free it
    c['swing'] = kick(f / FPS, 91 / FPS, 0.9, 1.6, 5.0) - kick(f / FPS, 161 / FPS, 0.9, 1.6, 5.0) + kick(f / FPS, 306 / FPS, 1.0, 1.4, 5.0) + kick(f / FPS, 60 / FPS, 0.5, 1.4, 5.0); return c
def p_combo(f): return _mk(_chan(f))
def p_again(u):                                  # from the rest pose to the loaded-right pose: the right foot braces back, the body slews, the staff's end is dragged round through the snow
    a, b = _chan(382), _chan(76); e = sm(seg(u, 0.08, 0.90)); c = {k: a[k] + (b[k] - a[k]) * e for k in a}
    v = seg(u, 0.04, 0.20); c['fr'] = a['fr'] + (b['fr'] - a['fr']) * sm(v); c['lr'] = 0.24 * math.sin(math.pi * v ** 0.7); c['sp'] = a['sp'] + (b['sp'] - a['sp']) * sm(seg(u, 0.0, 0.22)); c['hz'] -= 0.05 * 1.9 * _bump(u * 76, 0.20 * 76); return _mk(c)
COMBO = [('Combo1_WindUp', 0, 76), ('Combo1_Strike', 76, 114), ('Combo2_WindUp', 114, 146), ('Combo2_Strike', 146, 184), ('Combo3_WindUp', 184, 294), ('Combo3_Strike', 294, 346), ('Combo_Rest', 346, 382)]
COMBO_CLIPS = [(n_, list(range(a_, b_ + 1)), p_combo) for n_, a_, b_ in COMBO] + [('Combo1_WindUpAgain', [i / 76 for i in range(77)], p_again), ('Combo_Recover', list(range(382, 455)), p_combo)]
_tz = []; _rc = []; _rr = []; _lim = []
for _n, _ts, _fn in COMBO_CLIPS:
    for _t in _ts:
        _p = _fn(_t); _tz.append((_p['H'][1] - _GL * math.sin(R(_p['ph'])), _n, _t)); _rc.append((math.hypot(_p['H'][0] - _p['S'][0], _p['H'][1] - _p['S'][1]), _n, _t))
        if abs(_p['yaw']) > 10 and not (_S0 - 0.5 <= _p['sp'] <= _S0 + 12.5): _lim.append((_n, _t, round(_p['yaw']), round(_p['sp'], 1)))
        if _tz[-1][0] < 2.0 and _n != 'Combo_Recover' and not (_n == 'Combo1_WindUp' and _t < 58): _rr.append(_p['H'][0] - _GL * math.cos(R(_p['ph'])))
REACH = max(_rr); print('COMBO lowest staff end m:', min(_tz), ' arm reach m:', min(_rc), max(_rc), '(allowed 0.80 to %.2f)' % (V['L1'] + V['L2'] - 0.05), ' reach from the root where the staff end is under 2 m high, m: %.2f' % REACH, ' pitch out of the turning limit:', _lim[:6], len(_lim))
def _hit(a_, b_):                                 # the frame where the turning body faces straight ahead
    return min(range(a_, b_), key=lambda f: abs(_ch(f, _K['yaw'])))
HIT1, HIT2 = _hit(77, 106), _hit(147, 176)
def _end(f): p_ = p_combo(f); return [round(p_['H'][0] - _GL * math.cos(R(p_['ph'])), 2), round(p_['H'][1] - _GL * math.sin(R(p_['ph'])), 2)]
print('COMBO hits', HIT1, HIT2, 'ends', _end(76), _end(HIT1), _end(106), _end(146), _end(HIT2), _end(176), _end(294), _end(306))
'''
def COMBOFIX(c):
    def rep(a, b):
        nonlocal c
        assert c.count(a) == 1, a; c = c.replace(a, b)
    rep("CLIPS = [('Stand'", COMBODEF + "CLIPS = [('Stand'")
    rep("p_heavy)]", "p_heavy)] + COMBO_CLIPS")
    rep("p = fn(t); spin =", "p = fn(t); yaw_ = p.pop('yaw', 0.0); spin =")
    rep("CHECK.append((frame,", "OBJ['SlewRing'].rotation_euler = (0, 0, R(yaw_)); OBJ['SlewRing'].keyframe_insert('rotation_euler', frame=frame); OBJ['SlewRing'].keyframe_insert('location', frame=frame)\n        cname.startswith('Combo') or CHECK.append((frame,")
    return c
EV8 = ("_c = lambda n_: R0[n_]\n"
       "_o = dict({n_: _c(n_) - a_ for n_, a_, b_ in COMBO}, Combo_Recover=_c('Combo_Recover') - 382)\n"
       "INFO['combo'] = dict(fps=FPS, slew='the object SlewRing (child of Hips, parent of Body) turns about its upright axis in the Combo clips only', reach_m=round(REACH, 2), "
       "swings=[dict(name='flat sweep, its right to its left', windup=[_c('Combo1_WindUp'), _c('Combo1_WindUp') + 76], windup_s=round(76 / FPS, 2), strike=[_c('Combo1_Strike'), _c('Combo1_Strike') + 18], strike_s=round(18 / FPS, 2), hit_frame=_o['Combo1_Strike'] + HIT1, arc_deg=[-84, 94], end_at_windup=_end(76), end_at_hit=_end(HIT1), follow_through_to=_c('Combo1_Strike') + 38, catch_step_lands=_o['Combo1_Strike'] + 108), "
       "dict(name='back-hand rebound, its left to its right, coming down', windup=[_c('Combo2_WindUp'), _c('Combo2_WindUp') + 32], windup_s=round(32 / FPS, 2), strike=[_c('Combo2_Strike'), _c('Combo2_Strike') + 18], strike_s=round(18 / FPS, 2), hit_frame=_o['Combo2_Strike'] + HIT2, arc_deg=[92, -88], end_at_windup=_end(146), end_at_hit=_end(HIT2), follow_through_to=_c('Combo2_Strike') + 38, catch_step_lands=_o['Combo2_Strike'] + 178), "
       "dict(name='overhead slam', windup=[_c('Combo3_WindUp'), _c('Combo3_WindUp') + 110], windup_s=round(110 / FPS, 2), held_from=_o['Combo3_WindUp'] + 266, strike=[_c('Combo3_Strike'), _c('Combo3_Strike') + 12], strike_s=round(12 / FPS, 2), hit_frame=_o['Combo3_Strike'] + 306, weight_hits=_o['Combo3_Strike'] + 309, stuck_to=_o['Combo3_Strike'] + 326, arc_deg=[0, 0], end_at_windup=_end(294), end_at_hit=_end(306), settle_to=_c('Combo3_Strike') + 52)], "
       "rest=[_c('Combo_Rest'), _c('Combo_Rest') + 36], again=[_c('Combo1_WindUpAgain'), _c('Combo1_WindUpAgain') + 76], recover=[_c('Combo_Recover'), _c('Combo_Recover') + 72], steps=[dict(foot='left' if s_ == 1 else 'right', lifts=a_, lands=b_) for s_, a_, b_, h_ in _STEPS], thuds=[t_ for t_, d_ in _THUD], "
       "core_glow_combo_time=GLOW, combo_frame_of=_o)\n")
sub("NAME = 'PH_ShepherdCrane_s0_v06_%s'" % TAG, "NAME = 'PH_ShepherdCrane_s0_v09_%s'" % TAG)
# ---- v09 waist: the exhaust of the walk drive is cut down to a stub under the body's new bottom (the tall stack stood where the turned body sweeps)
DEEP = os.environ.get('WAIST') == 'DEEP'        # SHEPHERD-19: WAIST=DEEP keeps v06's deep body, long rags and tall stack (only the parenting to SlewRing stays), for the waist option stills
if not DEEP:
    sub("tp = Vector((Xb - 0.56, ysk, hz + 1.24))", "tp = Vector((Xb - 0.62, ysk, hz + 0.46))")
    sub("tp2 = Vector((Xb - 0.24, ysk, hz + 1.02))", "tp2 = Vector((Xb - 0.30, ysk, hz + 0.50))")
# ---- the SLEW RING: a drum between the thigh hubs, toothed, with two cheeks that carry the body's pitch axle. Its own object, child of Hips; the Body hangs on it.
sub("PIV['Emit_WalkDrive'] = tp.copy()", "PIV['Emit_WalkDrive'] = tp.copy(); STATIC['SlewRing'] = 'Hips'; PIV['SlewRing'] = HP.copy(); mset('Steel'); cyl('SlewRing', HP + Vector((0, 0, -0.27)), HP + Vector((0, 0, 0.22)), 0.33, segs=12); cyl('SlewRing', HP + Vector((0, 0, 0.22)), HP + Vector((0, 0, 0.29)), 0.36, segs=12); cyl('SlewRing', HP + Vector((0, 0, -0.27)), HP + Vector((0, 0, -0.20)), 0.36, segs=12)\n"
    "for _a in range(0, 360, 30): cyl('SlewRing', HP + Vector((0.31 * math.cos(R(_a)), 0.31 * math.sin(R(_a)), 0.04)), HP + Vector((0.37 * math.cos(R(_a)), 0.37 * math.sin(R(_a)), 0.04)), 0.045, segs=4)\n"
    "mset('Module')\nfor _y in (-0.25, 0.25): hull('SlewRing', [HP + Vector((x_, _y + d_, z_)) for x_, z_ in ((-0.16, 0.29), (0.16, 0.29), (-0.09, 0.42), (0.09, 0.42)) for d_ in (-0.05, 0.05)])\n"
    "mset('Steel'); cyl('SlewRing', HP + Vector((0, -0.31, 0.36)), HP + Vector((0, 0.31, 0.36)), 0.045, segs=6)")
WAIST = r'''
# ------------------------------------------------------------------ v09: the body's bottom is pushed up so it clears the hips when it turns on the slew ring
OBJ['Body'].parent = OBJ['SlewRing']; OBJ['Body'].location = (0, 0, 0)
_bp = cv(PIV['Body'])
def _floor(x, y, z):
    r = math.hypot(x, y); inner = 0.40 + 0.07 * sm(seg(y, -0.10, 0.10)); return inner + (0.62 - inner) * sm(seg(r, 0.78, 0.90))
for _n in ('Cage', 'Plate_2_BodyFront', 'Plate_3_BodyBack', 'Plate_4_FlankRight', 'Plate_5_FlankLeft'):
    _o = cv(PIV[_n]) - _bp
    for v_ in OBJ[_n].data.vertices:
        p_ = v_.co + _o; f_ = _floor(*p_); m_ = 0.12
        if p_.z < f_ + m_: v_.co.z = f_ + m_ * math.exp((p_.z - f_ - m_) / 0.5) - _o.z
_o = cv(PIV['Rags']) - _bp; _ps = [v_.co + _o for v_ in OBJ['Rags'].data.vertices]; _y0, _y1 = min(p_.y for p_ in _ps), max(p_.y for p_ in _ps); _z0, _z1 = min(p_.z for p_ in _ps), max(p_.z for p_ in _ps)
for v_, p_ in zip(OBJ['Rags'].data.vertices, _ps): v_.co = Vector((p_.x, -1.62 + 0.12 * (p_.y - _y0) / (_y1 - _y0), 0.05 + 0.75 * (p_.z - _z0) / (_z1 - _z0))) - _o      # the rags: short, and hung from the front edge, outside the hip guards' sweep
for _n in ('Core', 'Emit_Core'): OBJ[_n].location.z += 0.07
'''
if DEEP: WAIST = "OBJ['Body'].parent = OBJ['SlewRing']; OBJ['Body'].location = (0, 0, 0)\n"
sub("A0 = {k: v[1] for k, v in N0.items()}", WAIST + "A0 = {k: v[1] for k, v in N0.items()}")
sub("exec(_clips.replace(\"json.dump(INFO, open(\", EVSRC + \"json.dump(INFO, open(\")", "exec(COMBOFIX(_clips).replace(\"json.dump(INFO, open(\", EVSRC + \"json.dump(INFO, open(\")")
src = src.replace("crane_rig6%s" % STYLE, "crane_rig9%s" % STYLE).replace("crane_piv6%s" % STYLE, "crane_piv9%s" % STYLE)
exec(compile(src, 'crane_rig3_as_v09', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'crane_rig3.py'), WARPSRC=WARP, EVSRC=EV + EV8, COMBOFIX=COMBOFIX))
