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
    public class Gleaner : MonoBehaviour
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
        public static bool Solid(Building b) => b is EngineDock || b is Wall || b is Chest || b is Drill || b is Assembler || b is Lab || b is Smelter || b is Forge || b is Rack;
        public static int CountBreach() { int n = 0; foreach (var g in All) if (g && g.breach && !g.fleeing) n++; return n; }
        public static int GapLoad(int key) { int n = 0; foreach (var g in All) if (g && g.gapKey == key && (g.gapStage == 1 || g.gapStage == 2)) n++; return n; }

        // ---------------- the view ----------------
        Transform body, sack, head;
        Renderer[] rends; Material[] mats;
        static Material white, lantern, bruteEye, tellM, glowHead, headMat;
        float flashT, vLunge, phase; int seenLunge; bool tellOn;

        public static Gleaner Make(Vector3 at, int side, bool brute, bool breach, bool hunter = false)
        {
            if (!white) { white = Prim.Emissive(Color.white); white.SetColor("_EmissionColor", Color.white * 2f); }
            if (!lantern) { lantern = Prim.Emissive(new Color(1f, 0.6f, 0.2f)); lantern.SetColor("_EmissionColor", new Color(1f, 0.55f, 0.15f) * 4f); }
            if (!bruteEye) { bruteEye = Prim.Emissive(new Color(1f, 0.2f, 0.15f)); bruteEye.SetColor("_EmissionColor", new Color(1f, 0.15f, 0.1f) * 5f); }
            var go = new GameObject(brute ? "Knocker" : hunter ? "Glowplug" : "Siphon"); // rename batch 1 (class stays Gleaner)
            go.transform.position = new Vector3(at.x, 0, at.z);
            var g = go.AddComponent<Gleaner>();
            var r = new Raider(at, side, brute, breach, hunter); g.r = r; r.view = g; g.phase = Random.value * 10f; // week plan 10: the brain is plain data
            g.body = new GameObject("Body").transform; g.body.SetParent(go.transform, false);
            var dark = new Color(0.13f, 0.11f, 0.15f);
            if (brute)
            {
                var col = go.AddComponent<BoxCollider>(); col.size = new Vector3(1.6f, 2f, 1.4f); col.center = new Vector3(0, 1f, 0);
                Prim.Shape(PrimitiveType.Cube, "Hulk", g.body, new Vector3(1.5f, 1.4f, 1.2f), new Vector3(0, 1.15f, 0), new Color(0.24f, 0.13f, 0.13f));
                Prim.Shape(PrimitiveType.Cube, "ArmL", g.body, new Vector3(0.45f, 1.3f, 0.45f), new Vector3(-0.95f, 0.75f, 0.25f), new Color(0.2f, 0.11f, 0.11f));
                Prim.Shape(PrimitiveType.Cube, "ArmR", g.body, new Vector3(0.45f, 1.3f, 0.45f), new Vector3(0.95f, 0.75f, 0.25f), new Color(0.2f, 0.11f, 0.11f));
                Prim.Shape(PrimitiveType.Cube, "Legs", g.body, new Vector3(1.1f, 0.5f, 0.8f), new Vector3(0, 0.25f, 0), dark);
                var eye = Prim.Shape(PrimitiveType.Cube, "Eyes", g.body, new Vector3(0.9f, 0.15f, 0.1f), new Vector3(0, 1.55f, 0.62f), Color.white);
                eye.GetComponent<Renderer>().sharedMaterial = bruteEye;
            }
            else if (hunter)
            {
                // grey box: low and long (1.8 m nose to tail, 0.9 m high), a hard blunt head, red eyes, legs coiled
                var col = go.AddComponent<BoxCollider>(); col.size = new Vector3(0.8f, 0.9f, 1.8f); col.center = new Vector3(0, 0.45f, 0);
                var rust = new Color(0.36f, 0.14f, 0.1f);
                Prim.Shape(PrimitiveType.Cube, "Body", g.body, new Vector3(0.6f, 0.42f, 1.3f), new Vector3(0, 0.55f, -0.1f), rust);
                for (int i = 0; i < 4; i++)
                    Prim.Shape(PrimitiveType.Cube, "Leg", g.body, new Vector3(0.12f, 0.4f, 0.22f), new Vector3(i < 2 ? -0.34f : 0.34f, 0.2f, i % 2 == 0 ? -0.5f : 0.35f), dark);
                Prim.Shape(PrimitiveType.Cube, "Tail", g.body, new Vector3(0.06f, 0.06f, 0.5f), new Vector3(0, 0.62f, -0.95f), dark);
                g.head = Prim.Shape(PrimitiveType.Cylinder, "Head", g.body, new Vector3(0.34f, 0.25f, 0.34f), new Vector3(0, 0.62f, 0.75f), new Color(0.32f, 0.3f, 0.3f)).transform;
                g.head.localRotation = Quaternion.Euler(90, 0, 0);
                var eyes = Prim.Shape(PrimitiveType.Cube, "Eyes", g.body, new Vector3(0.36f, 0.08f, 0.08f), new Vector3(0, 0.82f, 0.62f), Color.white);
                eyes.GetComponent<Renderer>().sharedMaterial = bruteEye;
            }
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
            if (!hunter) TankBurst.AddTank(g.body, brute); // K1: the tank of stolen fuel on its back
            g.sack = Prim.Shape(PrimitiveType.Cube, "Sack", g.body, Vector3.one * 0.34f, new Vector3(0, brute ? 2.05f : 0.95f, -0.35f), Color.white).transform;
            g.sack.gameObject.SetActive(false);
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
            if (flashT <= 0) Unflash();
        }

        public void HeadGlow(bool on)
        {
            if (!head) return;
            if (!glowHead) { glowHead = Prim.Emissive(new Color(1f, 0.75f, 0.45f)); glowHead.SetColor("_EmissionColor", new Color(1f, 0.6f, 0.3f) * 6f); }
            var hr = head.GetComponent<Renderer>();
            int i = System.Array.IndexOf(rends, hr);
            if (i < 0) return;
            if (!headMat) headMat = mats[i];
            mats[i] = on ? glowHead : headMat;
            if (flashT <= 0 && !tellOn) hr.sharedMaterial = mats[i];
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
            transform.SetPositionAndRotation(Vector3.Lerp(r.prevPos, r.pos, a), r.rootRot);
            body.rotation = Quaternion.Slerp(r.prevRot, r.rot, a);
            var off = Vector3.Lerp(r.prevBodyOff, r.bodyOff, a) + new Vector3(0, 0, vLunge * 0.5f);
            if (!r.brute && (r.pos - r.prevPos).sqrMagnitude > 1e-6f) { phase += dt; off += Vector3.up * Mathf.Abs(Mathf.Sin(phase * 18f)) * 0.06f; } // the scuttle bob
            body.localPosition = off;
            body.localScale = Vector3.Lerp(r.prevBodyScale, r.bodyScale, a);
            AnimTick(dt);
        }

        // ---------------- Knocker A (Art/Creatures/KnockerA, via Resources/Creatures/KnockerA.prefab) ----------------
        // Swaps the brute's grey-box for the animated model. The collider (1.6 x 2 x 1.4) stays as it was; the model is scaled
        // to fight_knocker_model_m tall (it is authored ~5.4 m). fight_knocker_model 0 = keep the grey box.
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
            float k = Knobs.Get("fight_knocker_model_m", 2.2f) / Mathf.Max(0.1f, b.size.y);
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
