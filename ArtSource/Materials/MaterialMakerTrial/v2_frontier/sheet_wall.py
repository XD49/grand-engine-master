# python sheet_wall.py <wall renders> <prop renders> <out folder>   Phone pages: plate on a long wall, and old against new paint on the props.
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__)); RW, RP, O = sys.argv[1:4]; sys.argv = ["x", RW, O]; __file__ = HERE+"/sheet_frontier.py"; exec(open(HERE+"/sheet_frontier.py").read().split('page("ART-MM-1b_1')[0])
T3 = ("02_outpost", (680, 500, 1100, 715)); T4 = ("04_blizzard", (0, 380, 640, 708)); row = lambda s, l: [(f"{s} plate: {a}", [(b, f"{s}_{t}_{l}")]) for t, a, b in (("old", "before", "First version"), ("tile", "new tile", "Works with a plain material. No ledge snow."), ("rule", "new tile + wall rule", "Needs the shader to read two more pictures"))]
page("ART-MM-1c_1_Wall", "Plate on a 12.8 m wall", [("Night, one fire", [("Target: mood picture 02", T3)])]+row("Frosted", "night")+row("Dry", "night")+[("Cold day fog", [("Target: mood picture 04", T4)])]+row("Frosted", "day")+row("Dry", "day"))
R = RP
for i, p, t in ((2, "CF_Locker_Standing", "Locker"), (3, "CF_AmmoCase_Closed", "Ammo case")):
    rows = [("Target", [("Mood picture 02, fire", FIRE), ("Mood picture 04, day fog", SNOW)])]
    for v, a in (("close", "Close"), ("3m", "3 m"), ("15m", "15 m, enlarged")):
        for l, b in (("night", "night, one fire"), ("day", "day fog")): rows.append((f"{a}, {b}", [("Old paint", f"{p}_old_{v}_{l}"), ("New paint", f"{p}_new_{v}_{l}")]))
    q, qn = (("CF_Locker_Down", "Fallen locker, same change"), ("CF_AmmoCase_Open", "Open case, same change"))[i-2]
    for l, b in (("night", "night, one fire"), ("day", "day fog")): rows.append((f"{qn}, {b}", [("Old paint", f"{q}_old_close_{l}"), ("New paint", f"{q}_new_close_{l}")]))
    page(f"ART-MM-1c_{i}_{t.replace(' ', '')}", f"{t}: old and new paint", rows)
