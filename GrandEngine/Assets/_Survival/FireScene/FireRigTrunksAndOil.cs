using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.Haul;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE-PLAY-2 (director 12-11: he dragged a whole log into the fire, poured oil, and nothing happened).
    // 1. A lying trunk is fuel. The part of it inside a fire place (within baseRadius + 0.3 m of the middle, the same rule a lying
    //    piece goes in by) is one fuel piece IN that fire, tagged with the trunk. The fire's own rules catch it (thick: an
    //    established fire, slowly; oiled: at a quarter of the need), keep it alight and burn it. As it burns, a trunk end in the
    //    fire burns back to the fire's edge; a trunk lying across the fire burns through into two trunks. Pushed in further, the
    //    new part feeds the fire again. Grabbed and dragged out, what burned is gone and the rest stays with the trunk.
    // 2. Oil poured on a trunk out of a fire lies on it as a flare: it burns off the surface and chars it. The trunk itself only
    //    burns where a fire holds it (1).
    // 3. O held pours where the crosshair points (pourLps): into the fire looked at, onto a trunk, onto a lying piece, else onto
    //    the ground as a trail of patches (one every trailStepM the aim moves). Lit at one end, the flame runs along it (runMs on
    //    bare ground, runSnowMs on snow). On snow it burns at half rate, smoky and steaming, and sputters out once the oil on top
    //    is gone (the soaked oil stays).
    public sealed partial class FireRig
    {
        public sealed class TrunkInFire { public TrunkRig Rig; public WorldFire Fire; public int Tag; public float Kg0, T0, T1; public bool AtHead, AtTail; public Vector3 Head0, Tail0, HeadNow, TailNow; }
        public readonly List<TrunkInFire> TrunkFires = new List<TrunkInFire>();
        public int BurnThroughs { get; private set; }
        public float PouredL { get; private set; }
        public string PourWhat { get; private set; } = "";
        public float TrunkInR => B.baseRadius + 0.3f;
        public const float BurnedThroughShare = 0.9f;
        int tagSeq; float pourSayAt, sputterSayAt; WorldSpill pourSpill;

        // ---- 1. trunks in fires ----

        // the part of the segment a-b inside the circle (c, r), as t0..t1 along a->b; returns its length (0: none) (tested)
        public static float ChordIn(Vector2 a, Vector2 b, Vector2 c, float r, out float t0, out float t1)
        {
            t0 = t1 = 0f; var d = b - a; float l2 = d.sqrMagnitude; if (l2 < 1e-8f) return 0f;
            var f = a - c; float bb = Vector2.Dot(f, d), cc = f.sqrMagnitude - r * r, disc = bb * bb - l2 * cc;
            if (disc <= 0f) return 0f; float s = Mathf.Sqrt(disc);
            t0 = Mathf.Clamp01((-bb - s) / l2); t1 = Mathf.Clamp01((-bb + s) / l2);
            return t1 > t0 ? (t1 - t0) * Mathf.Sqrt(l2) : 0f;
        }
        // the fuel piece for length m of a trunk (dry wood by the trunk rules' density, its wetness, its thickness in cm)
        public static FuelPiece TrunkPart(TrunkSettings s, float radius, float wet, float m, int tag)
        {
            var p = FuelPiece.Wood(GE.Survival.Haul.Trunk.Mass(m, radius, s.dryKgM3, 0f), radius * 200f, wet); p.Tag = tag; return p;
        }

        // FIRE-PLAY-3 (for FireView.ShowAlong, Coder 4): the part of a trunk inside its fire now, end to end, and the output it gives
        // (the fire's output by the part's share of the burning wood; 0 while it is not alight). False when the part is gone.
        public bool TrunkSegment(TrunkInFire t, out Vector3 a, out Vector3 b, out float kw)
        {
            a = b = Vector3.zero; kw = 0f; if (t == null || !t.Rig || !t.Rig.Has || !FindTag(t.Tag, out var fire, out int i)) return false;
            var edge0 = Vector3.Lerp(t.Head0, t.Tail0, t.T0); var edge1 = Vector3.Lerp(t.Head0, t.Tail0, t.T1);
            a = t.AtHead ? t.Rig.T.Head : edge0; b = t.AtTail ? t.Rig.T.Tail : edge1;
            var p = fire.B.Pieces[i]; float lit = 0f; foreach (var q in fire.B.Pieces) if (q.Lit) lit += q.Kg;
            kw = p.Lit && lit > 0f ? fire.B.Kw * p.Kg / lit : 0f; return true;
        }
        bool Linked(TrunkRig r) { foreach (var t in TrunkFires) if (t.Rig == r) return true; return false; }
        bool FindTag(int tag, out WorldFire fire, out int i)
        {
            foreach (var f in Fires) for (int k = 0; k < f.B.Pieces.Count; k++) if (f.B.Pieces[k].Tag == tag) { fire = f; i = k; return true; }
            fire = null; i = -1; return false;
        }

        void StepTrunks()
        {
            for (int k = TrunkFires.Count - 1; k >= 0; k--)
            {
                var t = TrunkFires[k]; var r = t.Rig;
                bool there = FindTag(t.Tag, out var fire, out int i); if (there) t.Fire = fire; // side fires join: the part moves with its fire
                float left = there ? fire.B.Pieces[i].Kg : 0f;
                if (!there) // gone without burning (a side fire went out and left it on the ground): it is wood on the ground now
                    for (int w = Wood.Count - 1; w >= 0; w--) if (Wood[w].P.Tag == t.Tag) { left = Wood[w].P.Kg; Destroy(Wood[w].T.gameObject); Wood.RemoveAt(w); }
                float burned = 1f - Mathf.Clamp01(left / Mathf.Max(1e-4f, t.Kg0));
                if (there && (fire.B.Pieces[i].Lit || fire.B.Pieces[i].Charred) && r) r.Char();
                if (!r || !r.Has) { TrunkFires.RemoveAt(k); continue; }
                bool moved = Vector3.Distance(r.T.Head, t.HeadNow) > 0.15f || Vector3.Distance(r.T.Tail, t.TailNow) > 0.15f;
                if (r.T.Held || moved) // dragged out: what burned is gone, the rest stays with the trunk
                {
                    if (there) fire.B.Pieces.RemoveAt(i);
                    TrunkFires.RemoveAt(k); continue;
                }
                bool done = !there || burned >= BurnedThroughShare; // the last tenth is a thin charred neck: it breaks
                if (t.AtHead || t.AtTail) // an end in the fire burns back to the fire's edge
                {
                    var edge = Vector3.Lerp(t.Head0, t.Tail0, t.AtHead ? t.T1 : t.T0);
                    if (t.AtHead) r.T.Head = Vector3.Lerp(t.Head0, edge, done ? 1f : burned); else r.T.Tail = Vector3.Lerp(t.Tail0, edge, done ? 1f : burned);
                    r.T.Kg = GE.Survival.Haul.Trunk.Mass(r.T.Length, r.T.Radius, r.Rules.dryKgM3, r.T.Wet); t.HeadNow = r.T.Head; t.TailNow = r.T.Tail;
                    if (!done) continue;
                    if (there) { var q = fire.B.Pieces[i]; q.Tag = 0; fire.B.Pieces[i] = q; } // what is left of it is the fire's own now
                    TrunkFires.RemoveAt(k);
                    if (r.T.Length < r.Rules.minPieceM) { if (there) fire.B.Add(TrunkPart(r.Rules, r.T.Radius, r.T.Wet, r.T.Length, 0)); r.Remove(); }
                    Say("the trunk burned back to the fire's edge: push it in");
                    continue;
                }
                if (!done) continue; // across the fire: whole until it burns through
                TrunkFires.RemoveAt(k);
                if (there) { var q = fire.B.Pieces[i]; q.Tag = 0; fire.B.Pieces[i] = q; }
                float len = Vector3.Distance(t.Head0, t.Tail0);
                r.BurnInTwo(t.T0 * len, t.T1 * len); BurnThroughs++;
                Say("the trunk burned through: two trunks");
            }
            // new: a lying trunk with a part in a fire place gives that part to the fire
            foreach (var r in TrunkRig.All)
            {
                if (!r || !r.Has || r.T.Held || r.T.EaseT > 0f || r.T.Vel.sqrMagnitude > 0.01f || Linked(r)) continue;
                foreach (var f in Fires)
                {
                    if (!f.Spot && !f.B.Alive) continue;
                    float m = ChordIn(Xz(r.T.Head), Xz(r.T.Tail), f.B.At, TrunkInR, out float t0, out float t1); if (m < settings.trunkMinChordM) continue;
                    bool head = t0 <= 1e-3f, tail = t1 >= 1f - 1e-3f;
                    if (head && tail) { f.B.Add(TrunkPart(r.Rules, r.T.Radius, r.T.Wet, r.T.Length, 0)); r.Remove(); Say("the whole trunk is in the fire"); break; }
                    var p = TrunkPart(r.Rules, r.T.Radius, r.T.Wet, m, ++tagSeq); p.Charred = r.Charred; f.B.Add(p);
                    TrunkFires.Add(new TrunkInFire { Rig = r, Fire = f, Tag = tagSeq, Kg0 = p.Kg, T0 = t0, T1 = t1, AtHead = head, AtTail = tail, Head0 = r.T.Head, Tail0 = r.T.Tail, HeadNow = r.T.Head, TailNow = r.T.Tail });
                    break;
                }
            }
        }

        // ---- 2 + 3. oil ----

        WorldSpill MakeSpill(OilSpill s, TrunkRig onTrunk)
        {
            var pool = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform; pool.name = onTrunk ? "Oil on a trunk" : "Oil"; Destroy(pool.GetComponent<Collider>());
            pool.GetComponent<Renderer>().sharedMaterial = oilMat; pool.SetParent(root, false);
            var w = new WorldSpill { S = s, Pool = pool, V = FireView.Make(root, settings, "Oil fire"), OnTrunk = onTrunk }; Spills.Add(w); return w;
        }
        Vector3 SpillAt(WorldSpill sp)
        {
            var r = sp.OnTrunk;
            if (r && r.Has) { var h = Xz(r.T.Head); var t = Xz(r.T.Tail); var q = TrunkRules.Closest(h, t, sp.S.At); float len = Vector2.Distance(h, t), u = len > 1e-4f ? Vector2.Distance(h, q) / len : 0f; return Vector3.Lerp(r.T.Head, r.T.Tail, u) + Vector3.up * r.T.Radius; }
            return OnSurface(new Vector3(sp.S.At.x, 0f, sp.S.At.y));
        }
        float SpillShowR(WorldSpill sp) => sp.OnTrunk && sp.OnTrunk.Has ? Mathf.Min(sp.S.Radius, sp.OnTrunk.T.Radius * 1.2f) : sp.S.Radius;

        // seconds after a patch caught before the flame reaches a patch whose middle is centreM away (tested)
        public static float RunDelayS(FireSceneSettings s, float centreM, bool onSnow) => centreM / Mathf.Max(0.01f, onSnow ? s.runSnowMs : s.runMs);

        void StepOil(float gdt)
        {
            foreach (var a in Spills)
            {
                if (a.S.Sputtered && !a.SputterSaid)
                {
                    a.SputterSaid = true; a.SputterS = 3f;
                    if (Time.unscaledTime >= sputterSayAt && Vector2.Distance(PlayerXZ, a.S.At) < 12f) { sputterSayAt = Time.unscaledTime + 5f; Say("the oil on the snow sputters out"); }
                }
                if (!a.S.Lit) continue;
                a.LitT += gdt; if (a.OnTrunk) a.OnTrunk.Char();
                foreach (var b in Spills)
                {
                    if (b == a || b.S.Lit || b.S.Sputtered || b.S.Litres <= 1e-4f) continue;
                    float cd = Vector2.Distance(a.S.At, b.S.At); if (cd - a.S.Radius - b.S.Radius > settings.trailJumpM) continue;
                    if (a.LitT >= RunDelayS(settings, cd, a.S.OnSnow || b.S.OnSnow)) b.S.LightByFlame();
                }
            }
        }

        // O held: pour where the crosshair points; the litres left show in the message line while pouring
        public void Pour(bool held, float rdt)
        {
            if (!held) { pourSpill = null; return; }
            if (OilL <= 0f) { if (Time.unscaledTime >= pourSayAt) { pourSayAt = Time.unscaledTime + 2f; Say("the can is empty"); } return; }
            float dl = Mathf.Min(OilL, settings.pourLps * rdt); if (dl <= 0f) return;
            PourStep(dl);
            if (Time.unscaledTime >= pourSayAt || OilL <= 0f) { pourSayAt = Time.unscaledTime + 0.4f; Say($"pouring oil {PourWhat}: {OilL:0.0} l left"); }
        }
        public void PourStep(float dl)
        {
            dl = Mathf.Min(dl, OilL); if (dl <= 0f) return; OilL -= dl; PouredL += dl;
            var f = AimedFire(); if (f != null) { f.B.PourOil(dl); pourSpill = null; PourWhat = "on " + FireName(f); return; }
            var at = PourAim(); var xz = Xz(at);
            var tr = TrunkAt(xz, out var onAxis); if (tr) { PourOnTrunk(tr, onAxis, dl); PourWhat = "on the trunk"; return; }
            foreach (var w in Wood) if (Vector2.Distance(Xz(w.T.position), xz) <= 0.3f) { w.P.OilL += dl; pourSpill = null; PourWhat = $"on the {w.Kind}"; return; }
            if (pourSpill != null && pourSpill.OnTrunk == null && Spills.Contains(pourSpill) && Vector2.Distance(pourSpill.S.At, xz) < settings.trailStepM) pourSpill.S.Pour(B, dl);
            else pourSpill = PourOilAt(at, dl);
            PourWhat = pourSpill.S.OnSnow ? "on the snow" : "on the ground";
        }
        // the fire under the crosshair (the X rule's "looked at", in feed reach), else none: aim decides
        WorldFire AimedFire()
        {
            FeedTarget(out _); int look = -1;
            for (int i = 0; i < feedC.Count; i++) { var x = feedC[i]; if (x.Dist > x.Reach || x.OffDeg > x.RadiusDeg + OnTreeSlackDeg) continue; if (look < 0 || x.OffDeg < feedC[look].OffDeg) look = i; }
            return look < 0 ? null : Fires[look];
        }
        // where the crosshair meets the ground, at most pourReachM from the player
        Vector3 PourAim()
        {
            var pt = one.Valley.Player.transform; var p = pt.position; var cam = one.Valley.Camera ? one.Valley.Camera.Cam.transform : null;
            var hit = Vector3.zero; bool got = false;
            if (cam) { var ray = new Ray(cam.position, cam.forward); for (float d = 0.2f; d < 14f; d += 0.05f) { var q = ray.GetPoint(d); if (!bound.Contains(q.x, q.z)) break; if (bound.SurfaceHeight(q.x, q.z) >= q.y) { hit = q; got = true; break; } } }
            if (!got) { var fw = pt.forward; fw.y = 0f; hit = p + (fw.sqrMagnitude > 1e-4f ? fw.normalized : Vector3.forward); }
            var off = Xz(hit) - Xz(p); if (off.magnitude > settings.pourReachM) off = off.normalized * settings.pourReachM;
            return OnSurface(new Vector3(p.x + off.x, 0f, p.z + off.y));
        }
        TrunkRig TrunkAt(Vector2 xz, out Vector3 onAxis)
        {
            onAxis = default; TrunkRig best = null; float bd = float.MaxValue;
            foreach (var r in TrunkRig.All)
            {
                if (!r || !r.Has || r.T.Held) continue; var h = Xz(r.T.Head); var t = Xz(r.T.Tail); var q = TrunkRules.Closest(h, t, xz); float d = Vector2.Distance(q, xz);
                if (d > r.T.Radius + 0.15f || d >= bd) continue; bd = d; best = r; float len = Vector2.Distance(h, t);
                onAxis = Vector3.Lerp(r.T.Head, r.T.Tail, len > 1e-4f ? Vector2.Distance(h, q) / len : 0f);
            }
            return best;
        }
        void PourOnTrunk(TrunkRig tr, Vector3 onAxis, float dl)
        {
            var xz = Xz(onAxis);
            foreach (var sp in Spills) if (sp.OnTrunk == tr && Vector2.Distance(sp.S.At, xz) < settings.trailStepM) { sp.S.Pour(B, dl); pourSpill = sp; return; }
            pourSpill = MakeSpill(new OilSpill(B, xz, dl, false), tr);
        }

        // a lit piece laid down: in a fire lay it goes in and lights it; else a small fire of its own that takes the dry wood it lies
        // on (the fire's rules light what is thin enough); oil under it catches (the spill step: any flame)
        const float BrandTouchM = 0.35f;
        void LayBrand(Lying l, Vector3 at)
        {
            var xz = Xz(at); var f = NearestFire(xz, B.baseRadius + 0.3f);
            if (f != null) { f.B.AddKeepLit(B, l.P); GiveBrand(l, f.B); Destroy(l.T.gameObject); Say($"the burning {l.Kind} laid in {FireName(f)}"); return; }
            var nf = AddFire(at, false, false); nf.B.AddKeepLit(B, l.P); GiveBrand(l, nf.B); Destroy(l.T.gameObject);
            int n = 0;
            for (int k = Wood.Count - 1; k >= 0; k--) { var w = Wood[k]; if (Vector2.Distance(Xz(w.T.position), xz) > BrandTouchM) continue; nf.B.Add(w.P); Destroy(w.T.gameObject); Wood.RemoveAt(k); n++; }
            Say(n > 0 ? $"the burning {l.Kind} laid on the wood" : $"the burning {l.Kind} laid down");
        }

        // C: oil in reach, nearer than the fire place, takes the match (soaked into snow and sputtered, it will not)
        bool MatchOnOil(WorldFire f, out Burn.LightResult r)
        {
            r = Burn.LightResult.NoDryTinder; WorldSpill best = null; float bd = settings.fireReachM;
            foreach (var sp in Spills) { if (sp.S.Lit || sp.S.Litres <= 1e-3f) continue; float d = Mathf.Max(0f, Vector2.Distance(PlayerXZ, sp.S.At) - sp.S.Radius); if (d <= bd) { bd = d; best = sp; } }
            if (best == null || f != null && Vector2.Distance(PlayerXZ, f.B.At) - B.baseRadius < bd) return false;
            if (Matches <= 0) { Say("no matches left"); r = Burn.LightResult.NoMatches; return true; }
            Matches--;
            if (best.S.LightByFlame()) { r = Burn.LightResult.Lit; Say($"the oil caught  ({Matches} left)"); }
            else Say($"the oil is soaked into the snow: it will not take  ({Matches} left)");
            return true;
        }
    }
}
