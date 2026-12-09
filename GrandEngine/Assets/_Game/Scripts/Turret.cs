using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Turret placing (Lead 2026-12-05, Systems E3 §9): the gun turret building. 2x2, needs heat to place (no power to run),
    // research "turrets" unlocks it, hand-fed with clips (hold E, from Fight.Clips); an inserter can feed it OreType.Clip.
    // Coder 1 owns the building, its record and its look; Coder 2 owns the firing: it sets FireTick (aim, yaw, targetId,
    // UseRound) and TakeHeldClips (the player's clips) from its own files, so this file never names Fight's ammo.
    public class Turret : Building
    {
        public static readonly List<Turret> All = new List<Turret>();
        public const int Size = 2;
        public static int ClipRounds => Mathf.Max(1, Knobs.GetI("clip_rounds", 10));
        public static int ClipsMax => Mathf.Max(1, Knobs.GetI("turret_clips_max", 10));
        public static int RoundsMax => ClipRounds * ClipsMax;
        public static float Hp => Knobs.Get("turret_hp", 60f);

        // ---- the record (plain data; the host owns it, a client copies it)
        public int rounds;      // rounds loaded (0..RoundsMax)
        public float yaw;       // world yaw of the gun head, degrees (0 = +Z north); Coder 2 writes it while aiming
        public int targetId;    // what it aims at (Coder 2's raider id), 0 = nothing

        // ---- Coder 2's hooks (set once from the fight code)
        // every sim tick for every live turret: aim, turn, fire (UseRound). null = turrets sit idle.
        public static System.Action<Turret, float> FireTick = Fire;
        // (player, most clips wanted) -> clips taken from that player's ammo. null = no clips in the game yet.
        public static System.Func<int, int, int> TakeHeldClips = FromCarried;
        // until C4's pack replaces the counter, the player's clips are Fight.Clips (evo-ammo)
        static int FromCarried(int player, int want) { int g = Mathf.Clamp(Fight.Clips, 0, want); Fight.Clips -= g; return g; }
        // Coder 2's gun (TurretFire.Step): fires only in heat; dt is the plain sim step (a hot burn doesn't speed the gun)
        System.Func<bool> useRound;
        static void Fire(Turret t, float dt)
        {
            if (t.useRound == null) t.useRound = t.UseRound;
            var v = Views.Get(t.id) as TurretView;
            bool heated = Turret1.On ? !Turret1.Cold(t) : t.PowerNow > 0f; // TUR-1: under ring1_turret_on the warm field, not the old power
            TurretFire.Step(t.id, t.Centre, ref t.yaw, ref t.targetId, heated, t.useRound, v ? v.Muzzle : null, Sim.Dt);
        }

        public bool Empty => rounds <= 0;
        public int ClipRoom => (RoundsMax - rounds) / ClipRounds;
        public bool Full => ClipRoom <= 0;
        // one shot's round: false when empty (no shot)
        public bool UseRound() { if (rounds <= 0) return false; bool full = Full; rounds--; if (full && !Full) Touch(); return true; } // C1-3 review: room for a clip wakes the line feeding it
        public void Load(int clips) { rounds = Mathf.Min(RoundsMax, rounds + Mathf.Max(0, clips) * ClipRounds); }

        public static Turret Make(Vector2Int origin, int dir)
        {
            var t = new Turret { kind = BKind.Turret, origin = origin, size = new Vector2Int(Size, Size), dir = 0, yaw = (dir & 3) * 90f };
            Grid.Register(t);
            Turret1.Setup(t); // TUR-1: its own building hp (ring1_turret_hp) under ring1_turret_on
            Views.Spawn<TurretView>(t, "Turret", t.Centre);
            All.Add(t);
            return t;
        }

        public override bool CanRotate => false;
        public override bool AltInfo(out string name, out int n, out int cap) { name = "rounds"; n = rounds; cap = RoundsMax; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : Empty ? 4 : 0; } } // 4 = no input (no rounds)
        public override void Tick(float dt) { if (FireTick != null) FireTick(this, dt); } // every sim step, even empty or cold; never sleeps
        protected internal override void Removed() { All.Remove(this); TurretFire.Forget(id); }
        // the clip item (inserter feed): one clip in = ClipRounds rounds
        public override bool CanTake(OreType o, Vector2Int from) => o == OreType.Clip && !Full;
        public override void Take(OreType o, Vector2Int from) { if (o == OreType.Clip) Load(1); }
    }

    public static partial class Cmds
    {
        // FeedTurret: id = the turret, b = most clips (0 = as many as fit). The clips come from the player's ammo (Coder 2's hook).
        static CmdResult FeedTurret(Cmd c)
        {
            if (!(Grid.Get(c.id) is Turret t) || t.wrecked) return No("not a turret");
            var en = Who(c.player);
            if (en == null || en.Dead) return No("no engineer");
            var d = t.Centre - en.transform.position; d.y = 0;
            if (d.magnitude > Tune.Reach) return No("Too far: walk closer");
            int room = t.ClipRoom;
            if (room <= 0) return No("The turret is full");
            int want = c.b <= 0 ? room : Mathf.Min(c.b, room);
            int got = Turret.TakeHeldClips != null ? Mathf.Clamp(Turret.TakeHeldClips(c.player, want), 0, want) : 0;
            if (got <= 0) return No("No clips to load");
            t.Load(got);
            Telemetry.Log("turret_fed", "clips", got, "rounds", t.rounds);
            return Done();
        }
    }

    // The look: the LD grey box PH_Turret_s0 (Assets/_Game/Art/Layout), or a grey cube stand-in if the file is missing.
    // The head turns about TUR_Pivot to the record's yaw; Muzzle (TUR_Muzzle) is where Coder 2's shots start.
    public class TurretView : View
    {
        Transform pivot; Quaternion pivotRest; float restYaw;
        public Transform Muzzle { get; private set; }
        public Transform AmmoIn { get; private set; }
        Turret T => (Turret)b;

        protected override void Build()
        {
            var art = Turret1.Model(); // TUR-1: Art's approved s1 model (Resources/Turret), only with the turret switch on
            var src = art ? null : LayoutModels.Source("PH_Turret_s0");
            if (art)
            {
                var go = Instantiate(art, transform);
                go.name = art.name;
                go.transform.localPosition = Vector3.zero;
                go.transform.localRotation = art.transform.localRotation;
                Turret1.Skin(go);
                pivot = Find(go.transform, "TUR_Pivot");
                Muzzle = Find(go.transform, "TUR_Muzzle");
                AmmoIn = Find(go.transform, "TUR_AmmoIn");
                FindArtNodes(go.transform);
                foreach (var col in go.GetComponentsInChildren<Collider>(true)) Destroy(col);
                if (pivot) FixMuzzle();
            }
            else if (src)
            {
                var go = Instantiate(src, transform);
                go.name = src.name;
                go.transform.localPosition = Vector3.zero;
                // v01 imports turned 180 degrees (barrel to -Z, the ammo hatch to -X); turn it back so the hatch is east (+X) and the
                // barrel points north (+Z) at rest, as the LD drew it in Blender
                go.transform.localRotation = Quaternion.Euler(0, 180f, 0) * src.transform.localRotation;
                pivot = Find(go.transform, "TUR_Pivot");
                Muzzle = Find(go.transform, "TUR_Muzzle");
                AmmoIn = Find(go.transform, "TUR_AmmoIn");
                FindArtNodes(go.transform); // TUR-1: Art's s1 model adds these; the grey box has none
                foreach (var col in go.GetComponentsInChildren<Collider>(true)) Destroy(col);
                if (pivot) FixMuzzle();
            }
            else
            {
                LayoutModels.Placeholder("PH_Turret_s0 (grey cube turret)");
                Prim.Box("Base", transform, new Vector3(2f, 0.8f, 2f), new Vector3(0, 0.4f, 0), new Color(0.45f, 0.46f, 0.48f));
                pivot = new GameObject("TUR_Pivot").transform; pivot.SetParent(transform, false); pivot.localPosition = new Vector3(0, 1f, 0);
                Prim.Box("Head", pivot, new Vector3(1.1f, 0.6f, 1.1f), new Vector3(0, 0.3f, 0), new Color(0.55f, 0.56f, 0.58f));
                Prim.Box("Barrel", pivot, new Vector3(0.18f, 0.18f, 1.2f), new Vector3(0, 0.85f, 0.75f), new Color(0.3f, 0.3f, 0.32f));
                Muzzle = new GameObject("TUR_Muzzle").transform; Muzzle.SetParent(pivot, false); Muzzle.localPosition = new Vector3(0, 0.85f, 1.35f);
                AmmoIn = new GameObject("TUR_AmmoIn").transform; AmmoIn.SetParent(transform, false); AmmoIn.localPosition = new Vector3(1f, 0.6f, 0);
            }
            var box = gameObject.AddComponent<BoxCollider>(); box.center = new Vector3(0, 0.9f, 0); box.size = new Vector3(2f, 1.8f, 2f); // one 2x2x1.8 box (LD)
            if (pivot)
            {
                pivotRest = pivot.rotation;
                // which way the barrel points at rest, read from the muzzle (so the FBX axis convention doesn't matter)
                var f = Muzzle ? Muzzle.position - pivot.position : pivot.forward; f.y = 0;
                restYaw = f.sqrMagnitude > 1e-4f ? Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg : 0f;
            }
        }

        protected override void Draw(float dt)
        {
            if (pivot && !b.wrecked) pivot.rotation = Quaternion.Euler(0, T.yaw - restYaw, 0) * pivotRest;
            if (Turret1.On) DrawTur1(); // TUR-1
        }

        // ---- TUR-1: the empty and cold signs (icons, no text), the frost tint, and Art's optional nodes ----
        Transform pinion, emptyFlag; Transform[] clipNodes, frostNodes; Quaternion pinionRest;
        SpriteRenderer emptySign, coldSign; bool tinted; static Sprite clipSprite, frostSprite;
        static readonly Color Ember = new Color(1f, 0.32f, 0.12f), Frost = new Color(0.7f, 0.86f, 1f);
        void FindArtNodes(Transform root)
        {
            pinion = Find(root, "TUR_YawPinion"); if (pinion) pinionRest = pinion.localRotation;
            emptyFlag = Find(root, "TUR_EmptyFlag");
            var cl = new System.Collections.Generic.List<Transform>();
            for (int i = 1; i <= 3; i++) { var c = Find(root, "TUR_Clip_" + i); if (c) cl.Add(c); }
            clipNodes = cl.Count > 0 ? cl.ToArray() : null;
            var fr = new System.Collections.Generic.List<Transform>();
            foreach (var n in new[] { "TUR_Frost_Base", "TUR_Frost_Yaw", "TUR_Frost_Gun" }) { var f = Find(root, n); if (f) { fr.Add(f); f.gameObject.SetActive(false); } }
            frostNodes = fr.Count > 0 ? fr.ToArray() : null; // Art s1: frost shells, shown when the turret stands in the cold
        }
        void DrawTur1()
        {
            bool cold = Turret1.Cold(T), empty = T.Empty && !b.wrecked;
            if (pinion) pinion.localRotation = pinionRest * Quaternion.Euler(0f, -T.yaw * 6f, 0f); // Art s1: 6 pinion turns per head turn, the opposite way
            if (emptyFlag) emptyFlag.gameObject.SetActive(empty);
            if (frostNodes != null) foreach (var f in frostNodes) f.gameObject.SetActive(cold && !b.wrecked);
            if (clipNodes != null) { int shown = Mathf.CeilToInt(T.rounds * clipNodes.Length / (float)Mathf.Max(1, Turret.RoundsMax) - 1e-4f); for (int i = 0; i < clipNodes.Length; i++) clipNodes[i].gameObject.SetActive(i < shown); } // Art s1: rounds left by thirds
            if (!Application.isPlaying) return;
            if (empty && !emptySign) emptySign = Sign("TUR1_EmptySign", ClipSprite(), Ember);
            if (cold && !coldSign) coldSign = Sign("TUR1_ColdSign", FrostSprite(), Frost);
            if (emptySign) emptySign.gameObject.SetActive(empty && !cold);
            if (coldSign) coldSign.gameObject.SetActive(cold && !b.wrecked);
            var cam = Camera.main;
            foreach (var s in new[] { emptySign, coldSign }) if (s && s.gameObject.activeSelf && cam) s.transform.rotation = cam.transform.rotation; // face the camera
            if (frostNodes == null && cold != tinted) { tinted = cold; Tint(cold); } // the grey box has no frost shells: tint it instead
        }
        SpriteRenderer Sign(string name, Sprite sp, Color c)
        {
            var g = new GameObject(name); g.transform.SetParent(transform, false); g.transform.localPosition = new Vector3(0f, 2.7f, 0f); g.transform.localScale = Vector3.one * 0.9f;
            var r = g.AddComponent<SpriteRenderer>(); r.sprite = sp; r.color = c; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return r;
        }
        void Tint(bool on)
        {
            var mpb = new MaterialPropertyBlock();
            foreach (var r in GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!on) { r.SetPropertyBlock(null); continue; }
                var m = r.sharedMaterial; var baseC = m && m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m && m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
                mpb.Clear(); var c = Color.Lerp(baseC, Frost, 0.55f); mpb.SetColor("_BaseColor", c); mpb.SetColor("_Color", c); r.SetPropertyBlock(mpb);
            }
        }
        static Sprite ClipSprite()
        {
            if (clipSprite) return clipSprite;
            var tex = Resources.Load<Texture2D>("UI/Items/ICON_item_clips_v01");
            clipSprite = tex ? Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width) : FrostSprite();
            return clipSprite;
        }
        // a plain six-armed star, drawn once in code (no art file for frost yet)
        static Sprite FrostSprite()
        {
            if (frostSprite) return frostSprite;
            const int N = 32; var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float dx = x - (N - 1) * 0.5f, dy = y - (N - 1) * 0.5f, r = Mathf.Sqrt(dx * dx + dy * dy); bool on = false;
                    if (r < N * 0.47f) for (int a = 0; a < 3; a++) { float ang = a * Mathf.PI / 3f; float d = Mathf.Abs(dx * Mathf.Sin(ang) - dy * Mathf.Cos(ang)); if (d < 1.6f) on = true; }
                    if (r < 3f) on = true;
                    px[y * N + x] = on ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
                }
            tex.SetPixels32(px); tex.Apply();
            frostSprite = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), N);
            return frostSprite;
        }

        // v01's TUR_Muzzle exports at the foot of the pivot (its parent offset is lost). If it is not out along the barrel,
        // put a muzzle at the far end of the part that reaches farthest from the pivot (the muzzle brake).
        void FixMuzzle()
        {
            if (Muzzle) { var m = Muzzle.position - pivot.position; m.y = 0; if (m.magnitude > 0.5f) return; }
            Renderer far = null; float best = 0f; Vector3 dir = Vector3.forward;
            foreach (var r in pivot.GetComponentsInChildren<Renderer>(true))
            {
                var d = r.bounds.center - pivot.position; d.y = 0;
                if (d.magnitude > best) { best = d.magnitude; far = r; dir = d.normalized; }
            }
            if (!far) return;
            var tip = far.bounds.center + dir * Vector3.Dot(far.bounds.extents, new Vector3(Mathf.Abs(dir.x), 0, Mathf.Abs(dir.z)));
            var mz = new GameObject("TUR_Muzzle_fixed").transform; mz.SetParent(pivot, false); mz.position = tip;
            Muzzle = mz;
        }

        static Transform Find(Transform root, string name)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t;
            return null;
        }
    }
}
