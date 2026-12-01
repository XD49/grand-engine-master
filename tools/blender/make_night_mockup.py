# Palette v2, 5th state: deep night with lights (work list #23). Art Director, 2026-12-01.
# Director: the 4 sky states are liked; add a darker night. At night the player needs a flashlight, and enemies may
# carry lights. This is a lighting mockup in Blender on the Wilds grey box (no AI): the sky and ambient go darker
# than the "night" state, the player's flashlight is a spot cone, and each Siphon lantern is a small orange point light.
# GM note: the bore towers are dead and cold, so no tower glows here (no lit dots, no lit tower).
# Run: blender -b --factory-startup --python tools/blender/make_night_mockup.py
# Output: ArtSource/Concept/FirstLook/FL_wilds_deepnight_{grey,depth}_v01.png + .blend (never overwritten)
import bpy, math, os, sys
from mathutils import Vector
sys.path.insert(0, os.path.dirname(__file__))
import make_firstlook_v02 as F2
FL, V, R = F2.FL, F2.V, F2.R
F2.VER = "v01"
_tower = F2.tower
F2.tower = lambda x, y, r=1.3, h=6.0, lit=False: _tower(x, y, r, h, lit=False)   # dead towers: never lit
F2.big_dots = lambda *a, **k: None
_light = FL.light
def no_nest_light(kind, loc, energy, col, size=0.5):                            # the nest keeps a faint ember only
    return _light(kind, loc, energy * (0.25 if kind == "POINT" else 1.0), col, size)
FL.light = no_nest_light

SIPHONS = ((12.0, 12.0), (9.0, 16.5), (14.5, 9.0))
PLAYER = (-1.0, 1.5)

def night(sc):
    w = sc.world; nt = w.node_tree
    ramp = next(n for n in nt.nodes if n.type == "VALTORGB"); cr = ramp.color_ramp
    for e, h in zip(sorted(cr.elements, key=lambda e: e.position), ("#3A4050", "#2A3040", "#1C2130")):   # horizon -> top
        e.color = R.lin(h)
    next(n for n in nt.nodes if n.type == "BACKGROUND").inputs[1].default_value = 0.35
    for o in sc.objects:
        if o.type == "LIGHT" and o.data.type == "SUN": o.data.energy *= 0.08; o.data.color = (0.62, 0.7, 0.9)   # moon
    hz = bpy.data.materials.get("M_Haze")
    if hz:
        for n in hz.node_tree.nodes:
            if n.type == "PRINCIPLED_VOLUME": n.inputs["Color"].default_value = (0.08, 0.09, 0.12, 1)
    FL.light = _light
    for (x, y) in SIPHONS:                                                       # lantern lights on the creatures
        _light("POINT", (x, y, 2.3), 60, (1.0, 0.62, 0.25), 0.1)
    V.obj("Player", [R.p_cyl((PLAYER[0], PLAYER[1], 0), (PLAYER[0], PLAYER[1], 1.4), 0.27, 8),
                     R.p_box((PLAYER[0] - .13, PLAYER[1] - .13, 1.45), (PLAYER[0] + .13, PLAYER[1] + .13, 1.75))], "steel")
    s = _light("SPOT", (PLAYER[0] + 0.3, PLAYER[1], 1.35), 2500, (1.0, 0.95, 0.85), 0.05)          # flashlight
    s.data.spot_size = math.radians(34); s.data.spot_blend = 0.35
    d = Vector((12.0, 12.0, 0.6)) - Vector(s.location); s.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()
    FL.eevee_mats()

_save = F2.save
def save(sc, name, far):
    night(sc); _save(sc, "wilds_deepnight", far)
F2.save = save

if __name__ == "__main__":
    F2.wilds()
