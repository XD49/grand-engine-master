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
    //   TIER-0 (Lead 12-17): a THIN dead or burnt tree (butt fistMaxButtCm or thinner) comes down by hand: hold the left mouse on
    //     one in reach, a strike every swingS (the first of a hold draws back in fistQuickDrawS), each costs staminaPerStrike; after
    //     FistStrikes (fistAxeTimeX x the axe's own time on that tree) the axe's own fall brings it down WHOLE, as a felled Night1
    //     tree (no shattering). A thicker tree says "too strong for bare hands". Wood of a felled tree wholeTreeMinM or longer reads
    //     "thin tree": dragged home whole (the fire rig's drag), burnt whole, or cut by length with the axe;
    //   the fallen thin dead tree by the camp (fallenCount, a stand-in for the host's own: LayFallen);
    //   the run: the starter fire dead (no flame, no ember near the camp: NightScene's CampDead test) = a grey screen; R starts
    //     again (OneRig's restart). Death is Night1's own: you wake by the fire, the clock runs, what you carried lies where you fell;
    //   the test scene plants the burnt patch (burntCount > 0) round the camp, upwind, inside the snags.
    [DefaultExecutionOrder(10000)] // after the dig rig's LateUpdate (it shows its tool there)
    public sealed class LoopRig : MonoBehaviour
    {
        public LoopSettings settings;
        [Tooltip("BUILD-PLAY-1: the director's wood rules (split a log at its end into sticks, shave a stick into kindling, the bench of sticks) and building: on in Survival_BuildPlay first, then here")] public bool buildPlayRules;
        public bool RunOver { get; private set; }
        public int Strikes { get; private set; }             // on the tree being worked
        public int StrikesAll { get; private set; }
        public int BurntFelled { get; private set; }
        public int HandFelled { get; private set; }          // TIER-0: thin trees brought down by the fist
        public readonly List<WoodAxe.Standing> Fallen = new List<WoodAxe.Standing>(); // TIER-0: the fallen thin trees laid round the camp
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

        /// <summary>TREE-HARM: the look-at's bar says how far a tree is, so no "3 / 12" (tree.harm and look.health_bar)</summary>
        public static bool Bar => TreeHarm.On && GE.Survival.Core.LookHealth.On;
        // the tree's one health in blows of these fists, whoever struck it (the last blow is the one that fells it)
        int Blows(WoodAxe.Standing t) { int all = FistStrikes(t); return Mathf.Clamp(Mathf.RoundToInt(t.Gone * all), 0, all - 1); }
        void Say(string s) { Note = s; noteUntil = Time.unscaledTime + 3f; if (rig) rig.Say(s, settings ? settings.wordS : 2f); }

        // AUDIT-STATICS-1: these three outlive the scene: a next Play, or a scene with wood and no LoopRig, must not call this dead rig
        void OnDisable() { if (WoodFire.NameHook == WholeName) WoodFire.NameHook = null; LoopInventory.WoodRules = false; GE.Survival.Hold.HoldPiece.Words = k => k; }
        void Update()
        {
            if (!rig) { rig = GetComponent<WoodFireRig>(); ns = GetComponent<NightScene>(); craft = GetComponent<LoopCraft>(); one = FindAnyObjectByType<OneRig>(); if (!GetComponent<LoopSwing>()) gameObject.AddComponent<LoopSwing>(); if (!GetComponent<LoopGrip>()) gameObject.AddComponent<LoopGrip>(); if (!GetComponent<LoopFeedback>()) gameObject.AddComponent<LoopFeedback>(); if (!GetComponent<LoopHaul>()) { var hl = gameObject.AddComponent<LoopHaul>(); hl.settings = settings; } } // step F's haul in any loop scene
            if (rig && settings) rig.fireStaysPut = !settings.carryFire; // FIX-PLAY 5: the torch back (NightScene turned it off at Start)
            if (!axe) axe = GetComponent<WoodAxe>();
            if (!dig2Echo && one != null) { var d2 = FindAnyObjectByType<GE.Survival.Dig2.Dig2Rig>(); if (d2) { d2.Echo = s => { if (rig) rig.Say(s, 2f); }; dig2Echo = true; } } // AUDIT 12-17 (Lead): the hidden dig panel's words (an axe miss, "too far") on the top line
            if (!settings || !rig || !rig.Ready || !axe || one == null || one.Valley == null || one.Valley.Player == null) return;
            if (!body) body = one.Valley.Player.GetComponent<MoveBody>();
            // CAM-CLIP: the camera's clip rules and the snow top under it, always on here
            var fcam = one.Valley.Camera;
            if (fcam && !fcam.GetComponentInParent<GE.Survival.Rig.PlayerRig>()) // ONE-1: on the one player the camera's numbers are his settings asset's alone
            {
                var want = settings.camClip ? settings.camClipSettings ?? new GE.Survival.Core.CamClip() : null; if (fcam.Clip != want) fcam.Clip = want;
                if (settings.camClip && fcam.SnowTop == null && one.Valley.Ground != null) { var gr = one.Valley.Ground; fcam.SnowTop = (x, z) => gr.SurfaceHeight(x, z); }
            }
            // WOOD-4: the four names on screen; the big stem's cuts (logLenM) are rounds, so the axe splits them into split logs
            GE.Survival.Hold.HoldPiece.Words = WoodFire.NameOf; axe.RoundMaxM = settings.logLenM * 1.6f;
            WoodFire.NameHook = WholeName;
            LoopInventory.WoodRules = buildPlayRules;
            if (buildPlayRules && !GetComponent<LoopWood>()) gameObject.AddComponent<LoopWood>().settings = settings; // BUILD-PLAY-1
            if (LogSplitRules.Split && !buildPlayRules && !GetComponent<LogSplit>()) gameObject.AddComponent<LogSplit>(); // WOOD-SPLIT-1 (wood.split_lengthwise)
            if (startedAt < 0f) startedAt = Time.time;

            // hands only: no tool swings without an axe in the kit
            if (HandsOnly) one.Dig.UseInput = false;

            PlantBurnt();
            LayFallenStandIn();
            Scatter();
            int nb = 0; foreach (var t in axe.Trees) if (t.Burnt) nb++; if (nb != paintedN) { paintedN = nb; Look(); } // burnt trees placed by anyone get the look
            Run();
            if (RunOver) return;
            if (craft && craft.AxeInHand || ShovelTool.InHand) { Working = null; swingT = 0f; HandHint = ""; } else Hands();
            Shaking();
            // a burnt tree felled any way (the axe too): its wood is marked burnt (the bench refuses it). TIER-0: nothing shatters
            foreach (var t in axe.Trees) if (t.Burnt && t.Falling && !falling.ContainsKey(t)) { int mx = 0; foreach (var pc in rig.W.Pieces) mx = Mathf.Max(mx, pc.Id); falling[t] = mx; struck.Remove(t); BurntFelled++; }
            Broken();
        }

        public bool HandsOnly => one != null && one.Dig && ns && !ns.Has("axe");
        public bool HasMatches => rig && (rig.Matches > 0 || (ns && ns.Has("matches")) || (GetComponent<LoopInventory>() is LoopInventory li && li.Inv != null && li.Inv.CountOf(LoopInventory.Match) > 0));
        void LateUpdate()
        {
            if (!settings || !rig || !rig.Ready || one == null || one.Valley == null || one.Valley.Player == null) return;
            Help();
            // the pick and the shovel are not in this loop (the axe is made by hand: LOOP-E); HAND-HOLD: the "Pick" box is drawn as
            // that axe while it is the bar's selected thing (LoopGrip puts it in the right hand)
            foreach (Transform c in one.Valley.Player.transform) if ((c.name == "Pick" && !ns.Has("pick") && !(craft && craft.AxeInHand) || c.name == "Shovel" && !ns.Has("shovel")) && c.gameObject.activeSelf) c.gameObject.SetActive(false);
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
            if (craft) rig.SetExtraHelp("byhand", LoopModes.PackKeyName + ": the pack, and BY HAND: the axe (a stick + a stone), the bench (a ghost, then thin dead wood carried to it)");
            rig.SetExtraHelp("loop", "hold left mouse on a thin dead or burnt tree: punch it down by hand (it falls whole: drag it home by one end, F)");
            bool inv = GetComponent<LoopInventory>();
            if (inv) rig.SetExtraHelp("inventory", "F: a one-hand thing into the inventory (bigger: into the arms)   hold F: all of that kind in reach   1-0: one from the bar in the hand   " + LoopModes.PackKeyName + ": the pack" + (LoopModes.Active ? "   Tab: the weapon, or back to work" : ""));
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
                if (inv) t = t.Replace("    H help", "    hold F all    1-0 bar    " + LoopModes.PackKeyName + " pack    H help");
                var liM = GetComponent<LoopInventory>(); // CAMP-ANYWHERE-1 follow-up (a): the left mouse says what it does with the matches selected
                if (MouseHint != null) t = t.Replace("    H help", "    " + MouseHint() + "    H help"); else // GUN-PLAY-3: the playground's own words (no "punch a thin tree")
                t = t.Replace("    H help", liM && liM.MatchInHand ? "    hold left mouse: strike a match on laid kindling    H help" : craft && craft.AxeInHand ? "    hold left mouse: chop    H help" : "    hold left mouse: punch a thin tree down    H help");
                if (craft && craft.Hint != "") t += "      " + craft.Hint;
                { var lw = GetComponent<LoopWood>(); if (lw && lw.Hint != "") t += "      " + lw.Hint; } // BUILD-PLAY-1: split / shave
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
            bool fresh = mark == null || mark.Build != first.Build; mark = first; return fresh; // 12-25 (ONE-WORLD-1): a new forest is a new BUILD of the stand. Before: any new first tree whose old one was not falling, so the crash world's clearing of the first tree read as a new forest and the camp planted twice after a restart
        }
        // the general scatter (Items/WoodScatter, any ground host): the land here, the trees of the forest (burnt ones too), bare round the fire
        public GE.Survival.Items.WoodScatter TheScatter { get; private set; } GE.Survival.Terrain.TerrainOne terr;
        void Scatter()
        {
            if (settings.scatter == null || !settings.scatter.on || !ns) return;
            if (!TreesSettled()) return; // BUILD-PLAY-1 (Coder 4's apron bug): no wood is laid until the trees have stood unchanged for a few frames
            if (TheScatter == null) { var g = one.Valley.Ground; TheScatter = new GE.Survival.Items.WoodScatter(settings.scatter, rig, (x, z) => g.SurfaceHeight(x, z), ns.Settings ? ns.Settings.seed * 31 + 11 : 31); }
            TheScatter.Bare = ns.Camp; TheScatter.Under.Clear();
            foreach (var t in axe.Trees) if (!t.Falling) TheScatter.Under.Add((t.At, WoodAxe.TrunkR(t))); // SIZE-C: the drawn trunk
            if (!terr) terr = FindAnyObjectByType<GE.Survival.Terrain.TerrainOne>(); if (terr && terr.Trees) terr.Trees.StandingNear(one.Valley.Player.transform.position, settings.scatter.realM + settings.scatter.cellM * 1.5f, TheScatter.Under); // WOOD-PLENTY-1 (Coder 4, the Lead's one-off grant 12-17): the start's and the map's own trees get under-tree wood too
            TheScatter.Tick(one.Valley.Player.transform.position);
        }
        // the forest's fingerprint (count, positions, sizes); a new forest or a host replacing trees changes it, and the scatter waits
        // scatterWaitFrames frames of no change before it lays under the trees (Coder 4: the camp swaps 20 trees on frame 3)
        long treeSig = long.MinValue; int treeSame;
        public int ScatterWaits { get; private set; }
        bool TreesSettled()
        {
            long sig = axe.Trees.Count * 1000003L;
            foreach (var t in axe.Trees) sig = sig * 31 + Mathf.RoundToInt(t.At.x * 10f) * 7919 + Mathf.RoundToInt(t.At.z * 10f) * 104729 + Mathf.RoundToInt(t.ButtCm) + (t.Go ? 1 : 0);
            if (sig != treeSig) { treeSig = sig; treeSame = 0; ScatterWaits++; }
            else if (treeSame < 1000) treeSame++;
            return treeSame >= Mathf.Max(1, settings.scatterWaitFrames);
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
                if (t.Stump) continue; // tree.stump: bare fists take no stump out
                var d = t.At - p; d.y = 0f; float dist = d.magnitude - WoodAxe.TrunkR(t); // SIZE-C: to the drawn bark
                var dc = t.At - c; dc.y = 0f; float ang = dc.sqrMagnitude < 1e-4f ? 0f : Vector3.Angle(f, dc);
                // the trunk's own width widens the cone a little when near (a 30 cm trunk at 1 m is 8 deg either side)
                float half = settings.aimDeg + Mathf.Atan2(WoodAxe.TrunkR(t), Mathf.Max(0.3f, dc.magnitude)) * Mathf.Rad2Deg;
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
        internal void Shake(WoodAxe.Standing t)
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
        // TIER-0: what bare hands can bring down, and how many strikes it takes: fistAxeTimeX x the axe's own time on that tree
        // (its fell swings x the axe's swing time), in strikes of swingS
        public bool Thin(WoodAxe.Standing t) => t != null && t.ButtCm <= settings.fistMaxButtCm + 1e-3f;
        public float AxeSwingS => one != null && one.Dig ? one.Dig.SwingSeconds(GE.Survival.Dig2.Dig2Tool.Axe) : 1.5f;
        public int FistStrikes(WoodAxe.Standing t) => t == null ? 0 : Mathf.Max(1, Mathf.CeilToInt(settings.fistAxeTimeX * t.Need * AxeSwingS / Mathf.Max(0.05f, settings.swingS)));
        public static string TreeWord(WoodAxe.Standing t) => t != null && t.Burnt ? "burnt tree" : "dead tree";
        // TIER-0: wood of a felled tree wholeTreeMinM or longer (not a round or a big stem) reads "thin tree"
        string WholeName(WoodPiece p) => buildPlayRules && p != null && p.Kind == "stick" && TryGetComponent<LoopWood>(out var lw) && lw.BundleOf(p) > 1 ? $"bundle of {lw.BundleOf(p)} sticks" : settings && p != null && p.Len >= settings.wholeTreeMinM && p.Kind != "round" && p.Cm <= settings.fistMaxButtCm + 0.5f ? "thin tree" : buildPlayRules && p != null && p.Kind == "trunk" ? "log" : null; // BUILD-PLAY-1: a hauled length is a LOG

        public static System.Func<string> MouseHint; // GUN-PLAY-3: set by LoopGun: what the left mouse does there
        public static System.Func<bool> HandsTaken; // GUN-PLAY-1: true = something else in the hands owns the left button (the rifle): no fist
        bool held; bool quickDraw; LoopSwing swingC;
        void Hands()
        {
            var t = GateTree != null && !GateTree.Falling && axe.Trees.Contains(GateTree) ? GateTree : InReach(); Working = t;
            if (TreeHarm.On && t != null) { struck[t] = Blows(t); GE.Survival.Core.LookHealth.Say(t, t.At + Vector3.up * 1.2f, 1f - t.Gone, Vector3.Distance(t.At, one.Valley.Player.transform.position)); }
            if (HandsTaken != null && HandsTaken()) { held = false; swingT = 0f; HandHint = ""; return; } // GUN-PLAY-1: the gun owns the left button
            // the hold counts from the press that locks the cursor (WalkerInput locks it on that press); not while the pack or the
            // bench's list has the cursor
            var inv = GetComponent<LoopInventory>();
            bool free = !(inv && inv.PackShown) && !(craft && craft.ListShown && Cursor.lockState != CursorLockMode.Locked);
            bool hold = GateHold || (Mouse.current != null && Mouse.current.leftButton.isPressed && free && (Application.isFocused || Application.isBatchMode));
            if (inv && inv.MatchInHand) { inv.MatchHold(hold); held = hold; swingT = 0f; HandHint = ""; return; } // CAMP-ANYWHERE-1: the match, not the fist
            bool fresh = hold && !held; if (fresh) quickDraw = true; held = hold; // a new hold: its first strike starts near the peak of the draw
            if (!hold) { swingT = 0f; HandHint = ""; Strikes = t != null && struck.TryGetValue(t, out var k) ? k : 0; return; }
            if (t == null)
            {
                swingT = 0f; Strikes = 0;
                if (fresh && Seen == null) { Say("nothing to strike in reach"); LoopSound.Play(LoopSound.Refused, one.Valley.Player.transform.position); } // TIER-0 point 8
                HandHint = Seen != null ? $"closer: the {(Thin(Seen) ? TreeWord(Seen) : "tree")} is {SeenM:0.0} m away (reach {settings.reachM:0.0} m)" : "";
                if (Seen != null && Thin(Seen) && !saidCloser) { saidCloser = true; Say(HandHint); }
                return;
            }
            saidCloser = false;
            Strikes = struck.TryGetValue(t, out var n) ? n : 0;
            float need = settings.swingS * (body ? body.SwingTimeMul : 1f); FistNeed = need;
            // TIER-0 point 4: the first strike of a hold plays its draw-back in fistQuickDrawS (the punch and the follow-through as before)
            if (!swingC) swingC = GetComponent<LoopSwing>(); float draw = need * (swingC ? swingC.fistDraw : 0.75f);
            float dt = Time.deltaTime; if (quickDraw && swingT < draw) dt *= draw / Mathf.Max(0.02f, settings.fistQuickDrawS);
            int strikes = FistStrikes(t);
            if (!Thin(t)) { HandHint = "too strong for bare hands"; if (swingT == 0f) Say("too strong for bare hands"); swingT += dt; if (swingT >= need) { swingT -= need; FistHitAt = Time.time; quickDraw = settings.quickEverySwing; Shake(t); LoopSound.Play(LoopSound.PunchHit, t.At + Vector3.up * 1.2f); LoopSound.Play(LoopSound.Refused, t.At); } return; }
            HandHint = $"{TreeWord(t)}: {n} / {strikes}";
            if (Bar) HandHint = TreeWord(t);
            swingT += dt; if (swingT < need) return;
            swingT = 0f; FistHitAt = Time.time; quickDraw = settings.quickEverySwing; // the contact frame (LoopSwing lands the fist here)
            if (body && body.Stamina < settings.staminaPerStrike) { Say("too tired to strike"); return; }
            if (body)
            {
                float before = body.Stamina, spent0 = body.StaminaSpent; body.Swing(need); // the body's swing holds the refill
                body.Stamina = Mathf.Max(0f, before - settings.staminaPerStrike); body.StaminaSpent = spent0 + (before - body.Stamina); // the cost: staminaPerStrike, not the tools' swingCost
                if (body.Stamina <= 0f) body.Exhausted = true;
            }
            if (TreeHarm.On) n = axe.Harm(t, TreeHarm.Blow(t.Gone, strikes), GE.Survival.Core.SaveParts.Me) ? strikes - 1 : Mathf.Min(Blows(t), strikes - 1) - 1; // one health with the axe's strokes; the line below adds this blow
            n++; struck[t] = n; Strikes = n; StrikesAll++; Shake(t); LoopSound.Play(LoopSound.PunchHit, t.At + Vector3.up * 1.2f); HandHint = $"{TreeWord(t)}: {n} / {strikes}";
            if (Bar) { HandHint = TreeWord(t); if (n < strikes) return; }
            if (n < strikes) { Say($"{TreeWord(t)}: {n} / {strikes}"); return; }
            // down WHOLE: the axe's own fall (one swing short of its need, then the hit)
            struck.Remove(t); HandFelled++; LastHandFelledS = Time.time;
            t.Swings = Mathf.Max(0, t.Need - 1); axe.GateTree = t; axe.Hit(t.At + Vector3.up); axe.GateTree = null;
            Say($"the {TreeWord(t)} cracks and falls whole: take it by one end (F) and drag it home");
        }
        public float LastHandFelledS { get; private set; } = -1f;

        // a felled burnt tree: its wood is marked burnt once it lies (TIER-0: it lies whole, as any felled tree)
        readonly List<WoodAxe.Standing> done = new List<WoodAxe.Standing>();
        void Broken()
        {
            done.Clear();
            foreach (var kv in falling) if (!axe.Trees.Contains(kv.Key)) done.Add(kv.Key);
            foreach (var t in done) { int from = falling[t]; foreach (var p in rig.W.Pieces) if (p.Id > from) BurntIds.Add(p.Id); falling.Remove(t); }
        }

        // ---------------- TIER-0: the fallen thin dead tree ----------------
        // lays a thin tree as if it had just been felled (the axe's own fall, finished at once): the same pieces a Night1 felled tree
        // leaves (its stem or top pole whole, the snapped-off sticks and kindling). A host lays its own with this; the stand-in lays
        // fallenCount round the camp at the start and on R
        public WoodAxe.Standing LayFallen(Vector3 at, Vector3 dir, float buttCm, float topCm, float h)
        {
            var t = axe.PlantAt(at, buttCm, topCm, h, "fallen tree"); dir.y = 0f; t.FallDir = dir.sqrMagnitude > 1e-4f ? dir.normalized : Vector3.forward;
            t.Need = 1; t.Swings = 1; t.Falling = true; t.FallT = axe.fallS; Fallen.Add(t); return t;
        }
        WoodAxe.Standing fallenFor;
        // the camp (Coder 4's CampRig, survival/oneworld 3b74394b) lays the real one: the stand-in steps aside. Camp is its own
        // assembly over this one, so it is read by name
        bool CampLays()
        {
            if (campLays.HasValue) return campLays.Value;
            foreach (var c in GetComponents<MonoBehaviour>())
            {
                if (c == null || c.GetType().FullName != "GE.Survival.Camp.CampRig") continue;
                var st = c.GetType().GetField("settings")?.GetValue(c); var f = st?.GetType().GetField("lyingTree");
                campLays = f != null && f.GetValue(st) is bool b && b; return campLays.Value;
            }
            return false; // no camp (yet): asked again next frame
        }
        bool? campLays;
        void LayFallenStandIn()
        {
            if (settings.fallenCount <= 0 || axe.Trees.Count == 0 || !ns || CampLays()) return;
            if (!NewForest(axe, ref fallenFor)) return;
            Fallen.Clear();
            var camp = ns.Camp; var up = ns.Upwind.sqrMagnitude > 0.01f ? ns.Upwind.normalized : Vector3.forward;
            var rng = new System.Random(ns.Settings ? ns.Settings.seed * 17 + 9 : 17);
            for (int i = 0; i < settings.fallenCount; i++)
            {
                // crosswind of the camp (away from the burnt patch upwind), lying across the way home
                var across = Vector3.Cross(Vector3.up, up).normalized * (i % 2 == 0 ? 1f : -1f);
                float m = Mathf.Lerp(settings.fallenFromM, settings.fallenToM, (float)rng.NextDouble());
                var at = camp + Quaternion.Euler(0f, ((float)rng.NextDouble() - 0.5f) * 40f, 0f) * across * m; at.y = one.Valley.Ground.SurfaceHeight(at.x, at.z);
                var dir = Quaternion.Euler(0f, 90f + ((float)rng.NextDouble() - 0.5f) * 60f, 0f) * across;
                LayFallen(at, dir, settings.fallenButtCm, settings.fallenTopCm, settings.fallenH);
            }
            Debug.Log($"TIER-0 fallen thin tree(s) laid: {settings.fallenCount}, {settings.fallenButtCm:0}/{settings.fallenTopCm:0} cm, {settings.fallenH:0.0} m");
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

        /// <summary>What the tree under his fists says; empty: none</summary>
        public string TreeLine => Working == null ? "" : Thin(Working) ? $"{TreeWord(Working)}  {Strikes} / {FistStrikes(Working)}   hold left mouse" : "too strong for bare hands";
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
            if (Working != null && !GE.Survival.Core.OldHud.Off)
            {
                string s = TreeLine;
                var st = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.Max(13, Screen.height / 48) };
                GUI.Label(new Rect(0, Screen.height * 0.56f, Screen.width, 30), s, st);
            }
        }
    }
}
