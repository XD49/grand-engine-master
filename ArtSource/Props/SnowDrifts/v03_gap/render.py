# blender -b --factory-startup -P render.py -- <out>      a 0.75 m gap between two 4 cm steel walls: the v02 bank and the v03 bank, from the passage and from behind the wall. Not the game. Eevee.
import os; H_ = os.path.dirname(os.path.abspath(__file__)); s = open(H_+"/../v01/render.py", encoding="utf8").read(); s = s[:s.index("V_ = {")].replace('("SnowDrifts_v01.fbx", "SnowInside_v01.fbx")', '("../v02_low/SnowLow_v02.fbx", "SnowGap_v03.fbx")').replace('("DRIFT", "SNOW_")', '("LOW",)').replace("__file__", "F_"); F_ = H_+"/render.py"; exec(compile(s, "render.py", "exec"))
def lay(n, x=0, turn=0, sx=1):
    o = SRC[n].copy(); o.data = SRC[n].data.copy(); sc.collection.objects.link(o); o.matrix_world = Matrix.Translation((x, 0, 0))@Matrix.Rotation(math.radians(turn), 4, "Z")@Matrix.Diagonal((sx, 1, 1, 1))@MW[n]; o.hide_render = False; OBJ.append(o); o.data.materials.clear(); o.data.materials.append(MATS["snow"])
m = dark(.6)
def walls(g): box(-g/2-.04, -g/2, -3, 3, -.2, 2.6, m, U); box(g/2, g/2+.04, -3, 3, -.2, 2.6, m, U)
for tag, put_ in (("old", lambda g: lay("LOW_Alone_A", 0, 90)), ("new", lambda g: lay("LOW_Gap_S", 0, 0, g+.06))):
    clear(); walls(.75); put_(.75)
    look((-.9, -5.6, 1.75), (0, 0, .6)); light("day", 0); shoot(f"{OUT}/{tag}_passage.png"); look((3.6, -3.0, 1.7), (.4, 0, .5)); light("day", 0); shoot(f"{OUT}/{tag}_behind.png")
clear(); X_ = [-3.2, -.4, 2.4]
for x, n, g in zip(X_, ("LOW_Gap_S", "LOW_Gap_M", "LOW_Gap_L"), (.5, .75, 1.0)):
    lay(n, x, 0, g+.06); box(x-g/2-.04, x-g/2, -1.4, 3, -.2, 1.5, m, U); box(x+g/2, x+g/2+.04, -1.4, 3, -.2, 1.5, m, U)
body(3.9, -1.2, .5); look((-.4, -6.6, 3.4), (-.1, 0, .3)); light("day", 0); shoot(f"{OUT}/three.png")
