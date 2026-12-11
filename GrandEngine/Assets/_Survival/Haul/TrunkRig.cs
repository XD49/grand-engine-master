using GE.Survival.Core;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Haul
{
    // TRUNK-1 in Survival_One (debug, no fire hook yet): key 9 lays a felled trunk behind the player with its end in the hands;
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

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Attach()
        {
            var one = FindAnyObjectByType<OneRig>(); if (!one || FindAnyObjectByType<TrunkRig>()) return;
            var go = new GameObject("Trunk (TRUNK-1 debug)"); go.AddComponent<TrunkRig>().One = one;
        }

        Walker Body => One ? One.Valley.Player : null;

        void Update()
        {
            if (!One || !One.Ready || !One.InputOn) return;
            var kb = Keyboard.current; if (kb == null || !kb.digit9Key.wasPressedThisFrame) return;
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
            if (r.State == TrunkState.Stuck && Last.State != TrunkState.Stuck) Tell("too heavy here: stamp a trail or cut it shorter"); // said once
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
        void Tell(string s) { Say = s; sayUntil = Time.unscaledTime + 3f; }

        public string Info()
        {
            if (!Has) return "9: a trunk (debug)";
            var r = Last; var front = T.Head + new Vector3(0f, 0f, 0f);
            string what = r.Mu <= Rules.muIce + 1e-3f ? "ice" : r.Mu <= Rules.muPacked + 1e-3f ? "packed" : r.Mu >= Rules.muBare - 1e-3f ? "bare" : r.Mu <= Rules.muShallow + 1e-3f ? "shallow loose" : "deep loose";
            return $"TRUNK {T.Length:0.0} m {T.Kg:0} kg  {(T.Held ? "held" : "lying")}  |  {r.Word.ToUpper()}  |  pull {r.PullN:0} N (needs {r.NeedN:0}), lifting {r.LoadKg:0} kg  |  front {what} mu {r.Mu:0.00}  slope {r.SlopeDeg:0} deg, {r.AlongDeg:+0;-0} along  |  {r.Speed:0.00} m/s"
                + (Time.unscaledTime < sayUntil ? "   " + Say : "") + "\n9 drop / pick up an end   Shift+9 remove";
        }

        GUIStyle style;
        void OnGUI()
        {
            if (!ShowInfo || !Has || !One || !One.Ready) return; // nothing on screen until a trunk exists
            style ??= new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
            var r = Last; bool warn = Has && (r.State == TrunkState.Slack || r.State == TrunkState.Creeping || r.State == TrunkState.Sliding || r.State == TrunkState.Stuck || Time.unscaledTime < sayUntil && Say.StartsWith("lost"));
            style.normal.textColor = warn ? new Color(1f, 0.55f, 0.35f) : new Color(0.9f, 0.92f, 0.95f);
            GUI.Label(new Rect(12, Screen.height - 64, Screen.width - 24, 56), Info(), style);
        }
    }
}

