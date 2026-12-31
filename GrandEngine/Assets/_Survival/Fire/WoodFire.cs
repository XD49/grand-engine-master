using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Fire
{
    // FIRE-WOOD-1 (director 12-12: "fire lives on the wood itself, not in a fire place"). Every piece is a row of segments, each with
    // wood left, water, heat (0 cold .. 1 ignition) and a state. A burning segment gives off heat; heat passes to segments near it
    // (touching most, falling off with distance, more upward and downwind); a segment whose heat reaches 1 burns. A "fire" is only
    // burning segments close together (Groups). Burn-down runs on real time x burnSpeed; catching (the heat rising to 1) runs on
    // real time and takes no wood: a piece lands dark, heats, then burns.
    public enum SegState : byte { Cold = 0, Burning = 1, Ember = 2, Ash = 3 }

    public struct WoodSeg
    {
        public Vector3 At;           // the segment's middle, world
        public float Kg, Kg0, Water; // wood left, wood at the start, water (kg)
        public float Heat;           // 0 cold .. 1 ignition (Burning keeps 1)
        public float Kw;             // what it gives off now (real kW)
        public float Q;              // the heat reaching it from the others (kW)
        public float QOther;         // of that, from other pieces (a piece alone does not keep its own flame going)
        public float DryKgS;         // water leaving now (kg/s): steam
        public float Rate;           // burn speed against a piece in a steady fire (alone slower, wind-fed faster); embers: the wind's fanning
        public SegState S;
        public bool Charred;
        public float Cover;          // FIRE step 4: share of it under the snow (0 clear .. 1 the snow up to its top)
        public bool Buried;          // the snow is over its top: no air, out
        public float MeltKg;         // snow it has melted since the last write into the grid
        public float P;              // FOREST step 6: the throw power of the fire it burns in (kW x (1 + wind / throwWindMs)); 0 when not hot
        public byte HotTouch;        // SURE-CATCH (WORLD-CW-11): another piece's flame (1) or hot embers (2) touch it; worked out with CanCatch every heat pass, not saved
        internal int HoldStep;       // EMBER-HOLD (WORLD-CW-20): the step (+ 1) in which fresh wood that is on its way to catching touched this ember; not saved
        public bool CanCatch;        // a flame touches it, or a fire over the threshold heats it: only then can its heat reach ignition
        public float SnowKg;         // DRY-1 (director 12-12): snow sitting on it, kg. Snow, not water: it soaks in only where heat melts it
        public bool Roofed;          // DRY-1: under a roof (no snow lands on it; it dries very slowly)
        public float Quench;         // SNOW-SMOTHER: 0 .. 1 of its quench under the snow (1: out for good, wet); wears off once dug out
        public float Wet => Kg > 1e-6f ? Water / Kg : 0f;
    }

    // FIRE step 4: the one snow grid, seen from the wood (FireScene puts the real SnowField behind it)
    public interface IWoodSnow
    {
        float SurfaceAt(Vector2 xz);                        // the top of the snow (or the bare ground), world y
        float Melt(Vector2 xz, float radius, float metres); // melt up to this much depth in the circle; returns m3 melted
        float ShelterAt(Vector2 xz);                        // the drift's own shelter here, 0 open .. 1 full lee (a wall, a rise upwind)
    }

    public sealed class WoodPiece
    {
        // FIRE-FAT-STICKS-1: the thickness the fire counts (burning, catching, fuel). Cm with fire.fat_sticks off; Cm, R, the look, the body and the gaps never change with it
        public float FireCm => Cm * WoodFire.FireKOf(this); // FIRE-WEIGHT-1: with haul.one_weight on, as thick as it is drawn
        // CHARCOAL-1: the thickness it burns away as. Catching and keeping its flame read FireCm: a slow fuel is not a hard one to keep lit
        public float LifeCm => FireCm * FuelHeat.ThickOf(Kind);
        public string Kind; public float Cm, Len; public string Name => WoodFire.NameHook?.Invoke(this) ?? WoodFire.NameOf(Kind); public Vector3 A, B; public WoodSeg[] S; public bool Held; public int Id;
        // HAUL-WEIGHT-1: a rock, an ore lump or metal: hauled like wood, never warm and never burning. Read from the kind, so every copy has it
        public static bool IsStone(string kind) => kind == "rock" || kind == "ore" || kind == "metal" || kind == "plate" || kind == "glow_scrap";
        [System.NonSerialized] byte stone;
        public bool Stone
        {
            get
            {
                if (stone == 0) stone = IsStone(Kind) ? (byte)2 : (byte)1;
                return stone == 2;
            }
        }
        public bool Fixed; // LEAN-TO 1 (Coder 4): held in a structure by rule (frozen where it was put; the rest rule never moves it)
        public float Side = -1f; // LOG-SIDE-1 (Lead grant 12-27): the side it lies on: the angle about its length that points down, 0 .. 360; -1 not known (WoodBodies writes it; saved)
        public bool Alone; // WORLD-CW-11 (Lead grant 12-22): carried one at a time, in empty arms, whatever it weighs (the crash's wreck wood; ArmfulSettings.CostOf)
        internal bool WasHeld; // DRY-1: picking it up shakes the snow off once
        // CARRY-1 (Lead 12-13): dragged by the player (Held stays false: it lies on the ground); its heat warms the body as hands only
        [System.NonSerialized] public bool Carried;
        public float SnowKg { get { float k = 0f; foreach (var s in S) k += s.SnowKg; return k; } }
        internal Vector3 QAt = new Vector3(1e9f, 0f, 0f); // where its heat was last worked out (pieces far from flame redo it every few steps)
        // LAG-MEND-A: cold wood with no heat in reach sleeps (coldWoodSleeps): the fire's step leaves it alone. Set and cleared by WoodFire only
        internal bool Asleep; internal int Calm, SeenStep; internal Vector3 SleepA, SleepB; internal double FellSeen, TimeSeen;
        [System.NonSerialized] public int SnowTurns; [System.NonSerialized] public int DrawnTurn = -1; // its snow was looked at again; the turn it was last drawn at
        // asleep, and nothing has moved it or taken it up since: what is kept up for it (its body, its drawing) may stay as it is
        public bool Resting => Asleep && !Held && !Carried && A.Equals(SleepA) && B.Equals(SleepB);
        public float R => Cm / 200f;
        public float Kg { get { float k = 0f; foreach (var s in S) k += s.Kg; return k; } }
        public bool AnyBurning { get { foreach (var s in S) if (s.S == SegState.Burning) return true; return false; } }
        public bool AnyHot { get { foreach (var s in S) if (s.S == SegState.Burning || s.S == SegState.Ember) return true; return false; } }
        public bool AllAsh { get { foreach (var s in S) if (s.S != SegState.Ash) return false; return true; } }
        public float Wet { get { float w = 0f, k = 0f; foreach (var s in S) { w += s.Water; k += s.Kg; } return k > 0f ? w / k : 0f; } }
        public Vector3 Mid => (A + B) * 0.5f;
        // lays the segments along A..B (call after moving the piece)
        public void Layout() { int n = S.Length; for (int i = 0; i < n; i++) S[i].At = Vector3.Lerp(A, B, (i + 0.5f) / n); }
    }

    [Serializable]
    public sealed class WoodFireSettings
    {
        [Tooltip("Burn-down speed against real life (x3; measured 12-12 on a 16 kW campfire, dry pieces: a stick flames 1.3 play-min, ash at 2.5; a split log 11 cm flames 19, ash at 38; a round 25 cm flames 71, ash at 140)")] public float burnSpeed = 3f;
        [Tooltip("WOOD-PLENTY-1 (director 12-17): wood lasts this many times longer in the fire for the same warmth: only the wood burnt away (flame and ember) slows; heat out, catching, drying and spread unchanged")] public float fuelLastsMul = 1f;
        [Tooltip("WIND-1 (director 12-18): the wood burnt away (flame and ember) x (1 + this x the wind at the piece after its shelter, m/s); heat out, catching and spread unchanged; 0 = off")] public float windEatPerMs = 0f;
        [Tooltip("Real-life seconds a 1 cm piece burns away in, s (a twig about 2 min)")] public float lifeS = 120f;
        [Tooltip("Thicker burns longer: life x cm^this (a 9 cm log: about 67 real-life min)")] public float lifePow = 1.6f;
        [Tooltip("Heat given off as flame per kg burned, kJ (of wood's 15 MJ; the rest leaves in the smoke): a campfire 8-20 kW")] public float kjPerKg = 5000f;
        [Tooltip("The flame goes out at this share of the wood left; the rest glows as embers")] [Range(0f, 0.5f)] public float emberShare = 0.15f;
        [Tooltip("Embers burn away in this share of the piece's flaming life")] public float emberLifeShare = 0.3f;
        [Tooltip("Share of a burning segment's output its flame puts into wood it touches")] public float contactShare = 2f;
        [Tooltip("The flame's touch falls off past this gap between the surfaces, m (half at this gap)")] public float flameM = 0.04f;
        [Tooltip("Share of the output given off as radiant heat (reaches wood farther off, 1/d^2 on its side area)")] public float radShare = 0.6f;
        [Tooltip("Flames rise: above a burning segment the flame reaches this many times farther")] public float upReach = 3f;
        [Tooltip("The most heat a piece can take in from flames on it, kW (a big fire heats a log no faster than its own flame can)")] public float takeMaxKw = 2.5f;
        [Tooltip("No heat passes past this gap, m")] public float reachM = 2f;
        [Tooltip("Share of its own output that keeps a burning segment's flame going")] public float selfShare = 0.2f;
        [Tooltip("Downwind it gets up to this much more, upwind this much less (full at 8 m/s)")] public float windPush = 0.8f;
        [Tooltip("Heat to bring 1 cm of thickness to ignition, kJ (thicker is slower to catch)")] public float catchKjPerCm = 2.25f;
        [Tooltip("Past this thickness, catching gets no slower, cm")] public float catchCapCm = 20f;
        [Tooltip("A cold 1 cm segment loses heat at this x its heat, kW (x cm^0.6) (wood beside a campfire stays under 1: it dries, never catches)")] public float coolKw = 0.12f;
        [Tooltip("The wind cools wood: x (1 + this x m/s)")] public float windCool = 0.05f;
        [Tooltip("Past this wind the cooling grows no more, m/s")] public float windCoolMaxMs = 8f;
        [Tooltip("A burning segment needs this x cm^keepPow of heat (its own + the others') to keep its flame, kW")] public float keepKw = 0.04f;
        [Tooltip("Thicker needs more to keep burning (a log alone goes out, three logs keep each other going)")] public float keepPow = 1.5f;
        [Tooltip("Past this thickness a piece needs no more to keep its flame, cm (a round burns on in a campfire)")] public float keepCapCm = 9f;
        [Tooltip("Up to this thick a piece's own flame runs along it at full strength, cm (a stick burns along; a log does not)")] public float alongFullCm = 4f;
        [Tooltip("Thicker: its own flame heats the next part of it x (alongFullCm / cm)^this (a trunk's far end stays cold for a long time)")] public float alongPow = 1.5f;
        [Tooltip("Heat to drive off 1 kg of water, kJ")] public float dryKjPerKg = 2600f;
        [Tooltip("Drying speed on top of burnSpeed: snow-wet water sits on the bark, where the fire's heat lands first (x3: a 35% wet log 0.6 m from a campfire dries in about one tending cycle)")] public float dryBoost = 3f;
        [Tooltip("Wet wood is slower to catch: heat needed x (1 + this x water/wood)")] public float wetSlow = 4f;
        [Tooltip("Above this water/wood it cannot burn")] public float smotherWet = 0.7f;
        [Tooltip("A match lights wood up to this thick, cm")] public float tinderCm = 1.5f;
        [Tooltip("FIRE-FAT-STICKS-1, only with fire.fat_sticks on: a match lights wood thinner than this (the fire's thickness), cm. Home's pick 2.0: a fat kindling (1.6) lights, a fat stick (3.2) does not")] public float fatMatchCm = 2f;
        [Tooltip("Burning segments closer than this are one fire, m")] public float groupM = 0.5f;
        [Tooltip("Felt warmth: degrees per kW at 1 m")] public float feltCPerKw = 2.75f;
        [Tooltip("FAST-1 (director 12-17): the felt warmth reaches this many times farther (the same peak at the fire, a slower fall-off)")] public float feltReachMul = 2.5f;
        [Tooltip("CARRY-1 (Lead 12-13): a held or dragged burning piece warms the body as hands only: its felt warmth is capped at this, deg C (a campfire is not)")] public float handsFeltMaxC = 5f;
        [Header("PLAY-FIX 12-19: the warm zone is the lit pool (director)")]
        [Tooltip("PLAY-FIX (director 12-19): on, a fire's felt warmth is strong and fairly flat near it and ends fast at its edge, the same edge as its light pool on the snow; off = the old fall-off (degrees per kW over distance squared, feltReachMul)")] public bool warmPool = true;
        [Tooltip("The warm edge (= the lit pool's edge), m from the fire's middle: base + per kW^0.5 (2.5 kW about 3.9 m, 20 kW about 6.5 m)")] public Vector2 warmEdgeM = new Vector2(2.4f, 0.74f); // fitted to where the fire light on the snow fades into the dark (5% above it), PLAY-FIX gate 12-19
        [Tooltip("The shape inside the edge: felt x (1 - (d / edge)^this); higher = flatter near, a sharper drop at the edge")] [Min(1f)] public float warmPoolPow = 4f;
        [Tooltip("One fire's warmth near it, before the body's cap: degrees per kW x 4 (the old 1 m value), softly capped at this, deg C")] public float warmGroupMaxC = 70f;
        [Header("1b: flame height, catching by fire size")]
        [Tooltip("Flame height = this x kW^flamePow, m (Heskestad's 0.235 Q^0.4 without the bed term: 16 kW 0.7 m, 25 kW 0.85 m, 60 kW 1.2 m)")] public float flameK = 0.235f;
        [Tooltip("Flame height grows as kW to this")] public float flamePow = 0.4f;
        [Tooltip("A fire of this many kW heats the wood on it at takeMaxKw (a log catches in about 12 s)")] public float sizeRefKw = 15f;
        [Tooltip("A bigger fire heats faster: x (kW / sizeRefKw)^this (40 kW about twice as fast, 2.5 kW about a third)")] public float sizePow = 0.6f;
        [Tooltip("The size factor stays between this ..")] public float sizeMin = 0.25f;
        [Tooltip(".. and this")] public float sizeMax = 2.5f;
        [Tooltip("Embers count as this share of their kW for the fire's size (a round on embers alone may never catch)")] public float emberSizeShare = 0.5f;
        [Tooltip("Pieces farther than 0.5 m from any flame work out their heat every this many steps (cold stored wood costs next to nothing)")] public int farEvery = 8;
        [Header("2: alone, wind, snow")]
        [Tooltip("A burning piece with no fire around it (a torch) burns at this speed: a stick about 3 min")] public float aloneBurn = 0.4f;
        [Tooltip("Wind feeds a fire bigger than sizeRefKw: up to this much more heat taken and wood burned (full at 8 m/s, at 2x sizeRefKw)")] public float windFeed = 0.6f;
        [Tooltip("Wind strips a fire smaller than sizeRefKw: up to this much less heat reaches the wood beside its flames")] public float windStrip = 0.85f;
        [Tooltip("The strip starts at this wind, m/s (a breeze only slows a small fire)")] public float windStripFromMs = 5f;
        [Tooltip("... and is full at this wind, m/s (a small lay will not take)")] public float windStripFullMs = 10f;
        [Tooltip("Wood already alight (flames, embers) feels the strip only up to this wind, m/s (embers in a gale last a few minutes)")] public float hotStripMaxMs = 9f;
        [Tooltip("Wind blows a flame off its wood: a burning segment needs x (1 + this x m/s) to keep it (a torch goes out in a gale)")] public float windKeep = 0.15f;
        [Tooltip("Wind fans embers: they glow and burn up to this much more (full at 8 m/s)")] public float emberFan = 0.8f;
        [Tooltip("Falling snow lands on the wood: water per m2 per s = snow cm/h / 3600 x this (on hot wood it costs heat instead)")] public float snowWet = 3f;
        [Tooltip("Embers feel this share of the snow's cooling (most of it melts in the heat over them)")] [Range(0f, 1f)] public float emberSnowShare = 0.12f;
        [Tooltip("Heat to melt and boil off 1 kg of snow on hot wood, kJ")] public float snowKjPerKg = 2950f;
        [Header("4: snow piling up on the fire (the one snow grid)")]
        [Tooltip("Share of a hot segment's output that goes down into the snow at its place (all of it once the snow covers it)")] [Range(0f, 1f)] public float meltShare = 0.3f;
        [Tooltip("Heat to warm and melt 1 kg of snow, kJ/kg")] public float meltKjPerKg = 360f;
        [Tooltip("Fresh snow density, kg/m3")] public float snowRho = 150f;
        [Tooltip("A segment melts the snow within this radius at least, m (the grid is 0.5 m)")] public float meltRadiusM = 0.5f;
        [Tooltip("The melt is written into the grid every this many seconds")] public float snowEveryS = 0.5f;
        [Header("MELT-REACH (director 12-13): the pit widens with the fire's size and burn time (FirePits)")]
        [Tooltip("A new fire's pit edge starts here, m")] public float pitStartM = 0.5f;
        [Tooltip("SOFT-RIM (Lead 12-17): the snow round a pit slopes down to its edge over this band, m (0 = the hard 0.5 m cell step)")] public float pitRimM = 1f;
        [Tooltip("Heat the cold takes off a snow face, kW/m2: the edge stops where radShare x kW / (4 pi d^2) falls to this (1 kW ~0.8 m, 5 kW ~1.7 m, 10 kW ~2.4 m)")] public float pitLossKwM2 = 0.08f;
        [Tooltip("Game speed-up of the edge over plain physics (play time, not the burn clock or the day clock; 0 = no pit growth)")] public float pitSpeedUp = 150f;
        [Header("SMALL-HOLLOW-1 (switch fire.small_hollow, off): a small fire's hollow, read only with the switch on")]
        [Tooltip("Under this a fire melts a small hollow; from here it goes over into today's pit, kW")] public float hollowKw = 2.5f;
        [Tooltip("The hollow starts this wide, m radius (hotter: wider, up to pitStartM)")] public float hollowStartM = 0.1f;
        [Tooltip("... and grows to this at 1 kW (hotter: wider, up to pitStartM)")] public float hollowM = 0.25f;
        [Tooltip("... in this many seconds at 1 kW")] public float hollowGrowS = 180f;
        [Tooltip("It sinks through the loose snow in this many seconds")] public float hollowSinkS = 60f;
        [Tooltip("Its soft edge, m (at least 0.15: the drawn points are 0.1 m apart)")] public float hollowEdgeM = 0.15f;
        [Tooltip("Wood longer than the hollow is wide lies over its edge: it gets no deeper than this under it, m")] public float hollowHangM = 0.06f;
        [Tooltip("A fire grown hotter turns its hollow into today's pit over this many seconds")] public float hollowToPitS = 60f;
        [Tooltip("A burning segment this much under the snow has no air: it drops to embers and cannot flare again")] [Range(0f, 1f)] public float coverOutShare = 0.6f;
        [Tooltip("Snow against hot wood draws this much heat per m2 of its side when fully covered, kW")] public float coverKwM2 = 12f;
        [Tooltip("Share of the snow a covered segment melts that soaks into it (x its cover)")] [Range(0f, 1f)] public float meltWetShare = 0.5f;
        [Tooltip("COVER-AXIS: cover = snow over the segment's middle line / max(its radius, this), m (a thin piece needs this much over its axis to count fully covered)")] public float coverMinM = 0.02f;
        [Tooltip("Snow this far over a segment's top buries it, m")] public float buryOverM = 0.01f;
        [Tooltip("SNOW-SMOTHER (director 12-13): hot wood buried in snow is quenched in this many s (x its buried share; under coverOutShare not at all): no flame at once, out for good and wet at the end; dug out sooner it comes back weaker. 0 = the old cover rule only")] public float quenchS = 10f;
        [Tooltip("SNOW-SMOTHER: dug out before it was out, a quenched segment burns weaker by its quench share; the share wears off over this many s")] public float quenchRecoverS = 40f;
        [Tooltip("SNOW-SMOTHER: water per kg of wood a fully quenched segment is left with (it must dry before it burns well)")] public float quenchWet = 0.6f;
        [Tooltip("Meltwater soaks wood up to this much water per kg of wood (charred wood and embers are porous: about its own weight)")] public float soakMaxWet = 1f;
        [Header("6: the forest burning threshold (director 12-12)")]
        [Tooltip("A fire's throw power P = kW x (1 + wind at it / this), m/s")] public float throwWindMs = 5f;
        [Tooltip("LAG-1 B: work out the wind only at wood that uses it (hot or warm, or something hot in its reach). Off: at every piece, as before")] public bool windNearHeat = true;
        [Tooltip("LAG-1 C: ask a set, not the list, whether a piece is still there (the hands, the dead trees, the drawn wood, the snow on it). Off: the list, as before")] public bool quickLookup = true;
        [Tooltip("LAG-1 A: cold wood with no heat in reach sleeps: no fire step, no physics upkeep, no hands upkeep until heat, a hand, a hit, its support or the snow wakes it. Off: every piece, every step, as before")] public bool coldWoodSleeps = true;
        [Tooltip("Below this P a fire only dries and warms what its flames do not touch; at and above it, it throws heat and embers (calm 200 kW, 10 m/s 67 kW, 15 m/s 50 kW)")] public float throwP = 200f;
        [Tooltip("Thrown embers land downwind: within this many degrees of the wind's way (the forest's own cone)")] public float throwConeDeg = 30f;
        [Tooltip("... and on every side (upwind too, and all round in calm air) only this close, gap m")] public float throwSideM = 1f;
        [Tooltip("Under this wind the air is calm: embers fall all round, but only throwSideM far, m/s")] public float throwCalmMs = 1f;
        [Tooltip("A flame touches wood up to this gap between the surfaces, m (x (1 + upReach) straight above: the flames rise)")] public float contactGapM = 0.12f;
        [Header("SURE-CATCH (WORLD-CW-11, director 12-22: a cold piece laid on a fire that flames or still has hot embers always catches)")]
        [Tooltip("A fresh (never burnt) piece touching another piece's flame reaches ignition in this many real s at the latest (x the wet factor); a healthy fire is faster by the old heat rule; fades with the wind at the wood from windStripFromMs to nothing at windStripFullMs. 0 = off (the old rule alone)")] public float sureCatchS = 15f;
        [Tooltip("... touching only hot embers (no flame): in this many real s at the latest (30 s = 36 game minutes of a 10 minute night)")] public float sureCatchEmberS = 30f;
        [Tooltip("Touching = the gap between the surfaces is at most this, m (x (1 + upReach) straight above)")] public float sureGapM = 0.05f;
        [Tooltip("EMBER-HOLD (WORLD-CW-20, Lead 12-23 on the director's 12-22 rule 'hot embers always catch'): an ember that fresh wood touches stays alive until that wood catches, however little is left of it. Not for wood that cannot catch (soaked, snowed under, a full gale), nor burnt wood; snow over the ember still puts it out. false = as before: the ember may die first")] public bool emberHolds = true;
        [Tooltip("Wood no flame touches, heated by a fire under the threshold, warms up to this share of ignition and no further")] [Range(0f, 1f)] public float noContactHeatMax = 0.95f;
        [Header("7: drying (DRY-1, director 12-12)")]
        [Tooltip("Falling snow sits on cold wood as snow, up to this much per m2 of its top, kg (20: about 13 cm of fresh snow)")] public float snowCapKgM2 = 20f;
        [Tooltip("Picking a piece up shakes this share of its snow off")] [Range(0f, 1f)] public float shakeShare = 0.8f;
        [Tooltip("Drying away from the flames: wood no flame touches dries from the fires' heat at this speed on top of burnSpeed (6.5: a 35% wet log a step back from a 15 kW campfire, 1 m from its middle, is dry, 15%, in about 5 min; at 0.6 m about 1 min). Wood a flame touches keeps dryBoost: lighting does not change")] public float dryAwayBoost = 6.5f;
        [Tooltip("A fire dries wood out to where its radiant heat falls under this, kW/m2 (15 kW about 1.2 m, 100 kW about 3 m, 250 kW about 5 m); never lights it")] public float dryMinKwM2 = 0.5f;
        [Tooltip("Away from the flames wood dries down to this water/wood (air-dry; the old drying, dryBoost, still applies)")] public float dryAwayTo = 0.12f;
        [Tooltip("Under a roof wood dries this much water/wood a second (about 0.35 to 0.15 in half an hour)")] public float roofDryPerS = 1.1e-4f;
        [Tooltip("... down to this water/wood")] public float roofDryTo = 0.12f;
    }

    public sealed class WoodGroup
    {
        public Vector3 At; public float Kw, Radius, FlameM, EmberKw, DryKgS, WaterKg, WoodKg, P, WindMs; public int Segs, Burning, Pieces; public bool Held; internal int LastPiece;
        public float CarriedKw; // CARRY-1: the share of Kw from held or dragged pieces
        // WARM-1 (Lead 12-14): its hot segments as capsules (ends, radius), so the felt heat is measured from the nearest of them
        public readonly List<(Vector3 a, Vector3 b, float r, bool flame)> Caps = new List<(Vector3, Vector3, float, bool)>();
        internal void Reset() { At = default; Kw = Radius = FlameM = EmberKw = DryKgS = WaterKg = WoodKg = P = WindMs = 0f; Segs = Burning = Pieces = 0; Held = false; LastPiece = -1; CarriedKw = 0f; Caps.Clear(); }
    }

    public sealed class WoodFire
    {
        // NIGHT1-FIX-2 (Lead 12-14): on, wood in the hands or dragged never catches (the fire stays in the camp); the scene sets it
        [System.NonSerialized] public bool HeldNeverCatch;
        // H2 trace (debug only, logging only, Lead 12-20): pieces in Traces log their heat input and heat every step, per segment, and
        // any change of state made between steps (by something outside the fire's step: a light, a gate, a scene). Empty = off
        public static readonly List<WoodPiece> Traces = new List<WoodPiece>(); public static float TraceT0;
        static readonly Dictionary<WoodPiece, string> traceWhy = new Dictionary<WoodPiece, string>();
        static readonly Dictionary<WoodPiece, SegState[]> traceWas = new Dictionary<WoodPiece, SegState[]>();
        static void TraceLine(string when, WoodPiece p, int stepN, int live)
        {
            var sb = new System.Text.StringBuilder($"H2T {UnityEngine.Time.time - TraceT0:0.000} s step {stepN} #{p.Id} {p.Kind} {when}: live segs {live}; ");
            for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; sb.Append($"[{i} {g.S} Q {g.Q:0.000} Qo {g.QOther:0.000} heat {g.Heat:0.000} wet {g.Wet:0.00} catch {g.CanCatch} quench {g.Quench:0.00}] "); }
            UnityEngine.Debug.Log(sb.ToString());
        }
        static void TraceOutside(int stepN)
        {
            foreach (var p in Traces)
            {
                if (p == null || !traceWas.TryGetValue(p, out var was)) continue;
                for (int i = 0; i < p.S.Length && i < was.Length; i++) if (p.S[i].S != was[i])
                    UnityEngine.Debug.Log($"H2T {UnityEngine.Time.time - TraceT0:0.000} s before step {stepN}: #{p.Id} {p.Kind} seg {i} {was[i]} -> {p.S[i].S} OUTSIDE the fire's step (heat {p.S[i].Heat:0.000}); by: {System.Environment.StackTrace}");
            }
        }
        static void TraceEnd(int stepN, int live)
        {
            foreach (var p in Traces)
            {
                if (p == null) continue; traceWhy.TryGetValue(p, out var w); TraceLine(w ?? "?", p, stepN, live);
                if (!traceWas.TryGetValue(p, out var was) || was.Length != p.S.Length) traceWas[p] = was = new SegState[p.S.Length];
                for (int i = 0; i < p.S.Length; i++) was[i] = p.S[i].S;
            }
            traceWhy.Clear(); if (Traces.Count == 0) traceWas.Clear();
        }
        public readonly WoodFireSettings Set;
        public readonly List<WoodPiece> Pieces = new List<WoodPiece>();
        public readonly List<WoodGroup> Groups = new List<WoodGroup>();
        public double StepMs { get; private set; }
        // the last step's parts, ms: 0 what each gives off, 1 the heat reaching each, 2 moving on, 3 the fires (the spike hunt reads these)
        public readonly double[] PartMs = new double[4]; public int LiveSegs, HotSegs, StepGcs; // StepGcs: garbage collections during the last step
        readonly System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
        int nextId;
        // TERRAIN-1b step 4: a piece that comes back from a save keeps its id; new ones are numbered past it
        public void SeenId(int id) { if (id > nextId) nextId = id; }
        // FIRE step 4: the snow grid under the fire (null: no snow cover, as before)
        public readonly FirePits Pits = new FirePits();
        public IWoodSnow Snow; public float MeltedKg, Shelter; float snowAcc, lastWindMs; public float WindNow => lastWindMs; // FIRE-AWAY-1
        float[] pw = new float[64];
        // DRY-1: roofs (the placeholder board): wood inside one of these boxes, below its top, is under a roof
        public readonly List<Bounds> Roofs = new List<Bounds>();
        public bool RoofedAt(Vector3 at) { foreach (var b in Roofs) if (at.x >= b.min.x && at.x <= b.max.x && at.z >= b.min.z && at.z <= b.max.z && at.y <= b.max.y) return true; return false; }
        // ROOF-1 (director 12-26): something solid straight over this point (null: nothing is asked). Wood that burns, glows or lies in a fire
        // takes no falling snow there. Only the falling snow: it is no DRY-1 roof (no slow drying), and wind, cold and the snow it lies in stay
        public System.Func<Vector3, bool> Overhead;
        public System.Func<WoodPiece, float> LastsHook; // FIRE-ROCKS-1: a hot piece burns away this many times slower (null: 1; cobbles round the fire)
        public bool NoFallOn(WoodPiece p, in WoodSeg g) => g.Roofed || !p.Held && (g.S != SegState.Cold || g.CanCatch || g.Q > 0f ? Overhead != null && Overhead(g.At) : OverheadStored != null && OverheadStored(g.At));
        /// <summary>The same question for wood lying cold away from a fire (stored wood; director 12-26: "that is how roof work everywhere"). Null: it gathers snow as before.</summary>
        public System.Func<Vector3, bool> OverheadStored;
        // DRY-1: the radiant heat the fires give a cold piece no flame touches, kW (only where it is over dryMinKwM2; never lights it)
        public float AwayKw(Vector3 at, bool held, float side)
        {
            float q = 0f, k = Set.radShare / (4f * Mathf.PI);
            foreach (var g in Groups) { if ((g.Held != held && !held) || g.Kw <= 0f) continue; float d = Mathf.Max(0.1f, Vector3.Distance(at, g.At)), f = k * g.Kw / (d * d); if (f >= Set.dryMinKwM2) q += f * side; }
            return q;
        }
        // DRY-1: how far a fire of this many kW dries wood, m
        // SHELTER-PREP 2 (Lead 12-12, realism): a fire over the throw threshold throws its embers downwind (a cone round the wind's way,
        // as the forest stand's), and only a short way to the sides and upwind; in calm air they fall all round, short. Straight above
        // a fire (no way across) counts as downwind: embers rise. d3 runs from the fire to the wood
        bool Thrown(Vector3 d3, float gap, float wMs, Vector2 windToward)
        {
            var s = Set; if (gap <= s.throwSideM) return true; if (wMs < s.throwCalmMs) return false;
            var h = new Vector2(d3.x, d3.z); float hm = h.magnitude; if (hm < 1e-3f) return true;
            return Vector2.Dot(h / hm, windToward) >= Mathf.Cos(s.throwConeDeg * Mathf.Deg2Rad);
        }
        public static float DryReachM(WoodFireSettings s, float kw) => Mathf.Sqrt(s.radShare * kw / (4f * Mathf.PI * s.dryMinKwM2));
        public WoodFire(WoodFireSettings s) { Set = s ?? new WoodFireSettings(); }

        // the kinds (cm thick, m long) at 500 kg/m3 dry wood; water as water/wood
        public static readonly (string kind, float cm, float len)[] Kinds = { ("twig", 1f, 0.5f), ("stick", 2f, 0.7f), ("branch", 4f, 1f), ("log", 11f, 0.45f), ("trunk", 20f, 2.5f), ("round", 25f, 0.4f) };
        public WoodPiece Make(string kind, float wet, Vector3 a, Vector3 b)
        {
            float cm = 2f, len = Vector3.Distance(a, b); foreach (var k in Kinds) if (k.kind == kind) cm = k.cm;
            return MakeOf(kind, cm, len, wet, a, b);
        }
        // HAUL-WEIGHT-1: kg in a cubic metre by kind (wood 500 as it always was; the haul rules write these where their switch is on).
        // A lump is round: two thirds of the cylinder its thickness and length make. ONE-WEIGHT-1: they start from Tables/materials.csv
        public float WoodKgM3 = Materials.KgM3("wood", 500f), RockKgM3 = Materials.KgM3("rock", 2600f), OreKgM3 = Materials.KgM3("ore", 4000f),
            MetalKgM3 = Materials.KgM3("metal", 7800f), PlankKgM3 = Materials.KgM3("plank", 500f), PlateKgM3 = Materials.KgM3("plate", 7800f);
        public float DensityOf(string kind) => kind == "plank" ? PlankKgM3 : !WoodPiece.IsStone(kind) ? WoodKgM3 : (kind == "plate" || kind == "glow_scrap" ? PlateKgM3 : kind == "rock" ? RockKgM3 : kind == "ore" ? OreKgM3 : MetalKgM3) * 2f / 3f;
        public WoodPiece MakeOf(string kind, float cm, float len, float wet, Vector3 a, Vector3 b)
        {
            // FIRE-FAT-STICKS-1: the fuel follows the fire's thickness (FireK is 1 with the switch off)
            float r = cm * FireK(kind) / 200f, kg = Mathf.PI * r * r * len * DensityOf(kind); int n = Mathf.Max(1, Mathf.CeilToInt(len / 0.35f - 0.01f));
            var p = new WoodPiece { Kind = kind, Cm = cm, Len = len, A = a, B = b, S = new WoodSeg[n], Id = ++nextId };
            float d = FireKOf(p) / FireK(kind); kg *= d * d; // FIRE-WEIGHT-1: with haul.one_weight on, the drawn weight from the moment it is made (off: d is 1)
            for (int i = 0; i < n; i++) p.S[i] = new WoodSeg { Kg = kg / n, Kg0 = kg / n, Water = kg / n * wet };
            try { MadeHook?.Invoke(this, p); } catch (System.Exception e) { Debug.LogException(e); } // KEPT-2: reads the piece only; null (kept.made off) = nothing; an error in it never reaches the fire
            p.Layout(); return p;
        }
        public static System.Action<WoodFire, WoodPiece> MadeHook; // KEPT-2 (Kept/Wood/KeptWood.cs): a piece was made
        // WOOD-4 (the director 12-12, yes 12-17): four pieces. kindling (id "twig"), stick, split log (id "log", ~2 kg), round (15-30 kg);
        // the trunk is the stem, cut, not carried. "branch" is gone from play: KindOf never gives it, nothing in the game makes it, the row
        // stays only for the old FireScene gates that lay one by name (shown as "stick"). A 2-5 cm piece is a stick. Thickness still sets the burn.
        public static string KindOf(float cm) => cm < 1.6f ? "twig" : cm < 5f ? "stick" : cm < 16f ? "log" : cm < 20f ? "trunk" : "round";
        // the words on screen (exactly the four; ids stay as they were so the fire model and its gates do not change)
        public static System.Func<WoodPiece, string> NameHook; // TIER-0: a host may name a piece by more than its kind (null: by kind)
        public static string NameOf(string kind) => kind == "twig" ? "kindling" : kind == "branch" ? "stick" : kind == "log" ? "split log" : kind;

        // real-life seconds the piece burns away in (from full)
        public float LifeS(float cm) => Set.lifeS * Mathf.Pow(Mathf.Max(0.2f, cm), Set.lifePow);
        float CatchCap(float cm, float wet) => Set.catchKjPerCm * Mathf.Min(cm, Set.catchCapCm) * (1f + Set.wetSlow * Mathf.Max(0f, wet));
        public float KeepNeed(float cm) => Set.keepKw * Mathf.Pow(Mathf.Min(cm, Set.keepCapCm), Set.keepPow);

        // a match (or a flame) on this piece: its segment nearest the point lights if it is thin enough and dry
        public enum LightResult { Lit, TooThick, TooWet, Nothing }
        public LightResult Light(WoodPiece p, Vector3 near, bool match)
        {
            if (p == null || p.Stone || (HeldNeverCatch && (p.Held || p.Carried))) return LightResult.Nothing;
            if (match && MatchTooThick(p)) return LightResult.TooThick;
            int bi = 0; float bd = 1e9f; for (int i = 0; i < p.S.Length; i++) { float d = (p.S[i].At - near).sqrMagnitude; if (p.S[i].S != SegState.Ash && d < bd) { bd = d; bi = i; } }
            var s = p.S[bi]; if (s.Wet >= Set.smotherWet * 0.5f) return LightResult.TooWet;
            s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[bi] = s; Rouse(p); return LightResult.Lit;
        }

        readonly List<(WoodPiece p, int i)> live = new List<(WoodPiece, int)>(); int stepN;
        // dt in real seconds; wind toward (xz, unit) and m/s; falling snow in cm an hour
        public void Step(float dt, Vector2 windToward, float windMs, float fallCmH = 0f)
        {
            if (dt <= 0f) return; sw.Restart(); int gc0 = GC.CollectionCount(0); stepN++; lastWindMs = windMs; if (Traces.Count > 0) TraceOutside(stepN);
            var s = Set;
            if (OneWeightOn || oneWeightWas) { oneWeightWas = OneWeightOn; FireThickAgain(); } // FIRE-WEIGHT-1: cold whole wood takes its drawn fuel (new pieces, a bundle, the switch); off and never on, nothing
            // FIRE step 4: each piece feels the wind the drift feels at it (a wall or a rise upwind keeps it off); Shelter: at the biggest fire
            if (pw.Length < Pieces.Count) pw = new float[Pieces.Count * 2];
            // LAG-1 B: cold wood with no heat in it and nothing hot in reach never uses its wind: with windNearHeat on it is not asked for
            // (< 0 = not asked); pass 2 asks for it the moment it finds something hot in reach
            WindAsked = 0; bool nearHeat = s.windNearHeat && !OldPass && Snow != null;
            SleepScan();
            for (int k = 0; k < Pieces.Count; k++) pw[k] = Pieces[k].Asleep || nearHeat && !Pieces[k].Held && !UsesWind(Pieces[k]) ? -1f : WindAt(Pieces[k], windMs);
            Shelter = 0f; if (Snow != null) { WoodGroup big = null; foreach (var gr in Groups) if (!gr.Held && (big == null || gr.Kw > big.Kw)) big = gr; if (big != null) Shelter = Mathf.Clamp01(Snow.ShelterAt(new Vector2(big.At.x, big.At.z))); }
            int pk;
            // 1: what each gives off (the segments are laid from the piece's ends every step: whatever moves a piece only sets A and B).
            // A burning segment burns at its Rate: slower with no fire around it (a torch), faster when the wind feeds a well-fed fire
            live.Clear(); double t0 = 0; pk = -1;
            foreach (var p in Pieces)
            {
                float windF = Mathf.Clamp01(pw[++pk] / 8f); if (p.Asleep) continue;
                p.Layout();
                float life = LifeS(p.LifeCm), emberLife = Mathf.Max(1f, life * s.emberLifeShare), need = KeepNeed(p.FireCm);
                for (int i = 0; i < p.S.Length; i++)
                {
                    var g = p.S[i]; g.DryKgS = 0f;
                    if (g.S == SegState.Burning)
                    {
                        float fed = Mathf.Clamp01(g.QOther / s.takeMaxKw), alone = Mathf.Lerp(s.aloneBurn, 1f, Mathf.Clamp01(g.QOther / (2f * need)));
                        g.Rate = alone * (1f + s.windFeed * windF * fed); g.Kw = s.kjPerKg * 2f * Mathf.Sqrt(g.Kg0 * g.Kg) / life * g.Rate;
                        if (g.Quench > 0f) { g.Rate *= 1f - g.Quench; g.Kw *= 1f - g.Quench; } // SNOW-SMOTHER: dug out of the snow it burns weaker by its quench share, which wears off
                    }
                    else if (g.S == SegState.Ember) { g.Rate = 1f + s.emberFan * windF; g.Kw = s.kjPerKg * Mathf.Min(g.Kg, s.emberShare * g.Kg0) / emberLife * Mathf.Clamp01(g.Heat) * g.Rate; } // only the outer glowing share: a log that went out early smoulders
                    else { g.Rate = 0f; g.Kw = 0f; }
                    if (FuelHeat.Of != null) g.Kw *= FuelHeat.Of(p.Kind); // CHARCOAL-1: heat per kilo by kind (null: as before); the burn-off reads Rate, so the heat counts once
                    p.S[i] = g; if (g.Kw > 0f) live.Add((p, i));
                }
            }
            PartMs[0] = sw.Elapsed.TotalMilliseconds; t0 = PartMs[0]; LiveSegs = live.Count;
            // 2: the heat reaching each (only from what gives off). HELD-CATCH (director 12-13): a held piece takes heat from the pile
            // like a lying one (hold a stick into the fire and its end catches), the pile still takes none from a held torch. The heat a piece
            // can take is capped by the size of the fire it sits in (last step's fires); pieces far from any flame redo it every few steps
            pk = -1;
            // PERF-1: the same pass, two ways. Old: every segment against every live segment. Grid (default): live segments in 3D cells
            // of reachM + 0.5 m; a piece takes only the live segments in the cells round it, in the old order, so the sums are the same
            float reachQ = s.reachM + 0.5f; if (!OldPass) GridBuild(reachQ);
            else { allIdx.Clear(); for (int k = 0; k < live.Count; k++) allIdx.Add(k); }
            if (sleepOn) WarmWake(reachQ, nearHeat, windMs);
            hadLive = live.Count > 0;
            foreach (var p in Pieces)
            {
                if (p.Asleep) { pk++; continue; }
                float wMs = pw[++pk], windF = Mathf.Clamp01(wMs / 8f);
                if (p.Stone) continue; // HAUL-WEIGHT-1: stone takes no heat
                if (live.Count == 0) { for (int i = 0; i < p.S.Length; i++) { var z = p.S[i]; z.Q = z.QOther = 0f; z.HotTouch = 0; /* CW-20: nothing glows anywhere, so nothing touches it (it kept the last touch and warmed from nothing) */ p.S[i] = z; } p.QAt = new Vector3(1e9f, 0f, 0f); if (Traces.Count > 0 && Traces.Contains(p)) traceWhy[p] = "no live segs: Q zeroed"; continue; }
                var mid = p.Mid; bool far;
                if (OldPass) { float near = 1e9f; foreach (var (lp, li) in live) if (lp.Held == p.Held || p.Held) near = Mathf.Min(near, (lp.S[li].At - mid).sqrMagnitude); far = Mathf.Sqrt(near) - p.Len * 0.5f - 0.35f > 0.5f; }
                else
                {
                    // far unless a live segment is within len/2 + 0.85 m of the middle (the old test, on the candidates that can pass it)
                    far = true; float rf = p.Len * 0.5f + 0.86f; cand.Clear(); GridQuery(mid - Vector3.one * rf, mid + Vector3.one * rf, cand);
                    foreach (int ix in cand) { var (lp, li) = live[ix]; if ((lp.Held == p.Held || p.Held) && Mathf.Sqrt((lp.S[li].At - mid).sqrMagnitude) - p.Len * 0.5f - 0.35f <= 0.5f) { far = false; break; } }
                }
                bool moved = (mid - p.QAt).sqrMagnitude > 0.0025f;
                if (far && !moved && s.farEvery > 1 && (stepN + p.Id) % s.farEvery != 0) { if (Traces.Count > 0 && Traces.Contains(p)) traceWhy[p] = "far, skipped: Q kept from its last pass"; continue; }
                p.QAt = mid;
                List<int> src = allIdx;
                if (!OldPass) { src = cand; cand.Clear(); var lo = Vector3.Min(p.A, p.B) - Vector3.one * reachQ; var hi = Vector3.Max(p.A, p.B) + Vector3.one * reachQ; GridQuery(lo, hi, cand); cand.Sort(); }
                if (wMs < 0f) { if (HotInReach(p, src)) pw[pk] = WindAt(p, windMs); wMs = pw[pk] >= 0f ? pw[pk] : OpenAt(p, windMs); windF = Mathf.Clamp01(wMs / 8f); }
                HeatPiece(p, wMs, windF, TowardAt(p, windToward), src); if (Traces.Count > 0 && Traces.Contains(p)) traceWhy[p] = $"heat pass (far {far}, moved {moved})";
            }
            PartMs[1] = sw.Elapsed.TotalMilliseconds - t0; t0 += PartMs[1];
            if (Snow != null) SnowCover(dt);
            // 3: each segment moves on (falling snow wets cold wood; on hot wood it costs heat)
            // (C, Lead 12-12: the snow landing on the wood counts on the burn clock, burnSpeed; the grid's own snowfall is untouched)
            float snowM2 = Mathf.Max(0f, fallCmH) / 3600f * s.snowWet * (Snow != null ? s.burnSpeed : 1f); pk = -1;
            fellSum += snowM2 * dt; timeSum += dt;
            foreach (var p in Pieces)
            {
                p.SeenStep = stepN;
                if (p.Asleep) { pk++; if ((stepN + p.Id) % SnowTurn == 0) GiveSnow(p, true); continue; }
                bool noCatch = HeldNeverCatch && (p.Held || p.Carried);
                float wMs = pw[++pk]; if (wMs < 0f) wMs = OpenAt(p, windMs); // not asked: every part of it is cold with no heat reaching it, nothing below uses it
                float coolW = s.coolKw * (1f + s.windCool * Mathf.Min(wMs, s.windCoolMaxMs)), keepW = 1f + s.windKeep * wMs;
                float eat = WindEat(wMs); if (LastsHook != null && p.AnyHot) eat /= Mathf.Max(1f, LastsHook(p)); // FIRE-ROCKS-1: burn-away only, as WIND-1's eat. WIND-1 (director 12-18): unsheltered wind eats the wood faster (burn-away only);
                // with it on, wind no longer blows the flame off wood inside an established fire (a group of 1 kW or more, last step's); a fire under 1 kW is still blown out as before
                float life = LifeS(p.LifeCm), emberLife = Mathf.Max(1f, life * s.emberLifeShare), need = KeepNeed(p.FireCm) * keepW;
                float side = p.Cm / 100f * p.Len / p.S.Length, snowKgS0 = p.Held ? 0f : snowM2 * side;
                bool shake = p.Held && !p.WasHeld; p.WasHeld = p.Held;
                if (TorchHook.Burns(this, p, dt, wMs)) continue; // TORCH-1 (after the held bookkeeping, so a torch let go is not taken as just picked up)
                float coolCm = Mathf.Pow(Mathf.Min(p.FireCm, s.catchCapCm), 0.6f); // PERF S2: once a piece (was once a segment; same value)
                for (int i = 0; i < p.S.Length; i++)
                {
                    var g = p.S[i]; if (g.S == SegState.Ash) continue;
                    if (shake) g.SnowKg *= 1f - s.shakeShare;
                    g.Roofed = !p.Held && Roofs.Count > 0 && RoofedAt(g.At);
                    // the snow it lies in: what falls lands on the snow over it, not on it; the snow against it draws its heat
                    float open = 1f - g.Cover, snowKgS = snowKgS0 <= 0f || NoFallOn(p, g) ? 0f : snowKgS0 * open, snowKw = snowKgS * s.snowKjPerKg, coverKw = s.coverKwM2 * side * g.Cover;
                    bool smothered = g.Buried || g.Cover >= s.coverOutShare;
                    if (g.Buried) g.Q = g.QOther = 0f; else { g.Q *= open; g.QOther *= open; }
                    // SNOW-SMOTHER (director 12-13): buried hot wood is quenched over quenchS x its buried share: no flame, the glow dims with it;
                    // at 1 it is out for good, cold and quenchWet wet. Dug out sooner it glows on, weaker (cooler, wetter) by the share quenched
                    float qb = g.Buried ? 1f : g.Cover >= s.coverOutShare ? g.Cover : 0f;
                    if (qb > 0f && s.quenchS > 0f && (g.S == SegState.Burning || g.S == SegState.Ember))
                    {
                        g.Quench = Mathf.Min(1f, g.Quench + qb * dt / s.quenchS); g.Water = Mathf.Max(g.Water, Mathf.Min(s.quenchWet * g.Quench, s.soakMaxWet) * g.Kg);
                        if (g.Quench >= 1f) { g.S = SegState.Cold; g.Heat = 0f; g.Kw = 0f; g.Q = g.QOther = 0f; } /* H2 (12-20): its heat input goes with it, or a far piece that skips its heat pass keeps the old fire's and relights */ else { g.S = SegState.Ember; g.Heat = Mathf.Min(g.Heat, 1f - 0.7f * g.Quench); }
                        p.S[i] = g; continue;
                    }
                    if (qb <= 0f && g.Quench > 0f) g.Quench = Mathf.Max(0f, g.Quench - dt / Mathf.Max(0.1f, s.quenchRecoverS));
                    // heat dries the wood first (on the same fast clock as the burning)
                    // DRY-1: wood no flame touches (it cannot catch) dries on the drying clock, dryAwayBoost, from the heat reaching it or,
                    // past the 2 m the heat reaches, the fires' radiant heat out to the drying reach. Wood that can catch keeps dryBoost
                    // (lighting does not move). The heat melts the snow on it first (half soaks in), then dries it
                    bool away = g.S == SegState.Cold && !g.CanCatch && g.Wet > s.dryAwayTo;
                    float qa = away && Groups.Count > 0 ? AwayKw(g.At, p.Held, side) * open : 0f;
                    float hj = (away ? Mathf.Max(g.Q, qa) * s.dryAwayBoost : g.Q * s.dryBoost) * s.burnSpeed * dt;
                    // PERF S2: cold wood with no heat in it, none reaching it and nothing drying it only gathers snow (or soaks, or dries
                    // under a roof): the rest below leaves it as it is (its heat stays exactly 0), so skip the catch, cooling and state work.
                    // Same results bit for bit (FastPathSameAsFull); NoFastPath runs the full path for that test.
                    if (!NoFastPath && g.S == SegState.Cold && g.Heat <= 0f && g.Q == 0f && hj == 0f)
                    {
                        if (g.Roofed && g.Wet > s.roofDryTo) g.Water = Mathf.Max(s.roofDryTo * g.Kg, g.Water - s.roofDryPerS * g.Kg * dt);
                        if (g.Charred && g.Cover > 0.5f) g.Water = Mathf.Max(g.Water, Mathf.Min(g.Water + snowKgS * dt, s.soakMaxWet * g.Kg));
                        else g.SnowKg = Mathf.Min(g.SnowKg + snowKgS * dt, s.snowCapKgM2 * side);
                        g.Heat = 0f; p.S[i] = g; continue;
                    }
                    float wet = g.Wet, rate = Mathf.Max(1e-3f, g.Rate), self = s.selfShare * (g.S == SegState.Burning ? g.Kw / rate : g.Kw), cap = CatchCap(p.FireCm, wet), cool = coolW * coolCm;
                    if (g.SnowKg > 0f && hj > 0f) { float m = Mathf.Min(g.SnowKg, hj / s.meltKjPerKg); g.SnowKg -= m; hj -= m * s.meltKjPerKg; g.Water = Mathf.Max(g.Water, Mathf.Min(g.Water + m * s.meltWetShare, s.soakMaxWet * g.Kg)); }
                    if (g.Water > 0f && hj > 0f) { float dk = Mathf.Min(g.Water, hj / s.dryKjPerKg); g.Water -= dk; g.DryKgS = dk / dt; }
                    else if (g.Roofed && g.S == SegState.Cold && g.Q <= 0f && g.Wet > s.roofDryTo) g.Water = Mathf.Max(s.roofDryTo * g.Kg, g.Water - s.roofDryPerS * g.Kg * dt);
                    switch (g.S)
                    {
                        case SegState.Cold:
                            // DRY-1: it sits on the wood as snow; burnt wood buried in the snow lies in the slush its own heat made, and soaks as before
                            if (g.Charred && g.Cover > 0.5f) g.Water = Mathf.Max(g.Water, Mathf.Min(g.Water + snowKgS * dt, s.soakMaxWet * g.Kg));
                            else g.SnowKg = Mathf.Min(g.SnowKg + snowKgS * dt, s.snowCapKgM2 * side);
                            { float h0 = g.Heat; g.Heat = HeatRule.Catching(g.Heat, g.Q, cool, cap, dt); // HEAT-1: the shared step, unchanged
                              // SURE-CATCH: fresh wood touching a flame or hot embers never stalls short of ignition; burnt (charred) wood keeps the old rule, so two dying pieces cannot relight each other for ever; the wind's strip keeps its say (none of this at windStripFullMs: a lay in a gale still will not take)
                              if (g.HotTouch != 0 && !g.Charred && s.sureCatchS > 0f) g.Heat = Mathf.Max(g.Heat, h0 + dt * (1f - Mathf.InverseLerp(s.windStripFromMs, s.windStripFullMs, wMs)) / ((g.HotTouch == 1 ? s.sureCatchS : Mathf.Max(s.sureCatchS, s.sureCatchEmberS)) * (1f + s.wetSlow * Mathf.Max(0f, wet)))); }
                            if (!g.CanCatch) g.Heat = Mathf.Min(g.Heat, s.noContactHeatMax); // FOREST step 6: heat alone, under the threshold, never lights it
                            if (g.Heat >= 1f && g.Wet < s.smotherWet && !smothered && !noCatch) { g.S = SegState.Burning; g.Heat = 1f; g.Charred = true; }
                            break;
                        case SegState.Burning:
                            g.Heat = 1f;
                            { float c = 2f * Mathf.Sqrt(g.Kg0) / life, was = g.Kg; g.Kg = Mathf.Max(0f, g.Kg - c * Mathf.Sqrt(g.Kg) * dt * s.burnSpeed / Mathf.Max(0.1f, s.fuelLastsMul) * rate * eat); if (was > 0f) { float lost = g.Water * (1f - g.Kg / was); g.Water -= lost; g.DryKgS += lost / dt; } }
                            if (g.Kg <= s.emberShare * g.Kg0 || g.QOther + self - snowKw < (s.windEatPerMs > 0f && InBigFire(g.At) ? need / keepW : need) || g.Wet >= s.smotherWet || smothered) g.S = SegState.Ember;
                            break;
                        case SegState.Ember:
                            if (g.Buried) self = 0f; // no air: the glow dies
                            g.Heat = HeatRule.Catching(g.Heat, g.Q, self, cool, cap, dt, snowKw, s.emberSnowShare, coverKw); // HEAT-1: the shared step, unchanged
                            g.Kg = Mathf.Max(0f, g.Kg - Mathf.Min(g.Kg, s.emberShare * g.Kg0) / emberLife * dt * s.burnSpeed / Mathf.Max(0.1f, s.fuelLastsMul) * rate * eat);
                            if (g.HoldStep == stepN + 1 && !g.Buried) { g.Kg = Mathf.Max(g.Kg, 0.021f * g.Kg0); g.Heat = Mathf.Max(g.Heat, 0.3f); } // EMBER-HOLD: it lives until the wood on it takes
                            if (g.Kg <= 0.02f * g.Kg0) { AshOut.Burnt(this, p, g); g.S = SegState.Ash; g.Kg = 0f; g.Kw = 0f; }
                            else if (g.Heat < 0.3f) g.S = SegState.Cold; // out: charred wood, it can catch again
                            else if (g.Kg > s.emberShare * g.Kg0 && g.QOther + self - snowKw >= need * 1.2f && g.Wet < s.smotherWet && !smothered) g.S = SegState.Burning;
                            break;
                    }
                    p.S[i] = g;
                }
                if (sleepOn) TrySleep(p);
            }
            if (Traces.Count > 0) TraceEnd(stepN, live.Count);
            for (int k = Pieces.Count - 1; k >= 0; k--) if (!Pieces[k].Asleep && Pieces[k].AllAsh && !Pieces[k].Held) Pieces.RemoveAt(k);
            PartMs[2] = sw.Elapsed.TotalMilliseconds - t0; t0 += PartMs[2];
            MakeGroups(); HotSegs = hot.Count;
            StepMs = sw.Elapsed.TotalMilliseconds; PartMs[3] = StepMs - t0; StepGcs = GC.CollectionCount(0) - gc0;
        }
        // PERF-1: the heat reaching each segment of one piece from the live segments listed (indices into live, in live's order)
        [NonSerialized] public int WindAsked;                // LAG-1: pieces whose wind was worked out in the last step
        /// <summary>WIND-1's eat: the burn-away x this at a piece with wMs of wind after its shelter (the away fire asks the same, fire.away_wind)</summary>
        public float WindEat(float wMs) => 1f + Mathf.Max(0f, Set.windEatPerMs) * Mathf.Min(wMs, 12f);
        /// <summary>The wind at a piece after its shelter, given the open wind there, m/s (the away fire keeps it at the freeze)</summary>
        public float ShelteredWind(WoodPiece p, float openMs) => WindAt(p, openMs);
        /// <summary>WIND-1 (home 12-29): the wind at a place for the live step (the way it blows, flat, and m/s in the open); null: the one wind Step is given, as before</summary>
        public Func<Vector3, (Vector2 toward, float ms)> WindHook;
        float OpenAt(WoodPiece p, float windMs) => OpenAt(p.Mid, windMs);
        float OpenAt(Vector3 at, float windMs) => WindHook != null ? Mathf.Max(0f, WindHook(at).ms) : windMs;
        Vector2 TowardAt(WoodPiece p, Vector2 windToward) { if (WindHook == null) return windToward; var t = WindHook(p.Mid).toward; return t.sqrMagnitude > 1e-8f ? t.normalized : windToward; }
        float WindAt(WoodPiece p, float windMs) { windMs = OpenAt(p, windMs); if (Snow == null || p.Held) return windMs; WindAsked++; var m = p.Mid; return windMs * (1f - Mathf.Clamp01(Snow.ShelterAt(new Vector2(m.x, m.z)))); }
        // the same first distance test HeatPiece makes: with nothing passing it, no heat, touch or catch comes out of that pass whatever the wind
        // SMALL-DROPS-LOOK-1: the radius the fat look adds to a piece, m (null: none). Like SizeLook, it comes off every gap the fire counts
        public static Func<WoodPiece, float> ExtraR;

        // FIRE-FAT-STICKS-1 (the director 29 Dec, "Let the fat stick burn longer"): switch fire.fat_sticks, off = the fire as before. On, sticks and
        // kindling burn as thick as the rows drops.stick and drops.kindling make them look (the same number, FireKHook, set by the loop) and hold that
        // much more wood (x the number squared). Only the fire's count changes: Cm, R, the drawn size, the bodies and the gaps (ExtraR) stay as they are.
        public static bool FatSticksOn;
        public static Func<string, float> FireKHook;
        public static float FireK(string kind) => FatSticksOn && FireKHook != null && (kind == "stick" || kind == "twig") ? Mathf.Max(0.1f, FireKHook(kind)) : 1f;
        // FIRE-WEIGHT-1 (the director 30 Dec: "Fire uses the drawn weight. I will fine tune the size later"): switch haul.one_weight. Off, the fire
        // counts each piece as before (FireK). On, every wood piece burns as thick as it is drawn: the land's wood size (SizeLook.Wood) x the
        // piece's own look (DrawnHook: the fat drops, a bundle), so it holds that much more wood (x the factor squared). That one wood is the
        // weight the pack, the arms, the drag and the bodies read: one weight. Nothing is retuned: burn rate, heat per kg and sizes stay, so
        // a piece's burn, catch and warmth follow its weight. Stone and planks are drawn as the fire counts them and stay.
        public static bool OneWeightOn;
        public static Func<WoodPiece, float> DrawnHook; // the piece's own drawn radius factor (WoodFireRig.RadiusHook; null = 1)
        /// <summary>How many times thicker the fire counts this piece than its Cm: FireK by kind, or with haul.one_weight on its drawn thickness</summary>
        public static float FireKOf(WoodPiece p) => OneWeightOn && !p.Stone && p.Kind != "plank" ? Mathf.Max(0.1f, GE.Survival.Core.SizeLook.Wood * (DrawnHook != null ? DrawnHook(p) : 1f)) : FireK(p.Kind);
        bool oneWeightWas; // the switch as the fuel was last set
        /// <summary>A match cannot light it: off, thicker than tinderCm (as before); on, the fire's thickness at fatMatchCm or more</summary>
        public bool MatchTooThick(WoodPiece p) => FatSticksOn ? p.Cm * FireK(p.Kind) >= Set.fatMatchCm : p.Cm > Set.tinderCm; // PLAY-FIX-6 (home 1 Jan): the match asks how thin the wood itself is (its own cm x the kind's factor), never the drawn bundle; the burned weight is untouched
        /// <summary>FIRE-FAT-STICKS-1: cold, whole pieces take the fuel of the fire's thickness now (the switch or the drops rows changed); a piece
        /// that has burned, charred or lost wood keeps what it has</summary>
        public void FireThickAgain()
        {
            foreach (var p in Pieces)
            {
                if (p.Stone) continue;
                float thin = Mathf.PI * p.R * p.R * p.Len * DensityOf(p.Kind), had = 0f; bool whole = true;
                foreach (var g in p.S) { had += g.Kg0; if (g.S != SegState.Cold || g.Charred || g.Kg < g.Kg0 - 1e-6f) whole = false; }
                if (!whole || thin <= 0f || had <= 0f) continue;
                float k = FireKOf(p), m = thin * k * k / had; if (Mathf.Abs(m - 1f) < 1e-4f) continue;
                for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; g.Kg *= m; g.Kg0 *= m; g.Water *= m; p.S[i] = g; }
            }
        }
        static float Fat(WoodPiece p) => ExtraR != null ? ExtraR(p) : 0f;
        bool HotInReach(WoodPiece p, List<int> from)
        {
            foreach (int ix in from) { var (lp, li) = live[ix]; float r = Set.reachM + 0.5f + (lp == p ? 0f : (GE.Survival.Core.SizeLook.Wood - 1f) * (p.R + lp.R) + Fat(p) + Fat(lp)); var at = lp.S[li].At; for (int i = 0; i < p.S.Length; i++) if ((p.S[i].At - at).sqrMagnitude <= r * r) return true; }
            return false;
        }
        static bool UsesWind(WoodPiece p)
        {
            for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; if (g.S == SegState.Burning || g.S == SegState.Ember || g.S == SegState.Cold && (g.Heat > 0f || g.Q != 0f || g.QOther != 0f || g.HotTouch != 0)) return true; }
            return false;
        }
        // LAG-1 C: the pieces as a set, made anew at each call (many places change the list); ask it, do not keep it
        readonly HashSet<WoodPiece> pieceSet = new HashSet<WoodPiece>();
        public HashSet<WoodPiece> PieceSet() { pieceSet.Clear(); foreach (var p in Pieces) pieceSet.Add(p); return pieceSet; }
        // the keys of d that are no longer in the list, in d's own order: by the set or by the list, the same answer
        public void NotThere<T>(Dictionary<WoodPiece, T> d, List<WoodPiece> gone)
        {
            gone.Clear(); if (d.Count == 0) return; var there = Set.quickLookup ? PieceSet() : null;
            foreach (var kv in d) if (!(there != null ? there.Contains(kv.Key) : Pieces.Contains(kv.Key))) gone.Add(kv.Key);
        }
        void HeatPiece(WoodPiece p, float wMs, float windF, Vector2 windToward, List<int> from)
        {
            var s = Set;
            for (int i = 0; i < p.S.Length; i++)
            {
                var g = p.S[i]; g.Q = g.QOther = 0f; g.CanCatch = false; g.HotTouch = 0; byte hot = 0; if (g.S == SegState.Ash) { p.S[i] = g; continue; }
                float q = 0f, qo = 0f; bool can = false; bool holds = s.emberHolds && s.sureCatchS > 0f && g.S == SegState.Cold && !g.Charred && g.Wet < s.smotherWet && !g.Buried && g.Cover < s.coverOutShare && wMs < s.windStripFullMs && !(HeldNeverCatch && (p.Held || p.Carried));
                SegEnds(p, i, out var b0, out var b1); float side = p.FireCm / 100f * p.Len / p.S.Length, along = Mathf.Min(1f, Mathf.Pow(s.alongFullCm / Mathf.Max(0.1f, p.FireCm), s.alongPow));
                foreach (int ix in from)
                {
                    var (lp, li) = live[ix];
                    if (lp == p && li == i) continue; if (lp.Held != p.Held && !p.Held) continue;
                    // SIZE-C: wood drawn thicker rests further apart; the extra drawn radius comes off the distance, so the heat sees the gaps it saw
                    float ex = lp == p ? 0f : (GE.Survival.Core.SizeLook.Wood - 1f) * (p.R + lp.R) + Fat(p) + Fat(lp);
                    var src = lp.S[li]; if ((g.At - src.At).sqrMagnitude > (s.reachM + 0.5f + ex) * (s.reachM + 0.5f + ex)) continue;
                    SegEnds(lp, li, out var a0, out var a1); Closest(a0, a1, b0, b1, out var ca, out var cb);
                    var d3 = cb - ca; float dist = Mathf.Max(1e-4f, d3.magnitude - ex), gap = Mathf.Max(0f, dist - p.R - lp.R);
                    if (gap > s.reachM) continue;
                    float up = dist > 1e-4f ? Mathf.Clamp01(d3.y / dist) : 0f, reach = s.flameM * (1f + s.upReach * up);
                    float wind = 1f; if (windF > 0f && dist > 1e-3f) { var h = new Vector2(d3.x, d3.z); float hm = h.magnitude; if (hm > 1e-3f) wind = Mathf.Max(0.2f, 1f + s.windPush * windF * Vector2.Dot(h / hm, windToward)); }
                    // EMBER-BED (director 12-17): wood lying on the ember bed takes its heat whatever the wind (no upwind cut; the ember's own kW,
                    // which falls with its heat, still decides: a dying bed stays too weak)
                    if (src.S == SegState.Ember && gap <= s.contactGapM) wind = Mathf.Max(wind, 1f);
                    float touch = s.contactShare / (1f + (gap / reach) * (gap / reach));
                    if (lp == p || gap <= s.contactGapM * (1f + s.upReach * up) || (src.P >= s.throwP && Thrown(d3, gap, wMs, windToward))) can = true;
                    if (lp != p && hot != 1 && gap <= s.sureGapM * (1f + s.upReach * up)) hot = src.S == SegState.Burning ? (byte)1 : src.S == SegState.Ember ? (byte)2 : hot;
                    if (holds && lp != p && src.S == SegState.Ember && gap <= s.sureGapM * (1f + s.upReach * up)) lp.S[li].HoldStep = stepN + 1;
                    float d = Mathf.Max(0.1f, dist), rad = s.radShare * side / (4f * Mathf.PI * d * d);
                    float add = src.Kw * (touch + rad) * wind; if (lp != p) { q += add; qo += add; } else q += add * along;
                }
                float cap = s.takeMaxKw * FireSizeAt(g.At, p.Held, g.S == SegState.Cold ? wMs : Mathf.Min(wMs, s.hotStripMaxMs));
                g.Q = cap * Tanh(q / cap); g.QOther = cap * Tanh(qo / cap); g.CanCatch = can || hot != 0; g.HotTouch = hot; p.S[i] = g;
            }
        }

        // ---------------- PERF-1: the live-segment grid ----------------
        [NonSerialized] public bool NoFastPath;              // true: every segment takes the full burn path (the fast-path test)
        [NonSerialized] public bool OldPass;                 // true: the old all-pairs passes (the equivalence test, A/B runs)
        readonly List<int> allIdx = new List<int>(), cand = new List<int>();
        readonly Dictionary<long, List<int>> cells = new Dictionary<long, List<int>>(); readonly List<List<int>> cellPool = new List<List<int>>(); int cellUsed; float cellInv = 1f;
        static long CellKey(int x, int y, int z) => ((long)(x & 0x1FFFFF) << 42) | ((long)(y & 0x1FFFFF) << 21) | (long)(z & 0x1FFFFF);
        void GridClear() { cells.Clear(); cellUsed = 0; }
        void GridAdd(Vector3 at, int ix)
        {
            long k = CellKey(Mathf.FloorToInt(at.x * cellInv), Mathf.FloorToInt(at.y * cellInv), Mathf.FloorToInt(at.z * cellInv));
            if (!cells.TryGetValue(k, out var l)) { if (cellUsed == cellPool.Count) cellPool.Add(new List<int>()); l = cellPool[cellUsed++]; l.Clear(); cells[k] = l; }
            l.Add(ix);
        }
        void GridBuild(float cell) { GridClear(); cellInv = 1f / cell; for (int k = 0; k < live.Count; k++) GridAdd(live[k].p.S[live[k].i].At, k); }
        // every index in the cells the box touches (a superset of what lies in the box)
        void GridQuery(Vector3 lo, Vector3 hi, List<int> into, int ring = 0)
        {
            int x0 = Mathf.FloorToInt(lo.x * cellInv) - ring, x1 = Mathf.FloorToInt(hi.x * cellInv) + ring, y0 = Mathf.FloorToInt(lo.y * cellInv) - ring, y1 = Mathf.FloorToInt(hi.y * cellInv) + ring, z0 = Mathf.FloorToInt(lo.z * cellInv) - ring, z1 = Mathf.FloorToInt(hi.z * cellInv) + ring;
            if ((long)(x1 - x0 + 1) * (y1 - y0 + 1) * (z1 - z0 + 1) > cells.Count) { foreach (var l in cells.Values) into.AddRange(l); return; } // a box bigger than the fire: all of it
            for (int x = x0; x <= x1; x++) for (int y = y0; y <= y1; y++) for (int z = z0; z <= z1; z++) if (cells.TryGetValue(CellKey(x, y, z), out var l)) into.AddRange(l);
        }
        // LAG-MEND-A: whether the list holds the same pieces in the same order as when it was last asked (many places change it)
        public sealed class ListWatch
        {
            readonly List<WoodPiece> was = new List<WoodPiece>();
            public bool Same(List<WoodPiece> l)
            {
                bool same = was.Count == l.Count; for (int k = 0; same && k < l.Count; k++) same = ReferenceEquals(was[k], l[k]);
                if (!same) { was.Clear(); was.AddRange(l); } return same;
            }
            public void Forget() => was.Clear();
        }
        // PERF-1: a piece was moved by something outside the model (the rig's physics rest, a throw): it works out its heat on the next
        // step even when far from any flame (the far-piece skip waits for a move it would otherwise only see by its middle)
        public void Moved(WoodPiece p) { if (p != null) { Rouse(p); p.QAt = new Vector3(1e9f, 0f, 0f); } }

        // ---------------- LAG-MEND-A: cold wood with no heat in reach sleeps ----------------
        // A piece sleeps once it has been calm for CalmSteps steps: lying, stone cold, nothing hot anywhere it could feel. Asleep it takes
        // no part in the step but its share of the falling snow, every SnowTurn steps (never all the pieces at once). It wakes in the
        // same step in which a live segment or a fire's drying heat comes in reach, when it was moved or taken up, or when anything lit
        // or warmed it from outside; from then on it is worked out as if it had never slept.
        const int CalmSteps = 8, SnowTurn = 16; const float WarmCell = 2f;
        bool sleepOn, hadLive; double fellSum, timeSum; readonly HashSet<long> warm = new HashSet<long>();
        [NonSerialized] public int Sleepers;                 // asleep after the last wake test
        public bool SleepOn => sleepOn;
        void WarmMark(Vector3 at, float r)
        {
            int x0 = Mathf.FloorToInt((at.x - r) / WarmCell), x1 = Mathf.FloorToInt((at.x + r) / WarmCell), z0 = Mathf.FloorToInt((at.z - r) / WarmCell), z1 = Mathf.FloorToInt((at.z + r) / WarmCell);
            for (int x = x0; x <= x1; x++) for (int z = z0; z <= z1; z++) warm.Add(CellKey(x, 0, z));
        }
        bool WarmAt(WoodPiece p)
        {
            if (warm.Count == 0) return false; float r = p.R;
            int x0 = Mathf.FloorToInt((Mathf.Min(p.A.x, p.B.x) - r) / WarmCell), x1 = Mathf.FloorToInt((Mathf.Max(p.A.x, p.B.x) + r) / WarmCell), z0 = Mathf.FloorToInt((Mathf.Min(p.A.z, p.B.z) - r) / WarmCell), z1 = Mathf.FloorToInt((Mathf.Max(p.A.z, p.B.z) + r) / WarmCell);
            for (int x = x0; x <= x1; x++) for (int z = z0; z <= z1; z++) if (warm.Contains(CellKey(x, 0, z))) return true;
            return false;
        }
        static bool SegCalm(in WoodSeg g) => g.S == SegState.Ash || g.S == SegState.Cold && g.Heat <= 0f && g.Q == 0f && g.QOther == 0f && g.HotTouch == 0 && !g.CanCatch && g.Kw == 0f && g.DryKgS == 0f && g.Quench == 0f && g.MeltKg == 0f;
        // before the step: what changed from outside wakes (moved, taken up, lit, warmed); a piece that left the list and came back starts anew
        void SleepScan()
        {
            sleepOn = Set.coldWoodSleeps && !OldPass && !NoFastPath && Traces.Count == 0;
            foreach (var p in Pieces)
            {
                if (p.SeenStep != stepN - 1) { p.Asleep = false; p.Calm = 0; }
                if (!p.Asleep) continue;
                bool wake = !sleepOn || !p.Resting; bool ash = true; // ash: something outside burned it away (a fire worked out while he was gone): it goes, and what lay on it falls
                for (int i = 0; !wake && i < p.S.Length; i++) { ref var g = ref p.S[i]; ash &= g.S == SegState.Ash; wake = g.S == SegState.Burning || g.S == SegState.Ember || g.Heat > 0f; }
                if (wake || ash) Rouse(p);
            }
        }
        // what gives off heat now, and how far: the cells the heat pass asks (up to two of its cells away), and each fire's drying reach
        void WarmWake(float reachQ, bool nearHeat, float windMs)
        {
            warm.Clear(); Sleepers = 0;
            foreach (var (lp, li) in live) if (!lp.Held) WarmMark(lp.S[li].At, 2f * reachQ + 0.01f);
            foreach (var g in Groups) if (!g.Held && g.Kw > 0f) WarmMark(g.At, Mathf.Max(DryReachM(Set, g.Kw), g.Radius + 0.2f) + 0.01f);
            for (int k = 0; k < Pieces.Count; k++) { var p = Pieces[k]; if (!p.Asleep) continue; if (WarmAt(p)) { Rouse(p); pw[k] = nearHeat ? -1f : WindAt(p, windMs); } else Sleepers++; }
        }
        void Rouse(WoodPiece p)
        {
            p.Calm = 0; if (!p.Asleep) return; GiveSnow(p, false); p.Asleep = false;
            p.QAt = hadLive ? (p.SleepA + p.SleepB) * 0.5f : new Vector3(1e9f, 0f, 0f); // as the far-piece skip would have left it
        }
        void TrySleep(WoodPiece p)
        {
            bool calm = !p.Held && !p.Carried && !WarmAt(p) && !p.AllAsh; for (int i = 0; calm && i < p.S.Length; i++) calm = SegCalm(p.S[i]);
            if (!calm) { p.Calm = 0; return; }
            if (++p.Calm < CalmSteps) return;
            p.Asleep = true; p.SleepA = p.A; p.SleepB = p.B; p.FellSeen = fellSum; p.TimeSeen = timeSum;
        }
        // the snow (and the drying under a roof) owed since its last turn, as the step's fast path gives it; look: see how the snow stands
        // round it now, and count what fell by the middle of then and now
        void GiveSnow(WoodPiece p, bool look)
        {
            var s = Set; float fell = (float)(fellSum - p.FellSeen), t = (float)(timeSum - p.TimeSeen), side = p.Cm / 100f * p.Len / p.S.Length; p.FellSeen = fellSum; p.TimeSeen = timeSum; p.SnowTurns++;
            for (int i = 0; i < p.S.Length; i++)
            {
                var g = p.S[i]; if (g.S == SegState.Ash) continue; float was = g.Cover;
                if (look)
                {
                    g.Roofed = Roofs.Count > 0 && RoofedAt(g.At);
                    if (Snow != null) { float rs = SegR(p, i), c = Snow.SurfaceAt(new Vector2(g.At.x, g.At.z)) - Pits.Drop(this, new Vector2(g.At.x, g.At.z)) - g.At.y; g.Cover = Mathf.Clamp01(c / Mathf.Max(rs, s.coverMinM)); g.Buried = c >= rs + s.buryOverM; }
                }
                float snow = NoFallOn(p, g) ? 0f : fell * side * (1f - 0.5f * (was + g.Cover)); // TRUNK-MERGE-1: sleeping wood asks ROOF-1's roof too (null hooks: g.Roofed, as before)
                if (g.Roofed && g.Wet > s.roofDryTo) g.Water = Mathf.Max(s.roofDryTo * g.Kg, g.Water - s.roofDryPerS * g.Kg * t);
                if (g.Charred && g.Cover > 0.5f) g.Water = Mathf.Max(g.Water, Mathf.Min(g.Water + snow, s.soakMaxWet * g.Kg));
                else g.SnowKg = Mathf.Min(g.SnowKg + snow, s.snowCapKgM2 * side);
                p.S[i] = g;
            }
        }

        // PERF S2: pieces near a stick on the ground plane, for the rig's rest pass (Settle asked every piece about every other piece:
        // 152 ms a call at 500 trunks). BuildNear files each piece in the 2 m cells its xz box touches; PiecesNear gives each piece
        // once whose xz box, grown by r, overlaps the stick's (a superset of the pieces within r). Only x and z are filed, so the grid
        // stays right while pieces only move up or down (Settle); build it again after anything moves a piece sideways or adds one.
        const float NearCell = 2f;
        readonly Dictionary<long, List<WoodPiece>> nearCells = new Dictionary<long, List<WoodPiece>>();
        readonly Stack<List<WoodPiece>> nearPool = new Stack<List<WoodPiece>>();
        readonly HashSet<WoodPiece> nearSeen = new HashSet<WoodPiece>();
        float nearPad;
        public void BuildNear()
        {
            foreach (var l in nearCells.Values) { l.Clear(); nearPool.Push(l); }
            nearCells.Clear(); nearPad = 0f;
            foreach (var p in Pieces)
            {
                nearPad = Mathf.Max(nearPad, p.R);
                int x0 = Mathf.FloorToInt(Mathf.Min(p.A.x, p.B.x) / NearCell), x1 = Mathf.FloorToInt(Mathf.Max(p.A.x, p.B.x) / NearCell);
                int z0 = Mathf.FloorToInt(Mathf.Min(p.A.z, p.B.z) / NearCell), z1 = Mathf.FloorToInt(Mathf.Max(p.A.z, p.B.z) / NearCell);
                for (int x = x0; x <= x1; x++) for (int z = z0; z <= z1; z++)
                {
                    long k = CellKey(x, 0, z);
                    if (!nearCells.TryGetValue(k, out var l)) { l = nearPool.Count > 0 ? nearPool.Pop() : new List<WoodPiece>(); nearCells[k] = l; }
                    l.Add(p);
                }
            }
        }
        public void PiecesNear(Vector3 a, Vector3 b, float r, List<WoodPiece> into)
        {
            into.Clear(); nearSeen.Clear(); float g = r + nearPad;
            int x0 = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - g) / NearCell), x1 = Mathf.FloorToInt((Mathf.Max(a.x, b.x) + g) / NearCell);
            int z0 = Mathf.FloorToInt((Mathf.Min(a.z, b.z) - g) / NearCell), z1 = Mathf.FloorToInt((Mathf.Max(a.z, b.z) + g) / NearCell);
            for (int x = x0; x <= x1; x++) for (int z = z0; z <= z1; z++)
                if (nearCells.TryGetValue(CellKey(x, 0, z), out var l)) foreach (var p in l) if (nearSeen.Add(p)) into.Add(p);
        }

        // FIRE step 4: the snow on the fire. The one grid piles up round and over the wood as it falls and drifts; each hot segment
        // melts the snow at its place with the share of its output that goes down (all of it once the snow covers it), and a covered
        // one soaks up part of what it melts. Cover = how far the snow surface stands up its side; over its top it is buried
        // the radius a segment has left (burnt wood thins; the rig rests and draws pieces at this, so the snow must measure it too)
        public static float SegR(WoodPiece p, int i) { var s = p.S[i]; return p.R * Mathf.Sqrt(Mathf.Clamp(s.Kg0 > 0f ? s.Kg / s.Kg0 : 0f, 0.2f, 1f)); }
        void SnowCover(float dt)
        {
            var s = Set; snowAcc += dt; bool write = snowAcc >= s.snowEveryS; if (write) snowAcc = 0f;
            Pits.Step(this, dt, write);
            foreach (var p in Pieces)
            {
                if (p.Asleep) continue;
                if (p.Held) { for (int i = 0; i < p.S.Length; i++) { var h = p.S[i]; h.Cover = 0f; h.Buried = false; p.S[i] = h; } continue; }
                float r = Mathf.Max(s.meltRadiusM, p.R + 0.1f), area = Mathf.PI * r * r;
                for (int i = 0; i < p.S.Length; i++)
                {
                    var g = p.S[i]; if (g.S == SegState.Ash) continue;
                    float rs = SegR(p, i); var xz = new Vector2(g.At.x, g.At.z); float c = Snow.SurfaceAt(xz) - Pits.Drop(this, xz) - g.At.y;
                    // COVER-AXIS (Lead 12-13, Coder 4): cover = snow standing over the piece's middle line, over its radius (at least
                    // coverMinM): wood resting ON the snow (sunk a few mm, a print's rim) is not covered; a twig needs about as much snow
                    // over it as its size says, not 8 mm. Buried = the snow over its top by buryOverM (unchanged)
                    g.Cover = Mathf.Clamp01(c / Mathf.Max(rs, s.coverMinM)); g.Buried = c >= rs + s.buryOverM;
                    if (g.Kw > 0f)
                    {
                        float kg = g.Kw * (s.meltShare + (1f - s.meltShare) * g.Cover) * dt / s.meltKjPerKg;
                        g.MeltKg += kg; g.Water = Mathf.Max(g.Water, Mathf.Min(g.Water + kg * s.meltWetShare * g.Cover, s.soakMaxWet * g.Kg));
                    }
                    if (write && g.MeltKg > 0f) { if (!Pits.Took(xz, g.MeltKg / (s.snowRho * area))) Snow.Melt(xz, r, g.MeltKg / (s.snowRho * area)); MeltedKg += g.MeltKg; g.MeltKg = 0f; }
                    p.S[i] = g;
                }
            }
        }

        // the size factor of the fire this point sits in (last step's fires; none near: 1). Wood already alight feels the strip only up to hotStripMaxMs
        float FireSizeAt(Vector3 at, bool held, float windMs)
        {
            WoodGroup best = null; float bd = 0.4f;
            foreach (var g in Groups) { if (g.Held != held && !held) continue; float d = Vector3.Distance(at, g.At) - g.Radius; if (d < bd) { bd = d; best = g; } }
            return best == null ? 1f : SizeFactor(best.Kw - best.EmberKw * (1f - Set.emberSizeShare), windMs);
        }

        static float Tanh(float x) { float e = Mathf.Exp(-2f * Mathf.Abs(x)); return Mathf.Sign(x) * (1f - e) / (1f + e); }
        public static void SegEnds(WoodPiece p, int i, out Vector3 a, out Vector3 b) { int n = p.S.Length; a = Vector3.Lerp(p.A, p.B, (float)i / n); b = Vector3.Lerp(p.A, p.B, (float)(i + 1) / n); }
        // the closest points of two line pieces p1..q1 and p2..q2
        public static void Closest(Vector3 p1, Vector3 q1, Vector3 p2, Vector3 q2, out Vector3 c1, out Vector3 c2)
        {
            Vector3 d1 = q1 - p1, d2 = q2 - p2, r = p1 - p2; float a = Vector3.Dot(d1, d1), e = Vector3.Dot(d2, d2), f = Vector3.Dot(d2, r), sN, tN;
            if (a < 1e-9f && e < 1e-9f) { c1 = p1; c2 = p2; return; }
            if (a < 1e-9f) { sN = 0f; tN = Mathf.Clamp01(f / e); }
            else
            {
                float c = Vector3.Dot(d1, r);
                if (e < 1e-9f) { tN = 0f; sN = Mathf.Clamp01(-c / a); }
                else
                {
                    float b = Vector3.Dot(d1, d2), den = a * e - b * b;
                    sN = den > 1e-9f ? Mathf.Clamp01((b * f - c * e) / den) : 0f; tN = (b * sN + f) / e;
                    if (tN < 0f) { tN = 0f; sN = Mathf.Clamp01(-c / a); } else if (tN > 1f) { tN = 1f; sN = Mathf.Clamp01((b - c) / a); }
                }
            }
            c1 = p1 + d1 * sN; c2 = p2 + d2 * tN;
        }

        // the fires: segments giving off heat, linked when closer than groupM (gap between surfaces)
        readonly Dictionary<int, WoodGroup> byRoot = new Dictionary<int, WoodGroup>(); readonly List<WoodGroup> pool = new List<WoodGroup>();
        readonly List<int> parent = new List<int>(); readonly List<(WoodPiece p, int i)> hot = new List<(WoodPiece, int)>();
        int Find(int a) { while (parent[a] != a) { parent[a] = parent[parent[a]]; a = parent[a]; } return a; }
        void MakeGroups()
        {
            Groups.Clear(); hot.Clear(); parent.Clear();
            foreach (var p in Pieces) { if (p.Asleep) continue; for (int i = 0; i < p.S.Length; i++) if (p.S[i].Kw > 0f && p.S[i].S != SegState.Ash) { hot.Add((p, i)); parent.Add(parent.Count); } }
            if (OldPass)
            {
                for (int a = 0; a < hot.Count; a++)
                    for (int b = a + 1; b < hot.Count; b++)
                    {
                        if (hot[a].p == hot[b].p) { parent[Find(a)] = Find(b); continue; }
                        if (hot[a].p.Held != hot[b].p.Held) continue;
                        float gap = Vector3.Distance(hot[a].p.S[hot[a].i].At, hot[b].p.S[hot[b].i].At) - (hot[a].p.R + hot[b].p.R) * GE.Survival.Core.SizeLook.Wood - Fat(hot[a].p) - Fat(hot[b].p);
                        if (gap < Set.groupM) parent[Find(a)] = Find(b);
                    }
            }
            else
            {
                // PERF-1: the same joins on a grid. A piece's hot segments sit together in the list: each joins the one before (the same
                // partition as joining every pair of them); other pieces only within groupM + both radii, so cells of groupM + 2 x the
                // thickest radius hold every pair that can join. The groups come out the same (only the roots' numbers differ)
                float maxR = 0f; foreach (var h in hot) maxR = Mathf.Max(maxR, h.p.R * GE.Survival.Core.SizeLook.Wood + Fat(h.p));
                for (int a = 1; a < hot.Count; a++) if (hot[a].p == hot[a - 1].p) parent[Find(a)] = Find(a - 1);
                GridClear(); cellInv = 1f / Mathf.Max(0.05f, Set.groupM + 2f * maxR + 1e-3f);
                for (int a = 0; a < hot.Count; a++) GridAdd(hot[a].p.S[hot[a].i].At, a);
                for (int a = 0; a < hot.Count; a++)
                {
                    var pa = hot[a].p; var at = pa.S[hot[a].i].At; cand.Clear(); GridQuery(at, at, cand, 1);
                    foreach (int b in cand)
                    {
                        if (b <= a || hot[b].p == pa || hot[b].p.Held != pa.Held) continue;
                        float gap = Vector3.Distance(at, hot[b].p.S[hot[b].i].At) - (pa.R + hot[b].p.R) * GE.Survival.Core.SizeLook.Wood - Fat(pa) - Fat(hot[b].p);
                        if (gap < Set.groupM) parent[Find(a)] = Find(b);
                    }
                }
            }
            byRoot.Clear(); int used = 0;
            for (int a = 0; a < hot.Count; a++)
            {
                int r = Find(a); if (!byRoot.TryGetValue(r, out var g)) { if (used == pool.Count) pool.Add(new WoodGroup()); g = pool[used++]; g.Reset(); byRoot[r] = g; g.Held = hot[a].p.Held; Groups.Add(g); }
                var s = hot[a].p.S[hot[a].i]; g.Kw += s.Kw; g.At += s.At * s.Kw; g.Segs++; if (s.S == SegState.Burning) g.Burning++; else g.EmberKw += s.Kw;
                if (g.LastPiece != hot[a].p.Id) { g.Pieces++; g.LastPiece = hot[a].p.Id; } // a piece's segments are listed together
                if (hot[a].p.Held || hot[a].p.Carried) g.CarriedKw += s.Kw;
            }
            foreach (var g in Groups)
            {
                g.At /= Mathf.Max(1e-6f, g.Kw);
                float gw = OpenAt(g.At, lastWindMs); g.WindMs = g.Held || Snow == null ? gw : gw * (1f - Mathf.Clamp01(Snow.ShelterAt(new Vector2(g.At.x, g.At.z))));
                g.P = ThrowPower(g.Kw, g.WindMs);
            }
            for (int a = 0; a < hot.Count; a++) { var g = byRoot[Find(a)]; var hp = hot[a].p; var hs = hp.S[hot[a].i]; hs.P = g.P; hp.S[hot[a].i] = hs; }
            for (int a = 0; a < hot.Count; a++) { var g = byRoot[Find(a)]; var s = hot[a].p.S[hot[a].i]; var d = s.At - g.At; g.Radius = Mathf.Max(g.Radius, new Vector2(d.x, d.z).magnitude + hot[a].p.R); SegEnds(hot[a].p, hot[a].i, out var ca, out var cb); g.Caps.Add((ca, cb, hot[a].p.R, s.S == SegState.Burning)); }
            // wood and water near each fire (for the view: steam, how much is in it)
            foreach (var g in Groups)
            {
                foreach (var p in Pieces) { if (p.Held != g.Held || p.Asleep && AsideOf(p, g)) continue; foreach (var s in p.S) { var d = s.At - g.At; if (new Vector2(d.x, d.z).magnitude > g.Radius + 0.2f) continue; g.WoodKg += s.Kg; g.WaterKg += s.Water; g.DryKgS += s.DryKgS; } }
                g.FlameM = FlameHeight(g.Kw - g.EmberKw);
            }
        }

        static bool AsideOf(WoodPiece p, WoodGroup g) { float r = g.Radius + 0.25f + p.Len * 0.5f, x = (p.A.x + p.B.x) * 0.5f - g.At.x, z = (p.A.z + p.B.z) * 0.5f - g.At.z; return x * x + z * z > r * r; } // LAG-MEND-A: none of it can be inside

        // FOREST step 6: a fire's throw power (the director's Forest Burning Threshold: fire size and wind together)
        public float ThrowPower(float kw, float windMs) => kw * (1f + Mathf.Max(0f, windMs) / Set.throwWindMs);
        // an ember lands here: the thinnest dry, uncovered, cold piece of thin wood within radius catches (true if one did)
        public bool Spark(Vector3 at, float radius, float maxCm, float maxWet, float maxCover)
        {
            WoodPiece bp = null; int bi = -1; float bd = radius * radius;
            foreach (var p in Pieces)
            {
                if (p.Held || p.Cm > maxCm) continue;
                for (int i = 0; i < p.S.Length; i++)
                {
                    var g = p.S[i]; if (g.S != SegState.Cold || g.Wet >= maxWet || g.Cover >= maxCover || g.Buried) continue;
                    float d = (g.At - at).sqrMagnitude; if (d < bd || (bp != null && d <= bd + 1e-6f && p.Cm < bp.Cm)) { bd = d; bp = p; bi = i; }
                }
            }
            if (bp == null) return false;
            var s = bp.S[bi]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; s.CanCatch = true; bp.S[bi] = s; return true;
        }
        // the flame over burning wood: Heskestad's height for a fire of this many kW (the bed's own term left out: wood, not a pool)
        public float FlameHeight(float flamingKw) => flamingKw > 0f ? Mathf.Max(0.08f, Set.flameK * Mathf.Pow(flamingKw, Set.flamePow)) : 0f;
        // how fast a fire of this size heats the wood on it, x takeMaxKw; the wind feeds a big fire and strips a small one
        bool InBigFire(Vector3 at) { foreach (var q in Groups) { if (q.Held || q.Kw < 1f) continue; float r = q.Radius + 0.5f; if ((q.At - at).sqrMagnitude <= r * r) return true; } return false; } // WIND-1
        public float SizeFactor(float kw, float windMs)
        {
            var s = Set; float f = Mathf.Clamp(Mathf.Pow(Mathf.Max(1e-3f, kw) / s.sizeRefKw, s.sizePow), s.sizeMin, s.sizeMax), wf = Mathf.Clamp01(windMs / 8f);
            float sf = Mathf.Clamp01((windMs - s.windStripFromMs) / Mathf.Max(0.1f, s.windStripFullMs - s.windStripFromMs));
            return f * (1f + wf * s.windFeed * Mathf.Clamp01(kw / s.sizeRefKw - 1f) - sf * s.windStrip * Mathf.Clamp01(1f - kw / s.sizeRefKw));
        }
        // felt warmth at a point, degrees (falls off as 1/d^2 past 1 m)
        public float FeltC(Vector3 at)
        {
            // CARRY-1: what is held or dragged warms as hands only (capped); light, catching and drying still use the full heat
            float h = 0f, hands = 0f;
            // WARM-1 (Lead 12-14, the BURN-2 fault): the distance is to the group's nearest hot segment (its surface, the flame 0.3 m
            // over it, at the group's one height as before; embers only when nothing flames), not to the edge of its circle (a long pole or a stick end stretched the circle over the body). A compact fire
            // reads as before (its nearest segment is its edge); the whole group's kW still counts
            foreach (var g in Groups)
            {
                float d = Mathf.Max(0.5f, NearestCap(g, at) / Mathf.Max(1f, Set.feltReachMul)), per = Set.feltCPerKw / (d * d); hands += per * g.CarriedKw;
                if (Set.warmPool) h += PoolFeltC(g, at); else h += per * Mathf.Max(0f, g.Kw - g.CarriedKw);
            }
            return h + Mathf.Min(hands, Set.handsFeltMaxC);
        }
        // PLAY-FIX (director 12-19): the lit pool IS the warm zone. One edge from the fire's free output (the light pool's
        // range comes from the same number: WoodFlames sets it on the fire's light); strong and fairly flat inside, ends at the edge
        public float WarmEdgeM(WoodGroup g) => WarmEdgeM(Set, Mathf.Max(0f, g.Kw - g.CarriedKw));
        public static float WarmEdgeM(WoodFireSettings s, float kw) => kw <= 0.01f ? 0f : s.warmEdgeM.x + s.warmEdgeM.y * Mathf.Sqrt(kw);
        public static float PoolFeltC(WoodFireSettings s, float kw, float dM)
        {
            float edge = WarmEdgeM(s, kw); if (edge <= 0f || dM >= edge) return 0f;
            float near = SoftCap(s.feltCPerKw * 4f * kw, s.warmGroupMaxC);
            return near * (1f - Mathf.Pow(Mathf.Clamp01(dM / edge), Mathf.Max(1f, s.warmPoolPow)));
        }
        float PoolFeltC(WoodGroup g, Vector3 at) { var d = at - g.At; return PoolFeltC(Set, Mathf.Max(0f, g.Kw - g.CarriedKw), new Vector2(d.x, d.z).magnitude); }
        static float SoftCap(float h, float cap)
        {
            if (cap <= 0f || h <= 0f) return Mathf.Max(0f, h);
            float knee = cap * 0.5f; if (h <= knee) return h;
            float room = cap - knee; return knee + room * (1f - Mathf.Exp(-(h - knee) / room));
        }
        static float NearestCap(WoodGroup g, Vector3 at)
        {
            if (g.Caps.Count == 0) return Vector3.Distance(at, g.At + Vector3.up * 0.3f) - g.Radius;
            float best = float.MaxValue, y = g.At.y + 0.3f; bool anyFlame = false; foreach (var c in g.Caps) if (c.flame) { anyFlame = true; break; }
            foreach (var (a, b, r, flame) in g.Caps)
            {
                if (anyFlame && !flame) continue; // the flames set it; embers only when nothing flames
                Vector3 a3 = new Vector3(a.x, y, a.z), ab = new Vector3(b.x - a.x, 0f, b.z - a.z); float t = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector3.Dot(at - a3, ab) / ab.sqrMagnitude) : 0f;
                best = Mathf.Min(best, Vector3.Distance(at, a3 + ab * t) - r);
            }
            return best;
        }
        public WoodGroup GroupNear(Vector3 at, float within)
        {
            WoodGroup best = null; float bd = within; foreach (var g in Groups) { var d = g.At - at; float dd = new Vector2(d.x, d.z).magnitude - g.Radius; if (dd < bd) { bd = dd; best = g; } }
            return best;
        }
    }
}
