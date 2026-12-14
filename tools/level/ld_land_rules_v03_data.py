"""LAND-RULES-3 data: v02 list + the director's first set of ten + the burned-forest patch rule."""
from ld_land_rules_v02_data import SUBS, ROWS as ROWS_V2, RULES as RULES_V2

# icon kinds of the ten things agreed for the first build (director, 15 Dec)
FIRST = {"river", "lead", "gravel", "logjam", "tangle", "stumps", "island", "willow", "erratic", "snowdrift"}

ROWS = []
for r in ROWS_V2:
    r = list(r)
    if r[8] == "snag":
        r[2] = "Black or silver poles with no branches, in patches: dense stands, thin stands, lines along wet ground"
        r[4] = "everywhere in the burn, in patches"
    elif r[8] == "tangle":
        r[1] = "Fallen-log tangle (blowdown strip)"
        r[2] = "A strip of fallen trunks all lying one way, with the wind, half under the snow"
        r[4] = "scattered: one strip about every 110 m"
        r[5] = "strips 30-60 m long, 8-12 m wide"
    elif r[8] == "stumps":
        r[1] = "Stump field (open burn gap)"
        r[2] = "An open gap with only knee-high charred stumps, where the fire burned hottest"
        r[4] = "about 20 % of the burn"
        r[5] = "gaps 20-60 m"
    ROWS.append(tuple(r))

RULES = dict(RULES_V2)
RULES["B"] = [
    "Where: the default on the dry floor and the lower slopes under 15°.",
    "Patches (start values, my guess): dense stands 40 % (trunks 3-6 m apart), thin stands 40 % (10-20 m apart), "
    "open burn gaps 20 % (stumps only, where it burned hottest); patches 30-80 m across with soft edges.",
    "Lines of dead trees 5-9 m from wet ground: along creeks and round the pond, oxbow and beaver-pond shores.",
    "Blowdown: strips of fallen logs 30-60 m long and 8-12 m wide, every log lying with the wind (±10°), about 110 m apart.",
    "Near the spawn: thin dead trees 8-28 m out (about one every 6 m), none inside 8 m; the first big live trees 40-70 m out in a spruce island.",
    "Never: live spruce outside the islands. Walking: dense stands slow and dark, gaps open and windy, blowdown forces a way round.",
]
