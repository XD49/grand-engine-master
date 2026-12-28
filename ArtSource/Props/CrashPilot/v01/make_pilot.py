# ART-PILOT-1: the dead pilot at the mast (two looks, with the suit and after it is taken), his torn-out seat, and the flight suit and boots for the player's body.
#   blender -b --factory-startup -P make_pilot.py -- <work folder>      then paint_pilot.py, then finish_pilot.py
# Same shells, UVs and bake as the crash crewmen (../../CrashField/v02_stage1/make_crashfield_s1.py). Metres, +Z up, front -Y, origin = ground.
import os, sys; HP = os.path.dirname(os.path.abspath(__file__)); SRC = HP+"/../../CrashField/v02_stage1/make_crashfield_s1.py"; SRC_L = open(SRC, encoding="utf8").read().split("\n"); ix = lambda k: next(i for i, q in enumerate(SRC_L) if q.startswith(k))
exec("\n".join(SRC_L[:ix("def crew_slumped")]).replace('"door", "doorin", "rail", "lid"]', '"door", "doorin", "rail", "lid", "suit", "helmet", "goggle", "mask", "strap", "under", "sock"]'))
def keep(s, *a, **k):
    """mesh() sets the lowest point to z = 0: put the shape back where it was drawn, so suit and body, man and seat stay together"""
    z = min(v.co.z for q in s.shells for v in q.verts); o = s.mesh(*a, **k); o.data.transform(M.Translation((0, 0, z))); return o
def phead(s, c, up, face, hose=None):
    """flying helmet, goggles, breathing mask and its hose: no face"""
    c, w, f = V(c), V(up).normalized(), V(face).normalized(); u = w.cross(f).normalized(); f = u.cross(w); P = lambda a, b, h: c+u*a+f*b+w*h
    prof = [(-.150, .060, .066, .012), (-.095, .084, .094, .010), (-.02, .096, .112, 0), (.055, .098, .118, -.004), (.115, .070, .086, -.010), (.142, .028, .034, -.012)]
    s.rings([[P(a*cos(2*pi*(j+.5)/8)*1.06, o+d*sin(2*pi*(j+.5)/8)*1.06, z) for j in range(8)] for z, a, d, o in prof], "helmet", seam=6)
    for k in (-1, 1):                                               # ear cups, then one round lens each side
        s.tube([P(k*.080, -.005, -.030), P(k*.118, -.005, -.030)], [(.046, .040), (.038, .033)], "dark", w)
        s.tube([P(k*.043, .085, .022), P(k*.045, .137, .020), P(k*.045, .140, .020)], [(.046, .040), (.043, .037), (.032, .027)], "goggle", w, parts=["dark", "dark"], capend="goggle")
    s.rings([[P(a*cos(2*pi*(j+.5)/8)*1.06, -.002+d*sin(2*pi*(j+.5)/8)*1.06, z) for j in range(8)] for z, a, d in ((.004, .101, .121), (.040, .102, .123))], "dark", seam=6)              # goggle strap all the way round
    s.tube([P(0, .070, -.062), P(0, .135, -.072), P(0, .165, -.092)], [(.064, .058), (.050, .046), (.028, .026)], "mask", w)
    if hose: s.tube([P(0, .150, -.095)]+[V(h) for h in hose], [.020]*(len(hose)+1), "mask", u, n=5)
def belt(s, pts, w=.045, side=(1, 0, 0), t=.014): s.strap(pts, w, t, side, "strap")
def limb(s, pts, r, up, part, cuff=None, n=6, cap="dark"):
    s.tube(pts, r, part, up, n=n, capend=cap)
    if cuff: a, b, q = V(pts[-2]), V(pts[-1]), cuff; d = (b-a).normalized(); s.tube([b-d*.075, b-d*.045, b+d*.03], [q*.82, q, q*.86], "fleece", up, n=n)
def body_sit(suit):
    """A: he sits against the mast, knees up, arms folded over the belly, head sunk"""
    s = B(); p = "suit" if suit else "under"; k = 1 if suit else .80
    def tr(y, z, a, b, x=0, lean=0, roll=0): u = V((cos(roll), 0, sin(roll))); v = u.cross(V((0, sin(lean), cos(lean)))); return ell((x, y, z), u, v, a*k, b*k)
    s.rings([tr(.03, .01, .205, .185), tr(.05, .13, .215, .190, 0, .1), tr(.09, .25, .200, .165, 0, .2), tr(.115, .30, .196, .160, 0, .2), tr(.13, .44, .222, .165, .008, .05), tr(.12, .56, .232, .150, .015, -.15, -.05), tr(.09, .64, .150, .115, .02, -.35, -.07)], p, seam=3)
    if suit:
        c = lambda y, z, a, b: tr(y, z, a, b, .024, -.45, -.07); s.rings([c(.095, .600, .165, .140), c(.060, .665, .215, .200), c(.040, .755, .190, .190), c(.040, .730, .120, .125)], "fleece")
        s.rings([tr(.100, .275, .214, .178, 0, .2), tr(.112, .325, .214, .178, 0, .2)], "strap")                                                             # belt
        for q in (-1, 1): belt(s, [(q*.135, .085, .640), (q*.140, -.045, .560), (q*.125, -.050, .44), (q*.095, -.068, .325)], .042)
        belt(s, [(-.14, -.052, .47), (.0, -.062, .47), (.14, -.052, .47)], .040, (0, 0, 1)); s.box((0, -.068, .47), (.075, .026, .070), "bare")
    else: s.tube([(.022, .085, .60), (.034, .020, .68)], [(.062, .062), (.056, .056)], "under", (0, 1, 0))
    phead(s, (.040, -.038, .735), (.12, -.34, .93), (.06, -.92, -.36), [(.05, -.215, .565), (.085, -.150, .47), (.10, -.085, .41)] if suit else None)
    a, b, c_ = ((.112, .112), (.100, .098), (.086, .086)) if suit else ((.086, .086), (.068, .068), (.052, .052)); cf = .100 if suit else None
    for hip, knee, ank, toe in (((.10, .02, .13), (.135, -.36, .435), (.150, -.52, .115), (.10, -1, 0)), ((-.10, .02, .12), (-.225, -.395, .305), (-.205, -.655, .115), (-.35, -1, 0))):
        h, kn, an = map(V, (hip, knee, ank)); limb(s, [h, h.lerp(kn, .5)+V((0, 0, .012)), kn, kn.lerp(an, .5), an], [a, a, b, ((b[0]+c_[0])/2,)*2, c_], (1, 0, 0), p, cf)
        if suit: boot(s, an+V((0, .0, -.02)), toe, (0, 0, 1), (1, toe[0], 0), .31)
        else: s.tube([an+V((0, .035, -.055)), an+V((toe[0]*.10, -.10, -.075)), an+V((toe[0]*.2, -.20, -.082))], [(.048, .046), (.048, .036), (.034, .024)], "sock", (0, 0, 1))
    a, b, c_ = ((.094, .092), (.090, .088), (.074, .072)) if suit else ((.062, .062), (.054, .054), (.042, .042)); cf = .086 if suit else None
    for sh, el, wr, d in (((.165, .120, .565), (.315, -.040, .390), (.075, -.190, .335), (-1, -.28, .02)), ((-.165, .120, .560), (-.315, -.045, .370), (-.055, -.215, .285), (1, -.18, -.05))):
        h, e, q = map(V, (sh, el, wr)); limb(s, [h, h.lerp(e, .5)+V((sh[0]*.12, 0, .01)), e, e.lerp(q, .5), q], [a, a, b, ((b[0]+c_[0])/2,)*2, c_], (0, 0, 1), p, cf); mitt(s, q+V(d).normalized()*(.02 if suit else -.02), d, (0, 0, 1))
    return s.mesh("CF_Pilot_Sit"+("" if suit else "_NoSuit"), True, 42, cull=True, limit=1250 if suit else 900)
TILT = M.Translation((0, 0, -.02)) @ M.Rotation(radians(9), 4, "Y") @ M.Rotation(radians(-17), 4, "X")             # the seat lies back and to one side, its foot in the snow
def seat():
    s = B(); s.split = True; s.x = TILT
    s.box((0, .0, .315), (.50, .50, .07), "steel"); s.box((0, .275, .66), (.50, .07, .76), "steel"); s.box((0, .265, 1.12), (.28, .10, .19), "steel")               # pan, back, head rest
    for q in (-1, 1): s.box((q*.262, .02, .43), (.035, .52, .22), "steel"); s.box((q*.262, .215, .74), (.035, .16, .46), "steel"); s.box((q*.155, .345, .62), (.055, .075, 1.30), "rail")
    s.box((0, .02, .155), (.40, .40, .27), "inner"); s.box((0, .0, .362), (.44, .46, .04), "canvas"); s.box((0, .232, .70), (.42, .035, .62), "canvas"); s.box((0, .21, 1.12), (.24, .03, .16), "canvas")
    s.split = False; s.tube([(.155, .36, 1.25), (.165, .40, 1.40), (.24, .47, 1.50)], [.022, .020, .014], "bare", (1, 0, 0), n=5)               # a torn rail end, bent
    return keep(s, "CF_PlaneSeat", False, 30, cull=False)
def body_seat(suit):
    """B: he still hangs in the belts of his own seat"""
    s = B(); s.x = TILT; p = "suit" if suit else "under"; k = 1 if suit else .80; dy = 0 if suit else .045
    def tr(y, z, a, b, x=0, lean=0, roll=0): u = V((cos(roll), 0, sin(roll))); v = u.cross(V((0, sin(lean), cos(lean)))); return ell((x, y+dy, z), u, v, a*k, b*k)
    s.rings([tr(.055, .385, .200, .170), tr(.050, .49, .210, .170), tr(.055, .60, .200, .155), tr(.055, .66, .196, .152), tr(.055, .80, .224, .160), tr(.045, .92, .234, .145, 0, -.05), tr(.030, 1.00, .150, .110, -.01, -.2)], p, seam=3)
    if suit:
        c = lambda y, z, a, b: tr(y, z, a, b, -.015, -.3, .08); s.rings([c(.030, .960, .165, .140), c(.005, 1.025, .215, .195), c(-.010, 1.115, .190, .185), c(-.010, 1.090, .120, .125)], "fleece")
        s.rings([tr(.055, .625, .214, .170), tr(.055, .675, .214, .170)], "strap")
    f = -.115 if suit else -.075
    for q in (-1, 1): belt(s, [(q*.13, .20, 1.03), (q*.135, .06 if suit else .08, 1.035 if suit else 1.02), (q*.125, f-.005, .92), (q*.090, f-.012, .78), (q*.030, f-.012, .66)], .046)
    belt(s, [(-.24, .05, .43), (-.17, f+.02, .54), (0, f-.022, .60), (.17, f+.02, .54), (.24, .05, .43)], .050, (0, 0, 1)); s.box((0, f-.030, .635), (.080, .030, .080), "bare")
    phead(s, (-.055, -.115 if suit else -.075, 1.115), (-.34, -.45, .82), (-.18, -.80, -.56), [(-.05, -.225, .93), (.04, -.150, .82), (.12, -.120, .72)] if suit else None)
    a, b, c_ = ((.108, .106), (.098, .096), (.086, .086)) if suit else ((.084, .084), (.068, .068), (.052, .052)); cf = .100 if suit else None
    I_ = TILT.inverted()                                              # knees over the edge of the pan, feet on the real ground
    for hip, knee, ank, toe in (((.10, .0, .455), (.140, -.41, .46), (.165, -.56, .085), (.12, -1, 0)), ((-.10, .0, .455), (-.175, -.42, .44), (-.295, -.68, .080), (-.55, -1, .1))):
        h, kn = V(hip), V(knee); an = I_ @ V(ank); limb(s, [h, h.lerp(kn, .5), kn, kn.lerp(an, .5), an], [a, a, b, ((b[0]+c_[0])/2,)*2, c_], (1, 0, 0), p, cf); R_ = I_.to_3x3()
        if suit: boot(s, an+R_ @ V((0, 0, -.0)), R_ @ V(toe), R_ @ V((0, 0, 1)), R_ @ V((1, toe[0], 0)), .31)
        else: s.tube([an+R_ @ V(q) for q in ((0, .035, -.035), (toe[0]*.10, -.10, -.05), (toe[0]*.2, -.20, -.055))], [(.048, .046), (.048, .034), (.034, .022)], "sock", R_ @ V((0, 0, 1)))
    a, b, c_ = ((.092, .090), (.088, .086), (.074, .072)) if suit else ((.062, .062), (.054, .054), (.042, .042)); cf = .086 if suit else None
    for sh, el, wr, d in (((.18, .05, .925), (.345, .045, .665), (.255, -.175, .555), (-.35, -1, -.35)), ((-.18, .05, .925), (-.370, .03, .665), (-.440, -.095, .425), (-.1, -.35, -1))):
        h, e, q = V(sh)+V((0, dy, 0)), V(el), V(wr); limb(s, [h, h.lerp(e, .5)+V((sh[0]*.10, 0, 0)), e, e.lerp(q, .5), q], [a, a, b, ((b[0]+c_[0])/2,)*2, c_], (0, -1, 0), p, cf); mitt(s, q+V(d).normalized()*(.02 if suit else -.02), d, (1, 0, 0))
    return keep(s, "CF_Pilot_Seat"+("" if suit else "_NoSuit"), True, 42, cull=False, limit=1250 if suit else 900)
# ---- the suit for the player: lofted round the bones of ../../../Characters/BaseMesh/v03_zones in its T pose (left = +X)
def wear():
    s = B(); E = lambda z, a, b, y=0., n=10: [(a*cos(2*pi*(j+.5)/n)*1.05, y+b*sin(2*pi*(j+.5)/n)*1.05, z) for j in range(n)]
    s.rings([E(.865, .150, .125, -.030), E(.92, .212, .165, -.030), E(1.02, .205, .160, -.036), E(1.095, .188, .146, -.034), E(1.20, .200, .156, -.022), E(1.33, .228, .172, -.006), E(1.43, .222, .150, .004), E(1.50, .150, .108, .002)], "suit", seam=2)
    s.rings([E(1.070, .204, .162, -.034), E(1.125, .204, .162, -.034)], "strap", seam=2); s.box((0, -.200, 1.098), (.070, .024, .062), "bare")
    s.rings([E(1.465, .150, .125, .0), E(1.525, .185, .168, -.008), E(1.600, .172, .160, -.012), E(1.580, .112, .112, -.012)], "fleece", seam=2)
    for q in (-1, 1):
        belt(s, [(q*.095, .128, 1.12), (q*.110, .152, 1.30), (q*.120, .125, 1.43), (q*.125, .0, 1.500), (q*.130, -.140, 1.43), (q*.120, -.186, 1.30), (q*.090, -.188, 1.11)], .044)
        limb(s, [(q*.115, .0, 1.435), (q*.215, -.004, 1.440), (q*.330, -.004, 1.425), (q*.415, -.004, 1.415), (q*.458, -.004, 1.410), (q*.500, -.010, 1.405), (q*.600, -.025, 1.395), (q*.742, -.043, 1.381)],
             [(.080, .095), (.098, .104), (.092, .094), (.084, .084), (.086, .086), (.086, .084), (.084, .080), (.066, .062)], (0, 0, 1), "suit", .080, 8)
        limb(s, [(q*.092, -.030, .935), (q*.098, -.026, .80), (q*.110, -.014, .655), (q*.117, -.004, .555), (q*.122, .0, .493), (q*.127, .006, .435), (q*.142, .025, .315), (q*.158, .046, .165)],
             [(.098, .125), (.114, .124), (.106, .110), (.096, .098), (.098, .100), (.096, .098), (.100, .102), (.088, .090)], (1, 0, 0), "suit", .104, 8)
        s.box((q*.212, -.030, .70), (.034, .130, .160), "suit"); s.box((q*.120, -.190, 1.235), (.105, .028, .125), "suit")
    s.tube([(0, -.176, 1.44), (0, -.196, 1.30), (0, -.190, 1.13)], [(.012, .010)]*3, "bare", (1, 0, 0), n=4)                                    # the zip
    s.rings([E(1.44, .100, .092, .010, 8), E(1.53, .082, .086, .004, 8), E(1.615, .076, .088, -.004, 8), E(1.600, .050, .056, -.002, 8)], "under", seam=2)          # a knitted neck tube closes the gap between collar and head
    return keep(s, "PL_FlightSuit", False, 52)
def boots():
    s = B()
    for q in (-1, 1):
        r = lambda y, w_, lo, hi: [(q*.150+x*w_+q*(.052-y)*.045, y, z) for x, z in ((-1, lo), (1, lo), (1, hi*.55+lo*.45), (.6, hi), (-.6, hi), (-1, hi*.55+lo*.45))]
        s.rings([r(.125, .050, .0, .13), r(.055, .066, .0, .185), r(-.045, .068, .0, .125), r(-.135, .064, .0, .098), r(-.195, .046, .0, .070)], "boot")
        s.tube([(q*.163, .052, .105), (q*.160, .048, .19), (q*.156, .045, .255)], [(.064, .070), (.066, .070), (.064, .068)], "boot", (1, 0, 0), n=8, capend="dark")
    return s.mesh("PL_FlightBoots", False, 42)
FAM = {"CF_Pilot_Sit": ([body_sit(True)], 256), "CF_Pilot_Sit_NoSuit": ([body_sit(False)], 128), "CF_Pilot_Seat": ([body_seat(True)], 256), "CF_Pilot_Seat_NoSuit": ([body_seat(False)], 128), "CF_PlaneSeat": ([seat()], 128), "PL_FlightSuit": ([wear()], 256), "PL_FlightBoots": ([boots()], 64)}; HD = {}
lift = {n: 0. for n in FAM}
exec("\n".join(SRC_L[ix("def pack"):]))
