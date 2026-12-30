using GE.Survival.Core;
using GE.Survival.Loop.GunPlay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Swarm
{
    // SWARM-1b: the swarm playground's own bits. A row of gnawable wall cells south of the start; debug keys behind Alt to send
    // waves at you (Alt+1 a clump, Alt+2 a line, Alt+3 a wave of three clumps and two lines, Alt+0 clears); a small line of numbers.
    public sealed class SwarmPlay : MonoBehaviour
    {
        GE.Survival.Loop.Grid.GridBuild grid; // BOX-1
        public bool wallRow = true; public float wallZ = -16f, wallHalfX = 20f;
        public float sendM = 45f;
        SwarmRig rig; SwarmLife life; bool built;

        void Update()
        {
            if (!rig) { rig = GetComponent<SwarmRig>(); life = GetComponent<SwarmLife>(); }
            if (!rig || rig.Host == null || !rig.Host.Ready || !rig.Host.Player) return;
            if (!built) { built = true; if (wallRow) Walls(); gameObject.AddComponent<SwarmClimbYard>(); /* SWARM-CLIMB-1: builds nothing until asked */ }
            var kb = Keyboard.current; if (kb == null || !(kb.leftAltKey.isPressed || kb.rightAltKey.isPressed)) return;
            if (kb.digit1Key.wasPressedThisFrame) Send(SwarmRig.Shape.Clump, 12, 0f);
            if (kb.digit2Key.wasPressedThisFrame) Send(SwarmRig.Shape.Line, 10, 0f);
            if (kb.digit3Key.wasPressedThisFrame) Wave();
            if (kb.digit0Key.wasPressedThisFrame) { rig.Clear(); foreach (var b in SwarmBreaker.All.ToArray()) Destroy(b.gameObject); }
            if (kb.digit4Key.wasPressedThisFrame) { var at = Ahead(0f, 35f); at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z); SwarmBreaker.Make(at, rig.Host.Player.transform.position - at); }
            if (kb.tKey.wasPressedThisFrame) Tune = !Tune;
        }
        // SWARM-1d (Lead 12-19): the siege sliders (Alt+T): the wave at the start and at the end, the thaw length, the most alive.
        // They change the Play copy of the sleeper's settings only; balance is the director's.
        public bool Tune;
        public bool Overlay; // SWARM-5: H over each hunter, B over each biter (a debug view; the toggle is on the slider panel)
        void LateUpdate() { if (Tune) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; } }
        void Sliders()
        {
            if (SwarmSleeper.All.Count == 0) return; SwarmSleeper slp = SwarmSleeper.All[0]; foreach (var s in SwarmSleeper.All) if (s.Leads) slp = s; var S = slp.settings; // shown: the one that leads; set: all of them
            float w = 430f, x = Screen.width - w - 12f, y = 60f;
            float hgt = 1460f + (SwarmSleeper.WatcherRaid ? 144f : 28f); GUI.Box(new Rect(x - 8f, y - 8f, w + 16f, hgt), GUIContent.none); GUI.Box(new Rect(x - 8f, y - 8f, w + 16f, hgt), GUIContent.none);
            GUI.Label(new Rect(x, y, w, 24f), $"siege (Alt+T closes)   thaw {slp.Thaw:0.00}   pulses {slp.Pulses}   spawned {slp.Spawned}", st); y += 30f;
            // FIRST-RAID-1 (director 12-20): the first raid on (the rifle, an easier raid) or off (the scene's full setup back)
            if (FirstRaid.I) { bool fr = GUI.Toggle(new Rect(x, y, w, 24f), FirstRaid.I.On, "  first raid: the rifle only, easier (off = the full setup)", st); if (fr != FirstRaid.I.On) FirstRaid.I.Set(fr); y += 30f; }
            // WATCH-PLAY-1 step 2: the Watcher's raid (off = the raid as it was)
            SwarmSleeper.WatcherRaid = GUI.Toggle(new Rect(x, y, w, 24f), SwarmSleeper.WatcherRaid, "  the Watcher's raid: a beat only calls it, its clock sends the waves (off = as before)", st); y += 28f;
            if (SwarmSleeper.WatcherRaid && RaidClock.Ensure() is RaidClock rc && rc)
            {
                GUI.Label(new Rect(x, y, w, 24f), $"raid clock {(rc.Running ? "runs" : "stands")}   wave {rc.Wave} of {rc.Waves}   next in {(rc.NextWaveS < 0f ? "-" : rc.NextWaveS.ToString("0"))} s   sent {rc.Sent}", st); y += 28f;
                if (GUI.Button(new Rect(x, y, 200f, 24f), rc.Running ? "stop it (as if free)" : "start it (as if found)")) { if (rc.Running) rc.End(); else rc.Begin(slp, rig.Host.Player.transform.position); } y += 28f;
                rc.settings.speed = Mathf.Round(Row(ref y, x, w, "assault speed (1 = the table)", rc.settings.speed, 0.5f, 2f, "0.00") * 20f) / 20f;
                rc.settings.size = Mathf.Round(Row(ref y, x, w, "assault size (1 = the table)", rc.settings.size, 0.25f, 2f, "0.00") * 20f) / 20f;
            }
            S.wave.x = Mathf.Round(Row(ref y, x, w, "wave at the start", S.wave.x, 1f, 30f, "0"));
            S.wave.y = Mathf.Round(Row(ref y, x, w, "wave at the end", S.wave.y, 2f, 80f, "0"));
            S.thawS = Mathf.Round(Row(ref y, x, w, "thaw length, s", S.thawS, 60f, 600f, "0") / 10f) * 10f;
            S.maxAlive = Mathf.RoundToInt(Row(ref y, x, w, "most alive at once", S.maxAlive, 20f, 200f, "0"));
            S.breakersMax = Mathf.RoundToInt(Row(ref y, x, w, "wall breakers at once", S.breakersMax, 0f, 4f, "0"));
            S.breakerFrom = Mathf.Round(Row(ref y, x, w, "breakers come from thaw", S.breakerFrom, 0f, 1f, "0.00") * 20f) / 20f;
            var rg = SwarmRig.I; if (rg)
            {
                rg.settings.fanShare = Mathf.Round(Row(ref y, x, w, "fan-out (0 = one file)", rg.settings.fanShare, 0f, 1f, "0.00") * 20f) / 20f;
                var du = rg.GetComponent<SwarmDust>(); if (du) du.settings.amount = Mathf.Round(Row(ref y, x, w, "kicked-up snow", du.settings.amount, 0f, 3f, "0.0") * 10f) / 10f;
                var lf = rg.GetComponent<SwarmLife>(); if (lf) lf.settings.farVol = Mathf.Round(Row(ref y, x, w, "far legs sound", lf.settings.farVol, 0f, 1.5f, "0.00") * 20f) / 20f;
                if (lf) lf.settings.reachM = Mathf.Round(Row(ref y, x, w, "go for you within, m", lf.settings.reachM, 0f, 80f, "0"));
                rg.settings.hp = Mathf.Round(Row(ref y, x, w, "body health (gun 10, axe 30)", rg.settings.hp, 5f, 60f, "0"));
                if (lf) lf.settings.reachHoldS = Mathf.Round(Row(ref y, x, w, "keep on you after, s", lf.settings.reachHoldS, 0f, 10f, "0.0") * 2f) / 2f;
                // SWARM-5: the tickets, the size and the speed
                // FIRST-RAID-1b (Lead 12-20): the levers on how long they are under his fire before they reach him: their run speed
                // (x his walk) and how far out the waves start (the sleeper's spawn ring)
                { float c = (rg.settings.walkShare.x + rg.settings.walkShare.y) * 0.5f, c2 = Mathf.Round(Row(ref y, x, w, $"run speed x his walk ({rg.settings.speedMs.x:0.0}-{rg.settings.speedMs.y:0.0} m/s)", c, 0.5f, 2.5f, "0.00") * 20f) / 20f;
                  if (Mathf.Abs(c2 - c) > 1e-4f) { float hw = (rg.settings.walkShare.y - rg.settings.walkShare.x) * 0.5f; rg.settings.walkShare = new Vector2(c2 - hw, c2 + hw); if (rg.WalkMs > 0f) rg.settings.speedMs = rg.WalkMs * rg.settings.walkShare; } }
                { float n0 = S.spawnM.x, n1 = Mathf.Round(Row(ref y, x, w, "waves start this far out, m", n0, 15f, 80f, "0")); if (n1 != n0) { float span = S.spawnM.y - S.spawnM.x; S.spawnM = new Vector2(n1, n1 + span); } }
                // BOX-1: the ammo box (comes full; refills his spares a magazine a beat while he stands by it)
                if (!grid) grid = FindAnyObjectByType<GE.Survival.Loop.Grid.GridBuild>();
                if (grid) { grid.boxFullMags = Mathf.RoundToInt(Row(ref y, x, w, "magazines in a new ammo box", grid.boxFullMags, 0f, 30f, "0"));
                            grid.boxBeatS = Mathf.Round(Row(ref y, x, w, "ammo box: one magazine every, s", grid.boxBeatS, 0.1f, 2f, "0.00") * 20f) / 20f; }
                // PULSE-1 (director 12-20): the last pulse (thaw complete) is a blast: kill ring, push ring, thrown, down
                S.lastBlast = GUI.Toggle(new Rect(x, y, w, 24f), S.lastBlast, "  last pulse blast (off = no blast, as before)", st); y += 28f;
                S.blastKillM = Mathf.Round(Row(ref y, x, w, "blast kills within, m", S.blastKillM, 0f, 30f, "0.0") * 2f) / 2f;
                S.blastPushM = Mathf.Max(S.blastKillM, Mathf.Round(Row(ref y, x, w, "blast throws back out to, m", S.blastPushM, 0f, 40f, "0.0") * 2f) / 2f);
                S.blastThrowM = Mathf.Round(Row(ref y, x, w, "thrown, m", S.blastThrowM, 0f, 20f, "0.0") * 2f) / 2f;
                S.blastDownS = Mathf.Round(Row(ref y, x, w, "blast stun (thrown ones + breaker), s", S.blastDownS, 0f, 8f, "0.0") * 4f) / 4f;
                S.blastQuietS = Mathf.Round(Row(ref y, x, w, "quiet after the blast (no pulse, no wave), s", S.blastQuietS, 0f, 60f, "0"));
                // FIRST-RAID-1b: the sound switches (Sound's clips, SND-RAID-1)
                SwarmSleeper.BoomAlt = GUI.Toggle(new Rect(x, y, w, 24f), SwarmSleeper.BoomAlt, "  blast boom: the other boom (02; off = 01, the deeper)", st); y += 28f;
                LoopGun.HeavyShot = GUI.Toggle(new Rect(x, y, w, 24f), LoopGun.HeavyShot, "  rifle: the heavy shot (off = the old thin shot)", st); y += 28f;
                SwarmSleeper.WaveHorn = GUI.Toggle(new Rect(x, y, w, 24f), SwarmSleeper.WaveHorn, "  wave cue: the horn (off = the legs)", st); y += 28f;
                if (lf) lf.settings.huntTickets = Mathf.RoundToInt(Row(ref y, x, w, $"hunt tickets ({lf.Hunters} on you)", lf.settings.huntTickets, 0f, 80f, "0"));
                if (lf) lf.settings.refillS = Mathf.Round(Row(ref y, x, w, "hunt ticket refill, s", lf.settings.refillS, 0f, 6f, "0.0") * 4f) / 4f;
                if (lf) lf.settings.biteTickets = Mathf.RoundToInt(Row(ref y, x, w, $"bite tickets ({lf.Biting} biting)", lf.settings.biteTickets, 0f, 20f, "0"));
                if (lf) lf.settings.behindWaitS = Mathf.Round(Row(ref y, x, w, "bite from behind waits, s", lf.settings.behindWaitS, 0f, 5f, "0.0") * 4f) / 4f;
                if (lf) { var L = lf.settings; L.fireW = Mathf.Round(Row(ref y, x, w, $"raid the fire share ({lf.RoleCount[0]})", L.fireW, 0f, 1f, "0.00") * 20f) / 20f; L.wallW = Mathf.Round(Row(ref y, x, w, $"gnaw walls share ({lf.RoleCount[1]})", L.wallW, 0f, 1f, "0.00") * 20f) / 20f; L.guardW = Mathf.Round(Row(ref y, x, w, $"guard the site share ({lf.RoleCount[2]})", L.guardW, 0f, 1f, "0.00") * 20f) / 20f; }
                if (lf) lf.settings.keepOutM = Mathf.Round(Row(ref y, x, w, "keep-out round him (only biters inside), m", lf.settings.keepOutM, 0f, 6f, "0.0") * 10f) / 10f;
                rg.settings.climbWallS = Mathf.Round(Row(ref y, x, w, "climb over a low wall, s", rg.settings.climbWallS, 0.3f, 5f, "0.0") * 10f) / 10f;
                rg.settings.climbWallM = Mathf.Round(Row(ref y, x, w, "climb walls up to, m (0 = off: go round or gnaw)", rg.settings.climbWallM, 0f, 3f, "0.0") * 10f) / 10f;
                // PILE-1 (director 12-20): at a wall too high to climb they pile up on each other (off = as before)
                rg.settings.pileOn = GUI.Toggle(new Rect(x, y, w, 24f), rg.settings.pileOn, $"  swarm climbs over each other (off = as before; {rg.Piles} piles, {rg.PileClimbs} over)", st); y += 28f;
                rg.settings.pileLayerN = Mathf.RoundToInt(Row(ref y, x, w, "pile: bodies a layer", rg.settings.pileLayerN, 1f, 8f, "0"));
                rg.settings.pileMaxM = Mathf.Round(Row(ref y, x, w, "pile up to, m", rg.settings.pileMaxM, 0.6f, 4f, "0.0") * 10f) / 10f;
                Overlay = GUI.Toggle(new Rect(x, y, w, 24f), Overlay, "  show H over hunters, B over biters", st); y += 30f;
                rg.settings.size = Mathf.Round(Row(ref y, x, w, "body size x", rg.settings.size, 0.5f, 3f, "0.00") * 20f) / 20f;
                { var sp = rg.settings.speedMs; float mid = (sp.x + sp.y) * 0.5f, half = (sp.y - sp.x) * 0.5f; float nm = Mathf.Round(Row(ref y, x, w, $"body speed, m/s (his walk {rg.WalkMs:0.0})", mid, 0.5f, 8f, "0.0") * 10f) / 10f; if (Mathf.Abs(nm - mid) > 0.01f) { rg.settings.speedMs = new Vector2(nm - half, nm + half); rg.Respeed(); } }
            }
            // MOVE-1 (Lead 12-20): the climb and the dive, and the breaker's crash
            var ma = GE.Survival.Move.MoveAct.I;
            if (ma)
            {
                var M = ma.settings;
                M.diveM = Mathf.Round(Row(ref y, x, w, "dive distance, m", M.diveM, 1f, 6f, "0.0") * 4f) / 4f;
                M.diveStamina = Mathf.Round(Row(ref y, x, w, "dive stamina", M.diveStamina, 0f, 50f, "0"));
                M.getUpS = Mathf.Round(Row(ref y, x, w, "get up, s", M.getUpS, 0.2f, 2.5f, "0.0") * 10f) / 10f;
                M.tapS = Mathf.Round(Row(ref y, x, w, "double tap within, s", M.tapS, 0.15f, 0.8f, "0.00") * 20f) / 20f;
                M.climbS = Mathf.Round(Row(ref y, x, w, "climb time, s", M.climbS, 0.4f, 2.5f, "0.0") * 10f) / 10f;
            }
            SwarmTune.BreakerStunS = Mathf.Round(Row(ref y, x, w, "breaker stunned after a crash, s", SwarmTune.BreakerStunS, 0f, 6f, "0.0") * 2f) / 2f;
            foreach (var b in SwarmBreaker.All) if (b) b.settings.stunS = SwarmTune.BreakerStunS;
            foreach (var o in SwarmSleeper.All) if (o != slp) { var T = o.settings; T.wave = S.wave; T.thawS = S.thawS; T.maxAlive = S.maxAlive; T.breakersMax = S.breakersMax; T.breakerFrom = S.breakerFrom; T.spawnM = S.spawnM; T.lastBlast = S.lastBlast; T.blastKillM = S.blastKillM; T.blastPushM = S.blastPushM; T.blastThrowM = S.blastThrowM; T.blastDownS = S.blastDownS; T.blastQuietS = S.blastQuietS; }
        }
        float Row(ref float y, float x, float w, string name, float v, float min, float max, string fmt)
        {
            GUI.Label(new Rect(x, y, 190f, 24f), name, st); float nv = GUI.HorizontalSlider(new Rect(x + 195f, y + 8f, 170f, 20f), v, min, max);
            GUI.Label(new Rect(x + 375f, y, 60f, 24f), nv.ToString(fmt), st); y += 30f; return nv;
        }
        Vector3 Ahead(float offDeg, float m)
        {
            var cam = rig.Host.Camera ? rig.Host.Camera.transform : rig.Host.Player.transform; var f = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
            if (f.sqrMagnitude < 1e-4f) f = Vector3.forward; f = Quaternion.Euler(0f, offDeg, 0f) * f; return rig.Host.Player.transform.position + f * m;
        }
        public int Send(SwarmRig.Shape s, int n, float offDeg, float m = -1f)
        {
            var at = Ahead(offDeg, m > 0f ? m : sendM); return rig.SpawnGroup(at, rig.Host.Player.transform.position - at, n, s);
        }
        public void Wave() { Send(SwarmRig.Shape.Clump, 10, -25f); Send(SwarmRig.Shape.Clump, 8, 20f, sendM + 10f); Send(SwarmRig.Shape.Clump, 12, 0f, sendM + 22f); Send(SwarmRig.Shape.Line, 9, -8f, sendM + 6f); Send(SwarmRig.Shape.Line, 9, 12f, sendM + 16f); }

        void Walls()
        {
            var g = rig.Host.Ground; var root = new GameObject("wall row (SWARM-1b test)").transform; root.SetParent(transform, false);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.SetColor("_BaseColor", new Color(0.36f, 0.30f, 0.23f)); mat.SetFloat("_Smoothness", 0.1f);
            for (float x = -wallHalfX + 0.5f; x < wallHalfX; x += 1f)
            {
                if (!g.Contains(x, wallZ)) continue; float y = g.SurfaceHeight(x, wallZ);
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = $"wall cell {x:0}"; go.transform.SetParent(root, false);
                go.transform.position = new Vector3(x, y + 0.7f, wallZ); go.transform.localScale = new Vector3(0.96f, 1.4f, 0.3f);
                go.GetComponent<MeshRenderer>().sharedMaterial = mat; go.AddComponent<SwarmWallCell>();
            }
        }

        GUIStyle st, mark;
        void Marks()
        {
            var cam = rig.Host.Camera ? rig.Host.Camera.GetComponent<Camera>() : Camera.main; if (!cam) cam = Camera.main; if (!cam) return;
            if (mark == null) mark = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            float h = (rig.BellyM + rig.BodyM.z) + 0.5f;
            for (int k = 0; k < rig.Count; k++)
            {
                if (!rig.IsAlive(k) || rig.Look[k] == 0) continue; var sp = cam.WorldToScreenPoint(rig.Pos[k] + Vector3.up * h); if (sp.z <= 0f) continue;
                bool b = rig.Look[k] == 2; GUI.color = b ? new Color(1f, 0.35f, 0.2f) : new Color(1f, 0.9f, 0.4f);
                GUI.Label(new Rect(sp.x - 15f, Screen.height - sp.y - 15f, 30f, 30f), b ? "B" : "H", mark);
            }
            GUI.color = Color.white;
        }
        void OnGUI()
        {
            if (!rig) return; if (st == null) st = new GUIStyle(GUI.skin.label) { fontSize = 15 };
            if (Tune) Sliders();
            if (Overlay) Marks();
            // HUD-1 step 2: a test line, not the player's: with H, or with the sliders or the marks up
            if (GE.Survival.Core.OldHud.Off && !GE.Survival.Core.OldHud.Help && !Tune && !Overlay) return;
            string l = $"Alt+1 clump   Alt+2 line   Alt+3 wave   Alt+4 breaker   Alt+T siege sliders   Alt+0 clear      alive {rig.Alive}   killed {rig.Kills}";
            if (life) l += $"   bites {life.Bites}   drags {life.Drags}   scrap {life.ScrapsTaken}";
            GUI.color = new Color(1f, 1f, 1f, 0.75f); GUI.Label(new Rect(16f, Screen.height - 34f, Screen.width - 32f, 26f), l, st); GUI.color = Color.white;
        }
    }

    // one gnawable wall cell for the playground (Coder 2's real walls implement IBreakCell the same way)
    public sealed class SwarmWallCell : MonoBehaviour, IBreakCell, ICapped
    {
        public bool Capped { get; set; } // FALL-1b gate: stands in for a floor on its top (Grid sets it on its own walls)
        public float hp = 30f; float hp0; Bounds b; bool down; Vector3 home; Quaternion rot0; float shakeT = -9f;
        public bool Blocking => !down;
        public Bounds Bounds => b;
        // the collider's bounds lag a just-moved transform until physics syncs
        void OnEnable() { var c = GetComponent<Collider>(); if (c) Physics.SyncTransforms(); b = c ? c.bounds : new Bounds(transform.position, transform.lossyScale); home = transform.position; rot0 = transform.rotation; hp0 = hp; BreakCells.Register(this); }
        void OnDisable() => BreakCells.Unregister(this);
        public void Damage(float d)
        {
            if (down) return; hp -= d; shakeT = Time.time;
            if (hp > 0f) return;
            down = true; var c = GetComponent<Collider>(); if (c) c.enabled = false;
            transform.position = home + Vector3.down * 0.45f; transform.rotation = Quaternion.Euler(75f * (Random.value < 0.5f ? 1f : -1f), Random.Range(-10f, 10f), 0f);
            Sfx.Play("wall_smash_wood", home, 0.9f, Random.Range(0.9f, 1.1f));
            BreakCells.Changed();
        }
        void Update()
        {
            if (down) return; float k = Mathf.Clamp01(1f - (Time.time - shakeT) / 0.15f);
            transform.position = home + (k > 0f ? Random.insideUnitSphere * 0.03f * k : Vector3.zero);
        }
        public float Left => hp0 > 0f ? hp / hp0 : 0f;
        public bool Down => down;
        public void Mend() { if (hp0 <= 0f) return; hp = hp0; if (!down) return; down = false; var c = GetComponent<Collider>(); if (c) c.enabled = true; transform.SetPositionAndRotation(home, rot0); BreakCells.Changed(); } // gates: stand it up again
    }
}
