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
        // the same spot with the haul camera on; the row is put back
        static IEnumerator HsCam(LoopHaul h, string name, Vector3 load)
        {
            var r = HaulRules.Live;
            float s = r.cameraS;
            var cam = O.Valley.Camera.Cam;
            var v0 = cam.WorldToViewportPoint(load);
            r.cameraS = 0.1f;
            r.camera = true;
            yield return Seconds(0.8f);
            load = h.Roped ? h.TheSledge.At + Vector3.up * 0.3f : W.Dragged != null ? W.Dragged.Mid : load;
            var v1 = cam.WorldToViewportPoint(load);
            Debug.Log($"LOOPC camera {name}: the load's middle in the picture (0 to 1 is in it, z behind him if negative): off {v0}, on {v1}");
            Check(v1.z > 0f && v1.y > 0f && v1.y < 1f && v1.x > 0f && v1.x < 1f, $"{name}: with the camera's switch on the load's middle is in the picture");
            yield return HsPlay(name + "_cam");
            r.camera = false;
            yield return Seconds(0.5f);
            var fc = O.Valley.Camera;
            Check(fc.HaulBack == 0f && fc.HaulUp == 0f && fc.HaulDown == 0f, $"{name}: the camera's switch off again gives the camera back whole");
            r.cameraS = s;
        }
    }
}
