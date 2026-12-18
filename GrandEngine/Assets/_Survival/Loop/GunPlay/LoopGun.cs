using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.GunPlay
{
    public enum GunMod { None, Spread, Pierce, Bounce, Burst }

    // GUN-PLAY-1 (Lead 12-19): one rifle frame in the playground Survival_GunPlay.
    //   left click: one shot per pull (a hit-scan pellet from the muzzle to where the camera's centre looks)
    //   right mouse: aim (the view narrows; the existing over-the-shoulder camera)
    //   R: reload (reloadS); Alt+M: ammo ON (magazines from the pile, walked over) / OFF (endless, reload only)
    //   K: the mod panel (the cursor is free): click a mod to slot it, click a slot to take it out; six slots
    // The four mods stack with each other and with themselves, applied to every pellet:
    //   spread n: 1 + 2n pellets fanned spreadDeg apart          pierce n: a pellet goes on through n more targets
    //   bounce n: after each target hit, jumps to the nearest unhit target in bounceM, n times
    //   burst n: every target hit (pierced and bounced ones too) blasts burstR + (n-1) burstRPer round it, burstDmg x n
    // Seen: muzzle flash + light, tracers (bounces too), a spark at every hit, the blast ball; the dummies flash, lean, fall.
    // Heard: Sfx ids rifle_shot / rifle_reload / rifle_empty / bullet_hit / blast_small (Sound's real CC0 clips into Loop/Resources/Sfx);
    //   until a clip exists the game's existing real recordings stand in (see StandIn), and HeardStandIn says so.
    [DefaultExecutionOrder(1000)]
    public sealed class LoopGun : MonoBehaviour
    {
        [Header("the frame")] public int magSize = 10; public float reloadS = 1.8f, minShotS = 0.12f, rangeM = 90f, damage = 10f, weakX = 2.5f;
        [Header("mods")] public float spreadDeg = 3f, bounceM = 10f, burstR = 1.5f, burstRPer = 0.5f, burstDmg = 8f; public int stockEach = 6;
        [Header("ammo")] public bool ammoOn = true; public int magsStart = 2, magsMax = 6, pileKept = 4; public float pileEveryS = 6f, pileTakeM = 1.4f;
        [Header("aim")] public float aimFovX = 0.7f, aimS = 0.1f;
        [Header("the range")] public bool makeRange = true;

        public readonly GunMod[] Slots = new GunMod[6];
        public readonly Dictionary<GunMod, int> Stock = new Dictionary<GunMod, int>();
        public int InMag { get; private set; }
        public int Mags { get; private set; }
        public int PileMags { get; private set; }
        public bool Reloading => reloadT >= 0f;
        public bool PanelOpen { get; private set; }
        public bool Aiming { get; private set; }
        public Vector3 PilePos { get; private set; }
        public int Shots, Pellets, Hits, Bounces, Blasts, Empties, Reloads, PileTakes;
        public string LastLine { get; private set; } = "";
        public readonly Dictionary<string, int> Heard = new Dictionary<string, int>();
        public readonly HashSet<string> HeardStandIn = new HashSet<string>();
        public static bool GateTrigger, GateAim, GateReload; // the gate's pull / aim / reload (the real input path is the mouse and R)
        public bool Ready { get; private set; }
        public readonly List<Vector3> ClumpAt = new List<Vector3>();

        OneRig one; Transform player; Camera cam; Transform gun, muzzle, magMesh; GameObject flash; Light flashLight; float flashT = -9f, reloadT = -1f, lastShotT = -9f, pileT;
        Material matGun, matDummy, matEye, matTracer, matBlast, matMag; ParticleSystem sparks; float fov0 = -1f, aimK; Transform pileRoot; readonly List<GameObject> pileShown = new List<GameObject>();
        sealed class Tracer { public LineRenderer L; public float T; public float W; }
        readonly List<Tracer> tracers = new List<Tracer>();
        sealed class Blast { public Transform T; public float At, R; }
        readonly List<Blast> blasts = new List<Blast>(); readonly List<Light> blastLights = new List<Light>(); int blastLightNext;
        static readonly RaycastHit[] buf = new RaycastHit[64]; static readonly Collider[] overlap = new Collider[128];
        readonly HashSet<IHit> pelletHit = new HashSet<IHit>(); readonly HashSet<IHit> blastHit = new HashSet<IHit>();
        float hitSndT, blastSndT; int blastSndN;

        public int Count(GunMod m) { int n = 0; foreach (var s in Slots) if (s == m) n++; return n; }
        public string ModLine() { var l = new List<string>(); foreach (var s in Slots) l.Add(s == GunMod.None ? "-" : s.ToString().ToLowerInvariant()); return string.Join(" ", l); }
        public bool SlotMod(GunMod m)
        {
            if (m == GunMod.None || !Stock.TryGetValue(m, out int n) || n <= 0) return false;
            for (int i = 0; i < Slots.Length; i++) if (Slots[i] == GunMod.None) { Slots[i] = m; Stock[m] = n - 1; Snd("stone_clack", "stone_clack", player ? player.position : Vector3.zero, 0.35f, 1.4f); return true; }
            return false;
        }
        public void UnslotAt(int i) { if (i < 0 || i >= Slots.Length || Slots[i] == GunMod.None) return; Stock[Slots[i]]++; Slots[i] = GunMod.None; Snd("stone_clack", "stone_clack", player ? player.position : Vector3.zero, 0.3f, 1.2f); }
        public void ClearMods() { for (int i = 0; i < Slots.Length; i++) UnslotAt(i); }
        public void GateEmpty() { InMag = 0; reloadT = -1f; } // the gate: skip shooting a magazine out
        public void GateFill() { InMag = magSize; reloadT = -1f; }
        public void SetAmmo(bool on) { ammoOn = on; Say(on ? $"ammo ON: magazines from the pile ({Mags} carried)" : "ammo OFF: endless magazines, reload only"); }

        void Awake() { foreach (GunMod m in System.Enum.GetValues(typeof(GunMod))) if (m != GunMod.None) Stock[m] = stockEach; }
        void OnEnable() { LoopRig.HandsTaken = () => Ready; }
        void OnDisable() { if (LoopRig.HandsTaken != null) LoopRig.HandsTaken = null; if (cam && fov0 > 0f) cam.fieldOfView = fov0; }

        bool Find()
        {
            if (one == null) one = FindAnyObjectByType<OneRig>();
            if (one == null || one.Valley == null || !one.Valley.Player || one.Valley.Camera == null) return false;
            player = one.Valley.Player.transform; cam = one.Valley.Camera.Cam; return cam;
        }

        void Begin()
        {
            Ready = true;
            matGun = Mat("Universal Render Pipeline/Lit", new Color(0.16f, 0.16f, 0.17f)); matMag = Mat("Universal Render Pipeline/Lit", new Color(0.3f, 0.27f, 0.2f));
            matDummy = Mat("Universal Render Pipeline/Lit", new Color(0.46f, 0.45f, 0.43f)); matEye = Mat("Universal Render Pipeline/Unlit", new Color(1f, 0.55f, 0.1f));
            matTracer = Mat("Universal Render Pipeline/Unlit", new Color(1f, 0.85f, 0.45f)); matBlast = Mat("Universal Render Pipeline/Unlit", new Color(1f, 0.5f, 0.15f));
            MakeGun(); MakeFx();
            InMag = magSize; Mags = magsStart;
            if (makeRange) MakeRange();
            Debug.Log($"GUNPLAY start: rifle {magSize} rounds, reload {reloadS:0.0} s; ammo {(ammoOn ? "ON" : "OFF")}; {GunDummy.All.Count} dummies; the pile at {PilePos}");
        }
        static Material Mat(string shader, Color c) { var m = new Material(Shader.Find(shader)); m.SetColor("_BaseColor", c); m.color = c; return m; }

        // ---------------- the rifle (grey box) ----------------
        void MakeGun()
        {
            gun = new GameObject("rifle").transform;
            Box(gun, "receiver", new Vector3(0f, 0f, 0.05f), new Vector3(0.07f, 0.09f, 0.42f), matGun);
            Box(gun, "stock", new Vector3(0f, -0.03f, -0.3f), new Vector3(0.05f, 0.11f, 0.3f), matGun);
            Box(gun, "grip", new Vector3(0f, -0.09f, -0.06f), new Vector3(0.04f, 0.1f, 0.05f), matGun);
            Box(gun, "scope", new Vector3(0f, 0.075f, 0.05f), new Vector3(0.04f, 0.04f, 0.2f), matGun);
            magMesh = Box(gun, "magazine", new Vector3(0f, -0.11f, 0.08f), new Vector3(0.045f, 0.13f, 0.07f), matMag);
            var b = Box(gun, "barrel", new Vector3(0f, 0.01f, 0.5f), new Vector3(0.025f, 0.025f, 0.5f), matGun);
            muzzle = new GameObject("muzzle").transform; muzzle.SetParent(gun, false); muzzle.localPosition = new Vector3(0f, 0.01f, 0.76f);
            // the flash: two crossed quads and a light
            flash = new GameObject("flash"); flash.transform.SetParent(muzzle, false);
            var fm = Mat("Universal Render Pipeline/Unlit", new Color(1f, 0.9f, 0.6f));
            for (int k = 0; k < 3; k++) { var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.Destroy(q.GetComponent<Collider>()); q.transform.SetParent(flash.transform, false); q.transform.localRotation = k == 2 ? Quaternion.identity : Quaternion.Euler(0f, 90f, k * 90f); q.transform.localScale = k == 2 ? new Vector3(0.16f, 0.16f, 1f) : new Vector3(0.12f, 0.3f, 1f); q.transform.localPosition = k == 2 ? Vector3.zero : new Vector3(0f, 0f, 0.13f); q.GetComponent<Renderer>().sharedMaterial = fm; q.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
            flashLight = flash.AddComponent<Light>(); flashLight.type = LightType.Point; flashLight.range = 5f; flashLight.intensity = 4f; flashLight.color = new Color(1f, 0.8f, 0.5f); flashLight.shadows = LightShadows.None;
            flash.SetActive(false);
        }
        static Transform Box(Transform p, string n, Vector3 at, Vector3 s, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = n; Object.Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(p, false); g.transform.localPosition = at; g.transform.localScale = s; g.GetComponent<Renderer>().sharedMaterial = m; return g.transform;
        }

        void MakeFx()
        {
            var root = new GameObject("gun fx").transform;
            for (int i = 0; i < 64; i++)
            {
                var l = new GameObject("tracer").AddComponent<LineRenderer>(); l.transform.SetParent(root, false);
                l.sharedMaterial = matTracer; l.positionCount = 2; l.useWorldSpace = true; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; l.enabled = false;
                tracers.Add(new Tracer { L = l, T = -9f });
            }
            for (int i = 0; i < 24; i++)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Sphere); g.name = "blast"; Object.Destroy(g.GetComponent<Collider>()); g.transform.SetParent(root, false);
                g.GetComponent<Renderer>().sharedMaterial = matBlast; g.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; g.SetActive(false);
                blasts.Add(new Blast { T = g.transform, At = -9f });
            }
            for (int i = 0; i < 4; i++) { var l = new GameObject("blast light").AddComponent<Light>(); l.transform.SetParent(root, false); l.type = LightType.Point; l.range = 6f; l.color = new Color(1f, 0.6f, 0.3f); l.shadows = LightShadows.None; l.enabled = false; blastLights.Add(l); }
            sparks = new GameObject("sparks").AddComponent<ParticleSystem>(); sparks.transform.SetParent(root, false);
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = sparks.main; main.loop = false; main.playOnAwake = false; main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 3000; main.gravityModifier = 1.2f; main.startLifetime = 0.3f;
            var em = sparks.emission; em.enabled = false; var sh = sparks.shape; sh.enabled = false;
            var pr = sparks.GetComponent<ParticleSystemRenderer>(); pr.sharedMaterial = Mat("Universal Render Pipeline/Particles/Unlit", new Color(1f, 0.8f, 0.4f)); pr.renderMode = ParticleSystemRenderMode.Stretch; pr.velocityScale = 0.04f; pr.lengthScale = 1f;
            sparks.Play();
        }

        // ---------------- the range: 30 dummies in clumps and lines, the magazine pile ----------------
        void MakeRange()
        {
            var host = FindAnyObjectByType<GE.Survival.Loop.BuildPlay.BuildPlayHost>();
            System.Func<float, float, float> ground = (x, z) => host ? host.Ground.SurfaceHeight(x, z) : player.position.y;
            var root = new GameObject("GunPlay range").transform;
            // three clumps of 6 (circling), two lines of 6 (walking side to side)
            Vector3[] clumps = { new Vector3(-10f, 0f, 11f), new Vector3(0f, 0f, 13f), new Vector3(10f, 0f, 11f) };
            int id = 0;
            foreach (var c in clumps)
            {
                ClumpAt.Add(new Vector3(c.x, ground(c.x, c.z), c.z));
                for (int i = 0; i < 6; i++)
                {
                    float a = i * Mathf.PI * 2f / 6f; var h = c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (i % 2 == 0 ? 1.1f : 2.0f); h.y = ground(h.x, h.z);
                    var d = GunDummy.Make(root, h, matDummy, matEye); d.name = $"dummy {id++} (clump)"; d.PathKind = 0; d.PathM = 0.6f; d.SpeedMs = 0.5f; d.Phase = a; d.GroundAt = ground;
                }
            }
            float[] lineZ = { 6f, 17f };
            for (int r = 0; r < 2; r++)
                for (int i = 0; i < 6; i++)
                {
                    var h = new Vector3(-7.5f + i * 3f, 0f, lineZ[r]); h.y = ground(h.x, h.z);
                    var d = GunDummy.Make(root, h, matDummy, matEye); d.name = $"dummy {id++} (line {r})"; d.PathKind = 1; d.PathM = 2.5f; d.SpeedMs = 1.2f; d.Phase = r * 1.5f; d.PathAxis = Vector3.right; d.GroundAt = ground;
                }
            // the pile of magazines: a crate on the right of the start
            var pp = player.position + player.right * 3.5f + player.forward * 1f; PilePos = new Vector3(pp.x, ground(pp.x, pp.z), pp.z);
            pileRoot = new GameObject("magazine pile").transform; pileRoot.position = PilePos;
            var crate = GameObject.CreatePrimitive(PrimitiveType.Cube); crate.name = "crate"; crate.transform.SetParent(pileRoot, false); crate.transform.localPosition = new Vector3(0f, 0.25f, 0f); crate.transform.localScale = new Vector3(0.8f, 0.5f, 0.5f);
            crate.GetComponent<Renderer>().sharedMaterial = Mat("Universal Render Pipeline/Lit", new Color(0.35f, 0.3f, 0.22f));
            for (int i = 0; i < pileKept; i++) { var m = Box(pileRoot, "mag", new Vector3(-0.27f + i * 0.18f, 0.57f, 0f), new Vector3(0.07f, 0.14f, 0.09f), matMag).gameObject; pileShown.Add(m); }
            PileMags = pileKept;
        }

        // ---------------- each frame ----------------
        void Update()
        {
            if (!Ready) { if (Find()) Begin(); else return; }
            var kb = Keyboard.current; var ms = Mouse.current;
            bool alt = kb != null && (kb.leftAltKey.isPressed || kb.rightAltKey.isPressed);
            if (kb != null && kb.kKey.wasPressedThisFrame && !alt) { PanelOpen = !PanelOpen; CursorFree(PanelOpen); Snd("cloth_pack_open", "cloth_pack_open", player.position, 0.35f); }
            if (kb != null && alt && kb.mKey.wasPressedThisFrame) SetAmmo(!ammoOn);
            bool locked = CursorGate.Locked && !PanelOpen;
            Aiming = GateAim || (ms != null && ms.rightButton.isPressed && locked);
            bool pull = GateTrigger || (ms != null && ms.leftButton.wasPressedThisFrame && locked && lockedBefore); GateTrigger = false;
            lockedBefore = locked;
            if ((kb != null && kb.rKey.wasPressedThisFrame && !alt && !PanelOpen) || GateReload) { GateReload = false; StartReload(); }
            if (Reloading && Time.time - reloadT >= reloadS) FinishReload();
            if (pull) Pull();
            Pile();
        }
        bool lockedBefore;
        void CursorFree(bool free) { Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked; Cursor.visible = free; }

        void LateUpdate()
        {
            if (!Ready) return;
            // aim: the view narrows (after the follow camera set its own field of view this frame)
            if (fov0 < 0f || !Aiming && aimK <= 0f) fov0 = cam.fieldOfView;
            aimK = Mathf.MoveTowards(aimK, Aiming ? 1f : 0f, Time.deltaTime / Mathf.Max(0.01f, aimS));
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, cam.fieldOfView * aimFovX, aimK);
            // the rifle: at the right of the chest, pointing where the centre of the view lands
            var aimPt = AimPoint(out _);
            var yawF = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized; if (yawF.sqrMagnitude < 1e-4f) yawF = player.forward;
            var right = Vector3.Cross(Vector3.up, yawF);
            var at = player.position + Vector3.up * (1.38f + 0.04f * aimK) + right * Mathf.Lerp(0.3f, 0.22f, aimK) + yawF * 0.3f;
            var dir = (aimPt - at); if (dir.sqrMagnitude < 0.25f) dir = cam.transform.forward;
            var rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            float rk = Reloading ? Mathf.Sin(Mathf.Clamp01((Time.time - reloadT) / reloadS) * Mathf.PI) : 0f;
            float kick = Mathf.Clamp01(1f - (Time.time - lastShotT) / 0.1f);
            gun.SetPositionAndRotation(at - rot * Vector3.forward * (0.05f * kick), rot * Quaternion.Euler(30f * rk - 4f * kick, 0f, -20f * rk));
            magMesh.gameObject.SetActive(!(Reloading && Mathf.Abs(Time.time - reloadT - reloadS * 0.5f) < reloadS * 0.25f));
            flash.SetActive(Time.time - flashT < 0.05f);
            if (flash.activeSelf) flash.transform.localRotation = Quaternion.Euler(0f, 0f, (Time.frameCount * 47) % 360);
            // the fx
            foreach (var t in tracers) if (t.L.enabled) { float k = (Time.time - t.T) / 0.08f; if (k >= 1f) t.L.enabled = false; else t.L.widthMultiplier = t.W * (1f - k); }
            foreach (var b in blasts) if (b.T.gameObject.activeSelf)
                {
                    float k = (Time.time - b.At) / 0.28f; if (k >= 1f) { b.T.gameObject.SetActive(false); continue; }
                    float s = k < 0.35f ? Mathf.Lerp(0.2f, 2f * b.R, k / 0.35f) : 2f * b.R * (1f - (k - 0.35f) / 0.65f); b.T.localScale = Vector3.one * Mathf.Max(0.01f, s);
                }
            foreach (var l in blastLights) if (l.enabled) { l.intensity -= Time.deltaTime * 40f; if (l.intensity <= 0f) l.enabled = false; }
        }

        Vector3 AimPoint(out Collider hitC)
        {
            hitC = null; var r = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            int n = Physics.RaycastNonAlloc(r, buf, rangeM, ~0, QueryTriggerInteraction.Ignore); float best = float.MaxValue; var p = r.GetPoint(rangeM);
            for (int i = 0; i < n; i++) { var h = buf[i]; if (h.collider.transform.IsChildOf(player) || (gun && h.collider.transform.IsChildOf(gun))) continue; if (h.distance < best && h.distance > 0.3f) { best = h.distance; p = h.point; hitC = h.collider; } }
            return p;
        }

        // ---------------- the trigger ----------------
        void Pull()
        {
            if (Reloading) return;
            if (Time.time - lastShotT < minShotS) return;
            if (InMag <= 0) { Empties++; Snd("rifle_empty", "cant_thud", muzzle.position, 0.4f, 1.6f); Say(ammoOn && Mags == 0 ? "empty, and no magazines: walk over the pile" : "empty: R reloads"); return; }
            InMag--; Shots++; lastShotT = Time.time; flashT = Time.time; flashLight.intensity = 4f;
            Snd("rifle_shot", "tool_break", muzzle.position, 0.8f, 0.7f);
            var aimPt = AimPoint(out _); var o = muzzle.position; var d0 = (aimPt - o).normalized;
            int pellets = 1 + 2 * Count(GunMod.Spread); blastSndN = 0;
            for (int i = 0; i < pellets; i++)
            {
                float a = (i - (pellets - 1) * 0.5f) * spreadDeg;
                Pellet(o, Quaternion.AngleAxis(a, Vector3.up) * d0);
            }
            if (InMag == 0) Say(ammoOn && Mags == 0 ? "last round: no magazines left" : "last round: R reloads");
        }

        void Pellet(Vector3 o, Vector3 dir)
        {
            Pellets++; pelletHit.Clear();
            int n = Physics.RaycastNonAlloc(o, dir, buf, rangeM, ~0, QueryTriggerInteraction.Ignore);
            System.Array.Sort(buf, 0, n, Near.I);
            int pierce = Count(GunMod.Pierce), bounce = Count(GunMod.Bounce); var end = o + dir * rangeM;
            for (int i = 0; i < n; i++)
            {
                var h = buf[i]; if (h.collider.transform.IsChildOf(player) || h.collider.transform.IsChildOf(gun)) continue;
                var t = h.collider.GetComponentInParent<IHit>();
                if (t == null) { end = h.point; Spark(h.point, h.normal, 6); break; }
                if (pelletHit.Contains(t)) continue;
                var hp = h.point; var hc = h.collider;
                Land(t, hc, hp, -dir, bounce);
                end = hp;
                if (pierce-- <= 0) break;
            }
            Trace(o, end, 0.028f);
        }
        sealed class Near : IComparer<RaycastHit> { public static readonly Near I = new Near(); public int Compare(RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance); }

        void Land(IHit t, Collider c, Vector3 p, Vector3 back, int bouncesLeft)
        {
            pelletHit.Add(t); bool weak = c && c.name == "eye";
            t.Hit(damage * (weak ? weakX : 1f), p, weak); Hits++;
            Spark(p, back, weak ? 14 : 9);
            if (Time.time - hitSndT > 0.03f) { hitSndT = Time.time; Snd("bullet_hit", "stone_clack", p, weak ? 0.55f : 0.4f, weak ? 1.25f : 0.9f); }
            int burst = Count(GunMod.Burst); if (burst > 0) Blow(p, burst);
            if (bouncesLeft <= 0) return;
            // bounce: the nearest live target not yet hit by this pellet
            int k = Physics.OverlapSphereNonAlloc(p, bounceM, overlap, ~0, QueryTriggerInteraction.Ignore);
            IHit best = null; Collider bestC = null; float bd = float.MaxValue; Vector3 bp = p;
            for (int i = 0; i < k; i++)
            {
                var o = overlap[i]; if (o.name == "eye") continue; var h = o.GetComponentInParent<IHit>(); if (h == null || pelletHit.Contains(h)) continue;
                var q = o.bounds.center; float d = (q - p).sqrMagnitude; if (d < bd) { bd = d; best = h; bestC = o; bp = q; }
            }
            if (best == null) return;
            Bounces++; Trace(p, bp, 0.022f);
            Land(best, bestC, bp, (p - bp).normalized, bouncesLeft - 1);
        }

        void Blow(Vector3 p, int n)
        {
            Blasts++; float r = burstR + (n - 1) * burstRPer; blastHit.Clear();
            foreach (var b in blasts) if (!b.T.gameObject.activeSelf) { b.T.gameObject.SetActive(true); b.T.position = p; b.At = Time.time; b.R = r; break; }
            var l = blastLights[blastLightNext]; blastLightNext = (blastLightNext + 1) % blastLights.Count; l.transform.position = p; l.intensity = 5f; l.range = r * 3f; l.enabled = true;
            if (blastSndN < 3 && Time.time - blastSndT > 0.02f) { blastSndN++; blastSndT = Time.time; Snd("blast_small", "log_drop_snow", p, 0.5f, 0.6f); }
            int k = Physics.OverlapSphereNonAlloc(p, r, overlap, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < k; i++)
            {
                var h = overlap[i].GetComponentInParent<IHit>(); if (h == null || blastHit.Contains(h)) continue; blastHit.Add(h);
                h.Hit(burstDmg * n, overlap[i].ClosestPoint(p), false);
            }
            Spark(p, Vector3.up, 18);
        }

        void Trace(Vector3 a, Vector3 b, float w)
        {
            Tracer t = null; foreach (var x in tracers) if (!x.L.enabled) { t = x; break; } if (t == null) t = tracers[Shots % tracers.Count];
            t.L.SetPosition(0, a); t.L.SetPosition(1, b); t.L.enabled = true; t.T = Time.time; t.W = w; t.L.widthMultiplier = w;
        }

        void Spark(Vector3 p, Vector3 n, int count)
        {
            var ep = new ParticleSystem.EmitParams();
            for (int i = 0; i < count; i++)
            {
                ep.position = p; ep.velocity = (n.normalized + Random.insideUnitSphere * 0.9f).normalized * Random.Range(3f, 8f);
                ep.startSize = Random.Range(0.02f, 0.045f); ep.startLifetime = Random.Range(0.12f, 0.3f); ep.startColor = new Color(1f, Random.Range(0.6f, 0.9f), 0.35f);
                sparks.Emit(ep, 1);
            }
        }

        // ---------------- reload and the pile ----------------
        void StartReload()
        {
            if (Reloading || InMag >= magSize) return;
            if (ammoOn && Mags <= 0) { Snd("rifle_empty", "cant_thud", muzzle.position, 0.35f, 1.6f); Say("no magazines: walk over the pile"); return; }
            reloadT = Time.time; Snd("rifle_reload", "pickup_rustle", muzzle.position, 0.6f, 0.85f); Say("reloading");
        }
        void FinishReload()
        {
            reloadT = -1f; Reloads++; if (ammoOn) Mags--; InMag = magSize;
            Say(ammoOn ? $"loaded: {InMag} rounds, {Mags} magazines left" : $"loaded: {InMag} rounds");
        }
        void Pile()
        {
            if (!pileRoot) return;
            if (PileMags < pileKept && (pileT += Time.deltaTime) >= pileEveryS) { pileT = 0f; PileMags++; }
            for (int i = 0; i < pileShown.Count; i++) pileShown[i].SetActive(i < PileMags);
            if (!ammoOn) return;
            var d = player.position - PilePos; d.y = 0f;
            if (d.magnitude < pileTakeM && PileMags > 0 && Mags < magsMax)
            {
                int take = Mathf.Min(PileMags, magsMax - Mags); Mags += take; PileMags -= take; PileTakes++;
                Snd("pickup_rustle", "pickup_rustle", PilePos, 0.5f); Say($"+{take} magazine{(take > 1 ? "s" : "")}: {Mags} carried");
            }
        }

        // ---------------- words and sounds ----------------
        void Say(string s) { LastLine = s; lineT = Time.time; }
        float lineT = -9f;
        static readonly Dictionary<string, bool> has = new Dictionary<string, bool>();
        public static bool Has(string id)
        {
            if (!has.TryGetValue(id, out bool b)) has[id] = b = Resources.Load<AudioClip>("Sfx/" + id) || Resources.Load<AudioClip>($"Sfx/{id}_01");
            return b;
        }
        void Snd(string id, string standIn, Vector3 at, float vol, float pitch = 1f)
        {
            Heard.TryGetValue(id, out int n); Heard[id] = n + 1;
            if (Has(id)) Sfx.Play(id, at, vol); else { HeardStandIn.Add(id); Sfx.Play(standIn, at, vol, pitch); }
        }

        // ---------------- the HUD: one line, the crosshair, the panel ----------------
        GUIStyle line, big, btn;
        void OnGUI()
        {
            if (!Ready) return;
            if (line == null) { line = new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.MiddleCenter }; line.normal.textColor = new Color(0.92f, 0.92f, 0.9f); big = new GUIStyle(line) { fontSize = 22 }; btn = new GUIStyle(GUI.skin.button) { fontSize = 17 }; }
            float w = Screen.width, h = Screen.height;
            // the crosshair: a small ring of four ticks, tighter while aiming
            float g = Mathf.Lerp(9f, 5f, aimK), L = 6f; var c = GUI.color; GUI.color = new Color(1f, 1f, 1f, 0.85f);
            GUI.DrawTexture(new Rect(w * 0.5f - g - L, h * 0.5f - 1f, L, 2f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(w * 0.5f + g, h * 0.5f - 1f, L, 2f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(w * 0.5f - 1f, h * 0.5f - g - L, 2f, L), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(w * 0.5f - 1f, h * 0.5f + g, 2f, L), Texture2D.whiteTexture);
            GUI.color = c;
            string ammo = Reloading ? "reloading" : $"{InMag}/{magSize}";
            string mags = ammoOn ? $"{Mags} mags" : "endless";
            GUI.Label(new Rect(0f, h - 92f, w, 26f), $"rifle {ammo}   {mags}   mods: {ModLine()}   (K mods, R reload, Alt+M ammo {(ammoOn ? "ON" : "OFF")})", line);
            if (Time.time - lineT < 2.5f) GUI.Label(new Rect(0f, h * 0.5f + 40f, w, 28f), LastLine, big);
            if (!PanelOpen) return;
            float pw = 560f, ph = 230f, x = (w - pw) * 0.5f, y = h * 0.2f;
            GUI.Box(new Rect(x, y, pw, ph), "");
            GUI.Label(new Rect(x, y + 6f, pw, 26f), "the rifle's six slots (click a slot to take its mod out)", line);
            for (int i = 0; i < Slots.Length; i++) if (GUI.Button(new Rect(x + 14f + i * 89f, y + 40f, 84f, 44f), Slots[i] == GunMod.None ? "-" : Slots[i].ToString().ToLowerInvariant(), btn)) UnslotAt(i);
            GUI.Label(new Rect(x, y + 98f, pw, 26f), "the mods you have (click one to slot it)", line);
            int j = 0;
            foreach (GunMod m in System.Enum.GetValues(typeof(GunMod)))
            {
                if (m == GunMod.None) continue;
                if (GUI.Button(new Rect(x + 14f + j * 134f, y + 130f, 128f, 44f), $"{m.ToString().ToLowerInvariant()} x{Stock[m]}", btn)) SlotMod(m);
                j++;
            }
            GUI.Label(new Rect(x, y + 186f, pw, 26f), "spread: 3 pellets   pierce: through one more   bounce: to the next   burst: a blast   (K closes)", line);
        }
    }
}
