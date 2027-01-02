using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>Snow, sparks and splinters of the fight, and its plain materials. Grey-box looks: Art redoes them after the director's verdict</summary>
    public static class FightBits
    {
        public const int Layer = 2; // the machines' bodies: left out of the eyes, the steering and the camera; the gun asks every layer
        public const int World = ~(1 << Layer);
        public enum Puff { Snow, Spark, Wood, Iron, /* red drops of a core */ Ember, /* blue drops of the brain's glass */ Cold }
        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>(); static ParticleSystem[] sys; static Mesh cube, ball;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { mats.Clear(); sys = null; cube = ball = null; }

        public static Material Mat(string name, Color c, float smooth = 0.25f, float metal = 0f)
        {
            if (mats.TryGetValue(name, out var m) && m) return m; m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "fight " + name, enableInstancing = true };
            m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", metal); m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.black); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; mats[name] = m; return m;
        }
        static Mesh Prim(ref Mesh m, PrimitiveType t) { if (m) return m; var g = GameObject.CreatePrimitive(t); m = g.GetComponent<MeshFilter>().sharedMesh; Object.Destroy(g); return m; }
        public static Mesh Cube => Prim(ref cube, PrimitiveType.Cube); public static Mesh Ball => Prim(ref ball, PrimitiveType.Sphere);

        static ParticleSystem Sys(Puff k)
        {
            sys ??= new ParticleSystem[6]; int i = (int)k; if (sys[i]) return sys[i];
            var go = new GameObject("fight bits " + k); var p = go.AddComponent<ParticleSystem>(); p.Stop(); var main = p.main; main.playOnAwake = false; main.loop = false; main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 2000; main.gravityModifier = k == Puff.Snow ? 0.7f : k == Puff.Ember || k == Puff.Cold ? 0.6f : 1.2f;
            var em = p.emission; em.enabled = false; var sh = p.shape; sh.enabled = false; var size = p.sizeOverLifetime; size.enabled = true; size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, k == Puff.Snow ? 0.5f : 0f));
            var r = go.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Mesh; r.mesh = Cube; var m = new Material(Mat("bits" + k, k == Puff.Snow ? new Color(0.9f, 0.92f, 0.96f) : k == Puff.Spark ? new Color(0.2f, 0.1f, 0.05f) : k == Puff.Wood ? new Color(0.3f, 0.22f, 0.15f) : new Color(0.2f, 0.2f, 0.22f)));
            if (k == Puff.Spark) m.SetColor("_EmissionColor", new Color(6f, 2.6f, 0.7f)); if (k == Puff.Ember) m.SetColor("_EmissionColor", new Color(3f, 0.05f, 0.03f)); if (k == Puff.Cold) { m.SetColor("_BaseColor", new Color(0.02f, 0.05f, 0.12f)); m.SetColor("_EmissionColor", new Color(0.08f, 0.5f, 2.4f)); } r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; p.Play(); return sys[i] = p;
        }
        public static void Burst(Puff k, Vector3 at, Vector3 dir, int count, float ms, float size, float wide = 0.6f, float life = 0.9f)
        {
            var p = Sys(k); for (int i = 0; i < count; i++)
            {
                var v = (dir + Random.insideUnitSphere * wide).normalized * ms * Random.Range(0.4f, 1.1f);
                p.Emit(new ParticleSystem.EmitParams { position = at + Random.insideUnitSphere * size * 2f, velocity = v, startSize3D = k == Puff.Spark ? new Vector3(size * 0.5f, size * 0.5f, size * 2f) : Vector3.one * size * Random.Range(0.5f, 1.3f), startLifetime = life * Random.Range(0.6f, 1.2f), rotation3D = Random.insideUnitSphere * 360f }, 1);
            }
        }
        /// <summary>A ring of snow thrown outward along the ground: a blow of the hammer</summary>
        public static void Ring(Vector3 at, float m, int count, float ms) { for (int i = 0; i < count; i++) { float a = i * Mathf.PI * 2f / count; var d = new Vector3(Mathf.Sin(a), 0.35f, Mathf.Cos(a)); Burst(Puff.Snow, at + new Vector3(d.x, 0f, d.z) * m + Vector3.up * 0.1f, d, 2, ms, 0.12f, 0.25f, 0.8f); } }

        /// <summary>A piece that comes off and falls as a body of its own</summary>
        public static Rigidbody Loose(string name, Mesh mesh, Material mat, Transform from, Vector3 push, float kg, float seconds, bool convex = true)
        {
            var g = new GameObject(name) { layer = Layer }; g.transform.SetPositionAndRotation(from.position, from.rotation); g.transform.localScale = from.lossyScale; g.AddComponent<MeshFilter>().sharedMesh = mesh; g.AddComponent<MeshRenderer>().sharedMaterial = mat;
            if (convex) { var c = g.AddComponent<MeshCollider>(); c.sharedMesh = mesh; c.convex = true; } else g.AddComponent<BoxCollider>();
            var b = g.AddComponent<Rigidbody>(); b.mass = kg; b.linearVelocity = push; b.angularVelocity = Random.insideUnitSphere * 4f; Object.Destroy(g, seconds); return b;
        }
    }

    /// <summary>A wall or block that stands in the room. The rollers' spikes eat wood; on metal they snap and climb</summary>
    public sealed class FightPiece : MonoBehaviour, IBreakCell, IHit
    {
        public BarrierKind Kind = BarrierKind.Wood; public float Health = 300f; Vector3 rest; float shake; Collider col;
        public bool Blocking => Health > 0f; public Bounds Bounds => col ? col.bounds : new Bounds(transform.position, Vector3.one);
        void Awake() { col = GetComponent<Collider>(); rest = transform.position; }
        void OnEnable() => BreakCells.Register(this); void OnDisable() => BreakCells.Unregister(this);
        public void Hit(float dmg, Vector3 point, bool weak) { bool wood = Kind == BarrierKind.Wood; Sfx.Play(wood ? "wood_crack" : "bullet_hit_metal", point, 0.35f, 1.2f); FightBits.Burst(wood ? FightBits.Puff.Wood : FightBits.Puff.Spark, point, Vector3.up, 4, 2.5f, 0.04f); }
        public void Damage(float d)
        {
            if (!Blocking || Kind == BarrierKind.Metal) return; Health -= d; shake = 0.15f; if (Health > 0f) return;
            BreakCells.Changed(); var s = transform.localScale; var mat = GetComponent<Renderer>().sharedMaterial; int n = Mathf.Clamp(Mathf.RoundToInt(s.x * s.y * 2f), 4, 14);
            for (int i = 0; i < n; i++)
            {
                var g = new GameObject("at"); g.transform.position = transform.TransformPoint(new Vector3(Random.Range(-0.45f, 0.45f), Random.Range(-0.45f, 0.45f), Random.Range(-0.4f, 0.4f))); g.transform.rotation = transform.rotation * Quaternion.Euler(0f, 0f, Random.Range(-20f, 20f)); g.transform.localScale = new Vector3(Random.Range(0.5f, 1.1f), 0.16f, 0.07f);
                FightBits.Loose("splinter", FightBits.Cube, mat, g.transform, Random.insideUnitSphere * 2f + Vector3.up, 6f, 30f, false); Destroy(g);
            }
            FightBits.Burst(FightBits.Puff.Wood, transform.position, Vector3.up, 40, 4f, 0.08f, 1f); gameObject.SetActive(false);
        }
        void Update() { if (shake <= 0f) return; shake -= Time.deltaTime; transform.position = shake > 0f ? rest + Random.insideUnitSphere * 0.012f : rest; }
    }

    // THE WORLD AS THE MACHINES FEEL IT: casts against everything but machines (their layer) and players. Nothing in it knows the room: the crash world can use it as it is.
    public sealed class WorldFeel : IRollerWorld, IWalkLand
    {
        readonly System.Func<float, float, float> surface; readonly System.Func<Collider, bool> notWorld; readonly RaycastHit[] hits = new RaycastHit[48]; readonly Collider[] near = new Collider[32];
        readonly Dictionary<IBreakCell, int> ids = new Dictionary<IBreakCell, int>(); readonly List<IBreakCell> cells = new List<IBreakCell> { null }; public int Casts { get; private set; }
        /// <summary>surfaceAt: the snow's height. notWorld: a player's own colliders</summary>
        public WorldFeel(System.Func<float, float, float> surfaceAt, System.Func<Collider, bool> notTheWorld) { surface = surfaceAt; notWorld = notTheWorld; }

        bool Skip(Collider c) => notWorld != null && notWorld(c) || c.attachedRigidbody && !c.attachedRigidbody.isKinematic; // loose wood stops nobody
        static bool Land(Collider c) => c is TerrainCollider || c is MeshCollider m && !m.convex;
        /// <summary>How far somebody can be thrown that way: not past the last place with something solid under it, 30 m down at most</summary>
        public float Solid(Vector3 from, Vector3 way, float m)
        {
            float ok = 0f; for (float x = Mathf.Min(0.5f, m); ; x = Mathf.Min(x + 0.5f, m)) { Casts++; if (!Physics.Raycast(from + way * x + Vector3.up * 3f, Vector3.down, 33f, FightBits.World, QueryTriggerInteraction.Ignore)) return ok; ok = x; if (x >= m) return m; }
        }
        /// <summary>The same for a long thing that lies: a thin trunk or snag (a capsule) is not ground to it</summary>
        public float Under(Vector3 at, float over) { thin = true; float y = Ground(at, over); thin = false; return y; }
        bool thin;
        public float Ground(Vector3 at, float over)
        {
            float s = surface(at.x, at.z), from = at.y + over + 0.05f, best = s <= from ? s : float.NegativeInfinity; Casts++; int n = Physics.RaycastNonAlloc(new Vector3(at.x, from, at.z), Vector3.down, hits, 30f, FightBits.World, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (!Skip(hits[i].collider) && !(thin && hits[i].collider is CapsuleCollider) && hits[i].point.y > best) best = hits[i].point.y; return float.IsNegativeInfinity(best) ? s : best;
        }
        public bool Ahead(Vector3 feet, Vector3 dir, float reach, float over, out Barrier b)
        {
            b = default; Casts++; var o = feet + Vector3.up * (over + 0.3f); int n = Physics.SphereCastNonAlloc(o, 0.25f, dir, hits, Mathf.Max(0.05f, reach), FightBits.World, QueryTriggerInteraction.Ignore); int at = -1; float best = float.MaxValue; Vector3 p = default, outward = default;
            for (int i = 0; i < n; i++)
            {
                var h = hits[i]; if (h.distance >= best || Skip(h.collider)) continue; var q = h.point; var nrm = h.normal;
                if (h.distance <= 0f) { if (Land(h.collider)) continue; q = h.collider.ClosestPoint(o); nrm = o - q; if (nrm.sqrMagnitude < 1e-6f) nrm = -dir; nrm.Normalize(); } // it touches it already: in the way only if it goes at it
                if (nrm.y > 0.6f || Vector3.Dot(nrm, dir) > -0.1f) continue; best = h.distance; at = i; p = q; outward = nrm;
            }
            if (at < 0) return false; var c = hits[at].collider; var cell = c.GetComponentInParent<IBreakCell>(); var f = new Vector3(outward.x, 0f, outward.z); f = f.sqrMagnitude > 1e-4f ? f.normalized : -dir;
            b = new Barrier { At = new Vector3(p.x, feet.y, p.z), Out = f, Top = TopOf(p - f * 0.15f, feet.y), Piece = Id(cell), Kind = cell is FightPiece fp ? fp.Kind : cell != null ? BarrierKind.Wood : Land(c) ? BarrierKind.Natural : BarrierKind.Natural }; return true;
        }
        // FOR A ROLLER: what it can go UNDER is not in its way. Its own size (BodyR) says how low an opening may be
        public float BodyR = 0.45f;
        bool IRollerWorld.Ahead(Vector3 feet, Vector3 dir, float reach, float over, out Barrier b)
        {
            b = default; if (over < BodyR) return Ahead(feet, dir, reach, over, out b); int low = Body(feet, dir, reach, 0.1f); if (low == 0) return false; // nothing at its own height: free, whatever is above
            if (!Ahead(feet, dir, reach, over, out b)) return false; // low enough to go over
            return low == 2 || over < 0.6f || Body(feet, dir, reach, 0.6f) != 0; // over a sill and under the edge above
        }
        /// <summary>Its body pushed along, its underside `lift` over the feet. 0 free, 1 something is in the way, 2 it touches the land already: this cast cannot say</summary>
        int Body(Vector3 feet, Vector3 dir, float reach, float lift)
        {
            float r = BodyR * 0.9f; Casts++; var o = feet + Vector3.up * (lift + r); int n = Physics.SphereCastNonAlloc(o, r, dir, hits, Mathf.Max(0.05f, reach), FightBits.World, QueryTriggerInteraction.Ignore), all = 0;
            for (int i = 0; i < n; i++)
            {
                var h = hits[i]; if (Skip(h.collider)) continue; var nrm = h.normal;
                if (h.distance <= 0f) { if (Land(h.collider)) { if (!(h.collider is TerrainCollider)) all = 2; continue; } var q = h.collider.ClosestPoint(o); nrm = o - q; if (nrm.sqrMagnitude < 1e-6f) nrm = -dir; nrm.Normalize(); }
                if (nrm.y > 0.6f || Vector3.Dot(nrm, dir) > -0.1f) continue; if (all == 0) all = 1;
            }
            return all;
        }
        float IRollerWorld.Ground(Vector3 at, float over)
        {
            float top = Ground(at, over); if (top <= at.y + 0.3f) return top; float floor = Ground(at, 0.25f); if (floor > at.y + 0.3f || top - floor < BodyR * 2f) return top; // it stands low and something is over it: stay below if it fits there
            float r = BodyR * 0.9f; Casts++; int k = Physics.OverlapSphereNonAlloc(new Vector3(at.x, floor + 0.1f + r, at.z), r, near, FightBits.World, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < k; i++) if (!Skip(near[i]) && !(Land(near[i]) && Shape(near[i]))) return top; return floor;
        }
        float TopOf(Vector3 at, float feet) { float best = surface(at.x, at.z); int n = Physics.RaycastNonAlloc(new Vector3(at.x, feet + 15f, at.z), Vector3.down, hits, 16f, FightBits.World, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!Skip(hits[i].collider) && hits[i].point.y > best) best = hits[i].point.y; return best; }
        int Id(IBreakCell c) { if (c == null) return 0; if (!ids.TryGetValue(c, out int i)) { ids[c] = i = cells.Count; cells.Add(c); } return i; }
        public IBreakCell Cell(int piece) => piece > 0 && piece < cells.Count ? cells[piece] : null;
        public bool Gnaw(int piece, float harm) { var c = Cell(piece); if (c == null || !c.Blocking) return true; c.Damage(harm); return !c.Blocking; }

        /// <summary>A straight free line: for the eyes, and for "nothing built between"</summary>
        public bool Clear(Vector3 a, Vector3 b)
        {
            Casts++; var d = b - a; float m = d.magnitude; if (m < 1e-3f) return true; int n = Physics.RaycastNonAlloc(a, d / m, hits, m, FightBits.World, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (!Skip(hits[i].collider)) return false; return true;
        }
        public bool Way(Vector3 a, Vector3 b) { a.y = surface(a.x, a.z) + 1f; b.y = surface(b.x, b.z) + 1f; return Clear(a, b); }
        /// <summary>Room for a big body: nothing within r m of its upright, from low to high over the feet, but the land itself</summary>
        /// <summary>A check's question: what stands there</summary>
        public string What(Vector3 feet, float r, float low, float high) { int k = Physics.OverlapCapsuleNonAlloc(feet + Vector3.up * (low + r), feet + Vector3.up * Mathf.Max(low + r, high - r), r, near, FightBits.World, QueryTriggerInteraction.Ignore); for (int i = 0; i < k; i++) if (!Skip(near[i]) && !(Land(near[i]) && Shape(near[i]))) return near[i].name + " " + near[i].GetType().Name + " under " + near[i].transform.root.name; return ""; }
        public bool Room(Vector3 feet, float r, float low, float high)
        {
            Casts++; int k = Physics.OverlapCapsuleNonAlloc(feet + Vector3.up * (low + r), feet + Vector3.up * Mathf.Max(low + r, high - r), r, near, FightBits.World, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < k; i++) if (!Skip(near[i]) && !(Land(near[i]) && Shape(near[i]))) return false; return true;
        }
        public float Bare(Vector3 at) => surface(at.x, at.z);
        bool IWalkLand.Closed(Vector3 at) => false; float IWalkLand.Share(Vector3 at, Vector3 dir) => 1f;
        readonly Dictionary<Collider, bool> shape = new Dictionary<Collider, bool>();
        // the ground's own pieces: asked once of each, by whether its top lies where the land says the surface is
        bool Shape(Collider c)
        {
            if (shape.TryGetValue(c, out bool s)) return s; var b = c.bounds; int good = 0, all = 0; for (int i = 0; i < 5; i++) { float x = b.center.x + (i == 1 ? 0.3f : i == 2 ? -0.3f : 0f) * b.size.x, z = b.center.z + (i == 3 ? 0.3f : i == 4 ? -0.3f : 0f) * b.size.z; if (c.Raycast(new Ray(new Vector3(x, b.max.y + 1f, z), Vector3.down), out var h, b.size.y + 2f)) { all++; if (Mathf.Abs(h.point.y - surface(x, z)) < 0.5f) good++; } }
            return shape[c] = all > 0 && good * 2 > all;
        }
        /// <summary>Plain snow under the sky: nothing on it, nothing over it, not steep</summary>
        public bool Open(Vector3 at)
        {
            float y = surface(at.x, at.z); for (int i = 0; i < 4; i++) { float a = i * Mathf.PI * 0.5f; if (Mathf.Abs(surface(at.x + Mathf.Sin(a) * 0.7f, at.z + Mathf.Cos(a) * 0.7f) - y) > 0.35f) return false; }
            int n = Physics.OverlapSphereNonAlloc(new Vector3(at.x, y + 0.7f, at.z), 0.6f, near, FightBits.World, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!Skip(near[i]) && !Land(near[i])) return false;
            n = Physics.RaycastNonAlloc(new Vector3(at.x, y + 0.5f, at.z), Vector3.up, hits, 25f, FightBits.World, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!Skip(hits[i].collider)) return false; return true;
        }
    }
}
