using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Fire
{
    // FOREST step 6 (director 12-12, the Forest Burning Threshold). Standing dead trees are a coarse layer: one node a tree (a crown of
    // thin dead branches over a trunk), a 4 m grid, a tick every 0.5 s. A fire's throw power P = kW x (1 + wind / 5 m/s) (WoodFire.ThrowPower).
    // Under the threshold (P 200) a burning tree only heats what its crown touches (crowns closer than two crown radii). At and above it,
    // it throws heat downwind (reach 2 m x sqrt(P / 200), a 30 deg cone; 1 m upwind) and embers (0.5 x (P / 200 - 1) a second, landing
    // downwind up to 1.2 m x wind). Heat dries a crown, melts the snow on it, then lights it; an ember lights a dry, bare crown (or thin
    // wood on the ground) by chance. The crown flares (a few minutes, hundreds of kW), lights its trunk, the trunk burns for hours and
    // smoulders out. Gaps, snow on the crowns, wet wood and the wind dropping stop it. Ground fires (WoodFire groups) are sources too.
    public enum TreeLook : byte { Cold = 0, Drying = 1, Burning = 2, Smoulder = 3, Burnt = 4 }
    public enum TreePart : byte { Cold = 0, Burning = 1, Ember = 2, Ash = 3 }

    public struct StandTree
    {
        public Vector3 At; public float Dia, Height;
        public float CrownKg, CrownKg0, TrunkKg, TrunkKg0;
        public float Water;     // water per kg of crown wood
        public float Heat;      // 0 cold .. 1 the crown lights
        public float Snow;      // snow on the crown, 0 bare .. 1 loaded (FOREST: a tree attribute fed by the same snowfall and wind)
        public TreePart Crown, Trunk;
        public float CrownBurnS; // how long the crown has burned, s
        public float Kw, P, WindMs, Q, DropS;
        public float CaughtAt;  // stand clock when it caught (-1 never)
        public TreeLook Look => Crown == TreePart.Burning || Trunk == TreePart.Burning ? TreeLook.Burning : Trunk == TreePart.Ember ? TreeLook.Smoulder
            : Trunk == TreePart.Ash || (Crown == TreePart.Ash && Trunk == TreePart.Cold && TrunkKg <= 0.02f * TrunkKg0) ? TreeLook.Burnt
            : Crown == TreePart.Ash ? TreeLook.Smoulder : Heat >= 0.15f || Q > 1f ? TreeLook.Drying : TreeLook.Cold;
        public bool Hot => Crown == TreePart.Burning || Trunk == TreePart.Burning || Trunk == TreePart.Ember;
    }

    [Serializable]
    public sealed class ForestSettings
    {
        [Tooltip("The stand ticks every this many s")] public float tickS = 0.5f;
        [Tooltip("Grid cell, m")] public float cellM = 4f;
        [Tooltip("Crown radius of a dead tree, m: crowns closer than two of these touch (fire passes without a throw)")] public float crownRM = 1f;
        [Tooltip("Crown (thin dead branches) as a share of the trunk's wood")] public float crownShare = 0.07f;
        [Tooltip("The crown's branches are this thick, cm (its burn life)")] public float crownCm = 3f;
        [Tooltip("Thrown heat reaches 2 m x sqrt(P / threshold) downwind, m")] public float throwReachM = 2f;
        [Tooltip("... within this many degrees of downwind")] public float throwConeDeg = 30f;
        [Tooltip("... and this far upwind or sideways, m")] public float throwUpwindM = 1f;
        [Tooltip("Thrown heat on a crown: this x P / (1 + d^2), kW")] public float throwK = 1f;
        [Tooltip("A touching crown takes this share of the burning tree's kW")] public float contactShare = 0.2f;
        [Tooltip("A crown loses heat at this x its heat, kW (thrown heat lights a crown only inside the reach)")] public float coolKw = 50f;
        [Tooltip("Heat to light a dry crown, kJ (x (1 + wetSlow x water)) (a torching crown lights a dry neighbour 4 m downwind in about 2 min)")] public float catchKj = 15000f;
        [Tooltip("A crown wetter than this cannot catch (water per kg)")] public float smotherWet = 0.4f;
        [Tooltip("EMBER-1 (director 12-12): a GROUND fire throws embers only over this P (a sensible big survival fire does not; about 250 kW in a blizzard, 1000 kW calm). Burning trees keep the threshold (crown-to-crown spread unchanged)")] public float groundEmberP = 1000f;
        [Tooltip("Embers a second: this x (P / threshold - 1) ..")] public float emberRate = 0.5f;
        [Tooltip(".. but no more than this many a second from one fire (a torching crown is P 2000-3000)")] public float emberMaxS = 2f;
        [Tooltip("Embers land downwind from 1 m up to this x wind, m")] public float emberRangeK = 1.2f;
        [Tooltip("... within this many degrees of downwind")] public float emberConeDeg = 20f;
        [Tooltip("An ember on a crown lights it with this chance (dry, bare)")] [Range(0f, 1f)] public float emberCatch = 0.1f;
        [Tooltip("An ember lights a crown or thin wood only under this water per kg")] public float emberMaxWet = 0.25f;
        [Tooltip("... and under this much snow on it")] [Range(0f, 1f)] public float emberMaxSnow = 0.3f;
        [Tooltip("An ember on the ground lights the thin wood within this radius, m")] public float emberGroundM = 0.5f;
        [Tooltip("... up to this thick, cm")] public float emberGroundCm = 4f;
        [Tooltip("The crown burning this long lights the trunk, s")] public float trunkCatchS = 60f;
        [Tooltip("This much snowfall loads a crown full, cm")] public float snowFullCm = 4f;
        [Tooltip("Wind over this strips the snow off the crowns, m/s")] public float snowStripFromMs = 8f;
        [Tooltip("... at this share a minute per m/s over it (12 m/s: a full crown bare in 4 min)")] public float snowStripPerMinMs = 0.0625f;
        [Tooltip("Snow on a full crown, kg (heat melts it before the crown warms)")] public float snowKgFull = 20f;
        [Tooltip("Melted crown snow soaks in this share")] [Range(0f, 1f)] public float snowSoak = 0.5f;
        [Tooltip("A burning crown drops a burning branch every this many s (only near the player)")] public float dropEveryS = 20f;
        [Tooltip("... within this distance of the player, m")] public float dropNearM = 30f;
    }

    public sealed class ForestStand
    {
        public readonly ForestSettings Set; public readonly WoodFireSettings Wood; public readonly List<StandTree> Trees = new List<StandTree>();
        public readonly List<(Vector3 at, float kw, float windMs)> Ground = new List<(Vector3, float, float)>(); // the ground fires (set before each tick)
        public Func<Vector2, float> ShelterAt;            // the drift's shelter at a point (null: none)
        public Func<Vector3, bool> EmberOnGround;         // an ember lands off the crowns: light thin wood there (true if it did)
        public Action<int> DropBurning;                   // a burning crown near the player drops a burning branch
        public Vector3 Player = new Vector3(1e9f, 0f, 1e9f);
        public float Clock; public int Embers, EmberHits, GroundHits; public double TickMs, WorstTickMs; public int Ticks, BurningNow;
        readonly System.Random rng; readonly Dictionary<long, List<int>> grid = new Dictionary<long, List<int>>(); float acc;
        readonly List<int> hotIdx = new List<int>(); readonly System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();

        public ForestStand(WoodFireSettings wood, ForestSettings set, int seed) { Wood = wood ?? new WoodFireSettings(); Set = set ?? new ForestSettings(); rng = new System.Random(seed); }

        public int Add(Vector3 at, float dia, float height, float water = 0.1f, float snow = 0f)
        {
            float kg = Mathf.PI * dia * dia * 0.25f * height * 500f, crown = kg * Set.crownShare;
            Trees.Add(new StandTree { At = at, Dia = dia, Height = height, TrunkKg = kg, TrunkKg0 = kg, CrownKg = crown, CrownKg0 = crown, Water = water, Snow = snow, CaughtAt = -1f });
            int i = Trees.Count - 1; long k = Key(at); if (!grid.TryGetValue(k, out var l)) grid[k] = l = new List<int>(); l.Add(i); return i;
        }
        long Key(Vector3 at) => Key(Mathf.FloorToInt(at.x / Set.cellM), Mathf.FloorToInt(at.z / Set.cellM));
        static long Key(int cx, int cz) => ((long)cx << 32) ^ (uint)cz;
        public void Light(int i) { var t = Trees[i]; t.Crown = TreePart.Burning; t.Heat = 1f; if (t.CaughtAt < 0f) t.CaughtAt = Clock; Trees[i] = t; }
        public float LifeS(float cm) => Wood.lifeS * Mathf.Pow(Mathf.Max(0.2f, cm), Wood.lifePow);

        // real seconds; wind toward (xz unit), m/s; snowfall cm an hour
        public void Step(float dt, Vector2 toward, float windMs, float fallCmH)
        {
            acc += dt; while (acc >= Set.tickS) { acc -= Set.tickS; Tick(Set.tickS, toward, windMs, fallCmH); }
        }
        public void Tick(float dt, Vector2 toward, float windMs, float fallCmH)
        {
            sw.Restart(); Clock += dt; var s = Set; var w = Wood; hotIdx.Clear();
            float snowGain = Mathf.Max(0f, fallCmH) / 3600f * dt / s.snowFullCm;
            // 1: each tree's own clock: snow on its crown, its fire burning down (crown flares, lights the trunk, the trunk burns for hours)
            for (int i = 0; i < Trees.Count; i++)
            {
                var t = Trees[i]; t.Q = 0f;
                float wAt = ShelterAt != null ? windMs * (1f - Mathf.Clamp01(ShelterAt(new Vector2(t.At.x, t.At.z)))) : windMs; t.WindMs = wAt;
                float tStrip = wAt > s.snowStripFromMs ? s.snowStripPerMinMs * (wAt - s.snowStripFromMs) / 60f * dt : 0f;
                if (t.Crown != TreePart.Ash) t.Snow = Mathf.Clamp01(t.Snow + snowGain - tStrip);
                float feed = 1f + w.windFeed * Mathf.Clamp01(wAt / 8f); t.Kw = 0f;
                if (t.Crown == TreePart.Burning)
                {
                    float life = LifeS(s.crownCm) / w.burnSpeed, kgS = t.CrownKg0 / life * feed; t.CrownKg = Mathf.Max(0f, t.CrownKg - kgS * dt); t.Kw += w.kjPerKg * kgS; t.CrownBurnS += dt;
                    if (t.CrownKg <= 0f) t.Crown = TreePart.Ash;
                    if (t.Trunk == TreePart.Cold && t.CrownBurnS >= s.trunkCatchS) t.Trunk = TreePart.Burning;
                }
                if (t.Trunk == TreePart.Burning)
                {
                    float life = LifeS(t.Dia * 100f) / w.burnSpeed, c = 2f * Mathf.Sqrt(t.TrunkKg0) / life * feed, was = t.TrunkKg;
                    t.TrunkKg = Mathf.Max(0f, t.TrunkKg - c * Mathf.Sqrt(t.TrunkKg) * dt); t.Kw += w.kjPerKg * (was - t.TrunkKg) / dt;
                    if (t.TrunkKg <= w.emberShare * t.TrunkKg0) t.Trunk = TreePart.Ember;
                }
                else if (t.Trunk == TreePart.Ember)
                {
                    float life = LifeS(t.Dia * 100f) * w.emberLifeShare / w.burnSpeed, kgS = w.emberShare * t.TrunkKg0 / life;
                    t.TrunkKg = Mathf.Max(0f, t.TrunkKg - kgS * dt); t.Kw += w.kjPerKg * kgS; if (t.TrunkKg <= 0.02f * t.TrunkKg0) { t.Trunk = TreePart.Ash; t.TrunkKg = 0f; }
                }
                t.P = t.Kw > 0f ? t.Kw * (1f + wAt / w.throwWindMs) : 0f;
                Trees[i] = t; if (t.Kw > 0f) hotIdx.Add(i);
            }
            BurningNow = hotIdx.Count;
            // 2: heat and embers from every fire (burning trees, then the ground fires) onto the crowns near it
            float tx = toward.x, tz = toward.y;
            foreach (int i in hotIdx) { var t = Trees[i]; Throw(t.At, t.Kw, t.P, i, tx, tz, t.WindMs, dt); }
            foreach (var g in Ground) { float p = g.kw * (1f + g.windMs / w.throwWindMs); Throw(g.at, g.kw, p, -1, tx, tz, g.windMs, dt); }
            // 3: heated crowns dry, lose their snow, warm and catch
            for (int i = 0; i < Trees.Count; i++)
            {
                var t = Trees[i]; if (t.Crown != TreePart.Cold) continue;
                float q = t.Q;
                if (q > 0f && t.Snow > 0f) { float melt = Mathf.Min(t.Snow, q * dt / (w.meltKjPerKg * s.snowKgFull)); t.Snow -= melt; t.Water += melt * s.snowKgFull * s.snowSoak / Mathf.Max(1f, t.CrownKg); q = t.Snow > 0.01f ? 0f : q; }
                if (q > 0f && t.Water > 0f) t.Water = Mathf.Max(0f, t.Water - q * dt * w.dryBoost / w.dryKjPerKg / Mathf.Max(1f, t.CrownKg));
                float cap = s.catchKj * (1f + w.wetSlow * t.Water);
                t.Heat = Mathf.Max(0f, t.Heat + (q - s.coolKw * t.Heat) * dt / cap);
                if (t.Heat >= 1f && t.Water < s.smotherWet && t.Snow < s.emberMaxSnow) { t.Crown = TreePart.Burning; t.Heat = 1f; t.CaughtAt = Clock; }
                else t.Heat = Mathf.Min(t.Heat, 0.99f);
                Trees[i] = t;
            }
            // 4: burning crowns near the player drop burning branches (ordinary wood: the ground fire and the torch rule apply)
            if (DropBurning != null)
                foreach (int i in hotIdx)
                {
                    var t = Trees[i]; if (t.Crown != TreePart.Burning) continue; var d = t.At - Player; d.y = 0f; if (d.sqrMagnitude > s.dropNearM * s.dropNearM) continue;
                    t.DropS += dt; if (t.DropS >= s.dropEveryS) { t.DropS = 0f; Trees[i] = t; DropBurning(i); } else Trees[i] = t;
                }
            Ticks++; TickMs = sw.Elapsed.TotalMilliseconds; if (TickMs > WorstTickMs) WorstTickMs = TickMs;
        }

        // one fire's heat on the crowns round it (touching crowns always; over the threshold the downwind cone), and its embers
        void Throw(Vector3 at, float kw, float p, int self, float tx, float tz, float windMs, float dt)
        {
            var s = Set; float th = Wood.throwP, cr2 = 4f * s.crownRM * s.crownRM, reach = p >= th ? s.throwReachM * Mathf.Sqrt(p / th) : 0f;
            float r = Mathf.Max(reach, 2f * s.crownRM), cosCone = Mathf.Cos(s.throwConeDeg * Mathf.Deg2Rad);
            int c0x = Mathf.FloorToInt((at.x - r) / s.cellM), c1x = Mathf.FloorToInt((at.x + r) / s.cellM), c0z = Mathf.FloorToInt((at.z - r) / s.cellM), c1z = Mathf.FloorToInt((at.z + r) / s.cellM);
            for (int cz = c0z; cz <= c1z; cz++) for (int cx = c0x; cx <= c1x; cx++)
            {
                if (!grid.TryGetValue(Key(cx, cz), out var l)) continue;
                foreach (int j in l)
                {
                    if (j == self) continue; var t = Trees[j]; if (t.Crown != TreePart.Cold) continue;
                    float dx = t.At.x - at.x, dz = t.At.z - at.z, d2 = dx * dx + dz * dz, q = 0f;
                    if (self >= 0 && d2 < cr2) q += s.contactShare * kw; // crowns touching (a tree's own fire only)
                    if (reach > 0f && d2 < reach * reach)
                    {
                        float d = Mathf.Sqrt(d2), along = d > 1e-3f ? (dx * tx + dz * tz) / d : 1f;
                        if (along >= cosCone || d <= s.throwUpwindM) q += s.throwK * p / (1f + d2);
                    }
                    if (q > 0f) { t.Q += q; Trees[j] = t; }
                }
            }
            float te = self < 0 ? Mathf.Max(th, s.groundEmberP) : th; // EMBER-1: a ground fire's embers start only at groundEmberP
            if (p <= te) return;
            // embers: a fractional count carried by chance (most land short: distance 1 m + u^2 x the range); each lands downwind and lights a dry, bare crown (or thin wood) where it lands
            float n = Mathf.Min(s.emberRate * (p / te - 1f), s.emberMaxS) * dt; int k = (int)n; if (rng.NextDouble() < n - k) k++;
            float far = Mathf.Max(1f, s.emberRangeK * windMs);
            for (int e = 0; e < k; e++)
            {
                Embers++;
                float ang = ((float)rng.NextDouble() * 2f - 1f) * s.emberConeDeg * Mathf.Deg2Rad, u = (float)rng.NextDouble(), dist = 1f + u * u * (far - 1f); // most land short, a few go far
                float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang), ex = (tx * ca - tz * sa) * dist, ez = (tx * sa + tz * ca) * dist;
                var land = new Vector3(at.x + ex, at.y, at.z + ez);
                int hit = Nearest(land, s.crownRM);
                if (hit >= 0)
                {
                    var t = Trees[hit];
                    if (t.Crown == TreePart.Cold && t.Water < s.emberMaxWet && t.Snow < s.emberMaxSnow && rng.NextDouble() < s.emberCatch) { EmberHits++; t.Crown = TreePart.Burning; t.Heat = 1f; t.CaughtAt = Clock; Trees[hit] = t; }
                }
                else if (EmberOnGround != null && EmberOnGround(land)) GroundHits++;
            }
        }
        // the tree whose crown is over this point (within r), or -1
        public int Nearest(Vector3 at, float r)
        {
            int best = -1; float bd = r * r; int cx0 = Mathf.FloorToInt((at.x - r) / Set.cellM), cx1 = Mathf.FloorToInt((at.x + r) / Set.cellM), cz0 = Mathf.FloorToInt((at.z - r) / Set.cellM), cz1 = Mathf.FloorToInt((at.z + r) / Set.cellM);
            for (int cz = cz0; cz <= cz1; cz++) for (int cx = cx0; cx <= cx1; cx++)
            {
                if (!grid.TryGetValue(Key(cx, cz), out var l)) continue;
                foreach (int j in l) { var t = Trees[j]; float dx = t.At.x - at.x, dz = t.At.z - at.z, d2 = dx * dx + dz * dz; if (d2 < bd) { bd = d2; best = j; } }
            }
            return best;
        }
        public int Count(TreeLook look) { int n = 0; foreach (var t in Trees) if (t.Look == look) n++; return n; }
        public int CaughtCount { get { int n = 0; foreach (var t in Trees) if (t.CaughtAt >= 0f) n++; return n; } }
    }
}
