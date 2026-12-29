using System.Collections;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // HAUL-WEIGHT-1, his hand and the load, measured on the bones he is drawn with (not on what the grip says of itself).
    public static partial class LoopTools
    {
        [DefaultExecutionOrder(31500)]
        sealed class HandWatch : MonoBehaviour
        {
            public WoodPiece Log;
            public LoopHaul Haul;
            public int N;
            public float ToLoad, ToLoadMax, HandUp, EndUp, FarUp, FarUpMax, Tool, ToolMax;
            Animator anim;
            Transform tool;
            Transform Bone(HumanBodyBones b) => anim.GetBoneTransform(b);
            void LateUpdate()
            {
                if (!anim)
                {
                    foreach (var a in O.Valley.Player.GetComponentsInChildren<Animator>()) if (a.isActiveAndEnabled && a.isHuman) anim = a;
                    if (!anim) return;
                }
                var r = Bone(HumanBodyBones.RightHand).position;
                var l = Bone(HumanBodyBones.LeftHand).position;
                var g = O.Valley.Ground;
                var me = O.Valley.Player.transform.position;
                Vector3 at;
                if (Log != null)
                {
                    bool a = Vector3.Distance(Log.A, me) < Vector3.Distance(Log.B, me);
                    var end = a ? Log.A : Log.B;
                    var far = a ? Log.B : Log.A;
                    float rad = Log.R * LoopGrip.WoodLook;
                    at = end + Vector3.up * rad;
                    EndUp += end.y - g.SurfaceHeight(end.x, end.z);
                    float up = Mathf.Abs(far.y - rad - g.SurfaceHeight(far.x, far.z));
                    FarUp += up;
                    FarUpMax = Mathf.Max(FarUpMax, up);
                }
                else if (Haul && Haul.Roped) at = Haul.TheSledge.Rope.GetPosition(1);
                else return;
                float d = Mathf.Min(Vector3.Distance(r, at), Vector3.Distance(l, at));
                N++;
                ToLoad += d;
                ToLoadMax = Mathf.Max(ToLoadMax, d);
                var near = Vector3.Distance(r, at) < Vector3.Distance(l, at) ? r : l;
                HandUp += near.y - g.SurfaceHeight(near.x, near.z);
                if (!tool) foreach (var t in O.Valley.Player.GetComponentsInChildren<Transform>()) if (t.name == "AxeEye") tool = t.parent;
                if (!tool || !tool.gameObject.activeInHierarchy) return;
                // the middle of the handle to the middle of his chest
                var chest = (Bone(HumanBodyBones.RightUpperArm).position + Bone(HumanBodyBones.LeftUpperArm).position) * 0.5f;
                var spine = Bone(HumanBodyBones.Spine).position;
                float td = Vector3.Distance(tool.TransformPoint(new Vector3(0f, 0f, 0.6f)), Vector3.Lerp(spine, chest, 0.5f));
                Tool += td;
                ToolMax = Mathf.Max(ToolMax, td);
            }
        }
        static HandWatch HandStart(LoopHaul h, WoodPiece log)
        {
            var w = new GameObject("hand watch").AddComponent<HandWatch>();
            w.Haul = h;
            w.Log = log;
            return w;
        }
        static void HandEnd(HandWatch w, string what)
        {
            float n = Mathf.Max(1, w.N);
            var at = w.Log != null ? "the top of the log's end" : "the rope's end";
            var log = w.Log != null ? $"; the end's middle {w.EndUp / n:0.00} m over the snow, the far end off it {w.FarUp / n * 100f:0.0} cm, at most {w.FarUpMax * 100f:0.0}" : "";
            Debug.Log($"LOOPC hand {what}: {w.N} frames, his wrist to {at} {w.ToLoad / n * 100f:0} cm, at most {w.ToLoadMax * 100f:0}; the hand {w.HandUp / n:0.00} m up{log}; the axe to his back {w.Tool / n * 100f:0} cm, at most {w.ToolMax * 100f:0}");
            Check(w.N > 20 && w.ToLoadMax < 0.2f, $"{what}: his hand is on {at}: the wrist at most {w.ToLoadMax * 100f:0} cm from it");
            Check(w.ToolMax < 0.4f, $"{what}: the axe lies at his back: at most {w.ToolMax * 100f:0} cm from the middle of it");
            if (w.Log != null) Check(w.FarUpMax < 0.05f, $"{what}: the far end is on the snow, at most {w.FarUpMax * 100f:0.0} cm off");
            Object.Destroy(w.gameObject);
        }
        // GE_HAUL_ONLY=scan: he stands still, the camera goes through distances, heights and tilts, and what is in the picture is written down
        static IEnumerator HsScan(LoopHaul h, string name)
        {
            GateInput.Hold(UnityEngine.InputSystem.Key.W, false);
            yield return Seconds(1f);
            var r = HaulRules.Live;
            float b0 = r.cameraBack, u0 = r.cameraUp, d0 = r.cameraDown, s0 = r.cameraS;
            var cam = O.Valley.Camera.Cam;
            var pl = O.Valley.Player.transform;
            r.cameraS = 0.05f;
            r.camera = true;
            foreach (float back in new[] { 0f, 1f, 2f, 3f })
                foreach (float up in new[] { 0f, 1f, 2f, 3f, 4f })
                    foreach (float down in new[] { 0f, 15f, 30f, 45f, 60f, 75f })
                    {
                        r.cameraBack = back;
                        r.cameraUp = up;
                        r.cameraDown = down;
                        yield return Seconds(0.4f);
                        var me = pl.position;
                        var mid = h.Roped ? h.TheSledge.At + Vector3.up * 0.3f : W.Dragged.Mid;
                        var to = Vector3.ProjectOnPlane(me - mid, Vector3.up).normalized;
                        Vector3 V(Vector3 p) => cam.WorldToViewportPoint(p);
                        Debug.Log($"LOOPC scan {name} back {back:0} up {up:0} down {down:0}: camera {Vector3.Distance(cam.transform.position, me + Vector3.up):0.0} m from him, pitch {cam.transform.eulerAngles.x:0}; load {V(mid)} its front {V(mid + to * 0.7f)} feet {V(me)} head {V(me + Vector3.up * 1.75f)}");
                    }
            r.camera = false;
            r.cameraBack = b0;
            r.cameraUp = u0;
            r.cameraDown = d0;
            r.cameraS = s0;
            yield return Seconds(0.5f);
        }
        // the look back: the same walk, the key up, held and up again; the mouse is moved while it is held and must not turn him
        static IEnumerator HsLook(LoopHaul h, string name)
        {
            var r = HaulRules.Live;
            var fc = O.Valley.Camera;
            var pl = O.Valley.Player;
            Vector3 Flat3(Vector3 v) => Vector3.ProjectOnPlane(v, Vector3.up);
            GateInput.Middle(true);
            yield return Seconds(0.5f);
            Check(h.LookK == 0f, $"{name}: with haul.look_back off the key does nothing");
            GateInput.Middle(false);
            yield return Frames(3);
            r.lookBack = true;

            yield return HsPlay(name + "_released");
            float yaw = fc.Yaw;
            float pitch = fc.Pitch;
            var a = pl.transform.position;
            float t = Time.time;
            yield return Seconds(1f);
            var free = Flat3(pl.transform.position - a) / (Time.time - t);
            GateInput.Middle(true);
            yield return Seconds(1f);
            a = pl.transform.position;
            t = Time.time;
            float off = 0f;
            while (Time.time - t < 1f)
            {
                GateInput.MoveDelta(new Vector2(30f, 8f));
                yield return null;
                off = Mathf.Max(off, Mathf.Abs(Mathf.DeltaAngle(yaw, pl.Yaw)));
            }
            var held = Flat3(pl.transform.position - a) / (Time.time - t);
            GateInput.MoveDelta(Vector2.zero);
            yield return Frames(3);
            yield return HsSeen(h, name);
            Check(h.LookK == 1f, $"{name}: the key held, the picture is swung round");
            Check(hsLoadIn && hsHimIn, $"{name}: the load's middle and his head are in the picture ({hsV})");
            Check(off < 0.5f && Mathf.Abs(fc.Pitch - pitch) < 1f, $"{name}: the mouse, moved while the key is held, turns his way by at most {off:0.00} degrees");
            Check(Vector3.Angle(free, held) < 3f && held.magnitude > free.magnitude * 0.97f, $"{name}: he walks on, {held.magnitude:0.00} m in a second held against {free.magnitude:0.00}, {Vector3.Angle(free, held):0.0} degrees off");
            yield return HsPlay(name + "_held");
            GateInput.Middle(false);
            yield return Seconds(1f);
            Check(h.LookK == 0f && Mathf.Abs(Mathf.DeltaAngle(fc.Yaw, yaw)) < 0.5f, $"{name}: released, the picture is back, his way {Mathf.DeltaAngle(fc.Yaw, yaw):0.00} degrees off");
            a = pl.transform.position;
            t = Time.time;
            yield return Seconds(1f);
            var after = Flat3(pl.transform.position - a) / (Time.time - t);
            Debug.Log($"LOOPC look {name}: a second's walk before {free.magnitude:0.000} m, held {held.magnitude:0.000}, after {after.magnitude:0.000}");
            yield return HsPlay(name + "_back");
            r.lookBack = false;
        }
        // the load let go while the key is still held, and the key with nothing in his hand
        static IEnumerator HsLookLetGo(LoopHaul h, string name)
        {
            HaulRules.Live.lookBack = true;
            var cam = O.Valley.Camera.Cam.transform;
            GateInput.Middle(true);
            yield return Seconds(1f);
            Check(h.LookK == 1f, $"{name}: swung round before he lets go");
            yield return GateInput.Tap(UnityEngine.InputSystem.Key.Q);
            yield return Seconds(0.5f);
            Check(!h.Roped && W.Dragged == null, $"{name}: Q lets go with the key held");
            var ahead = Quaternion.Euler(0f, O.Valley.Camera.Yaw, 0f) * Vector3.forward;
            float off = Vector3.Angle(Vector3.ProjectOnPlane(cam.forward, Vector3.up), ahead);
            Check(h.LookK == 0f && off < 1f, $"{name}: the load let go, the picture looks ahead again with the key still held ({off:0.0} degrees off)");
            GateInput.Middle(false);
            yield return Frames(3);
            HaulRules.Live.lookBack = false;
        }
        static string hsV;
        static bool hsLoadIn;
        static bool hsHimIn;
        [DefaultExecutionOrder(31400)]
        sealed class SeenWatch : MonoBehaviour
        {
            public LoopHaul Haul;
            public bool Done;
            // after every other script has had its turn: what the camera draws this frame
            void LateUpdate()
            {
                var cam = O.Valley.Camera.Cam;
                var load = Haul.Roped ? Haul.TheSledge.At + Vector3.up * 0.3f : W.Dragged.Mid;
                var head = O.Valley.Player.transform.position + Vector3.up * 1.7f;
                var v = cam.WorldToViewportPoint(load);
                var m = cam.WorldToViewportPoint(head);
                bool In(Vector3 p) => p.z > 0f && p.x > 0f && p.x < 1f && p.y > 0.08f && p.y < 1f;
                hsLoadIn = In(v);
                hsHimIn = In(m);
                hsV = $"load {v}, head {m}, the camera {Vector3.Distance(cam.transform.position, head):0.0} m from his head";
                Done = true;
            }
        }
        static IEnumerator HsSeen(LoopHaul h, string name)
        {
            var w = new GameObject("seen watch").AddComponent<SeenWatch>();
            w.Haul = h;
            while (!w.Done) yield return null;
            Debug.Log($"LOOPC look {name}: {hsV}");
            Object.Destroy(w.gameObject);
        }
        static bool HsScanning => System.Environment.GetEnvironmentVariable("GE_HAUL_ONLY") == "scan";
    }
}
