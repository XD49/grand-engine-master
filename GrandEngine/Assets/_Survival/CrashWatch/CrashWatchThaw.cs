using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Swarm;
using GE.Survival.Thaw;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.CrashWatch
{
    // THAW-1 (the director 31 Dec): the thaw sites of the world, steps 1 to 3 (Thaw/ThawWorld.cs, Tables/thaw_sites.csv). This file is only
    // the scene side: the ice and what is in it when he is near, the fire's warmth at the ice, the world's clock, and once thawed a place to
    // search like any other (CrashWatchSearch). The sleeper is not in here. Switch thaw.sites, OFF.
    // Where sites lie and how many: the world's own places (Place/Places.cs, rows soldier, crate and machine of places.csv). This file only refuses a
    // place on the wreck, a sleeper, a tree, water or ground too steep for the block; the next place of the row is asked then. Fewer fit = fewer are laid.
    public static class CrashWatchThaw
    {
        public static bool On;
        /// <summary>Switch thaw.sleeper_big_fire, OFF: the sleeper on the same rule, by the row "sleeper" of the table (count 0: it is no site of this file, only its thaw reads the row). The rows sleeper.thaw_s, heat_none_c and heat_full_c are not read then</summary>
        public static bool SleeperOn { get => SwarmSleeper.ThawBy != null; set => SwarmSleeper.ThawBy = value ? SleeperRate : (System.Func<SwarmSleeper, float>)null; }
        static ThawKind sleeper; static bool said;
        static float SleeperRate(SwarmSleeper s)
        {
            if (sleeper == null) { sleeper = ThawKind.All().Find(k => k.Id == "sleeper"); if (sleeper == null) { Debug.LogError("THAW: no row \"sleeper\" in thaw_sites.csv: the sleeper thaws as before"); SleeperOn = false; return SwarmSleeper.ThawRate(s.settings, s.FaceC); } }
            var r = CrashWatchRig.I; bool live = r && r.Fire && r.Fire.W != null && r.One && r.One.Clock != null; if (!said) { said = true; Debug.Log(live ? $"THAW the sleeper thaws by its row: from {sleeper.StallC:0} C, full at {sleeper.FullC:0} C, top speed {sleeper.TopSpeed:0.0}" : "THAW the sleeper switch is on, but there is no fire or clock to read: it thaws as before"); } if (!live) return SwarmSleeper.ThawRate(s.settings, s.FaceC);
            return ThawRule.Rate(sleeper, s.GateFaceC >= 0f ? s.GateFaceC : FireC(r.Fire.W, s.Front), true, DayClock.NightS(r.One.Clock.S)); // asked only while its fire is lit
        }
        /// <summary>A site whose row draws the patrol is thawing: who, where, how strongly, and for how long since the last call, s. Office/patrol-signals-1 listens when it is in; nobody does now</summary>
        public static System.Action<ThawSite, Vector3, float, float> Calls;
        public static ThawWorld World { get; private set; } public static List<ThawKind> Kinds { get; private set; } public static int Thawed { get; private set; } public static int Emptied { get; private set; }
        // the ground a block takes: off his wake place, off every piece of the wreck, off the sleepers and off sites of another kind; what is drawn near him; how far he must be for one to come back
        public const float WakeM = 60f, WreckM = 20f, SleeperM = 60f, OthersM = 60f; const float WaterM = 8f, EvenDeg = 12f, SeenM = 110f, GoneM = 140f, AwayM = 80f, FlameM = 4.5f, EveryS = 0.5f, WordM = 4f;

        public sealed class Look { public ThawSite Site; public int Come; public Transform Root, Ice; public Material IceMat; public BoxCollider Body; public CrashWatchSearch.Spot Spot; public Renderer[] In; }
        public static readonly List<Look> Shown = new List<Look>();
        static Transform madeFor; static GE.Survival.Terrain.TerrainGen madeOn; static float next, clockWas, saidAt; static Material grey, dark; static string mine = "";
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { World = null; Kinds = null; Shown.Clear(); madeFor = null; madeOn = null; next = saidAt = 0f; clockWas = -1f; mine = ""; Thawed = Emptied = 0; grey = dark = null; Calls = null; Fill = false; kept = null; keptOf = landOf = null; sleeper = null; said = false; } // not ThawBy: the switches are read before this runs, and it would wipe the one just set

        /// <summary>The world's places as the sites ask for them: the row of the kind's name, then this file's own ground test</summary>
        sealed class RowPlaces : IThawPlaces
        {
            readonly CrashWatchRig r; public RowPlaces(CrashWatchRig rig) { r = rig; }
            public int Wanted(ThawKind k) => GE.Survival.Place.Places.Wanted(k.Id);
            public bool Next(ThawKind k, ref int from, IReadOnlyList<Vector2> same, IReadOnlyList<Vector2> others, Vector2? him, float awayM, out Vector2 at)
            {
                int i = from; while (GE.Survival.Place.Places.Next(k.Id, ref i, same, him, awayM, 0f, out at))
                { bool ok = true; for (int o = 0; ok && o < others.Count; o++) ok = (others[o] - at).magnitude >= OthersM; if (ok && Ground(r, k, at)) { from = i; return true; } }
                return false;
            }
        }
        // PLACE-4 (place.fill): the land holds the places (PlaceLand's two calls). Its rows keep them off the wreck, water, sleepers, trees and steep ground, so Ground below is not asked: the degrees are places_fill.csv's alone
        sealed class ByLand : IThawLand
        {
            readonly List<GE.Survival.Place.PlaceSpot> l = new List<GE.Survival.Place.PlaceSpot>(); static ThawSpot Of(GE.Survival.Place.PlaceSpot p) => new ThawSpot { Id = p.Id, At = p.At, FaceDeg = p.TurnDeg };
            public bool Near(ThawKind k, Vector2 him, float m, List<ThawSpot> into) { if (k.Model == "none" || !GE.Survival.Place.PlaceLand.Knows(k.Id)) return true; l.Clear(); if (!GE.Survival.Place.PlaceLand.Laid(k.Id, new Rect(him.x - m, him.y - m, 2f * m, 2f * m), l)) return false; foreach (var p in l) if ((p.At - him).sqrMagnitude <= m * m) into.Add(Of(p)); return true; }
            public int Spare(ThawKind k, int emptied, Vector2 him, float awayM, out ThawSpot at) { var a = GE.Survival.Place.PlaceLand.NextSpare(k.Id, emptied, him, awayM, out var p); at = Of(p); return a == GE.Survival.Place.PlaceAnswer.Found ? 1 : a == GE.Survival.Place.PlaceAnswer.NotYet ? 0 : -1; }
            static GE.Survival.Place.PlaceSpot Back(string kind, int id, Vector2 at, float face) => new GE.Survival.Place.PlaceSpot { Row = kind, Id = id, At = at, TurnDeg = face };
            public void Kept(ThawSite s) => GE.Survival.Place.PlaceLand.Keep(Back(s.Kind.Id, s.N, s.At, s.FaceDeg)); public void Emptied(ThawSite s) => GE.Survival.Place.PlaceLand.Take(s.Kind.Id, s.N); public void Settled(ThawSite was, ThawSpot at) => GE.Survival.Place.PlaceLand.Settle(was.Kind.Id, was.N, Back(was.Kind.Id, at.Id, at.At, at.FaceDeg));
        }
        /// <summary>True: the sites come from the land (place.fill), false: from the rows of places.csv, as before</summary>
        public static bool Fill { get; private set; }
        static string kept; static object keptOf, landOf; // the sites' state from a save, or from before the crash was laid anew, and the places it belongs to; the places World was made on
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Notes() => GE.Survival.Place.PlaceLand.Notes["thaw"] = (NotesOut, NotesIn); // before any load; with place.fill off nobody calls them
        static float[] NotesOut() { var t = Fill && World != null ? World.Save() : keptOf == (object)GE.Survival.Place.PlaceLand.I ? kept : null; if (string.IsNullOrEmpty(t)) return null; var f = new float[t.Length]; for (int i = 0; i < f.Length; i++) f[i] = t[i]; return f; }
        static void NotesIn(float[] f) { if (f == null) kept = ""; else { var c = new char[f.Length]; for (int i = 0; i < c.Length; i++) c[i] = (char)Mathf.RoundToInt(f[i]); kept = new string(c); } keptOf = GE.Survival.Place.PlaceLand.I; if (Fill) { foreach (var l in Shown) Hide(l); Shown.Clear(); World = null; madeFor = null; } }
        static void MakeByLand(CrashWatchRig r, float dayS)
        {
            var land = GE.Survival.Place.PlaceLand.I; if (World != null && landOf == (object)land) { kept = World.Save(); keptOf = land; } landOf = land; Clear(); Fill = true; Kinds = ThawKind.All(); World = new ThawWorld(r.T.Seed, new ByLand(), Kinds); clockWas = -1f; Thawed = Emptied = 0;
            bool any = !string.IsNullOrEmpty(kept) && keptOf == (object)land, had = any && World.Load(kept, Kinds); if (any && !had) Debug.LogError("THAW: the save's notes of the sites are not read"); kept = null; keptOf = null;
            var owed = new List<(int Id, double AtS)>(); foreach (var k in Kinds) { if (k.Model == "none") continue; if (!GE.Survival.Place.PlaceLand.Knows(k.Id)) { Debug.LogError($"THAW: no row \"{k.Id}\" in places_fill.csv: none is laid"); continue; } owed.Clear(); GE.Survival.Place.PlaceLand.Emptied(k.Id, owed); foreach (var o in owed) World.Owed(k, new ThawSpot { Id = o.Id, At = GE.Survival.Place.PlaceLand.At(o.Id) }, dayS); }
            Debug.Log($"THAW sites by the land (place.fill), seed {r.T.Seed}: {World.Sites.Count} changed ones known{(had ? ", from notes" : "")}");
        }
        // even dry ground all over the block's own circle, off the wreck and off the sleepers: read from the land itself, so it needs no loaded ground
        public static bool Ground(CrashWatchRig r, ThawKind k, Vector2 q)
        {
            if ((q - new Vector2(r.SpawnAt.x, r.SpawnAt.z)).magnitude < WakeM) return false; if (CrashLayout.Current != null) foreach (var p in CrashLayout.Current.Puts) if (p.Inside(q, WreckM)) return false; var g = r.T.Gen; float R = 0.5f * Mathf.Max(k.Size.x, k.Size.z) + 1.5f, h0 = g.Height(q.x, q.y), most = Mathf.Tan(EvenDeg * Mathf.Deg2Rad) * R;
            for (int a = 0; a < 8; a++) { float w = a * Mathf.PI / 4f; if (Mathf.Abs(g.Height(q.x + Mathf.Sin(w) * R, q.y + Mathf.Cos(w) * R) - h0) > most) return false; }
            if (g.Info(q.x, q.y, WaterM + 4f).WaterDist <= WaterM) return false;
            if (g.Valley?.Forest != null && g.Valley.Forest.Near(q.x, q.y, 0.5f * Mathf.Max(k.Size.x, k.Size.z) + 0.3f).Count > 0) return false; // no trunk through the ice (the rows do not ask for trees)
            foreach (var s in CrashWatchSleepers.Spots) if (new Vector2(s.At.x - q.x, s.At.z - q.y).magnitude < SleeperM) return false;
            return true;
        }
        static void Make(CrashWatchRig r)
        {
            Clear(); Kinds = ThawKind.All(); var mid = new Vector2(r.SpawnAt.x, r.SpawnAt.z);
            World = new ThawWorld(r.T.Seed, new RowPlaces(r)); World.Make(Kinds); foreach (var k in Kinds) if (k.Model != "none" && !GE.Survival.Place.Places.Has(k.Id)) Debug.LogError($"THAW: no row \"{k.Id}\" in places.csv: none is laid"); clockWas = -1f; Thawed = Emptied = 0;
            var b = new System.Text.StringBuilder(); foreach (var s in World.Sites) b.Append($" {s.Kind.Id} {(s.At - mid).magnitude:0} m;"); Debug.Log($"THAW sites, seed {r.T.Seed}: {World.Sites.Count} laid:{b}{(World.Short.Count > 0 ? " SHORT: " + string.Join(", ", World.Short) : "")}");
        }
        static void Off() { if (Fill && World != null) { kept = World.Save(); keptOf = landOf; } Clear(); madeFor = null; Fill = false; }
        static void Clear() { foreach (var l in Shown) Hide(l); Shown.Clear(); World = null; }
        /// <summary>PACK-SAVE-1: the sites as the save had them (ThawWorld's own text). The ice shown now is taken away and shown anew from the loaded sites. False: no thaw world here, or another seed's text (nothing changed)</summary>
        // for callers that do not know the thaw world's own types (the save's block, a check)
        public static string SaveText() => World?.Save();
        public static int SiteCount => World != null ? World.Sites.Count : -1;
        /// <summary>One line a site that matters to a save: the first three, and every one thawed at all or emptied</summary>
        public static List<string> SiteLines() { var l = new List<string>(); if (World == null) return l; int k = 0; foreach (var s in World.Sites) { k++; if (k <= 3 || s.Thaw > 0f || s.Emptied) l.Add($"thaw site {k}: {s.Kind.Id} at {s.At.x:0.0}, {s.At.y:0.0}, thawed {s.Thaw:0.000}, emptied {s.Emptied}, holds {s.Left.Count}"); } return l; }
        /// <summary>A CHECK's own: site i set to so far thawed, emptied or not (no fire did it). False: no such site</summary>
        public static bool GateSet(int i, float thaw, bool emptied) { if (World == null || i < 0 || i >= World.Sites.Count) return false; World.Sites[i].Thaw = thaw; if (emptied) World.Empty(World.Sites[i], 86400f); return true; }
        public static bool FromSave(string text) { if (World == null || Kinds == null) return false; var was = new List<Look>(Shown); if (!World.Load(text, Kinds)) return false; foreach (var l in was) Hide(l); Shown.Clear(); return true; }

        public static void Tick(CrashWatchRig r)
        {
            if (!On || !r.CrashLaid || !r.CrashRoot) { if (World != null) Off(); return; }
            if (r.S.sleepersOn && !CrashWatchSleepers.Picked) return; // the sleepers' places first: the sites keep off them
            if (GE.Survival.Place.PlaceSwitch.Fill && !GE.Survival.Place.PlaceLand.On) return; // no places in this world (said by PlaceLand): the old rows do not step in
            if (GE.Survival.Place.PlaceLand.On)
            {
                if (madeFor != r.CrashRoot || madeOn != r.T.Gen) { if (!r.One || r.One.Clock == null) return; MakeByLand(r, DayClock.CycleS(r.One.Clock.S)); madeFor = r.CrashRoot; madeOn = r.T.Gen; }
            }
            else GE.Survival.Place.Places.Ask(); if (!GE.Survival.Place.PlaceLand.On && (madeFor != r.CrashRoot || madeOn != r.T.Gen)) { if (!GE.Survival.Place.Places.Ready) return; Fill = false; madeFor = r.CrashRoot; madeOn = r.T.Gen; Make(r); }
            var one = r.One; if (!r.T.Player || !one || one.Clock == null) return; var him3 = r.T.Player.transform.position; Words(r, him3);
            if (Time.time < next) return; next = Time.time + EveryS;
            var cs = one.Clock.S; float t = one.Clock.T, cyc = DayClock.CycleS(cs), dt = clockWas < 0f ? 0f : Mathf.Repeat(t - clockWas, cyc); clockWas = t; if (dt > 0.9f * cyc) dt = 0f; /* the clock set back a little: not a day gone by */
            var him = new Vector2(him3.x, him3.z); World.Step(dt, him, Fill ? GoneM : AwayM); /* by the land: neither the empty one goes nor the new one comes where he sees it */
            if (Fill) { World.Look(him, GoneM); for (int i = Shown.Count - 1; i >= 0; i--) if (!World.Sites.Contains(Shown[i].Site)) { Hide(Shown[i]); Shown.RemoveAt(i); } }
            foreach (var s in World.Sites)
            {
                float d = (s.At - him).magnitude; var l = Shown.Find(x => x.Site == s);
                if (l != null && (l.Come != s.Come || d > GoneM)) { Hide(l); Shown.Remove(l); l = null; }
                if (l == null && d < SeenM && r.T.Ground != null && r.T.Ground.Contains(s.At.x, s.At.y)) { l = Show(r, s); Shown.Add(l); }
                if (l == null) continue;
                if (!s.Thawed)
                {
                    bool flame = Flame(r.Fire, l); if (World.Warm(s, flame ? IceC(r.Fire, l) : 0f, flame, dt, DayClock.NightS(cs))) { Thawed++; for (int i = 0; i < s.Left.Count; i++) if (s.Left[i].word == "scrap") s.Left[i] = ("cloth", s.Left[i].n); /* the search's word for it */ Debug.Log($"THAW {s.Kind.Id} {s.N + 1} is thawed: {string.Join(", ", s.Left.ConvertAll(x => $"{x.word} x{x.n}"))}"); GE.Survival.Core.Sfx.Play("ice_crack", l.Root.position, 1f, 0.8f); }
                    if (s.Rate > 0f && s.Kind.Draws > 0f) Calls?.Invoke(s, l.Root.position, s.Kind.Draws, dt);
                    Ice(l);
                }
                if (s.Thawed) Search(l, DayClock.CycleS(cs));
            }
        }
        // ---- the fire at it ----
        static bool Flame(WoodFireRig fire, Look l)
        {
            if (!fire || fire.W == null) return false; foreach (var g in fire.W.Groups) { if (g.Burning <= 0 || g.Held || g.Kw - g.CarriedKw <= 0.05f) continue; var d = g.At - l.Root.position; d.y = 0f; if (d.magnitude <= FlameM + g.Radius) return true; } return false;
        }
        // the warmest of the block's four sides: he may set the fire on any side. The fire's own output there, falling off as its warm pool does (WoodFire.PoolFeltC),
        // but WITHOUT the cap of 70 degrees that is for his body (warmGroupMaxC): under that cap a small fire and a big one read the same. Several fires add up; a carried torch does not count
        public static float IceC(WoodFireRig fire, Look l)
        {
            var z = l.Site.Kind.Size; float c = 0f; for (int i = 0; i < 4; i++) c = Mathf.Max(c, FireC(fire.W, l.Root.position + (i < 2 ? l.Root.right * ((i == 0 ? 0.5f : -0.5f) * z.x) : l.Root.forward * ((i == 2 ? 0.5f : -0.5f) * z.z)))); return c;
        }
        public static float FireC(GE.Survival.Fire.WoodFire w, Vector3 at)
        {
            float c = 0f; foreach (var g in w.Groups)
            {
                if (g.Held) continue; float kw = Mathf.Max(0f, g.Kw - g.CarriedKw), edge = w.WarmEdgeM(g); var d = at - g.At; d.y = 0f; float m = d.magnitude; if (edge <= 0f || m >= edge) continue;
                c += w.Set.feltCPerKw * 4f * kw * (1f - Mathf.Pow(m / edge, Mathf.Max(1f, w.Set.warmPoolPow)));
            }
            return c;
        }
        // ---- what he reads: plain words, no numbers; never over another line ----
        static void Words(CrashWatchRig r, Vector3 him)
        {
            var fire = r.Fire; var cam = r.T.Camera ? r.T.Camera.Cam : Camera.main; if (!fire || !cam || CrashWatchDeath.Down) return; string now = fire.SayNow; if (now.Length > 0 && now != mine) return;
            foreach (var l in Shown)
            {
                if (l.Site.Thawed) continue; var d = l.Root.position - him; d.y = 0f; if (d.magnitude > WordM + 0.5f * l.Site.Kind.Size.z) continue;
                var to = l.Root.position - cam.transform.position; to.y = 0f; var look = cam.transform.forward; look.y = 0f; if (Vector3.Angle(look, to) > 30f) continue; // he faces it; how far he looks down does not matter
                string w = l.Site.Kind.Word, say = l.Site.Rate > 0f ? (ThawRule.Speed(l.Site.Kind, l.Site.IceC) < 1f ? $"{w}: the ice melts slowly, a bigger fire is faster" : $"{w}: the ice is melting") : l.Site.IceC > 0f ? $"{w}: this fire is too weak or too far off to melt the ice" : l.Site.Thaw > 0f ? $"{w}: half in the ice still, the fire is out" : $"{w}, shut in ice: a fire beside it melts it";
                if (say == mine && now.Length > 0 && Time.unscaledTime < saidAt + 0.3f) return; mine = say; saidAt = Time.unscaledTime; fire.Say(say, 0.5f); return;
            }
        }
        // ---- the look: grey stand-ins ----
        static Look Show(CrashWatchRig r, ThawSite s)
        {
            var k = s.Kind; var lit = Shader.Find("Universal Render Pipeline/Lit"); if (!grey) { grey = new Material(lit) { name = "Thaw site (grey-box)", color = new Color(0.36f, 0.37f, 0.38f) }; dark = new Material(lit) { name = "Thaw site, emptied (grey-box)", color = new Color(0.17f, 0.175f, 0.18f) }; }
            var root = new GameObject($"Thaw: {k.Id} {s.N + 1}").transform; float y = r.GroundY(s.At.x, s.At.y); for (int i = 0; i < 4; i++) { var c = Quaternion.Euler(0f, s.FaceDeg + i * 90f, 0f) * Vector3.forward * (0.45f * (i % 2 == 0 ? k.Size.z : k.Size.x)); y = Mathf.Min(y, r.GroundY(s.At.x + c.x, s.At.y + c.z)); }
            root.SetPositionAndRotation(new Vector3(s.At.x, y, s.At.y), Quaternion.Euler(0f, s.FaceDeg, 0f)); // on the lowest of its corners: no side hangs
            var l = new Look { Site = s, Come = s.Come, Root = root };
            if (k.Model == "machine") { Box(root, new Vector3(0f, 0.62f, -0.1f), new Vector3(0.7f, 0.5f, 1.1f)); Box(root, new Vector3(0f, 0.8f, 0.6f), new Vector3(0.4f, 0.32f, 0.4f)); for (int i = 0; i < 4; i++) Box(root, new Vector3((i % 2 == 0 ? -1f : 1f) * 0.42f, 0.27f, i < 2 ? -0.5f : 0.4f), new Vector3(0.14f, 0.54f, 0.14f)); }
            else { var src = Resources.Load<GameObject>("CrashWatch/" + k.Model); if (!src) Debug.LogError("THAW: model missing: " + k.Model); else { var go = Object.Instantiate(src, root, false); foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.Destroy(c); } }
            l.In = root.GetComponentsInChildren<Renderer>(true); foreach (var m in l.In) m.sharedMaterial = s.Emptied ? dark : grey;
            l.Body = root.gameObject.AddComponent<BoxCollider>();
            if (!s.Thawed)
            {
                var ice = GameObject.CreatePrimitive(PrimitiveType.Cube); ice.name = "ice"; Object.Destroy(ice.GetComponent<Collider>()); l.Ice = ice.transform; l.Ice.SetParent(root, false);
                var m = new Material(lit) { name = "Thaw ice (grey-box)", renderQueue = (int)RenderQueue.Transparent }; m.SetFloat("_Surface", 1f); m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.SetFloat("_Smoothness", 0.9f); l.IceMat = m; var mr = ice.GetComponent<Renderer>(); mr.sharedMaterial = m; mr.shadowCastingMode = ShadowCastingMode.Off;
            }
            Ice(l); return l;
        }
        static void Box(Transform root, Vector3 at, Vector3 size) { var b = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; Object.Destroy(b.GetComponent<Collider>()); b.SetParent(root, false); b.localPosition = at; b.localScale = size; }
        // the ice shrinks and clears with the thaw; gone, only what was in it is solid
        static void Ice(Look l)
        {
            var z = l.Site.Kind.Size; float t = l.Site.Thaw;
            if (l.Site.Thawed || !l.Ice)
            {
                if (l.Ice) { Object.Destroy(l.Ice.gameObject); Object.Destroy(l.IceMat); l.Ice = null; } if (!l.Body || l.In.Length == 0) return; var b = new Bounds(); bool any = false;
                foreach (var m in l.In) { var o = m.localBounds; for (int i = 0; i < 8; i++) { var p = l.Root.InverseTransformPoint(m.transform.TransformPoint(o.center + Vector3.Scale(o.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1)))); if (!any) { b = new Bounds(p, Vector3.zero); any = true; } else b.Encapsulate(p); } }
                l.Body.center = b.center; l.Body.size = b.size * 0.9f; return;
            }
            var s = Vector3.Scale(z, new Vector3(Mathf.Lerp(1f, 0.72f, t), Mathf.Lerp(1f, 0.8f, t), Mathf.Lerp(1f, 0.8f, t))); l.Ice.localScale = s + Vector3.up * 0.4f; l.Ice.localPosition = Vector3.up * (0.5f * s.y - 0.2f); // 0.4 m of it stands in the snow
            l.IceMat.SetColor("_BaseColor", new Color(0.72f, 0.84f, 0.92f, Mathf.Lerp(0.72f, 0.18f, t))); l.Body.center = Vector3.up * (0.5f * s.y); l.Body.size = s;
        }
        // ---- thawed: a place to search like any other; emptied, its days run ----
        static void Search(Look l, float dayS)
        {
            var find = CrashWatchSearch.I; var s = l.Site; if (s.Emptied || !find || !find.Laid) return;
            if (l.Spot != null && l.Spot.Searched) { World.Empty(s, dayS); Emptied++; foreach (var m in l.In) if (m) m.sharedMaterial = dark; Drop(l); Debug.Log($"THAW {s.Kind.Id} {s.N + 1} is emptied: back at another place after {s.Kind.BackDays:0.#} days, when one is free; {World.Waiting} wait for a place now"); return; }
            if (l.Spot != null && find.Spots.Contains(l.Spot)) return; // laid again after a restart of the search: put back
            l.Spot = new CrashWatchSearch.Spot { Row = new CrashWatchSettings.Find { name = "thaw " + s.Kind.Id, model = CrashWatchSettings.FindModel.KitBag, holds = "" }, Word = s.Kind.Word, At = l.Root.position + Vector3.up * 0.35f, Look = l.In };
            l.Spot.Left = s.Left; find.Spots.Add(l.Spot);
        }
        static void Drop(Look l) { if (l.Spot != null && CrashWatchSearch.I) CrashWatchSearch.I.Spots.Remove(l.Spot); l.Spot = null; }
        static void Hide(Look l) { Drop(l); if (l.IceMat) Object.Destroy(l.IceMat); if (l.Root) Object.Destroy(l.Root.gameObject); }
    }
}
