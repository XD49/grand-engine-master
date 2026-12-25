# blender -b --factory-startup -P render.py -- <out>       the low bank in gaps between dark steel walls, and the fallen lining inside a dark hull. Day and my own 20:00, not the game's. Eevee.
import os; H_ = os.path.dirname(os.path.abspath(__file__)); s = open(H_+"/../v01/render.py", encoding="utf8").read(); s = s[:s.index("V_ = {")].replace('("SnowDrifts_v01.fbx", "SnowInside_v01.fbx")', '("SnowLow_v02.fbx", "WreckLining_v02.fbx")').replace('("DRIFT", "SNOW_")', '("LOW", "WRECK")').replace("__file__", "F_"); F_ = H_+"/render.py"; exec(compile(s, "render.py", "exec")); H = H_
def lay(n, x, y=0, turn=0, z=0):
    o = SRC[n].copy(); o.data = SRC[n].data.copy(); sc.collection.objects.link(o); o.matrix_world = Matrix.Translation((x, y, z))@Matrix.Rotation(math.radians(turn), 4, "Z")@MW[n]; o.hide_render = False; OBJ.append(o); o.data.materials.clear()
    if n.startswith("LOW"): o.data.materials.append(MATS["snow"]); return
    o.data.materials.append(dark()); u = o.data.uv_layers[0]; u.name = "tile"; m = o.data.uv_layers.new(name="macro"); [setattr(m.data[i], "uv", u.data[i].uv*.3) for i in range(len(m.data))]
def go(n, c, a, fl_, e): 
    look(c, a)
    for t in ("day", "night"): fire.location = fl_; light(t, e); shoot(f"{OUT}/{n}_{t}.png")
m = dark()
clear(); lay("LOW_End_Left", -4.35); lay("LOW_Join_4", -1.5); lay("LOW_Join_2", 1.5); lay("LOW_Join_1", 3); lay("LOW_End_Right", 4.35); box(-9, 9, 1.0, 1.3, -.2, 3.1, m, U); body(1.2, -3.4, .5); go("row", (-4.0, -8.2, 2.0), (-.4, -.4, .45), (-5, -6.5, .8), 480)
clear(); lay("LOW_Alone_A", 0); box(-6, -.75, -.1, .2, -.2, 2.9, m, U); box(.55, 1.0, .2, 5, -.2, 2.9, m, U); body(1.7, -1.6, .5); go("alone", (-1.5, -5.0, 1.8), (.1, -.2, .6), (-2.8, -3.4, .8), 220)
clear(); D["Plane"].hide_render = True; box(-3.2, 3.2, -6, 1.2, -.2, 0, m, U); box(-3.2, 3.2, -6, 1.2, 2.6, 2.8, m, U); box(-3.4, -3.2, -6, 1.2, 0, 2.6, m, U); box(3.2, 3.4, -6, 1.2, 0, 2.6, m, U); box(-3.2, 3.2, 1.0, 1.2, 0, 2.6, m, U); box(-3.2, 3.2, -6.2, -6, 0, 2.6, m, U)
lay("WRECK_Lining_L", -1.75, .1); lay("WRECK_Lining_M", .45, .15); lay("WRECK_Lining_S", 1.75, .2); body(2.35, -.75, 1.9); look((-.35, -3.5, 1.6), (-.05, .2, .72)); sun.hide_render = True; al = bpy.data.lights.new("mouth", "AREA"); ao = D.new("mouth", al); sc.collection.objects.link(ao); al.shape = "RECTANGLE"; al.size, al.size_y = 3, 2; ao.location = (2.9, -5.2, 1.6); ao.rotation_euler = (math.radians(80), 0, math.radians(28))
for t in ("day", "night"): fire.location = (.9, -2.3, .5); light(t, 150); bg.inputs[0].default_value = (*((.05, .053, .058) if t == "day" else (.004, .006, .008)), 1); al.energy = 420 if t == "day" else 1.5; al.color = (.9, .95, 1); fl.energy = 0 if t == "day" else 260; shoot(f"{OUT}/lining_{t}.png")
