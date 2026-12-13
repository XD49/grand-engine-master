using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Dig2
{
    public struct FieldDelta { public IDigField F; public long K; public float G, S; }
    public struct PackDelta { public IPackField F; public long K; public float Loose, Packed; } // LEVEL-PACK

    // What one swing will do, worked out first (the aim ring and the tests read it), then applied.
    public sealed class Plan
    {
        public readonly List<FieldDelta> Deltas = new List<FieldDelta>();
        public float SoilGained, SoilSpent;   // m3 of ground taken / put down
        public float SnowTaken, SnowPiled;    // m3 of snow
        public readonly List<PackDelta> Packs = new List<PackDelta>();
        public float SnowPacked, PackedGained; // LEVEL-PACK: m3 of loose snow pressed in place, m3 of packed snow it became
        public float PackedTaken;             // JOB 3: m3 of the snow taken that came off the packed crust
        public float CentreCut;               // metres taken at the deepest point
        public float GroundShare = 1f;        // share of the pick's bite left for the ground after the snow (1 = no snow)
        public int Blocked, Limited;
        public bool HitRock, NoSoil, SnowOnly;
        public GroundKind Softest = GroundKind.Rock;
        public Vector2 PileAt;
        public readonly List<(long K, float M, float Packed)> Landed = new List<(long, float, float)>(); // SNOW-SMOTHER: per point, snow that landed and the packed part of it, m (soft throws)
        public bool Empty => Deltas.Count == 0 && Packs.Count == 0;
        public float NetSoil => SoilGained - SoilSpent;
        public void Add(IDigField f, long k, float g, float s) { if (g != 0f || s != 0f) Deltas.Add(new FieldDelta { F = f, K = k, G = g, S = s }); }
        public void Apply() { foreach (var d in Deltas) { if (d.G != 0f) d.F.AddGround(d.K, d.G); if (d.S != 0f) d.F.AddSnow(d.K, d.S); } foreach (var q in Packs) q.F.ShiftSnow(q.K, q.Loose, q.Packed); }
    }

    // The S0-DIG-2 tools as pure rules on fields (EditMode tested). Every bite has a set VOLUME (what the shape would hold on an
    // infinitely fine grid): each grid takes that volume with the shape it can draw. On the 0.5 m grid the bowl is sampled a half
    // cell wider (option A: "a rounded brush with sloped edges"); on the fine grid it is the bowl itself.
    public static class Dig2Rules
    {
        // the bowl at distance r from the centre, radius R: (1 - (r/R)^2)^p (p 0.5 = a round bite)
        public static float Bowl(float r, float R, float p) => r >= R ? 0f : Mathf.Pow(1f - (r / R) * (r / R), p);
        // the volume of a bowl of unit depth: integral of 2 pi r (1 - (r/R)^2)^p dr = pi R^2 / (p + 1)
        public static float BowlVolume(float R, float p) => Mathf.PI * R * R / (p + 1f);
        // sample radius on a grid: half a spacing wider, so a coarse grid still sees a sloped edge
        public static float SampleRadius(float R, float spacing) => R + 0.5f * spacing;

        static readonly List<FieldPoint> near = new List<FieldPoint>(), near2 = new List<FieldPoint>();

        // snow at the field point nearest c
        public static float SnowAt(IDigField f, Vector2 c)
        {
            f.Near(c, f.Spacing * 0.75f, near); float best = float.MaxValue, s = 0f;
            foreach (var p in near) { float d = (new Vector2(p.X, p.Z) - c).sqrMagnitude; if (d < best) { best = d; s = f.Snow(p.Key); } }
            return s;
        }
        public static float GroundAt(IDigField f, Vector2 c)
        {
            f.Near(c, f.Spacing * 0.75f, near); float best = float.MaxValue, g = 0f;
            foreach (var p in near) { float d = (new Vector2(p.X, p.Z) - c).sqrMagnitude; if (d < best) { best = d; g = f.Ground(p.Key); } }
            return g;
        }

        // ---------------- SNOW: the shovel ----------------
        // S0-DIG-2: one scoop thrown to `throwDir` at throwDistance (kept for the S0-DIG-2 checks and tests).
        public static Plan Shovel(IDigField snow, Vector2 c, Vector2 throwDir, ShovelSettings s)
        {
            var p = Scoop(snow, c, s.radius, s.depth, s.bowl, float.MaxValue);
            var t = Throw(snow, c + throwDir.normalized * s.throwDistance, p.SnowTaken, s.pileRadius);
            p.Deltas.AddRange(t.Deltas); p.SnowPiled = t.SnowPiled; p.PileAt = t.PileAt;
            return p;
        }

        // S0-DIG-3, press: one scoop onto the blade. Takes up to `depth` at the centre under a bowl of radius R (volume-true), but
        // never more than `room` m3 (what the blade still holds): then the scoop is shallower. The snow is on the blade (p.SnowTaken).
        // JOB 3 (Lead): a snow shovel takes loose snow easily and packed crust slowly: of the bite that reaches the packed part,
        // only `packedTake` of it comes away (0.25 = a quarter per scoop). The pick is the tool for hard ground. Fields that do not
        // keep a packed part (the fine layer) take it all, as before.
        public static Plan Scoop(IDigField snow, Vector2 c, float R, float depth, float bowl, float room, float packedTake = 1f)
        {
            var p = new Plan();
            if (room <= 1e-5f) return p;
            float full = depth * BowlVolume(R, bowl);
            TakeSnow(snow, c, R, depth * Mathf.Min(1f, room / Mathf.Max(1e-6f, full)), bowl, p, packedTake);
            return p;
        }

        // S0-DIG-3, release: what is on the blade lands as a heap at `at` (ThrowPoint gives it: the crosshair, at most 3 m away).
        // SHOVEL-FIX: packedShare of it lands packed (on a field that knows packed snow), the rest loose; the volume is the same.
        // SHOVEL-PRESS (director 12-12): the load also presses the powder under its footprint into packed snow (pressKeep of its
        // depth, the level tool's keep factor), the more the nearer the heap's middle (the heap's own weight share); 0 = no press.
        // SNOW-SMOTHER: smooth >= 0 lands it soft (SoftPile: hollows first, a round top); below 0 the old heap. The press stays old-only.
        public static Plan Throw(IDigField snow, Vector2 at, float volume, float pileRadius, float packedShare = 0f, float pressKeep = 0f, float smooth = -1f, float round = 0f, float cap = 1f)
        {
            var p = new Plan { PileAt = at };
            if (smooth >= 0f && pressKeep <= 0f) SoftPile(snow, at, pileRadius, volume, p, packedShare, smooth, round, cap);
            else Pile(snow, at, pileRadius, volume, p, packedShare, pressKeep);
            return p;
        }

        // SNOW-SMOTHER (director 12-13: "no sharp snow"): a thrown load blends into what is there. It fills the lowest points under it
        // first, up to a round cap as curved as the plain heap of this load on flat snow (on flat snow it IS the old heap), so a load on a
        // spiky heap fills round the spikes and never makes them taller; then the top is rounded where it landed: `smooth` x a quarter
        // of the height step between neighbouring points moves downhill, twice, loose snow only, over the landing disc and one ring round
        // it. No slope rule: nothing slides anywhere else. The volume is exactly the load (the moves only shift it).
        // Lead 12-13 (the mound came out too flat): `round` > 0 rounds only the tops: a point standing more than `round` m over the mean
        // of its four neighbours gives 0.8 of the excess to them (highest first, twice). A spike or a knife ridge is rounded; a steady
        // slope is not touched, so loads still build a tall round mound (6 loads ~1.4 m, steepest ~2). Use smooth 0 with it.
        static float[] sr = new float[0], sw = new float[0], sh = new float[0], sa = new float[0], sm = new float[0], sl = new float[0];
        static readonly Dictionary<long, int> idx = new Dictionary<long, int>();
        static int[] so = new int[0]; static float[] sk = new float[0]; static readonly int[] nb4 = new int[4], D4x = { 1, -1, 0, 0 }, D4z = { 0, 0, 1, -1 };
        public static void SoftPile(IDigField f, Vector2 at, float R, float volume, Plan p, float packedShare, float smooth, float round = 0f, float cap = 1f)
        {
            if (volume <= 0f) return;
            var pf = f as IPackField; float ps = pf != null ? Mathf.Clamp01(packedShare) : 0f;
            float a = f.Spacing * f.Spacing, Rs = SampleRadius(R, f.Spacing);
            f.Near(at, Rs + f.Spacing * 1.01f, near2); int n = near2.Count; if (n == 0) return;
            if (sr.Length < n) { sr = new float[n * 2]; sw = new float[n * 2]; sh = new float[n * 2]; sa = new float[n * 2]; sm = new float[n * 2]; sl = new float[n * 2]; }
            float sum = 0f; int inside = 0;
            for (int i = 0; i < n; i++)
            {
                var q = near2[i]; sr[i] = Vector2.Distance(new Vector2(q.X, q.Z), at); sw[i] = Bowl(sr[i], Rs, 1f); sum += sw[i]; if (sw[i] > 0f) inside++;
                sh[i] = f.Ground(q.Key) + f.Snow(q.Key); sa[i] = 0f; sm[i] = 0f;
            }
            if (sum <= 0f) return;
            float k = Mathf.Max(0.1f, cap) * volume / (sum * a) / (Rs * Rs); // the plain heap's top over its radius squared, x cap (Lead 12-13: cap > 1 = a load sits on top of a mound, not spread round it)
            float lo = float.MaxValue, hi = float.MinValue;
            for (int i = 0; i < n; i++) if (sw[i] > 0f) { float c = sh[i] + k * sr[i] * sr[i]; lo = Mathf.Min(lo, c); hi = Mathf.Max(hi, c); }
            hi += volume / (a * Mathf.Max(1, inside)) + 1e-3f;
            for (int it = 0; it < 40; it++)
            {
                float L = 0.5f * (lo + hi), v = 0f;
                for (int i = 0; i < n; i++) if (sw[i] > 0f) v += Mathf.Max(0f, L - k * sr[i] * sr[i] - sh[i]);
                if (v * a < volume) lo = L; else hi = L;
            }
            float tot = 0f;
            for (int i = 0; i < n; i++) if (sw[i] > 0f) { sa[i] = Mathf.Max(0f, hi - k * sr[i] * sr[i] - sh[i]); tot += sa[i]; }
            if (tot <= 0f) return;
            for (int i = 0; i < n; i++) { sa[i] *= volume / (tot * a); sl[i] = (pf != null ? pf.Loose(near2[i].Key) : f.Snow(near2[i].Key)) + sa[i] * (1f - ps); }
            if (smooth > 0f)
            {
                idx.Clear(); for (int i = 0; i < n; i++) idx[near2[i].Key] = i;
                for (int pass = 0; pass < 2; pass++)
                    for (int i = 0; i < n; i++)
                        for (int d = 0; d < 2; d++)
                        {
                            if (!idx.TryGetValue(f.Step(near2[i].Key, d == 0 ? 1 : 0, d == 0 ? 0 : 1), out int j)) continue;
                            float m = 0.25f * smooth * ((sh[i] + sa[i] + sm[i]) - (sh[j] + sa[j] + sm[j]));
                            m = m > 0f ? Mathf.Min(m, Mathf.Max(0f, sl[i] + sm[i])) : -Mathf.Min(-m, Mathf.Max(0f, sl[j] + sm[j]));
                            sm[i] -= m; sm[j] += m;
                        }
            }
            if (round > 0f)
            {
                idx.Clear(); for (int i = 0; i < n; i++) idx[near2[i].Key] = i;
                if (so.Length < n) { so = new int[n * 2]; sk = new float[n * 2]; }
                for (int pass = 0; pass < 2; pass++)
                {
                    for (int i = 0; i < n; i++) { so[i] = i; sk[i] = -(sh[i] + sa[i] + sm[i]); }
                    System.Array.Sort(sk, so, 0, n);
                    for (int o = 0; o < n; o++)
                    {
                        int i = so[o]; bool all = true; float mean = 0f;
                        for (int d = 0; d < 4 && all; d++)
                        {
                            if (!idx.TryGetValue(f.Step(near2[i].Key, D4x[d], D4z[d]), out int j)) all = false;
                            else { nb4[d] = j; mean += 0.25f * (sh[j] + sa[j] + sm[j]); }
                        }
                        if (!all) continue;
                        float ex = sh[i] + sa[i] + sm[i] - mean - round; if (ex <= 0f) continue;
                        float m = Mathf.Min(0.8f * ex, Mathf.Max(0f, sl[i] + sm[i])); if (m <= 0f) continue;
                        sm[i] -= m; for (int d = 0; d < 4; d++) sm[nb4[d]] += 0.25f * m;
                    }
                }
            }
            for (int i = 0; i < n; i++)
            {
                var q = near2[i]; float add = sa[i], mv = sm[i]; if (add <= 0f && Mathf.Abs(mv) < 1e-7f) continue;
                if (pf != null) p.Packs.Add(new PackDelta { F = pf, K = q.Key, Loose = add * (1f - ps) + mv, Packed = add * ps });
                else p.Add(f, q.Key, 0f, add + mv);
                p.SnowPiled += add * a; if (add + mv > 1e-5f || add * ps > 1e-5f) p.Landed.Add((q.Key, Mathf.Max(0f, add + mv), add * ps));
            }
        }

        // where a throw lands: the aim point if it is within maxDist (flat) of the body, else maxDist along the way to it;
        // no aim (sky, nothing hit) = maxDist straight ahead
        public static Vector2 ThrowPoint(Vector2 body, bool hasAim, Vector2 aim, Vector2 forward, float maxDist)
        {
            var d = hasAim ? aim - body : forward.normalized * maxDist;
            if (d.sqrMagnitude < 1e-6f) d = forward.normalized * 0.5f;
            return body + Vector2.ClampMagnitude(d, maxDist);
        }

        // S0-DIG-3: the hit point of a swing is the crosshair AT THE IMPACT (the player turns during the swing). False = nothing in
        // reach then (the swing whiffs).
        public static bool ImpactPoint(Vector3 chest, bool hasAim, Vector3 aimNow, float reach, out Vector3 at)
        {
            at = aimNow;
            return hasAim && Vector3.Distance(chest, aimNow) <= reach;
        }

        // takes snow under a bowl of the given radius/depth, volume-true; adds to p.SnowTaken
        static void TakeSnow(IDigField f, Vector2 c, float R, float depth, float bowl, Plan p, float packedTake = 1f)
        {
            var pf = packedTake < 1f ? f as IPackField : null;
            float a = f.Spacing * f.Spacing, Rs = SampleRadius(R, f.Spacing);
            f.Near(c, Rs, near); float sum = 0f;
            foreach (var q in near) sum += Bowl(Vector2.Distance(new Vector2(q.X, q.Z), c), Rs, bowl);
            if (sum <= 0f) return;
            float scale = depth * BowlVolume(R, bowl) / (sum * a);
            foreach (var q in near)
            {
                float w = Bowl(Vector2.Distance(new Vector2(q.X, q.Z), c), Rs, bowl); if (w <= 0f) continue;
                float take = Mathf.Min(f.Snow(q.Key), Mathf.Min(depth * 1.25f, w * scale));
                if (take <= 1e-5f) continue;
                if (pf != null)
                {
                    float tl = Mathf.Min(pf.Loose(q.Key), take), tp = Mathf.Min(pf.Packed(q.Key), (take - tl) * Mathf.Clamp01(packedTake));
                    if (tl + tp > 1e-6f) { p.Packs.Add(new PackDelta { F = pf, K = q.Key, Loose = -tl, Packed = -tp }); p.SnowTaken += (tl + tp) * a; p.PackedTaken += tp * a; }
                    continue;
                }
                p.Add(f, q.Key, 0f, -take); p.SnowTaken += take * a;
            }
        }

        // lays `volume` m3 of snow as a heap (a dome) at `at`
        public static void Pile(IDigField f, Vector2 at, float R, float volume, Plan p, float packedShare = 0f, float pressKeep = 0f)
        {
            var pf = packedShare > 0f || pressKeep > 0f ? f as IPackField : null; float ps = Mathf.Clamp01(packedShare), keep = Mathf.Clamp01(pressKeep);
            if (volume <= 0f) return;
            float a = f.Spacing * f.Spacing, Rs = SampleRadius(R, f.Spacing);
            f.Near(at, Rs, near2); float sum = 0f;
            foreach (var q in near2) sum += Bowl(Vector2.Distance(new Vector2(q.X, q.Z), at), Rs, 1f);
            if (sum <= 0f) return;
            foreach (var q in near2)
            {
                float w = Bowl(Vector2.Distance(new Vector2(q.X, q.Z), at), Rs, 1f); if (w <= 0f) continue;
                float add = w * volume / (sum * a);
                if (pf != null)
                {
                    float press = keep > 0f ? pf.Loose(q.Key) * w : 0f; // the powder under it, pressed in place (mass kept, keep x as thick)
                    p.Packs.Add(new PackDelta { F = pf, K = q.Key, Loose = add * (1f - ps) - press, Packed = add * ps + press * keep });
                    p.SnowPacked += press * a; p.PackedGained += press * keep * a;
                }
                else p.Add(f, q.Key, 0f, add);
                p.SnowPiled += add * a;
            }
        }

        // ---------------- GROUND: the pick ----------------
        // One heavy swing. The snow at the aim takes its share of the swing first (thrown aside, a heap); what is left bites the
        // ground: a rounded chunk of `depth` x hardness at the centre, volume-true on any grid. depthOverride > 0 replaces depth.
        public static Plan Pick(IDigField ground, IDigField snow, Vector2 c, Vector2 throwDir, PickSettings s, float depthOverride = -1f)
            => Pick(ground, snow, c, throwDir, s, s.radius, depthOverride > 0f ? depthOverride : s.depth);

        // S0-DIG-3: the same with the bite's radius and depth given (the big sizes: x2 wide, x2 deep = ~8x the volume)
        public static Plan Pick(IDigField ground, IDigField snow, Vector2 c, Vector2 throwDir, PickSettings s, float radius, float biteDepth)
        {
            var p = new Plan();
            float snowHere = SnowAt(snow, c);
            p.GroundShare = Mathf.Clamp01(1f - snowHere / Mathf.Max(0.01f, s.snowEatsBite));
            if (snowHere > 0.005f)
            {
                // the swing bursts the snow over the whole bite (up to what it can move) and throws it aside
                TakeSnow(snow, c, radius + 0.1f, Mathf.Min(s.snowEatsBite, snowHere + 0.05f), 0.35f, p);
                p.PileAt = c + throwDir.normalized * (radius + 0.75f);
                Pile(snow, p.PileAt, Mathf.Max(0.6f, radius * 1.1f), p.SnowTaken, p);
            }
            if (p.GroundShare <= 0.02f) { p.SnowOnly = true; return p; }

            float depth = biteDepth * p.GroundShare;
            float a = ground.Spacing * ground.Spacing, Rs = SampleRadius(radius, ground.Spacing);
            ground.Near(c, Rs, near); float sum = 0f, wRock = 0f;
            foreach (var q in near)
            {
                float w = Bowl(Vector2.Distance(new Vector2(q.X, q.Z), c), Rs, s.bowl); sum += w;
                if (s.Hardness(ground.Kind(q.Key)) <= 0f) wRock += w;
            }
            if (sum <= 0f) return p;
            float scale = BowlVolume(radius, s.bowl) / (sum * a);
            foreach (var q in near)
            {
                float w = Bowl(Vector2.Distance(new Vector2(q.X, q.Z), c), Rs, s.bowl); if (w <= 0f) continue;
                var k = ground.Kind(q.Key); float h = s.Hardness(k);
                if (h <= 0f) { p.Blocked++; continue; }
                float g = ground.Ground(q.Key), floor = ground.BaseGround(q.Key) - s.maxDepth;
                float cut = Mathf.Min(depth * h * w * scale, depth * h * 1.3f, g - floor);
                if (cut <= 1e-5f) { p.Limited++; continue; }
                p.Add(ground, q.Key, -cut, 0f); p.SoilGained += cut * a; p.CentreCut = Mathf.Max(p.CentreCut, cut);
                if (p.Softest == GroundKind.Rock || k == GroundKind.Rubble) p.Softest = k;
            }
            p.HitRock = wRock > 0.5f * sum;
            return p;
        }

        // ---------------- RAISE and LEVEL (with the carried soil) ----------------
        public static Plan Raise(IDigField ground, Vector2 c, float R, ShapeSettings s, PickSettings lim, float soil)
            => Raise(ground, c, R, s.raiseVolume, lim, soil);

        // S0-DIG-3: the same with the volume per swing given (the big sizes: x2 wide, x2 high = 8x)
        public static Plan Raise(IDigField ground, Vector2 c, float R, float volume, PickSettings lim, float soil)
        {
            var p = new Plan();
            float a = ground.Spacing * ground.Spacing, Rs = SampleRadius(R, ground.Spacing), want = Mathf.Min(volume, soil);
            if (soil <= 1e-6f) { p.NoSoil = true; return p; }
            ground.Near(c, Rs, near); float sum = 0f;
            foreach (var q in near) if (lim.Hardness(ground.Kind(q.Key)) > 0f) sum += Bowl(Vector2.Distance(new Vector2(q.X, q.Z), c), Rs, 1f);
            if (sum <= 0f) return p;
            foreach (var q in near)
            {
                if (lim.Hardness(ground.Kind(q.Key)) <= 0f) { p.Blocked++; continue; } // nothing is piled on bare rock
                float w = Bowl(Vector2.Distance(new Vector2(q.X, q.Z), c), Rs, 1f); if (w <= 0f) continue;
                float add = Mathf.Min(w * want / (sum * a), ground.BaseGround(q.Key) + lim.maxRaise - ground.Ground(q.Key));
                if (add <= 1e-5f) { p.Limited++; continue; }
                p.Add(ground, q.Key, add, 0f); p.SoilSpent += add * a;
            }
            p.NoSoil = soil < volume;
            return p;
        }

        // moves the ground toward `target` (cut and fill). LEVEL-PACK: on a field that knows packed snow, the loose snow on the patch
        // is pressed in place into packed snow (levelPackKeep of its depth) and the packed snow is evened across the patch, so the
        // patch ends flat and firm; nothing is thrown. Older fields: the snow is cleared off the patch first (thrown aside).
        public static Plan Level(IDigField ground, IDigField snow, Vector2 c, float R, float target, Vector2 throwDir, ShapeSettings s, PickSettings lim, float soil)
        {
            var p = new Plan();
            if (snow is IPackField pf && s.levelPackKeep > 0f) PackPatch(snow, pf, c, R, s.levelPackKeep, p);
            else if (SnowAt(snow, c) > 0.005f || SnowVolume(snow, c, R + 0.1f) > 0.002f)
            {
                TakeSnow(snow, c, R + 0.1f, 1.5f, 0.15f, p);
                float pileR = Mathf.Max(0.7f, R * 0.6f); // a big patch throws its snow clear of the brush
                p.PileAt = c + throwDir.normalized * (R + 0.9f + (R > 1.5f ? pileR : 0f));
                Pile(snow, p.PileAt, pileR, p.SnowTaken, p);
            }
            float a = ground.Spacing * ground.Spacing, Rs = SampleRadius(R, ground.Spacing), fillTotal = 0f;
            var fills = new List<(long k, float v)>();
            ground.Near(c, Rs, near);
            foreach (var q in near)
            {
                float r = Vector2.Distance(new Vector2(q.X, q.Z), c);
                float w = Dig.DigRules.Weight(r, Rs, s.levelFlatCore); if (w <= 0f) continue;
                var k = ground.Kind(q.Key); float h = lim.Hardness(k);
                if (h <= 0f) { p.Blocked++; continue; }
                float g = ground.Ground(q.Key), diff = target - g;
                if (Mathf.Abs(diff) < 0.003f) continue;
                if (diff < 0f)
                {
                    float cut = Mathf.Min(-diff, s.levelPerSwing * Mathf.Min(1f, h) * w, g - (ground.BaseGround(q.Key) - lim.maxDepth));
                    if (cut <= 1e-5f) { p.Limited++; continue; }
                    p.Add(ground, q.Key, -cut, 0f); p.SoilGained += cut * a;
                }
                else
                {
                    float fill = Mathf.Min(diff, s.levelPerSwing * w, ground.BaseGround(q.Key) + lim.maxRaise - g);
                    if (fill <= 1e-5f) { p.Limited++; continue; }
                    fills.Add((q.Key, fill)); fillTotal += fill * a;
                }
            }
            if (fillTotal > 0f)
            {
                float have = soil + p.SoilGained, k = have <= 0f ? 0f : Mathf.Min(1f, have / fillTotal);
                foreach (var x in fills) p.Add(ground, x.k, x.v * k, 0f);
                p.SoilSpent = fillTotal * k; p.NoSoil = k < 1f;
            }
            return p;
        }

        // LEVEL-PACK: every point within R of c: its loose snow becomes packed snow `keep` as thick (the same mass, denser), then
        // the packed snow is shared out evenly over those points (none leaves the patch). Points outside R are not touched.
        public static void PackPatch(IDigField snow, IPackField pf, Vector2 c, float R, float keep, Plan p)
        {
            snow.Near(c, R, near); if (near.Count == 0) return;
            float a = snow.Spacing * snow.Spacing, loose = 0f, packed = 0f, lo = float.MaxValue, hi = float.MinValue;
            foreach (var q in near) { float l = pf.Loose(q.Key), k = pf.Packed(q.Key); loose += l; packed += k; float after = k + l * keep; lo = Mathf.Min(lo, after); hi = Mathf.Max(hi, after); }
            if (loose < 1e-4f && hi - lo < 1e-3f) return; // already packed and even
            float mean = (packed + loose * keep) / near.Count;
            foreach (var q in near)
            {
                float l = pf.Loose(q.Key), k = pf.Packed(q.Key);
                if (l > 0f || Mathf.Abs(mean - k) > 1e-6f) p.Packs.Add(new PackDelta { F = pf, K = q.Key, Loose = -l, Packed = mean - k });
            }
            p.SnowPacked = loose * a; p.PackedGained = loose * keep * a;
        }

        // S0-DIG-3: the height a level swing aims for. Stake mode: the stake's height, if the swing is within its reach (never the
        // player's feet: he may stand on snow or a platform). First hit: the ground where the first swing of a hold landed.
        public static bool LevelTarget(LevelMode mode, Stake stake, float reach, Vector2 at, bool firstSet, float firstTarget, float groundHere, out float target, out string why)
        {
            why = ""; target = 0f;
            if (mode == LevelMode.Stake)
            {
                if (!stake.Planted) { why = "plant a stake first (E)"; return false; }
                if (!stake.Covers(at, reach)) { why = $"outside the stake's reach ({reach:0} m)"; return false; }
                target = stake.Target; return true;
            }
            target = firstSet ? firstTarget : groundHere; return true;
        }

        // the whole cut and fill a patch needs to reach `target` (the preview's numbers), m3; also the share already within 3 cm
        public static void CutFill(IDigField ground, Vector2 c, float R, float target, out float cut, out float fill, out float flatShare)
        {
            cut = 0f; fill = 0f; int n = 0, flat = 0; float a = ground.Spacing * ground.Spacing;
            ground.Near(c, R, near);
            foreach (var q in near)
            {
                float d = ground.Ground(q.Key) - target; n++;
                if (d > 0f) cut += d * a; else fill -= d * a;
                if (Mathf.Abs(d) <= 0.03f) flat++;
            }
            flatShare = n > 0 ? flat / (float)n : 0f;
        }

        // ---------------- slump: dug or piled ground steeper than slumpDeg slides down (volume kept) ----------------
        // Only pairs where at least one point was edited take part, so the world as made is never touched. Returns m3 moved.
        public static float Slump(IDigField ground, Vector2 c, float r, PickSettings s)
        {
            float a = ground.Spacing * ground.Spacing, maxG = ground.Spacing * Mathf.Tan(s.slumpDeg * Mathf.Deg2Rad), moved = 0f;
            ground.Near(c, r, near);
            foreach (var q in near)
            {
                moved += Pair(ground, q.Key, ground.Step(q.Key, 1, 0), maxG, s);
                moved += Pair(ground, q.Key, ground.Step(q.Key, 0, 1), maxG, s);
            }
            return moved * a;
        }
        public static int SlumpUntilStable(IDigField ground, Vector2 c, float r, PickSettings s, int maxPasses = 200)
        {
            for (int n = 1; n <= maxPasses; n++) if (Slump(ground, c, r, s) < 1e-7f) return n;
            return maxPasses;
        }
        static float Pair(IDigField f, long ka, long kb, float maxG, PickSettings s)
        {
            if (!f.Valid(kb)) return 0f;
            if (!f.Edited(ka) && !f.Edited(kb)) return 0f;
            if (s.Hardness(f.Kind(ka)) <= 0f || s.Hardness(f.Kind(kb)) <= 0f) return 0f;
            float ga = f.Ground(ka), gb = f.Ground(kb), diff = ga - gb;
            if (Mathf.Abs(diff) <= maxG) return 0f;
            long hi = diff > 0f ? ka : kb, lo = diff > 0f ? kb : ka;
            float amt = (Mathf.Abs(diff) - maxG) * 0.5f * s.slumpRate;
            amt = Mathf.Min(amt, f.Ground(hi) - (f.BaseGround(hi) - s.maxDepth));
            amt = Mathf.Min(amt, f.BaseGround(lo) + s.maxRaise - f.Ground(lo));
            if (amt <= 1e-6f) return 0f;
            f.AddGround(hi, -amt); f.AddGround(lo, amt);
            return amt;
        }

        // steepest ground step between edited neighbours within r of c, degrees
        public static float SteepestDeg(IDigField f, Vector2 c, float r)
        {
            f.Near(c, r, near); float best = 0f;
            foreach (var q in near) foreach (var k2 in new[] { f.Step(q.Key, 1, 0), f.Step(q.Key, 0, 1) })
            {
                if (!f.Valid(k2) || (!f.Edited(q.Key) && !f.Edited(k2))) continue;
                best = Mathf.Max(best, Mathf.Atan(Mathf.Abs(f.Ground(q.Key) - f.Ground(k2)) / f.Spacing) * Mathf.Rad2Deg);
            }
            return best;
        }

        // ground volume removed below the made ground within r of c, m3 (positive = dug)
        public static float DugVolume(IDigField f, Vector2 c, float r)
        {
            f.Near(c, r, near); float v = 0f;
            foreach (var q in near) v += (f.BaseGround(q.Key) - f.Ground(q.Key)) * f.Spacing * f.Spacing;
            return v;
        }
        public static float SnowVolume(IDigField f, Vector2 c, float r)
        {
            f.Near(c, r, near); float v = 0f;
            foreach (var q in near) v += f.Snow(q.Key) * f.Spacing * f.Spacing;
            return v;
        }
    }
}
