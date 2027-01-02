using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // The look defaults below are the director's own panel values of 12-20 ("as placeholder").
    // WORLD-CW-1 (Lead 12-20): a first crash site and a first Watcher in the one world, behind ONE switch (on). Off = nothing
    // is made, nothing is changed. The asset lives in CrashWatch/Resources/CrashWatch/CrashWatchSettings.asset.
    public sealed class CrashWatchSettings : ScriptableObject
    {
        [Tooltip("THE switch. Off (default): the world is as before, nothing of this is made")] public bool on = false;

        [Header("The start")]
        [Tooltip("The clock at the start, 24 h face (20 = fully dark). Only with the switch on")] [Range(0f, 24f)] public float startHour = 20f;

        [Header("The crash site (LD grey box CrashSite_v02)")]
        public bool crashOn = true;
        [Tooltip("CRASH-REBUILD-1, the one switch. Off (default): the crash site as it has been played. On: the rebuilt crash: the land cut by the layout, Art's hauler pieces laid from it")] public bool crashRebuild = false;
        [Tooltip("The site's turn about the spawn, degrees. -1 = try every 15 degrees and take the flattest")] public float crashYawDeg = -1f;
        [Tooltip("How many of the model's fire points burn (PT_Fire_01..08)")] [Range(0, 8)] public int fires = 8;
        [Tooltip("WORLD-CW-6: how many of them are big log fires that last to the morning (the first one, the last one and others spread between)")] [Range(0, 8)] public int bigFires = 3;
        [Tooltip("WORLD-CW-6: the other fires are thinner wood. Each one's flames die at about this clock hour (in order along the fire points; reused if there are more fires than hours). Wind burns wood faster, so a windy night is earlier")] public float[] smallOutHours = { 22f, 23.5f, 1f, 2.5f, 4.5f };
        [Tooltip("WORLD-CW-6: a trim on those hours (1 = the wood fire's own burn rule; above 1 = thicker wood, later)")] [Range(0.5f, 2f)] public float smallBurnTrim = 1.06f; // CW-18: 1.06, so no fire ends more than 20 game minutes early on seeds 1-3 (the hour hold catches the late side)
        [Tooltip("Hull parts sink this far into the snow, m")] public float hullSinkM = 0.25f;
        [Tooltip("Each hull leans with the ground under it, at most this many degrees (0 = level, as before 12-24)")] [Range(0f, 30f)] public float hullTiltMaxDeg = 28f;
        [Tooltip("More sink for the hold / the nose / the tail, m (their floors sit at different heights in the model)")] public Vector3 hullMoreSinkM = Vector3.zero;
        [Tooltip("The Lead 12-24: each end of a hull's floor lies this far under the snow outside, m (0 = no fitting). The hull pitches along its length and sinks until it does")] [Range(0f, 0.3f)] public float hullEndUnderM = 0.2f;
        [Tooltip("The most a hull pitches in one fitting pass, degrees")] [Range(0f, 20f)] public float hullFitMaxDeg = 12f;
        [Tooltip("ART-BANK-1: the snow banks and hull-end wedges take the ground's own snow material and keep the model's faces")] public bool banksAsSnow = true;
        [Tooltip("Every snow bank and wedge is solid (off: only the parts named in solidParts)")] public bool banksSolid = true;
        [Tooltip("WORLD-CW-6: the hull parts stop the wind for the game's own shelter rays (as a built wall does: SnowRig.ExtraWalls, share 1)")] public bool hullShelter = true;

        [Header("WORLD-CW-11: the hull night (director 12-22: the hull + fire night asks for 5-6 wood trips)")]
        [Tooltip("On: a small fire of thin wreck wood burns in the hull's nose, a pile of the same wood lies a short walk off, and no log fire or loose dead wood lies near the hull")] public bool hullNight = true;
        [Tooltip("NIGHT-FIX-1 (director 12-27): he wakes at his place in the hull by the hull fire, and the plan's wake fire (below) is not laid: one fire at the start, in the hull's lee. Off: he wakes at the old spot by the wake fire")] public bool wakeAtHull = true;
        [Tooltip("NIGHT-FIX-1: the crash fire that is not laid when he wakes at the hull")] public string wakeFireName = "F1";
        [Tooltip("NIGHT-FIX-1 (director 12-27): the starting zone has a lower night wind as the standard; the other zones keep the world's night wind")] public bool startZoneOn = true;
        [Tooltip("NIGHT-FIX-1: the starting zone reaches this far from the crash, m (flat), and over this many metres more its wind rises to the world's (Lead stand-in, director tunes: the game's land has no zones of its own yet)")] public float startZoneM = 400f, startZoneEdgeM = 200f;
        [Tooltip("PLAY-FIX-1 (5): dead trees round his hull place, by rule and seed (the sheet's zone.start.trees_* rows; Lead stand-ins, director tunes): how many, from and to how far, m; how many of them within the near distance, m")] public float hullTreesN = 12f, hullTreeMinM = 8f, hullTreeMaxM = 40f, hullTreesNearN = 3f, hullTreesNearM = 15f;
        [Tooltip("PLAY-FIX-1 (5): sticks and logs lying round his hull place (the sheet's zone.start.lying_* rows): how many, from and to how far, m")] public float hullLyingN = 8f, hullLyingMinM = 4f, hullLyingMaxM = 15f;
        [Tooltip("NIGHT-FIX-1: the night wind in the starting zone, m/s (the sheet's zone.start.wind_night_ms; Lead stand-in, director tunes). Never above the world's night wind")] public float startZoneNightWindMs = 2f;
        [Tooltip("SLEEPER-FIX-1 (director 12-24): the camp's rock bank upwind of the start fire does not stand in the crash world")] public bool startBankOff = true;
        [Tooltip("ONE-WORLD-1 (Lead 12-25, the office sweep): the old PULL-1 test's boulder maze by the camp is not laid in the crash world (it stood in and against the wreck)")] public bool startMazeOff = true;
        [Tooltip("The wreck wood: thickness cm / length m. Over the one-hand length (1 m) it is hauled one piece a trip")] public float wreckWoodCm = 1.8f;
        public float wreckWoodLenM = 1.1f;
        [Tooltip("PLAY-FIX-6 (director 12-28: longer fires, by start wood only, never burn speed). On: the hull fire's lit wood is thick enough to flame hullFireFlameH game hours untended; the crash fire named nearFireName flames nearFireFlameH hours; the other crash fires end at hours spread evenly from firesFlameMinH to firesFlameMaxH after the start, which fire gets which by the seed. Sheet rows zone.start.*_flame_h (Lead stand-ins; director tunes). 1 game hour = 50 s of play in a 10 min night")] public bool longFires = true;
        public float hullFireFlameH = 9f, nearFireFlameH = 8f, firesFlameMinH = 6f, firesFlameMaxH = 11f; public string nearFireName = "F6";
        [Tooltip("How many pieces burn at the hull-side fire at the start")] [Range(1, 6)] public int hullFireLit = 2;
        [Tooltip("How many cold pieces lie in the pile")] [Range(0, 30)] public int pilePieces = 8;
        [Tooltip("The pile lies at the site's fire point nearest the hull fire if that is within this, m; else this far from it towards that point")] public float pileMaxM = 7.5f;
        [Tooltip("The pile never lies nearer the hull fire than this, m (outside the fire's warm pool: the walk for a piece is a walk in the cold; seed 3 had it at 4.1 m, in the warmth)")] public float pileMinM = 6f;
        [Tooltip("WORLD-CW-12: the hull fire lies only where the floor under it (0.5 m round) and the step down to his place are within this, m; if no such spot, the most level one")] public float fireFloorTiltM = 0.04f;
        [Tooltip("WORLD-CW-12: his way out of the hull (the straight line from his place toward the pile) passes at least this far from the hull fire's middle, m: the fire never lies between him and the way out")] public float fireClearOfWayM = 1.1f;
        [Tooltip("The axe (story v5, director 12-19): the Loop's own axe lies on the snow within this of where he wakes, in his first view; 0 = no axe laid, m")] public float axeWithinM = 3f;
        [Tooltip("The site's own fires within this of the hull fire are not laid (no logs to carry over), m")] public float noLogsWithinM = 3f;
        [Tooltip("The world's loose dead wood within this of the hull fire is taken away as it appears (never wood he has touched), m")] public float noLooseWoodM = 25f;
        [Tooltip("WORLD-CW-13a: no tree he can fell stands within this of the wake spot, any crash fire point or the hull fire, m; a charred stump, snag or flattened trunk stands in its place (0 = off). 90 m: in the evening's cold (about -15 felt) a run there and back with the felling costs the whole warmth bar")] public float noTreeM = 90f;
        [Tooltip("WORLD-CW-13a: within this of the line from the wake spot to the hull fire only low stumps stand (the clear sight line to the nose), m")] public float sightLineM = 6f;

        [Header("The Watcher (Art grey box Watcher_v04)")]
        public bool watcherOn = true;
        [Tooltip("The seated figure, feet to head top, m (try 300, 600, 1000)")] [Range(100f, 1200f)] public float heightM = 1000f;
        [Tooltip("The highest ground within this far of the spawn is its mountain, m")] public float searchRadiusM = 4000f;
        [Tooltip("Its seat lies this share of its height below the peak (the concept: 0.965, the head just clears the top)")] [Range(0.2f, 1.2f)] public float seatDrop = 0.965f;
        [Tooltip("Also show the concept's own mountain (Art's stand-in seat and backrest), scaled with the figure")] public bool artSeat = false;
        [Tooltip("My own coarse far land out to the mountain (the game's far land stops at 1 km): cell size, m")] public float farCellM = 64f;
        [Tooltip("The camera's far clip while this is on, m")] public float farClipM = 7000f;
        [Tooltip("The body obeys the world's own fog (it is hidden by the weather). This is an EXTRA share that cuts through it by day / at night: 0 = the fog's own rule")] [Range(0f, 1f)] public float bodyShowFog = 0.01f;
        [Range(0f, 1f)] public float bodyShowNight = 0f;
        [Tooltip("My far land shows this share of the body's extra share")] [Range(0f, 1f)] public float landShowMul = 0.6f;
        public Color bodyColour = new Color(0.34f, 0.35f, 0.37f), haloColour = new Color(0.5f, 0.51f, 0.53f);
        [Header("The eye")]
        public Color eyeColour = new Color(0.86f, 0.93f, 1f);
        [Tooltip("The glow is this many eye widths across")] public float eyeGlowMul = 6f;
        [Tooltip("The glow is never smaller than this on screen, degrees")] public float eyeMinDeg = 0.35f;
        [Tooltip("Glow strength by day / at night")] public float eyeDay = 0.3f, eyeNight = 0.65f;
        [Header("The gaze beam (always seen; one ribbon, no light)")]
        public bool beamOn = true;
        public Color beamColour = new Color(0.86f, 0.93f, 1f);
        [Tooltip("The shaft runs from the eye to where it meets the ground; never longer than this, m")] public float beamLengthM = 6000f;
        [Tooltip("The glow where it lands: strength against the beam (0 = none) / size against the end width")] [Range(0f, 3f)] public float beamLandGlow = 1f;
        public float beamLandSizeMul = 2.2f;
        [Tooltip("Width at the eye / at its far end, m")] public float beamWidthM = 80f;
        public float beamEndWidthM = 160f;
        [Tooltip("Never thinner than this on screen, degrees")] public float beamMinDeg = 0.12f;
        [Tooltip("Brightness by day / at night")] [Range(0f, 2f)] public float beamDay = 0.25f;
        [Range(0f, 2f)] public float beamNight = 0.1f;
        [Tooltip("The search: it swings this far to each side of the line to the spawn, degrees")] public float beamSweepDeg = 38f;
        [Tooltip("One full swing there and back, s")] public float beamSweepS = 50f;
        [Tooltip("Its reach along the ground swings by this share, slower than the side swing")] [Range(0f, 0.6f)] public float beamReachSwing = 0.3f;
        // ---------------- WORLD-CW-18: the crash fires as heat stops, and what the wreck holds ----------------
        [System.Serializable] public class CrashFire { public string name; [Tooltip("Plan metres from the wake spot (east, north)")] public Vector2 at; [Tooltip("Its flames die at about this clock hour (24 = midnight)")] public float outHour; [Tooltip("The plan's size, 0 to 1: more pieces, a wider warm ring")] [Range(0f, 1f)] public float size; }
        public enum FindModel { CrewSlumped, CrewSide, LockerStanding, LockerDown, KitBag, AmmoCase }
        [System.Serializable] public class Find { public string name; public FindModel model; [Tooltip("Plan metres from the wake spot (east, north)")] public Vector2 at; [Tooltip("What it holds, in words: coat, tin, matches x2, cloth, flare, blanket, magazine, powder tin. Empty = nothing")] public string holds; }
        [Tooltip("WORLD-CW-18 (director 12-22): the crash fires are the Level Designer's heat stops, each with its own hour; no log fire lasts the night. Off: the model's eight fire points with three big log fires, as before CW-18")] public bool planFires = true;
        [Tooltip("The crash fires (LD-CRASH-3 update 6): place, the hour its flames die, size")]
        public CrashFire[] crashFires =
        {
            new CrashFire { name = "F1", at = new Vector2(2f, -1.8f), outHour = 23.5f, size = 0.4f },      // his wake fire: small but steady
            new CrashFire { name = "F3", at = new Vector2(13.5f, -27.4f), outHour = 22f, size = 0.8f },    // torn engine
            new CrashFire { name = "F4", at = new Vector2(25f, -16.5f), outHour = 23f, size = 0.9f },      // wing fuel
            new CrashFire { name = "F5", at = new Vector2(19.02f, -31.61f), outHour = 22.5f, size = 0.7f },// tail break
            new CrashFire { name = "F6", at = new Vector2(15f, 20f), outHour = 23.75f, size = 0.6f },      // fuel drums on the line to the nose
            new CrashFire { name = "F7", at = new Vector2(24.24f, 27.77f), outHour = 24f, size = 0.7f },   // nose break
            new CrashFire { name = "F8", at = new Vector2(17f, -95f), outHour = 21.5f, size = 0.5f },      // impact scar
            new CrashFire { name = "F9", at = new Vector2(-25f, -12.5f), outHour = 21.75f, size = 0.6f },  // ramp crates
            new CrashFire { name = "F10", at = new Vector2(52f, -2f), outHour = 22.25f, size = 0.6f },     // right engine
        };
        [Tooltip("A crash fire has this many pieces plus this many times its size (size 0.4 = 4, 0.9 = 7)")] public float firePiecesBase = 2f, firePiecesPerSize = 6f;
        [Tooltip("The pile of wreck wood never lies nearer a burning crash fire than this, m (it is turned about the hull fire until it is clear)")] public float pileFromFireM = 4f;
        [Tooltip("A crash fire's hour holds: this many game minutes past its hour, what still flames of the wood it was laid with goes to embers. Below 0 = off (the wood fire's own rule alone)")] public float fireLateMin = 10f;
        [Tooltip("CW-19: a piece set down on a fire at the crash lies across its hot wood and stays there (off: the hand lets it fall beside the wood, and on the sloped hull floor it rolls away)")] public bool feedLays = true;
        [Tooltip("... when the crosshair is this near hot wood, m (further off he is only putting it down near the fire)")] public float feedOnM = 0.8f;
        [Tooltip("... or when he looks at it: the crosshair's line passes this near hot wood, m (a hump of the sloped floor in between can hold the crosshair's point short of the fire)")] public float feedLookM = 0.4f;
        [Tooltip("FREE-WOOD-1 (the director 12-28): wood he lets go over or near a fire stays a free body: it drops and rolls by physics, nothing places, turns, eases or holds it (off: CW-19's placing as of FEED-LAG-2)")] public bool freeFedWood = true;
        [Tooltip("FREE-WOOD-2 (the director 12-28): the hull fire's start wood is laid on the floor he sees and then left free, not held in place as it burns down (off: CW-19's hold)")] public bool freeStartWood = true;
        [Tooltip("FEED-LAG-2 (c): a fed piece is eased from his hand to its resting place over this long, s (0 = set there at once, as before)")] public float feedEaseS = 0.2f;
        [Tooltip("CW-20: a piece lying against embers that has not caught after this, s: the game says so (fresh dry wood on an ember catches within about 40 s)")] public float noCatchSayS = 45f;
        [Tooltip("WORLD-CW-18: model parts whose names start like this are made solid, so he can stand on them (the Level Designer's two fight spots: the bench stack by the hold, the snow bank at the nose). The other banks and markers stay walk-through")] public string[] solidParts = { "MRK_Bench_", "BERM_NoseBank" };
        [Tooltip("The axe never lies nearer a crash fire than this, m")] public float axeFromFireM = 1.5f;
        [Tooltip("CRAFT-SLICE-1 (the Lead 12-28): the first crafting slice. Off = the play build as before it (the bench ghost by cloth, F on it). Off by default (TRUNK-MERGE-1); the director's switch craft.slice")] public bool craftOn = false;
        [Tooltip("CRAFT-SLICE-1, warm clothes: metal beside the cloth (the cloth is clothes.cloth). STAND-IN")] public int craftClothesMetal = 2;
        [Tooltip("CRAFT-SLICE-1 (the Lead 12-28): he builds the bench only within this many metres of its reserved spot. STAND-IN")] public float craftBenchBuildM = 5f;
        [Tooltip("CRAFT-SLICE-1, ammo: powder and metal in, rounds out (whole magazines of the rifle's size)")] public int craftAmmoPowder = 1, craftAmmoMetal = 1, craftAmmoRounds = 45;
        [Tooltip("CRAFT-SLICE-1 STAND-IN (not answered): materials lying within this of the bench count as well as the pack, m. 0 = the pack only")] public float craftNearBenchM = 5f;
        [Tooltip("CRAFT-SLICE-1 STAND-IN (not answered): by hand, without the bench, only the axe and the bench are made. Off = the list opens anywhere from the pack (not built)")] public bool craftHandAxeBenchOnly = true;
        [Tooltip("CRAFT-SLICE-1: small scrap lying round the wreck (pieces), big scrap (plates), what one plate breaks into (pieces), axe strikes a plate takes")] public int craftMetalSmallN = 16, craftMetalBigN = 4, craftMetalBigGives = 3, craftMetalBigStrikes = 3;
        [Tooltip("CRAFT-SLICE-1: loose cloth and powder tins lying at the wreck (pieces each); the scrap lies within this of the hull's middle, m; a held F takes all within this, m")] public int craftLooseClothN = 3, craftLoosePowderN = 2; public float craftFieldM = 38f, craftGatherM = 3f;
        [Tooltip("THE search switch. Off: nothing at the crash can be searched (the ammo cases stay)")] public bool searchOn = true;
        [Tooltip("Hold F this long to search, s (the frozen soldier's time) / within this, m / aimed within this, degrees")] public float searchHoldS = 1.5f; public float searchReachM = 2f, searchAimDeg = 30f;
        [Tooltip("A thing to search is never laid nearer a fire, his place in the hull or the pile than this, m / the model's own orange marker within this of one is put away, m")] public float findClearM = 1.5f, findHidesMarkerM = 2f;
        [Tooltip("CW-20: this many injectors lie in the wreck, each on a crewman the seed picks")] public int wreckInjectors = 1;
        [Tooltip("CW-20: the frozen soldiers: this share of them has an injector / a ration bar as well as the cloth (which ones: the seed)")] [Range(0f, 1f)] public float soldierInjector = 0.125f; [Range(0f, 1f)] public float soldierBar = 0.25f;
        [Tooltip("CW-20: he carries at most this many injectors; one more stays where it lies")] public int injectorsMost = 2;
        [Tooltip("CW-20: a dead man's coat is put on at once: feels-like + this, deg C. Not on top of the made clothes. Lost on death")] public float coatC = 3f;
        [Tooltip("THE TABLE (director's choice = an edit here): every place at the crash that holds something. Stand-in contents after the Systems proposal SYS-WRECK-1 (not decided). What a thing DOES is not built: it only enters the pack")]
        public Find[] finds =
        {
            new Find { name = "seat row: crewman", model = FindModel.CrewSlumped, at = new Vector2(4.2f, -5.9f), holds = "coat" },
            new Find { name = "hold: crewman 1", model = FindModel.CrewSide, at = new Vector2(13.5f, 2f), holds = "tin" },
            new Find { name = "hold: crewman 2", model = FindModel.CrewSlumped, at = new Vector2(16.5f, 3f), holds = "matches x2, cloth" },
            new Find { name = "nose: radio operator", model = FindModel.CrewSlumped, at = new Vector2(19.5f, 37.5f), holds = "flare" },
            new Find { name = "nose: pilot", model = FindModel.CrewSide, at = new Vector2(22f, 36.5f), holds = "tin, cloth" },
            new Find { name = "under the wing: crewman", model = FindModel.CrewSide, at = new Vector2(31f, -8f), holds = "cloth" },
            new Find { name = "by the engine: crewman", model = FindModel.CrewSlumped, at = new Vector2(8.3f, -32.5f), holds = "cloth" },
            new Find { name = "galley: locker", model = FindModel.LockerDown, at = new Vector2(-7f, -34.5f), holds = "blanket" },
            new Find { name = "the hold", model = FindModel.AmmoCase, at = new Vector2(17.5f, 6.5f), holds = "magazine, powder tin" },
            new Find { name = "the tail", model = FindModel.AmmoCase, at = new Vector2(15.6f, -43.2f), holds = "magazine, powder tin" },
            new Find { name = "thrown, north-east", model = FindModel.AmmoCase, at = new Vector2(40f, 24f), holds = "magazine, powder tin" },
            new Find { name = "thrown, south-west", model = FindModel.AmmoCase, at = new Vector2(-22f, -37f), holds = "magazine, powder tin" },
            new Find { name = "thrown, east", model = FindModel.AmmoCase, at = new Vector2(61f, -12f), holds = "magazine, powder tin" },
        };

        [Header("WORLD-CW-17: the first patrol (director 12-22): the rifle, the ammo, a small patrol. Start values; the balance is the director's")]
        [Tooltip("THE CW-17 switch. Off: no rifle, no ammo cases, no patrol (the crash start as it was before CW-17)")] public bool patrolOn = true;
        [Tooltip("The first patrol comes this long after he takes the axe, s ...")] public float patrolAfterAxeS = 45f;
        [Tooltip("... or this long after he wakes, s, whichever comes first")] public float patrolAfterWakeS = 75f;
        [Tooltip("The first patrol: how many (3 to 5)")] [Range(1, 12)] public int patrolN = 3;
        [Tooltip("ROLLER-1: how many rollers come in a night visit, with roller.on")] [Range(1, 24)] public int rollersN = 4; /// <summary>How many a visit brings now</summary>
        public int VisitN => GE.Survival.Swarm.SwarmRig.RollerOn ? rollersN : patrolN;
        [Tooltip("Each one's health (the rifle takes 10 a body shot; an eye shot always kills)")] public float patrolHp = 20f;
        [Tooltip("A bite takes this much health, once per this long, s")] public float patrolBiteHurt = 8f; public float patrolBiteEveryS = 1.1f;
        [Tooltip("They go for him within this, m; farther off they head for the strongest crash fire")] public float patrolReachM = 25f;
        [Tooltip("They appear this far back along the Level Designer's route A (from the north-east, past F7 and F6), m")] public float patrolSpawnM = 60f;
        [Tooltip("Heard as they appear: Sound's wave cue (the legs) from their bearing, this loud (0 = off)")] [Range(0f, 1f)] public float patrolCueVol = 0.9f;
        [Tooltip("Heard as they come: the swarm's own legs are at full loudness with this many (the swarm's own value is 20 near / 25 far, so a patrol of 3 would be nearly silent)")] [Range(1f, 25f)] public float patrolHeardFullAt = 4f;
        [Tooltip("They walk the route's own points (past the fires F7 and F6, so he sees their shapes cross the fire light) before they turn to the strongest fire")] public bool patrolWalksRoute = true;
        [Tooltip("WORLD-CW-18: the near legs sound takes over from the far legs inside this, m. The swarm's own 45 m is also where a placed sound fades to nothing, so the patrol went nearly silent between 45 and 15 m. 18 = the outer edge of the hand-over (the Lead's 12-18 m)")] public float patrolNearLegsM = 18f;
        [Tooltip("Inside that hand-over the near legs are never quieter at his ear than the far legs were at it (so the patrol never gets quieter as it comes). Off = the swarm's own near loudness")] public bool patrolLegsNeverFall = true;
        [Tooltip("WORLD-CW-18: past the route they go for the burning fire nearest him if one burns within this of him, m; else for him")] public float patrolToFireM = 15f;
        [Tooltip("The second, slightly bigger group (its own switch)")] public bool patrol2On = false;
        [Tooltip("The second group: the clock hour it comes (22.5 = 22:30), how many, and its route (0 = A, 1 = B from the east, 2 = C up the skid trail)")] public float patrol2Hour = 22.5f; [Range(1, 20)] public int patrol2N = 7; [Range(0, 2)] public int patrol2Route = 1;
        [Tooltip("Nothing appears from this clock hour on (23.5 = 23:30)")] public float noSpawnAfterHour = 23.5f;
        [Tooltip("At this clock hour the living ones lose him and walk off (24 = midnight)")] public float patrolLeaveHour = 24f;
        [Tooltip("PLAY-FIX-6 (4; director 12-28: more enemies through the night). How many patrol visits in the night, the first one counted (1 = as before). The night from the first visit on is cut into this many equal parts, one visit at the start of each. Each later visit loses him this many game hours after it came. Sheet rows patrol.night_visits, patrol.visit_stay_h (Lead stand-ins; director tunes)")] [Range(1, 12)] public int nightVisits = 3;
        public float visitStayH = 2.5f;
        [Header("OWN-JOB-1 (director 12-28): patrol machines do their own job and attack only on sight. Lead stand-ins; the balance is the director's")]
        [Tooltip("THE OWN-JOB-1 switch. Off: the patrol walks at him as before (within patrolReachM), and leaves by the clock")] public bool ownJobOn = true;
        [Tooltip("Sight: the front cone, deg in all; how far by day, m; at night or in fog, m; fog counts when its share at the day distance is this or more")] public float sightConeDeg = 110f, sightDayM = 35f, sightNightM = 18f; [Range(0f, 1f)] public float sightFogShare = 0.6f;
        [Tooltip("FOREST-SIGHT-1 (patrol.forest_sight): the same two, m, while he stands in the forest")] public float sightForestDayM = 20f, sightForestNightM = 10f;
        [Tooltip("Sight: this much farther, m, while he stands within this of a burning fire, m")] public float sightFireBonusM = 10f, sightFireNearM = 6f;
        [Tooltip("On first sight it stops and turns to him this long, s, then attacks; not seen for this long, s, it goes back to its job; its call this loud")] public float noticeS = 1.5f, loseS = 10f; [Range(0f, 1f)] public float noticeVol = 0.5f;
        [Tooltip("A shot within this of a machine on its job, m: it walks to where the sound came from and looks round this long, s")] public float hearShotM = 60f, lookS = 6f; [Tooltip("Points of interest (the Lead 12-28): how strong each kind is (the stronger wins); a shot: how long it can still be noticed, s; how near they walk to its place, m; the search round it, m; places (least, most); a look round at each, s; the whole search at most, s")] public float fireStrength = 1f, shotStrength = 2f, shotValidS = 10f, shotNearM = 3f, shotSearchM = 15f; [Range(1, 8)] public int shotSearchMin = 3, shotSearchMax = 5; public float shotSearchLookS = 6f, shotVisitS = 60f;
        [Tooltip("The fire watcher (curious, director 12-28): a burning fire within this of them draws them, m; they walk up to this far from it, m, and look at it this long, s")] public float fireSeeM = 60f, fireNearM = 3f, fireLookS = 4f;
        [Tooltip("The fire watcher: then it searches within this of the fire, m; this many places (least, most); a look round at each this long, s; the whole visit at most about this long, s")] public float fireSearchM = 15f; [Range(1, 8)] public int fireSearchMin = 3, fireSearchMax = 5; public float fireSearchLookS = 2.5f, fireVisitS = 55f;
        [Tooltip("The route: how many points round the crash (by seed), between these distances from the wake spot, m")] [Range(2, 8)] public int routePoints = 4; public float routeMinM = 22f, routeMaxM = 48f;
        [Tooltip("A visit appears out of his sight, between these distances from him, m")] public float spawnMinM = 60f, spawnMaxM = 120f;
        [Tooltip("A machine farther than this from him, m, and unseen this long, s, is taken out of the world. None leaves by the clock")] public float removeFarM = 150f, removeUnseenS = 30f;
        [Tooltip("The most patrol machines alive at once (the director 12-28: later visits still bring new ones; a visit brings only what fits). Raid machines are not counted")] public int patrolAliveMax = 6;
        [Header("PATROL-SEARCH-1 (the director 12-30), read with crash.patrol_search on. Coder stand-ins; the balance is the director's")]
        [Tooltip("They circle this far from the thing they search, m; stop and sweep this long, s; the next stop this far round, deg; the one at the hull's mouth stands this far out, m; the search lasts this long with nothing found, s")] public float searchCircleM = 14f, searchStopS = 4f, searchStepDeg = 40f, searchMouthM = 7f, searchForS = 120f; [Tooltip("A machine that is held up on its way to a stop gives that stop up after this long without getting on, s")] public float searchHeldS = 3f; [Tooltip("and in any case after this long on the way, s")] public float searchWalkS = 30f;
        [Tooltip("Their light: how wide, deg; how far it swings each side as they stop, deg; how fast it follows him while they notice, deg/s; its brightness; its ray in the fog")] public float beamDeg = 30f, huntSweepDeg = 50f, beamFollowDegS = 25f, beamBright = 250f, beamHaze = 0.22f;
        [Tooltip("Lit by a fire he is seen from this far in the dark, m, and noticed in this long, s; out of sight the noticing drains from full in this long, s")] public float sightLitM = 30f, noticeLitS = 0.7f, noticeDrainS = 2f; [Tooltip("His own light shows him from this far in the dark, m: the head light that is on; a burning stick in his hand (0 = it does not)")] public float sightLampM = 30f, sightTorchM = 30f;
        [Tooltip("The patrol's far route passes this far from the wreck, m; when a signal comes they are at most this far along it, m; how strong the crash draws them")] public float routeFarM = 110f, routeAlongM = 150f, crashStrength = 1.5f;
        [Tooltip("PATROL-PLAYER-1 (patrol.by_player; the director 1 Jan): how strongly he himself draws them (0 = not at all); a signal draws only with a player this near, m; the nearest building they search after an empty search, m; the patrol is heard once when a machine first comes this near, m")] public float playerStrength = 0.5f, drawReachM = 150f, buildingReachM = 150f, cueAtM = 30f;
        [Tooltip("HULL-SOLID-1: the hull's floor plates near the ground are solid this far down, m (a stick cannot lie under the sheet). Floor = a near-flat HULL_ face within this of the ground, m")] public bool floorFill = false; [Tooltip("HULL-SOLID-1 part 2: a hull floor plate over the ground within plateFloorM of a fire is floor to the wood fire's rest rule (off = the ground alone, as before)")] public float bankOpenNearHullM = 5f; [Tooltip("START-FREEZE (the Lead 12-28): the black start screen also waits for the wreck's heavy start work, the search's extra finds and the sheet's flame check, so those frames are not seen (off = the black lifts as before)")] public bool startBehindBlack = true; [Tooltip("HULL-NIGHT-BUGS-1 A: the top of every low solid of the wreck (hull plates, drift banks, low debris) and of the soot sheets is floor to the wood fire's rest rule everywhere in the crash, and the soot sheets are solid this far over their drawn face, so no piece rests under a drawn face (off = plates within 2.5 m of a fire only, soot not solid, as before)")] public bool solidFloors = true; public float sootSolidOverM = 0.01f; public bool plateFloor = true; public float plateFloorM = 2.5f; public float floorFillDeepM = 0.3f, floorFillOverM = 0.8f;
        [Tooltip("PLAY-FIX-6 (3): the falling snow's flakes die on the first solid they meet, so none is seen under a roof (look only). Off = they fall through everything, as before")] public bool flakesDieOnSolids = true;
        [Tooltip("PLAY-FIX-6 (6; director 12-28: more to loot near the hull). The places to search within findsNearM of his hull place are made this many times as many, by seed, once the wreck stands whole: kit bags, lockers and crewmen under open sky, beside a wreck part where one is near, holding one of findsExtraHolds each. 1 = none added. Sheet rows zone.start.finds_near_m, zone.start.finds_x (Lead stand-ins; director tunes)")] public float findsNearMul = 2f;
        public float findsNearM = 40f; public string[] findsExtraHolds = { "tin", "cloth", "bar", "flare", "cloth, tin", "magazine", "matches x2", "cloth", "bar", "tin" };
        [Tooltip("The swarm's fire role (dragging burning wood off a fire). Off for the first patrol; it cannot yet spare the hull fire and his pile")] public bool patrolFireRole = false;
        [Tooltip("SHEET-LOAD-1: rifle magazines in the full ammo box beside each sleeper (was the const BoxFullMags)")] public int sleeperBoxMags = 10;
        [Tooltip("The rifle's drop beam stops widening past this far from his camera, m (0 = no cap, it widens without end)")] public float dropBeamGrowCapM = 0f;
        [Tooltip("The first rifle's rarity, a row of Tables/rarities.csv: 0 normal (white), 1 rare, 2 special, 3 unique. Its beam and its word take that colour")] public float dropRifleRarity = 0f;
        [Tooltip("How dark the soft edge behind the rifle's beam is by day (none at night), so a white beam reads on white day fog (0 = none)")] [Range(0f, 1f)] public float dropBeamEdge = 0.75f;
        [Tooltip("He wakes with one magazine in the rifle and this many spare")] [Range(0, 6)] public int startSpareMags = 1;
        [Tooltip("A tap of F (or standing at a sleeper's box) tops the pack up to this many magazines and stops; holding F takes more")] [Range(1, 15)] public int spareMagsMax = 6;
        [Tooltip("How many magazines lie in one place of the pack")] [Range(1, 20)] public int magStack = 6;
        [Tooltip("An ammo case is a tap of F within this, m (what it gives: the finds table, the rows with the ammo case model)")] public float ammoReachM = 2f;

        [Header("WORLD-CW-17: day-two trees (Lead 12-22): one thin dead stand he can fell, outside the cleared zone")]
        public bool standOn = true;
        [Tooltip("The stand lies this far from every crash fire and the wake spot, m (min, max)")] public Vector2 standM = new Vector2(100f, 130f);
        [Tooltip("Trees in the stand, and how far apart they stand, m (min, max): lone and thin")] [Range(1, 20)] public int standN = 6; public Vector2 standGapM = new Vector2(8f, 16f);
        [Tooltip("A stand tree: thickness at the butt / the top, cm; height, m (0 = the night scene's own snag sizes)")] public float standButtCm = 0f, standTopCm = 0f, standH = 0f;

        [Header("Cover rocks (ART-ROCK-1): a test placing, one of each of Art's seven")]
        [Tooltip("Lay the seven rocks round the wake spot, a long side to the Watcher")] public bool coverRocks = true;
        [Header("SLEEPER-1: the first sleepers (Lead 12-24)")]
        [Tooltip("Sleepers stand in the crash world (the raider coder's SwarmSleeper, placed from the Level Designer's list)")] public bool sleepersOn = true;
        [Tooltip("How many per world (Lead: three)")] [Range(0, 3)] public int sleeperN = 3;
        [Tooltip("At least this far from the next sleeper and from the crash, m (Level Designer: 150)")] public float sleeperApartM = 150f;
        [Tooltip("The check on the game's ground: rays this long, m; nothing steeper than this, degrees; move the sleeper up to this, m")] public float sleeperRayM = 25f, sleeperRayDeg = 20f, sleeperMoveM = 20f;
        [Tooltip("No water within this of a sleeper, m")] public float sleeperWaterM = 25f;
        [Tooltip("Only when the list has no place left: flat dry ground this far from the crash, m")] public Vector2 sleeperRingM = new Vector2(300f, 600f);
        [Tooltip("Only when the places within sleeperRingM give fewer than sleeperN: the search goes out to this far, m (Lead stand-in 12-31, every seed)")] public float sleeperFarM = 700f;
        [Tooltip("Use the Level Designer's list (Resources/CrashWatch/first_sleepers.txt). Since LD-RAID-GROUND-1 (main f5351c4f8) it is counted on the land the game runs today; off = the rule places them")] public bool sleeperUseList = true;
        [Tooltip("The rule: the straight way from the crash has nothing steeper than this, degrees; sleepers lie at least this many degrees apart as seen from the crash")] public float sleeperWayDeg = 25f, sleeperTurnDeg = 60f;
        [Tooltip("WOOD (Lead 12-24): the land's drawn dead trees within this of a sleeper become trees he can fell, m (0 = off)")] public float sleeperTreesM = 150f;
        [Tooltip("No cover rock within this of a sleeper, m (LD-ROCK-1: room for the raid)")] public float sleeperRockFreeM = 28f;
        [Tooltip("The 20 Dec first raid (Swarm/FirstRaid's start values): thaw s, breaker from this thaw, at most alive, breakers, body health, hunt and bite tickets")] public float sleeperThawS = 120f, sleeperBreakerFrom = 0.75f; public int sleeperMaxAlive = 40, sleeperBreakersMax = 1; public float raidHp = 20f; public int raidHuntTickets = 12, raidBiteTickets = 3;
        [Tooltip("LD-ROCK-1: groups are laid by the Level Designer's rule within this many metres of the wake spot (the rule itself covers the whole map; cells are not streamed yet)")] [Range(150f, 1200f)] public float coverRockRuleM = 500f;
        [Tooltip("LD-ROCK-1: no group within this many metres of the start")] public float coverRockStartM = 100f;
        [Tooltip("LD-ROCK-1 slider: groups stand at least this far apart, m")] public float coverRockSpaceM = 62f;
        [Tooltip("LD-ROCK-1 slider: bare fields: the noise's wavelength, m")] public float coverRockFieldM = 140f;
        [Tooltip("LD-ROCK-1 slider: bare where the noise is over this")] [Range(0f, 1f)] public float coverRockBare = 0.70f;
        [Tooltip("LD-ROCK-1 slider: the shares of Lone rock and Two stones (the rest is Long wall)")] public Vector2 coverRockShares = new Vector2(0.4f, 0.4f);
        [Tooltip("Rocks A to E sink this deep into the snow, m (LD-ROCK-1: 0.2 to 0.4)")] [Range(0f, 0.4f)] public float coverRockSinkM = 0.25f;
        [Tooltip("The two low rocks sink this deep, m (the Lead 12-24: every rock 0.1 to 0.3)")] [Range(0f, 0.3f)] public float coverRockLowSinkM = 0.1f;
        [Tooltip("A rock leans with the ground under it, at most this many degrees")] [Range(0f, 15f)] public float coverRockLeanDeg = 8f;
        [Tooltip("A snow drift at each rock's foot, on the Watcher's side (one of Art's v03 trail banks)")] public bool coverRockDrift = true;
    }
}
