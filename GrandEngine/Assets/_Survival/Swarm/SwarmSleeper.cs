using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Swarm
{
    // SWARM-1c (Lead 12-17 sprint): the sleeper. A big frozen machine block (grey box in an ice shell) beside a fire spot.
    //   thaw: the fire's warmth at the block's face (WoodFire.FeltC, the same pool the player feels) thaws it; full rate at fullC,
    //     none below stallC (a fire too weak = the thaw stalls; it never freezes back). thawS at full rate = 3 min.
    //   pulses: once it starts to thaw the core turns over. Each pulse is seen (the core flares through the ice, a ring of light runs
    //     out over the snow) and heard (a deep knock + a rising whine, placeholders), and calls a wave from the open ground round
    //     the site (a clump or a line, 40-55 m out, never nearer the player than 25 m). Pulses come faster as it thaws; the last fastest.
    //     At most maxAlive alive at once, total spawns at most totalMax. No HUD gauge: the ice clears and the core glows brighter.
    //   take: thawed, the ice cracks off; aimed at it within reach, "hold F to take the core". The core rides on the player's back and
    //     keeps pulsing, slower over carrySlowS; each pulse calls every live one within callM to the player.
    //   escape: the player's flat distance from the sleeper reaches escapeM = the pulse stops (the core goes dark, a falling whine),
    //     the swarm loses him (SwarmLife.Lost) and runs back to the sleeper.
    [System.Serializable]
    public sealed class SleeperSettings
    {
        [Tooltip("Thaw time at full warmth, s (Lead: 3 min)")] public float thawS = 180f;
        [Tooltip("Felt warmth at the block's face, C: none below stall (the thaw stalls), full rate at full")] public float stallC = 10f, fullC = 40f;
        [Tooltip("Pulses start at this thaw (0-1)")] public float pulseFrom = 0.08f;
        [Tooltip("Seconds between pulses at the first and at full thaw (shape: thaw^pulsePow, the last fastest)")] public float firstEveryS = 22f, lastEveryS = 3.5f, pulsePow = 1.5f;
        [Tooltip("A wave: this many at the first pulse, this many at the last")] public Vector2 wave = new Vector2(2f, 5f);
        [Tooltip("At most this many alive at once; at most this many spawned in all")] public int maxAlive = 20, totalMax = 50;
        [Tooltip("Waves come from this far out round the site, m; never nearer the player than this, m")] public Vector2 spawnM = new Vector2(40f, 55f); public float notNearPlayerM = 25f;
        [Tooltip("Take: within this, m, aimed within this flat angle, deg; hold F this long, s")] public float takeM = 2.8f, takeDeg = 22f, takeHoldS = 1.2f;
        [Tooltip("Carried: seconds between pulses from the take to carrySlowS later (then stays)")] public Vector2 carryEveryS = new Vector2(6f, 20f); public float carrySlowS = 60f;
        [Tooltip("A carried pulse calls every live one within this, m")] public float callM = 120f;
        [Tooltip("Escaped at this flat distance from the sleeper, m (Lead: 150)")] public float escapeM = 150f;
        [Tooltip("The ring: out to this, m, in this, s")] public float ringM = 70f, ringS = 3f;
        [Tooltip("The block (x across, y up, z deep), m; the fire spot this far in front of its face, m")] public Vector3 blockM = new Vector3(3.2f, 2.2f, 2.4f); public float fireSpotM = 2.2f;
    }

    public sealed class SwarmSleeper : MonoBehaviour
    {
        public SleeperSettings settings = new SleeperSettings();
        public bool layFire = true; // lay a fire (kindling, sticks, split logs) at the spot and a log pile beside it, unlit
        public float Thaw { get; private set; }           // 0..1
        public float FaceC { get; private set; }          // the warmth at the face now, C
        public bool Thawed => Thaw >= 1f;
        public bool Taken { get; private set; }
        public bool Escaped { get; private set; }
        public int Pulses { get; private set; }
        public int Spawned { get; private set; }
        public int MaxAliveSeen { get; private set; }
        public float TakeHold { get; private set; }
        public bool Aimed { get; private set; }
        public readonly List<float> PulseTimes = new List<float>(); // Time.time of each pulse (gates)
        public readonly List<int> WaveSizes = new List<int>();
        public Vector3 Front => transform.position + transform.forward * (settings.blockM.z * 0.5f);
        public Vector3 FireSpot => transform.position + transform.forward * (settings.blockM.z * 0.5f + settings.fireSpotM);
        public float TakenT { get; private set; } = -1f;
        public System.Func<bool> GiveCore; // the inventory item (null until the core row exists): true = taken into the pack

        SwarmRig rig; SwarmLife life; WoodFireRig fire;
        Transform block, ice, core, carried; Light coreLight; Material iceMat, coreMat, ringMat; Color coreGlow = new Color(1f, 0.42f, 0.12f);
        float nextPulse = -1f, flash, lookT = -9f; bool laid, setUp, blockedSet;
        Mesh ringMesh; readonly List<(float t0, Vector3 at)> rings = new List<(float, Vector3)>();
        readonly List<Matrix4x4> ringM = new List<Matrix4x4>(); RenderParams rpRing;

        void Start()
        {
            var S = settings; var b = S.blockM;
            var host = FindAnyObjectByType<SwarmHost>(); if (host && host.Ground != null) { var p0 = transform.position; p0.y = host.Ground.SurfaceHeight(p0.x, p0.z) - 0.1f; transform.position = p0; }
            var bc = gameObject.AddComponent<BoxCollider>(); bc.center = new Vector3(0f, b.y * 0.5f, 0f); bc.size = new Vector3(b.x + 0.4f, b.y, b.z + 0.4f);
            block = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; block.name = "sleeper block"; block.SetParent(transform, false);
            block.localPosition = new Vector3(0f, b.y * 0.5f, 0f); block.localScale = b; Destroy(block.GetComponent<Collider>());
            block.GetComponent<Renderer>().sharedMaterial = Lit(new Color(0.22f, 0.22f, 0.23f), Color.black, 0.25f);
            // a few machine shapes on it so it reads as a machine, not a crate
            Part(new Vector3(0f, b.y + 0.25f, -0.2f), new Vector3(1.4f, 0.5f, 1.2f)); Part(new Vector3(-b.x * 0.5f - 0.15f, b.y * 0.4f, 0f), new Vector3(0.3f, 1.2f, 1.6f));
            Part(new Vector3(b.x * 0.5f + 0.15f, b.y * 0.4f, 0f), new Vector3(0.3f, 1.2f, 1.6f)); Part(new Vector3(0f, b.y * 0.55f, b.z * 0.5f + 0.06f), new Vector3(1.3f, 1.1f, 0.12f));
            // the core: a glowing ball behind a round window in the face
            core = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform; core.name = "core"; core.SetParent(transform, false); Destroy(core.GetComponent<Collider>());
            core.localPosition = new Vector3(0f, b.y * 0.55f, b.z * 0.5f + 0.05f); core.localScale = Vector3.one * 0.55f;
            coreMat = Lit(new Color(0.35f, 0.2f, 0.12f), Color.black, 0.6f); core.GetComponent<Renderer>().sharedMaterial = coreMat;
            coreLight = new GameObject("core light").AddComponent<Light>(); coreLight.transform.SetParent(core, false); coreLight.transform.localPosition = Vector3.forward * 1.2f;
            coreLight.type = LightType.Point; coreLight.color = coreGlow; coreLight.range = 9f; coreLight.intensity = 0f; coreLight.shadows = LightShadows.None;
            // the ice shell
            ice = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; ice.name = "ice"; ice.SetParent(transform, false); Destroy(ice.GetComponent<Collider>());
            iceMat = Clear(new Color(0.72f, 0.84f, 0.92f, 0.55f), false, 0.92f); ice.GetComponent<Renderer>().sharedMaterial = iceMat;
            Ice();
            // the ring (one annulus mesh, drawn instanced per live ring)
            ringMesh = Annulus(64, 0.93f); ringMat = Clear(new Color(1f, 0.55f, 0.25f, 0.5f), true, 0f); ringMat.enableInstancing = true;
            rpRing = new RenderParams(ringMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, worldBounds = new Bounds(Vector3.zero, Vector3.one * 20000f) };
            // the fire spot: a ring of stones
            var stoneMat = Lit(new Color(0.3f, 0.3f, 0.31f), Color.black, 0.1f);
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f * Mathf.Deg2Rad; var p = FireSpot + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.8f;
                var s = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; s.name = "fire spot stone"; s.SetParent(transform, true); Destroy(s.GetComponent<Collider>());
                s.position = p + Vector3.up * 0.08f; s.rotation = Quaternion.Euler(Random.Range(-10f, 10f), Random.Range(0f, 360f), Random.Range(-10f, 10f)); s.localScale = new Vector3(0.28f, 0.18f, 0.22f);
                s.GetComponent<Renderer>().sharedMaterial = stoneMat;
            }
        }
        void Part(Vector3 at, Vector3 size)
        {
            var t = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; t.name = "sleeper part"; t.SetParent(transform, false); t.localPosition = at; t.localScale = size;
            t.GetComponent<Renderer>().sharedMaterial = block.GetComponent<Renderer>().sharedMaterial;
        }

        void Find()
        {
            if (Time.time - lookT < 1f) return; lookT = Time.time;
            if (!rig) { rig = FindAnyObjectByType<SwarmRig>(); if (rig) life = rig.GetComponent<SwarmLife>(); }
            if (!fire) fire = FindAnyObjectByType<WoodFireRig>();
        }

        void Update()
        {
            Find(); if (!rig || rig.Host == null || !rig.Host.Ready || !rig.Host.Player) return;
            var S = settings; float now = Time.time, dt = Time.deltaTime; var pl = rig.Host.Player.transform;
            if (!setUp) Arm();
            if (layFire && !laid && fire && fire.Ready) { laid = true; LayFire(); }
            Live(pl, now, dt);
        }
        // the swarm's flow window round the sleeper, the block closed to it, the flow to the fire spot (a gate may call it again)
        public void Arm()
        {
            var S = settings;
            {
                setUp = true; var bx = transform; var half = new Vector2(S.blockM.x * 0.5f + 0.4f, S.blockM.z * 0.5f + 0.4f);
                var prev = rig.Blocked; if (blockedSet) prev = null; blockedSet = true; rig.Blocked = (x, z) => { var l = bx.InverseTransformPoint(new Vector3(x, bx.position.y, z)); return Mathf.Abs(l.x) < half.x && Mathf.Abs(l.z) < half.y || (prev != null && prev(x, z)); };
                rig.SetSite(transform.position); rig.FollowPlayer = false; rig.Target = FireSpot;
            }
        }
        void Live(Transform pl, float now, float dt)
        {
            var S = settings;

            // ---- thaw ----
            if (!Thawed && !Taken)
            {
                FaceC = fire && fire.W != null ? fire.W.FeltC(Front + Vector3.up * (S.blockM.y * 0.45f)) : 0f;
                float rate = Mathf.Clamp01((FaceC - S.stallC) / Mathf.Max(0.1f, S.fullC - S.stallC)) / Mathf.Max(1f, S.thawS);
                float was = Thaw; Thaw = Mathf.Min(1f, Thaw + rate * dt);
                if (Thawed && was < 1f) IceOff();
                Ice();
            }
            // ---- pulses ----
            if (!Escaped)
            {
                bool go = Taken || Thaw >= S.pulseFrom;
                if (go && nextPulse < 0f) nextPulse = now;
                if (go && now >= nextPulse) { Pulse(pl); nextPulse = now + Every(now); }
            }
            if (rig.Alive > MaxAliveSeen) MaxAliveSeen = rig.Alive;
            // ---- the take ----
            if (Thawed && !Taken) TakeIt(pl);
            // ---- carried: the escape line ----
            if (Taken && !Escaped) { var d = pl.position - transform.position; d.y = 0f; if (d.magnitude >= S.escapeM) Escape(); }
            // ---- seen: the core's glow (brighter with the thaw), the flash of a pulse ----
            flash = Mathf.Max(0f, flash - dt / 0.8f);
            float glow = Escaped ? 0f : (Taken ? 0.5f : Thaw) * 0.6f + flash * 2.4f;
            coreMat.SetColor("_EmissionColor", coreGlow * (glow * 6f)); coreLight.intensity = Escaped ? 0f : (Taken ? 0f : Thaw * 2f + flash * 14f);
            if (carried) { var cm = carried.GetComponent<Renderer>().sharedMaterial; cm.SetColor("_EmissionColor", coreGlow * (Escaped ? 0f : 1.5f + flash * 10f)); var cl = carried.GetComponentInChildren<Light>(); if (cl) cl.intensity = Escaped ? 0f : 0.4f + flash * 8f; }
            Rings(now);
        }
        float Every(float now)
        {
            var S = settings;
            if (!Taken) { float x = Mathf.InverseLerp(S.pulseFrom, 1f, Thaw); return Mathf.Lerp(S.firstEveryS, S.lastEveryS, Mathf.Pow(x, S.pulsePow)); }
            return Mathf.Lerp(S.carryEveryS.x, S.carryEveryS.y, Mathf.Clamp01((now - TakenT) / Mathf.Max(1f, S.carrySlowS)));
        }

        void Pulse(Transform pl)
        {
            var S = settings; Pulses++; PulseTimes.Add(Time.time); flash = 1f;
            var at = Taken ? pl.position : transform.position; at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z) + 0.25f;
            rings.Add((Time.time, at));
            // heard: the knock and the whine, 3D near, flat (and quieter) far, so the far player still hears it call
            var src = Taken ? pl.position + Vector3.up : core.position; float far = Vector3.Distance(src, rig.Host.Camera ? rig.Host.Camera.transform.position : pl.position);
            if (far < 40f) { Sfx.Play("core_pulse_knock", src, 1f, Random.Range(0.9f, 1f)); Sfx.Play("core_whine_rise", src, 0.55f, 0.9f + 0.25f * Thaw); }
            else { float v = Mathf.Lerp(0.8f, 0.25f, Mathf.InverseLerp(40f, 160f, far)); Sfx.Play2D("core_pulse_knock", v, 0.9f); Sfx.Play2D("core_whine_rise", v * 0.5f, 0.9f + 0.25f * Thaw); }
            int wave = 0;
            if (Taken) { if (life) life.Call(pl.position, S.callM); }
            else
            {
                float x = Mathf.InverseLerp(S.pulseFrom, 1f, Thaw); wave = Mathf.RoundToInt(Mathf.Lerp(S.wave.x, S.wave.y, x));
                wave = Mathf.Min(wave, S.maxAlive - rig.Alive, S.totalMax - Spawned);
                if (wave > 0) wave = SpawnWave(wave, pl.position);
            }
            WaveSizes.Add(wave);
            Debug.Log($"SLEEPER pulse {Pulses}: thaw {Thaw:0.00}, face {FaceC:0} C, wave {wave}, alive {rig.Alive}, spawned {Spawned}{(Taken ? ", carried" : "")}");
        }
        int SpawnWave(int n, Vector3 player)
        {
            var S = settings; var g = rig.Host.Ground;
            for (int tries = 0; tries < 24; tries++)
            {
                float a = Random.value * 360f * Mathf.Deg2Rad, r = Random.Range(S.spawnM.x, S.spawnM.y);
                var p = transform.position + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * r;
                if (!g.Contains(p.x, p.z) || !rig.Reachable(p)) continue;
                var dp = p - player; dp.y = 0f; if (dp.magnitude < S.notNearPlayerM) continue;
                p.y = g.SurfaceHeight(p.x, p.z);
                int made = rig.SpawnGroup(p, FireSpot - p, n, Pulses % 3 == 0 ? SwarmRig.Shape.Line : SwarmRig.Shape.Clump);
                Spawned += made; return made;
            }
            return 0;
        }

        void TakeIt(Transform pl)
        {
            var S = settings; Aimed = false;
            var cam = rig.Host.Camera ? rig.Host.Camera.transform : null; if (!cam) return;
            var d = core.position - pl.position; d.y = 0f; var cf = cam.forward; cf.y = 0f; var tc = core.position - cam.position; tc.y = 0f;
            if (d.magnitude > S.takeM || Vector3.Angle(cf, tc) > S.takeDeg) { TakeHold = 0f; return; }
            Aimed = true; var kb = Keyboard.current; bool hold = (kb != null && kb.fKey.isPressed) || GateTake;
            var say = fire; // the top-line word, as the buried box and the frozen soldier
            if (!hold) { TakeHold = 0f; if (say) say.Say("the core: hold F to take it", 0.3f); return; }
            TakeHold += Time.deltaTime; if (say) say.Say("prying it loose...", 0.3f);
            if (TakeHold >= S.takeHoldS) TakeNow(pl);
        }
        public static bool GateTake;
        public void TakeNow(Transform pl)
        {
            if (Taken) return; Taken = true; TakenT = Time.time; TakeHold = 0f; nextPulse = Time.time + settings.carryEveryS.x;
            bool inPack = GiveCore != null && GiveCore();
            Sfx.Play("ice_crack_big", core.position, 0.9f, 0.8f); Sfx.Play("core_pulse_knock", core.position, 1f, 1.1f);
            core.gameObject.SetActive(false); coreLight.intensity = 0f;
            // seen: the core rides on the back, glowing through the straps
            carried = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform; carried.name = "carried core"; Destroy(carried.GetComponent<Collider>());
            carried.SetParent(pl, false); carried.localPosition = new Vector3(0f, 1.25f, -0.32f); carried.localScale = Vector3.one * 0.32f;
            carried.GetComponent<Renderer>().sharedMaterial = Lit(new Color(0.35f, 0.2f, 0.12f), coreGlow * 1.5f, 0.6f);
            var l = new GameObject("carried core light").AddComponent<Light>(); l.transform.SetParent(carried, false); l.type = LightType.Point; l.color = coreGlow; l.range = 6f; l.intensity = 0.4f; l.shadows = LightShadows.None;
            rig.FollowPlayer = true; // the swarm's flow now leads to him
            Debug.Log($"SLEEPER core taken{(inPack ? " into the pack" : " (no inventory row yet: carried flag only)")}");
        }
        void Escape()
        {
            Escaped = true; flash = 0f; rings.Clear();
            Sfx.Play2D("core_whine_rise", 0.35f, 0.45f); // heard: the whine falls away
            if (life) life.Lost = true; rig.FollowPlayer = false; rig.Target = FireSpot;
            for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Doing[k] == SwarmRig.Mode.Chase) rig.Doing[k] = SwarmRig.Mode.Run;
            Debug.Log("SLEEPER escaped: the core is dark, the swarm loses him");
        }

        // ---- seen: the ice thins and clears with the thaw; thawed, it cracks off ----
        void Ice()
        {
            if (!ice || !ice.gameObject.activeSelf) return; var b = settings.blockM; float th = Mathf.Lerp(0.55f, 0.06f, Thaw);
            ice.localPosition = new Vector3(0f, (b.y + th) * 0.5f, 0f); ice.localScale = new Vector3(b.x + th * 2f, b.y + th, b.z + th * 2f);
            var c = iceMat.GetColor("_BaseColor"); c.a = Mathf.Lerp(0.6f, 0.18f, Thaw); iceMat.SetColor("_BaseColor", c);
        }
        void IceOff()
        {
            ice.gameObject.SetActive(false); Sfx.Play("ice_crack_big", core.position, 1f, 1f);
            if (rig) for (int i = 0; i < 4; i++) rig.Debris(transform.position + new Vector3(Random.Range(-1.5f, 1.5f), settings.blockM.y * Random.value, Random.Range(-1.2f, 1.2f)), 6, Vector3.up * 1.5f, 3f);
            Debug.Log("SLEEPER thawed: the ice cracks off");
        }
        void Rings(float now)
        {
            var S = settings; ringM.Clear();
            for (int i = rings.Count - 1; i >= 0; i--)
            {
                float u = (now - rings[i].t0) / S.ringS; if (u >= 1f) { rings.RemoveAt(i); continue; }
                float r = Mathf.Lerp(1.5f, S.ringM, 1f - (1f - u) * (1f - u));
                ringM.Add(Matrix4x4.TRS(rings[i].at, Quaternion.identity, new Vector3(r, 1f, r)));
            }
            if (ringM.Count == 0) return;
            float a = 0f; foreach (var rg in rings) a = Mathf.Max(a, 1f - (now - rg.t0) / S.ringS);
            ringMat.SetColor("_BaseColor", new Color(1f, 0.55f, 0.25f, 0.55f * a));
            Graphics.RenderMeshInstanced(rpRing, ringMesh, 0, ringM);
        }

        // ---- the laid fire (unlit) and a log pile beside it ----
        void LayFire()
        {
            var W = fire.W; var c = FireSpot; c.y = rig.Host.Ground.SurfaceHeight(c.x, c.z);
            void Lay(string kind, float len, float angDeg, float off, float up)
            {
                var dir = new Vector3(Mathf.Cos(angDeg * Mathf.Deg2Rad), 0f, Mathf.Sin(angDeg * Mathf.Deg2Rad)); var at = c + dir * off + Vector3.up * up;
                var p = W.Make(kind, 0.02f, at - dir * len * 0.5f, at + dir * len * 0.5f); W.Pieces.Add(p); fire.PlaceAt(p, at, dir, true);
            }
            for (int i = 0; i < 4; i++) Lay("twig", 0.5f, i * 90f + 20f, 0.12f, 0.05f);
            for (int i = 0; i < 4; i++) Lay("stick", 0.7f, i * 90f + 65f, 0.18f, 0.1f);
            for (int i = 0; i < 3; i++) Lay("log", 0.45f, i * 120f, 0.3f, 0.12f);
            var pile = c + transform.right * 2.4f;
            for (int i = 0; i < 8; i++) { var p = W.Make("log", 0.02f, pile + new Vector3(-0.22f, 0.1f + (i / 4) * 0.13f, (i % 4) * 0.14f), pile + new Vector3(0.22f, 0.1f + (i / 4) * 0.13f, (i % 4) * 0.14f)); W.Pieces.Add(p); fire.PlaceAt(p, p.Mid, Vector3.right, true); }
        }

        // ---- small makers ----
        static Mesh Annulus(int seg, float inner)
        {
            var m = new Mesh { name = "pulse ring" }; var v = new Vector3[seg * 2]; var t = new int[seg * 6];
            for (int i = 0; i < seg; i++) { float a = i * Mathf.PI * 2f / seg; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); v[i * 2] = d * inner; v[i * 2 + 1] = d; }
            for (int i = 0; i < seg; i++) { int a0 = i * 2, a1 = a0 + 1, b0 = (i + 1) % seg * 2, b1 = b0 + 1; int k = i * 6; t[k] = a0; t[k + 1] = b0; t[k + 2] = a1; t[k + 3] = a1; t[k + 4] = b0; t[k + 5] = b1; }
            m.vertices = v; m.triangles = t; m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }
        static Material Lit(Color c, Color glow, float smooth)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth);
            m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", glow); return m;
        }
        // a see-through material: the ice (lit, alpha blend) or the ring (unlit, added light)
        static Material Clear(Color c, bool additive, float smooth)
        {
            var m = new Material(Shader.Find(additive ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit"));
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", additive ? 2f : 0f); m.SetFloat("_ZWrite", 0f); m.SetFloat("_Cull", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)(additive ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            m.SetColor("_BaseColor", c); if (!additive) m.SetFloat("_Smoothness", smooth); return m;
        }
    }
}
