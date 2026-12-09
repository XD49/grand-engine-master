using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v8 slice 2: Gleaners, scavengers from the Dark. They come for your winnings: spills, then chests,
    // then drill buffers, then the engine's bar tray. They walk straight (no pathfinding) and bite whatever blocks them.
    // Brutes are big and slow and smash anything in their path. Breach Gleaners go for the seal and for you.
    // Killing one rolls: it drops its loot plus a bonus (odds in Fight).
    // Week plan item 10 (Coder 2, Sat 5 Dec): this GameObject is now the VIEW only. The brain and state live in a plain-data
    // Raider (Raider.cs) that Sim.Step steps; this draws it between steps, carries the collider the gun hits, plays the
    // flash, tells, sack and the Knocker A animation, and forwards the old public API (fields became properties) to it.
    public partial class Gleaner : MonoBehaviour
    {
        public static readonly List<Gleaner> All = new List<Gleaner>();
        [System.NonSerialized] public Raider r;
        public bool brute { get => r.brute; set => r.brute = value; }
        public bool breach { get => r.breach; set => r.breach = value; }
        public bool fleeing { get => r.fleeing; set => r.fleeing = value; }
        public bool biter { get => r.biter; set => r.biter = value; }
        public bool raider { get => r.raider; set => r.raider = value; }
        public bool hunter { get => r.hunter; set => r.hunter = value; }
        public bool stray { get => r.stray; set => r.stray = value; }
        public Vector3? guardAt { get => r.guardAt; set => r.guardAt = value; }
        public float chargeT { get => r.chargeT; set => r.chargeT = value; }
        public float tellT { get => r.tellT; set => r.tellT = value; }
        public int side { get => r.side; set => r.side = value; }
        public float hp { get => r.hp; set => r.hp = value; }
        public List<OreType> loot => r.loot;
        public Building chewTile { get => r.chewTile; set => r.chewTile = value; }
        public int front { get => r.front; set => r.front = value; }
        public int gapKey { get => r.gapKey; set => r.gapKey = value; }
        public int gapStage { get => r.gapStage; set => r.gapStage = value; }
        public int Cap => r.Cap;
        public float MaxHp => r.MaxHp;
        public bool Pouncing => r.Pouncing;
        public bool Stuck => r.Stuck;
        public void Hit(float dmg, Vector3 dir) => r.Hit(dmg, dir);
        // the gun: with the hit point (Knocker v2 armour zones). False = it bounced (no damage).
        public bool HitAt(float dmg, Vector3 dir, Vector3 at) { if (r.v2) return r.HitV2(dmg, dir, at); r.Hit(dmg, dir); return true; }
        public void Retreat() => r.Retreat();
        public void Kill(bool strike) => r.Kill(strike);
        public void OnSmash() => r.Smash(); // the smash clip's hit frame
        public bool grown => r.grown;
        // E3d evolution A: grown = x grown_scale size, a darker shell (grown_tint), x grown_hp_mult hp (full), x grown_hit_mult hits
        static readonly Dictionary<Material, Material> darkMats = new Dictionary<Material, Material>();
        public void Grow()
        {
            if (r.grown) return;
            r.grown = true; r.hp = r.MaxHp;
            transform.localScale = Vector3.one * Knobs.Get("grown_scale", 1.2f);
            float k = Knobs.Get("grown_tint", 0.6f);
            for (int i = 0; i < mats.Length; i++)
            {
                var m = mats[i]; if (!m || m == white || m == lantern || m == bruteEye) continue;
                if (!darkMats.TryGetValue(m, out var d) || !d) { d = new Material(m); d.color = m.color * k; darkMats[m] = d; }
                mats[i] = d; if (rends[i] && flashT <= 0 && !tellOn) rends[i].sharedMaterial = d;
            }
            Telemetry.Log("raider_grown", "kind", r.brute ? "knocker" : r.hunter ? "hunter" : "siphon");
        }

        // Locked fight-knocker-charge-tell (director 2026-12-02): before the charge the Knocker stands for fight_knocker_charge_tell_s
        // while Sound's three-knock clip plays (Sfx.KnockerTell, 3D on the Knocker), and Fight.OnKnockerTell fires (hook only).
        // The knocks are in the clip at KnockAt times; the brain only drives the body lunge from them.
        public static float TellS => Mathf.Max(0f, Knobs.Get("fight_knocker_charge_tell_s", 0.6f));
        public const int TellKnocks = 3;
        public static float KnockAt(int i, float tell) => tell * i / TellKnocks; // knock i plays this long after the tell starts (0, 1/3, 2/3)
        public const float ChargeTime = 3f, ChargeKnock = 9f;
        public static float ChargeHit => Knobs.Get("fight_knocker_charge_hit", 30f);
        public static float HunterDmgMult => Fight.Raids <= 1 ? Knobs.Get("first_raid_hunter_dmg_mult", 0.75f) : 1f;
        // co-op plan (host-authoritative): the one place an enemy picks the player it goes for. One Driver today;
        // with more players this becomes the nearest (or the biggest threat), decided on the host.
        public static Engineer Target(Vector3 from) => Engineer.I;
        public static bool Solid(Building b) => Raider.IsTurret(b) || b is EngineDock || b is Wall || b is Chest || Raider.IsDrill(b) || b is Assembler || b is Lab || b is Smelter || b is Forge || b is Rack;
        public static int CountBreach() { int n = 0; foreach (var g in All) if (g && g.breach && !g.fleeing) n++; return n; }
        public static int GapLoad(int key) { int n = 0; foreach (var g in All) if (g && g.gapKey == key && (g.gapStage == 1 || g.gapStage == 2)) n++; return n; }

        // ---------------- the view ----------------
        Transform body, sack, head;
        Renderer[] rends; Material[] mats;
        static Material white, lantern, bruteEye, tellM, glowHead, headMat;
        float flashT, vLunge, phase; int seenLunge; bool tellOn;

        public static Gleaner Make(Vector3 at, int side, bool brute, bool breach, bool hunter = false, bool caller = false, bool ranged = false, bool ring1 = false)
        {
            if (!white) { white = Prim.Emissive(Color.white); white.SetColor("_EmissionColor", Color.white * 2f); }
            if (!lantern) { lantern = Prim.Emissive(new Color(1f, 0.6f, 0.2f)); lantern.SetColor("_EmissionColor", new Color(1f, 0.55f, 0.15f) * 4f); }
            if (!bruteEye) { bruteEye = Prim.Emissive(new Color(1f, 0.2f, 0.15f)); bruteEye.SetColor("_EmissionColor", new Color(1f, 0.15f, 0.1f) * 5f); }
            var go = new GameObject(ranged ? "Ranged" : caller ? "Caller" : brute ? "Knocker" : hunter ? "Kindler" : "Siphon"); // rename batch 1 (class stays Gleaner); M1-08 Glowplug -> Kindler
            go.transform.position = new Vector3(at.x, 0, at.z);
            var g = go.AddComponent<Gleaner>();
            var r = new Raider(at, side, brute, breach, hunter); g.r = r; if (caller) { r.caller = true; r.hp = r.MaxHp; } if (ranged) { r.ranged = true; r.hp = r.MaxHp; } if (ring1) { r.ring1 = true; r.heavy = Ring1Heavy.Making; r.hp = r.MaxHp; } r.view = g; g.phase = Random.value * 10f; // week plan 10: the brain is plain data
            g.body = new GameObject("Body").transform; g.body.SetParent(go.transform, false);
            var dark = new Color(0.13f, 0.11f, 0.15f);
            if (brute)
            {
                float kk = Raider.KnockerK; // Knocker size: the collider grows with the model
                var col = go.AddComponent<BoxCollider>(); col.size = new Vector3(1.6f, 2f, 1.4f) * kk; col.center = new Vector3(0, 1f, 0) * kk;
                Prim.Shape(PrimitiveType.Cube, "Hulk", g.body, new Vector3(1.5f, 1.4f, 1.2f), new Vector3(0, 1.15f, 0), new Color(0.24f, 0.13f, 0.13f));
                Prim.Shape(PrimitiveType.Cube, "ArmL", g.body, new Vector3(0.45f, 1.3f, 0.45f), new Vector3(-0.95f, 0.75f, 0.25f), new Color(0.2f, 0.11f, 0.11f));
                Prim.Shape(PrimitiveType.Cube, "ArmR", g.body, new Vector3(0.45f, 1.3f, 0.45f), new Vector3(0.95f, 0.75f, 0.25f), new Color(0.2f, 0.11f, 0.11f));
                Prim.Shape(PrimitiveType.Cube, "Legs", g.body, new Vector3(1.1f, 0.5f, 0.8f), new Vector3(0, 0.25f, 0), dark);
                var eye = Prim.Shape(PrimitiveType.Cube, "Eyes", g.body, new Vector3(0.9f, 0.15f, 0.1f), new Vector3(0, 1.55f, 0.62f), Color.white);
                eye.GetComponent<Renderer>().sharedMaterial = bruteEye;
            }
            else if (hunter) g.BuildKindler(dark);
            else if (caller) g.BuildCaller(dark);
            else if (ranged) g.BuildRanged(dark);
            else if (ring1) g.BuildWalker(dark); // R6a: the grey-box four-legged walker (Ring1Enemy.cs)
            else
            {
                var col = go.AddComponent<CapsuleCollider>(); col.radius = 0.45f; col.height = 1.3f; col.center = new Vector3(0, 0.65f, 0);
                Prim.Shape(PrimitiveType.Capsule, "Body", g.body, new Vector3(0.7f, 0.42f, 0.95f), new Vector3(0, 0.55f, 0), dark).transform.localRotation = Quaternion.Euler(90, 0, 0);
                for (int i = 0; i < 4; i++)
                    Prim.Shape(PrimitiveType.Cube, "Leg", g.body, new Vector3(0.08f, 0.45f, 0.08f), new Vector3(i < 2 ? -0.32f : 0.32f, 0.22f, i % 2 == 0 ? -0.25f : 0.25f), dark);
                Prim.Shape(PrimitiveType.Cube, "Stalk", g.body, new Vector3(0.05f, 0.45f, 0.05f), new Vector3(0, 1f, 0.3f), dark);
                var l = Prim.Shape(PrimitiveType.Sphere, "Lantern", g.body, Vector3.one * 0.26f, new Vector3(0, 1.28f, 0.34f), Color.white);
                l.GetComponent<Renderer>().sharedMaterial = lantern;
            }
            if (brute) g.AttachKnockerA();
            if (!hunter && !caller && !ranged && !ring1) TankBurst.AddTank(g.body, brute); // K1: the tank of stolen fuel on its back
            g.sack = Prim.Shape(PrimitiveType.Cube, "Sack", g.body, Vector3.one * 0.34f, new Vector3(0, brute ? 2.05f : 0.95f, -0.35f), Color.white).transform;
            g.sack.gameObject.SetActive(false);
            if (brute && Raider.KnockerK != 1f) foreach (Transform c in g.body) if (c.name == "Tank" || c.name == "Sack") { c.localPosition *= Raider.KnockerK; c.localScale *= Raider.KnockerK; } // on its back, at its size
            g.rends = g.body.GetComponentsInChildren<Renderer>(true);
            g.mats = new Material[g.rends.Length];
            for (int i = 0; i < g.rends.Length; i++) g.mats[i] = g.rends[i].sharedMaterial;
            r.animated = g.anim != null;
            Raider.All.Add(r);
            All.Add(g);
            return g;
        }

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

        // Readable tells: during a Siphon or Knocker wind-up and the Knocker's charge knocks the whole body glows hot
        // (fight_tell_glow = its brightness, 0 = off). Pure visual, local to each player.
        public void SetTell(bool on)
        {
            float k = Knobs.Get("fight_tell_glow", 3f);
            if (on && k <= 0f) return;
            if (on && !tellM) { tellM = Prim.Emissive(new Color(1f, 0.35f, 0.15f)); tellM.SetColor("_EmissionColor", new Color(1f, 0.3f, 0.1f) * k); }
            tellOn = on;
            EyeFlare(on); // FUN-1e
            if (flashT <= 0) Unflash();
        }

        public void HeadGlow(bool on)
        {
            if (!head) return;
            if (!glowHead) { glowHead = Prim.Emissive(new Color(1f, 0.75f, 0.45f)); glowHead.SetColor("_EmissionColor", new Color(1f, 0.6f, 0.3f) * 6f); }
            Glow(head.GetComponent<Renderer>(), on, ref headMat);
            if (fins != null) for (int k = 0; k < fins.Length; k++) Glow(fins[k].GetComponentInChildren<Renderer>(), on, ref finMat); // M1-08: the Kindler's fins glow on lock-on
        }
        void Glow(Renderer hr, bool on, ref Material off)
        {
            int i = System.Array.IndexOf(rends, hr);
            if (i < 0) return;
            if (!off && mats[i] != glowHead) off = mats[i];
            mats[i] = on ? glowHead : off;
            if (flashT <= 0 && !tellOn) hr.sharedMaterial = mats[i];
        }

        // ---------------- M1-08 the Kindler's grey box (lead-enemy-attacks-v01) ----------------
        // 3 m nose to tail, ~1 m at the shoulder, two back fins whose tops stand at 1.5 m. The fins glow on lock-on (HeadGlow)
        // and open wide while it clings and drains (FinView).
        Transform[] fins; Material finMat; float finK;
        void BuildKindler(Color dark)
        {
            var col = gameObject.AddComponent<BoxCollider>(); col.size = new Vector3(1f, 1.2f, 3f); col.center = new Vector3(0, 0.6f, 0);
            var rust = new Color(0.36f, 0.14f, 0.1f);
            Prim.Shape(PrimitiveType.Cube, "Body", body, new Vector3(0.9f, 0.6f, 2.2f), new Vector3(0, 0.7f, -0.1f), rust);
            for (int i = 0; i < 4; i++)
                Prim.Shape(PrimitiveType.Cube, "Leg", body, new Vector3(0.16f, 0.5f, 0.3f), new Vector3(i < 2 ? -0.5f : 0.5f, 0.25f, i % 2 == 0 ? -0.8f : 0.7f), dark);
            Prim.Shape(PrimitiveType.Cube, "Tail", body, new Vector3(0.1f, 0.1f, 0.4f), new Vector3(0, 0.8f, -1.3f), dark);
            head = Prim.Shape(PrimitiveType.Cylinder, "Head", body, new Vector3(0.5f, 0.25f, 0.5f), new Vector3(0, 0.75f, 1.25f), new Color(0.32f, 0.3f, 0.3f)).transform;
            head.localRotation = Quaternion.Euler(90, 0, 0);
            Prim.Shape(PrimitiveType.Cube, "Eyes", body, new Vector3(0.5f, 0.08f, 0.08f), new Vector3(0, 0.95f, 1.08f), Color.white).GetComponent<Renderer>().sharedMaterial = bruteEye;
            fins = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                var pv = new GameObject("Fin").transform; pv.SetParent(body, false); pv.localPosition = new Vector3(i == 0 ? -0.15f : 0.15f, 1f, -0.1f);
                Prim.Shape(PrimitiveType.Cube, "FinPlate", pv, new Vector3(0.05f, 0.52f, 1.1f), new Vector3(0, 0.26f, 0), dark);
                fins[i] = pv;
            }
            FinView(0f, true);
        }

        void FinView(float dt, bool snap = false)
        {
            if (fins == null) return;
            finK = snap ? (r.Clinging ? 1f : 0f) : Mathf.MoveTowards(finK, r.Clinging ? 1f : 0f, dt * 4f);
            float z = Mathf.Lerp(8f, 60f, finK); // closed: near upright (tops at 1.5 m); draining: spread wide
            fins[0].localRotation = Quaternion.Euler(0, 0, z);
            fins[1].localRotation = Quaternion.Euler(0, 0, -z);
        }

        public void ShowSack()
        {
            var loot = r.loot;
            sack.gameObject.SetActive(loot.Count > 0);
            if (loot.Count > 0) { sack.GetComponent<Renderer>().sharedMaterial = Prim.Mat(Ore.Color(loot[0])); sack.localScale = Vector3.one * (0.25f + 0.04f * loot.Count); }
        }

        public void Flash()
        {
            flashT = Knobs.Get("fight_hit_flash_s", 0.08f);
            for (int i = 0; i < rends.Length; i++) if (rends[i]) rends[i].sharedMaterial = white;
        }
        void Unflash() { for (int i = 0; i < rends.Length; i++) if (rends[i]) rends[i].sharedMaterial = tellOn ? tellM : mats[i]; }

        void OnDestroy() { All.Remove(this); Fight.ReleasePounce(this); if (r != null) { r.dead = true; Raider.All.Remove(r); } }

        // Draw the raider between its last two sim steps (Sim.Alpha). LateUpdate: after Factory.Update has stepped the sim.
        void LateUpdate()
        {
            if (r == null) return;
            float dt = Time.deltaTime;
            if (flashT > 0 && (flashT -= dt) <= 0) Unflash();
            if (r.lungeN != seenLunge) { seenLunge = r.lungeN; vLunge = r.lunge; }
            vLunge = Mathf.MoveTowards(vLunge, 0, dt * 4f);
            float a = Mathf.Clamp01(Sim.Alpha);
            transform.SetPositionAndRotation(Ground.Lift(Vector3.Lerp(r.prevPos, r.pos, a)), r.rootRot); // TERR-1: on the ground (unchanged on the flat game)
            body.rotation = Quaternion.Slerp(r.prevRot, r.rot, a);
            var off = Vector3.Lerp(r.prevBodyOff, r.bodyOff, a) + new Vector3(0, 0, vLunge * 0.5f);
            if (!r.brute && (r.pos - r.prevPos).sqrMagnitude > 1e-6f) { phase += dt; off += Vector3.up * Mathf.Abs(Mathf.Sin(phase * 18f)) * 0.06f; } // the scuttle bob
            body.localPosition = off;
            body.localScale = Vector3.Lerp(r.prevBodyScale, r.bodyScale, a);
            AnimTick(dt);
            if (r.caller) CallerView(dt);
            if (r.ranged) RangedView(dt);
            if (fins != null) FinView(dt);
            if (r.ring1) WalkerView(dt);
            if (r.hunter) ClingCollision();
        }

        // M1-08: while it rides the Master their CharacterController ignores its body (else the overlap pushes them along and off the map)
        Collider ownCol; CharacterController ignoring;
        void ClingCollision()
        {
            var want = r.Clinging && r.clingOn ? r.clingOn.GetComponent<CharacterController>() : null;
            if (want == ignoring) return;
            if (!ownCol) ownCol = GetComponent<Collider>();
            if (ignoring && ownCol) Physics.IgnoreCollision(ownCol, ignoring, false);
            if (want && ownCol) Physics.IgnoreCollision(ownCol, want, true);
            ignoring = want;
        }

        // ---------------- E3f the ranged raider's grey box (LD s0: a wide low shell on 4 legs with a mortar tube standing out) ----------------
        // Walking: the tube lies back 40 deg. Planting: legs spread, body lower, the tube rises toward the target and the muzzle glows.
        // Each shot: a muzzle flash and a smoke puff (so you can find where it fires from at 35 m).
        Transform tube, muzzleT; Transform[] rLegs; Material muzzleGlow; int seenShot;
        void BuildRanged(Color dark)
        {
            var col = gameObject.AddComponent<BoxCollider>(); col.size = new Vector3(2f, 1.3f, 2.2f); col.center = new Vector3(0, 0.75f, 0);
            var shell = new Color(0.27f, 0.25f, 0.2f);
            Prim.Shape(PrimitiveType.Sphere, "Shell", body, new Vector3(2f, 0.9f, 2.2f), new Vector3(0, 0.95f, 0), shell);
            Prim.Shape(PrimitiveType.Cube, "Belly", body, new Vector3(1.4f, 0.3f, 1.6f), new Vector3(0, 0.6f, 0), dark);
            rLegs = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                var hip = new GameObject("Hip").transform; hip.SetParent(body, false); hip.localPosition = new Vector3(i < 2 ? -0.75f : 0.75f, 0.7f, i % 2 == 0 ? -0.7f : 0.7f);
                Prim.Shape(PrimitiveType.Cube, "Leg", hip, new Vector3(0.18f, 0.75f, 0.18f), new Vector3(0, -0.35f, 0), dark);
                rLegs[i] = hip;
            }
            tube = new GameObject("Tube").transform; tube.SetParent(body, false); tube.localPosition = new Vector3(0, 1.3f, -0.1f);
            Prim.Shape(PrimitiveType.Cylinder, "Barrel", tube, new Vector3(0.38f, 0.6f, 0.38f), new Vector3(0, 0.6f, 0), dark);
            muzzleGlow = Prim.Emissive(new Color(1f, 0.3f, 0.1f)); muzzleGlow = new Material(muzzleGlow); muzzleGlow.SetColor("_EmissionColor", new Color(1f, 0.25f, 0.08f) * 0.3f);
            var mz = Prim.Shape(PrimitiveType.Cylinder, "Muzzle", tube, new Vector3(0.42f, 0.05f, 0.42f), new Vector3(0, 1.2f, 0), Color.white);
            mz.GetComponent<Renderer>().sharedMaterial = muzzleGlow; muzzleT = mz.transform;
            Prim.Shape(PrimitiveType.Sphere, "Eyes", body, new Vector3(0.5f, 0.15f, 0.15f), new Vector3(0, 0.95f, 1.08f), Color.white).GetComponent<Renderer>().sharedMaterial = bruteEye;
        }

        void RangedView(float dt)
        {
            bool plant = r.Planting;
            float pose = plant ? 1f : 0f, ease = 1f - Mathf.Exp(-6f * dt);
            tube.localRotation = Quaternion.Slerp(tube.localRotation, Quaternion.Euler(plant ? 25f : -40f, 0, 0), ease); // up and leaning toward the target
            for (int i = 0; i < 4; i++)
            {
                float sx = i < 2 ? -1f : 1f, sz = i % 2 == 0 ? -1f : 1f;
                rLegs[i].localRotation = Quaternion.Slerp(rLegs[i].localRotation, Quaternion.Euler(-sz * 22f * pose, 0, sx * 22f * pose), ease);
            }
            body.localPosition += Vector3.down * 0.18f * pose;
            muzzleGlow.SetColor("_EmissionColor", new Color(1f, 0.25f, 0.08f) * (plant ? 2f + 3f * Mathf.PingPong(Time.time * 6f, 1f) : 0.3f));
            if (r.shotN != seenShot)
            {
                seenShot = r.shotN;
                var at = muzzleT.position;
                var fl = Prim.Shape(PrimitiveType.Sphere, "MuzzleFlash", null, Vector3.one * 0.9f, at, Color.white, true);
                if (!white) { white = Prim.Emissive(Color.white); white.SetColor("_EmissionColor", Color.white * 2f); }
                fl.GetComponent<Renderer>().sharedMaterial = lantern; var c = fl.GetComponent<Collider>(); if (c) Destroy(c); Destroy(fl, 0.08f);
                for (int k = 0; k < 4; k++)
                {
                    var puff = Prim.Shape(PrimitiveType.Sphere, "Smoke", null, Vector3.one * Random.Range(0.6f, 1f), at + Random.insideUnitSphere * 0.4f + Vector3.up * 0.3f * k, new Color(0.45f, 0.43f, 0.4f), true);
                    var pc = puff.GetComponent<Collider>(); if (pc) Destroy(pc);
                    puff.AddComponent<SmokePuff>();
                }
                Sfx.Shot();
            }
        }

        // ---------------- E3e the Caller's grey box (LD s0: a thin upright body on 3 legs, a flared horn (bell) on its back) ----------------
        // Walking: the horn lies back 35 deg. Calling: legs splay, the horn stands straight up, the bell rim and the chest core glow
        // brighter as the call goes on, an amber ring (r 1.6) lights on the ground, and a rising howl plays (3D, heard to 60 m).
        Transform horn, ring; Transform[] cLegs; Material callGlow; AudioSource howl; bool wasCalling;
        static AudioClip howlClip;
        void BuildCaller(Color dark)
        {
            var go = gameObject;
            var col = go.AddComponent<CapsuleCollider>(); col.radius = 0.4f; col.height = 2f; col.center = new Vector3(0, 1f, 0);
            var shell = new Color(0.3f, 0.29f, 0.27f);
            callGlow = Prim.Emissive(new Color(1f, 0.62f, 0.2f)); callGlow.SetColor("_EmissionColor", new Color(1f, 0.55f, 0.15f) * 1.5f);
            Prim.Shape(PrimitiveType.Cylinder, "Body", body, new Vector3(0.42f, 0.55f, 0.42f), new Vector3(0, 1.15f, 0), shell);
            Prim.Shape(PrimitiveType.Sphere, "Head", body, Vector3.one * 0.36f, new Vector3(0, 1.8f, 0.08f), shell);
            var core = Prim.Shape(PrimitiveType.Sphere, "Core", body, Vector3.one * 0.22f, new Vector3(0, 1.3f, 0.2f), Color.white);
            core.GetComponent<Renderer>().sharedMaterial = callGlow;
            cLegs = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                var hip = new GameObject("Hip").transform; hip.SetParent(body, false); hip.localPosition = new Vector3(0, 0.65f, 0); hip.localRotation = Quaternion.Euler(0, i * 120f + 60f, 0);
                Prim.Shape(PrimitiveType.Cube, "Leg", hip, new Vector3(0.09f, 0.7f, 0.09f), new Vector3(0, -0.33f, 0.12f), dark);
                cLegs[i] = hip;
            }
            horn = new GameObject("Horn").transform; horn.SetParent(body, false); horn.localPosition = new Vector3(0, 1.4f, -0.22f);
            Prim.Shape(PrimitiveType.Cylinder, "Pipe", horn, new Vector3(0.14f, 0.35f, 0.14f), new Vector3(0, 0.35f, 0), dark);
            Prim.Shape(PrimitiveType.Cylinder, "Bell", horn, new Vector3(0.6f, 0.12f, 0.6f), new Vector3(0, 0.78f, 0), shell);
            var rim = Prim.Shape(PrimitiveType.Cylinder, "Rim", horn, new Vector3(0.66f, 0.03f, 0.66f), new Vector3(0, 0.9f, 0), Color.white);
            rim.GetComponent<Renderer>().sharedMaterial = callGlow;
            ring = new GameObject("CallRing").transform; ring.SetParent(transform, false);
            for (int i = 0; i < 20; i++)
            {
                float a = i * Mathf.PI * 2f / 20f;
                var seg = Prim.Shape(PrimitiveType.Cube, "Seg", ring, new Vector3(0.5f, 0.04f, 0.12f), new Vector3(Mathf.Cos(a), 0.03f, Mathf.Sin(a)) * 1.6f, Color.white);
                seg.transform.localRotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg + 90f, 0); seg.GetComponent<Renderer>().sharedMaterial = callGlow;
                var c = seg.GetComponent<Collider>(); if (c) Destroy(c);
            }
            ring.gameObject.SetActive(false);
            callGlow = new Material(callGlow); // its own copy: each Caller glows on its own clock
            core.GetComponent<Renderer>().sharedMaterial = callGlow; rim.GetComponent<Renderer>().sharedMaterial = callGlow;
            foreach (Transform seg in ring) seg.GetComponent<Renderer>().sharedMaterial = callGlow;
        }

        void CallerView(float dt)
        {
            bool on = r.Calling;
            float k = on ? 1f - r.CallLeft / Raider.CallS : 0f; // 0..1 through the call
            float pose = on ? 1f : 0f;
            horn.localRotation = Quaternion.Slerp(horn.localRotation, Quaternion.Euler(Mathf.Lerp(-35f, 0f, pose), 0, 0), 1f - Mathf.Exp(-8f * dt));
            for (int i = 0; i < 3; i++) cLegs[i].localRotation = Quaternion.Slerp(cLegs[i].localRotation, Quaternion.Euler(Mathf.Lerp(0f, 28f, pose), i * 120f + 60f, 0), 1f - Mathf.Exp(-8f * dt));
            float glow = on ? Knobs.Get("caller_glow", 3f) * (1f + 3f * k) * (0.8f + 0.2f * Mathf.Sin(Time.time * (8f + 16f * k))) : 1.5f;
            callGlow.SetColor("_EmissionColor", new Color(1f, 0.55f, 0.15f) * glow);
            ring.gameObject.SetActive(on);
            if (on) ring.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(Time.time * 10f));
            if (on != wasCalling)
            {
                wasCalling = on;
                if (on) PlayHowl(); else if (howl) howl.Stop();
            }
        }

        void PlayHowl()
        {
            if (Sfx.Volume <= 0f) return;
            if (!howlClip)
            {
                // a rising siren howl, 6 s: 170 -> 520 Hz with a quickening wobble, louder toward the end (grey-box sound; Sound makes the real one)
                int rate = 22050, n = rate * 6; var d = new float[n]; double ph = 0;
                for (int i = 0; i < n; i++)
                {
                    float t = (float)i / rate, u = t / 6f;
                    float f = Mathf.Lerp(170f, 520f, u * u) * (1f + 0.03f * Mathf.Sin(t * Mathf.PI * 2f * Mathf.Lerp(4f, 11f, u)));
                    ph += 2 * System.Math.PI * f / rate;
                    float v = (float)(System.Math.Sin(ph) * 0.6 + System.Math.Sin(ph * 2) * 0.25 + System.Math.Sin(ph * 3) * 0.1);
                    d[i] = v * Mathf.Lerp(0.35f, 0.9f, u) * Mathf.Clamp01(t / 0.15f) * Mathf.Clamp01((6f - t) / 0.1f);
                }
                howlClip = AudioClip.Create("caller_howl", n, 1, rate, false); howlClip.SetData(d, 0);
            }
            if (!howl)
            {
                howl = gameObject.AddComponent<AudioSource>(); howl.playOnAwake = false; howl.spatialBlend = 1f; howl.dopplerLevel = 0f; howl.priority = 0;
                howl.rolloffMode = AudioRolloffMode.Linear; howl.minDistance = 15f; howl.maxDistance = 60f;
            }
            howl.clip = howlClip; howl.volume = Mathf.Clamp01(Sfx.Volume * Knobs.Get("caller_howl_vol", 1.2f)); howl.pitch = 6f / Raider.CallS; howl.Play();
        }

        // ---------------- Knocker A (Art/Creatures/KnockerA, via Resources/Creatures/KnockerA.prefab) ----------------
        // Swaps the brute's grey-box for the animated model, scaled to fight_knocker_model_m tall (authored ~5.4 m; 5.4 since
        // director 12-05). The collider, reach and lunge scale with it (Raider.KnockerK). fight_knocker_model 0 = keep the grey box.
        Animator anim; float smashEvtS = 1f; string animState = ""; Vector3 animLastP;
        static GameObject knockerA; static bool knockerATried;
        void AttachKnockerA()
        {
            if (Knobs.Get("fight_knocker_model", 1f) < 1f) return;
            if (!knockerATried) { knockerATried = true; knockerA = Resources.Load<GameObject>("Creatures/KnockerA"); }
            if (!knockerA) return;
            for (int i = body.childCount - 1; i >= 0; i--) DestroyImmediate(body.GetChild(i).gameObject); // the grey box goes
            var m = Instantiate(knockerA, body, false); m.name = "KnockerA";
            m.transform.localPosition = Vector3.zero; m.transform.localRotation = Quaternion.identity; m.transform.localScale = Vector3.one;
            var rs = m.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) { Destroy(m); return; }
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            float k = Knobs.Get("fight_knocker_model_m", 5.4f) / Mathf.Max(0.1f, b.size.y);
            m.transform.localScale = Vector3.one * k;
            m.transform.localPosition = new Vector3(0f, -(b.min.y - transform.position.y) * k, 0f); // feet on the ground
            anim = m.GetComponent<Animator>();
            if (!anim) return;
            m.AddComponent<KnockerAEvents>().g = this;
            foreach (var c in anim.runtimeAnimatorController.animationClips)
                if (c.name == "smash") foreach (var e in c.events) if (e.functionName == "Smash") smashEvtS = e.time;
            animLastP = transform.position; PlayAnim("idle", 1f);
        }
        public void PlayAnim(string st, float speed)
        {
            if (!anim) return;
            animState = st; anim.speed = speed;
            if (st == "smash" || st == "hit_react") anim.Play(st, 0, 0f); else anim.CrossFadeInFixedTime(st, 0.15f);
        }
        public float SmashEvtS => smashEvtS;
        void AnimTick(float dt)
        {
            if (!anim || dt <= 0f) return;
            float v = Flat(transform.position - animLastP).magnitude / dt; animLastP = transform.position;
            if (r.Winding || r.tellT > 0f) return; // the smash or the hit react is playing
            if ((animState == "smash" || animState == "hit_react") && anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f) return;
            bool walk = v > 0.3f;
            if (walk && animState != "walk") PlayAnim("walk", 1f);
            else if (!walk && animState != "idle") PlayAnim("idle", 1f);
            if (walk) anim.speed = Mathf.Clamp(v / Knobs.Get("fight_knocker_walk_clip_ms", 1.8f), 0.5f, 3f); // feet keep up with the ground
        }
    }

    // receives the Knocker A smash clip's import event (frame 30) and hands it to its Gleaner
    public class KnockerAEvents : MonoBehaviour
    {
        public Gleaner g;
        public void Smash() { if (g) g.OnSmash(); }
    }
}
