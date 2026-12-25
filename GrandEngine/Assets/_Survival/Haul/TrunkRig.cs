using GE.Survival.Core;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Haul
{
    // TRUNK-1. In the fire scene the felled dead tree becomes this trunk (FireRig: F held = the axe cuts rounds off an end, F tapped by
    // an end = grab / drop). Debug in any One scene: key 9 lays a felled trunk behind the player with its end in the hands;
    // 9 again drops it, or picks up the nearer end when close; Shift+9 takes it away. Each frame: the drag rules move it against
    // the body (Walker.SetLoad feels the pull; a taut pull holds the body back, a running trunk shoves it), it ploughs its groove,
    // and its top shelters the window drift. Lying still it is an obstacle the snow falls and drifts on (it gets buried).
    // Attaches itself to any scene with a OneRig.
    public sealed class TrunkRig : MonoBehaviour
    {
        public TrunkSettings Rules = new TrunkSettings();
        public TrunkSnowSettings SnowRules = new TrunkSnowSettings();
        [Tooltip("The debug trunk's size, m")] public float Length = 5f, Radius = 0.14f;
        public bool ShowInfo = true;
        public OneRig One;
        public bool Has { get; private set; }
        public Trunk T;               // the state (host-owned in co-op; clients get the ends)
        public TrunkStep Last { get; private set; }
        public TrunkSnow Snow { get; private set; }
        public string Say { get; private set; } = ""; float sayUntil;
        public int LostGrips { get; private set; }
        TrunkView view; SnowField field;
        // CUT-1: a cut in two makes a second trunk; every trunk is one of these. Key 9 acts on the aimed one only (the scene sets
        // Aimed; else the held one, else the nearest to the body).
        public static readonly System.Collections.Generic.List<TrunkRig> All = new System.Collections.Generic.List<TrunkRig>();
        public static System.Func<TrunkRig> Aimed;
        void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        void OnDisable() { All.Remove(this); }
        public static TrunkRig Nearest(Vector3 p)
        {
            TrunkRig best = null; float bd = float.MaxValue;
            foreach (var r in All) { if (!r || !r.Has) continue; if (r.T.Held) return r; float d = r.Distance(p); if (d < bd) { bd = d; best = r; } }
            if (best) return best; foreach (var r in All) if (r) return r; return null;
        }

        public static bool DebugKey = true; // the 9 key (spawn / drop / pick up an end); off in Survival_Loop
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Attach()
        {
            DebugKey = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Survival_Loop"; // FAST-1 (director 12-17): 9 is the hotbar there; no debug trunk
            if (!DebugKey) return;
            var one = FindAnyObjectByType<OneRig>(); if (!one || FindAnyObjectByType<TrunkRig>()) return;
            var go = new GameObject("Trunk (TRUNK-1 debug)"); go.AddComponent<TrunkRig>().One = one;
        }

        Walker Body => One ? One.Valley.Player : null;

        void Update()
        {
            if (!One || !One.Ready || !One.InputOn) return;
            var kb = Keyboard.current; if (!DebugKey || kb == null || !kb.digit9Key.wasPressedThisFrame) return;
            var aimed = Aimed != null ? Aimed() : Body ? Nearest(Body.transform.position) : this; if (aimed && aimed != this) return; // CUT-1: one trunk per key
            if (kb.shiftKey.isPressed) { Remove(); return; }
            if (!Has) { SpawnHeld(); return; }
            if (T.Held) { Drop(); return; }
            TryGrab(1.6f);
        }

        public void SpawnHeld(float length = -1f, float radius = -1f)
        {
            if (!Bind()) return;
            if (length > 0f) Length = length; if (radius > 0f) Radius = radius;
            var b = Body.transform; var fwd = new Vector2(b.forward.x, b.forward.z).normalized; var p = new Vector2(b.position.x, b.position.z);
            var head = p - fwd * (Rules.reachM + 0.02f); var tail = head - fwd * Length; // the pull just taut
            T = Trunk.Make(new Vector3(head.x, 0f, head.y), new Vector3(tail.x, 0f, tail.y), Radius, Rules); T.Held = true;
            TrunkRules.Settle(Rules, field.Data, ref T); Snow = new TrunkSnow(field.Data, field.WallAt); Snow.Groove(SnowRules, T, true);
            TrunkRules.Settle(Rules, field.Data, ref T); // into its own groove
            TrunkRules.TakeHold(Rules, ref T, b.position); // at rest, paced by the body from the first step
            Has = true; if (!view) view = TrunkView.Make(transform); view.Show(T, b.position, b.forward);
            Tell($"a {Length:0.0} m trunk, {T.Kg:0} kg, its end in your hands");
        }
        // the fire scene's dead tree, felled: a lying trunk (not held), mass from its size and wetness
        public void Felled(Vector3 head, Vector3 tail, float radius, float wet)
        {
            if (!Bind()) return;
            Remove(); Length = Vector3.Distance(head, tail); Radius = radius; Blows = 0;
            T = Trunk.Make(head, tail, radius, Rules, wet);
            TrunkRules.Settle(Rules, field.Data, ref T); Snow = new TrunkSnow(field.Data, field.WallAt); Snow.Groove(SnowRules, T, true);
            TrunkRules.Settle(Rules, field.Data, ref T);
            Has = true; if (!view) view = TrunkView.Make(transform); view.gameObject.SetActive(true); view.Show(T);
            Tell($"the trunk: {T.Length:0.0} m, {T.Kg:0} kg");
        }
        // distance from p to the nearer end (head = it is the head)
        public float EndDistance(Vector3 p, out bool head)
        {
            var b = new Vector2(p.x, p.z); float dh = Vector2.Distance(b, new Vector2(T.Head.x, T.Head.z)), dt = Vector2.Distance(b, new Vector2(T.Tail.x, T.Tail.z));
            head = dh <= dt; return Has ? Mathf.Min(dh, dt) : float.MaxValue;
        }
        // distance from p to the trunk's axis
        public float Distance(Vector3 p)
        {
            if (!Has) return float.MaxValue;
            var a = new Vector2(T.Tail.x, T.Tail.z); var ab = new Vector2(T.Head.x, T.Head.z) - a; var q = new Vector2(p.x, p.z);
            float k = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(q - a, ab) / ab.sqrMagnitude) : 0f;
            return Vector2.Distance(q, a + ab * k);
        }
        public int Blows { get; private set; }
        // one axe blow at the end nearer `from` (never on a held trunk); every blowsPerCut blows a round comes off.
        // Returns the round's kg, wood + water (0 = not yet). whole = that was the last of it.
        public float Blow(Vector3 from, out Vector3 at, out bool whole)
        {
            at = default; whole = false; if (!Has || T.Held || !Bind()) return 0f;
            if (++Blows < TrunkRules.BlowsToCut(Rules, T.Radius)) return 0f;
            Blows = 0; EndDistance(from, out bool head);
            float kg = TrunkRules.CutEnd(Rules, ref T, head, Rules.cutM, out whole, out at);
            if (whole) Remove(); else { TrunkRules.Settle(Rules, field.Data, ref T); Tell($"a round off: {kg:0} kg; the trunk {T.Length:0.0} m, {T.Kg:0} kg"); }
            return kg;
        }
        // CUT-1: what the axe would do from `from`: a round off an end in reach, else cut in two at the side
        // TRUNK9 Lead: by where the body stands along it (endReach is no longer used: kept for the callers)
        public TrunkRules.Cut CutKind(Vector3 from, float endReach) => !Has || T.Held ? TrunkRules.Cut.None : TrunkRules.CutKind(Rules, TrunkRules.AlongM(T, from), T.Length);
        // the two lengths a cut at the side would leave (head side first)
        public Vector2 InTwoLengths(Vector3 from) { float m = TrunkRules.CutPointM(Rules, T, from); return new Vector2(m, T.Length - m); }
        // TRUNK9: would the cut from `from` leave a trunk that slides where it lies (the shortened trunk after a round, or either piece)
        public bool CutSlides(Vector3 from, float endReach)
        {
            if (!Bind()) return false; var k = CutKind(from, endReach); var a = T;
            if (k == TrunkRules.Cut.InTwo) { var b = TrunkRules.CutInTwo(Rules, ref a, TrunkRules.CutPointM(Rules, T, from)); TrunkRules.Settle(Rules, field.Data, ref a); TrunkRules.Settle(Rules, field.Data, ref b); return TrunkRules.WouldSlide(Rules, field.Data, a) || TrunkRules.WouldSlide(Rules, field.Data, b); }
            if (k == TrunkRules.Cut.Round) { EndDistance(from, out bool head); TrunkRules.CutEnd(Rules, ref a, head, Rules.cutM, out bool whole, out _); return !whole && TrunkRules.WouldSlide(Rules, field.Data, a); }
            return false;
        }
        // one axe blow at the side; every blowsPerCut blows the trunk is cut in two at the point nearest `from` (the same blows as a
        // round). Returns the new trunk (the tail side), else null.
        public TrunkRig BlowInTwo(Vector3 from)
        {
            if (!Has || T.Held || !Bind() || T.Length < 2f * Rules.minPieceM) return null;
            if (++Blows < TrunkRules.BlowsToCut(Rules, T.Radius)) return null;
            Blows = 0; float m = TrunkRules.CutPointM(Rules, T, from);
            var o = TrunkRules.CutInTwo(Rules, ref T, m); Length = T.Length;
            TrunkRules.Settle(Rules, field.Data, ref T); TrunkRules.Settle(Rules, field.Data, ref o);
            var go = new GameObject("Trunk piece (CUT-1)"); var p = go.AddComponent<TrunkRig>();
            p.Rules = Rules; p.SnowRules = SnowRules; p.ShowInfo = ShowInfo; p.One = One; p.Lay(o);
            Tell($"cut in two: {T.Length:0.0} m + {o.Length:0.0} m");
            return p;
        }
        // FIRE-PLAY-2: a fire burned through it between m0 and m1 from the head: this keeps head..m0, the returned trunk is m1..tail
        // (null: too short to stay a trunk). Mass follows the length.
        public bool Charred { get; private set; } // FIRE-PLAY-2: it has burned somewhere (in a fire, under burning oil)
        public void Char() { if (Charred) return; Charred = true; if (view) view.Char(); }
        public TrunkRig BurnInTwo(float m0, float m1)
        {
            if (!Has || T.Held || !Bind()) return null; m1 = Mathf.Clamp(m1, 0f, T.Length); m0 = Mathf.Clamp(m0, 0f, m1);
            var o = TrunkRules.CutInTwo(Rules, ref T, m1);
            T.Tail = Vector3.Lerp(T.Head, T.Tail, m1 > 1e-4f ? m0 / m1 : 0f); T.Kg = Trunk.Mass(T.Length, T.Radius, Rules.dryKgM3, T.Wet); Length = T.Length;
            TrunkRig p = null;
            if (o.Length >= Rules.minPieceM)
            {
                o.Kg = Trunk.Mass(o.Length, o.Radius, Rules.dryKgM3, o.Wet); TrunkRules.Settle(Rules, field.Data, ref o);
                p = new GameObject("Trunk piece (burned through)").AddComponent<TrunkRig>(); p.Rules = Rules; p.SnowRules = SnowRules; p.ShowInfo = ShowInfo; p.One = One; p.Lay(o); p.Char();
            }
            if (T.Length < Rules.minPieceM) Remove(); else TrunkRules.Settle(Rules, field.Data, ref T);
            Char(); Tell("burned through");
            return p;
        }
        // a piece that already lies in its groove (no new stamp)
        void Lay(Trunk t)
        {
            if (!Bind()) return; T = t; Length = t.Length; Radius = t.Radius; Blows = 0;
            Snow = new TrunkSnow(field.Data, field.WallAt); Has = true;
            if (!view) view = TrunkView.Make(transform); view.gameObject.SetActive(true); view.Show(T);
        }
        // F tapped by an end: drop it if held, else take the end in the hands
        public bool TapEnd(float within) { if (!Has) return false; if (T.Held) { Drop(); return true; } return TryGrab(within); }
        public void Drop() { if (!Has) return; T.Held = false; Body.SetLoad(this, 0f); Tell("dropped"); }
        public bool TryGrab(float within)
        {
            if (!Has) return false; var p = Body.transform.position; var b = new Vector2(p.x, p.z);
            float dh = Vector2.Distance(b, new Vector2(T.Head.x, T.Head.z)), dt = Vector2.Distance(b, new Vector2(T.Tail.x, T.Tail.z));
            if (Mathf.Min(dh, dt) > within) { Tell("too far from an end"); return false; }
            if (dt < dh) { var h = T.Head; T.Head = T.Tail; T.Tail = h; }
            TrunkRules.TakeHold(Rules, ref T, p); Tell("picked up the end"); return true;
        }
        public void Remove() { if (!Has) return; Has = false; if (Snow != null) Snow.ClearShelter(field); if (Body) Body.SetLoad(this, 0f); if (view) view.gameObject.SetActive(false); }
        bool Bind() { field = One && One.Snow ? One.Snow.Field : null; return field != null && Body; }

        void LateUpdate()
        {
            if (!Has || !Bind()) return;
            float dt = Mathf.Min(Time.deltaTime, 0.1f); var body = Body;
            TrunkStep r = Last; int n = Mathf.Max(1, Mathf.CeilToInt(dt / 0.02f)); bool moved = false;
            for (int k = 0; k < n; k++)
            {
                r = TrunkRules.Step(Rules, field.Data, ref T, body.transform.position, dt / n); moved |= r.Moved;
                if (r.LostGrip) { LostGrips++; Tell("lost the grip!"); }
                if (r.BodyFix.sqrMagnitude > 0f)
                {
                    var cc = body.Controller; var d = new Vector3(r.BodyFix.x, 0f, r.BodyFix.y); if (cc && cc.enabled) cc.Move(d); else body.transform.position += d;
                    // where the body really ended up (a wall or the trunk itself may stop the fix): else the next step paces from a
                    // place it never reached and the fix piles up
                    var at = body.transform.position; T.BodyPrev = new Vector2(at.x, at.z);
                }
            }
            if (r.State == TrunkState.Stuck && Last.State != TrunkState.Stuck) Tell(TooHeavy(r)); // said once
            Last = r;
            body.SetLoad(this, T.Held ? r.LoadKg : 0f);
            if (T.Held) GE.Survival.Core.BodyHold.Mark(body); // DIG2-MANTLE: a held trunk holds the body back: no climbing out while dragging
            if (moved) Snow.Groove(SnowRules, T);
            Snow.Shelter(SnowRules, field, T);
            if (view) { view.gameObject.SetActive(true); view.Show(T, body.transform.position, body.transform.forward); HolderPasses(T.Held); }
        }

        // the one holding an end does not collide with the trunk (the rules keep the body at the end: a collider would fight them and
        // the walker would step up onto the trunk it is holding); anyone else, and the holder once it is dropped, are stopped by it
        bool passing;
        void HolderPasses(bool on)
        {
            var col = view ? view.Solid : null; var cc = Body ? Body.Controller : null; if (!col || !cc || passing == on) return;
            Physics.IgnoreCollision(cc, col, on); passing = on;
        }
        public int SaidN { get; private set; } // counts each Tell: the scene's own message line shows every one, even a repeat
        void Tell(string s) { Say = s; sayUntil = Time.unscaledTime + 3f; SaidN++; SaidAll = s; SaidAllN++; }
        public static int SaidAllN { get; private set; } public static string SaidAll { get; private set; } = ""; // CUT-1: any trunk's last line
        // TRUNK6: the stall teaches: how much too heavy, in rounds to cut off (the pull scales with the weight on the ground)
        public float CutToM { get; private set; } // CUT-1: the length the last "too heavy" line told the player to cut it down to (0: none starts)
        public int CutHint { get; private set; } // the rounds the last "too heavy" line told the player to cut off
        string TooHeavy(TrunkStep r)
        {
            float ground = T.GroundKg(Rules), startN = Mathf.Max(r.WantN, r.NeedN + ground * TrunkRules.G * r.Mu * (Rules.staticFactor - 1f)); // to get it going again: with its static friction
            // the steepest rise in the next 10 m along the pull: else he cuts for this spot and sticks again on the rise ahead
            var head = new Vector2(T.Head.x, T.Head.z); var bp = Body.transform.position; var dir = new Vector2(bp.x, bp.z) - head; dir = dir.sqrMagnitude > 1e-4f ? dir.normalized : Vector2.right;
            float steep = r.AlongDeg; var g = field.Data;
            for (int k = 0; k <= 7; k++) { var a = head + dir * k; var b = a + dir * 3f; steep = Mathf.Max(steep, Mathf.Atan((g.SurfaceHeight(b.x, b.y) - g.SurfaceHeight(a.x, a.y)) / 3f) * Mathf.Rad2Deg); } // over 3 m: a trunk rides over a drift bump
            startN += ground * TrunkRules.G * Mathf.Max(0f, Mathf.Sin(steep * Mathf.Deg2Rad) - Mathf.Sin(r.AlongDeg * Mathf.Deg2Rad));
            float L = TrunkRules.StartableM(Rules, T.Length, startN); int cut = Mathf.Max(1, Mathf.CeilToInt((T.Length - L) / Rules.cutM - 1e-3f)); CutHint = cut;
            CutToM = L >= Rules.minPieceM ? L : 0f;
            // CUT-1: the axe cuts it in two anywhere along its side, so the line gives the length only (no round count)
            if (L < Rules.minPieceM) return "too heavy here even short: stamp a trail first";
            // TRUNK9 Lead: too short to cut in two (under 2 x endZoneM): say the rounds; else a cut in two (or two) reaches L
            return TrunkRules.TooShortToCutInTwo(Rules, T.Length) ? "too heavy here: take rounds off the far end, or stamp a trail" : $"too heavy here: cut it down to about {L:0.0} m, or stamp a trail";
        }

        public string Info()
        {
            if (!Has) return "";
            var r = Last; var front = T.Head + new Vector3(0f, 0f, 0f);
            string what = r.Mu <= Rules.muIce + 1e-3f ? "ice" : r.Mu <= Rules.muPacked + 1e-3f ? "packed" : r.Mu >= Rules.muBare - 1e-3f ? "bare" : r.Mu <= Rules.muShallow + 1e-3f ? "shallow loose" : "deep loose";
            return $"TRUNK {T.Length:0.0} m {T.Kg:0} kg  {(T.Held ? "held" : "lying")}  |  {r.Word.ToUpper()}  |  pull {r.PullN:0} N (needs {r.NeedN:0}), lifting {r.LoadKg:0} kg  |  front {what} mu {r.Mu:0.00}  slope {r.SlopeDeg:0} deg, {r.AlongDeg:+0;-0} along  |  {r.Speed:0.00} m/s"
                + (Time.unscaledTime < sayUntil ? "   " + Say : "") + "\n9 drop / pick up an end   Shift+9 remove";
        }

        GUIStyle style;
        void OnGUI()
        {
            if (!ShowInfo || !Has || !One || !One.Ready || GE.Survival.Core.OldHud.Off && !GE.Survival.Core.OldHud.Help) return; // nothing on screen until a trunk exists
            style ??= new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
            var r = Last; bool warn = Has && (r.State == TrunkState.Slack || r.State == TrunkState.Creeping || r.State == TrunkState.Sliding || r.State == TrunkState.Stuck || Time.unscaledTime < sayUntil && Say.StartsWith("lost"));
            style.normal.textColor = warn ? new Color(1f, 0.55f, 0.35f) : new Color(0.9f, 0.92f, 0.95f);
            GUI.Label(new Rect(12, Screen.height - 64, Screen.width - 24, 56), Info(), style);
        }
    }
}

