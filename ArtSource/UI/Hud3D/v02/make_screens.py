import compose as C, json, sys; S = sys.argv[1]+"/"; M = {}          # python make_screens.py <folder>: composes every screen and writes measured.json
for k, t in (("drawn", "D"), ("", "F"), ("_light", "L")):
    C.use(k)
    for l in ("day", "bliz", "fire", "dark"): C.T.hud(l).save(S+f"{t}_{l}.png")
    C.climbing().save(S+t+"_climb.png"); C.picking().save(S+t+"_pick.png"); C.T.mapped("day").save(S+t+"_map.png"); C.world(k).save(S+t+"_pack.png")
    ct = C.contrast(k); M[t] = dict(area=[float(v) for v in C.area(k)], con={f"{a}|{b}": round(float(v), 2) for (a, b), v in ct.items()}); print(t, M[t]["area"])
    for r in C.F.ROWS: print("  ", r, [round(float(ct[r, l]), 1) for l, _ in C.F.LIGHTS])
json.dump(M, open("measured.json", "w"), indent=1)
