# blender -b --factory-startup -P side_render.py -- <out> <Hauler_X>     the pieces on their sides in their own skin: outside by day, inside by night. Flat snow, 90 degrees, sunk 40 cm. Blender, not the game
import sys, os; H0 = os.path.dirname(os.path.abspath(__file__)); __file__ = H0+"/render.py"; exec(open(H0+"/render.py", encoding="utf8").read().replace("J = A[2:]; EX", "J = []; EX")); sys.path.insert(0, H0)
import importlib.util; _s = importlib.util.spec_from_file_location("side02", H0+"/side.py"); sd = importlib.util.module_from_spec(_s); _s.loader.exec_module(sd)
# side: roll, outside camera, its aim, man outside | inside camera, its aim, man inside, fire
P = {"Hauler_Mid": {"Hole": (-90, (-16, 13, 2.4), (-1, 1, 3.6), (-11.5, 2.6), (-7.6, 2.6, 1.7), (6, 2.2, 1.7), (-.6, 1.5), (-2.6, 2.7)), "Closed": (90, (-16, -13, 2.4), (-1, -1, 3.2), (-11.5, -2.6), (-7.6, -2.6, 1.7), (6, -2.2, 1.9), (-.6, -1.5), (-2.6, -2.7))},
     "Hauler_Nose": {"Torn": (90, (12, -11, 2.2), (.8, -1, 2.3), (8.4, -3.0), (6.0, -2.3, 1.7), (-3, -2.4, 1.8), (1.6, -1.5), (2.9, -2.9)), "Closed": (-90, (12, 11, 2.2), (.8, 1, 2.5), (8.4, 3.0), (6.0, 2.3, 1.7), (-3, 2.4, 2.0), (1.6, 1.5), (2.9, 2.9))},
     "Hauler_Tail": {"Doorway": (90, (-13, -12, 2.4), (.5, -1.5, 3.6), (-8., -3.0), (-5.8, -2.4, 1.7), (3, -2.3, 1.9), (0.2, -1.5), (-1.6, -2.7)), "Other": (-90, (-13, 12, 2.4), (.5, 1.5, 2.9), (-8., 3.0), (-5.8, 2.4, 1.7), (3, 2.3, 1.9), (.2, 1.5), (-1.6, 2.7))},
     "Hauler_HullSlice": {"A": (90, (-6, -9, 2.0), (0, -1.5, 2.3), (-2.8, -4.4), None, None, None, None), "B": (-90, (-6, 9, 2.0), (0, 1.5, 2.3), (-2.8, 4.4), None, None, None, None)}}[WHO]
s = sd.bare(WHO)[0] if WHO in pieces.HULLS else None
def lay_down(r):
    clear()
    if s: o = sd.drawn(WHO, s, SK, sc.collection.objects.link)
    else: o = pieces.drawn(WHO, MT, sc.collection.objects.link); me = o.data; me.materials.clear(); me.materials.append(SK); me.polygons.foreach_set("material_index", [0]*len(me.polygons)); u = me.uv_layers.new(name="skin"); u.data.foreach_set("uv", [c for f in S0.auv for p in f for c in p])
    OBJ.append(o); o.matrix_world = sd.lying.turn(WHO, r, .4); PLANE.hide_render = False; bpy.context.view_layer.update()
for k, (r, oc, oa, mo, ic, ia, mi, f) in P.items():
    lay_down(r); man(*mo, .6); air("day"); look(oc, oa, 62); shoot(f"{WHO[7:]}_{k}_day", 1200, 675)
    if ic: lay_down(r); flames(*f, 0.); man(*mi, 1.2); air("night", f); fire.location = (*f, .65); look(ic, ia, 82); shoot(f"{WHO[7:]}_{k}_night", 1200, 675)
