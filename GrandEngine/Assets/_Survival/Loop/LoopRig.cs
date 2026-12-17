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
        public readonly HashSet<int> BurntIds = new HashSet<int>(); // LOOP-E: pieces of burnt trees (the bench refuses them)
        [System.NonSerialized] public bool GateHold;          // the gate holds the strike instead of the mouse
        [System.NonSerialized] public WoodAxe.Standing GateTree; // the gate: the hands work this tree (no aim)

        bool dig2Echo; WoodFireRig rig; WoodAxe axe; NightScene ns; OneRig one; MoveBody body; LoopCraft craft;
        bool saidCloser; WoodAxe.Standing plantedFor; float swingT, startedAt = -1f, noteUntil; int paintedN = -1;
        readonly Dictionary<WoodAxe.Standing, int> struck = new Dictionary<WoodAxe.Standing, int>();
        readonly Dictionary<WoodAxe.Standing, int> falling = new Dictionary<WoodAxe.Standing, int>(); // tree -> the last piece id before it fell
        Material burntMat;

        void Say(string s) { Note = s; noteUntil = Time.unscaledTime + 3f; if (rig) rig.Say(s); }

        void Update()
        {
            if (!rig) { rig = GetComponent<WoodFireRig>(); ns = GetComponent<NightScene>(); craft = GetComponent<LoopCraft>(); one = FindAnyObjectByType<OneRig>(); if (!GetComponent<LoopSwing>()) gameObject.AddComponent<LoopSwing>(); if (!GetComponent<LoopHaul>()) { var hl = gameObject.AddComponent<LoopHaul>(); hl.settings = settings; } } // step F's haul in any loop scene
            if (!axe) axe = GetComponent<WoodAxe>();
            if (!dig2Echo && one != null) { var d2 = FindAnyObjectByType<GE.Survival.Dig2.Dig2Rig>(); if (d2) { d2.Echo = s => { if (rig) rig.Say(s, 2f); }; dig2Echo = true; } } // AUDIT 12-17 (Lead): the hidden dig panel's words (an axe miss, "too far") on the top line
            if (!settings || !rig || !rig.Ready || !axe || one == null || one.Valley == null || one.Valley.Player == null) return;
            if (!body) body = one.Valley.Player.GetComponent<MoveBody>();
            // WOOD-4: the four names on screen; the big stem's cuts (logLenM) are rounds, so the axe splits them into split logs
            GE.Survival.Hold.HoldPiece.Words = WoodFire.NameOf; axe.RoundMaxM = settings.logLenM * 1.6f;
            if (startedAt < 0f) startedAt = Time.time;

            // hands only: no tool swings without an axe in the kit
            if (HandsOnly) one.Dig.UseInput = false;

            PlantBurnt();
            Scatter();
            int nb = 0; foreach (var t in axe.Trees) if (t.Burnt) nb++; if (nb != paintedN) { paintedN = nb; Look(); } // burnt trees placed by anyone get the look
            Run();
            if (RunOver) return;
            if (craft && craft.AxeInHand) { Working = null; swingT = 0f; HandHint = ""; } else Hands();
            Shaking();
            // LOOP-E: a burnt tree felled any way (the axe too) shatters
            foreach (var t in axe.Trees) if (t.Burnt && t.Falling && !falling.ContainsKey(t)) { int mx = 0; foreach (var pc in rig.W.Pieces) mx = Mathf.Max(mx, pc.Id); falling[t] = mx; struck.Remove(t); BurntFelled++; }
            Broken();
        }

        public bool HandsOnly => one != null && one.Dig && ns && !ns.Has("axe");
        public bool HasMatches => rig && (rig.Matches > 0 || (ns && ns.Has("matches")));
        void LateUpdate()
        {
            if (!settings || !rig || !rig.Ready || one == null || one.Valley == null || one.Valley.Player == null) return;
            Help();
            // the pick and the shovel are not in this loop (the axe is made by hand: LOOP-E)
            foreach (Transform c in one.Valley.Player.transform) if ((c.name == "Pick" && !ns.Has("pick") || c.name == "Shovel" && !ns.Has("shovel")) && c.gameObject.activeSelf) c.gameObject.SetActive(false);
        }

        // the key hints: only keys for what the player has (Lead 12-17). Written after the fire rig's and One's own (they rewrite it
        // on H and on R); Text skips a set with the same string, so every frame is cheap.
        public string HelpNow { get; private set; } = "";
        void Help()
        {
            if (one.Snow == null || !one.Snow.HelpReady) return;
            bool hands = HandsOnly, m = HasMatches;
            { var ex = rig.ExtraHelpText(); if (ex.Contains("to chop")) rig.SetExtraHelp("axe", null); if (ex.Contains("the tool bar")) rig.SetExtraHelp("tools", null); } // WoodAxe adds them once (its 5 key is off here)
            rig.SetExtraHelp("loopaxe", hands ? null : "the axe: its bar key puts it in the hand, hold left mouse to chop (thin dead trees fall; a burnt one in a few strikes)");
            if (craft) rig.SetExtraHelp("byhand", "B: the pack, and BY HAND: the axe (a stick + a flake), the bench (a ghost, then thin dead wood carried to it)   F on an edge rock with a cobble: a flake");
            rig.SetExtraHelp("loop", $"hold left mouse on a burnt tree: break it by hand ({settings.strikesToFell} strikes)");
            bool inv = GetComponent<LoopInventory>();
            if (inv) rig.SetExtraHelp("inventory", "F: a one-hand thing into the inventory (bigger: into the arms)   hold F: all of that kind in reach   1-0: one from the bar in the hand   B: the pack");
            string t;
            if (rig.FullHelp)
            {
                var lines = OneRig.Help.Replace("F fire here", "").Replace("5 calm  6 snowfall  7 blizzard  8 clear   [ ] turn the wind", one.DebugKeysNeedAlt ? "Alt+5..8 weather   Alt+[ ] wind" : "5 calm  6 snowfall  7 blizzard  8 clear   [ ] turn the wind").Split('\n');
                if (lines.Length > 0) { int bar = lines[0].IndexOf('|'); if (bar > 0) lines[0] = lines[0].Substring(0, bar).TrimEnd(); } // the dig keys are off in the loop
                var keys = WoodFireRig.KeysHelp; if (!m) keys = keys.Replace("     C match", "");
                t = string.Join("\n", lines) + "\n" + keys + "     F3 weather rows" + rig.ExtraHelpText();
            }
            else
            {
                t = WoodFireRig.ShortHelp; if (!m) t = t.Replace("    C match", "");
                if (inv) t = t.Replace("    H help", "    hold F all    1-0 bar    B pack    H help");
                t = t.Replace("    H help", craft && craft.AxeInHand ? "    hold left mouse: chop    H help" : "    hold left mouse: break a burnt tree    H help");
                if (craft && craft.Hint != "") t += "      " + craft.Hint;
                if (HandHint != "") t += "      " + HandHint;
            }
            QHint = QSays(); if (QHint != "") t += "      " + QHint;
            HelpNow = t; one.Snow.SetHelp(t); HelpSize();
        }

        // Lead 12-17: the help line was too small to read at 720p: scaled by helpScale (live) from the snow rig's own size; its box grows
        // with it (bottom-left as before). The snow rig is not edited: its help Text is found once and sized from here.
        static readonly System.Reflection.FieldInfo helpField = typeof(GE.Survival.Snow.SnowRig).GetField("help", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        UnityEngine.UI.Text helpText; int helpBase; Vector2 helpBox; float helpScaled = -1f;
        void HelpSize()
        {
            if (!helpText) { helpText = helpField != null ? helpField.GetValue(one.Snow) as UnityEngine.UI.Text : null; if (!helpText) return; helpBase = helpText.fontSize; helpBox = helpText.rectTransform.sizeDelta; helpScaled = -1f; }
            // lower-left above the stamina/warmth bars, wrapped to end before the inventory bar's left edge (bottom centre): more lines, never under it
            var cv = helpText.canvas; float cw = cv ? cv.pixelRect.width / Mathf.Max(0.01f, cv.scaleFactor) : Screen.width;
            var lin = GetComponent<LoopInventory>(); float barHalf = lin ? lin.BarHalfWidthPx : 0f;
            float left = helpText.rectTransform.anchoredPosition.x, room = (barHalf > 0f ? cw * 0.5f - barHalf : cw * 0.5f) - settings.helpGapPx - left;
            float k = Mathf.Max(0.5f, settings.helpScale), wide = Mathf.Clamp(room, 200f, helpBox.x * k);
            if (Mathf.Approximately(k, helpScaled) && Mathf.Approximately(wide, helpText.rectTransform.sizeDelta.x)) return; helpScaled = k;
            helpText.fontSize = Mathf.RoundToInt(helpBase * k); helpText.horizontalOverflow = UnityEngine.HorizontalWrapMode.Wrap; helpText.verticalOverflow = UnityEngine.VerticalWrapMode.Overflow;
            helpText.rectTransform.sizeDelta = new Vector2(wide, helpBox.y * k);
        }

        // Lead 12-17 (Coder 4's bot missed the fire with Q): while he holds wood, the help says before he presses what Q will do, from the
        // rig's own fire test (WoodFireRig.FireNearAim: a burning group within feedReachM of the crosshair point), not a copy of it
        public string QHint { get; private set; } = "";
        static readonly System.Reflection.MethodInfo fireNearAim = typeof(WoodFireRig).GetMethod("FireNearAim", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        public bool QFeeds => rig && fireNearAim != null && rig.Dragged == null && fireNearAim.Invoke(rig, null) != null;
        string QSays()
        {
            if (!rig || (rig.Hands.Count == 0 && rig.Dragged == null)) return "";
            return QFeeds ? "hold Q: on the fire" : "hold Q: drop here";
        }

        // ---------------- the burnt patch (test scene) ----------------
        // a new forest (the start, R), not the first tree felled: a felled tree leaves Trees at the end of its fall, which changed
        // Trees[0] (the burnt trees were planted again then)
        public static bool NewForest(WoodAxe axe, ref WoodAxe.Standing mark)
        {
            if (axe == null || axe.Trees.Count == 0) return false;
            var first = axe.Trees[0]; if (first == mark) return false;
            bool fresh = mark == null || !mark.Falling; mark = first; return fresh;
        }
        // the general scatter (Items/WoodScatter, any ground host): the land here, the trees of the forest (burnt ones too), bare round the fire
        public GE.Survival.Items.WoodScatter TheScatter { get; private set; }
        void Scatter()
        {
            if (settings.scatter == null || !settings.scatter.on || !ns) return;
            if (TheScatter == null) { var g = one.Valley.Ground; TheScatter = new GE.Survival.Items.WoodScatter(settings.scatter, rig, (x, z) => g.SurfaceHeight(x, z), ns.Settings ? ns.Settings.seed * 31 + 11 : 31); }
            TheScatter.Bare = ns.Camp; TheScatter.Under.Clear();
            foreach (var t in axe.Trees) if (!t.Falling) TheScatter.Under.Add((t.At, t.ButtCm / 200f));
            TheScatter.Tick(one.Valley.Player.transform.position);
        }
        void PlantBurnt()
        {
            if (settings.burntCount <= 0 || axe.Trees.Count == 0 || !ns) return;
            if (!NewForest(axe, ref plantedFor)) return; // planted for this forest (a restart plants a new one)
            Burnt.Clear(); shakes.Clear(); struck.Clear(); falling.Clear(); Working = null;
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
        // LOOP-C fix (director's play 12-17): the tree nearest the screen centre (the camera's own look, from the camera) wins among those
        // within reachM of the body (flat, to the bark). Out of reach, the nearest-to-centre tree in view is kept as Seen (for "closer").
        public WoodAxe.Standing Seen { get; private set; } public float SeenM { get; private set; }
        public string HandHint { get; private set; } = "";
        WoodAxe.Standing InReach()
        {
            Seen = null; SeenM = 0f;
            var cam = one.Valley.Camera && one.Valley.Camera.Cam ? one.Valley.Camera.Cam : Camera.main; if (!cam) return null;
            var p = one.Valley.Player.transform.position; var c = cam.transform.position; var f = cam.transform.forward; f.y = 0f; if (f.sqrMagnitude < 1e-4f) return null; f.Normalize();
            WoodAxe.Standing best = null; float ba = float.MaxValue, sa = float.MaxValue;
            foreach (var t in axe.Trees)
            {
                if (t.Falling) continue;
                var d = t.At - p; d.y = 0f; float dist = d.magnitude - t.ButtCm * 0.005f;
                var dc = t.At - c; dc.y = 0f; float ang = dc.sqrMagnitude < 1e-4f ? 0f : Vector3.Angle(f, dc);
                // the trunk's own width widens the cone a little when near (a 30 cm trunk at 1 m is 8 deg either side)
                float half = settings.aimDeg + Mathf.Atan2(t.ButtCm * 0.005f, Mathf.Max(0.3f, dc.magnitude)) * Mathf.Rad2Deg;
                if (ang > half) continue;
                if (dist <= settings.reachM) { if (ang < ba) { ba = ang; best = t; } }
                else if (dist <= settings.closerM && ang < sa) { sa = ang; Seen = t; SeenM = dist; }
            }
            return best;
        }
        // a strike lands: the trunk shakes (no sound; cheap)
        readonly Dictionary<WoodAxe.Standing, (Quaternion rest, float t)> shakes = new Dictionary<WoodAxe.Standing, (Quaternion, float)>();
        readonly List<WoodAxe.Standing> shakeDone = new List<WoodAxe.Standing>();
        public int Shakes { get; private set; }
        void Shake(WoodAxe.Standing t)
        {
            if (t == null || !t.Go) return; Shakes++;
            var rest = shakes.TryGetValue(t, out var was) ? was.rest : t.Go.transform.rotation; shakes[t] = (rest, Time.time);
        }
        void Shaking()
        {
            shakeDone.Clear();
            foreach (var kv in shakes)
            {
                var t = kv.Key; if (t == null || !t.Go || t.Falling) { shakeDone.Add(t); continue; }
                float a = Time.time - kv.Value.t, dur = settings.shakeS;
                if (a >= dur) { t.Go.transform.rotation = kv.Value.rest; shakeDone.Add(t); continue; }
                var me = one.Valley.Player.transform.position - t.At; me.y = 0f; var axis = Vector3.Cross(Vector3.up, me.sqrMagnitude > 1e-4f ? me.normalized : Vector3.forward);
                float deg = -settings.shakeDeg * Mathf.Sin(a / dur * Mathf.PI * 3f) * (1f - a / dur); // pushed away, back, and settling
                t.Go.transform.rotation = Quaternion.AngleAxis(deg, axis) * kv.Value.rest;
            }
            foreach (var t in shakeDone) { if (t != null && t.Go && !t.Falling && shakes.TryGetValue(t, out var v)) t.Go.transform.rotation = v.rest; shakes.Remove(t); }
        }

        // LoopSwing (the body's fist swing): how far into this swing (0..1, 1 = the contact), and when the last one landed
        public float FistPhase => FistNeed > 0f && Working != null && swingT > 0f ? Mathf.Clamp01(swingT / FistNeed) : 0f;
        public float FistNeed { get; private set; }
        public float FistHitAt { get; private set; } = -10f;
        void Hands()
        {
            var t = GateTree != null && !GateTree.Falling && axe.Trees.Contains(GateTree) ? GateTree : InReach(); Working = t;
            // the hold counts from the press that locks the cursor (WalkerInput locks it on that press); not while the pack or the
            // bench's list has the cursor
            var inv = GetComponent<LoopInventory>();
            bool free = !(inv && inv.PackShown) && !(craft && craft.ListShown && Cursor.lockState != CursorLockMode.Locked);
            bool hold = GateHold || (Mouse.current != null && Mouse.current.leftButton.isPressed && free && (Application.isFocused || Application.isBatchMode));
            if (!hold) { swingT = 0f; HandHint = ""; Strikes = t != null && struck.TryGetValue(t, out var k) ? k : 0; return; }
            if (t == null)
            {
                swingT = 0f; Strikes = 0;
                HandHint = Seen != null ? $"closer: the {(Seen.Burnt ? "burnt tree" : "tree")} is {SeenM:0.0} m away (reach {settings.reachM:0.0} m)" : "";
                if (Seen != null && Seen.Burnt && !saidCloser) { saidCloser = true; Say(HandHint); }
                else if (Seen == null && !saidCloser) { saidCloser = true; Say("nothing to strike in reach"); } // AUDIT 12-17: a punch at nothing answers
                return;
            }
            saidCloser = false;
            Strikes = struck.TryGetValue(t, out var n) ? n : 0;
            float need = settings.swingS * (body ? body.SwingTimeMul : 1f); FistNeed = need;
            if (!t.Burnt) { HandHint = "too strong for bare hands"; if (swingT == 0f) Say("too strong for bare hands"); swingT += Time.deltaTime; if (swingT >= need) { swingT -= need; FistHitAt = Time.time; } return; }
            HandHint = $"burnt tree: {n} / {settings.strikesToFell}";
            swingT += Time.deltaTime; if (swingT < need) return;
            swingT = 0f; FistHitAt = Time.time; // the contact frame (LoopSwing lands the fist here)
            if (body && body.Stamina < settings.staminaPerStrike) { Say("too tired to strike"); return; }
            if (body)
            {
                float before = body.Stamina, spent0 = body.StaminaSpent; body.Swing(need); // the body's swing holds the refill
                body.Stamina = Mathf.Max(0f, before - settings.staminaPerStrike); body.StaminaSpent = spent0 + (before - body.Stamina); // the cost: staminaPerStrike, not the tools' swingCost
                if (body.Stamina <= 0f) body.Exhausted = true;
            }
            n++; struck[t] = n; Strikes = n; StrikesAll++; Shake(t); HandHint = $"burnt tree: {n} / {settings.strikesToFell}";
            if (n < settings.strikesToFell) { Say($"burnt tree: {n} / {settings.strikesToFell}"); return; }
            // down: the axe's own fall (one swing short of its need, then the hit)
            int maxId = 0; foreach (var pc in rig.W.Pieces) maxId = Mathf.Max(maxId, pc.Id);
            falling[t] = maxId; struck.Remove(t); BurntFelled++;
            t.Swings = Mathf.Max(0, t.Need - 1); axe.GateTree = t; axe.Hit(t.At + Vector3.up); axe.GateTree = null;
            Say("the burnt tree cracks and falls");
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
                foreach (var p in ps) if (p.Id > kv.Value && !p.Held && p.Len > settings.pieceLenM * (1f + settings.pieceLenJitter)) longOnes.Add(p);
                var rng = new System.Random(kv.Value * 31 + BurntFelled);
                float R() => (float)rng.NextDouble() * 2f - 1f; // -1..1
                foreach (var p in longOnes)
                {
                    // shattered, not sawn: uneven lengths round pieceLenM, each piece turned and pushed off the line a little
                    int n = Mathf.Max(2, Mathf.CeilToInt(p.Len / settings.pieceLenM));
                    var w = new float[n]; float sum = 0f; for (int i = 0; i < n; i++) { w[i] = 1f + settings.pieceLenJitter * R(); sum += w[i]; }
                    var dir = (p.B - p.A).normalized; var side = Vector3.Cross(Vector3.up, dir); if (side.sqrMagnitude < 1e-4f) side = Vector3.right; side.Normalize();
                    ps.Remove(p); float along = 0f;
                    for (int i = 0; i < n; i++)
                    {
                        float len = p.Len * w[i] / sum;
                        var mid = p.A + dir * (along + len * 0.5f) + side * (settings.scatterM * R()) + dir * (settings.scatterM * 0.5f * R());
                        along += len + 0.03f;
                        var d = Quaternion.AngleAxis(settings.scatterDeg * R(), Vector3.up) * dir;
                        var pc = rig.W.MakeOf("stick", p.Cm, len, // WOOD-4: a burnt tree breaks into sticks (its own thickness burns as it is)
                             rig.startWet * 0.5f, mid - d * len * 0.5f, mid + d * len * 0.5f); ps.Add(pc); rig.PlaceAt(pc, mid, d);
                    }
                }
            }
            foreach (var t in done) { int from = falling[t]; foreach (var p in rig.W.Pieces) if (p.Id > from) BurntIds.Add(p.Id); falling.Remove(t); }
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
