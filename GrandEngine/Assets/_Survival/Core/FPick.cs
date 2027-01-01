using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

[assembly: GE.Survival.Core.TablesFrom(typeof(GE.Survival.Core.FPickTables))]

namespace GE.Survival.Core
{
    static class FPickTables
    {
        // the order of the lines is the tie order
        static void Tables() => TableReader.Define(new TableSpec("f_order").Text("name", 60).OptionalText("note", 200));
    }

    // LOOK-AT-1 (the director, 31 Dec: "work systematically with other stuffs in the future too"): the ONE place that says whose F is.
    // Every part that can act on F registers and offers its thing. At the end of each frame one offer wins: the one the crosshair is on (the
    // nearest along it), else the nearest to its line, a tie by Tables/f_order.csv. The outline shows that one, and the next press is its
    // owner's alone: a part never reads the F key, it asks Down, Held and Up here. From the press to the release only the thing he pressed on
    // can win: when its owner no longer offers it, nobody has the press. How a new thing takes F: reports/look-at-1/README.md.
    // Behind look.aim_outline. Off: Down, Held and Up are the plain key for everybody, and nothing is picked: today's behaviour.
    public static class FPick
    {
        public enum Rule
        {
            /// <summary>by the crosshair</summary>
            Aimed,
            /// <summary>before all aimed ones, wherever he looks (a ghost in his hands waits for its place)</summary>
            Always,
            /// <summary>only when nothing is aimed at (the rope in his hand). No outline</summary>
            Last
        }

        public struct Offer
        {
            /// <summary>its line in f_order.csv</summary>
            public string Kind;
            /// <summary>the thing, an object of a class</summary>
            public object What;
            /// <summary>its meshes; null for a piece of wood: ends and radius</summary>
            public Transform Root;
            public Vector3 A, B;
            public float R;
            public Rule Rule;
        }

        public delegate void Asks(List<Offer> offers);

        /// <summary>One of a kind, laid for the check. State: any word that changes when F has acted on it</summary>
        public sealed class Laid
        {
            public object What;
            public Func<Vector3> LookAt;
            public Func<string> State;
            public Action Away;
        }

        sealed class Taker
        {
            public Object By;
            public Asks Ask;
        }

        sealed class Claimer
        {
            public Object By;
            public Func<object, bool> Mine;
        }

        public static bool On => WillAct.SwitchOn;
        static readonly List<Taker> takers = new List<Taker>();
        static readonly List<Claimer> claimers = new List<Claimer>();
        /// <summary>The kinds the check can lay: it presses F at every pair of them</summary>
        public static readonly Dictionary<string, Func<Vector3, Laid>> Lays = new Dictionary<string, Func<Vector3, Laid>>();
        /// <summary>A kind that cannot be laid at once (it needs a fire burnt down, or a thing in his hand): the part names the check that
        /// presses the real key on it. The pair check lists these and does not ask them to be laid</summary>
        public static readonly Dictionary<string, string> OwnPress = new Dictionary<string, string>();

        /// <summary>Who wins, and what. What is null: nobody</summary>
        public static object What { get; private set; }
        public static Object By { get; private set; }
        /// <summary>What the outline draws: the winner with its shape. Empty when the winner has no shape. Only the check's pictures set it</summary>
        public static WillAct.Thing Shown { get; set; }
        /// <summary>Acts on F that were not the winner's: a part went past the arbiter. The check wants 0</summary>
        public static int Bypassed { get; private set; }
        public static string BypassedBy { get; private set; } = "";

        /// <summary>What had the outline when F last went down</summary>
        public static object Pressed => pressedOn;
        // m: the outlined thing stays outlined until another is this much nearer to the line, or the line would jump between two at a breath
        const float Stay = 0.03f;

        static Object fallback;
        static Object owner;
        static object pressedOn;
        static bool locked, down, held, up;
        static int seen = -1;
        static FPickEnd end;
        static readonly List<Offer> asked = new List<Offer>();
        static FollowCamera view;
        static readonly List<Renderer> shapes = new List<Renderer>();
        static readonly List<Collider> solids = new List<Collider>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            takers.Clear();
            claimers.Clear();
            Lays.Clear();
            OwnPress.Clear();
            What = null;
            By = fallback = owner = null;
            Shown = default;
            pressedOn = null;
            Bypassed = 0;
            BypassedBy = "";
            locked = down = held = up = false;
            seen = -1;
            end = null;
        }

        // ---------------- for the parts ----------------

        /// <summary>ask: add all that F could do for this part now, nothing if nothing. It only answers, it changes nothing</summary>
        public static void Register(Object by, Asks ask)
        {
            takers.RemoveAll(t => !t.By || t.By == by);
            takers.Add(new Taker { By = by, Ask = ask });
        }

        /// <summary>AIM-OUTLINE-2: this part says which lying things are its own kind, though another part's hold could sweep them up with its own
        /// (a hot stone is not a cold stone). A hold that takes "all of its kind in reach" leaves what another part claims. Only asked with the switch on</summary>
        public static void Claim(Object by, Func<object, bool> mine)
        {
            claimers.RemoveAll(c => !c.By || c.By == by);
            claimers.Add(new Claimer { By = by, Mine = mine });
        }

        /// <summary>Another part than by claims this thing as its own kind. Always false with the switch off</summary>
        public static bool OthersClaim(Object by, object what)
        {
            if (!On || what == null) return false;
            foreach (var c in claimers) if (c.By && c.By != by && c.Mine(what)) return true;
            return false;
        }

        /// <summary>Gets a press with no winner (the pack: "nothing there", and a stick held into the fire)</summary>
        public static void Fallback(Object by) => fallback = by;

        /// <summary>F went down, and it is this part's</summary>
        public static bool Down(Object by) => See() ? down && Mine(by) : Raw(out var k) && k.wasPressedThisFrame;
        /// <summary>F is down since a press that is this part's</summary>
        public static bool Held(Object by) => See() ? held && Mine(by) : Raw(out var k) && k.isPressed;
        /// <summary>F came up from a press that was this part's</summary>
        public static bool Up(Object by) => See() ? up && Mine(by) : Raw(out var k) && k.wasReleasedThisFrame;
        /// <summary>This is the thing with the outline. For the word on the screen, and right before acting. Always true with the switch off</summary>
        public static bool Is(Object by, object what) => !On || By == by && ReferenceEquals(What, what);
        /// <summary>This part has the outline</summary>
        public static bool Wins(Object by) => !On || By == by && What != null;

        static bool Mine(Object by) => locked && !FKey.CoreOwns && (owner ? owner == by : fallback == by);

        static bool Raw(out UnityEngine.InputSystem.Controls.KeyControl key)
        {
            key = Keyboard.current?.fKey;
            return key != null;
        }

        // the key, read once a frame. A press goes to the one who had the outline when he pressed. False: the switch is off
        static bool See()
        {
            if (!On) return false;
            if (!end)
            {
                end = new GameObject("F pick", typeof(FPickEnd)).GetComponent<FPickEnd>();
                Object.DontDestroyOnLoad(end.gameObject);
            }
            if (seen == Time.frameCount) return true;
            seen = Time.frameCount;
            bool any = Raw(out var key);
            down = any && key.wasPressedThisFrame;
            held = any && key.isPressed;
            up = any && key.wasReleasedThisFrame;
            if (down)
            {
                locked = true;
                owner = By;
                pressedOn = What;
            }
            else if (!held && !up) locked = false;
            return true;
        }

        // ---------------- the pick ----------------

        internal static void Pick()
        {
            if (!See())
            {
                What = null;
                By = null;
                Shown = default;
                return;
            }
            var said = WillAct.Said;
            WillAct.Thing best = default;
            bool any = false;
            if (!FKey.CoreOwns)
            {
                var cross = Cross();
                bool holding = locked && held;
                var least = new Score { Class = 9 };
                // a part that still reads the key by itself (the list in reports/look-at-1) cannot stand down, so what it says goes first
                foreach (var t in said)
                {
                    if (t.On != WillAct.Key.F || any) continue;
                    if (holding && owner && t.By != owner) continue;
                    best = t;
                    any = true;
                }
                if (!any)
                {
                    foreach (var t in takers)
                    {
                        if (!t.By || holding && t.By != owner) continue;
                        asked.Clear();
                        t.Ask(asked);
                        foreach (var o in asked)
                        {
                            if (o.What == null) continue;
                            var thing = new WillAct.Thing(WillAct.Key.F, t.By, o.What, o.Root, o.A, o.B, o.R);
                            var s = o.Rule == Rule.Aimed ? OffCross(cross, thing) : default;
                            s.Class = o.Rule == Rule.Always ? 0 : o.Rule == Rule.Aimed ? 1 : 2;
                            s.Order = OrderOf(o.Kind);
                            // from the press to the release the thing stays the one he pressed on
                            if (holding && !ReferenceEquals(o.What, pressedOn)) continue;
                            if (s.Off > 0f && ReferenceEquals(o.What, What)) s.Off = Mathf.Max(0.0001f, s.Off - Stay);
                            if (any && !s.Before(least)) continue;
                            least = s;
                            best = thing;
                            any = true;
                        }
                    }
                }
                What = any ? best.What : null;
                By = any ? best.By : null;
                if (any && !best.Root && best.R <= 0f) any = false; // it owns the press, and has no shape to draw a line round
            }
            else
            {
                What = null;
                By = null;
            }
            Shown = any ? best : default;
        }

        // the line every aim in the game goes by
        static Ray Cross()
        {
            if (!view) view = Object.FindAnyObjectByType<FollowCamera>();
            if (view) return view.AimRay;
            var cam = Camera.main;
            return cam ? new Ray(cam.transform.position, cam.transform.forward) : default;
        }

        internal static void Acted(Object by, object what)
        {
            if (!On || ReferenceEquals(What, what) && By == by || ReferenceEquals(pressedOn, what) && owner == by) return;
            Bypassed++;
            BypassedBy = by ? by.GetType().Name : "?";
        }

        /// <summary>The place in the tie order; a kind with no line comes last</summary>
        public static int OrderOf(string kind)
        {
            var rows = TableReader.Get("f_order").Rows;
            for (int i = 0; i < rows.Count; i++) if (rows[i].Id == kind) return i;
            return rows.Count;
        }

        /// <summary>How the crosshair stands to a thing. Off 0: on it, and Deep is how far away it is met</summary>
        public struct Score
        {
            public int Class, Order;
            public float Off, Deep;

            public bool Before(in Score b)
            {
                if (Class != b.Class) return Class < b.Class;
                if (Off <= 0f != b.Off <= 0f) return Off <= 0f;
                float d = Off <= 0f ? Deep - b.Deep : Off - b.Off;
                return Mathf.Abs(d) > 0.01f ? d < 0f : Order < b.Order;
            }
        }

        /// <summary>A thing laid as a line (no meshes) is never thinner than this, m: a line of no width could never be under the crosshair</summary>
        public const float ThinnestR = 0.05f;
        const float Reach = 50f;

        // AIM-OUTLINE-2 (the Lead 1 Jan: one rule for everything that can be looked at, new things too). The crosshair is on a thing when it meets
        // its shape: its own colliders where it has solid ones (the shape the world holds), else its meshes' own boxes. A skinned mesh's box
        // is in its root bone's space (Unity's localBounds), not the renderer's: a frozen soldier lying down was missed while a box beside him won.
        public static Score OffCross(Ray cross, in WillAct.Thing t)
        {
            var least = new Score { Off = float.MaxValue, Deep = float.MaxValue };
            if (!t.Root)
            {
                const int Steps = 32;
                for (int i = 0; i <= Steps; i++) Take(ref least, cross, Vector3.Lerp(t.A, t.B, i / (float)Steps), Mathf.Max(ThinnestR, t.R));
                return least;
            }
            t.Root.GetComponentsInChildren(solids);
            bool solid = false;
            foreach (var c in solids)
            {
                if (!c.enabled || c.isTrigger) continue;
                solid = true;
                if (c.Raycast(cross, out var hit, Reach))
                {
                    if (least.Off > 0f || hit.distance < least.Deep) least.Deep = hit.distance;
                    least.Off = 0f;
                    continue;
                }
                var cb = c.bounds;
                float along = Mathf.Max(0f, Vector3.Dot(cb.center - cross.origin, cross.direction));
                var p = cross.GetPoint(along);
                bool closest = !(c is MeshCollider mc) || mc.convex; // Unity finds the nearest point only on convex shapes
                Take(ref least, cross, closest ? c.ClosestPoint(p) : cb.ClosestPoint(p), 0f);
            }
            if (solid) return least;
            t.Root.GetComponentsInChildren(shapes);
            foreach (var s in shapes)
            {
                if (!s.enabled) continue;
                // the mesh's own box, turned with it: closer to the shape than the world's box
                var b = s.localBounds;
                var space = s is SkinnedMeshRenderer sk && sk.rootBone ? sk.rootBone : s.transform;
                var into = space.worldToLocalMatrix;
                var own = new Ray(into.MultiplyPoint3x4(cross.origin), into.MultiplyVector(cross.direction));
                if (b.IntersectRay(own, out float far))
                {
                    float deep = Vector3.Distance(cross.origin, space.localToWorldMatrix.MultiplyPoint3x4(own.GetPoint(far)));
                    if (least.Off > 0f || deep < least.Deep) least.Deep = deep;
                    least.Off = 0f;
                    continue;
                }
                float along = Mathf.Max(0f, Vector3.Dot(b.center - own.origin, own.direction));
                Take(ref least, cross, space.localToWorldMatrix.MultiplyPoint3x4(b.ClosestPoint(own.GetPoint(along))), 0f);
            }
            return least;
        }

        static void Take(ref Score least, Ray cross, Vector3 p, float r)
        {
            float along = Mathf.Max(0f, Vector3.Dot(p - cross.origin, cross.direction));
            float off = Mathf.Max(0f, Vector3.Distance(p, cross.GetPoint(along)) - r);
            if (off > least.Off || off == least.Off && along >= least.Deep) return;
            least.Off = off;
            least.Deep = along;
        }
    }

    // after everything that moves the camera and after every part has looked: what is picked here is drawn now and pressed next
    [DefaultExecutionOrder(32000)]
    sealed class FPickEnd : MonoBehaviour
    {
        void LateUpdate() => FPick.Pick();
    }
}
