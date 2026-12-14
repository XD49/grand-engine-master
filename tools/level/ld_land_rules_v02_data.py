"""LAND-RULES-2 data: the list (Part A) and the sub-biome rules (Part B).

Sub-biome codes:
  R river and ice edge, W wet flats and ponds, B burned forest, S unburned spruce island,
  O open bog / meadow, V valley side and scree, G ravine / side creek.
src: "study" = on the REF-2 board (start_valley_v01), "add" = my addition, "guess" = people traces, my guess.
"""

SUBS = {
    "R": "River and ice edge",
    "W": "Wet flats and ponds",
    "B": "Burned forest",
    "S": "Unburned spruce island",
    "O": "Open bog and meadow",
    "V": "Valley side and scree",
    "G": "Ravine and side creek",
}

# (group, name, looks in snow, subs, common, size, reads from in 38 m fog, src, icon)
ROWS = [
    # ---- ground shapes and water
    ("Ground and water", "Main river (frozen)", "A winding flat white ribbon through the trees, banks 1-2 m high", "R", "one per valley", "10-25 m wide", "38 m: the long gap in the trees", "study", "river"),
    ("Ground and water", "Open lead", "Dark open water on a fast stretch, steaming, ice ledges on both sides", "R", "scattered: 1 per 150 m of river", "2-10 m", "30 m: dark, with steam", "study", "lead"),
    ("Ground and water", "Shelf ice", "Ice ledges along the banks, thin and grey near the open water", "R", "everywhere beside open water", "1-3 m wide", "10 m", "study", "shelf"),
    ("Ground and water", "Gravel bar", "Low snowy humps on the inside of a bend, grey stones poking through", "R", "one per bend", "20-60 m long", "20 m", "study", "gravel"),
    ("Ground and water", "Cut bank", "A steep 2-4 m earth wall on the outside of a bend, roots hanging, snow lip on top", "R", "one per bend", "20-80 m long", "30 m: a dark band", "add", "cutbank"),
    ("Ground and water", "Log jam", "Whole trunks with root balls piled across the channel, capped with snow", "R", "rare: 1-2 per km", "10-30 m", "38 m", "study", "logjam"),
    ("Ground and water", "Driftwood line", "Grey sticks frozen into the edge ice, rime on them", "R W", "scattered", "5-20 m", "15 m", "study", "drift"),
    ("Ground and water", "The big pond (spawn)", "Flat grey ice with grass tufts frozen in, snow at the edges; the lowest point", "W", "one per valley", "40-70 m", "38 m: a flat open gap", "study", "pond"),
    ("Ground and water", "Oxbow pond", "A crescent of flat ice: an old river loop that was cut off", "W", "scattered: 1-3 per km", "30-80 m long", "30 m", "add", "oxbow"),
    ("Ground and water", "Beaver dam and pond", "A line of sticks and mud across a creek, flat ice behind, drowned dead trees", "W G", "one per valley", "10-40 m", "25 m", "study", "dam"),
    ("Ground and water", "Beaver lodge", "A snow dome of sticks out in the beaver pond, a small steam hole on top", "W", "rare: with the dam", "4-6 m", "25 m", "study", "lodge"),
    ("Ground and water", "Spring that never freezes", "A small dark steaming pool, green moss round it, thick rime on everything", "G V", "rare: 1-2 per valley", "2-5 m", "20 m: the steam", "add", "spring"),
    ("Ground and water", "Overflow ice", "Layered blue-white ice sheets spread over a creek mouth, slippery", "G R", "rare: at creek mouths", "20-100 m", "25 m", "add", "aufeis"),
    ("Ground and water", "Frost mound", "A round hump of earth and ice with cracks across the top", "O", "rare: 1-3 per bog", "3-10 m, 1-3 m high", "20 m", "add", "mound"),
    ("Ground and water", "Bog pool", "Small round flat ice patches between snow lumps", "O", "scattered", "3-15 m", "10 m", "study", "bogpool"),
    ("Ground and water", "Tussock field", "Knee-high snow lumps in rows, slow and tiring to cross", "O W", "everywhere in the bog", "20-100 m patches", "5 m", "add", "tussock"),
    ("Ground and water", "Erratic boulder", "One huge lone rock with a snow cap, nothing else round it", "O B", "rare: 2-4 per km", "3-8 m", "38 m", "study", "erratic"),
    ("Ground and water", "Scree fan", "A cone of jumbled rocks at the wall foot, snow lying between them", "V", "scattered along the wall foot", "30-150 m", "38 m", "study", "scree"),
    ("Ground and water", "Cliff band", "A dark bare rock step in the valley wall, snow only on its ledges", "V", "scattered", "5-40 m high", "38 m", "study", "cliff"),
    ("Ground and water", "Ravine", "A narrow V cut down the wall with a creek in the bottom", "G", "2-4 per km of valley", "10-30 m wide", "20 m: only near its mouth", "add", "ravine"),
    ("Ground and water", "Frozen waterfall", "Blue ice columns where a creek drops over a step, water heard behind", "G", "rare: one per ravine step", "3-20 m", "25 m", "study", "fall"),
    ("Ground and water", "Hanging valley", "A side valley that ends high in the wall, its creek falling out of it", "V", "rare: 0-1 per km", "100 m and more", "only from above the fog", "study", "hanging"),
    # ---- plants
    ("Plants", "Burned standing dead", "Thin black or silver poles with no branches, snow at the foot", "B", "everywhere in the burn", "5-15 m tall", "38 m", "study", "snag"),
    ("Plants", "Fallen-log tangle", "Trunks crossing every way, half under the snow, slow to climb over", "B", "scattered: 1 per 50 m", "5-20 m", "15 m", "study", "tangle"),
    ("Plants", "Burned stump field", "Knee-high charred stumps with snow caps, where the fire burned hottest", "B", "scattered", "20-60 m", "10 m", "add", "stumps"),
    ("Plants", "Live spruce island", "Dark green spruce the fire skipped, branches bent with snow", "S", "scattered: first one 40-70 m out", "30-120 m", "38 m: a dark wall", "study", "island"),
    ("Plants", "Big old spruce", "A tall thick tree with a wide skirt of snow-loaded branches", "S", "rare: 1-3 per island", "20-30 m tall", "38 m", "study", "bigtree"),
    ("Plants", "Tree well", "A deep soft hole in the snow round a live spruce trunk", "S", "under every live spruce", "1-3 m", "3 m: a trap", "add", "well"),
    ("Plants", "Willow thicket", "Dense grey twigs, knee to head high, along the water", "W R", "scattered round water", "5-30 m", "20 m", "add", "willow"),
    ("Plants", "Birch stand", "White trunks with peeling bark, growing back at the edge of the burn", "B S", "scattered at burn edges", "10-40 m", "25 m", "study", "birch"),
    ("Plants", "Stunted bog pine", "Low crooked pines leaning every way, far apart", "O", "scattered: 1 per 20-40 m", "2-5 m tall", "30 m", "study", "bogpine"),
    ("Plants", "Rime-ghost spruce", "Spruce up the wall plastered by rime into white figures", "V", "scattered high on the wall", "3-8 m", "20 m: white on white", "study", "ghost"),
    ("Plants", "Krummholz", "Trees bent flat by wind at the tree line, like a hedge", "V", "scattered at the tree line", "1-2 m high", "15 m", "study", "krumm"),
    ("Plants", "Tinder fungus", "A grey hoof on a birch trunk; holds an ember", "S B", "rare: on old birch", "0.2 m", "3 m", "study", "fungus"),
    ("Plants", "Berry patch", "Red dots where the snow is thin: lingonberry on the ground, rowan on a tree", "S B", "scattered at forest edges", "1-5 m", "5 m: the red shows", "study", "berry"),
    # ---- animal traces
    ("Animal traces", "Beaver-chewed stumps", "Trunks chewed to an hourglass or a point, chips on the snow", "W G", "scattered near beaver water", "0.3 m", "8 m", "study", "chewed"),
    ("Animal traces", "Wolf trail", "One line of deep prints along the river or a ridge: a whole pack in one track", "R O", "scattered", "long lines", "10 m", "study", "wolf"),
    ("Animal traces", "Fox track", "A neat single line of small prints across the open", "O W", "scattered", "long lines", "8 m", "study", "fox"),
    ("Animal traces", "Moose browse and beds", "Snapped willow tops and big oval melted beds in the snow", "W R", "rare", "2-3 m", "8 m", "add", "moose"),
    ("Animal traces", "Squirrel midden", "A dark heap of spruce-cone scales at the foot of a big tree", "S", "scattered: at big trees", "1-3 m", "6 m", "add", "midden"),
    ("Animal traces", "Ravens at a carcass", "Bones, stained snow, black birds lifting off", "R O", "rare: 0-1 per valley", "3-6 m", "30 m: birds and calls", "add", "raven"),
    # ---- people (guess, few and plain)
    ("People (my guess)", "Stone cairn", "A waist-high pile of stones on a rise", "V O", "rare: 1-2 per valley", "1-1.5 m", "20 m", "guess", "cairn"),
    ("People (my guess)", "Old axe-cut stumps", "Flat-cut grey stumps, not burned, near water", "S", "rare: near the hut", "0.5 m", "5 m", "guess", "axe"),
    ("People (my guess)", "Collapsed hut", "Fallen log walls, roof sagging under snow, a rusty stovepipe", "S", "one per valley at most", "4 x 5 m", "25 m", "guess", "hut"),
    # ---- weather
    ("Weather-made", "Snowdrift", "Long smooth ridges on the downwind side of anything", "all", "everywhere, downwind", "2-30 m", "10 m", "add", "snowdrift"),
    ("Weather-made", "Wind-scoured ice", "Bare grey-blue ice on open river and pond stretches, slippery and fast", "R W", "scattered on open ice", "20-200 m", "20 m", "add", "scour"),
    ("Weather-made", "Cornice", "A snow lip hanging over the downwind edge of the wall top", "V", "scattered along the top", "5-50 m", "from below, 30 m", "add", "cornice"),
    ("Weather-made", "Wind ridges", "Hard rippled snow on open flats, crunchy underfoot", "O", "everywhere in the open", "patches", "5 m", "add", "ridges"),
    ("Weather-made", "Avalanche track", "A clean stripe down the wall with no trees, a heap of snow and wood at the foot", "V", "rare: 0-2 per km", "20-60 m wide", "38 m", "add", "avalanche"),
    ("Weather-made", "Ice fog", "A low white layer over open water and the pond in deep cold", "R W", "on the coldest days", "fills the floor", "it is the fog", "study", "icefog"),
]

# Part B: 4-6 lines per sub-biome: where, what (density), never, walking, wind
RULES = {
    "R": [
        "Where: along the lowest line of the floor, traced downhill from the top of the valley to the spawn pond; the channel plus 12 m each side.",
        "Holds: river ice; a gravel bar inside and a cut bank outside every bend; an open lead every ~150 m on fast straight stretches; a log jam at 1-2 of the tightest bends per km; driftwood at the edges.",
        "Never: standing trees on the ice, spruce islands, boulder fields.",
        "Walking: the ice is the fastest flat way through the valley, but open leads and thin shelf ice wait on it.",
        "Wind: the open corridor channels the wind along the valley; the coldest strip of the floor.",
    ],
    "W": [
        "Where: round the spawn pond, the oxbows and the beaver pond, up to ~60 m from the water and no more than ~1.5 m above it, slope under 3°.",
        "Holds: the big pond (one, the lowest point); 1-3 oxbows on the old river loops; one beaver dam + lodge where a side creek meets the flat; willow round about a third of each shore; tussocks; chewed stumps.",
        "Never: big trees, boulders, cliffs.",
        "Walking: pond ice is fast; willow and tussocks are slow.",
        "Wind: willows break it at ground level; the ponds themselves are open.",
    ],
    "B": [
        "Where: the default on the dry floor and the lower slopes under 15°.",
        "Holds: thin burned standing dead everywhere (one every 6-10 m); a fallen-log tangle per ~50 m; stump fields where the burn was hottest; birch coming back at the edges.",
        "Near the spawn: only thin dead trees (as approved); the first live big trees stand 40-70 m out in a spruce island.",
        "Never: live spruce outside the islands, willow away from water.",
        "Walking: normal snow; tangles force a way round. Wind: passes through the dead trunks, little shelter.",
    ],
    "S": [
        "Where: patches the fire skipped: wet ground beside water, ravine mouths and the downwind side of rises; 30-120 m across, about one per 150 m of floor.",
        "Spawn rule: none within 35 m of the spawn; the first one 40-70 m out, so 'thin trees near, big trees further' holds on every seed.",
        "Holds: dense live spruce; 1-3 big old spruce; tree wells; squirrel middens; berries and birch with tinder fungus at the edges; the hut (at most one per valley) on an island edge near water.",
        "Never: burned trunks inside, open ponds.",
        "Walking: slow (deep soft snow, tree wells) and darker. Wind: the best shelter in the valley.",
    ],
    "O": [
        "Where: flat (under 5°) poorly drained ground more than ~60 m from the river, usually between the river and the wall foot.",
        "Holds: tussocks everywhere; bog pools; stunted pines one per 20-40 m; 1-3 frost mounds; a rare erratic; fox tracks; wind ridges.",
        "Never: big trees, dense forest, cliffs.",
        "Walking: open, you see to the fog edge; tussocks slow you.",
        "Wind: full wind, the coldest flat ground after the river.",
    ],
    "V": [
        "Where: slopes over 15°, or more than ~25 m above the floor beside it.",
        "Holds: scree fans under cliff bands; cliff bands where it is over 35°; rime-ghost spruce and krummholz higher up; a cornice on the downwind top edge; 0-2 avalanche tracks per km; a rare cairn (guess).",
        "Never: ponds or willow; a spring only at the foot.",
        "Walking: slope costs; scree is slow and loud.",
        "Wind: grows with height; deep drifts on the downwind side.",
    ],
    "G": [
        "Where: where a side creek cuts down the wall to the river, 2-4 per km of valley, 10-30 m wide.",
        "Holds: a frozen creek; a frozen waterfall at each step; overflow ice where it spills onto the floor; a rare spring that never freezes; spruce in the bottom; the beaver dam where it meets the flat.",
        "Never: open flat ground.",
        "Walking: a sheltered but steep and icy way up the wall.",
        "Wind: almost none inside.",
    ],
}

BEAT_NOTE = ("Where the beat could hook in later: the landmarks above are placed by the biome and do not count as beat places. "
             "A beat layer could place only the small finds, and do it inside each sub-biome's own spawn rule "
             "(for example, in the burned forest: one find about every beat along the ways between the spawn, the first spruce island "
             "and the river). Then the beat adds rhythm without moving the land.")
