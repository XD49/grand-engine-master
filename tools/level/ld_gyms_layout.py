# Gym layouts v01 (Level Designer, 2026-12-05): the one source of numbers for the plan pictures
# (tools/level/ld_gyms_plan.py) and the Blender grey box (tools/blender/make_ld_gyms_v01.py).
# Metres. Each map has its own origin = the player start pad; +y = north. All sizes PROPOSED.
import math

KIND_COL = {  # raider kind -> (colour, body height m) from Systems E3 v01 + the raider ladder B
    "Siphon": ("#7fbf5a", 1.3), "Glowplug": ("#e8902a", 3.0), "Knocker": ("#c84a3a", 5.0),
    "Caller": ("#a070d0", 2.0), "Ranged": ("#4a8ad8", 2.5), "Swarmling": ("#e8d040", 0.7)}
COL = {"floor": "#8a847a", "floor2": "#9a9388", "ring": "#d9d2c5", "pad": "#ffd34a", "wall": "#b8b0a4",
       "step": "#a39b8f", "berm": "#6e695f", "cover": "#c9c1b4", "pillar": "#bdb5a8", "turret": "#3fa0a0",
       "dummy": "#e0e0e0", "post": "#efe7da", "kerb": "#5f5a52", "grid": "#7a746a", "grid8": "#5a554d",
       "ore1": "#9a6a4a", "ore2": "#c07a3a", "ore3": "#8c8c8c", "ore4": "#5a7a9a", "ghost": "#40d0e0",
       "belt": "#3a3a3a", "chest": "#8a6a3a", "smoke": "#9fb4c0", "swarm": "#e8d040"}


def box(name, cx, cy, sx, sy, sz, col, z0=0.0, rot=0.0, tag=None):
    return {"t": "box", "name": name, "c": (cx, cy, z0), "s": (sx, sy, sz), "rot": rot, "col": col, "tag": tag}


def ring(name, r, w, col, cx=0.0, cy=0.0):
    return {"t": "ring", "name": name, "c": (cx, cy), "r": r, "w": w, "col": col}


def pt(name, x, y, z=0.0, note=""):
    return {"t": "pt", "name": name, "c": (x, y, z), "note": note}


# ---------------------------------------------------------------- FIGHT GYM
F_BOUNDS = (-70, -60, 70, 240)          # x0, y0, x1, y1
PEN_R, GATE_R, SPAWN_R = 40, 45, 48
RINGS = (5, 12, 25, 35)                  # 25 = pistol range, 35 = ranged raider range; 5/12/25 = F1 markers
GATES = (("Siphon", 150), ("Glowplug", 180), ("Knocker", 210), ("Caller", 30), ("Ranged", 0), ("Swarmling", -30))
GATE_W, GATE_H = 8.0, 7.0                # Knocker ~5 m tall fits
WALL_Y, WALL_T, WALL_H, WALL_X, GAP = 50.0, 1.0, 2.2, 20.0, 2.0   # wall x -20..20, gap -2..2 (4 m)
STEP_D, STEP_H = 1.5, 1.0                # firing step behind the wall: chest-high cover from the step
TURRETS = ((-8.0, 46.5), (8.0, 46.5))    # 2x2 pads, range 18
TURRET_RANGE = 18
LANE_X, LANE_Y1, BERM_T, BERM_H = 20.0, 230.0, 3.0, 2.5
SWARM_BOX = (-18, 200, 18, 226)          # 36 x 26 m: 300 Swarmlings at ~1.8 m spacing
CALLER_SPOT = (0.0, 68.0)                # >= 12 m out of the wall, >= turret range + 2 from both turrets
RANGED_SPOT = (0.0, 84.0)                # 35 m from the firing step, out of turret reach
DUMMIES = (5, 12, 25)                    # F1 firing range dummies on the south ray


def fight():
    L = []
    x0, y0, x1, y1 = F_BOUNDS
    L.append(box("Floor", (x0 + x1) / 2, (y0 + y1) / 2, x1 - x0, y1 - y0, 0.1, COL["floor"], z0=-0.1))
    L.append(box("PenFloor", 0, 0, 2 * PEN_R, 2 * PEN_R, 0.02, COL["floor2"], tag="disc"))
    for r in RINGS:
        L.append(ring("Ring_%d" % r, r, 0.3 if r != 25 else 0.6, COL["ring"]))
    L.append(ring("PenEdge", PEN_R, 0.4, COL["kerb"]))
    L.append(box("PlayerPad", 0, 0, 4, 4, 0.12, COL["pad"]))
    L.append(pt("SP_Player", 0, 0, 0, "player start"))
    for kind, a in GATES:
        col, h = KIND_COL[kind]
        ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a))
        gx, gy = GATE_R * ca, GATE_R * sa
        rot = a + 90                                     # gate frame tangent to the ring
        for s in (-1, 1):                                # posts
            px, py = gx + s * (GATE_W / 2 + 0.5) * -sa, gy + s * (GATE_W / 2 + 0.5) * ca
            L.append(box("Gate_%s_Post%d" % (kind, (s + 3) // 2), px, py, 1, 1, GATE_H, col, rot=rot))
        L.append(box("Gate_%s_Lintel" % kind, gx, gy, GATE_W + 2, 1, 1, col, z0=GATE_H - 1, rot=rot))
        L.append(box("Gate_%s_Sill" % kind, gx, gy, GATE_W, 3, 0.05, col, rot=rot))
        L.append(pt("SP_%s" % kind, SPAWN_R * ca, SPAWN_R * sa, 0, "%s spawn, faces the pad; ray = 'chosen distance'" % kind))
        # a body-height stand-in just behind the gate (scale check)
        L.append(box("StandIn_%s" % kind, (SPAWN_R + 3) * ca, (SPAWN_R + 3) * sa, max(0.7, h * 0.45), max(0.7, h * 0.45), h, col, rot=rot))
    for a in (45, 135, 225, 315):                        # low cover (crouch / step-around)
        L.append(box("Cover_Low_%d" % a, 9 * math.cos(math.radians(a)), 9 * math.sin(math.radians(a)), 3, 1, 1.2, COL["cover"], rot=a + 90))
    for a in (60, 120, 240, 300):                        # tall pillars (break the ranged raider's sight)
        L.append(box("Cover_Pillar_%d" % a, 20 * math.cos(math.radians(a)), 20 * math.sin(math.radians(a)), 2, 2, 4, COL["pillar"]))
    for i, d in enumerate(DUMMIES):                      # F1 firing range on the south ray
        L.append(box("Dummy_%dm" % d, 0, -d, 0.6, 0.6, 1.8, COL["dummy"]))
        L.append(pt("SP_Dummy_%dm" % d, 0, -d))
    # wall stretch + firing step + turret pads
    for s in (-1, 1):
        xa, xb = s * GAP, s * WALL_X
        cx, w = (xa + xb) / 2, abs(xb - xa)
        L.append(box("Wall_%s" % ("W" if s < 0 else "E"), cx, WALL_Y + WALL_T / 2, w, WALL_T, WALL_H, COL["wall"], tag="wall"))
        L.append(box("Step_%s" % ("W" if s < 0 else "E"), cx, WALL_Y - STEP_D / 2, w, STEP_D, STEP_H, COL["step"]))
    for i, (tx, ty) in enumerate(TURRETS):
        L.append(box("TurretPad_%d" % (i + 1), tx, ty, 2, 2, 0.15, COL["turret"]))
        L.append(box("TurretStandIn_%d" % (i + 1), tx, ty, 1.2, 1.2, 1.6, COL["turret"], z0=0.15))
        L.append(ring("TurretRange_%d" % (i + 1), TURRET_RANGE, 0.25, COL["turret"], tx, ty))
        L.append(pt("SP_Turret_%d" % (i + 1), tx, ty))
    L.append(box("CallerSpot", CALLER_SPOT[0], CALLER_SPOT[1], 3, 3, 0.05, KIND_COL["Caller"][0]))
    L.append(pt("MK_CallerPlant", *CALLER_SPOT, note="Caller plant test spot"))
    L.append(box("RangedSpot", RANGED_SPOT[0], RANGED_SPOT[1], 3, 3, 0.05, KIND_COL["Ranged"][0]))
    L.append(pt("MK_RangedStand", *RANGED_SPOT, note="ranged raider stand (35 m from the step)"))
    # swarm lane
    for s in (-1, 1):
        L.append(box("Berm_%s" % ("W" if s < 0 else "E"), s * (LANE_X + BERM_T / 2), (WALL_Y + LANE_Y1) / 2, BERM_T,
                     LANE_Y1 - WALL_Y, BERM_H, COL["berm"]))
    for d in range(25, int(LANE_Y1 - WALL_Y), 25):
        for s in (-1, 1):
            L.append(box("LanePost_%d_%s" % (d, "W" if s < 0 else "E"), s * (LANE_X - 0.6), WALL_Y + WALL_T + d, 0.4, 0.4, 1.5, COL["post"]))
    L.append(box("SmokeFront", 0, LANE_Y1 + 1.5, 2 * (LANE_X + BERM_T), 3, 6, COL["smoke"]))
    bx0, by0, bx1, by1 = SWARM_BOX
    L.append(box("SwarmBox", (bx0 + bx1) / 2, (by0 + by1) / 2, bx1 - bx0, by1 - by0, 0.04, COL["swarm"]))
    L.append(pt("SP_SwarmBox", (bx0 + bx1) / 2, (by0 + by1) / 2, 0, "300 Swarmlings: fill the 36 x 26 box, ~1.8 m grid"))
    return L


# ---------------------------------------------------------------- BUILD GYM B1 placement yard (third person)
B1_BOUNDS = (-32, -4, 32, 60)            # 64 x 64 m = one world zone


def b1():
    L, (x0, y0, x1, y1) = [], B1_BOUNDS
    L.append(box("Floor", (x0 + x1) / 2, (y0 + y1) / 2, x1 - x0, y1 - y0, 0.1, COL["floor2"], z0=-0.1))
    L.append({"t": "grid", "name": "Grid", "b": B1_BOUNDS, "step": 1, "bold": 8})
    L.append({"t": "kerb", "name": "Kerb", "b": B1_BOUNDS, "h": 0.3})
    L.append(box("PlayerPad", 0, 0, 4, 4, 0.12, COL["pad"]))
    L.append(pt("SP_Player", 0, 0))
    L.append(box("OrePatch", 19, 43, 10, 10, 0.08, COL["ore1"]))
    L.append(pt("MK_OrePatch", 19, 43, 0, "10 x 10 ore, for drill placement"))
    L.append(box("Ghost_2x2", 0.5, 8.5, 2, 2, 1.5, COL["ghost"]))       # a placement preview (scale check)
    for i in range(8):
        L.append(box("Belt_%d" % i, -9.5 + i, 12.5, 1, 1, 0.3, COL["belt"]))
    L.append(box("Chest", -11.5, 12.5, 1, 1, 1, COL["chest"]))
    return L


# ---------------------------------------------------------------- BUILD GYM B2 layout field (iso)
B2_BOUNDS = (-64, -64, 64, 64)           # 128 x 128 m = 2 x 2 zones
ORES = (("ore1", -40, 40), ("ore2", 40, 40), ("ore3", -40, -40), ("ore4", 40, -40))


def b2():
    L, (x0, y0, x1, y1) = [], B2_BOUNDS
    L.append(box("Floor", 0, 0, x1 - x0, y1 - y0, 0.1, COL["floor2"], z0=-0.1))
    L.append({"t": "grid", "name": "Grid", "b": B2_BOUNDS, "step": 1, "bold": 8})
    L.append({"t": "kerb", "name": "Kerb", "b": B2_BOUNDS, "h": 0.3})
    L.append(box("PlayerPad", 0, 0, 4, 4, 0.12, COL["pad"]))
    L.append(pt("SP_Player", 0, 0))
    for i, (c, x, y) in enumerate(ORES):
        L.append(box("OrePatch_%d" % (i + 1), x, y, 12, 12, 0.08, COL[c]))
        L.append(pt("MK_Ore_%d" % (i + 1), x, y, 0, "12 x 12 ore patch %d (Coder picks the kind)" % (i + 1)))
    return L


MAPS = {"Fight": (fight, F_BOUNDS), "B1": (b1, B1_BOUNDS), "B2": (b2, B2_BOUNDS)}
