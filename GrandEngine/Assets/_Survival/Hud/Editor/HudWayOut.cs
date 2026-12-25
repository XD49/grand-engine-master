using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // CLIMB-SPEED-1, the way out at the wreck (HudGate.Legs with LEGS_ONLY=press). Real keys, the switch off and then on, from the same places.
    // It looks for two things: where he is held although his body has a free way, and whether the switch ever lets him into anything.
    public static partial class HudGate
    {
        sealed class Push
        {
            public Vector3 At;
            public float Yaw;
            public float Free;
            public float[] Went = new float[3];
            public float[] Deep = new float[3];
            public string[] In = new string[3];
            public Vector3[] End = new Vector3[3];
            public int[] Freed = new int[3];
        }

        // how far his whole body could go that way, a small step up: 0 = shut
        static float BodyFree(Vector3 at, Vector3 dir, float far)
        {
            var c = O.Valley.Player.Controller;
            float r = c.radius;
            var a = at + Vector3.up * (c.stepOffset + r);
            var b = at + Vector3.up * (c.height - r);
            float best = far;
            foreach (var h in Physics.CapsuleCastAll(a, b, r, dir, far, ~0, QueryTriggerInteraction.Ignore))
            {
                if (h.collider == c || h.collider.transform.IsChildOf(c.transform) || Physics.GetIgnoreCollision(h.collider, c)) continue;
                best = Mathf.Min(best, h.distance);
            }
            return best;
        }

        // the controller alone, all in one frame: 20 steps of 3 cm to 8 sides, as it is, without overlap recovery, and narrower
        static void Bare(Vector3 at)
        {
            var w = O.Valley.Player;
            var c = w.Controller;
            float radius = c.radius;
            float skin = c.skinWidth;
            float slope = c.slopeLimit;
            float stepUp = c.stepOffset;
            Log($"BARE at {at:0.00}: touches {w.Touches(at)}; deep {w.Deep(at, out string name) * 100f:0.0} cm in {name}; free way by side {string.Join(" ", Enumerable.Range(0, 8).Select(i => BodyFree(at, Quaternion.Euler(0f, 45f * i, 0f) * Vector3.forward, 0.8f).ToString("0.00")))}");
            foreach (string what in new[] { "as it is", "no overlap recovery", "0.48 m wide", "0.60 m wide", "0.70 m wide", "skin 1 cm (0.72 m wide)", "not pushed down", "any slope", "steps 0", "without the hull", "without the bank" })
            {
                c.enableOverlapRecovery = what != "no overlap recovery";
                c.radius = what == "0.48 m wide" ? 0.24f - skin : what == "0.60 m wide" ? 0.3f - skin : what == "0.70 m wide" ? 0.35f - skin : radius;
                c.skinWidth = what.StartsWith("skin") ? 0.01f : skin;
                c.slopeLimit = what == "any slope" ? 90f : slope;
                c.stepOffset = what == "steps 0" ? 0f : stepUp;
                var gone = Physics.OverlapSphere(at, 3f, ~0, QueryTriggerInteraction.Ignore).Where(q => what == "without the hull" && q.name.StartsWith("HULL") || what == "without the bank" && q.name.StartsWith("COL_BERM")).ToList();
                foreach (var q in gone) Physics.IgnoreCollision(q, c, true);
                float push = what == "not pushed down" ? 0f : 4f / 60f;
                var outs = new List<string>();
                for (int i = 0; i < 8; i++)
                {
                    c.enabled = false;
                    w.transform.position = at;
                    Physics.SyncTransforms();
                    c.enabled = true;
                    var d = Quaternion.Euler(0f, 45f * i, 0f) * Vector3.forward;
                    for (int k = 0; k < 20; k++) c.Move(d * 0.03f + Vector3.down * push);
                    var went = w.transform.position - at;
                    outs.Add($"{45 * i}: {new Vector2(went.x, went.z).magnitude:0.00} ({went.y:+0.00;-0.00})");
                }
                foreach (var q in gone) Physics.IgnoreCollision(q, c, false);
                Log($"BARE   {what}: {string.Join("; ", outs)}");
            }
            c.enableOverlapRecovery = true;
            c.radius = radius;
            c.skinWidth = skin;
            c.slopeLimit = slope;
            c.stepOffset = stepUp;
            c.enabled = false;
            w.transform.position = at;
            Physics.SyncTransforms();
            c.enabled = true;
        }

        static IEnumerator LegPress()
        {
            var w = O.Valley.Player;
            var c = w.Controller;
            var root = CrashWatchRig.I.CrashRoot;
            var solid = root.GetComponentsInChildren<Collider>().Where(q => q.enabled && !q.isTrigger).ToList();
            var box = solid[0].bounds;
            foreach (var q in solid) if ((q.bounds.center - w.transform.position).magnitude < 60f) box.Encapsulate(q.bounds);
            var places = new List<Vector3>();
            for (float x = box.min.x - 1f; x <= box.max.x + 1f; x += 0.8f)
                for (float z = box.min.z - 1f; z <= box.max.z + 1f; z += 0.8f)
                {
                    if (!O.Valley.Ground.Contains(x, z)) continue;
                    var p = new Vector3(x, w.SupportHeight(x, z), z);
                    if (Physics.CheckCapsule(p + Vector3.up * 0.5f, p + Vector3.up * 1.6f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    // near a thing of the wreck only
                    if (!Physics.OverlapCapsule(p + Vector3.up * 0.4f, p + Vector3.up * 1.5f, 0.7f, ~0, QueryTriggerInteraction.Ignore).Any(q => q.transform.IsChildOf(root))) continue;
                    places.Add(p);
                }
            // PRESS_AT = x,z;x,z: only these places, and 20 cm round them
            string only = System.Environment.GetEnvironmentVariable("PRESS_AT");
            if (!string.IsNullOrEmpty(only))
            {
                places.Clear();
                foreach (var t in only.Split(';'))
                {
                    var n = t.Split(',').Select(q => float.Parse(q, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
                    foreach (var o in new[] { Vector2.zero, new Vector2(0.2f, 0f), new Vector2(-0.2f, 0f), new Vector2(0f, 0.2f), new Vector2(0f, -0.2f) })
                        places.Add(new Vector3(n[0] + o.x, w.SupportHeight(n[0] + o.x, n[1] + o.y), n[1] + o.y));
                }
            }
            int most = int.TryParse(System.Environment.GetEnvironmentVariable("PRESS_MOST"), out int pm) ? pm : 60;
            int all = places.Count;
            if (all > most) places = Enumerable.Range(0, most).Select(i => places[i * all / most]).ToList();
            Log($"PRESS {solid.Count} solid things of the wreck; {all} places beside them, {places.Count} of them tried, 8 sides each, 1 s of W, the switch off and on");
            var rows = new List<Push>();
            int bares = 0;
            if (!string.IsNullOrEmpty(only))
                foreach (var p in places)
                {
                    O.Move.Place(p, 0f);
                    yield return Frames(20);
                    Bare(w.transform.position);
                    yield return null;
                }
            foreach (var p in places)
                for (int i = 0; i < 8; i++) rows.Add(new Push { At = p, Yaw = 45f * i });
            // off, off again (what the test itself scatters), on
            for (int k = 0; k < 3; k++)
            {
                Walker.WayOutForced = k == 2;
                foreach (var r in rows)
                {
                    O.Move.Place(r.At, r.Yaw);
                    O.Valley.Camera.ResetView(r.Yaw);
                    yield return Frames(8);
                    Keep();
                    var from = w.transform.position;
                    if (k == 0) r.Free = BodyFree(from, Quaternion.Euler(0f, r.Yaw, 0f) * Vector3.forward, 0.6f);
                    int was = w.WayOutFrames;
                    GateInput.Hold(Key.W, true);
                    for (int f = 0; f < 60; f++)
                    {
                        yield return null;
                        float d = w.Deep(w.transform.position, out string name);
                        if (d <= r.Deep[k]) continue;
                        r.Deep[k] = d;
                        r.In[k] = name;
                    }
                    GateInput.Hold(Key.W, false);
                    var went = w.transform.position - from;
                    went.y = 0f;
                    r.Went[k] = went.magnitude;
                    r.End[k] = w.transform.position;
                    r.Freed[k] = w.WayOutFrames - was;
                    // the controller alone, from the very place where he is held
                    if (k < 2 && r.Went[k] < 0.05f && r.Free >= 0.4f && bares++ < 20) Bare(w.transform.position);
                    yield return Frames(2);
                }
                Log($"PRESS switch {(k == 2 ? "ON" : k == 1 ? "off again" : "off")}: held (under 5 cm in 1 s) in {rows.Count(r => r.Went[k] < 0.05f)} of {rows.Count}, of those with a free way of 0.4 m or more: {rows.Count(r => r.Went[k] < 0.05f && r.Free >= 0.4f)}; the deepest in a thing {rows.Max(r => r.Deep[k]) * 100f:0.0} cm; freed in {rows.Count(r => r.Freed[k] > 0)} tries");
            }
            Walker.WayOutForced = false;
            foreach (var r in rows.Where(r => Mathf.Min(r.Went[0], r.Went[1]) < 0.05f && r.Free >= 0.4f).Take(40))
                Log($"PRESS held at {r.At:0.0}, {r.Yaw:0} deg, free way {r.Free:0.00}: went {r.Went[0]:0.00} off, {r.Went[1]:0.00} off again, {r.Went[2]:0.00} on (it moved him in {r.Freed[2]} frames); touches {w.Touches(r.At)}");
            foreach (var r in rows.Where(r => r.Freed[2] > 0).Take(40))
                Log($"PRESS freed at {r.At:0.0}, {r.Yaw:0} deg: went {r.Went[0]:0.00} off, {r.Went[1]:0.00} off again, {r.Went[2]:0.00} on, {r.Freed[2]} frames; deep {r.Deep[0] * 100f:0.0} / {r.Deep[1] * 100f:0.0} / {r.Deep[2] * 100f:0.0} cm {r.In[2]}; free way {r.Free:0.00}");
            Log($"PRESS the same try twice, switch off: over 10 cm apart in {rows.Count(r => Mathf.Abs(r.Went[0] - r.Went[1]) > 0.1f)} of {rows.Count}; off against on: {rows.Count(r => Mathf.Abs(r.Went[0] - r.Went[2]) > 0.1f)}");
            // the proof: with the switch on he never lies deeper than without it, but for the few mm it may leave him
            var worse = rows.Where(r => r.Deep[2] > Mathf.Max(r.Deep[0], r.Deep[1], Walker.WayOutDeep) + 0.001f).ToList();
            foreach (var r in worse.Take(10)) Log($"PRESS deeper with the switch at {r.At:0.0}, {r.Yaw:0} deg: {r.Deep[0] * 100f:0.0} / {r.Deep[1] * 100f:0.0} / {r.Deep[2] * 100f:0.0} cm in {r.In[2]}, freed {r.Freed[2]}");
            Say(worse.Count(r => r.Freed[2] > 0) == 0, $"the way out never let him into anything ({worse.Count} tries deeper with it on, {worse.Count(r => r.Freed[2] > 0)} of them where it moved him)");

            // the tries where it moved him, five times more each way: does it help or hinder there?
            foreach (var r in rows.Where(r => r.Freed[2] > 0).Take(6))
                foreach (bool on in new[] { false, true })
                {
                    Walker.WayOutForced = on;
                    var said = new List<string>();
                    for (int n = 0; n < 5; n++)
                    {
                        O.Move.Place(r.At, r.Yaw);
                        O.Valley.Camera.ResetView(r.Yaw);
                        yield return Frames(8);
                        Keep();
                        var from = w.transform.position;
                        int was = w.WayOutFrames;
                        GateInput.Hold(Key.W, true);
                        yield return Frames(60);
                        GateInput.Hold(Key.W, false);
                        var went = w.transform.position - from;
                        went.y = 0f;
                        said.Add($"{went.magnitude:0.00} ({w.WayOutFrames - was})");
                        yield return Frames(2);
                    }
                    Walker.WayOutForced = false;
                    Log($"PRESS again at {r.At:0.0}, {r.Yaw:0} deg, switch {(on ? "ON" : "off")}: {string.Join(", ", said)}  (m gone, frames that it moved him)");
                }

            // he walks INTO each named place, from 1.5 m away on 8 sides, the switch off: held short of it, the controller alone is tried there
            if (string.IsNullOrEmpty(only)) yield break;
            foreach (var p in places.Where((q, i) => i % 5 == 0))
                for (int i = 0; i < 8; i++)
                {
                    float yaw = 45f * i;
                    var from = p - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 1.5f;
                    from.y = w.SupportHeight(from.x, from.z);
                    if (Physics.CheckCapsule(from + Vector3.up * 0.5f, from + Vector3.up * 1.6f, 0.3f, ~0, QueryTriggerInteraction.Ignore))
                    {
                        Log($"PRESS into {p:0.0}, {yaw:0} deg: no room to start");
                        continue;
                    }
                    O.Move.Place(from, yaw);
                    O.Valley.Camera.ResetView(yaw);
                    yield return Frames(8);
                    Keep();
                    var start = w.transform.position;
                    GateInput.Hold(Key.W, true);
                    yield return Frames(90);
                    var late = w.transform.position;
                    yield return Frames(30);
                    GateInput.Hold(Key.W, false);
                    var end = w.transform.position;
                    float last = new Vector2(end.x - late.x, end.z - late.z).magnitude;
                    float went = new Vector2(end.x - start.x, end.z - start.z).magnitude;
                    float free = BodyFree(end, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward, 0.6f);
                    Log($"PRESS into {p:0.0}, {yaw:0} deg: went {went:0.00}, in the last half second {last:0.00}, ends at {end:0.00}, free way on {free:0.00}, touches {w.Touches(end)}{(last < 0.05f ? "  HELD" : "")}");
                    if (last < 0.05f) Bare(end);
                    yield return Frames(2);
                }
        }
    }
}
