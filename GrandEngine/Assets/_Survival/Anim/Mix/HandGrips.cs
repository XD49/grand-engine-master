using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // FINGERS65-1: how the five fingers of each hand lie on what he holds. Every angle is a row of Tables/hand_grips.csv, tuned there and never here.
    // A row is item_hand_finger (rifle_right_index). bend_1..3: how far each joint is closed from a straight finger, deg. side: toward the thumb's side.
    // over: across the palm (the thumb). twist: about its own length. The row item_hand_place moves the whole hand from where the body put it, mm and deg,
    // in the item's own axes (x right, y up, z ahead). The row item_hand_fist is for a shaft (axe, shovel): its long way (z) goes through the point x_mm, y_mm,
    // z_mm of the hand, in the hand's own axes, lying as turn_x..z say from the hand's x; the place row's z_mm then slides the hand along it, and roll is how far (deg) the hand may go round the shaft to follow his forearm, which spares the wrist and the arm's reach. A thing that hangs on the wrist is seated in the fist instead, the hand staying. One of these per body, so each player has their own. NOT IN THE GAME: nothing makes one but the test.
    [DefaultExecutionOrder(30200)] // after LoopGrip (30100), which puts the hands on the axe and the shovel
    public sealed class HandGrips : MonoBehaviour
    {
        public static readonly string[] Fingers = { "thumb", "index", "middle", "ring", "little" };
        public const string File = "hand_grips";

        public static TableSpec Spec() => new TableSpec(File)
            .Optional("bend_1", -40f, 110f).Optional("bend_2", -20f, 120f).Optional("bend_3", -20f, 90f)
            .Optional("side", -40f, 60f).Optional("over", -40f, 90f).Optional("twist", -90f, 90f)
            .Optional("x_mm", -150f, 150f).Optional("y_mm", -150f, 150f).Optional("z_mm", -150f, 150f)
            .Optional("roll", 0f, 180f).Optional("turn_x", -180f, 180f).Optional("turn_y", -180f, 180f).Optional("turn_z", -180f, 180f)
            .OptionalText("note", 200);
        public static readonly string[] Angles = { "bend_1", "bend_2", "bend_3", "side", "over", "twist" };
        static readonly string[] PlaceCols = { "x_mm", "y_mm", "z_mm", "turn_x", "turn_y", "turn_z" };

        public sealed class Finger
        {
            public string Name; public readonly Transform[] Joint = new Transform[3]; public Transform Tip;
            public readonly float[] At = new float[6]; public bool Set; // the six angles that hold now
            internal readonly float[] From = new float[6], To = new float[6];
            internal readonly Quaternion[] Rest = new Quaternion[3]; internal readonly Vector3[] Bend = new Vector3[3]; internal Vector3 Side, Over, Long;
        }
        public sealed class Hand
        {
            public bool Right; public Transform Upper, Fore, Wrist; public readonly Finger[] Finger = new Finger[5]; public readonly float[] Place = new float[6];
            /// <summary>What this hand holds: the first word of its rows; empty = the clip's own fingers</summary>
            public string Item = "";
            /// <summary>The held thing: the place row is in its axes</summary>
            public Transform Thing;
            internal string Shown; internal float Turn = 1f; public readonly float[] Fist = new float[6]; public bool Shaft; public float Roll; internal float Rolled; internal Quaternion WristRest; internal readonly float[] From = new float[6], To = new float[6];
            /// <summary>1 = the rows' pose, 0 = the clip's own fingers</summary>
            public float Share;
        }
        public readonly Hand Left = new Hand(), Right = new Hand { Right = true };
        public bool Ready { get; private set; }
        /// <summary>How many rows the table gave; 0 = it was refused, and the hands stay as they are</summary>
        public int Rows => table != null ? table.Rows.Count : 0;

        public float EaseS = 0.15f;
        /// <summary>How much of the hand's twist about the forearm the forearm itself takes; the wrist's skin is wrung when it takes none</summary>
        public float ForeTwist = 0.5f;
        /// <summary>The twist left between forearm and hand, deg, for the checks</summary>
        public static float TwistOf(Hand h)
        {
            var ax = h.Wrist.localPosition.normalized; var q = h.Wrist.localRotation * Quaternion.Inverse(h.WristRest); float t = 2f * Mathf.Atan2(Vector3.Dot(new Vector3(q.x, q.y, q.z), ax), q.w) * Mathf.Rad2Deg; return Mathf.DeltaAngle(0f, t);
        }
        Table table;

        public void Load(string path = null) { table = TableReader.Load(Spec(), path ?? Path.Combine(TableReader.Dir, File + ".csv"), null); Left.Shown = Right.Shown = null; }

        /// <summary>made: the body as its file has it, fingers straight. False when it has no five fingers</summary>
        public bool Bind(Animator body, GameObject made)
        {
            var rest = new Dictionary<string, Transform>(); foreach (var t in made.GetComponentsInChildren<Transform>(true)) rest[t.name] = t;
            Ready = One(body, rest, Left, "Left") && One(body, rest, Right, "Right"); if (table == null) Load(); return Ready;
        }

        static bool One(Animator a, Dictionary<string, Transform> rest, Hand h, string side)
        {
            Transform B(string n) => a.GetBoneTransform((HumanBodyBones)System.Enum.Parse(typeof(HumanBodyBones), side + n));
            h.Upper = B("UpperArm"); h.Fore = B("LowerArm"); h.Wrist = B("Hand"); var joints = new[] { "Proximal", "Intermediate", "Distal" }; var names = new[] { "Thumb", "Index", "Middle", "Ring", "Little" };
            for (int f = 0; f < 5; f++)
            {
                var g = h.Finger[f] = new Finger { Name = Fingers[f] };
                for (int j = 0; j < 3; j++) { g.Joint[j] = B(names[f] + joints[j]); if (!g.Joint[j] || !rest.ContainsKey(g.Joint[j].name)) return false; }
                g.Tip = g.Joint[2].childCount > 0 ? g.Joint[2].GetChild(0) : g.Joint[2];
            }
            // the axes, from the straight hand: where the palm looks, and where the thumb's side is
            Vector3 P(Transform t) => rest[t.name].position; var w = P(h.Wrist); var ix = P(h.Finger[1].Joint[0]); var lt = P(h.Finger[4].Joint[0]);
            var toThumb = Vector3.ProjectOnPlane(ix - lt, (ix + lt) * 0.5f - w).normalized; var palm = Vector3.Cross(((ix + lt) * 0.5f - w).normalized, toThumb); if (!h.Right) palm = -palm;
            foreach (var g in h.Finger)
            {
                bool thumb = g.Name == "thumb"; var close = thumb ? (-toThumb + palm * 0.5f).normalized : palm;
                for (int j = 0; j < 3; j++)
                {
                    var r = rest[g.Joint[j].name]; var next = j < 2 ? P(g.Joint[j + 1]) : P(g.Tip); var d = (next - r.position).normalized; var inv = Quaternion.Inverse(r.rotation);
                    g.Rest[j] = r.localRotation; g.Bend[j] = inv * Vector3.Cross(d, close).normalized;
                    if (j == 0) { g.Side = inv * Vector3.Cross(d, toThumb).normalized; g.Over = inv * Vector3.Cross(d, palm).normalized; g.Long = inv * d; }
                }
            }
            h.WristRest = rest[h.Wrist.name].localRotation; return h.Upper && h.Fore && h.Wrist;
        }

        /// <summary>The rows of what the hand holds; it goes over to them from the rows it had</summary>
        void Take(Hand h)
        {
            string pre = h.Item + (h.Right ? "_right_" : "_left_"); bool fresh = h.Share <= 0f; h.Shown = h.Item; h.Rolled = 0f; h.Turn = fresh ? 1f : 0f; var p = table?[pre + "place"];
            foreach (var f in h.Finger) { var r = table?[pre + f.Name]; f.Set = r != null; Aim(r, Angles, f.At, f.From, f.To); } Aim(p, PlaceCols, h.Place, h.From, h.To);
            var s = table?[pre + "fist"]; h.Shaft = s != null; if (h.Shaft) for (int i = 0; i < 6; i++) h.Fist[i] = s.Has(PlaceCols[i]) ? s.Number(PlaceCols[i]) : 0f; h.Roll = s != null && s.Has("roll") ? s.Number("roll") : 0f;
        }
        static void Aim(TableRow r, string[] cols, float[] at, float[] from, float[] to) { for (int i = 0; i < 6; i++) { from[i] = at[i]; to[i] = r != null && r.Has(cols[i]) ? r.Number(cols[i]) : 0f; } }
        static void Go(float[] at, float[] from, float[] to, float u) { for (int i = 0; i < 6; i++) at[i] = Mathf.Lerp(from[i], to[i], u); }

        void LateUpdate()
        {
            if (!Ready) return; float step = Time.deltaTime / Mathf.Max(0.01f, EaseS);
            foreach (var h in new[] { Left, Right })
            {
                bool any = false; if (h.Shown != h.Item && h.Item != "") Take(h); if (h.Item != "") foreach (var f in h.Finger) any |= f.Set; h.Share = Mathf.MoveTowards(h.Share, any ? 1f : 0f, step); if (h.Share <= 0f) h.Shown = null;
                h.Turn = Mathf.MoveTowards(h.Turn, 1f, step); float u = Mathf.SmoothStep(0f, 1f, h.Turn); foreach (var f in h.Finger) Go(f.At, f.From, f.To, u); Go(h.Place, h.From, h.To, u);
                Pose(h, Mathf.SmoothStep(0f, 1f, h.Share));
            }
        }

        public void Pose(Hand h, float w)
        {
            if (w <= 0f) return; if (h.Thing) Move(h, w); foreach (var f in h.Finger) if (f.Set) Lay(f, w);
        }

        public static void Lay(Finger f, float w)
        {
            for (int j = 0; j < 3; j++)
            {
                var q = f.Rest[j]; if (j == 0) q *= Quaternion.AngleAxis(f.At[3], f.Side) * Quaternion.AngleAxis(f.At[4], f.Over); q *= Quaternion.AngleAxis(f.At[j], f.Bend[j]); if (j == 0) q *= Quaternion.AngleAxis(f.At[5], f.Long);
                f.Joint[j].localRotation = Quaternion.Slerp(f.Joint[j].localRotation, q, w);
            }
        }

        void Move(Hand h, float w)
        {
            if (h.Shaft)
            {
                var along = h.Thing.forward; var at = new Vector3(h.Fist[0], h.Fist[1], h.Fist[2]) * 0.001f; var r0 = h.Wrist.rotation; var lie = r0 * (Quaternion.Euler(h.Fist[3], h.Fist[4], h.Fist[5]) * Vector3.right);
                if (h.Thing.IsChildOf(h.Wrist)) { h.Thing.rotation = Quaternion.FromToRotation(along, lie) * h.Thing.rotation; h.Thing.position = h.Wrist.position + r0 * at - h.Thing.forward * (h.Place[2] * 0.001f); return; } // carried by the hand: the thing goes to the fist
                var r1 = Quaternion.FromToRotation(lie, along) * r0; var on = h.Thing.position + along * (Vector3.Dot(h.Wrist.position - h.Thing.position, along) + h.Place[2] * 0.001f);
                var from = h.Wrist.position; var r2 = r1;
                for (int pass = 0; pass < (h.Roll > 0f ? 2 : 1); pass++) // the second time from where the first has put the elbow
                {
                    if (h.Roll > 0f)
                    {
                        Vector3 arm = (on - h.Fore.position).normalized, a = Vector3.ProjectOnPlane(arm, along), b = Vector3.ProjectOnPlane(r1 * Vector3.up, along); // an arm that lies along the shaft says nothing about the roll
                        float go = Vector3.SignedAngle(b, a, along); if (go - h.Rolled > 180f) go -= 360f; else if (h.Rolled - go > 180f) go += 360f; // round the near way, or it flips from one side of the shaft to the other
                        h.Rolled = Mathf.Clamp(go, -h.Roll, h.Roll);
                        r2 = Quaternion.AngleAxis(h.Rolled * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.15f, 0.5f, a.magnitude)), along) * r1;
                    }
                    Reach(h, Vector3.Lerp(from, on - r2 * at, w));
                }
                h.Wrist.rotation = Quaternion.Slerp(r0, r2, w);
                var hand1 = h.Wrist.rotation; h.Fore.rotation *= Quaternion.AngleAxis(TwistOf(h) * ForeTwist * w, h.Wrist.localPosition.normalized); h.Wrist.rotation = hand1; return;
            }
            var q = h.Thing.rotation; var turn = Quaternion.Slerp(Quaternion.identity, q * Quaternion.Euler(h.Place[3], h.Place[4], h.Place[5]) * Quaternion.Inverse(q), w); var hand = turn * h.Wrist.rotation;
            Reach(h, h.Wrist.position + q * new Vector3(h.Place[0], h.Place[1], h.Place[2]) * (0.001f * w)); h.Wrist.rotation = hand;
        }

        /// <summary>The arm's two bones bring the wrist to a point, the elbow staying on its side</summary>
        public static void Reach(Hand h, Vector3 to)
        {
            Vector3 s = h.Upper.position, e = h.Fore.position, w = h.Wrist.position; float a = (e - s).magnitude, b = (w - e).magnitude, d = Mathf.Clamp((to - s).magnitude, Mathf.Abs(a - b) + 1e-4f, a + b - 1e-4f);
            float Ang(float x, float y, float z) => Mathf.Acos(Mathf.Clamp((x * x + y * y - z * z) / (2f * x * y), -1f, 1f)) * Mathf.Rad2Deg; var ax = Vector3.Cross(w - s, e - s); if (ax.sqrMagnitude < 1e-10f) return; ax.Normalize();
            float now = Vector3.Angle(w - s, e - s), want = Ang(a, d, b); h.Upper.rotation = Quaternion.AngleAxis(want - now, ax) * h.Upper.rotation;
            h.Fore.rotation = Quaternion.FromToRotation(h.Wrist.position - h.Fore.position, s + Quaternion.AngleAxis(0f, ax) * (w - s).normalized * d - h.Fore.position) * h.Fore.rotation;
            h.Upper.rotation = Quaternion.FromToRotation(h.Wrist.position - s, to - s) * h.Upper.rotation;
        }
    }
}
