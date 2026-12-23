using System.Collections.Generic;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    // VEH-1: the vehicle's marks. Every place that touches presses the snow as feet do (MovePack: the ground's own snow, so a driven road is firmer and faster the second time)
    // and draws its rut in the fine layer (SnowPrints). The two can be switched off apart, to see what each costs.
    [RequireComponent(typeof(VehicleBody))]
    public sealed class VehicleTracks : MonoBehaviour
    {
        public MoveRig Rig;
        public int Who = 40;
        public static bool Press, Ruts;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Press = Ruts = true; BatchM = 1f; SpreadMs = 2f; }
        public const float StepM = 0.15f;
        // Any change of the ground's snow draws a whole 32 m piece of ground again (6 to 9 ms), and at 10 m/s a mark every 0.15 m did that in every frame. So the marks wait and go in
        // together, once each metre driven: the ruts in one frame, the packing in the next. The front of it leads by more than that, so nothing is seen to come late. BatchM 0 = at once.
        public static float BatchM;
        // A batch's marks together cost up to 10 ms in one frame: so each frame takes marks for this long at most and leaves the rest to the next. 0 = the whole batch at once.
        public static float SpreadMs;
        /// <summary>What the last frame's marks cost, ms (without the redraw)</summary>
        public float Ms { get; private set; }

        struct Waiting { public Vector3 P; public Vector2 Ahead; public float Half, Floor, Sunk; }
        List<Waiting> ruts = new List<Waiting>(), packs = new List<Waiting>(), rutsNow = new List<Waiting>(), packsNow = new List<Waiting>();
        VehicleBody body;
        Vector3[] last = new Vector3[0];
        Vector3 flushedAt;
        float flushedT;
        int doing, next; // 0 nothing, 1 the ruts, 2 the packing; the next mark of the batch

        public void Forget() { last = new Vector3[0]; ruts.Clear(); packs.Clear(); rutsNow.Clear(); packsNow.Clear(); doing = next = 0; }

        void FixedUpdate()
        {
            if (!body) body = GetComponent<VehicleBody>();
            if (!Rig || !Rig.Ready || body.S == null) return;
            if (last.Length != body.Places.Count) { last = new Vector3[body.Places.Count]; for (int k = 0; k < last.Length; k++) last[k] = Vector3.positiveInfinity; }
            for (int k = 0; k < last.Length; k++)
            {
                var c = body.Places[k];
                if (!c.Down || !c.OnSnow) { last[k] = Vector3.positiveInfinity; continue; }
                var p = c.Point;
                bool fresh = float.IsInfinity(last[k].x) || (p - last[k]).sqrMagnitude > 9f;
                float d = fresh ? StepM : Vector2.Distance(new Vector2(p.x, p.z), new Vector2(last[k].x, last[k].z));
                if (d < StepM) continue;
                int n = fresh ? 1 : Mathf.Clamp(Mathf.FloorToInt(d / StepM), 1, 6);
                for (int i = 1; i <= n; i++) Mark(c, fresh ? p : Vector3.Lerp(last[k], p, (float)i / n));
                last[k] = p;
            }
        }
        void Update()
        {
            Ms = 0f;
            if (ruts.Count + packs.Count + rutsNow.Count + packsNow.Count == 0 || !Rig || !Rig.Ready) return;
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            if (doing == 0 && ((transform.position - flushedAt).sqrMagnitude >= BatchM * BatchM || Time.time - flushedT > 0.5f))
            {
                // the next batch: what has waited until now
                (ruts, rutsNow) = (rutsNow, ruts);
                (packs, packsNow) = (packsNow, packs);
                next = 0;
                doing = 1;
                flushedAt = transform.position;
                flushedT = Time.time;
            }
            // half a batch or more already waits behind this one: it goes faster, so the marks never fall far back
            float behind = BatchM > 0f ? (transform.position - flushedAt).magnitude / BatchM * 2f : 1f;
            bool Over() => SpreadMs > 0f && (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency >= SpreadMs * Mathf.Max(1f, behind);
            if (doing == 1)
            {
                // the back runs in the front's rut: where the leading edge of a mark is pressed already there is nothing to draw (a mark costs about 0.3 ms)
                for (; next < rutsNow.Count; next++)
                {
                    if (next > 0 && Over()) break;
                    var w = rutsNow[next];
                    if (Rig.Prints.TopHeight(w.P.x + w.Ahead.x, w.P.z + w.Ahead.y) > w.Floor + 0.015f) Rig.Prints.PressDisc(w.P.x, w.P.z, w.Half, w.Floor);
                }
                if (next >= rutsNow.Count)
                {
                    rutsNow.Clear();
                    next = 0;
                    doing = packsNow.Count > 0 ? 2 : 0;
                }
            }
            else if (doing == 2)
            {
                for (; next < packsNow.Count; next++)
                {
                    if (next > 0 && Over()) break;
                    var w = packsNow[next];
                    Rig.Pack.Pass(Rig.Settings.pack, Who, w.P.x, w.P.z, Mathf.Max(w.Half, 0.36f), Time.time, w.Sunk);
                }
                if (next >= packsNow.Count)
                {
                    packsNow.Clear();
                    next = 0;
                    doing = 0;
                }
            }
            Ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency;
        }

        void Mark(VehicleBody.Place c, Vector3 p)
        {
            var g = body.Ground;
            float sunk = c.Loose > 0.001f ? Mathf.Clamp01(c.SinkM / c.Loose) : 0f, loose = g.LooseDepth(p.x, p.z);
            float floor = g.FirmHeight(p.x, p.z) + loose * (1f - sunk);
            if (loose <= 0.01f || sunk <= 0.01f) return;
            var v = body.Rb.linearVelocity;
            var w = new Waiting { P = p, Ahead = new Vector2(v.x, v.z).normalized * (c.HalfWide * 0.7f), Half = c.HalfWide, Floor = floor, Sunk = sunk };
            if (Ruts) ruts.Add(w);
            if (Press) packs.Add(w);
        }
    }
}
