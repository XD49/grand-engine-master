"""SHEPHERD-14: the CRANE v06 = v05 (crane_rig5.py: v04's half-speed motion, armour modelled, env STYLE=A mecha or K knight) with the BODY's small systems added.
Director, 2 Jan: "make the inner structure have alot of details too ... all very detail showing how big this machine is. Through small details."
Added to the body objects only (legs, arm, staff, cage): pipe runs with clamps, cable bundles, ladders, a hand rail, junction boxes, an inspection hatch, hand wheels, bolt rings, warning plates.
Everything is sized to a person: a rung 0.30 m wide, a hand wheel 0.20 m, a bolt head 4 to 6 cm. Rivet lines and seams are in the steel texture (tex14.py), not in the mesh.
Same names, pivots, tree and clip frames. Run headless:  STYLE=A blender -b -P crane_rig6.py -- <fbx_out_dir> <work_dir>"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
r5 = open(os.path.join(HERE, 'crane_rig5.py'), encoding='utf-8').read(); r5 = r5[:r5.rindex("exec(compile(src, 'crane_rig3_as_v05'")]
exec(compile(r5, 'crane_rig5_head', 'exec'))                    # gives src with v04's motion and v05's armour, sub(), STYLE, TAG, WARP, EV
DET = r'''
# ================================================================== v06: the BODY's small systems, sized to a person
def bolt_(k, p, r=0.03): hull(k, [Vector(p) + Vector(q) * r for q in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1))])
def pipe(k, pts, r, segs=5, every=0.55, m='Steel'):
    pts = [Vector(p) for p in pts]
    for a, b in zip(pts, pts[1:]):
        mset(m); cyl(k, a, b, r, segs=segs); n = int((b - a).length / every); x = un(b - a); mset('Plate')
        for i in range(n): q = a + (b - a) * ((i + 0.5) / n); cyl(k, q - x * 0.022, q + x * 0.022, r * 1.6, segs=5)          # a clamp
    mset('Steel')
def run(k, a, b, out, r, n=1, gap=None, **kw):
    """n pipes or cables side by side on a face, from a to b; 'out' is the way the face looks; each end turns into the face"""
    a, b = Vector(a), Vector(b); x = un(b - a); side = x.cross(out).normalized(); gap = gap or r * 2.6; lift = r * 1.5
    for i in range(n): o = side * ((i - (n - 1) / 2) * gap) + out * lift; pipe(k, [a + o - out * (lift + 0.03), a + o + x * r, b + o - x * r, b + o - out * (lift + 0.03)], r, **kw)
def ladder0(k, a, b, out, side, w=0.30, step=0.30, off=0.07):
    a, b = Vector(a) + out * off, Vector(b) + out * off; x = un(b - a); L = (b - a).length
    for s_ in (-1, 1):
        bar(k, a + side * s_ * w / 2, b + side * s_ * w / 2, 0.03, 0.02)
        for e in (a + x * 0.05, b - x * 0.05): bar(k, e + side * s_ * w / 2, e + side * s_ * w / 2 - out * (off + 0.03), 0.025, 0.025)
    for i in range(int(L / step)): q = a + x * (step * (i + 0.5)); cyl(k, q - side * w / 2, q + side * w / 2, 0.013, segs=4)
def wheel(k, c, ax, r=0.10, stem=0.10):
    c = Vector(c); ax = un(ax); u_ = ax.cross(Vector((0, 0, 1)) if abs(ax[2]) < 0.9 else Vector((1, 0, 0))).normalized(); v_ = ax.cross(u_); top = c + ax * stem
    mset('Steel'); cyl(k, c - ax * 0.02, top, 0.02, segs=4); mset('Plate'); P_ = [top + (u_ * math.cos(i * math.pi / 3) + v_ * math.sin(i * math.pi / 3)) * r for i in range(6)]
    for i in range(6): bar(k, P_[i], P_[(i + 1) % 6], 0.024, 0.024)
    for i in range(3): bar(k, P_[i], P_[i + 3], 0.016, 0.016)
    mset('Steel')
def jbox(k, c, out, sz=(0.20, 0.28, 0.08), m='Plate'):
    c = Vector(c); out = un(out); M_, _ = frame(c, c + out); mset(m); cube(k, c + out * sz[2] / 2, (sz[2], sz[0], sz[1]), M_.to_3x3()); mset('Steel')
OY = Vector((0, 1, 0))
def ladder(k, a, b, out, side, w=0.30, step=0.30, off=0.07, m='Frost'):
    a, b = Vector(a) + out * off, Vector(b) + out * off; x = un(b - a); L = (b - a).length; mset(m)
    for s_ in (-1, 1):
        bar(k, a + side * s_ * w / 2, b + side * s_ * w / 2, 0.035, 0.025)
        for e in (a + x * 0.05, b - x * 0.05): bar(k, e + side * s_ * w / 2, e + side * s_ * w / 2 - out * (off + 0.03), 0.03, 0.03)
    for i in range(int(L / step)): q = a + x * (step * (i + 0.5)); cyl(k, q - side * w / 2, q + side * w / 2, 0.016, segs=4)
    mset('Steel')
def damper(k, a, b, out, r=0.06):
    """a small ram that lies along one part: a thick barrel, a thin bright rod, a lug at each end"""
    a, b = Vector(a), Vector(b); x = un(b - a); mid = a + (b - a) * 0.58; mset('Steel'); cyl(k, a, mid, r, segs=6); cyl(k, mid - x * 0.03, mid + x * 0.02, r * 1.25, segs=6); mset('Frost'); cyl(k, mid, b, r * 0.5, segs=5); mset('Plate')
    for e in (a + x * 0.04, b - x * 0.04): bar(k, e, e - out * (r + 0.10), 0.09, 0.09)
    mset('Steel')
for s, nm in SIDES:                                                                              # ---- LEGS
    y = s * V['sw']; hip = Y(HP, y); K = Y(X0['K'][nm], y); ank = Y(N0['Foot_' + nm][0], y); T, S_, Fo = 'Thigh_' + nm, 'Shin_' + nm, 'Foot_' + nm; oy = OY * s
    dv = un(K - hip); pn = -Vector((-dv[2], 0, dv[0]))                                           # pn = the back of the thigh (the big ram is there)
    f0, f1 = hip + dv * 0.64 + oy * 0.24, K - dv * 0.30 + oy * 0.24                               # the outer face of the fork rail
    ladder(T, f0 - pn * 0.07, f1 - pn * 0.06, oy, pn, w=0.26)                                     # a ladder down the outer face
    run(T, f0 + pn * 0.14, f1 + pn * 0.12, oy, 0.032, n=2, m='Frost')                             # two frosted pipes beside it
    if nm == 'R': pipe(T, [hip + dv * 0.40 + pn * 0.30, hip + dv * 0.34 + pn * 0.50, hip + dv * 0.62 + pn * 0.52, hip + dv * 0.70 + pn * 0.31], 0.03, every=9)      # the ram's hose, a loop that stands off the back
    jbox(T, hip + dv * 0.40 - pn * 0.25 + OY * 0.06, -pn, (0.18, 0.24, 0.07)); jbox(T, hip + dv * 0.42 - pn * 0.25 - OY * 0.11, -pn, (0.10, 0.14, 0.012), 'Yel')      # a junction box and a warning plate on the front
    for i in range(4): a_ = i * math.pi / 2 + 0.5; bolt_(T, K + oy * 0.245 + (dv * math.cos(a_) + pn * math.sin(a_)) * 0.17, 0.035)      # grease points on the knee
    dv2 = un(ank - K); m2 = Vector((-dv2[2], 0, dv2[0])); m2 = -m2 if m2.dot(hip - K) > 0 else m2   # the face of the shin that looks away from the thigh
    if nm == 'L':                                                                                # the shin folds into the thigh's slot with 1 cm to spare, so its sides stay bare: all goes on the face that looks away from the thigh, and ends well above the ankle
        damper(S_, K + dv2 * 0.34 + m2 * 0.25 + OY * 0.055, ank - dv2 * 0.50 + m2 * 0.22 + OY * 0.055, m2, 0.055)
        run(S_, K + dv2 * 0.34 + m2 * 0.17 - OY * 0.075, ank - dv2 * 0.50 + m2 * 0.145 - OY * 0.075, m2, 0.022, n=2, segs=4, every=0.40)
    else:
        for f_ in (0.36, 0.70):
            for sy in (-1, 1): bolt_(S_, K + (ank - K) * f_ + m2 * 0.245 + OY * sy * 0.10, 0.03)
    fx = ank[0] + 0.05; mset('Frost')                                                            # a grab rail on the toe cap, bolts along the sole
    for a_, z_ in ((0.56, 0.245), (0.72, 0.22), (0.87, 0.195)): cyl(Fo, Vector((fx + a_, y + s * 0.19, z_ - 0.03)), Vector((fx + a_, y + s * 0.19, z_ + 0.11)), 0.014, segs=4)
    cyl(Fo, Vector((fx + 0.54, y + s * 0.19, 0.355)), Vector((fx + 0.89, y + s * 0.19, 0.305)), 0.016, segs=4); mset('Steel')
    for a_ in (0.16, 0.36, 0.56, 0.76): bolt_(Fo, Vector((fx + a_, y + s * 0.335, 0.055)), 0.03)
    for i in range(3): a_ = i * 2.1 + 0.4; bolt_(Fo, ank + oy * 0.258 + Vector((math.cos(a_), 0, math.sin(a_))) * 0.085, 0.028)
# ---- THE ARM: a boom ladder on its outer face, pipework under it (it shows in the outline), a box and a hand wheel on the face that looks at the body
dvu = un(E3 - S3); LU = (E3 - S3).length; pu = Vector((-dvu[2], 0, dvu[0])); pu = pu if pu[2] > 0 else -pu
tu = lambda f: 0.25 + (0.17 - 0.25) * f                                                           # half the depth of the upper arm, shoulder to elbow
ladder('UpperArm', S3 + dvu * 0.84 - OY * 0.16, E3 - dvu * 0.46 - OY * 0.16, -OY, pu, w=0.28, off=0.045)
run('UpperArm', S3 + dvu * 0.82 - pu * tu(0.35), E3 - dvu * 0.40 - pu * tu(0.9), -pu, 0.035, n=2, m='Frost')
jbox('UpperArm', S3 + dvu * (LU * 0.50) + OY * 0.16 + pu * 0.04, OY, (0.18, 0.26, 0.08)); wheel('UpperArm', S3 + dvu * (LU * 0.50 + 0.30) + OY * 0.16, OY, 0.10, 0.09)
jbox('UpperArm', S3 + dvu * (LU * 0.50 - 0.28) + OY * 0.16, OY, (0.12, 0.16, 0.012), 'Yel')
dvf = un(H3 - E3); LF = (H3 - E3).length; pf = Vector((-dvf[2], 0, dvf[0])); pf = pf if pf[2] > 0 else -pf
run('Forearm', E3 + dvf * (LF * 0.30) - pf * 0.16, H3 - dvf * 0.32 - pf * 0.11, -pf, 0.026, n=2, segs=4, every=0.45, m='Frost')
for i in range(6): a_ = i * math.pi / 3; bolt_('Forearm', H3 + OY * 0.142 + Vector((math.cos(a_), 0, math.sin(a_))) * 0.15, 0.03)      # the bolt ring of the wrist
# ---- THE STAFF: the weight sweeps the whole shaft, so nothing may stand on it. Bolts on the anvil, a warning plate and bolts on the weight.
for sn in (-1, 1):
    for sd_ in (-1, 1): bolt_('Staff', along(1.05 + sd_ * 0.12) - OY * 0.325 + nrm * sn * 0.20, 0.04); bolt_('Weight', Wp + d * sd_ * 0.36 - OY * 0.155 + nrm * sn * 0.22, 0.032)
jbox('Weight', Wp - OY * 0.15, -OY, (0.30, 0.22, 0.012), 'Yel')
# ---- THE CAGE: what shows between the plates and the hood, and under the pelvis
jbox('Cage', B(1.72, 0.07, 0.43), OY, (0.30, 0.30, 0.035)); wheel('Cage', B(1.72, 0.07, 0.465), OY, 0.10, 0.07)          # an inspection hatch with its hand wheel, on the left of the yoke
for i in range(4): a_ = i * math.pi / 2 + math.pi / 4; bolt_('Cage', B(1.72 + 0.17 * math.cos(a_), 0.07 + 0.17 * math.sin(a_), 0.47), 0.026)
for yy in (-0.32, 0.0, 0.32): bar('Cage', B(1.78, -0.29, yy), B(1.78, -0.41, yy), 0.025, 0.025)                            # a hand rail across the front of the yoke
cyl('Cage', B(1.78, -0.41, -0.36), B(1.78, -0.41, 0.36), 0.016, segs=4)
_nb = un(B(0, 1) - B(0, 0))
for yy in (-0.24, 0.24): jbox('Cage', B(1.80, 0.44, yy), _nb, (0.20, 0.22, 0.08)); pipe('Cage', [B(1.70, 0.485, yy), B(1.38, 0.485, yy)], 0.02, segs=4)      # two junction boxes on the back, their conduits go down under the back plate
for yy in (-0.06, 0.0, 0.06): pipe('Cage', [B(1.64, 0.475, yy), B(1.99, 0.475, yy)], 0.024, segs=4, every=0.2)            # three lines up into the hood
_nf = un(B(0, -1) - B(0, 0))
pipe('Cage', [B(0.02, -0.33, 0.0), B(0.02, -0.50, 0.0), B(-0.18, -0.50, 0.0)], 0.035); wheel('Cage', B(0.02, -0.50, 0.13), _nf, 0.10, 0.08); pipe('Cage', [B(0.02, -0.50, 0.0), B(0.02, -0.50, 0.14)], 0.02, segs=4)      # a drain cock under the pelvis
mset('Steel')
'''
MARK = "# ------------------------------------------------------------------ objects, materials, UVs at 64 px a metre"
sub(MARK, DET + MARK)
sub("NAME = 'PH_ShepherdCrane_s0_v05_%s'" % TAG, "NAME = 'PH_ShepherdCrane_s0_v06_%s'" % TAG)
sub("mat('M_Crane_Frame', 'T_Crane_Steel')", "mat('M_Crane_Frame', 'T_Crane_Steel6')")
src = src.replace("crane_rig5%s" % STYLE, "crane_rig6%s" % STYLE).replace("crane_piv5%s" % STYLE, "crane_piv6%s" % STYLE)
exec(compile(src, 'crane_rig3_as_v06', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'crane_rig3.py'), WARPSRC=WARP, EVSRC=EV))
