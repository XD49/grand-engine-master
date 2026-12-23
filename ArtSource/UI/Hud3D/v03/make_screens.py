import hud3 as C, json, sys; S = sys.argv[1]+"/"; U = C.U                # python make_screens.py <folder>: composes every screen, runs the UI Designer's own layout + contrast check on it, writes measured.json
for l in ("day", "bliz", "fire", "dark"): U.screen(l).save(S+f"G_{l}.png")
U.screen("day", "pack", .8, .55, True, True, 32, 3, 9).save(S+"G_pack.png"); U.screen("day", "map", .8, .5, True, True, 32, 2, None).save(S+"G_map.png"); U.screen("day", "prompt", .8, .8, True, True, 32, 3, None).save(S+"G_pick.png")
for k in ("line", "hand", "bar"): [C.climbing(k, v).save(S+f"G_climb_{k}_{n}.png") for n, v in (("ok", .62), ("low", .22))]
C.GUN[0] = False; [U.screen(l, "play", .8, .6, wait=None, inj=2).save(S+f"G_nogun_{l}.png") for l in ("day", "dark")]; C.GUN[0] = True
for n, hp, w in (("full", 1, 1), ("half", .5, .5), ("low", .2, .2), ("empty", 0, 0)):
    for l in ("day", "dark"): U.screen(l, "play", hp, w, n == "half", n == "half").save(S+f"T_{n}_{l}.png")
C.STAM[:] = "line", .62; r = dict(area=C.area()); print(r); 
U.PIECES[:] = [p for p in U.PIECES if not p[0].startswith("stamina")]      # the stamina glass is off the 3 px step on purpose
if "nocheck" not in sys.argv: r["contrast"] = {k: [None if q is None else round(float(q), 2) for q in v] for k, v in U.check()}; json.dump(r, open(C.HERE+"/measured.json", "w"), indent=1)
