# BASE-BODY-1 (Art, 2 Jan 2027): concept renders of the unclothed state and the character creator on the v03 zoned body.
# Concept only: garments are thin shells copied from the body zones; cuts, tears, scorch, straps and markings are shader masks
# driven by the rest-pose position (attribute "rest", local metres: x = his left, y = up, z = forward).
# Nothing here touches the skeleton: bones are only posed (arms down) for the stills.
import bpy, math, random
from mathutils import Vector

# ------------------------------------------------------------------ node helper
class G:
    def __init__(self, mat):
        mat.use_nodes = True
        self.t = mat.node_tree; self.n = self.t.nodes; self.l = self.t.links
        for x in list(self.n): self.n.remove(x)
        self.out = self.n.new("ShaderNodeOutputMaterial")
        self.bsdf = self.n.new("ShaderNodeBsdfPrincipled")
        self.l.new(self.bsdf.outputs[0], self.out.inputs[0])
        a = self.n.new("ShaderNodeAttribute"); a.attribute_name = "rest"; a.attribute_type = "GEOMETRY"
        self.rest = a.outputs["Vector"]
        s = self.n.new("ShaderNodeSeparateXYZ"); self.l.new(self.rest, s.inputs[0])
        self.x, self.y, self.z = s.outputs[0], s.outputs[1], s.outputs[2]
        g = self.n.new("ShaderNodeNewGeometry"); self.nrm = g.outputs["Normal"]
        s2 = self.n.new("ShaderNodeSeparateXYZ"); self.l.new(self.nrm, s2.inputs[0]); self.nz = s2.outputs[2]
    def _in(self, sock, v):
        if hasattr(v, "node"): self.l.new(v, sock)
        else: sock.default_value = v
    def m(self, op, a, b=0.0, clamp=False):
        k = self.n.new("ShaderNodeMath"); k.operation = op; k.use_clamp = clamp
        self._in(k.inputs[0], a); self._in(k.inputs[1], b); return k.outputs[0]
    def add(self, a, b): return self.m("ADD", a, b)
    def sub(self, a, b): return self.m("SUBTRACT", a, b)
    def mul(self, a, b): return self.m("MULTIPLY", a, b)
    def mx(self, a, b): return self.m("MAXIMUM", a, b)
    def mn(self, a, b): return self.m("MINIMUM", a, b)
    def ab(self, a): return self.m("ABSOLUTE", a)
    def inv(self, a): return self.m("SUBTRACT", 1.0, a, True)
    def band(self, v, lo, hi, soft=0.004):
        """1 inside [lo, hi] with soft edges."""
        a = self.ramp(v, lo - soft, lo + soft); b = self.inv(self.ramp(v, hi - soft, hi + soft)); return self.mul(a, b)
    def ramp(self, v, a, b):
        k = self.n.new("ShaderNodeMapRange"); k.clamp = True
        self._in(k.inputs[0], v); k.inputs[1].default_value = a; k.inputs[2].default_value = b
        k.inputs[3].default_value = 0; k.inputs[4].default_value = 1; return k.outputs[0]
    def noise(self, scale, detail=4.0, rough=0.55, vec=None, w=None):
        k = self.n.new("ShaderNodeTexNoise")
        if w is not None: k.noise_dimensions = "4D"; k.inputs["W"].default_value = w
        self._in(k.inputs["Vector"], vec if vec is not None else self.rest)
        k.inputs["Scale"].default_value = scale; k.inputs["Detail"].default_value = detail; k.inputs["Roughness"].default_value = rough
        return k.outputs["Fac"]
    def wave(self, scale, axis="Y", distort=4.0):
        k = self.n.new("ShaderNodeTexWave"); k.wave_type = "BANDS"; k.bands_direction = axis
        self._in(k.inputs["Vector"], self.rest); k.inputs["Scale"].default_value = scale; k.inputs["Distortion"].default_value = distort
        k.inputs["Detail"].default_value = 3; return k.outputs["Fac"]
    def mixc(self, f, a, b):
        k = self.n.new("ShaderNodeMix"); k.data_type = "RGBA"; k.clamp_factor = True
        self._in(k.inputs[0], f)
        A = [s for s in k.inputs if s.name == "A" and s.type == "RGBA"][0]; B = [s for s in k.inputs if s.name == "B" and s.type == "RGBA"][0]
        self._in(A, a if hasattr(a, "node") else tuple(a) + ((1.0,) if len(a) == 3 else ()))
        self._in(B, b if hasattr(b, "node") else tuple(b) + ((1.0,) if len(b) == 3 else ()))
        return [s for s in k.outputs if s.type == "RGBA"][0]
    def bump(self, h, strength=0.3, dist=0.01):
        k = self.n.new("ShaderNodeBump"); k.inputs["Strength"].default_value = strength; k.inputs["Distance"].default_value = dist
        self._in(k.inputs["Height"], h); return k.outputs["Normal"]
    def set(self, name, v): self._in(self.bsdf.inputs[name], v)
    def frost(self, col, amount=0.35, start=0.6):
        """snow dusting on faces that look up (world normal z), broken by noise."""
        up = self.ramp(self.nz, start, start + 0.3)
        nz = self.ramp(self.noise(18, 3), 0.45, 0.75)
        return self.mixc(self.mul(self.mul(up, nz), amount), col, (0.86, 0.9, 0.95))

# ------------------------------------------------------------------ materials
def skin_mat(name, tone, cold=1.0, soot=0.35, burn=None, scar=None, beard=None, stubble=0.0, hair=None):
    """tone = linear RGB. burn = (cx, cy, cz, r) rest-space sphere of burned skin; scar = list of (y, z0, z1, x) short cheek lines."""
    mt = bpy.data.materials.new(name); g = G(mt)
    c = g.mixc(g.ramp(g.noise(18, 3), 0.35, 0.7), [t * 0.86 for t in tone], [min(1, t * 1.08) for t in tone])
    # cold: hands, feet, knees, ears/nose go red-purple
    hands = g.ramp(g.ab(g.x), 0.66, 0.80)
    feet = g.inv(g.ramp(g.y, 0.06, 0.20))
    face = g.mul(g.band(g.y, 1.60, 1.67, 0.02), g.ramp(g.z, 0.12, 0.18))      # nose and cheeks
    ears = g.mul(g.band(g.y, 1.60, 1.70, 0.01), g.ramp(g.ab(g.x), 0.060, 0.075))
    coldm = g.mul(g.mx(g.mx(hands, feet), g.mx(g.mul(face, 0.6), ears)), cold)
    c = g.mixc(g.mul(coldm, 0.65), c, (0.42, 0.10, 0.12))
    c = g.mixc(g.mul(g.mul(feet, g.ramp(g.noise(25, 2), 0.5, 0.7)), 0.5 * cold), c, (0.25, 0.13, 0.22))   # toes bruised blue
    eyes = g.mul(g.mul(g.band(g.y, 1.655, 1.675, 0.004), g.band(g.ab(g.x), 0.014, 0.046, 0.004)), g.ramp(g.z, 0.10, 0.13))
    c = g.mixc(g.mul(eyes, 0.45), c, (0.10, 0.05, 0.045))
    brow = g.mul(g.mul(g.band(g.y, 1.680, 1.690, 0.002), g.band(g.ab(g.x), 0.012, 0.050, 0.004)), g.ramp(g.z, 0.10, 0.13))
    c = g.mixc(g.mul(brow, 0.8), c, (0.04, 0.03, 0.025))
    if hair:   # painted hair: (rgb, hairline y at the front, nape y at the back)
        rgb, yf, yb = hair
        line = g.add(yf, g.mul(g.ramp(g.z, 0.13, -0.02), yb - yf))         # hairline drops from forehead to nape
        hm = g.ramp(g.sub(g.add(g.y, g.mul(g.sub(g.noise(60, 2), 0.5), 0.012)), line), 0.0, 0.006)
        hm = g.mul(hm, g.inv(g.mul(g.band(g.y, 1.60, 1.69, 0.004), g.ramp(g.ab(g.x), 0.066, 0.078))))   # keep ears bare
        strands = g.wave(160, "X", 12)
        hc = g.mixc(g.mul(strands, 0.5), rgb, [t * 0.5 for t in rgb])
        c = g.mixc(hm, c, hc)
    if stubble: c = g.mixc(g.mul(g.ramp(g.y, 1.69, 1.72), stubble), c, (0.05, 0.045, 0.04))
    if beard:
        bm = g.mul(g.mul(g.band(g.y, 1.545, 1.630, 0.01), g.ramp(g.z, 0.08, 0.12)), g.ramp(g.noise(80, 2), 0.3, 0.5))
        c = g.mixc(g.mul(bm, beard[3]), c, beard[:3])
    if burn:
        cx, cy, cz, r = burn
        d = g.n.new("ShaderNodeVectorMath"); d.operation = "DISTANCE"; g.l.new(g.rest, d.inputs[0]); d.inputs[1].default_value = (cx, cy, cz)
        bm = g.mul(g.inv(g.ramp(d.outputs["Value"], r * 0.5, r)), g.ramp(g.noise(9, 5), 0.35, 0.55))
        c = g.mixc(bm, c, g.mixc(g.noise(40, 3), (0.35, 0.08, 0.06), (0.62, 0.32, 0.28)))
    if scar:
        for (y, z0, z1, x) in scar:
            sm = g.mul(g.mul(g.band(g.y, y - 0.0025, y + 0.0025, 0.0015), g.band(g.x, x - 0.03, x + 0.03, 0.005)), g.ramp(g.z, z0, z1))
            c = g.mixc(sm, c, (0.55, 0.30, 0.28))
    c = g.mixc(g.mul(g.ramp(g.noise(5, 6), 0.5, 0.75), soot), c, (0.05, 0.045, 0.04))    # crash soot
    g.set("Base Color", g.frost(c, 0.35, 0.7)); g.set("Roughness", 0.55)
    g.set("Subsurface Weight", 0.15); g.set("Subsurface Radius", (0.6, 0.25, 0.15)); g.set("Subsurface Scale", 0.01)
    g.set("Normal", g.bump(g.noise(120, 2), 0.15))
    return mt

def cloth_mat(name, col, holes=0.0, scorch=0.0, wear=0.5, cuts=None, straps=False, band=None, number=None, sheen=0.3, hole_seed=0.0, pockets=False):
    """cuts = list of ('xabs_lt'|'x_gt'|'x_lt'|'y_gt'|'y_lt', value, ragged m) visible-where rules (rest space).
    band = (rgb, y0, y1) coloured arm band on the left upper arm; number = back stencil colour."""
    mt = bpy.data.materials.new(name); g = G(mt)
    weave = g.noise(320, 1)
    c = g.mixc(g.ramp(g.noise(6, 4, w=hole_seed), 0.3, 0.75), [t * 0.75 for t in col], [min(1, t * 1.15) for t in col])
    c = g.mixc(g.mul(weave, 0.25), c, [t * 0.6 for t in col])
    # grime: lower body, knees, elbows
    grime = g.mul(g.ramp(g.noise(3, 6, w=hole_seed + 3), 0.45, 0.8), wear)
    c = g.mixc(grime, c, (0.07, 0.06, 0.05))
    alpha = 1.0
    if band:
        rgb, y0, y1 = band
        bm = g.mul(g.mul(g.band(g.x, y0, y1, 0.004), g.band(g.y, 1.33, 1.56, 0.01)), g.ramp(g.x, 0.15, 0.17))
        bm = g.mul(bm, g.ramp(g.noise(30, 3), 0.25, 0.4))
        c = g.mixc(bm, c, rgb)
    if number:
        # back stencil: a broad chevron bar between the shoulder blades (z < 0 = back)
        back = g.inv(g.ramp(g.z, -0.03, 0.0))
        bar = g.mul(g.band(g.y, 1.34, 1.40, 0.004), g.band(g.x, -0.09, 0.09, 0.004))
        bar2 = g.mul(g.band(g.y, 1.24, 1.28, 0.004), g.band(g.x, -0.06, 0.06, 0.004))
        nm = g.mul(g.mul(g.mx(bar, bar2), back), g.ramp(g.noise(25, 3), 0.3, 0.45))
        c = g.mixc(nm, c, number)
    if pockets:   # thigh cargo pockets + chest pocket outlines (front)
        pk = g.mul(g.mul(g.band(g.y, 0.56, 0.72, 0.003), g.band(g.ab(g.x), 0.13, 0.20, 0.003)), 1.0)
        pin = g.mul(g.band(g.y, 0.566, 0.714, 0.003), g.band(g.ab(g.x), 0.136, 0.194, 0.003))
        flap = g.mul(g.band(g.y, 0.69, 0.694, 0.002), g.band(g.ab(g.x), 0.13, 0.20, 0.003))
        cp = g.mul(g.mul(g.band(g.y, 1.36, 1.44, 0.003), g.band(g.x, 0.035, 0.105, 0.003)), g.ramp(g.z, 0.0, 0.03))
        cpi = g.mul(g.mul(g.band(g.y, 1.366, 1.434, 0.003), g.band(g.x, 0.041, 0.099, 0.003)), g.ramp(g.z, 0.0, 0.03))
        edge = g.mx(g.mx(g.sub(pk, pin), flap), g.sub(cp, cpi))
        c = g.mixc(g.mul(edge, 0.8), c, [t * 0.35 for t in col])
    if straps:
        sh = g.mul(g.band(g.ab(g.x), 0.070, 0.118, 0.003), g.band(g.y, 0.99, 1.53, 0.005))
        ch = g.mul(g.mul(g.band(g.y, 1.285, 1.315, 0.003), g.ramp(g.z, 0.0, 0.03)), g.band(g.x, -0.13, 0.13, 0.004))
        belt = g.band(g.y, 0.985, 1.025, 0.003)
        leg = g.band(g.add(g.y, g.mul(g.ab(g.x), 0.35)), 0.84, 0.875, 0.003)
        smask = g.mx(g.mx(sh, ch), g.mx(belt, leg))
        buckle = g.mul(g.mul(g.band(g.ab(g.x), 0.082, 0.106, 0.002), g.band(g.y, 1.288, 1.312, 0.002)), g.ramp(g.z, 0.0, 0.03))
        buckle = g.mx(buckle, g.mul(g.mul(g.band(g.x, -0.022, 0.022, 0.002), g.band(g.y, 0.99, 1.02, 0.002)), g.ramp(g.z, 0.0, 0.03)))
        c = g.mixc(smask, c, g.mixc(g.noise(90, 2), (0.018, 0.016, 0.013), (0.04, 0.032, 0.024)))
        c = g.mixc(buckle, c, (0.16, 0.15, 0.14))
        g.set("Metallic", g.mul(buckle, 0.9))
        strap_h = g.mul(smask, 0.6)
    else: strap_h = 0.0
    if scorch or holes:
        sc_n = g.noise(4.5, 6, 0.6, w=hole_seed + 7)
        h_n = g.noise(7, 5, 0.6, w=hole_seed + 11)
        if scorch:
            bias = g.add(sc_n, g.mul(scorch[1] if isinstance(scorch, tuple) else 0.0, 1.0))
            s_amt = scorch[0] if isinstance(scorch, tuple) else scorch
            if isinstance(scorch, tuple) and len(scorch) > 2:   # lean the burn toward one side (rest x sign)
                bias = g.add(bias, g.mul(g.x, scorch[2]))
            sm = g.mul(g.ramp(bias, 0.53, 0.58), s_amt)
            c = g.mixc(g.mul(g.ramp(bias, 0.50, 0.535), s_amt), c, (0.10, 0.055, 0.025))     # thin brown edge
            c = g.mixc(sm, c, (0.018, 0.016, 0.014))                                           # char
        if holes:
            thr = 0.74 - holes          # holes 0.0-0.2 -> threshold on the noise
            hole = g.ramp(h_n, thr, thr + 0.005)
            rim = g.ramp(h_n, thr - 0.035, thr)
            c = g.mixc(rim, c, (0.03, 0.025, 0.02))
            alpha = g.inv(hole)
    if cuts:
        for kind, v, rag in cuts:
            rn = g.mul(g.sub(g.noise(14, 4, w=hole_seed + 5), 0.5), rag * 2)
            if kind == "xabs_lt": d = g.sub(v, g.add(g.ab(g.x), rn))
            elif kind == "x_gt": d = g.sub(g.add(g.x, rn), v)
            elif kind == "x_lt": d = g.sub(v, g.add(g.x, rn))
            elif kind == "y_gt": d = g.sub(g.add(g.y, rn), v)
            elif kind == "y_lt": d = g.sub(v, g.add(g.y, rn))
            vis = g.ramp(d, 0.0, 0.001)
            c = g.mixc(g.inv(g.ramp(d, 0.0, 0.012)), c, (0.05, 0.04, 0.035))    # frayed dark edge
            alpha = g.mul(alpha, vis) if alpha != 1.0 else vis
    g.set("Base Color", g.frost(c, 0.9, 0.5)); g.set("Roughness", 0.9); g.set("Sheen Weight", sheen * 0.15)
    g.set("Normal", g.bump(g.add(g.mul(g.noise(11, 3), 0.5), g.add(g.mul(weave, 0.3), strap_h)), 0.25))
    if alpha != 1.0:
        g.set("Alpha", alpha)
    mt.surface_render_method = "DITHERED"
    return mt

def hair_mat(name, col, frost=0.35):
    mt = bpy.data.materials.new(name); g = G(mt)
    strands = g.wave(120, "X", 10)
    c = g.mixc(g.mul(strands, 0.6), col, [t * 0.45 for t in col])
    c = g.mixc(g.ramp(g.noise(8, 3), 0.4, 0.7), c, [min(1, t * 1.4) for t in col])
    g.set("Base Color", g.frost(c, frost, 0.7)); g.set("Roughness", 0.6); g.set("Normal", g.bump(strands, 0.5))
    return mt

def flat_mat(name, col, rough=0.8, metal=0.0):
    mt = bpy.data.materials.new(name); mt.use_nodes = True
    b = mt.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = tuple(col) + (1,)
    b.inputs["Roughness"].default_value = rough; b.inputs["Metallic"].default_value = metal; return mt

# ------------------------------------------------------------------ character
ZONES = ["Head", "Torso", "Hips", "UpperArm_L", "UpperArm_R", "ForeArm_L", "ForeArm_R", "Hand_L", "Hand_R",
         "UpperLeg_L", "UpperLeg_R", "LowerLeg_L", "LowerLeg_R", "Foot_L", "Foot_R"]

def base_objects():
    sc = bpy.context.scene
    arm = next(o for o in sc.objects if o.type == "ARMATURE")
    body = {z: sc.objects["Body_" + z] for z in ZONES}
    for o in body.values():
        a = o.data.attributes.get("rest") or o.data.attributes.new("rest", "FLOAT_VECTOR", "POINT")
        for i, v in enumerate(o.data.vertices): a.data[i].vector = v.co
    return arm, body

def aim(arm, bn, target):
    AW = arm.matrix_world.to_3x3().normalized()
    pb = arm.pose.bones[bn]; pb.rotation_mode = "QUATERNION"; bpy.context.view_layer.update()
    M = (AW @ pb.matrix.to_3x3()).normalized()
    cur = (M @ Vector((0, 1, 0))).normalized()
    R = cur.rotation_difference(Vector(target).normalized()).to_matrix()
    pb.rotation_quaternion = pb.rotation_quaternion @ (M.inverted() @ R @ M).to_quaternion()
    bpy.context.view_layer.update()

def pose_relaxed(arm, var=0.0):
    """arms hanging, slightly off the body, elbows soft; hands hang along the forearm; fingers a little curled."""
    for pb in arm.pose.bones: pb.matrix_basis.identity()
    bpy.context.view_layer.update()
    for s, sg in (("Left", 1), ("Right", -1)):
        aim(arm, f"mixamorig:{s}Arm", (sg * (0.22 + var), 0.04, -1))
        aim(arm, f"mixamorig:{s}ForeArm", (sg * 0.10, -0.22, -1))
        aim(arm, f"mixamorig:{s}Hand", (sg * 0.06, -0.12, -1))
        for f in ("Index1", "Index2", "Index3"):
            pb = arm.pose.bones[f"mixamorig:{s}Hand{f}"]; pb.rotation_mode = "XYZ"; pb.rotation_euler = (math.radians(18), 0, 0)
    bpy.context.view_layer.update()

def clone_character(arm, body, loc, tag):
    """copy the armature (with its pose) and all zone meshes; returns (arm2, body2)."""
    a2 = arm.copy(); a2.data = arm.data; bpy.context.scene.collection.objects.link(a2); a2.location = loc
    b2 = {}
    for z, o in body.items():
        n = o.copy(); n.data = o.data.copy(); n.name = f"{tag}_Body_{z}"; bpy.context.scene.collection.objects.link(n)
        n.parent = a2
        for md in n.modifiers:
            if md.type == "ARMATURE": md.object = a2
        b2[z] = n
    return a2, b2

def reshape(o, fn):
    """fn(co: Vector) -> Vector, applied to rest positions (mesh only, bones untouched)."""
    for v in o.data.vertices: v.co = fn(v.co.copy())
    a = o.data.attributes["rest"]
    for i, v in enumerate(o.data.vertices): a.data[i].vector = v.co
    o.data.update()

def _rampf(v, a, b):
    t = (v - a) / (b - a); return max(0.0, min(1.0, t))

def body2_field(p):
    """body type 2 as ONE continuous function of rest position, so duplicated seam verts stay together:
    waist in, hips out, chest, thinner arms and legs, slightly smaller head; every change fades to zero at the zone cuts."""
    x, y, z = p.x, p.y, p.z
    # waist (torso only lives at these heights near the axis)
    wb = max(0.0, 1 - abs(y - 1.17) / 0.13) if abs(x) < 0.26 else 0.0
    x *= 1 - 0.13 * wb; z = 0.02 + (z - 0.02) * (1 - 0.08 * wb)
    # hips out: same formula on torso bottom, hips and upper-leg tops
    hb = _rampf(y, 0.70, 0.86) * (1 - _rampf(y, 1.0, 1.08)) if abs(x) < 0.26 else 0.0
    x *= 1 + 0.09 * hb
    if z < 0: z *= 1 + 0.12 * hb
    # chest
    if z > 0.02 and 1.24 < y < 1.40 and 0.02 < abs(x) < 0.15:
        k = math.sin((y - 1.24) / 0.16 * math.pi) * math.sin((abs(x) - 0.02) / 0.13 * math.pi)
        z += 0.04 * k
    # arms: radial about the arm axis, 12% thinner, zero at the shoulder cut and at the wrist
    ax = abs(x)
    if y > 1.28 and ax > 0.19:
        f = 1 - 0.16 * _rampf(ax, 0.22, 0.30) * (1 - _rampf(ax, 0.70, 0.76))
        cy = 1.449 + (ax - 0.186) * (1.41 - 1.449) / (0.458 - 0.186); cz = 0.005
        y = cy + (y - cy) * f; z = cz + (z - cz) * f
    # legs: radial about the leg axis, 9% thinner, zero at the hip and the ankle
    if y < 0.90 and abs(x) > 0.0:
        f = 1 - 0.09 * (1 - _rampf(y, 0.75, 0.88)) * _rampf(y, 0.14, 0.22)
        cx = math.copysign(0.09 + (0.90 - y) * 0.06, x); cz = 0.02
        x = cx + (x - cx) * f; z = cz + (z - cz) * f
    # head: 6% smaller above the neck cut
    hf = _rampf(y, 1.53, 1.60)
    if hf > 0:
        k = 1 - 0.06 * hf
        x *= k; y = 1.57 + (y - 1.57) * (1 - 0.03 * hf); z = 0.06 + (z - 0.06) * k
    return Vector((x, y, z))

def body_type_2(body):
    for o in body.values(): reshape(o, body2_field)

def shell(src, thick, mat, name, keep=None):
    """garment shell: copy of a zone pushed out along its normals; keep(face_center_rest) filters faces."""
    o = src.copy(); o.data = src.data.copy(); o.name = name; bpy.context.scene.collection.objects.link(o)
    me = o.data
    if keep:
        import bmesh
        bm = bmesh.new(); bm.from_mesh(me)
        dead = [f for f in bm.faces if not keep(f.calc_center_median())]
        bmesh.ops.delete(bm, geom=dead, context="FACES"); bm.to_mesh(me); bm.free()
    me.update()
    nr = [v.normal.copy() for v in me.vertices]
    for v, n in zip(me.vertices, nr): v.co += n * thick
    me.materials.clear(); me.materials.append(mat)
    for p in me.polygons: p.use_smooth = True
    return o

def garment(srcs, thick, mat, name, keep=None):
    """one welded shell over several zones (no light seams): copy, join, merge the duplicated seam verts, push out."""
    import bmesh
    parts = []
    for src in srcs:
        o = src.copy(); o.data = src.data.copy(); bpy.context.scene.collection.objects.link(o); parts.append(o)
    bpy.ops.object.select_all(action="DESELECT")
    for o in parts: o.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]; bpy.ops.object.join()
    o = parts[0]; o.name = name; me = o.data
    bm = bmesh.new(); bm.from_mesh(me)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0005)
    if keep:
        dead = [f for f in bm.faces if not keep(f.calc_center_median())]
        bmesh.ops.delete(bm, geom=dead, context="FACES")
    bm.normal_update()
    for v in bm.verts: v.co += v.normal * thick
    bm.to_mesh(me); bm.free()
    me.materials.clear(); me.materials.append(mat)
    for p in me.polygons: p.use_smooth = True
    return o

def finish(objs, smooth=True):
    for o in objs:
        for p in o.data.polygons: p.use_smooth = smooth

def set_mat(o, mat):
    o.data.materials.clear(); o.data.materials.append(mat)
    for p in o.data.polygons: p.use_smooth = True

def hair_cap(head, thick, mat, name, style="crop"):
    """hair as a shell over the top/back of the head zone."""
    if style == "crop":
        keep = lambda c: c.y > 1.705 or (c.y > 1.62 and c.z < 0.035)
    elif style == "long":
        keep = lambda c: c.y > 1.695 or (c.y > 1.56 and c.z < 0.06)
    else:
        keep = lambda c: c.y > 1.72 or (c.y > 1.65 and c.z < 0.02)
    return shell(head, thick, mat, name, keep)

def rest_to_world(arm, p):
    """rest-space (mesh local: x left, y up, z forward) -> world, for parts the pose does not move (head, torso)."""
    return arm.matrix_world @ Vector(p)

def bun(arm, mat, name, p=(0.0, 1.72, -0.062), r=0.040, scale=(1.0, 0.8, 1.0)):
    bpy.context.view_layer.update()
    bpy.ops.mesh.primitive_uv_sphere_add(segments=8, ring_count=6, radius=r, location=rest_to_world(arm, p))
    o = bpy.context.object; o.name = name; o.scale = scale; o.rotation_euler = arm.rotation_euler.copy(); o.rotation_euler.x = 0
    o.data.materials.append(mat)
    for f in o.data.polygons: f.use_smooth = True
    return o

# ------------------------------------------------------------------ scene
def snow_scene(res=(1920, 1080), fog=0.0, sun_energy=4.0):
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "AgX"; sc.view_settings.look = "AgX - Medium High Contrast"; sc.view_settings.exposure = -0.25
    sc.render.resolution_x, sc.render.resolution_y = res
    try:
        sc.eevee.use_raytracing = True; sc.eevee.use_shadows = True
    except Exception: pass
    sc.render.film_transparent = False
    w = bpy.data.worlds.new("white_day"); sc.world = w; w.use_nodes = True
    nt = w.node_tree; bg = nt.nodes["Background"]
    sky = nt.nodes.new("ShaderNodeTexGradient"); tc = nt.nodes.new("ShaderNodeTexCoord")
    mp = nt.nodes.new("ShaderNodeMapping"); mp.inputs["Rotation"].default_value = (0, math.radians(-90), 0)
    nt.links.new(tc.outputs["Generated"], mp.inputs[0]); nt.links.new(mp.outputs[0], sky.inputs[0])
    cr = nt.nodes.new("ShaderNodeValToRGB"); nt.links.new(sky.outputs[0], cr.inputs[0])
    cr.color_ramp.elements[0].color = (0.80, 0.84, 0.90, 1); cr.color_ramp.elements[1].color = (0.66, 0.72, 0.82, 1)
    nt.links.new(cr.outputs[0], bg.inputs[0]); bg.inputs[1].default_value = 0.8
    if fog:
        vs = nt.nodes.new("ShaderNodeVolumeScatter"); vs.inputs["Density"].default_value = fog
        vs.inputs["Color"].default_value = (0.9, 0.93, 0.97, 1)
        nt.links.new(vs.outputs[0], nt.nodes["World Output"].inputs["Volume"])
    # ground: big plane with soft drifts; feet sink ~3 cm
    bpy.ops.mesh.primitive_plane_add(size=80, location=(0, 0, 0.0)); gnd = bpy.context.object; gnd.name = "snow"
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.subdivide(number_cuts=160); bpy.ops.object.mode_set(mode="OBJECT")
    tx = bpy.data.textures.new("drift", "CLOUDS"); tx.noise_scale = 1.6
    d = gnd.modifiers.new("d", "DISPLACE"); d.texture = tx; d.strength = 0.08; d.mid_level = 0.35
    for p in gnd.data.polygons: p.use_smooth = True
    sm = bpy.data.materials.new("snow"); g = G(sm)
    tcn = g.n.new("ShaderNodeTexCoord"); pos = tcn.outputs["Object"]
    sp = g.noise(900, 1, vec=pos); c = g.mixc(g.ramp(g.noise(2, 3, vec=pos), 0.3, 0.7), (0.80, 0.84, 0.90), (0.93, 0.95, 0.98))
    g.set("Base Color", c); g.set("Roughness", 0.75)
    g.set("Normal", g.bump(g.add(g.noise(14, 5, vec=pos), g.mul(sp, 0.2)), 0.25))
    g.set("Subsurface Weight", 0.2); g.set("Subsurface Radius", (0.6, 0.8, 1.0)); g.set("Subsurface Scale", 0.02)
    gnd.data.materials.append(sm)
    # light: overcast white day = soft sun + sky
    bpy.ops.object.light_add(type="SUN", rotation=(math.radians(50), math.radians(8), math.radians(-35)))
    sun = bpy.context.object; sun.data.energy = sun_energy; sun.data.angle = math.radians(12); sun.data.color = (1.0, 0.96, 0.9)
    return gnd

def fog_box(size=60.0, density=0.01, center=(0, 0, 0)):
    """world volumes render black here; a big scatter box around the scene gives the distance haze instead."""
    bpy.ops.mesh.primitive_cube_add(size=size, location=center); o = bpy.context.object; o.name = "fog"
    m = bpy.data.materials.new("fog"); m.use_nodes = True; nt = m.node_tree
    for n in list(nt.nodes):
        if n.type == "BSDF_PRINCIPLED": nt.nodes.remove(n)
    v = nt.nodes.new("ShaderNodeVolumeScatter"); v.inputs["Density"].default_value = density; v.inputs["Color"].default_value = (0.92, 0.95, 0.98, 1)
    nt.links.new(v.outputs[0], nt.nodes["Material Output"].inputs["Volume"]); o.data.materials.append(m)
    return o

def camera(loc, look, lens=50):
    cd = bpy.data.cameras.new("cam"); cd.lens = lens; cd.clip_start = 0.05
    cam = bpy.data.objects.new("cam", cd); bpy.context.scene.collection.objects.link(cam); bpy.context.scene.camera = cam
    cam.location = loc
    d = Vector(look) - Vector(loc); cam.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()
    return cam

def render(path):
    bpy.context.scene.render.filepath = path; bpy.ops.render.render(write_still=True)
