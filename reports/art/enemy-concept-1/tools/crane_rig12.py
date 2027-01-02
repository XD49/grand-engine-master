"""SHEPHERD-25: the CRANE v12 = v11b's model and clip layout, ANIMATION ONLY. Director, 2 Jan: "let one stride of the robot cover more distance"; "the impact from a step should overlap with the follow through of the body";
"pushing the hammer against a rubber band"; "maybe the hammer need to slowly rotate faster ... Or maybe the inside of the hammer emitting light".
WALK: 1.6 m a step (was 0.9) at the same 3.5 s step. The body is already sinking as the foot lands; hips, spine, arm and staff, exhaust stack and censer answer one after another; no part waits for another to stop.
HAMMER: every blow runs staff -> spine -> hips -> stack in offset waves with a small rebound. CHARGE: one pull that gets slower and slower (rubber band), tremble and lean grow with height, quiver at the top.
Two ways to show the charge, both in the file: Weight_Spinner (spins faster and faster) and Weight_ChargeGlow (material M_Crane_ChargeGlow, brightness curve in the json). Same clip names and beat lengths as v11b.
Run headless:  EIGHT=1 STYLE=A PAINT=W blender -b -P crane_rig12.py -- <fbx_out_dir> <work_dir>"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
r6 = open(os.path.join(HERE, 'crane_rig6.py'), encoding='utf-8').read(); r6 = r6[:r6.rindex("exec(compile(src, 'crane_rig3_as_v06'")]
exec(compile(r6, 'crane_rig6_head', 'exec'))                    # src = v06's whole build; sub(), STYLE, TAG, WARP, EV
sub("HT, HL, HD, HN = 7.0, 1.8, 0.64, 168", "HT, HL, HD, HN = 7.0, float(os.environ.get('HL', 3.2)), 0.64, 168")
sub("hz_ = V['hz'] - _per(lambda x: 0.25 * env(x) + 0.035 * shud(x), q); sp_ = V['sp'] - 7.0 - _per(lambda x: 6.5 * env(x) + 0.8 * shud(x), q)",
    "w12 = lambda y: sm((y + 0.45) / 0.67) / (1 + (max(0.0, y - 0.22) / 1.1) ** 2); _p12 = lambda fn: sum(fn(q + i * HT / 2) for i in range(-1, 4))          # v12: the sink starts as the foot starts to fall (0.45 s before it lands), is deepest 0.22 s after, and the way back up never stops\n"
    "    hz_ = V['hz'] - _p12(lambda x: 0.30 * w12(x)); sp_ = V['sp'] - 7.0 - _p12(lambda x: 7.5 * w12(x - 0.09)); dz12 = -_p12(lambda x: 0.10 * w12(x - 0.18)); st12 = _p12(lambda x: kick(x, 0.26, 0.05, 1.1, 3.6)); sp_ += 2.4 * math.sin(math.pi * seg(q, JW[0], JW[1])) ** 2 - 1.2 * math.exp(-2.2 * max(0.0, q - JW[1])) * math.sin(2 * math.pi * 0.8 * max(0.0, q - JW[1]))       # hips, then spine 0.09 s later, then the arm and staff 0.18 s, then the stack")
sub("rel = -HA + 2 * HA * sm(seg(v, 0.16, 0.70))", "rel = -HA + 2 * HA * sm(seg(v, 0.16, 0.80))")          # v12: the longer reach is carried right up to the fall, the foot never hangs still
sub("X_ = -0.15 * math.sin(2 * math.pi * q / (HT / 2))", "X_ = -0.15 * math.sin(2 * math.pi * (q - 0.20) / (HT / 2))")          # slowest 0.2 s after the footfall (with the deepest sink), never stopped: 0.19 to 0.73 m/s
sub("JW = (0.60, 1.50)", "JW = (0.15, 1.25)"); sub("JA = 0.45;", "JA = 0.60;")          # the arm starts to heave the staff on while the body is still going down
sub("else: j = JA * (1 - ((q - JW[1]) % (HT / 2)) / (HT / 2 - (JW[1] - JW[0])))", "else: y12 = (q - JW[1]) % (HT / 2); j = JA * (1 - sm(y12 / (HT / 2 - (JW[1] - JW[0])))) + 0.16 * math.exp(-2.2 * y12) * math.sin(2 * math.pi * 0.8 * y12)          # v12: the heavy head runs on past the end of the heave and swings back")
sub("H_ = (S_[0] + HOFF[0] + j, S_[1] + HOFF[1])", "H_ = (S_[0] + HOFF[0] + j, S_[1] + HOFF[1] + dz12)")
sub("swing=_per(lambda x: kick(x, 0.30, 0.34, 0.9, 3.3), q))", "swing=_per(lambda x: kick(x, 0.30, 0.34, 0.9, 3.3), q), stack=st12)")
COMBODEF = r'''
# ================================================================== v11: the hammer strikes on the old clips. One 'combo time' g in frames, 24 a second.
def _ch(f, keys):
    if f <= keys[0][0]: return keys[0][1]
    for k0, k1 in zip(keys, keys[1:]):
        if f <= k1[0]:
            u = (f - k0[0]) / (k1[0] - k0[0]); e = k1[2] if len(k1) > 2 else 's'
            u = sm(u) if e == 's' else u ** 2 if e == 'A' else 1 - (1 - u) ** 2 if e == 'd' else u
            return k0[1] + (k1[1] - k0[1]) * u
    return keys[-1][1]
_OPT = ('slack', 'stack', 'spin', 'glow')
def _lerp(a, b, u):
    if isinstance(a, dict): return {k: _lerp(a.get(k, 0.0), b.get(k, 0.0), u) if (k in a or k in _OPT) and (k in b or k in _OPT) else a.get(k, b.get(k)) for k in set(a) | set(b)}
    if isinstance(a, (tuple, list)): return tuple(_lerp(x, y, u) for x, y in zip(a, b))
    if isinstance(a, (int, float)) and not isinstance(a, bool): return a + (b - a) * u
    return b
_TW = warp([(2.0, 3.5, 2.0)]); _TP = warp([(3.5, 4.45, 2.0), (4.45, 4.6, 3.5), (4.6, 4.72, 3.7), (4.72, 5.0, 1.5), (5.0, 5.8, 2.0)])        # the OLD WindUp and SwingPlant, frame for frame
_TT = _TW + _TP[1:]; GP = len(_TT) - 1; _IH = min(range(len(_TT)), key=lambda i: abs(_TT[i] - TI))                                   # GP = last frame of the plant part; _IH = the staff hits the ground
_PB = p_at(5.8); _GLh = _PB['gl']; _LT9 = V['Lt'] * 0.9; WTOP, WBOT = 0.80, _GLh - 1.70; WMID = WBOT - 1.90                             # the weight, metres from the grip: top stop, bottom stop, top of a normal drop
BEAT, HITN = 64, 50                                 # one normal drop: 64 frames, the weight lands on frame 50
C_HAUL, C_HOLD, C_FALL, C_HIT, C_END = 6, 78, 108, 128, 176      # the charged drop: hauled from 6, at the top from 78, let go at 108, lands at 128
SINK_N, SINK_C, WKNOCK = 0.14, 0.42, 19             # v11b: the staff is driven in 14 cm a drop, so the anvil is pressed into the snow (and lifted back with the haul), 42 cm by the charged drop; the weight lands 19 frames after the plant
REC = [36, 52, 106, 150]                            # pull-out: two tugs and wrenched free, lifted clear, swung back over the top onto the back (lands on 106), then the first step into the heavy walk
RESET = 44                                          # after the charged drop: the staff is hauled back up the 42 cm, into the drop loop. It stays planted
G_LOOP = GP; G_CH = G_LOOP + BEAT; G_RST = G_CH + C_END; G_REC = G_RST + RESET; G_END = G_REC + REC[-1]
def _whip(f_, amp, fall):                           # v11b: the cable. Slack as the weight falls (it outruns the cable), whips when the weight lands, dies out
    if f_ <= -fall: return 0.0
    if f_ <= 0: return amp * sm(1 + f_ / fall)
    tau = f_ / FPS; return amp * math.exp(-3.5 * tau) * math.cos(16.0 * tau)
def _wv(y): return 0.0 if y <= 0 else math.exp(-3.0 * y) * (1 - math.exp(-y / 0.05)) - 0.5 * math.exp(-1.5 * y) * math.sin(2 * math.pi * 0.45 * y) * (1 - math.exp(-y / 0.3))      # v12: a dip and a small rebound
def _fx(p, blows, lean=0.0, lift=0.0, w=None, trem=0.0, slack=0.0, spin=0.0, glow=0.0):
    """the planted machine's answer to hammer blows [(frames since the blow, strength, sink m)]. v12: the blow runs through the machine: staff at once, spine 0.05 s, hips 0.11 s, censer 0.12 s, stack 0.18 s"""
    p = dict(p); X, hz, sp, ph, Fz, sw, stk = p['X'], p['hz'], p['sp'], p['ph'], p['F'][1] + lift, 0.0, 0.0
    for f_, k_, s_ in blows:
        if f_ <= 0: continue
        tau = f_ / FPS; hz -= k_ * 0.26 * _wv(tau - 0.11); sp -= k_ * 9.0 * _wv(tau - 0.05); ph += k_ * kick(tau, 0.0, 3.4, 1.9, 13.0); Fz -= s_ * min(1.0, tau / 0.10); sw += kick(tau, 0.12, 0.5 * k_, 1.4, 5.0); stk += kick(tau, 0.18, 0.05 * k_, 1.6, 6.0)
    sp += 4.0 * lean; hz -= 0.05 * lean; X -= 0.07 * lean                      # it leans back against the load as the weight goes up
    ph += trem * 0.35; hz += trem * 0.006; sp += trem * 0.25
    p.update(X=X, hz=hz, sp=sp, ph=ph, F=(p['F'][0], Fz), S=(X + _LT9 * math.cos(R(sp)), hz + _LT9 * math.sin(R(sp))), H=(p['F'][0] + _GLh * math.cos(R(ph)), Fz + _GLh * math.sin(R(ph))), swing=sw, stack=stk, spin=spin, glow=glow)
    if w is not None: p['wf'] = _GLh - w
    p['slack'] = slack; return p
def _wl(f): return _ch(f, [(0, WBOT), (4, WBOT), (34, WMID, 's'), (38, WMID + 0.03), (HITN, WBOT, 'A'), (BEAT, WBOT)])
def _frac(f): return 1 - (1 - seg(f, C_HAUL, C_HOLD) ** 1.2) ** 2.8                       # v12, the rubber band: quick at first, slower and slower as the load grows; at the top exactly on C_HOLD
def _wc(f): return WBOT + (WTOP - WBOT) * _frac(f) if f <= C_FALL else _ch(f, [(C_FALL, WTOP), (C_HIT, WBOT, 'A'), (C_END, WBOT)])
_SPT = [0.0]
for _i in range(1, C_END + 1): _SPT.append(_SPT[-1] + (30.0 * _frac(_i) ** 2 if _i <= C_FALL else 30.0 if _i <= C_HIT else 30.0 * math.exp(-(_i - C_HIT) / 5.0)))      # the spinner: degrees; 30 a frame (2 turns a second) at the top, so the 30 frame hold turns 900 = ten quarter turns and loops
_SPX = math.ceil(_SPT[-1] / 360.0) * 360.0 - _SPT[-1]; _SPT = [v_ + _SPX * sm(seg(i_, C_HIT, C_HIT + 30)) for i_, v_ in enumerate(_SPT)]
def _spin(f): return 0.0 if f >= C_END else _SPT[max(0, int(round(f)))]
def _glow(f): return _frac(f) ** 2 if f <= C_HOLD else 1.0 + 0.12 * math.sin(2 * math.pi * (f - C_HOLD) * 5 / (C_FALL - C_HOLD)) if f <= C_FALL else 1.0 + 0.8 * seg(f, C_FALL, C_HIT) ** 2 if f <= C_HIT else 1.8 * math.exp(-(f - C_HIT) / 4.0) if f < C_END else 0.0
def _loop(f):                                      # one normal drop. Blows of the beats before are counted too, so frame 0 = frame 64 exactly
    w = _wl(f); return _fx(_PB, [(f - HITN + BEAT * n, 0.9, 0.0) for n in range(4)], slack=(_whip(f - HITN, 0.20, 12) + _whip(f - HITN + BEAT, 0.20, 12)) * (1 - sm(seg(f, 0, 8))), lean=0.55 * (WBOT - w) / (WBOT - WMID), lift=SINK_N * sm(seg(f, 4, 34)) - (SINK_N * min(1.0, (f - HITN) / 2.4) if f > HITN else 0.0), w=w)
def _charge(f):
    w = _wc(f); fr = (WBOT - w) / (WBOT - WTOP); up = f <= C_FALL
    tr = 1.8 * fr ** 2.5 * math.sin(2 * math.pi * (f - C_HOLD) * 5 / (C_FALL - C_HOLD)) if up else 0.0                                 # the tremble grows with the load; at the top it quivers (five shakes, so the hold loops)
    return _fx(_PB, [(f + BEAT - HITN + BEAT * n, 0.9, 0.0) for n in range(3)] + [(f - C_HIT, 1.9, SINK_C)], slack=_whip(f - C_HIT, 0.38, C_HIT - C_FALL) + _whip(f - HITN + BEAT, 0.20, 12) * (1 - sm(seg(f, 0, 8))) + (0.035 * fr ** 2 * math.sin(2 * math.pi * f / 3.0) if up else 0.0),
               lean=fr * (1.0 + 0.9 * fr ** 2), w=w, trem=tr, spin=_spin(f), glow=_glow(f))
_PE = _charge(C_END); _PL = _loop(0.0); _PT = dict(p_at(TI)); _PT['wf'] = _GLh - WBOT; _PT['swing'] = 0.0
def _reset(f): return _lerp(_PE, _PL, _ch(f, [(0, 0.0), (8, 0.12), (12, 0.05), (20, 0.05), (RESET, 1.0, 's')]))       # one tug that does not move it, then the arm hauls it up
def _recover(f):
    if f <= REC[0]:                                # two tugs that do not free it, then it comes
        u = _ch(f, [(0, 0.0), (8, 0.10), (12, 0.04), (20, 0.16), (24, 0.10), (REC[0], 1.0, 's')]); return _lerp(_PL, _PT, u)
    u_ = seg(f, REC[0], REC[2]); t = TI - 1.22 * (u_ ** 3 * (u_ * (6 * u_ - 15) + 10)) if f <= REC[2] else 3.5 - 1.05 * sm(seg(f, REC[2], REC[3]))       # v11b: ONE move from the ground to the back, slow to start and slow to stop
    p = dict(p_at(t)); ph = p['ph']; u = seg(ph, -165.0, -80.0) if t > 3.5 else 1.0          # the weight slides back to the grip end when the staff's foot passes over the top
    p['wf'] = p['gl'] - (WBOT + (WTOP - WBOT) * u ** 2)
    if f > REC[2] - 4:                             # the staff lands on the back (v12: the body starts down before it lands, spine after hips): the body takes it; then one step into the walk's first frame
        tau = (f - REC[2]) / FPS; _b = lambda y: sm(y / 0.24) / (1 + (max(0.0, y - 0.24) / 0.5) ** 2) if y > 0 else 0.0; d_ = 0.11 * _b(tau + 0.14); d2_ = 3.0 * _b(tau + 0.06); _s0 = p['sp']; p['hz'] -= d_; p['sp'] -= d2_
        p['S'] = (p['S'][0] + _LT9 * (math.cos(R(p['sp'])) - math.cos(R(_s0))), p['S'][1] - d_ + _LT9 * (math.sin(R(p['sp'])) - math.sin(R(_s0)))); p['swing'] = kick(tau, 0.0, 0.30, 1.4, 5.0); p['stack'] = kick(tau, 0.16, 0.05, 1.6, 6.0)
        v = sm(seg(f, REC[3] - 26, REC[3])); q = _lerp(p, _PW, v)
        if 0 < v < 1:
            s_ = max(p['feet'], key=lambda k: abs(p['feet'][k][0] - p.get('Xf', 0.0) - _PW['feet'][k][0] + _PW.get('Xf', 0.0))); fx_, fl_ = q['feet'][s_]; q['feet'] = dict(q['feet']); q['feet'][s_] = (fx_, fl_ + 0.26 * math.sin(math.pi * seg(f, REC[3] - 26, REC[3]) ** 0.7))
        p = q
    return p
_PW = p_heavy(0.0)
def p_ham(g):
    if g <= GP:
        t = _TT[int(round(g))]; p = dict(p_at(t))
        if g < 20: p = _lerp(_PW, p, sm(g / 20.0))                                           # from the heavy walk into the old wind-up
        if g > _IH:                                                                          # new: the plant shakes the weight loose; it runs down the staff and lands: the second knock of the plant
            p = _fx(p, [(g - _IH - WKNOCK, 0.6, 0.0), (g - _IH, 0.35, 0.0)], slack=_whip(g - _IH - WKNOCK, 0.30, WKNOCK - 1), w=_ch(g, [(_IH, WTOP), (_IH + 1, WTOP), (_IH + WKNOCK, WBOT, 'A'), (GP, WBOT)])) if t >= TI else p
            if g > GP - 12: p = _lerp(p, _loop(0.0), sm(seg(g, GP - 12, GP)))
        return p
    if g <= G_CH: return _loop(g - G_LOOP)
    if g <= G_RST: return _charge(g - G_CH)
    if g <= G_REC: return _reset(g - G_RST)
    return _recover(g - G_REC)
GLOW = [(-10000, 1.0), (0, 1.0), (_IH - 12, 1.6), (_IH, 3.4), (_IH + 14, 1.3), (GP, 1.2), (GP + 34, 1.7), (GP + HITN, 2.6), (GP + HITN + 8, 1.2), (G_CH, 1.2), (G_CH + C_HOLD, 3.2), (G_CH + C_FALL, 5.0), (G_CH + C_HIT, 7.0), (G_CH + C_HIT + 12, 0.7), (G_RST, 0.7), (G_REC, 1.2), (G_END, 1.0)]       # core brightness for the game and the renders
# v12, the director: "let the hammer follow through a lot to show the weight of the hammer ... emphasis on the weight of its body and the hammer".
# Wherever the staff swings free, the heavy head (the hand end, with the weight) and the staff's turn follow the old move on a soft spring: late to start, running on past the stop. The body leans against it and is pulled after it.
def _follow(g0, g1, fn, wfn, hz_f=0.95, zeta=0.22, zph=0.34):
    base = [dict(fn(g)) for g in range(g0, g1 + 1)]; rel = lambda p: (p['H'][0] - p.get('Xf', 0.0), p['H'][1]); hx, hy = rel(base[0]); ph = base[0]['ph']; vx = vy = vp = 0.0; om = 2 * math.pi * hz_f; out = {}; N = 8; dt = 1.0 / FPS / N; st = dict(D=0.0, foot=9.0, dph=0.0)
    for i, p in enumerate(base):
        tx, ty = rel(p); tp = p['ph']
        for _ in range(N if i else 0):
            vx += (om * om * (tx - hx) - 2 * zeta * om * vx) * dt; vy += (om * om * (ty - hy) - 2 * zeta * om * vy) * dt; vp += (om * om * (tp - ph) - 2 * zph * om * vp) * dt; hx += vx * dt; hy += vy * dt; ph += vp * dt
        w = wfn(g0 + i); dx, dy, dp = w * (hx - tx), w * (hy - ty), w * (ph - tp)
        if w <= 0: out[g0 + i] = p; continue
        xf = p.get('Xf', 0.0); H = (p['H'][0] + dx, p['H'][1] + dy); ph_ = p['ph'] + dp; gl = p['gl']
        if abs(p['H'][1] - gl * math.sin(R(p['ph']))) < 0.03 and 0 < p['ph'] < 80: ph_ = math.degrees(math.asin(max(-1.0, min(1.0, H[1] / gl))))        # the foot is dragging on the snow: it stays on the snow
        sp0 = p['sp']; sp = sp0 + 20.0 * dx; X = p['X'] + 0.30 * dx; hz = p['hz'] - 0.12 * math.hypot(dx, dy)                                   # hammer ahead: the body leans back against it and is dragged after it; hammer behind: it leans in and pulls
        S = (p['S'][0] + 0.30 * dx + _LT9 * (math.cos(R(sp)) - math.cos(R(sp0))), p['S'][1] - 0.12 * math.hypot(dx, dy) + _LT9 * (math.sin(R(sp)) - math.sin(R(sp0))))
        r = math.hypot(H[0] - S[0], H[1] - S[1]); lim = V['L1'] + V['L2'] - 0.08
        if r > lim: H = (S[0] + (H[0] - S[0]) * lim / r, S[1] + (H[1] - S[1]) * lim / r)
        if r < 0.86: H = (S[0] + (H[0] - S[0]) * 0.86 / r, S[1] + (H[1] - S[1]) * 0.86 / r)
        q = dict(p); q.update(H=H, ph=ph_, sp=sp, X=X, hz=hz, S=S); out[g0 + i] = q; st['D'] = max(st['D'], math.hypot(dx, dy)); st['dph'] = max(st['dph'], abs(dp)); st['foot'] = min(st['foot'], H[1] - gl * math.sin(R(ph_)))
    return out, st
_GTW = min(i for i in range(len(_TT)) if _TT[i] >= 3.5)                                     # the staff comes off the back
_FT1, _ST1 = _follow(0, _IH, p_ham, lambda g: sm(seg(g, _GTW - 4, _GTW + 8)) * (1 - sm(seg(g, _IH - 6, _IH - 1))))
_FT2, _ST2 = _follow(G_REC + REC[0], G_END, p_ham, lambda g: sm(seg(g - G_REC, REC[0], REC[0] + 8)) * (1 - sm(seg(g - G_REC, REC[3] - 12, REC[3] - 1))))
print('FOLLOW plant', _ST1, 'pull-out', _ST2)
_p_ham0 = p_ham
def p_ham(g):
    gi = int(round(g)); return dict(_FT1[gi]) if gi in _FT1 and gi <= _IH and g <= _IH else dict(_FT2[gi]) if gi in _FT2 else _p_ham0(g)
COMBO = [('State1_PlantAttack', 0, GP), ('State2_DropLoop', G_LOOP, G_CH), ('State2_ChargeHaul', G_CH, G_CH + C_HOLD), ('State2_ChargeHold', G_CH + C_HOLD, G_CH + C_FALL), ('State2_ChargeDrop', G_CH + C_FALL, G_RST), ('State2_ChargeToLoop', G_RST, G_REC), ('PullOut', G_REC, G_END)]
COMBO_CLIPS = [(n_, [a_ + (1e-6 if a_ else 0) + i if i == 0 else a_ + i for i in range(b_ - a_ + 1)], p_ham) for n_, a_, b_ in COMBO]
_rc = []; _fz = []
for _n, _ts, _fn in COMBO_CLIPS:
    for _t in _ts: _p = _fn(_t); _rc.append((round(math.hypot(_p['H'][0] - _p['S'][0], _p['H'][1] - _p['S'][1]), 3), _n, round(_t))); _fz.append((round(_p['H'][1] - _p['gl'] * math.sin(R(_p['ph'])), 3), _n, round(_t)))
_FOOT = round(_PB['F'][0] - _PB.get('Xf', 0.0), 2); _TOE = round(max(v[0] for v in _PB['feet'].values()) - _PB.get('Xf', 0.0) + 0.97, 2)
_lg = [(round(math.hypot(_q['feet'][s_][0] - 0.05 - _q['X'], _q['hz'] - 0.22 - _q['feet'][s_][1]), 3), i_) for i_ in range(HN) for _q in (p_heavy(HT * i_ / HN),) for s_ in (1, -1)]
print('WALK12 step m', HL / 2, 'speed m/s', round(HL / HT, 3), 'leg length used: max', max(_lg), 'min', min(_lg), 'of', V['th'] + V['sh'])
print('HAMMER arm reach m:', min(_rc), max(_rc), '(allowed 0.80 to %.2f)' % (V['L1'] + V['L2'] - 0.05), ' under 0.80:', len([1 for r_ in _rc if r_[0] < 0.80]), ' over:', len([1 for r_ in _rc if r_[0] > V['L1'] + V['L2'] - 0.05]))
print('HAMMER staff foot z: lowest', min(_fz), ' planted', round(_PB['F'][1], 2), ' staff foot forward of root', _FOOT, ' front toe', _TOE, ' GP', GP, ' plant hit', _IH, ' loop closes', max(abs(_loop(0.0)[k] - _loop(float(BEAT))[k]) for k in ('X', 'hz', 'sp', 'ph', 'wf')))
'''
CABDEF = r'''
# v11b: the hoist cable, three thin bars that stretch (location, rotation AND SCALE are keyed), and the snow contact point of the planted staff
CABM = bpy.data.materials.new('M_Crane_Cable'); CABM.use_nodes = True; _b = CABM.node_tree.nodes['Principled BSDF']; _b.inputs['Base Color'].default_value = (0.03, 0.03, 0.035, 1); _b.inputs['Roughness'].default_value = 0.6
CAB = {}
for _cn in ('Cable_Hoist_Run', 'Cable_Hoist_Drop_A', 'Cable_Hoist_Drop_B'):
    _bm = bmesh.new(); bmesh.ops.create_cube(_bm, size=1.0)
    for _v in _bm.verts: _v.co = Vector((_v.co.x * 0.04, _v.co.y - 0.5, _v.co.z * 0.04))            # 1 m long, from its pivot toward -Y (forward); 4 cm thick
    bmesh.ops.triangulate(_bm, faces=_bm.faces); _me = bpy.data.meshes.new(_cn); _bm.to_mesh(_me); _bm.free(); _me.materials.append(CABM)
    _o = bpy.data.objects.new(_cn, _me); coll.objects.link(_o); _o.parent = OBJ['Crane']; _o.rotation_mode = 'XYZ'; CAB[_cn] = _o; TRIS[_cn] = 12
def _boxes(nm, mat, bs):
    _bm = bmesh.new()
    for (cx, cy, cz), (sx, sy, sz) in bs:
        _g = bmesh.ops.create_cube(_bm, size=1.0)['verts']
        for _v in _g: _v.co = Vector((cx + _v.co.x * sx, cy + _v.co.y * sy, cz + _v.co.z * sz))
    bmesh.ops.triangulate(_bm, faces=_bm.faces); _me = bpy.data.meshes.new(nm); _bm.to_mesh(_me); TRIS[nm] = len(_bm.faces); _bm.free(); _me.materials.append(mat)
    _o = bpy.data.objects.new(nm, _me); coll.objects.link(_o); _o.parent = OBJ['Weight']; _o.rotation_mode = 'YXZ'; _o.rotation_euler = (_a0, 0, 0); return _o
_wd = cv(X0['foot'] + X0['d']) - cv(X0['foot']); _a0 = math.atan2(_wd.z, _wd.y); _hh = V['head'] / 2          # v12: two ways to show the charge. Local Y of both = the staff's own line
SPN = _boxes('Weight_Spinner', CABM, [((0, y_, 0), (0.90, 0.10, 0.90)) for y_ in (-0.30, 0.30)] + [((0.50 * a_, 0, 0.50 * b_), (0.12 + 0.08 * abs(b_), 0.60, 0.12 + 0.08 * abs(a_))) for a_, b_ in ((1, 0), (-1, 0), (0, 1), (0, -1))])
GLM = bpy.data.materials.new('M_Crane_ChargeGlow'); GLM.use_nodes = True; _b = GLM.node_tree.nodes['Principled BSDF']; _b.inputs['Base Color'].default_value = (0.02, 0.02, 0.02, 1); _b.inputs['Emission Color'].default_value = (1.0, 0.16, 0.04, 1); _ge = _b.inputs['Emission Strength']; _ge.default_value = 0.0
GLW = _boxes('Weight_ChargeGlow', GLM, [((a_ * (_hh + 0.006) + b_ * c_, 0, b_ * (_hh + 0.006) + a_ * c_), (0.02 + 0.05 * abs(b_), 0.52, 0.02 + 0.05 * abs(a_))) for a_, b_ in ((1, 0), (-1, 0), (0, 1), (0, -1)) for c_ in (-0.19, 0.19)])
FXG = bpy.data.objects.new('FX_Staff_Ground', None); FXG.empty_display_size = 0.3; coll.objects.link(FXG); FXG.parent = OBJ['Staff']; FXG.location = cv(X0['foot'] + X0['d'] * 0.80) - cv(PIV['Staff'])       # where the planted staff meets the snow
'''
CABKEY = r'''        SPN.rotation_euler = (_a0, math.radians(p.get('spin', 0.0)), 0); SPN.keyframe_insert('rotation_euler', frame=frame); _ge.default_value = 4.0 * p.get('glow', 0.0); _ge.keyframe_insert('default_value', frame=frame)
        _sk = OBJ['Stack_WalkDrive']; _sk.rotation_euler = (p.get('stack', 0.0), 0, 0); _sk.keyframe_insert('rotation_euler', frame=frame)
        _G, _ph = n['Staff']; _d = Vector((math.cos(_ph), 0, math.sin(_ph))); _hd = _G + _d * (V['Ls'] - p['gl'] - 0.12); _we = n['Weight'][0] + _d * 0.45
        _wn = Vector((n['UpperArm'][0].x, _G.y, n['UpperArm'][0].z)); _md = (_hd + _we) / 2 + Vector((-_d.z, 0, _d.x)) * p.get('slack', 0.0)
        for _cn, _a, _b2 in (('Cable_Hoist_Run', _wn, _hd), ('Cable_Hoist_Drop_A', _hd, _md), ('Cable_Hoist_Drop_B', _md, _we)):
            _o = CAB[_cn]; _v = _b2 - _a; _o.location = cv(_a); _o.rotation_euler = (-math.atan2(_v.z, _v.x), 0, 0); _o.scale = (1, max(0.02, _v.length), 1)
            _o.keyframe_insert('location', frame=frame); _o.keyframe_insert('rotation_euler', frame=frame); _o.keyframe_insert('scale', frame=frame)
'''
def COMBOFIX(c):
    def rep(a, b):
        nonlocal c
        assert c.count(a) == 1, a; c = c.replace(a, b)
    rep("CLIPS = [('Stand'", COMBODEF + "CLIPS = [('Stand'")
    rep("p_heavy)]", "p_heavy)] + COMBO_CLIPS")
    rep("prev = dict(A0); frame = 0;", CABDEF + "prev = dict(A0); frame = 0;")
    rep("        CHECK.append((frame,", CABKEY + "        CHECK.append((frame,")
    rep("scene.frame_start = 0; scene.frame_end = frame - 1", "scene.frame_start = 0; scene.frame_end = frame - 1\nOBJ.update(CAB); OBJ['FX_Staff_Ground'] = FXG; OBJ['Weight_Spinner'] = SPN; OBJ['Weight_ChargeGlow'] = GLW")
    return c
EV11 = ("_o = {n_: R0[n_] - a_ for n_, a_, b_ in COMBO}; _o['WalkHeavy'] = R0['WalkHeavy'] + len(TIMES['WalkHeavy']) - 1\n"
        "def _f(g, n_): return _o[n_] + g\n"
        "def _land(): return dict(forward_of_root_m=_FOOT, right_of_root_m=1.56, forward_of_front_toe_m=round(_FOOT - _TOE, 2))\n"
        "INFO['combo'] = dict(fps=FPS, note='hammer strikes on the old clips. The staff is planted 1.56 m to the right of the root and stays there through every drop; all three hits are centred on the staff foot. Frames are FBX frames.', "
        "reused=dict(State1_PlantAttack='old WindUp + SwingPlant, frame for frame (first 20 frames blended in from WalkHeavy; the weight now runs down the staff at the plant instead of half a second later)', State2_DropLoop='old HammerLoop: same haul, fall and body answer; the weight now goes only 1.9 m up, so a beat is 2.67 s, not 4.12 s', State2_Charge='old HammerLoop again; the weight goes all the way up (3.5 m), is held, and the body answer is 2.7 times bigger', PullOut='old SwingPlant and WindUp played backwards', State2_ChargeToLoop='new, 1.8 s: the arm hauls the staff back up the 42 cm the charged drop drove it in'), "
        "swings=[dict(name='plant', windup=[_f(0, 'State1_PlantAttack'), _f(_IH - 3, 'State1_PlantAttack')], strike=[_f(_IH - 3, 'State1_PlantAttack'), _f(_IH, 'State1_PlantAttack')], hit_frame=_f(_IH, 'State1_PlantAttack'), weight_hits=_f(_IH + WKNOCK, 'State1_PlantAttack'), settle_to=_f(GP, 'State1_PlantAttack'), lands=_land()), "
        "dict(name='drop, loops', loop=[_f(G_LOOP, 'State2_DropLoop'), _f(G_CH, 'State2_DropLoop')], beat_s=round(BEAT / FPS, 2), haul=[_f(G_LOOP + 4, 'State2_DropLoop'), _f(G_LOOP + 34, 'State2_DropLoop')], let_go=_f(G_LOOP + 38, 'State2_DropLoop'), hit_frame=_f(G_LOOP + HITN, 'State2_DropLoop'), weight_travel_m=round(WBOT - WMID, 2), staff_driven_in_m=SINK_N, lands=_land()), "
        "dict(name='charged drop', haul=[_f(G_CH + C_HAUL, 'State2_ChargeHaul'), _f(G_CH + C_HOLD, 'State2_ChargeHaul')], hold=[_f(G_CH + C_HOLD, 'State2_ChargeHold'), _f(G_CH + C_FALL, 'State2_ChargeHold')], charge_s=round(C_FALL / FPS, 2), hold_s=round((C_FALL - C_HOLD) / FPS, 2), hold_loops=True, let_go=_f(G_CH + C_FALL, 'State2_ChargeDrop'), fall_s=round((C_HIT - C_FALL) / FPS, 2), hit_frame=_f(G_CH + C_HIT, 'State2_ChargeDrop'), stuck_to=_f(G_RST, 'State2_ChargeDrop'), back_to_loop=[_f(G_RST, 'State2_ChargeToLoop'), _f(G_REC, 'State2_ChargeToLoop')], ring_radius_m=5.7, weight_travel_m=round(WBOT - WTOP, 2), staff_driven_in_m=SINK_C, lands=_land())], "
        "states=dict(state_1_walking_form=dict(what='staff carried on the back; it walks', clips=['WalkHeavy'], attack='State1_PlantAttack: brings the staff off the back and drives it into the ground. Once. It ends in state 2 and stays there for the whole fight'), state_2_waking_form=dict(what='staff planted; it does not walk', attack_loop=['State2_DropLoop (any number of times)', 'State2_ChargeHaul', 'State2_ChargeHold (loops)', 'State2_ChargeDrop', 'State2_ChargeToLoop', 'back to State2_DropLoop'], note='State2_DropLoop, the end of State1_PlantAttack and the end of State2_ChargeToLoop are the same pose'), pull_out='PullOut: from the State2_DropLoop pose (so it can follow any drop) to the first frame of WalkHeavy. Then WalkHeavy, then State1_PlantAttack again: the chain closes with no jump'), "
        "recover=[_f(G_REC, 'PullOut'), _f(G_END, 'PullOut')], recover_free_at=_f(G_REC + REC[0], 'PullOut'), "
        "cable=dict(objects=['Cable_Hoist_Run', 'Cable_Hoist_Drop_A', 'Cable_Hoist_Drop_B'], note='children of Crane; each is a 1 m bar whose SCALE Y is keyed, so import scale curves. Run = shoulder winch to the staff top; Drop_A + Drop_B = staff top to the weight, bent at the middle when slack. Material M_Crane_Cable (plain dark, no texture)'), snow_contact='FX_Staff_Ground (empty, child of Staff): where the planted staff meets the snow; put the ground effects of all three hits here', "
        "staff_foot=_land(), front_toe_forward_of_root_m=_TOE, core_glow_combo_time=GLOW, combo_frame_of=_o)\n")
EV12 = ("INFO['v12'] = dict(walk=dict(step_m=HL / 2, step_s=HT / 2, speed_m_s=round(HL / HT, 3), v11b_step_m=0.9, v11b_speed_m_s=round(1.8 / 7.0, 3), body='the sink starts 0.45 s before the footfall, deepest 0.22 s after; spine 0.09 s, arm and staff 0.18 s, stack 0.26 s behind the hips'), "
        "charge_show=dict(a_spin=dict(object='Weight_Spinner', note='child of Weight; spins round the staff, 0 to 2 turns a second over the haul, 2 turns a second in the hold (loops), runs out after the hit. Delete it if variant b is picked'), "
        "b_glow=dict(object='Weight_ChargeGlow', material='M_Crane_ChargeGlow', note='child of Weight; eight slots. Drive the emission from the curve: [fbx frame, 0 to 1.8]. Colour as the core. Delete it if variant a is picked', curve=[[_f(G_CH + i_, 'State2_ChargeHaul'), round(_glow(i_), 3)] for i_ in range(0, C_END + 1, 2)])), "
        "stack='Stack_WalkDrive now has rotation keys (it rocks after each footfall and blow)', blow_order_s=dict(staff=0.0, spine=0.05, hips=0.11, censer=0.12, stack=0.18), hammer_follow=dict(note='where the staff swings free (plant wind-up to the hit, pull-out, the walk heave) the heavy end follows on a soft spring: late to start, runs on past the stop; the body leans against it', spring_hz=0.95, damping=0.22, most_m=dict(plant=round(_ST1['D'], 2), pull_out=round(_ST2['D'], 2)), most_deg=dict(plant=round(_ST1['dph'], 1), pull_out=round(_ST2['dph'], 1))))\n")
sub("NAME = 'PH_ShepherdCrane_s0_v06_%s'" % TAG, "NAME = 'PH_ShepherdCrane_s0_v12_%s'" % TAG)
sub("exec(_clips.replace(\"json.dump(INFO, open(\", EVSRC + \"json.dump(INFO, open(\")", "exec(COMBOFIX(_clips).replace(\"json.dump(INFO, open(\", EVSRC + \"json.dump(INFO, open(\")")
src = src.replace("crane_rig6%s" % STYLE, "crane_rig12%s" % STYLE).replace("crane_piv6%s" % STYLE, "crane_piv12%s" % STYLE)
exec(compile(src, 'crane_rig3_as_v12', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'crane_rig3.py'), WARPSRC=WARP, EVSRC=EV + EV11 + EV12, COMBOFIX=COMBOFIX))
