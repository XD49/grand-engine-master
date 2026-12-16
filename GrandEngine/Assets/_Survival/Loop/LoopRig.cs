using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Move;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop
{
    // LOOP-C (first loop, tier 0; Lead 12-17). Sits beside NightScene on the WoodFireRig object. No FireScene edits beyond the
    // Burnt flag (WoodAxe.Standing.Burnt):
    //   hands only: while the kit has no axe the dig rig takes no input and shows no tool (it stays on: the valley's restart and the
    //     cold body wait on it being bound);
    //   a thin BURNT tree breaks by hand: hold the left mouse on one in reach, a strike every swingS, each costs staminaPerStrike;
    //     after strikesToFell the axe's own fall brings it down, then it breaks into pieceLenM pieces by itself. A tree that is not
    //     burnt says "too strong for bare hands";
    //   the run: the starter fire dead (no flame, no ember near the camp: NightScene's CampDead test) = a grey screen; R starts
    //     again (OneRig's restart). Death is Night1's own: you wake by the fire, the clock runs, what you carried lies where you fell;
    //   the test scene plants the burnt patch (burntCount > 0) round the camp, upwind, inside the snags.
    [DefaultExecutionOrder(10000)] // after the dig rig's LateUpdate (it shows its tool there)
    public sealed class LoopRig : MonoBehaviour
    {
        public LoopSettings settings;
        public bool RunOver { get; private set; }
        public int Strikes { get; private set; }             // on the tree being worked
        public int StrikesAll { get; private set; }
        public int BurntFelled { get; private set; }
        public WoodAxe.Standing Working { get; private set; }  // the tree the hands are on (burnt or not)
        public string Note { get; private set; } = "";
        public readonly List<WoodAxe.Standing> Burnt = new List<WoodAxe.Standing>();
        [System.NonSerialized] public bool GateHold;          // the gate holds the strike instead of the mouse
        [System.NonSerialized] public WoodAxe.Standing GateTree; // the gate: the hands work this tree (no aim)

        WoodFireRig rig; WoodAxe axe; NightScene ns; OneRig one; MoveBody body;
        WoodAxe.Standing plantedFor; float swingT, startedAt = -1f, noteUntil; int paintedN = -1;
        readonly Dictionary<WoodAxe.Standing, int> struck = new Dictionary<WoodAxe.Standing, int>();
        readonly Dictionary<WoodAxe.Standing, int> falling = new Dictionary<WoodAxe.Standing, int>(); // tree -> the last piece id before it fell
        Material burntMat;

        void Say(string s) { Note = s; noteUntil = Time.unscaledTime + 3f; if (rig) rig.Say(s); }

        void Update()
        {
            if (!rig) { rig = GetComponent<WoodFireRig>(); ns = GetComponent<NightScene>(); one = FindAnyObjectByType<OneRig>(); }
            if (!axe) axe = GetComponent<WoodAxe>();
            if (!settings || !rig || !rig.Ready || !axe || one == null || one.Valley == null || one.Valley.Player == null) return;
            if (!body) body = one.Valley.Player.GetComponent<MoveBody>();
            if (startedAt < 0f) startedAt = Time.time;

            // hands only: no tool swings without an axe in the kit
            if (HandsOnly) one.Dig.UseInput = false;

            PlantBurnt();
            int nb = 0; foreach (var t in axe.Trees) if (t.Burnt) nb++; if (nb != paintedN) { paintedN = nb; Look(); } // burnt trees placed by anyone get the look
            Run();
            if (RunOver) return;
            Hands();
            Broken();
        }

        public bool HandsOnly => one != null && one.Dig && ns && !ns.Has("axe");
        void LateUpdate()
        {
            if (!HandsOnly || one.Valley == null || one.Valley.Player == null) return;
            foreach (Transform c in one.Valley.Player.transform) if ((c.name == "Pick" || c.name == "Shovel") && c.gameObject.activeSelf) c.gameObject.SetActive(false);
        }

        // ---------------- the burnt patch (test scene) ----------------
        void PlantBurnt()
        {
            if (settings.burntCount <= 0 || axe.Trees.Count == 0 || !ns) return;
            var first = axe.Trees[0]; if (first == plantedFor) return; // planted for this forest (a restart plants a new one)
            plantedFor = first; Burnt.Clear(); struck.Clear(); falling.Clear(); Working = null;
            var camp = ns.Camp; var up = ns.Upwind.sqrMagnitude > 0.01f ? ns.Upwind.normalized : Vector3.forward;
            var rng = new System.Random(ns.Settings ? ns.Settings.seed * 7 + 3 : 7);
            for (int i = 0; i < settings.burntCount; i++)
            {
                float u = settings.burntCount > 1 ? i / (settings.burntCount - 1f) : 0.5f;
                float deg = Mathf.Lerp(-settings.burntSpreadDeg, settings.burntSpreadDeg, u) + ((float)rng.NextDouble() - 0.5f) * 10f;
                float m = Mathf.Lerp(settings.burntFromM, settings.burntToM, (float)rng.NextDouble());
                var at = camp + Quaternion.Euler(0f, deg, 0f) * up * m; at.y = one.Valley.Ground.SurfaceHeight(at.x, at.z);
                var t = axe.PlantAt(at, settings.burntButtCm, settings.burntTopCm, settings.burntH, "burnt"); t.Burnt = true; Burnt.Add(t);
            }
            paintedN = -1;
        }
        void Look()
        {
            if (!burntMat) { burntMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Burnt bark (LOOP-C)" }; burntMat.SetFloat("_Smoothness", 0.05f); }
            burntMat.SetColor("_BaseColor", settings.burntColor);
            foreach (var t in axe.Trees) if (t.Burnt && t.Go) foreach (var r in t.Go.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = burntMat;
        }

        // ---------------- hands ----------------
        WoodAxe.Standing InReach()
        {
            var cam = Camera.main; if (!cam) return null;
            var p = one.Valley.Player.transform.position; var f = cam.transform.forward; f.y = 0f; if (f.sqrMagnitude < 1e-4f) return null; f.Normalize();
            WoodAxe.Standing best = null; float bd = float.MaxValue;
            foreach (var t in axe.Trees)
            {
                if (t.Falling) continue;
                var d = t.At - p; d.y = 0f; float dist = d.magnitude - t.ButtCm * 0.005f;
                if (dist > settings.reachM || Vector3.Angle(f, d) > settings.aimDeg) continue;
                if (dist < bd) { bd = dist; best = t; }
            }
            return best;
        }

        void Hands()
        {
            var t = GateTree != null && !GateTree.Falling && axe.Trees.Contains(GateTree) ? GateTree : InReach(); Working = t;
            bool hold = GateHold || (Mouse.current != null && Mouse.current.leftButton.isPressed && Cursor.lockState == CursorLockMode.Locked);
            if (t == null || !hold) { swingT = 0f; Strikes = t != null && struck.TryGetValue(t, out var k) ? k : 0; return; }
            Strikes = struck.TryGetValue(t, out var n) ? n : 0;
            if (!t.Burnt) { if (swingT == 0f) Say("too strong for bare hands"); swingT += Time.deltaTime; return; }
            float need = settings.swingS * (body ? body.SwingTimeMul : 1f);
            swingT += Time.deltaTime; if (swingT < need) return;
            swingT = 0f;
            if (body && body.Stamina < settings.staminaPerStrike) { Say("too tired to strike"); return; }
            if (body)
            {
                float before = body.Stamina, spent0 = body.StaminaSpent; body.Swing(need); // the body's swing holds the refill
                body.Stamina = Mathf.Max(0f, before - settings.staminaPerStrike); body.StaminaSpent = spent0 + (before - body.Stamina); // the cost: staminaPerStrike, not the tools' swingCost
                if (body.Stamina <= 0f) body.Exhausted = true;
            }
            n++; struck[t] = n; Strikes = n; StrikesAll++;
            if (n < settings.strikesToFell) { Say($"burnt tree: {n} / {settings.strikesToFell}"); return; }
            // down: the axe's own fall (one swing short of its need, then the hit)
            int maxId = 0; foreach (var pc in rig.W.Pieces) maxId = Mathf.Max(maxId, pc.Id);
            t.Swings = Mathf.Max(0, t.Need - 1); axe.GateTree = t; axe.Hit(t.At + Vector3.up); axe.GateTree = null;
            falling[t] = maxId; struck.Remove(t); BurntFelled++; Say("the burnt tree cracks and falls");
        }

        // a felled burnt tree breaks into pieces by itself (the long parts the fall left)
        readonly List<WoodAxe.Standing> done = new List<WoodAxe.Standing>();
        void Broken()
        {
            done.Clear();
            foreach (var kv in falling)
            {
                if (axe.Trees.Contains(kv.Key)) continue; // still falling
                done.Add(kv.Key);
                var ps = rig.W.Pieces; var longOnes = new List<WoodPiece>();
                foreach (var p in ps) if (p.Id > kv.Value && !p.Held && p.Len > settings.pieceLenM * 1.4f) longOnes.Add(p);
                foreach (var p in longOnes)
                {
                    int n = Mathf.Max(2, Mathf.RoundToInt(p.Len / settings.pieceLenM)); float len = p.Len / n;
                    var dir = (p.B - p.A).normalized; ps.Remove(p);
                    for (int i = 0; i < n; i++)
                    {
                        var a = p.A + dir * (len * i + 0.04f * i); var b = a + dir * len;
                        var pc = rig.W.MakeOf(WoodFire.KindOf(p.Cm), p.Cm, len, rig.startWet * 0.5f, a, b); ps.Add(pc); rig.PlaceAt(pc, (a + b) * 0.5f, dir);
                    }
                }
            }
            foreach (var t in done) falling.Remove(t);
        }

        // ---------------- the run ----------------
        public bool CampDead()
        {
            if (!ns) return false;
            if (ns.CampKw() > 0.05f) return false;
            var c = new Vector2(ns.Camp.x, ns.Camp.z);
            foreach (var p in rig.W.Pieces) if (!p.Held && p.AnyHot && Vector2.Distance(new Vector2(p.Mid.x, p.Mid.z), c) < 1.6f) return false;
            return true;
        }
        void Run()
        {
            bool dead = CampDead();
            if (RunOver && !dead) { RunOver = false; startedAt = Time.time; Say("a new start by a dying fire"); } // R laid it again
            if (!RunOver && dead && settings.runEndsWhenFireDies && Time.time - startedAt > settings.graceS) { RunOver = true; Debug.Log("LOOPC run over: the fire is dead"); }
        }

        void OnGUI()
        {
            if (!settings) return;
            if (RunOver)
            {
                GUI.color = new Color(0.25f, 0.25f, 0.25f, 0.92f); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = Color.white;
                var st = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.Max(18, Screen.height / 24) };
                GUI.Label(new Rect(0, Screen.height * 0.4f, Screen.width, Screen.height * 0.1f), "The fire is dead. The run is over.", st);
                st.fontSize = Mathf.Max(14, Screen.height / 40);
                GUI.Label(new Rect(0, Screen.height * 0.52f, Screen.width, Screen.height * 0.06f), "R  start again", st);
                return;
            }
            if (Working != null)
            {
                string s = Working.Burnt ? $"burnt tree  {Strikes} / {settings.strikesToFell}   hold left mouse" : "too strong for bare hands";
                var st = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.Max(13, Screen.height / 48) };
                GUI.Label(new Rect(0, Screen.height * 0.56f, Screen.width, 30), s, st);
            }
        }
    }
}
