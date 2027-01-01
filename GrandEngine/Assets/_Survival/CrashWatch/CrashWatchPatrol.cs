using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using GE.Survival.Swarm;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch
{
    // WORLD-CW-17 (director 12-22, via the Lead): a little action on the first night. Behind CrashWatchSettings.patrolOn:
    //   the rifle: he wakes with it and a little ammo (the gun play's own rifle, rifle only, no mods). With the hands empty the rifle
    //     is out; a bar slot picked (the axe, the matches) puts it away and the Loop works as before; the same key again brings it back.
    //   ammo: cases at the Level Designer's five places, a tap of F each.
    //   the patrol: a few plain swarm machines (Coder 4's swarm, by its public calls only) walk in on the LD's route A a short while
    //     after he takes the axe. They head for the strongest crash fire; within reach they go for him. A second group behind its own
    //     switch. Nothing appears late in the evening; at midnight the living ones lose him and walk off.
    //   day two: one thin dead stand he can fell, outside the cleared zone (CW-13a).
    // Nothing here edits Swarm/ or Loop/: every number is a live setting; the balance is the director's.
    [DefaultExecutionOrder(-500)] // before the Loop's inventory reads the number keys
    public sealed partial class CrashWatchPatrol : MonoBehaviour
    {
        public static bool ProbeHold; public bool RockUnder(Vector3 p) => UnderRock(p.x, p.z); // a probe's (SLEEPER-FIX-1)
        public static bool ProbeOff;   // a probe: no CW-17 (the earlier measured nights stay as they were)
        public static CrashWatchPatrol I { get; private set; }
        CrashWatchRig r; CrashWatchSettings S => r.S;
        OneRig one; NightScene ns; WoodFireRig fire; LoopInventory inv; ColdBody cb; WoodAxe axe;
        public SwarmRig Swarm { get; private set; }
        public SwarmLife Life { get; private set; }
        public LoopGun Gun { get; private set; }
        public bool Armed { get; private set; }               // the rifle was handed to him
        public bool RifleOut => Gun && Gun.enabled;
        public float WokeAt { get; private set; }
        public float AxeAtS { get; private set; } = -1f;      // when he took the axe, s after waking
        public float Patrol1AtS { get; private set; } = -1f;  // when the first patrol appeared, s after waking
        public float Patrol2AtS { get; private set; } = -1f;
        public int Spawned { get; private set; }
        public bool Left { get; private set; }
        public Vector3 LastSpawnAt { get; private set; }
        public int PatrolsHeld { get; private set; } bool heldSaid;
        public string Note { get; private set; } = "";
        public sealed class Case { public GameObject Closed, Open; public Transform Root; public Vector3 At; public int Mags; public string Name; public readonly List<(string word, int n)> Left = new List<(string, int)>(); public bool Empty => Left.Count == 0; }
        public readonly List<Case> Cases = new List<Case>();
        public int CasesTaken { get; private set; } public string TailNote { get; private set; } = "";
        public readonly List<WoodAxe.Standing> Stand = new List<WoodAxe.Standing>();
        public Vector3 StandAt { get; private set; }
        public string StandNote { get; private set; } = "";
        float bedVolWas = 0.9f; int routeNow, wp; public int Cues { get; private set; } bool standDone; float standNext; int standTries, standRays; int tookAt = -1; int tookFrame { get => tookAt; set { tookAt = value; LoopInventory.FActedFrame = value; } } System.Func<bool> fPrev; bool fHooked; Material caseMat; float strongT; int dragsWas = -1;

        // the Level Designer's plan (LD-CRASH-3 update 5, plan metres from the wake spot): routes and ammo places
        public static readonly Vector2[][] Routes =
        {
            new[] { new Vector2(53f, 44f), new Vector2(38f, 33f), new Vector2(20f, 14f), new Vector2(9f, 4f) },      // A: past F7 and F6 (update 6)
            new[] { new Vector2(90f, -14f), new Vector2(58f, -6f), new Vector2(36f, 2f), new Vector2(22f, 4f) },     // B: from the east
            new[] { new Vector2(10f, -104f), new Vector2(18f, -80f), new Vector2(18f, -52f), new Vector2(16f, -40f) } // C: up the skid trail (spare)
        };
        // the rig lays its start (first frame, a restart, a new seed): mine goes over it
        public static void Lay(CrashWatchRig rig)
        {
            var p = rig.GetComponent<CrashWatchPatrol>();
            bool want = rig.S.patrolOn && !ProbeOff && rig.CrashLaid;
            if (!want) { if (p) { p.Clear(); Destroy(p); } return; }
            if (!p) p = rig.gameObject.AddComponent<CrashWatchPatrol>();
            p.r = rig; p.Begin();
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        float G(float x, float z) => r.T.Ground != null && r.T.Ground.Contains(x, z) ? r.T.Ground.SurfaceHeight(x, z) : r.T.Gen.Height(x, z);
        public Vector3 Ld(Vector2 p) => r.Ld(p); public bool LdOk => r && r.LdOk; public float LdFitWorstM => r ? r.LdFitWorstM : 0f; public string LdFitNote => r ? r.LdFitNote : "";

        void Begin()
        {
            Clear(); I = this; WokeAt = Time.time; AxeAtS = Patrol1AtS = Patrol2AtS = -1f; PatrolsHeld = 0; heldSaid = false; Spawned = 0; Left = false; visitNext = 1; visitFirstH = -1f; leaveAtH = Evening(S.patrolLeaveHour); Visits = 0; standDone = false; standTries = 0; standNext = 0f; Note = ""; OwnBegin(); SearchBegin();
            one = FindAnyObjectByType<OneRig>(); ns = FindAnyObjectByType<NightScene>(); fire = FindAnyObjectByType<WoodFireRig>(); inv = FindAnyObjectByType<LoopInventory>(); cb = FindAnyObjectByType<ColdBody>(); axe = FindAnyObjectByType<WoodAxe>();
            if (!fHooked) { fHooked = true; fPrev = LoopInventory.FClaimed; LoopInventory.FClaimed = () => (fPrev != null && fPrev()) || !GE.Survival.Core.FPick.On && (CaseInReach() != null || RifleInReach() || tookFrame == Time.frameCount); }
            GE.Survival.Core.FPick.Register(this, Offers); GE.Survival.Core.FPick.Lays["rifle"] = LayRifle; GE.Survival.Core.FPick.Lays["ammo_case"] = LayCase; GE.Survival.Core.FPick.Lays["sleepers_box"] = LayBox; // LOOK-AT-1
            if (!LoopInventory.CrossHas.Contains(OnCross)) LoopInventory.CrossHas.Add(OnCross); if (!LoopInventory.HoldAnswers.Contains(BoxGives)) LoopInventory.HoldAnswers.Add(BoxGives);
            LayCases();
            Debug.Log($"CW-17 patrol: on; {Cases.Count} ammo cases; the first patrol {S.patrolAfterAxeS:0} s after the axe or {S.patrolAfterWakeS:0} s after waking; the second group {(S.patrol2On ? $"at {S.patrol2Hour:0.0}" : "off")}");
        }

        void Clear()
        {
            if (Swarm) { Swarm.Clear(); Destroy(Swarm.gameObject); } Swarm = null; Life = null;
            foreach (var c in Cases) if (c.Root) Destroy(c.Root.gameObject); Cases.Clear(); CasesTaken = 0; foreach (var b in Boxes) if (b.Root) Destroy(b.Root.gameObject); Boxes.Clear(); BoxBeats = BoxDryClicks = 0; if (rifleLie) Destroy(rifleLie.gameObject); rifleLie = null;
            Stand.Clear(); StandNote = "";
        }
        void OnDestroy()
        {
            if (throughOn && thN > 0) Debug.Log("CW through TOTAL: " + ThroughNote);
            if (fHooked) { LoopInventory.FClaimed = fPrev; fHooked = false; } LoopInventory.CrossHas.Remove(OnCross); LoopInventory.HoldAnswers.Remove(BoxGives);
            if (Gun) { if (Gun.Held) Gun.Held.gameObject.SetActive(false); Destroy(Gun); LoopGun.RifleOnly = false; }
            if (Swarm) Destroy(Swarm.gameObject);
            foreach (var c in Cases) if (c.Root) Destroy(c.Root.gameObject); foreach (var b in Boxes) if (b.Root) Destroy(b.Root.gameObject);
            if (I == this) I = null;
        }

        // ---------------- ammo cases ----------------
        void LayCases()
        {
            if (!LdOk) { Note = "the plan's fire points are missing: no ammo cases laid"; return; }
            if (!caseMat) { var sh = Shader.Find("Universal Render Pipeline/Lit"); caseMat = new Material(sh) { name = "Ammo case (grey-box)", color = new Color(0.33f, 0.36f, 0.24f) }; }
            if (CrashFinds.Active(r)) return; // WRECK-FINDS-1: the cases are rows of crash_finds
            if (S.finds != null) foreach (var row in S.finds)
            {
                if (row == null || row.model != CrashWatchSettings.FindModel.AmmoCase) continue; var at = row.at; string name = row.name;
                var p = Ld(at);
                // the tail: the laid model's own tail marker (the plan's tail lies farther out than this model's)
                if (name == "the tail" && r.CrashRoot) { Transform mk = null; foreach (var t in r.CrashRoot.GetComponentsInChildren<Transform>(true)) if (t.name == "PT_Loot_Tail") mk = t; if (mk) { float off = Flat(mk.position - p).magnitude; p = mk.position; p.y = G(p.x, p.z); TailNote = $"the tail case lies at the model's own tail marker, {off:0} m from the plan's tail place"; } }
                float Deep(Vector3 q) => r.T.Ground != null && r.T.Ground.Contains(q.x, q.z) ? r.T.Ground.SurfaceHeight(q.x, q.z) - r.T.Gen.Height(q.x, q.z) : 0f;
                if (Deep(p) > 1f) { bool found = false; for (float m = 2f; m <= 14f && !found; m += 2f) for (int a = 0; a < 12 && !found; a++) { var q = p + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * m; if (Deep(q) <= 1f) { q.y = G(q.x, q.z); Debug.Log($"CW-17 ammo case ({name}): the plan's place lies in {Deep(p):0.0} m of snow; laid {m:0} m aside"); p = q; found = true; } } }
                float y = p.y;
                // inside the hull the case sits on the floor, not under it
                if (Physics.Raycast(new Vector3(p.x, p.y + 1.5f, p.z), Vector3.down, out var hit, 1.6f, ~0, QueryTriggerInteraction.Ignore) && hit.point.y > y) y = hit.point.y;
                AddCase(name, new Vector3(p.x, y, p.z), (at.x * 37f + at.y * 11f) % 360f, row.holds);
            }
        }
        /// <summary>one ammo case on the ground</summary>
        public void AddCase(string name, Vector3 place, float yaw, string holds)
        {
                if (!caseMat) { var sh = Shader.Find("Universal Render Pipeline/Lit"); caseMat = new Material(sh) { name = "Ammo case (grey-box)", color = new Color(0.33f, 0.36f, 0.24f) }; }
                var root = new GameObject($"Ammo case ({name})").transform; root.SetPositionAndRotation(place, Quaternion.Euler(0f, yaw, 0f));
                var c = new Case { Root = root, At = root.position + Vector3.up * 0.14f, Name = name }; c.Left.AddRange(CrashWatchSearch.Parse(holds)); foreach (var x in c.Left) if (x.word == "magazine" || x.word == "magazines") c.Mags += x.n;
                c.Closed = Prop("CF_AmmoCase_Closed", root); c.Open = Prop("CF_AmmoCase_Open", root); if (c.Open) c.Open.SetActive(false);
                Cases.Add(c);
        }
        // Art's grey-box (CrashField v01_grey, approved 12-22), in the grey-box material
        GameObject Prop(string res, Transform parent)
        {
            var src = Resources.Load<GameObject>("CrashWatch/" + res); if (!src) { Debug.LogError("CW-17: model missing: " + res); return null; }
            var go = Instantiate(src, parent, false); go.name = res; foreach (var mr in go.GetComponentsInChildren<Renderer>(true)) mr.sharedMaterial = caseMat; foreach (var col in go.GetComponentsInChildren<Collider>(true)) Destroy(col);
            return go;
        }
        // SLEEPER-FIX-1 (director 12-24: "Yes, ammo box at the sleeper"): one ammo box beside each sleeper's ice block, as the box of the raid he called fun
        // (tag first-raid-fun-12-20, Loop/Grid/GridBuild BOX-1). The three values are that box's own, copied, not new: it comes FULL with 10 rifle magazines (boxFullMags),
        // standing within 1.4 m (boxTakeM) tops his spares up one magazine every 0.4 s (boxBeatS) while he is below the most he carries; empty it gives nothing and clicks dry.
        // Not copied: that box is one he builds on his own floor from 2 sticks. This one stands there from the start. Live switch SleeperBoxOn, ON
        public static bool SleeperBoxOn = true; public static Color BoxGlow = new Color(0.25f, 0.85f, 0.8f); public static float BoxGlowIntensity = 1.2f, BoxGlowRangeM = 3.5f; public static int BoxFullMags => CrashWatchRig.I && CrashWatchRig.I.S ? CrashWatchRig.I.S.sleeperBoxMags : 10; public const float BoxTakeM = 1.4f, BoxBeatS = 0.4f;
        public sealed class SleeperBox { public SwarmSleeper By; public Transform Root; public GameObject Closed, Open; public int Rifle, ByF; /* LOOK-AT-1: presses and beats of F on it */ public bool In, Seated, Full, Laid; /* laid by the check: it has no sleeper */ public float BeatT = -9f; }
        public readonly List<SleeperBox> Boxes = new List<SleeperBox>(); public int BoxBeats { get; private set; } public int BoxDryClicks { get; private set; }
        void SleeperBoxTick()
        {
            for (int i = Boxes.Count - 1; i >= 0; i--) if (!Boxes[i].By && !Boxes[i].Laid || !SleeperBoxOn) { if (Boxes[i].Root) Destroy(Boxes[i].Root.gameObject); Boxes.RemoveAt(i); }
            if (!SleeperBoxOn || !Gun) return;
            foreach (var sl in CrashWatchSleepers.Made)
            {
                if (!sl) continue; bool have = false; foreach (var b in Boxes) if (b.By == sl) have = true; if (have) continue;
                // beside the block: 1 m clear of its right side, level with its middle (the fire spot is in front, 4 m and more from here)
                var p = sl.transform.position + sl.transform.right * (sl.settings.blockM.x * 0.5f + 1f); p.y = G(p.x, p.z);
                if (!caseMat) { var sh = Shader.Find("Universal Render Pipeline/Lit"); caseMat = new Material(sh) { name = "Ammo case (grey-box)", color = new Color(0.33f, 0.36f, 0.24f) }; }
                var root = new GameObject("Ammo box (sleeper)").transform; root.SetPositionAndRotation(p, Quaternion.Euler(0f, sl.transform.eulerAngles.y + 90f, 0f));
                var nb = new SleeperBox { By = sl, Root = root, Rifle = BoxFullMags, Closed = Prop("CF_AmmoCase_Closed", root), Open = Prop("CF_AmmoCase_Open", root) }; if (nb.Open) nb.Open.SetActive(false);
                { var lg = new GameObject("find light (stand-in, teal)"); lg.transform.SetParent(root, false); lg.transform.localPosition = Vector3.up * 0.5f; var li = lg.AddComponent<Light>(); li.type = LightType.Point; li.color = BoxGlow; li.intensity = BoxGlowIntensity; li.range = BoxGlowRangeM; li.shadows = LightShadows.None; } // the Lead 12-25: the same stand-in light other finds will get, a low teal glow, nothing more
                Boxes.Add(nb); Debug.Log($"CW ammo box: at a sleeper, ({p.x:0.0}, {p.z:0.0}), {Flat(p - sl.FireSpot).magnitude:0.0} m from its fire spot, {nb.Rifle} rifle magazines (first-raid-fun-12-20: full {BoxFullMags}, within {BoxTakeM} m, one every {BoxBeatS} s)");
            }
            if (!one || one.Valley == null || !one.Valley.Player) return; var me = one.Valley.Player.transform.position;
            foreach (var b in Boxes)
            {
                if (!b.Seated && r.T.Ground != null && r.T.Ground.Contains(b.Root.position.x, b.Root.position.z)) { var q = b.Root.position; q.y = G(q.x, q.z); b.Root.position = q; b.Seated = true; } // on the snow, once the fine ground lies under it (made far off it stood on the bare ground under the snow: the gate's still showed no box)
                bool at = Flat(b.Root.position - me).magnitude <= BoxTakeM && Mathf.Abs(b.Root.position.y - me.y) < 2.2f;
                if (at)
                {
                    if (!b.In) { b.BeatT = Time.time - BoxBeatS * 0.5f; if (b.Rifle == 0) { BoxDryClicks++; Say("the ammo box is empty"); GE.Survival.Core.Sfx.Play("rifle_empty", b.Root.position + Vector3.up * 0.4f, 0.6f, 0.8f); } }
                    if (b.Rifle > 0 && PackMags < S.spareMagsMax && Time.time - b.BeatT >= BoxBeatS)
                    {
                        b.BeatT = Time.time; int got = AddMags(1, S.spareMagsMax); if (got <= 0 && !b.Full) { b.Full = true; Say("no room in the pack"); }
                        if (got > 0) { b.Rifle -= got; BoxBeats++; Say($"from the box: a rifle magazine ({PackMags} in the pack); it has {b.Rifle} left"); GE.Survival.Core.Sfx.Play("reload_end", b.Root.position + Vector3.up * 0.4f, 0.55f); if (b.Rifle == 0) { if (b.Closed) b.Closed.SetActive(false); if (b.Open) b.Open.SetActive(true); } /* seen: it stands open, empty */ }
                    }
                }
                if (!at) b.Full = false; b.In = at;
            }
        }
        // CORE-F-1b: the crosshair on the case or the box he stands by: F is theirs, not the core's
        bool BoxGives() { if (HoldFTakesMore) foreach (var b in Boxes) if (b.In && b.Rifle > 0) return true; return false; } // BOX-WORD-1: the same boxes HoldFTick takes from
        bool OnCross(Ray ray, float pad)
        {
            var c = CaseInReach(); if (c != null && LoopInventory.Passes(ray, c.At + Vector3.up * 0.15f, 0.25f + pad)) return true;
            if (HoldFTakesMore) foreach (var b in Boxes) if (b.In && b.Rifle > 0 && b.Root && LoopInventory.Passes(ray, b.Root.position + Vector3.up * 0.2f, 0.3f + pad)) return true;
            return false;
        }
        public Case CaseInReach()
        {
            if (!one || one.Valley == null || !one.Valley.Player || CrashWatchDeath.Down) return null;
            var me = one.Valley.Player.transform.position; Case best = null; float bd = S.ammoReachM;
            foreach (var c in Cases) { if (c.Empty) continue; float d = Flat(c.At - me).magnitude; if (d <= bd && Mathf.Abs(c.At.y - me.y) < 2.2f) { bd = d; best = c; } }
            return best;
        }
        public bool TakeCase(Case c)
        {
            if (c == null || c.Empty) return false;
            GE.Survival.Core.WillAct.Did(GE.Survival.Core.WillAct.Key.F, this, c); tookFrame = Time.frameCount; string got = CrashWatchSearch.Give(c.Left, inv, Gun, out int n); c.Mags = 0; foreach (var x in c.Left) if (x.word == "magazine" || x.word == "magazines") c.Mags += x.n;
            if (n <= 0) { Say(c.Mags > 0 && PackMags >= S.spareMagsMax ? $"{PackMags} magazines in the pack{(HoldFTakesMore ? ": hold F to take more" : "")}" : "no room in the pack"); return false; }
            CasesTaken++; Say($"took {got} ({PackMags} magazine{(PackMags == 1 ? "" : "s")} in the pack){(c.Empty || (c.Mags > 0 && PackMags >= S.spareMagsMax) ? "" : "; the rest would not fit")}");
            GE.Survival.Core.Sfx.Play("pickup_rustle", c.At, 1f, 1.1f);
            if (c.Empty) { if (c.Closed) c.Closed.SetActive(false); if (c.Open) c.Open.SetActive(true); } // seen: the case stands open, empty
            return true;
        }
        void Say(string s) { if (fire) fire.Say(s, 3f); }

        // ---------------- the rifle and the hands ----------------
        void GunTick()
        {
            if (!inv || inv.Inv == null) { if (!inv) inv = FindAnyObjectByType<LoopInventory>(); return; }
            if (!Gun) { LoopGun.RifleOnly = true; Gun = inv.GetComponent<LoopGun>(); if (!Gun) { Gun = inv.gameObject.AddComponent<LoopGun>(); Gun.makeRange = false; } CrashWatchSheet.Made(Gun); return; }
            if (!Gun.Ready) return;
            if (!Armed)
            {
                bool hull = RifleInHull && CrashWatchRig.PlayOn && !ProbeRifleInHand;
                if (hull && !r.HullNightLaid && !r.HullNightGivenUp && Time.time - WokeAt < 30f) return; // the hull's night is laid a few frames after the crash: the rifle needs his hull place
                if (hull && !r.HullNightLaid) { hull = false; Debug.LogWarning("CW rifle: no hull place was laid: the rifle is in his hands"); }
                Armed = true; LoopGun.RifleOnly = true; Gun.SetFrame(GunFrame.Rifle, true);
                Gun.HandOverRifle(); mirror = -1; if (!Gun.AmmoOn) Gun.SetAmmo(true); StackHook();
                if (hull) { HasRifle = false; LayRifle(); RifleAway(); } else { HasRifle = true; CrashWatchSheet.RifleGiven(Gun, AddMags(S.startSpareMags)); }
                if (HasRifle) Debug.Log($"CW-17 rifle: in his hands{(ProbeRifleInHand ? " (FORCED by a gate: in the game it lies outside at the hull's mouth)" : "")}, {Gun.InMag} in the magazine + {PackMags} magazines in the pack");
            }
            MirrorMags(); HoldFTick();
            AxeHook();
            if (!HasRifle) { if (Gun.enabled) RifleAway(); BodyRifle(false); return; } // it lies in the hull: his hands are empty
            // MODES-1 (play.two_modes): the mode alone says where the rifle is, in his hands or on his back; full arms and the draw time are LoopModes' own
            if (LoopModes.Active)
            {
                if (Gun.enabled && !LoopModes.WeaponOut) RifleAway();
                else if (!Gun.enabled && LoopModes.WeaponOut) { Gun.enabled = true; Gun.SetFrame(GunFrame.Rifle, true); }
                return;
            }
            // the hands: empty = the rifle out; a bar slot picked = the rifle away, the Loop as before
            var kb = Keyboard.current;
            if (Gun.enabled)
            {
                bool digit = false;
                if (kb != null) for (int i = 0; i < Mathf.Min(10, inv.Inv.BarSlots); i++) if (kb[DigitKey(i)].wasPressedThisFrame) digit = true;
                if (digit || inv.Inv.Selected >= 0 || Carrying()) RifleAway(); // the Loop's inventory reads the same key press after me and picks the slot
            }
            else if (inv.Inv.Selected < 0 && !Carrying()) { Gun.enabled = true; Gun.SetFrame(GunFrame.Rifle, true); }
        }
        // The Lead 12-26: with the axe in his hand the rifle's script is off here, and the axe's hit on a machine lived in that script: the axe
        // hurt no enemy in this world. The hit is asked for here, before the wood's own rule: every machine in the gun's own arc (its reach,
        // cone and axe damage, no new numbers) takes it; if there is none, the wood rule runs as before.
        System.Func<Vector3, bool> axeOrig, axeMine; bool axeIn; public int AxeMachineHits { get; private set; }
        void AxeHook()
        {
            var dig = one ? one.Dig : null; if (!dig || !Gun || Gun.enabled) return; // the gun's own hook owns it while the gun is on
            if (axeMine == null) axeMine = AxeOnMachine;
            if (dig.AxeHit != axeMine) { axeOrig = dig.AxeHit; dig.AxeHit = axeMine; }
            if (axeTgtMine == null) axeTgtMine = AxeMachineTarget;
            if (dig.AxeTarget != axeTgtMine) { axeTgtOrig = dig.AxeTarget; dig.AxeTarget = axeTgtMine; }
            // the Checker 12-26: with a machine in the arc and the crosshair on wood out of reach the swing was refused (Dig2Rig asks AxeOtherTarget before 'wood too far'; the gun's script clears its own when it goes off)
            if (axeOtherMine == null) axeOtherMine = () => AxeArc(out _, out _).Count > 0;
            if (dig.AxeOtherTarget != axeOtherMine) dig.AxeOtherTarget = axeOtherMine; // without a target the swing never reaches the hit (Dig2Rig.Strike: 'nothing in reach')
        }
        System.Func<bool> axeOtherMine;
        System.Func<Vector3?> axeTgtOrig, axeTgtMine; readonly List<LoopGun.Tgt> axeArc = new List<LoopGun.Tgt>();
        // the machines in the axe's arc now (the gun's own reach and cone), nearest first; empty when the axe is not in his hand
        List<LoopGun.Tgt> AxeArc(out Vector3 chest, out Vector3 f)
        {
            axeArc.Clear(); chest = f = Vector3.zero; var cam = Camera.main; int s = inv && inv.Inv != null ? inv.Inv.Selected : -1;
            if (!(Gun && !Gun.enabled && cam && one && one.Valley != null && one.Valley.Player && s >= 0 && s < inv.Inv.Size && inv.Inv.Slots[s].Id == "axe")) return axeArc;
            var me = one.Valley.Player.transform.position; f = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized; chest = me + Vector3.up * 1.1f;
            foreach (var d in Gun.TargetsNear(me + Vector3.up * 0.8f, Gun.axeReachM + 1f))
            {
                var to = d.Flat - new Vector3(me.x, 0f, me.z); float m = to.magnitude; if (m > Gun.axeReachM || m < 1e-3f || Vector3.Angle(f, to) > Gun.axeConeDeg * 0.5f) continue;
                axeArc.Add(d);
            }
            var flat = new Vector3(me.x, 0f, me.z); axeArc.Sort((a, b) => (a.Flat - flat).sqrMagnitude.CompareTo((b.Flat - flat).sqrMagnitude));
            return axeArc;
        }
        Vector3? AxeMachineTarget() { var arc = AxeArc(out _, out _); if (arc.Count > 0) return arc[0].Centre; return axeTgtOrig != null && axeTgtOrig != axeTgtMine ? axeTgtOrig() : null; }
        public int AxeBusyNos;
        bool AxeOnMachine(Vector3 at)
        {
            if (axeIn) return false; axeIn = true;
            try
            {
                var arc = AxeArc(out var chest, out var f); int n = 0;
                if (GE.Survival.Move.MoveAct.Busy) { AxeBusyNos++; return true; } // the Checker + the Lead 12-26: a strike that comes due while he dives or is down is swallowed, wood or machine, as the gun's script does (LoopGun.AxeHit)
                foreach (var d in new List<LoopGun.Tgt>(arc)) { var p = d.Centre - (d.Centre - chest).normalized * 0.25f; d.H.Hit(Gun.axeDmg, p, false); n++; }
                if (n > 0) { AxeMachineHits += n; LoopCraft.ExtraStrikes++; GE.Survival.Core.Sfx.Play("bullet_hit_metal", chest + f, 0.5f); Debug.Log($"CW axe: the swing landed on {n} machine{(n == 1 ? "" : "s")} ({Gun.axeDmg:0} each, reach {Gun.axeReachM:0.0} m, cone {Gun.axeConeDeg:0} degrees: the gun's own numbers)"); return true; }
                return axeOrig != null && axeOrig != axeMine && axeOrig(at);
            }
            finally { axeIn = false; }
        }
        bool carry; float carryT = -9f;
        // wood in his arms: the rifle is on his back until he sets it down
        bool Carrying() { if (Time.time - carryT < 0.2f) return carry; carryT = Time.time; carry = false; if (fire && fire.W != null) foreach (var p in fire.W.Pieces) if (p != null && (p.Held || p.Carried)) { carry = true; break; } return carry; }
        void RifleAway() { var held = Gun.Held; Gun.enabled = false; if (held) held.gameObject.SetActive(false); }
        static Key DigitKey(int i) => i == 9 ? Key.Digit0 : Key.Digit1 + i;
        public void ProbeHands(bool rifle) { if (!Gun || !Gun.Ready) return; if (rifle) { inv.Inv.Selected = -1; Gun.enabled = true; Gun.SetFrame(GunFrame.Rifle, true); } else if (Gun.enabled) RifleAway(); }

        // ---------------- the patrol ----------------
        int visitNext = 1; float visitFirstH = -1f, leaveAtH = 24f; public int Visits { get; private set; } // PLAY-FIX-6 (4): the night's visits
        static float Evening(float hour) => hour < 12f ? hour + 24f : hour; // 19:00..07:00 as 19..31
        float hpWas, biteHurtWas, biteEveryWas, reachWas, bedFullWas, farFullWas, bedNearWas; int huntWas, biteTicketsWas; public bool Aside { get; private set; } public int Asides { get; private set; } public int SiteOuts { get; private set; } public int SiteBacks { get; private set; }
        // SLEEPER-1 (Lead 12-24): one swarm rig in the crash world, shared with the sleepers' raid. While a raid is on the patrol steps
        // aside: no steering, no patrol numbers on the machines, no new patrol. The raid runs on the swarm's own numbers with the 20 Dec
        // first-raid health and tickets; the patrol's numbers come back when the raid is over
        public bool EnsureSwarm() { if (!Swarm) { if (r == null || r.T == null || !r.T.Ready) return false; MakeSwarm(); } return Swarm; }
        public float RaidBiteHurt => Aside || !Life || hpWas <= 0f /* not remembered yet: it is being made */ ? (Life ? Life.settings.biteHurt : 0f) : biteHurtWas; public float RaidBiteEveryS => Aside || !Life || hpWas <= 0f ? (Life ? Life.settings.biteEveryS : 0f) : biteEveryWas; // SHEET-LOAD-1 read-outs: the raid's bite, also while the patrol's is on
        // ONE-WORLD-1 mend 9 (the Lead 12-27): the ones alive at midnight were sent to a point beyond the swarm's map (a window round the site). The flow
        // puts such a target into the nearest map cell, so each walked to the map's edge and stood there, blind, for the rest of the night. Now a body that
        // was alive at the walk-off (marked then, and only those: never one made later, never one of a raid) is taken out of the world (SwarmRig.Remove:
        // no body, no scrap, no kill) once it is at the map's edge, off the map, or has stood for some seconds, and only while he cannot see it: outside
        // his camera's view, or so far that the fog hides it. One he can see stays where it is until he cannot. OWED to the swarm's owner: bodies that
        // walk on outside the window (then this is not needed).
        public static bool ProbeKeepWalkedOff;            // a gate: the code as it was (they stand)
        public int WalkedOut { get; private set; }        // read-outs (gates)
        public bool IsWalkedOff(int k) => k >= 0 && k < walked.Length && walked[k];
        readonly bool[] walked = new bool[SwarmRig.Max]; readonly Vector3[] walkedBorn = new Vector3[SwarmRig.Max]; readonly float[] stoodS = new float[SwarmRig.Max];
        const float WalkedEdgeM = 3f, WalkedFogGone = 0.98f, WalkedViewPad = 0.1f;
        void UnmarkWalkedOff() { for (int k = 0; k < walked.Length; k++) if (walked[k]) { walked[k] = false; if (Swarm && k < Swarm.Count && Swarm.IsAlive(k) && !Swarm.FromRaid[k] && Swarm.Born[k] == walkedBorn[k]) { Swarm.Leaving[k] = false; Swarm.HasRunTo[k] = 0; } } }
        void MarkWalkedOff() { UnmarkWalkedOff(); for (int k = 0; k < Swarm.Count; k++) if (Swarm.IsAlive(k) && !Swarm.FromRaid[k]) { walked[k] = true; walkedBorn[k] = Swarm.Born[k]; stoodS[k] = 0f; } }
        // can he see a body at p right now? In the camera's view (with a margin) and not hidden by the fog at that distance. Ground or rock in between is not asked: then it counts as seen (the careful side)
        public bool SeesAt(Vector3 p)
        {
            var cam = Camera.main; if (!cam) return false; var q = p + Vector3.up * 0.6f; float d = (q - cam.transform.position).magnitude;
            if (r && r.FogShare(d) >= WalkedFogGone) return false; if (d > cam.farClipPlane) return false;
            var v = cam.WorldToViewportPoint(q); return v.z > 0f && v.x > -WalkedViewPad && v.x < 1f + WalkedViewPad && v.y > -WalkedViewPad && v.y < 1f + WalkedViewPad;
        }
        public bool AtMapEdge(Vector3 p) { float half = Swarm.settings.windowM * 0.5f - WalkedEdgeM; return !Swarm.InWindowPub(p) || Mathf.Abs(p.x - Swarm.Site.x) > half || Mathf.Abs(p.z - Swarm.Site.z) > half; }
        // mend 9b (the Lead 12-27): the same rule as the raid's machines that leave (SwarmLeave). A walked-off one walks AWAY from him, on past the map's edge
        // (the swarm's own way for one that leaves: its own point, straight at it), and is taken out only when it is WalkedGoneM from him and not in his picture, or WalkedFarM away.
        const float WalkedGoneM = 40f, WalkedFarM = 150f;
        readonly float[] stepT = new float[SwarmRig.Max], sideT = new float[SwarmRig.Max]; readonly Vector3[] stepAt = new Vector3[SwarmRig.Max], sideDir = new Vector3[SwarmRig.Max];
        public bool InPicture(Vector3 p) { var cam = Camera.main; if (!cam) return false; var v = cam.WorldToViewportPoint(p + Vector3.up * 0.6f); return v.z > 0f && v.x > -WalkedViewPad && v.x < 1f + WalkedViewPad && v.y > -WalkedViewPad && v.y < 1f + WalkedViewPad; }
        void GoneTick()
        {
            if (ProbeKeepWalkedOff || !Swarm || Swarm.Alive == 0 || Swarm.Host == null || !Swarm.Host.Player) return;
            var me = Swarm.Host.Player.transform.position; float now = Time.time;
            for (int k = 0; k < Swarm.Count; k++)
            {
                if (!walked[k]) continue;
                if (!Swarm.IsAlive(k) || Swarm.FromRaid[k] || Swarm.Born[k] != walkedBorn[k]) { walked[k] = false; continue; } // dead, or the place was given to a new body
                var p = Swarm.Pos[k]; var away = Flat(p - me); float d = away.magnitude; away = d > 0.05f ? away / d : Vector3.forward;
                if (d >= WalkedFarM || (d >= WalkedGoneM && !InPicture(p))) { walked[k] = false; Swarm.Leaving[k] = false; Swarm.HasRunTo[k] = 0; Swarm.Remove(k); WalkedOut++; continue; }
                if (!Swarm.Leaving[k]) { Swarm.Leaving[k] = true; stepT[k] = now; stepAt[k] = p; sideT[k] = 0f; }
                if (now - stepT[k] > 1.5f)
                {   // no way on (a rock, a bank): round to the side for a while, as the raid's leavers do
                    if (Flat(p - stepAt[k]).magnitude < 0.6f && now >= sideT[k]) { sideT[k] = now + 3f; sideDir[k] = Quaternion.Euler(0f, (Random.value < 0.5f ? -1f : 1f) * Random.Range(60f, 120f), 0f) * away; }
                    stepT[k] = now; stepAt[k] = p;
                }
                Swarm.RunTo[k] = p + (now < sideT[k] ? sideDir[k] * 10f : away * 30f); Swarm.HasRunTo[k] = 1;
            }
        }
        void StepAside(bool on)
        {
            if (on == Aside) return; Aside = on; if (!Swarm) return; if (on) { OwnRelease(); if (SearchOn) { hunt = Hunt.Out; LampsOff(); } }
            if (on)
            {
                Asides++; Swarm.settings.hp = Mathf.Max(1f, S.raidHp); Life.settings.huntTickets = S.raidHuntTickets; Life.settings.biteTickets = S.raidBiteTickets;
                Life.settings.biteHurt = biteHurtWas; Life.settings.biteEveryS = biteEveryWas; Life.settings.reachM = reachWas; Life.settings.dragsMax = dragsWas; Life.settings.bedFullAt = bedFullWas; Life.settings.farFullAt = farFullWas; Life.settings.bedNearM = bedNearWas; Life.settings.bedVol = bedVolWas;
                var lit = CrashWatchSleepers.Lit(); if (lit) lit.Arm(); // the swarm's map and goal: the sleeper's (its own claim at the start was taken back, below)
                CrashWatchSheet.Again(Life); Life.Lost = false; UnmarkWalkedOff(); Debug.Log($"CW-17 patrol steps aside: a raid is on ({Swarm.Alive} alive; body health {Swarm.settings.hp:0}, bite {Life.settings.biteHurt:0}, fire role {(Life.settings.dragsMax > 0 ? "on" : "off")})");
            }
            else { Swarm.settings.hp = hpWas; Life.settings.huntTickets = huntWas; Life.settings.biteTickets = biteTicketsWas; Swarm.FollowPlayer = false; Debug.Log($"CW-17 patrol is back: the raid is over ({Swarm.Alive} alive)"); }
        }
        // SLEEPER-FIX-1 (director 12-24: a machine came out through the rock he sat behind): the cover rocks are closed ground on the swarm's map, so the
        // flow leads round them and no body steps in. A cell is closed when its middle or one of four points 0.45 m off it lies under a rock's own shape, 0.5 m or more over the ground.
        // The rocks are laid after the swarm is made: the map is read again once when their number changes (RocksOnMap)
        public static bool RocksBlock = true; public int RocksOnMap { get; private set; } = -1; public int RockCellsAsked { get; private set; }
        readonly System.Collections.Generic.List<Collider> rockCols = new System.Collections.Generic.List<Collider>();
        bool UnderRock(float x, float z)
        {
            float gy = G(x, z);
            for (int i = 0; i < rockCols.Count; i++)
            {
                var c = rockCols[i]; if (!c) continue; var b = c.bounds; if (x < b.min.x || x > b.max.x || z < b.min.z || z > b.max.z) continue;
                if (c.Raycast(new Ray(new Vector3(x, b.max.y + 1f, z), Vector3.down), out var h, b.size.y + 2f) && h.point.y > gy + 0.5f) return true;
            }
            return false;
        }
        // HULL-SOLID-1 (the director 12-28: "it walk through the hull wall"): the wreck's steel is closed ground on the swarm's map, so the way leads round it and no body steps in.
        // A cell is closed when a still solid of the crash model (hull, wing, engine, debris, a snow plug; never a drift bank he walks over) lies in a machine's body band over
        // the ground there: a box 0.9 m square, from 0.35 to 0.95 m over the ground the machines walk on. The solids are counted every 5 s; when their number changes the map is read again
        public static bool WreckBlocks = true; public int WreckOnMap { get; private set; } = -1; public int WreckCellsClosed { get; private set; } static readonly bool banksAll = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwBanksAll") >= 0; /* probe only: every bank closed, none left open by the hull fire */ static readonly bool noGround = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwNoGround") >= 0; float wreckT, groundSaidT, nearHim = 999f; int bitesSaid; ColdBody cbH; Bounds wreckAll; static readonly Collider[] wreckHits = new Collider[16]; readonly Dictionary<string, int> wreckBy = new Dictionary<string, int>();
        // the Lead 12-28: machines must always have a way to him, so a bank within bankOpenNearHullM of the hull fire stays open to them (closing those shut his place by the hull fire: 0 bites in a whole night)
        bool BankOpen(Collider c) => CrashWatchRig.WalkBank(c) && (!BanksBlock || (r.HullNightLaid && Mathf.Sqrt(c.bounds.SqrDistance(r.HullFireAt)) < (banksAll ? 0f : S.bankOpenNearHullM)));
        bool BanksBlock => Swarm && Swarm.settings.groundRules; // ENEMY-GROUND-1: a drift bank or berm that stands in a machine's body band is closed to them too (they go round; he walks over)
        // the Lead 12-29 (the office's find: a machine stood 75 s at a wing piece, open on the map and shut to the body): the map and the body rule read ONE height band over the ground, the body's.
        // In the rebuild only: today's wreck keeps its two bands (his ruling).
        public const float BodyLoM = 0.20f, BodyHiM = 1.15f, BodyRoundM = 0.25f; public static bool ProbeOldBand; bool OneBand => r.Lay != null && !ProbeOldBand;
        bool WreckAt(float x, float z)
        {
            if (!WreckBlocks || WreckOnMap <= 0 || !r.CrashRoot || x < wreckAll.min.x || x > wreckAll.max.x || z < wreckAll.min.z || z > wreckAll.max.z) return false;
            bool one1 = OneBand; float gy = one1 ? Mathf.Max(G(x, z), r.FloorTop(x, z)) : G(x, z), lo = one1 ? BodyLoM : 0.35f, hi = one1 ? BodyHiM : 0.95f; int n = Physics.OverlapBoxNonAlloc(new Vector3(x, gy + (lo + hi) * 0.5f, z), new Vector3(0.45f, (hi - lo) * 0.5f, 0.45f), wreckHits, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) { var c = wreckHits[i]; if (!c || !c.transform.IsChildOf(r.CrashRoot) || BankOpen(c) || c.name == "HULL_floor_fill" || IsTrunk(c)) continue; if (quiet) return true; WreckCellsClosed++; wreckBy[c.name] = wreckBy.TryGetValue(c.name, out int k) ? k + 1 : 1; return true; }
            if (trunks.Count > 0 && TrunkInBox(new Vector3(x, gy + (lo + hi) * 0.5f, z), new Vector3(0.45f, (hi - lo) * 0.5f, 0.45f))) { if (!quiet) { WreckCellsClosed++; const string e = "(a trunk, still or real)"; wreckBy[e] = wreckBy.TryGetValue(e, out int k) ? k + 1 : 1; } return true; } // TRUNKS-BLOCK-1
            if (one1 && BodyShutInCell(x, z)) { if (!quiet) { WreckCellsClosed++; const string e = "(an edge the body cannot stand at)"; wreckBy[e] = wreckBy.TryGetValue(e, out int k) ? k + 1 : 1; } return true; }
            return false;
        }
        public string BodyNote(Vector3 p) { quiet = true; bool cell = RockAt(p.x, p.z); quiet = false; string s = $"body {(BodyIn(p.x, p.z) ? "INSIDE steel" : "free")}, asked at its own middle the map says {(cell ? "closed" : "open")}; free to"; for (int a = 0; a < 360; a += 45) { var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward * 0.15f; if (!BodyIn(p.x + d.x, p.z + d.z)) s += " " + a; } return s; } // a gate's
        // a cell is open only if the body can stand all over it (its middle, its edges, its corners and between): the one band alone left 20 of 396 machines held at a cell's edge (gate -cwRound, seed 1).
        // One wide look first; the 25 places are asked only next to steel
        bool BodyShutInCell(float x, float z)
        {
            float half = Swarm ? Swarm.settings.flowCellM * 0.5f : 0.5f, w = half + BodyRoundM; int n = Physics.OverlapBoxNonAlloc(new Vector3(x, Mathf.Max(G(x, z), r.FloorTop(x, z)) + 0.7f, z), new Vector3(w, 1.4f, w), wreckHits, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore); bool near = n >= wreckHits.Length;
            for (int i = 0; i < n && !near; i++) near = BodyWall(wreckHits[i]); if (!near && trunks.Count > 0) near = TrunkInBox(new Vector3(x, Mathf.Max(G(x, z), r.FloorTop(x, z)) + 0.7f, z), new Vector3(w, 1.4f, w)); if (!near) return false;
            for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) if (BodyIn(x + i * half * 0.5f, z + j * half * 0.5f)) return true; // a quarter cell apart, so no thin rib fits between two places
            return false;
        }
        // HULL-NIGHT-BUGS-1 B (probe only; -cwThrough): every 0.5 s each living machine's place is tested: is its body (a 15 cm ball at knee and at chest height) inside a solid of the wreck,
        // and is its cell closed ground on its own map. Counted by solid and by what it was doing; a line every 60 s and the totals
        static readonly bool throughOn = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwThrough") >= 0; float throughT, throughSayT; int thN, thSolid, thCell, thBank, thWall, thPlate; float thPlateMost; string thWallFirst = ""; readonly Dictionary<int, Vector3> thLast = new Dictionary<int, Vector3>(); readonly SortedDictionary<string, int> thWallBy = new SortedDictionary<string, int>(); float thSinkDiff, thSinkMost, thDeep;
        readonly SortedDictionary<string, int> thBy = new SortedDictionary<string, int>(), thDoing = new SortedDictionary<string, int>(); readonly Collider[] thHits = new Collider[16]; string thFirst = "";
        public string ThroughNote => $"bites landed {bitesAll}, bites stopped by steel {blockedAll}, different machines that bit him {bitersIn.Count}; the body rule slid a machine along a wall {BodyPushes} times and held its step {BodyHeld} times; " + $"{thN} samples of living machines (each 0.5 s); {thWall} times one CROSSED an upright face of the wreck between two samples (by solid:{ThJ(thWallBy)}){(thWallFirst.Length > 0 ? " first:" + thWallFirst : "")}; {thPlate} samples with a near-flat plate over 5 cm above its feet (its feet IN the plate; at most {thPlateMost * 100f:0} cm); {thSolid} with the body inside a solid of the wreck ({thBank} of them inside a closed snow bank); {thCell} in a cell that is closed on their map; the deepest inside a solid {thDeep * 100f:0} cm; sunk at most {thSinkMost * 100f:0} cm, at most {thSinkDiff * 100f:0.0} cm off what he sinks at the same spot. By solid:{ThJ(thBy)} By what it was doing:{ThJ(thDoing)}{(thFirst.Length > 0 ? " First cases:" + thFirst : "")}";
        static string ThJ(SortedDictionary<string, int> d) { string o = ""; foreach (var kv in d) o += $" {kv.Key} {kv.Value};"; return o.Length > 0 ? o : " none"; }
        // HULL-NIGHT-BUGS-1 (Lead grant 12-28): a machine's body never rests inside a solid of the wreck. Asked by the swarm for each step: from where it stands, to where it would stand.
        // Its chest (a ball 0.25 m, at 0.45 and 0.9 m over its feet) is pushed sideways out of any upright solid of the wreck; if it is still inside, the step is not taken.
        // Banks and floors are not walls here (the map closes banks; it stands ON floors). Nothing about when or whom it attacks
        static readonly Collider[] bodyHits = new Collider[16]; public int BodyPushes { get; private set; } public int BodyHeld { get; private set; }
        // STEEL-PROTECTS (the director 12-28: "No, steel protects"): a bite needs a clear line from the machine to him; a wreck solid or a closed bank between them stops it
        public bool SteelBetween(Vector3 from, Vector3 to)
        {
            if (!r || !r.CrashRoot) return false; if (trunks.Count > 0 && TrunkNear(from + Vector3.up * 0.6f, to + Vector3.up * 1.0f, 0f)) return true; if (!r.InCrashBox(from) && !r.InCrashBox(to)) return false;
            Vector3 a = from + Vector3.up * 0.6f, b = to + Vector3.up * 1.0f; float len = (b - a).magnitude; if (len < 0.05f) return false;
            foreach (var (f, t) in new[] { (a, b), (b, a) }) foreach (var h in Physics.RaycastAll(f, (t - f) / len, len, ~0, QueryTriggerInteraction.Ignore)) if (BodyWall(h.collider)) return true;
            return false;
        }
        bool steelSaid; float openMid; int bitesAll, blockedAll, bitesSeen, blockedSeen; readonly HashSet<int> bitersIn = new HashSet<int>(); public int BitersN => bitersIn.Count; int blockedSaid;
        int BitersAdd(int k) { if (k >= 0) bitersIn.Add(k); return bitersIn.Count; }
        bool BodyWall(Collider c) => c && !c.isTrigger && (r.BenchSolids.Contains(c) || (!c.attachedRigidbody && c.transform.IsChildOf(r.CrashRoot) && !CrashWatchRig.WalkBank(c) && c.name != "HULL_floor_fill" && !IsTrunk(c))); // a built bench (BENCH-SPOT) is a wall too
        public Vector3 LastHeldAt { get; private set; } public float LastHeldT { get; private set; } = -99f;
        bool BodyIn(float x, float z, float round = BodyRoundM)
        {
            float y = Mathf.Max(G(x, z), r.FloorTop(x, z));
            if (trunks.Count > 0) { Vector3 b0 = new Vector3(x, y + BodyLoM + BodyRoundM, z), b1 = new Vector3(x, y + BodyHiM - BodyRoundM, z); if (OneBand ? TrunkNear(b0, b1, round) : TrunkNear(b0, b0, BodyRoundM) || TrunkNear(b1, b1, BodyRoundM)) return true; } // TRUNKS-BLOCK-1
            if (OneBand) { int m = Physics.OverlapCapsuleNonAlloc(new Vector3(x, y + BodyLoM + BodyRoundM, z), new Vector3(x, y + BodyHiM - BodyRoundM, z), round, bodyHits, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < m; i++) if (BodyWall(bodyHits[i])) return true; return false; } // one whole body: a thin tip of steel fitted between the two balls
            foreach (float up in new[] { BodyLoM + BodyRoundM, BodyHiM - BodyRoundM }) { int n = Physics.OverlapSphereNonAlloc(new Vector3(x, y + up, z), BodyRoundM, bodyHits, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (BodyWall(bodyHits[i])) return true; }
            return false;
        }
        // the step as it wants it; else along one axis only (it slides on the wall); else it stays. One already inside may move freely (its way out)
        // The rebuild's: a step dead along x or z has no sideways part, so 'slide along the other axis' was no step at all, for ever (gate -cwRound, 13 cm from a rib, 60 s): it turns off the wall by an angle.
        // And where every full-width step is shut but the map holds the cell open (a tip of steel between the cell's 25 places, each at most 18 cm from a free one), its shoulder may brush the tip: BodyCoreM must stay
        // clear, so steel goes at most 18 cm into its side, never through it. Without that it stood for ever (seed 3)
        public const float BodyCoreM = 0.07f; static readonly float[] TurnOff = { 0f, 45f, -45f, 90f, -90f }; public int BodyBrushed { get; private set; }
        Vector3 BodyRound(Vector3 from, Vector3 to)
        {
            var st = Flat(to - from); Vector3 At(float turn) { var q = from + Quaternion.Euler(0f, turn, 0f) * st; return new Vector3(q.x, to.y, q.z); }
            foreach (float turn in TurnOff) { if (Mathf.Abs(turn) > 50f) continue; var q = At(turn); if (!BodyIn(q.x, q.z)) { BodyPushes++; return q; } }
            foreach (float turn in TurnOff) { var q = At(turn); if (!BodyIn(q.x, q.z, BodyCoreM)) { BodyPushes++; BodyBrushed++; return q; } }
            BodyHeld++; LastHeldAt = from; LastHeldT = Time.time; return new Vector3(from.x, to.y, from.z);
        }
        Vector3 BodyOut(Vector3 from, Vector3 to)
        {
            if (!r || !r.CrashRoot || (!r.InCrashBox(to) && !(trunks.Count > 0 && TrunkNear(to, to + Vector3.up * BodyHiM, BodyRoundM))) || !BodyIn(to.x, to.z)) return to;
            if ((from - to).sqrMagnitude < 1e-8f || (BodyIn(from.x, from.z) && (!OneBand || BodyIn(from.x, from.z, BodyCoreM) || !BodyIn(to.x, to.z, BodyCoreM)))) return to;
            if (OneBand) return BodyRound(from, to);
            if (!BodyIn(to.x, from.z)) { BodyPushes++; return new Vector3(to.x, to.y, from.z); }
            if (!BodyIn(from.x, to.z)) { BodyPushes++; return new Vector3(from.x, to.y, to.z); }
            BodyHeld++; LastHeldAt = from; LastHeldT = Time.time; return new Vector3(from.x, to.y, from.z);
        }
        void ThroughTick()
        {
            if (!throughOn || !Swarm || !r.CrashRoot || Time.time < throughT) return; throughT = Time.time + 0.5f;
            var mb = r.T && r.T.Player ? r.T.Player.GetComponent<GE.Survival.Move.MoveBody>() : null;
            for (int k = 0; k < Swarm.Count; k++)
            {
                if (!Swarm.IsAlive(k)) continue; var p = Swarm.Pos[k]; float gy = G(p.x, p.z); thN++; string inName = null; float deep = 0f;
                foreach (float up in new[] { 0.45f, 0.9f })
                {
                    var c0 = new Vector3(p.x, p.y + up, p.z); int n = Physics.OverlapSphereNonAlloc(c0, 0.15f, thHits, ~0, QueryTriggerInteraction.Ignore);
                    for (int i = 0; i < n; i++)
                    {
                        var c = thHits[i]; if (!c || c.attachedRigidbody || !c.transform.IsChildOf(r.CrashRoot) || BankOpen(c) || c.name == "HULL_floor_fill") continue;
                        float d = 0.15f; if (Physics.ComputePenetration(probeBall, c0, Quaternion.identity, c, c.transform.position, c.transform.rotation, out _, out float dist)) d = dist; if (d > deep) { deep = d; inName = c.name; }
                    }
                }
                quiet = true; bool cell = RockAt(p.x, p.z); quiet = false; if (cell) thCell++;
                if (mb && mb.Pack != null && mb.Settings && mb.Spec != null) { float his = Mathf.Max(0f, mb.Pack.LooseDepth(p.x, p.z)) * GE.Survival.Move.MoveRules.SinkShare(mb.Settings.bearing, mb.Spec); thSinkDiff = Mathf.Max(thSinkDiff, Mathf.Abs(Mathf.Min(his, 99f) - Swarm.SinkOf(k))); }
                thSinkMost = Mathf.Max(thSinkMost, Swarm.SinkOf(k));
                // crossed a wall since the last sample? a line at knee and chest height between the two places, both ways (most solids are one-sided), against the wreck's upright faces
                if (thLast.TryGetValue(k, out var was) && Flat(was - p).magnitude < 3f && Flat(was - p).magnitude > 0.02f)
                {
                    string wall = null; foreach (float up in new[] { 0.45f, 0.9f }) { Vector3 a0 = new Vector3(was.x, was.y + up, was.z), b0 = new Vector3(p.x, p.y + up, p.z);
                        foreach (var (f, t) in new[] { (a0, b0), (b0, a0) }) foreach (var h in Physics.RaycastAll(f, (t - f).normalized, (t - f).magnitude, ~0, QueryTriggerInteraction.Ignore)) { var c = h.collider; if (!c || c.attachedRigidbody || !c.transform.IsChildOf(r.CrashRoot) || BankOpen(c) || c.name == "HULL_floor_fill" || Mathf.Abs(h.normal.y) > 0.5f) continue; wall = c.name; } }
                    if (wall != null) { thWall++; thWallBy[wall] = (thWallBy.TryGetValue(wall, out int w0) ? w0 : 0) + 1; if (thWall <= 12) thWallFirst += $" [clock {(one && one.Clock != null ? one.Clock.Face : "-")}: machine {k} from ({was.x:0.0}, {was.z:0.0}) to ({p.x:0.0}, {p.z:0.0}) through {wall}, {Swarm.Doing[k]}, {Flat(p - Me()).magnitude:0.0} m from him]"; }
                }
                thLast[k] = p;
                // standing in a floor plate: a near-flat face of the wreck over the ground at its place (it is drawn at the ground's height, under the plate)
                { float plate = 0f; string plateBy = ""; foreach (var h in Physics.RaycastAll(new Vector3(p.x, gy + 1.2f, p.z), Vector3.down, 1.15f, ~0, QueryTriggerInteraction.Ignore)) { var c = h.collider; if (!c || c.attachedRigidbody || !c.transform.IsChildOf(r.CrashRoot) || CrashWatchRig.WalkBank(c) || c.name == "HULL_floor_fill" || h.normal.y < 0.7f) continue; if (h.point.y - gy > plate) { plate = h.point.y - gy; plateBy = c.name; } }
                  plate -= p.y - gy; if (plate > 0.05f) { thPlate++; thPlateMost = Mathf.Max(thPlateMost, plate); if (thPlate <= 6 || thPlate % 40 == 0) Debug.Log($"CW through plate: machine {k} at ({p.x:0.0}, {p.z:0.0}), feet {(p.y - gy) * 100f:0} cm over the ground, a near-flat face of {plateBy} {plate * 100f:0} cm over its feet; the floor read there {(r.FloorTop(p.x, p.z) - gy) * 100f:0} cm over the ground; {Swarm.Doing[k]}"); } }
                if (inName == null) continue; thSolid++; thDeep = Mathf.Max(thDeep, deep); if (inName.Contains("BERM") || inName.Contains("bank") || inName.Contains("PLUG")) thBank++;
                thBy[inName] = (thBy.TryGetValue(inName, out int a) ? a : 0) + 1; string dn = Swarm.Doing[k].ToString() + (cell ? " in a closed cell" : " in an OPEN cell"); thDoing[dn] = (thDoing.TryGetValue(dn, out int b) ? b : 0) + 1;
                if (thSolid <= 12) thFirst += $" [clock {(one && one.Clock != null ? one.Clock.Face : "-")}: machine {k} at ({p.x:0.0}, {p.z:0.0}) {deep * 100f:0} cm inside {inName}, {dn}, {Flat(p - Me()).magnitude:0.0} m from him]";
            }
            if (Time.time > throughSayT) { throughSayT = Time.time + 60f; Debug.Log("CW through: " + ThroughNote); }
        }
        SphereCollider probeBallC; SphereCollider probeBall { get { if (!probeBallC) { var go = new GameObject("CW through probe ball"); go.hideFlags = HideFlags.HideAndDontSave; go.SetActive(false); probeBallC = go.AddComponent<SphereCollider>(); probeBallC.radius = 0.15f; } return probeBallC; } }
        void WreckTick()
        {
            ThroughTick(); TrunksTick();
            if (Swarm) { var me0 = Me(); for (int k = 0; k < Swarm.Count; k++) if (Swarm.IsAlive(k)) nearHim = Mathf.Min(nearHim, Flat(Swarm.Pos[k] - me0).magnitude); }
            if (Life) { int b = Life.Bites, s = Life.BitesBlocked; bitesAll += b >= bitesSeen ? b - bitesSeen : b; blockedAll += s >= blockedSeen ? s - blockedSeen : s; bitesSeen = b; blockedSeen = s; } // the patrol keeps its own tally: the swarm's counters are gone when the night total is said
            if (Swarm && Life && Life.Bites != bitesSaid)
            {   // a line for each hit he takes (Coder 2's wish 12-28): where he stands, which machine, whether his spot is closed ground to them
                var me = Me(); int near = -1; float nd = 1e9f; for (int k = 0; k < Swarm.Count; k++) if (Swarm.IsAlive(k)) { float d = Flat(Swarm.Pos[k] - me).magnitude; if (d < nd) { nd = d; near = k; } }
                if (!cbH) cbH = FindAnyObjectByType<ColdBody>();
                Debug.Log($"CW hit: bite {Life.Bites} (was {bitesSaid}) at clock {(one && one.Clock != null ? one.Clock.Face : "-")}; he stands at ({me.x:0.0}, {me.z:0.0}), {Flat(me - r.HullFireAt).magnitude:0.0} m from the hull fire, his spot is {(WreckAt(me.x, me.z) ? "CLOSED ground to them" : "open ground to them")}; the biter is machine {Life.LastBiter}{(Life.LastBiter >= 0 && Life.LastBiter < Swarm.Count ? $" at ({Swarm.Pos[Life.LastBiter].x:0.0}, {Swarm.Pos[Life.LastBiter].z:0.0}), {Flat(Swarm.Pos[Life.LastBiter] - me).magnitude:0.0} m, a clear line to him" : "")}; bites stopped by steel so far {Life.BitesBlocked}; different machines that have bitten him {BitersAdd(Life.LastBiter)}; the nearest machine is {near} at {nd:0.0} m{(cbH ? $"; health {cbH.Health:0}" : "")}"); bitesSaid = Life.Bites;
            }
            if (Swarm && Life && Life.BitesBlocked != blockedSaid && (Life.BitesBlocked <= 5 || Life.BitesBlocked % 25 == 0)) { var me2 = Me(); Debug.Log($"CW steel: {Life.BitesBlocked} bites stopped by a wreck solid so far, {Life.Bites} landed; he stands at ({me2.x:0.0}, {me2.z:0.0})"); } if (Life) blockedSaid = Life.BitesBlocked;
            if (!steelSaid && r && r.HullNightLaid && r.ModelWholeN > 0 && r.CrashRoot)
            {   // a check of the steel test itself, once: 16 places 6 m round his hull place, how many have a wreck solid between them and him
                steelSaid = true; var h = r.HullBodyAt; int blk = 0; string open = ""; for (int k = 0; k < 16; k++) { var q = h + Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward * 6f; q.y = G(q.x, q.z); if (SteelBetween(q, h)) blk++; else open += $" {k * 22.5f:0}"; }
                // the hull's opening as seen from his place: the widest run of clear lines at 3 m, in 5 degree steps; and how much of that run is open ground on the machines' map
                { int run = 0, bestRun = 0, bestEnd = 0, mapOpen = 0; for (int k = 0; k < 144; k++) { var q = h + Quaternion.Euler(0f, k * 5f, 0f) * Vector3.forward * 3f; q.y = G(q.x, q.z); if (!SteelBetween(q, h)) { run++; if (run > bestRun && run <= 72) { bestRun = run; bestEnd = k; } } else run = 0; }
                  for (int k = bestEnd - bestRun + 1; k <= bestEnd; k++) { var q = h + Quaternion.Euler(0f, k * 5f, 0f) * Vector3.forward * 3f; if (!RockAt(q.x, q.z)) mapOpen++; }
                  var bench = Core.CraftAsk.BenchAt;
                  { var hf = r.HullFireAt; float Bear(Vector3 to) => Mathf.Repeat(Mathf.Atan2(to.x - hf.x, to.z - hf.z) * Mathf.Rad2Deg, 360f); float wd = one && one.Snow ? one.Snow.WindDeg : float.NaN; float Off(float bearing) => Mathf.DeltaAngle(wd, bearing); string fs = ""; var nearF = new List<(float d, int i)>(); for (int fi = 0; fi < r.FirePoints.Count && fi < r.FireWood.Count; fi++) if (r.FireWood[fi].Count > 0) nearF.Add((Flat(r.FirePoints[fi] - hf).magnitude, fi)); nearF.Sort((x, y) => x.d.CompareTo(y.d));
                    for (int nf = 0; nf < nearF.Count && nf < 3; nf++) { float bb = Bear(r.FirePoints[nearF[nf].i]); fs += $" fire {nf + 1} at {nearF[nf].d:0} m: bearing {bb:0}, {Off(bb):0} off downwind;"; }
                    float mid = Mathf.Repeat((bestEnd - (bestRun - 1) * 0.5f) * 5f, 360f); openMid = mid;
                    Debug.Log($"CW wind side: the wind blows TOWARD {wd:0} degrees (0 = +z, 90 = +x). Walks measured from the hull fire: the middle of the hull's opening (from his place) is at bearing {mid:0}, {Off(mid):0} off downwind;{fs} (0 off downwind = the wind at his back when he walks there; 180 = into the wind)"); }
                  Debug.Log($"CW opening: from his hull place the widest run of clear lines at 3 m is {bestRun * 5} degrees = {bestRun * 5f * Mathf.Deg2Rad * 3f:0.0} m across (ends at {(bestEnd * 5) % 360} degrees); {mapOpen} of its {bestRun} places are open ground on the machines' map (1 m cells). The bench: {(bench == Vector3.zero ? "none laid yet" : $"{Flat(bench - h).magnitude:0.0} m from his place")}"); }
                if (Application.isBatchMode)
                {   // a measure only, in batch: the narrowest lane on the machines' own map (1 m cells) from the edge of a 141 m box to each fire and to the hull's opening
                    const int N = 141; var c0 = r.HullFireAt; var openC = new bool[N * N]; var clr = new int[N * N]; var best = new int[N * N]; var q = new Queue<int>();
                    quiet = true; for (int z = 0; z < N; z++) for (int x = 0; x < N; x++) { int c = x + z * N; openC[c] = !RockAt(c0.x + x - 70, c0.z + z - 70); clr[c] = openC[c] ? 99 : 0; if (!openC[c]) q.Enqueue(c); } quiet = false;
                    while (q.Count > 0) { int c = q.Dequeue(), x = c % N, z = c / N; for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++) { int nx = x + dx, nz = z + dz; if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue; int m = nx + nz * N; if (clr[m] > clr[c] + 1) { clr[m] = clr[c] + 1; q.Enqueue(m); } } }
                    var seen = new bool[N * N];
                    for (int w = 12; w >= 1; w--)
                    {   System.Array.Clear(seen, 0, seen.Length); q.Clear(); for (int i = 0; i < N; i++) foreach (int c in new[] { i, i + (N - 1) * N, i * N, N - 1 + i * N }) if (clr[c] >= w && !seen[c]) { seen[c] = true; q.Enqueue(c); }
                        while (q.Count > 0) { int c = q.Dequeue(), x = c % N, z = c / N; if (best[c] == 0) best[c] = w; for (int d = 0; d < 4; d++) { int nx = x + (d == 0 ? 1 : d == 1 ? -1 : 0), nz = z + (d == 2 ? 1 : d == 3 ? -1 : 0); if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue; int m = nx + nz * N; if (clr[m] < w || seen[m]) continue; seen[m] = true; q.Enqueue(m); } } }
                    string Lane(Vector3 f) { int bw = 0; for (int z = 0; z < N; z++) for (int x = 0; x < N; x++) if (best[x + z * N] > bw && Flat(new Vector3(c0.x + x - 70, 0f, c0.z + z - 70) - f).magnitude <= 1.5f) bw = best[x + z * N]; return bw == 0 ? "NO lane on the map comes within 1.5 m" : bw >= 12 ? "23 m or more" : $"{2 * bw - 1} m"; }
                    string ls = $" the hull's opening (3 m out from his place at bearing {openMid:0}) {Lane(h + Quaternion.Euler(0f, openMid, 0f) * Vector3.forward * 3f)}; his place {Lane(h)}; the hull fire {Lane(c0)};"; int far = 0;
                    for (int i = 0; i < r.FirePoints.Count && i < r.FireWood.Count; i++) { if (r.FireWood[i].Count == 0) continue; var f = r.FirePoints[i]; if (Mathf.Abs(f.x - c0.x) > 68f || Mathf.Abs(f.z - c0.z) > 68f) { far++; continue; } r.NearFire(f, 0.5f, out string fn); ls += $" {fn} ({Flat(f - c0).magnitude:0} m off) {Lane(f)};"; }
                    Debug.Log($"CW lanes: the narrowest lane on the machines' map (1 m cells, so widths are odd whole metres) from the edge of a 141 m box round the hull fire to within 1.5 m of:{ls} {far} fire(s) outside the box, not measured");
                }
                Debug.Log($"CW bench spot on the map: {(r.BenchSpotSet ? $"its cell is {(RockAt(r.BenchSpotAt.x, r.BenchSpotAt.z) ? "closed" : "OPEN")} to the machines; {(r.AxeLaid ? $"the axe lies {Flat(r.AxeAt - r.BenchSpotAt).magnitude:0.0} m from it" : "the axe is not laid yet")}" : "no spot reserved")}");
                Debug.Log($"CW steel check: of 16 places 6 m round his hull place, {blk} have a wreck solid or closed bank between them and him; a clear line from (degrees):{(open == "" ? " none" : open)}");
            }
            bool floors = FloorsLate; if (Swarm && Swarm.WayShut != null != HullOpenOn) { Swarm.WayShut = HullOpenOn ? SteelBetween : null; Swarm.PlaceShut = HullOpenOn ? BodyStuckAt : null; } if (!Swarm || !WreckBlocks || !r.CrashRoot || (Time.time < wreckT && !floors)) return; wreckT = Time.time + 5f;
            if (Swarm.settings.groundRules && Time.time > groundSaidT) { int m = 0; float s0 = 9f, s1 = 0f, k0 = 9f, k1 = 0f; for (int k = 0; k < Swarm.Count; k++) if (Swarm.IsAlive(k)) { m++; float s = Swarm.SnowShareOf(k), d = Swarm.SinkOf(k); s0 = Mathf.Min(s0, s); s1 = Mathf.Max(s1, s); k0 = Mathf.Min(k0, d); k1 = Mathf.Max(k1, d); }
              if (m > 0) { groundSaidT = Time.time + 30f; Debug.Log($"CW ground (clock {(one && one.Clock != null ? one.Clock.Face : "-")}): {m} machines; the snow leaves them {s0 * 100f:0} to {s1 * 100f:0} % of their speed; drawn {k0 * 100f:0} to {k1 * 100f:0} cm deep in the snow; {Swarm.SnowCostCells} cells of their map cost more for deep snow; drift banks are {(BanksBlock ? "closed" : "open")} to them; the nearest any came to him since the last line {nearHim:0.0} m"); nearHim = 999f; } } int n = 0; var all = new Bounds(r.CrashRoot.position, Vector3.zero); if (MapStays) wreckNow.Clear();
            foreach (var c in r.CrashRoot.GetComponentsInChildren<Collider>()) { if (c.isTrigger || BankOpen(c) || c.name == "HULL_floor_fill" || IsTrunk(c)) continue; n++; all.Encapsulate(c.bounds); if (MapStays) wreckNow[c] = c.bounds; }
            foreach (var t in trunks) { n++; all.Encapsulate(t.Box); if (MapStays) wreckNow[t.C] = t.Box; } // TRUNKS-BLOCK-1: always counted, still or real, so the change between the two is no reason to read the whole map
            if (MapStays) { n += OnlyHidden(ref all); if (WreckChanged(all, floors)) return; } // PATROL-MAP-1
            if (n == WreckOnMap && floors) { WreckBoxAgain(all); return; }
            if (n == WreckOnMap) { if (wreckBy.Count > 0 && Swarm.FlowReady) { string s = ""; foreach (var kv in wreckBy) s += $" '{kv.Key}' {kv.Value};"; bool his = r.HullNightLaid && WreckAt(r.HullBodyAt.x, r.HullBodyAt.z), fir = r.HullNightLaid && WreckAt(r.HullFireAt.x, r.HullFireAt.z); Debug.Log($"CW-17 patrol: the wreck's steel closes {WreckCellsClosed} cells of the swarm's map, by part:{s} his place by the hull fire is {(his ? "CLOSED to them" : "open to them")}, the hull fire's own spot is {(fir ? "CLOSED" : "open")}"); wreckBy.Clear(); ReachSay(); } return; }
            floorsOnMap = r.FloorsRead; WreckOnMap = n; all.Expand(1f); wreckAll = all; WreckCellsClosed = 0; wreckBy.Clear(); Physics.SyncTransforms(); if (MapStays) WreckKnown(); Swarm.SetSite(Swarm.Site); Debug.Log($"CW-17 patrol: {n} solids of the wreck are read as closed ground on the swarm's map");
        }
        // ENEMY-GROUND-1 (the Lead 12-28: 'say every place where a closed bank cuts off a spot he can stand on'): a flood over the closed-ground test (rocks, the wreck's solids, closed banks;
        // 1 m cells, 70 m round the hull fire, from the box's rim inward) says how near to each crash fire's middle a machine's way can come. Their step-height rule is not in this count
        bool quiet; int reachSaid = -1;
        /// <summary>START-FREEZE: the wreck's solids are read onto the machines' map again at the next frame (called behind the black, so that read is not a long frame of his first seconds)</summary>
        public void WreckReadNow() { wreckT = 0f; lifting = true; }
        // HULL-OPEN-1 (the director 31 Dec: "Yes machine should be able to come in through the hull"). The wreck's solids are read onto the machines' map before the heights of the hull's floor are worked
        // out, so the floor itself stood in their body band and closed the hull's inside. The number of solids does not change after that, so the map was never read again. On: once the heights are there the
        // cells of the wreck's box are read once more, behind the black as it lifts; without that black, at once. Every restart lays a new wreck and works the heights out again, so it is read again too
        public static bool HullOpenOn; public int HullReads { get; private set; } public string HullOpenNote { get; private set; } = ""; int floorsOnMap; bool lifting;
        /// <summary>can a machine's body not stand there: steel of the wreck, a closed drift bank, a rock</summary>
        bool BodyStuckAt(Vector3 q)
        {
            if (BodyIn(q.x, q.z) || (rockCols.Count > 0 && UnderRock(q.x, q.z))) return true; if (!BanksBlock) return false;
            int n = Physics.OverlapCapsuleNonAlloc(new Vector3(q.x, q.y + BodyLoM + BodyRoundM, q.z), new Vector3(q.x, q.y + BodyHiM - BodyRoundM, q.z), BodyRoundM, wreckHits, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (CrashWatchRig.WalkBank(wreckHits[i]) && !BankOpen(wreckHits[i])) return true; return false;
        }
        bool FloorsLate => HullOpenOn && WreckOnMap > 0 && floorsOnMap != r.FloorsRead && (lifting || !CrashWatchRestart.BlackUp);
        void WreckBoxAgain(Bounds all)
        {
            floorsOnMap = r.FloorsRead; all.Expand(1f); wreckAll = all; WreckCellsClosed = 0; wreckBy.Clear(); Physics.SyncTransforms(); var sw = System.Diagnostics.Stopwatch.StartNew(); bool black = CrashWatchRestart.BlackUp;
            Swarm.ReadGround(new Vector2(all.min.x, all.min.z), new Vector2(all.max.x, all.max.z), out int opened, out int shut); HullReads++;
            HullOpenNote = $"the wreck's box ({all.size.x:0} x {all.size.z:0} m) read again after the hull's floor heights: {opened} cells opened, {shut} closed, in {sw.Elapsed.TotalMilliseconds:0} ms, {(black ? "behind the black" : "IN PLAY")}"; Debug.Log("CW hull open: " + HullOpenNote);
        }
        void ReachSay() { if (!r.HullNightLaid || reachSaid == WreckOnMap) return; reachSaid = WreckOnMap; StartCoroutine(ReachSayCo(S.startBehindBlack)); }
        // START-FREEZE: this reading (20,000 cells, words for the log only) took a 135 ms frame 6 s into his play; with the switch on it is read 6 rows a frame
        System.Collections.IEnumerator ReachSayCo(bool spread)
        {
            const int N = 141; var c0 = r.HullFireAt; var open = new bool[N * N]; var seen = new bool[N * N];
            for (int z = 0; z < N; z++) { quiet = true; for (int x = 0; x < N; x++) open[x + z * N] = !RockAt(c0.x + x - 70, c0.z + z - 70); quiet = false; if (spread && z % 6 == 5) { yield return null; if (!r || !r.HullNightLaid) yield break; } }
            var q = new Queue<int>(); for (int i = 0; i < N; i++) foreach (int c in new[] { i, i + (N - 1) * N, i * N, N - 1 + i * N }) if (open[c] && !seen[c]) { seen[c] = true; q.Enqueue(c); }
            while (q.Count > 0) { int c = q.Dequeue(), x = c % N, z = c / N; for (int d = 0; d < 4; d++) { int nx = x + (d == 0 ? 1 : d == 1 ? -1 : 0), nz = z + (d == 2 ? 1 : d == 3 ? -1 : 0); if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue; int m = nx + nz * N; if (!open[m] || seen[m]) continue; seen[m] = true; q.Enqueue(m); } }
            string Say(Vector3 f) { float best = 99f; for (int z = 0; z < N; z++) for (int x = 0; x < N; x++) if (seen[x + z * N]) best = Mathf.Min(best, Flat(new Vector3(c0.x + x - 70, 0f, c0.z + z - 70) - f).magnitude); return $"{best:0.0} m{(best > 2.5f ? " (CUT OFF: they cannot come within bite reach of a man 1.2 m from it)" : "")}"; }
            string s = $" the hull fire ({c0.x:0}, {c0.z:0}) {Say(c0)}, his place by it {Say(r.HullBodyAt)};"; for (int i = 0; i < r.FirePoints.Count; i++) { var f = r.FirePoints[i]; if (Flat(f - c0).magnitude < 69f) { r.NearFire(f, 0.5f, out string fn); s += $" {fn} ({f.x:0}, {f.z:0}) {Say(f)};"; }; if (spread) yield return null; }
            Debug.Log($"CW-17 patrol reach (drift banks {(BanksBlock ? $"closed{(banksAll ? ", ALL of them (probe)" : $", but open within {S.bankOpenNearHullM:0} m of the hull fire")}" : "open")}): the nearest ground a machine's way can reach, from each fire's middle:{s}");
        }
        bool RockAt(float x, float z)
        {
            if (r && r.BenchSpotSet && !CraftSlice.BenchByHammer && Mathf.Abs(x - r.BenchSpotAt.x) <= 0.5f && Mathf.Abs(z - r.BenchSpotAt.z) <= 0.5f) return true; // PLAY-FIX-1 (5): with the bench a piece of the hammer nothing is reserved at the hull: the cell is open // BENCH-SPOT (the Lead 12-28): the reserved bench cell is closed on their map from the start, so the map needs no rebuild when the bench is built
            if (WreckAt(x, z)) return true;
            if (!RocksBlock || rockCols.Count == 0) return false; bool near = false;
            for (int i = 0; i < rockCols.Count && !near; i++) { var c = rockCols[i]; if (!c) continue; var b = c.bounds; near = x > b.min.x - 0.5f && x < b.max.x + 0.5f && z > b.min.z - 0.5f && z < b.max.z + 0.5f; }
            if (!near) return false; RockCellsAsked++;
            return UnderRock(x, z) || UnderRock(x + 0.45f, z) || UnderRock(x - 0.45f, z) || UnderRock(x, z + 0.45f) || UnderRock(x, z - 0.45f);
        }
        void RocksTick()
        {
            if (!Swarm || CrashWatchRocks.Rocks.Count == RocksOnMap) return; RocksOnMap = CrashWatchRocks.Rocks.Count; rockCols.Clear();
            foreach (var t in CrashWatchRocks.Rocks) if (t) foreach (var c in t.GetComponentsInChildren<Collider>(true)) rockCols.Add(c);
            Physics.SyncTransforms(); Swarm.SetSite(Swarm.Site); Debug.Log($"CW-17 patrol: {RocksOnMap} cover rocks ({rockCols.Count} shapes) are closed ground on the swarm's map");
        }
        void MakeSwarm()
        {
            var go = new GameObject("Swarm (CW-17 patrol)"); Swarm = go.AddComponent<SwarmRig>(); Life = go.AddComponent<SwarmLife>(); CrashWatchSheet.Made(Swarm); CrashWatchSheet.Made(Life);
            Swarm.Host = r.T; Swarm.Blocked = RockAt; Swarm.FloorOver = r.FloorTop; Swarm.BodyRule = BodyOut; Life.SolidBetween = SteelBetween; RocksOnMap = -1; siteMoves = 0; Swarm.FollowPlayer = false; Swarm.SetSite(r.SiteAt); Swarm.Target = r.FirePoints.Count > 0 ? r.FirePoints[0] : r.SiteAt; dragsWas = Life.settings.dragsMax; bedVolWas = Life.settings.bedVol;
            hpWas = Swarm.settings.hp; biteHurtWas = Life.settings.biteHurt; biteEveryWas = Life.settings.biteEveryS; reachWas = Life.settings.reachM; bedFullWas = Life.settings.bedFullAt; farFullWas = Life.settings.farFullAt; bedNearWas = Life.settings.bedNearM; huntWas = Life.settings.huntTickets; biteTicketsWas = Life.settings.biteTickets;
        }
        void Live()
        {
            if (!Swarm) return;
            Swarm.settings.hp = Mathf.Max(1f, S.patrolHp); Life.settings.biteHurt = S.patrolBiteHurt; Life.settings.biteEveryS = Mathf.Max(0.2f, S.patrolBiteEveryS); Life.settings.reachM = S.ownJobOn ? 0f : S.patrolReachM; if (noGround) Swarm.settings.groundRules = false; // probe only (-cwNoGround): the machines without ENEMY-GROUND-1 /* OWN-JOB-1: none picks him up by distance; each by its own sight (CrashWatchOwnJob) */
            Life.settings.dragsMax = S.patrolFireRole ? dragsWas : 0; Life.settings.bedFullAt = Life.settings.farFullAt = Mathf.Max(1f, S.patrolHeardFullAt); Life.settings.bedNearM = Mathf.Clamp(S.patrolNearLegsM, 4f, Life.settings.farM - 5f);
            // CW-18 (Lead 12-23): loudness never falls while they approach. A near one sounds from the group's middle and fades with its
            // distance from his ear; a far one sounds from 6 m off at its own loudness. So just inside the hand-over the near legs would be
            // quieter than the far legs were. The near loudness is held up to what the far legs gave at the hand-over, at his ear
            Life.settings.bedVol = bedVolWas;
            if (S.patrolLegsNeverFall && one != null && one.Valley != null && one.Valley.Player)
            {
                var me = one.Valley.Player.transform.position; var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; var ear = cam ? cam.transform.position : me;
                // the swarm's far legs count flat distance, its near legs true distance: one well above or below him, right at the hand-over, was
                // in neither and went silent (one of 3 = a third of the sound). The hand-over is drawn in until nobody stands in that gap
                float nearM = Life.settings.bedNearM;
                for (int go = 0; go <= Swarm.Count; go++)
                {
                    bool moved = false;
                    for (int q = 0; q < Swarm.Count; q++) { if (!Swarm.IsAlive(q)) continue; var d = Swarm.Pos[q] - me; float flat = new Vector2(d.x, d.z).magnitude; if (flat - 0.15f > nearM || d.magnitude + 0.15f <= nearM || flat < 4.5f) continue; nearM = flat - 0.16f; moved = true; }
                    if (!moved) break;
                }
                Life.settings.bedNearM = nearM;
                float r2 = nearM * nearM; int c = 0; Vector3 mid = Vector3.zero;
                for (int q = 0; q < Swarm.Count; q++) { if (!Swarm.IsAlive(q)) continue; var p = Swarm.Pos[q]; if ((p - me).sqrMagnitude > r2) continue; c++; mid += p; }
                if (c > 0)
                {
                    mid /= c; float Roll(float d) => Mathf.Clamp01(1f - (d - 2f) / 43f); // the game's placed-sound fade (Core/Sfx: full to 2 m, nothing at 45 m)
                    float farHeard = Life.settings.farVol * Roll(6.02f), roll = Mathf.Max(0.2f, Roll((mid - ear).magnitude));
                    Life.settings.bedVol = Mathf.Clamp(Mathf.Max(bedVolWas, farHeard / roll), bedVolWas, 2f);
                }
            }
        }
        public Vector3 RoutePoint(int route, float backM, out Vector3 toward)
        {
            var pts = Routes[Mathf.Clamp(route, 0, Routes.Length - 1)]; var at = Ld(pts[pts.Length - 1]); toward = Vector3.forward; float left = backM;
            for (int i = pts.Length - 1; i > 0; i--)
            {
                Vector3 a = Ld(pts[i]), b = Ld(pts[i - 1]); float len = Flat(b - a).magnitude; toward = Flat(a - b).normalized;
                if (left <= len) { at = a + Flat(b - a).normalized * left; at.y = G(at.x, at.z); return at; }
                left -= len; at = b;
            }
            return at;
        }
        bool RouteOnGround(int route) { var g = r.T.Ground; if (g == null) return true; var at = RoutePoint(route, S.patrolSpawnM, out _); return g.Contains(at.x - 6f, at.z - 6f) && g.Contains(at.x + 6f, at.z + 6f); }
        public int SpawnPatrol(int n, int route)
        {
            if (!Swarm) MakeSwarm(); Live(); if (S.ownJobOn) return OwnSpawn(n, route);
            var at = RoutePoint(route, S.patrolSpawnM, out var toward); LastSpawnAt = at;
            int made = Swarm.SpawnGroup(at, toward, n, SwarmRig.Shape.Line); Spawned += made; Left = false; Life.Lost = false; UnmarkWalkedOff(); routeNow = Mathf.Clamp(route, 0, Routes.Length - 1); wp = 0; while (wp < Routes[routeNow].Length - 1 && Flat(Ld(Routes[routeNow][wp]) - r.SiteAt).magnitude >= Flat(at - r.SiteAt).magnitude - 2f) wp++;
            // heard: Sound's wave cue from their bearing (a one-shot is heard to 45 m, so it sounds 20 m out on the line to them)
            if (S.patrolCueVol > 0f && one && one.Valley != null && one.Valley.Player) { var me = one.Valley.Player.transform.position; var d = Flat(at - me); if (d.sqrMagnitude > 1f) { GE.Survival.Core.Sfx.Play("wave_cue_legs", me + d.normalized * Mathf.Min(20f, d.magnitude) + Vector3.up, S.patrolCueVol); Cues++; } }
            Debug.Log($"CW-17 patrol: {made} of {n} on route {"ABC"[Mathf.Clamp(route, 0, 2)]}, {Flat(at - r.SiteAt).magnitude:0} m from the wake spot, at {(one.Clock != null ? one.Clock.Face : "-")}, {Time.time - WokeAt:0} s after waking");
            return made;
        }
        // where they go after the route. CW-18: the crash fires are many now and spread over the field, so "the strongest fire" could be
        // one far from him and a unit stood there idle. They go for the burning fire nearest HIM (the heat he sits at, the hull fire with
        // them) when one burns within patrolToFireM of him, else for him
        Vector3 Strongest()
        {
            Vector3 me = one != null && one.Valley != null && one.Valley.Player ? one.Valley.Player.transform.position : r.SiteAt; Vector3 best = me; float bd = S.patrolToFireM;
            for (int i = 0; i < r.FireWood.Count && i < r.FirePoints.Count; i++) { float kw = 0f; foreach (var p in r.FireWood[i]) foreach (var g in p.S) kw += g.Kw; float d = Flat(r.FirePoints[i] - me).magnitude; if (kw > 0.5f && d < bd) { bd = d; best = r.FirePoints[i]; } }
            if (r.HullNightLaid) { float kw = 0f; foreach (var p in r.HullFireWood) foreach (var g in p.S) kw += g.Kw; float d = Flat(r.HullFireAt - me).magnitude; if (kw > 0.5f && d < bd) { bd = d; best = r.HullFireAt; } }
            return best;
        }
        bool siteNear; int siteMoves; // MAP-READ-1: the map has moved (by its reading, or finished at once for a raid): counted and said once
        void SiteSaid() { if (!Swarm || Swarm.SiteMoves == siteMoves) return; siteMoves = Swarm.SiteMoves; if (siteNear) SiteOuts++; else SiteBacks++; Debug.Log((siteWhere != null ? $"CW patrol rule: the swarm's map is round {siteWhere}" : siteNear ? "CW-17 patrol: he is at a sleeper, the swarm's map is round it" : "CW-17 patrol: the swarm's map is round the crash again") + "; " + Swarm.SiteNote); }
        void PatrolTick()
        {
            if (one == null || one.Clock == null || !LdOk) return;
            { bool busy = Swarm && CrashWatchSleepers.RaidBusy(Swarm); StepAside(busy); if (busy && AnewGoing) { if (!MapAnew()) Swarm.SiteStay(); } /* PATROL-MAP-1: the same place read anew goes on a little each frame */ else if (busy && Swarm.SiteReading) { quiet = true; Swarm.SiteFinish(); quiet = false; } SiteSaid(); if (busy) return; } // MAP-READ-1: a raid begins while the new map is being read: the rest of it in this frame, so none hunts on the map of another place
            // a sleeper takes the swarm's map to itself when it is set up (Swarm/SwarmSleeper.Arm). No raid: the map is the crash's again
            // Coder 4 (WALLS-CW-1): the map follows him. Within 90 m of a sleeper it is round that sleeper (so a box built there is on the map before any raid); he leaves it past 110 m and it is the crash's again
            RocksTick(); WreckTick(); if (ProbeHold) return; // a probe steers the swarm itself
            if (Swarm && Rule) RuleMap(); // PATROL-PLAYER-1: the map lies round the signal they go to
            else if (Swarm)
            {
                Vector3 me = one.Valley != null && one.Valley.Player ? one.Valley.Player.transform.position : r.SiteAt; Vector3 want = r.SiteAt; SwarmSleeper near = null;
                foreach (var sl in CrashWatchSleepers.Made) { if (!sl || sl.Taken) continue; bool mine = (Swarm.SiteWanted - sl.transform.position).sqrMagnitude < 1f; if (Flat(sl.transform.position - me).magnitude < (mine ? 110f : 90f)) { want = sl.transform.position; near = sl; break; } }
                // MAP-READ-1: there is one map, so it moves (and is read anew) both when he comes near a sleeper and when he leaves it. It is read a little each frame beside the old one, and they walk on the old one until it is whole; quiet: these cells are not the wreck's count in the log
                if ((Swarm.Site - want).sqrMagnitude <= 1f) { if (!MapAnew()) Swarm.SiteStay(); }
                else { Swarm.FollowPlayer = false; quiet = true; siteNear = near; siteWhere = null; Swarm.SiteSoon(want, near ? near.FireSpot : r.FirePoints.Count > 0 ? r.FirePoints[0] : r.SiteAt); quiet = false; SiteSaid(); }
            }
            float now = Time.time - WokeAt, hour = Evening(one.Clock.HourNow);
            if (AxeAtS < 0f && r.AxeTaken) AxeAtS = now;
            bool late = hour >= Evening(S.noSpawnAfterHour);
            // SLEEPER-FIX-1 (Coder 4 12-24): a patrol that comes due while the swarm's map is round a sleeper found its crash route off the map: 0 of 3 were made and it never came again. It is HELD until the map is the crash's again (he is past 110 m from the sleeper), then made
            bool held = !Rule && (Swarm && (Swarm.Site - r.SiteAt).sqrMagnitude > 1f) || (!S.ownJobOn && !RouteOnGround(0)); /* and the fine ground must lie under the route's start: it follows him, and a body is not made off it (the gate found 0 of 3 the frame the map came back) */ if (held && !heldSaid && Patrol1AtS < 0f && !late && (now >= S.patrolAfterWakeS || (AxeAtS >= 0f && now >= AxeAtS + S.patrolAfterAxeS))) { heldSaid = true; PatrolsHeld++; Debug.Log($"CW-17 patrol: due {now:0} s after waking, HELD: the swarm's map is round a sleeper or the fine ground is not under the route's start"); }
            if (SearchOn && S.ownJobOn) { SearchDue(held); if (Swarm) { Live(); SearchTick(); } return; } // PATROL-SEARCH-1: drawn by a signal, one behaviour every night
            if (Patrol1AtS < 0f && !held && !late && (now >= S.patrolAfterWakeS || (AxeAtS >= 0f && now >= AxeAtS + S.patrolAfterAxeS))) { Patrol1AtS = now; SpawnPatrol(S.patrolN, 0); visitFirstH = hour; Visits = 1; }
            // PLAY-FIX-6 (4; the director 12-28: "More enemy through out the night"): the night from the first visit to its end (12 h after the start hour) is cut into nightVisits equal parts, one visit at the start of each;
            // the same machines, the same number. The later ones come by route B or C (by seed and turn; A if that route's start is off the fine ground). Each visit loses him visitStayH game hours after it came
            if (S.nightVisits > 1 && visitFirstH >= 0f && visitNext < S.nightVisits && !held)
            {
                float end = Evening(r.S.startHour) + 12f, due = visitFirstH + visitNext * Mathf.Max(0.5f, (end - visitFirstH) / S.nightVisits);
                if (hour >= due && hour < end) { int route = 1 + (r.T.Seed + visitNext) % 2; if (!S.ownJobOn && !RouteOnGround(route)) route = 0; visitNext++; Visits++; SpawnPatrol(S.patrolN, route); leaveAtH = hour + S.visitStayH; Debug.Log(S.ownJobOn ? $"CW-17 patrol: night visit {Visits} of {S.nightVisits} (OWN-JOB-1: on its own job, none leaves by the clock)" : $"CW-17 patrol: night visit {Visits} of {S.nightVisits}; it loses him {S.visitStayH:0.0} game hours on"); }
                else if (hour >= end) visitNext = S.nightVisits;
            }
            if (Patrol2AtS < 0f && !held && RouteOnGround(S.patrol2Route) && S.patrol2On && !late && hour >= Evening(S.patrol2Hour)) { Patrol2AtS = now; SpawnPatrol(S.patrol2N, S.patrol2Route); }
            if (!Swarm) return;
            Live();
            if (S.ownJobOn) { OwnJobTick(); return; } // OWN-JOB-1: their own job, their own sight; none leaves by the clock
            if (!Left && hour >= leaveAtH) { Left = true; Life.Lost = true; { var e = RoutePoint(0, 9999f, out _); var o = Flat(e - r.SiteAt); Swarm.Target = e + (o.sqrMagnitude > 1f ? o.normalized : Vector3.forward) * 150f; } MarkWalkedOff(); Debug.Log($"CW-17 patrol: {Swarm.Alive} still alive lose him and walk off at {one.Clock.Face}"); }
            if (Left) GoneTick();
            if (!Left && Time.time - strongT > 0.5f)
            {
                strongT = Time.time; var pts = Routes[routeNow];
                // the route's own points first (past the fires), then the strongest fire
                if (S.patrolWalksRoute && wp < pts.Length)
                {
                    var w = Ld(pts[wp]); float near = float.MaxValue; for (int k = 0; k < Swarm.Count; k++) if (Swarm.IsAlive(k)) near = Mathf.Min(near, Flat(Swarm.Pos[k] - w).magnitude);
                    if (near < 7f || Swarm.Alive == 0) wp++; else { Swarm.Target = w; return; }
                }
                Swarm.Target = Strongest();
            }
        }

        // ---------------- day two: the thin dead stand ----------------
        void StandTick()
        {
            if (standDone || !S.standOn) return;
            if (!axe) { axe = FindAnyObjectByType<WoodAxe>(); return; }
            if (ns == null || !ns.Done || ns.Fall == null || r.T.Ground == null) return;
            if (!r.T.Ground.Contains(r.SiteAt.x, r.SiteAt.z) || Time.time < standNext) return; standNext = Time.time + 1f; standTries++;
            var rng = new System.Random(r.T.Seed * 131 + 17); var g = r.T.Ground; Vector3 best = Vector3.zero; float bs = float.MaxValue, bestRise = 0f; int tried = 0;
            float lo = Mathf.Min(S.standM.x, S.standM.y), hi = Mathf.Max(S.standM.x, S.standM.y), a0 = (float)rng.NextDouble() * 360f;
            // a place every tree of which lies in the ring (measured as the cleared zone measures), on the gentlest ground found
            for (int k = 0; k < 72; k++)
            {
                float ang = a0 + k * 5f; var d = Quaternion.Euler(0f, ang, 0f) * Vector3.forward;
                for (float m = lo; m <= hi + 60f; m += 5f)
                {
                    var p = r.SiteAt + d * m; if (!g.Contains(p.x, p.z)) break; float z = r.ZoneDist(p); if (m == lo) standRays++;
                    if (z < lo + 12f || z > hi - 12f) continue; tried++;
                    float y = r.T.Gen.Height(p.x, p.z), slope = 0f; // the bare ground's own rise: gentle ground, and no farther from where he wakes than it must be
                    foreach (var o in new[] { Vector3.forward, Vector3.right, Vector3.back, Vector3.left }) { var q = p + o * 10f; slope = Mathf.Max(slope, Mathf.Abs(r.T.Gen.Height(q.x, q.z) - y)); }
                    if (float.IsNaN(slope) || float.IsNaN(y)) continue; float score = slope + Flat(p - r.SiteAt).magnitude * 0.02f; if (score < bs) { bs = score; bestRise = slope; best = new Vector3(p.x, G(p.x, p.z), p.z); }
                }
            }
            if (bs == float.MaxValue) { StandNote = $"no place found in the ring (try {standTries}: {standRays} of 72 lines had ground at {lo:0} m, {tried} places in the ring): no stand planted"; if (standTries >= 20) { standDone = true; Debug.LogWarning("CW-17 stand: " + StandNote); } standRays = 0; return; }
            standDone = true;
            StandAt = best; var NS = ns.Settings; float butt = S.standButtCm > 0f ? S.standButtCm : NS.snagCm, top = S.standTopCm > 0f ? S.standTopCm : NS.snagTopCm, h = S.standH > 0f ? S.standH : NS.snagH;
            var at = best; float gapLo = Mathf.Min(S.standGapM.x, S.standGapM.y), gapHi = Mathf.Max(S.standGapM.x, S.standGapM.y);
            for (int i = 0; i < S.standN; i++)
            {
                for (int t = 0; t < 12; t++)
                {
                    var c = i == 0 ? best : Stand.Count > 0 ? Stand[rng.Next(Stand.Count)].At + Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f) * Vector3.forward * Mathf.Lerp(gapLo, gapHi, (float)rng.NextDouble()) : best;
                    if (!g.Contains(c.x, c.z)) continue; float z = r.ZoneDist(c); if (z < lo || z > hi) continue;
                    bool close = false; foreach (var s in Stand) if (Flat(s.At - c).magnitude < gapLo) { close = true; break; }
                    if (close) continue;
                    c.y = G(c.x, c.z); var tree = axe.PlantAt(c, butt * Mathf.Lerp(0.85f, 1.1f, (float)rng.NextDouble()), top, h * Mathf.Lerp(0.85f, 1.15f, (float)rng.NextDouble()), "dead tree");
                    Stand.Add(tree); ns.Fall.Add(tree, true); break;
                }
            }
            StandNote = $"{Stand.Count} thin dead trees ({butt:0} cm at the butt, {h:0.0} m) around a spot {Flat(best - r.SiteAt).magnitude:0} m from the wake spot, {r.ZoneDist(best):0} m from the nearest crash fire; ground rise over 10 m there {bestRise:0.0} m; {tried} places looked at";
            Debug.Log("CW-17 stand: " + StandNote);
        }

        // LOOK-AT-1: all that F could do here now, for the one arbiter (Core/FPick): the rifle, every case and every sleeper's box in reach
        bool CaseNear(Case c) { if (c == null || c.Empty || !Cases.Contains(c) || !one || one.Valley == null || !one.Valley.Player || CrashWatchDeath.Down) return false; var me = one.Valley.Player.transform.position; return Flat(c.At - me).magnitude <= S.ammoReachM && Mathf.Abs(c.At.y - me.y) < 2.2f; }
        void Offers(List<GE.Survival.Core.FPick.Offer> to)
        {
            if (!r || !r.CrashLaid || one == null) return;
            if (RifleInReach()) to.Add(new GE.Survival.Core.FPick.Offer { Kind = "rifle", What = rifleLie, Root = rifleBody ? rifleBody : rifleLie });
            foreach (var c in Cases) if (CaseNear(c)) to.Add(new GE.Survival.Core.FPick.Offer { Kind = "ammo_case", What = c, Root = c.Root });
            if (HoldFTakesMore) foreach (var b in Boxes) if (b.In && b.Rifle > 0) to.Add(new GE.Survival.Core.FPick.Offer { Kind = "sleepers_box", What = b, Root = b.Root });
        }
        /// <summary>What this part's F is for: with the arbiter its winner, if it is this part's; else null</summary>
        object Picked => GE.Survival.Core.FPick.Wins(this) ? GE.Survival.Core.FPick.What : null;
        // one of each kind for the check of every two kinds (CwProbeLookPairs)
        GE.Survival.Core.FPick.Laid LayRifle(Vector3 at)
        {
            bool had = HasRifle, gunOn = Gun && Gun.enabled; var was = rifleLie; var wasBody = rifleBody; var wasAt = RifleAt;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(go.GetComponent<Collider>()); go.name = "Rifle (laid for the check)"; go.transform.position = at + Vector3.up * 0.06f; go.transform.localScale = new Vector3(0.9f, 0.08f, 0.12f);
            HasRifle = false; rifleLie = go.transform; rifleBody = null; RifleAt = at; var lie = go.transform;
            return new GE.Survival.Core.FPick.Laid { What = lie, LookAt = () => at + Vector3.up * 0.06f, State = () => lie ? "lies" : "taken", Away = () => { if (lie) Destroy(lie.gameObject); rifleLie = was; rifleBody = wasBody; RifleAt = wasAt; HasRifle = had; if (Gun) Gun.enabled = gunOn; BodyRifle(had); } };
        }
        GE.Survival.Core.FPick.Laid LayCase(Vector3 at)
        {
            AddCase("check", at, 0f, "magazines x2"); var c = Cases[Cases.Count - 1];
            return new GE.Survival.Core.FPick.Laid { What = c, LookAt = () => c.At, State = () => $"{c.Left.Count} {c.Mags}", Away = () => { Cases.Remove(c); if (c.Root) Destroy(c.Root.gameObject); } };
        }
        GE.Survival.Core.FPick.Laid LayBox(Vector3 at)
        {
            var root = new GameObject("Ammo box (laid for the check)").transform; root.position = at;
            var b = new SleeperBox { Root = root, Rifle = BoxFullMags, Laid = true, Seated = true, Closed = Prop("CF_AmmoCase_Closed", root), Open = Prop("CF_AmmoCase_Open", root) }; if (b.Open) b.Open.SetActive(false); Boxes.Add(b);
            // what the box gives by itself while he stands at it is not F's doing: only F's presses and beats on it are its state here
            return new GE.Survival.Core.FPick.Laid { What = b, LookAt = () => at + Vector3.up * 0.2f, State = () => b.ByF.ToString(), Away = () => { Boxes.Remove(b); if (b.Root) Destroy(b.Root.gameObject); } };
        }
        void Update()
        {
            if (!r || !r.CrashLaid || one == null) return;
            GunTick(); SleeperBoxTick();
            if (GE.Survival.Core.FPick.Down(this))
            {
                if (GE.Survival.Core.FPick.On) { var what = Picked; if (what != null && ReferenceEquals(what, rifleLie)) TakeRifle(); else if (what is Case pc && CaseNear(pc)) TakeCase(pc); else if (what is SleeperBox pb) pb.ByF++; }
                else if (RifleInReach()) TakeRifle(); else if (!LoopInventory.CoreOwnsF) { var c = CaseInReach(); if (c != null) TakeCase(c); }
            }
            PatrolTick(); StandTick();
        }

        void OnGUI()
        {
            if (!Armed || !inv || GE.Survival.Core.OldHud.Off) return;
            var st = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerCenter, fontSize = 15 }; st.normal.textColor = new Color(1f, 1f, 1f, 0.8f);
            bool pick = GE.Survival.Core.FPick.On; object won = pick ? Picked : null; var c = pick ? won as Case : CaseInReach(); if (pick ? won != null && ReferenceEquals(won, rifleLie) : RifleInReach()) GUI.Label(new Rect(0f, Screen.height * 0.5f + 40f, Screen.width, 24f), "a rifle: F to take", st); else if (c != null) GUI.Label(new Rect(0f, Screen.height * 0.5f + 40f, Screen.width, 24f), "an ammo case: F to take", st);
            if (!Gun.enabled && HasRifle && !LoopModes.Active) GUI.Label(new Rect(0f, Screen.height - 44f, Screen.width, 22f), "the same number key again: hands empty, the rifle out", st);
        }
    }
}
