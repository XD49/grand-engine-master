using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop
{
    // HAUL-WEIGHT-1, the look back (the Lead, 29 Dec): while a rope or a dragged log is in his hand, holding one key swings the
    // picture round to in front of him, looking back at the load. Letting go brings it back. He keeps walking the way he was going.
    // Two switches must be on: the haul rule and haul.look_back, which is off until the director has judged it.
    // FollowCamera is not changed and knows nothing of this: it makes its own place each frame, that place is kept, the swung one is
    // drawn, and the kept one is put back before anything of the next frame asks the camera what he looks at.
    public sealed partial class LoopHaul
    {
        // the one line that names the key
        static bool LookKey => Mouse.current != null && Mouse.current.middleButton.isPressed;

        const float AimAtLoad = 0.6f;
        const float LookRadius = 0.2f;
        float lookK;
        bool looking;
        bool swung;
        float lookYaw;
        float lookRoom = 1f;
        Vector3 keptAt;
        Quaternion keptRot;
        Transform lookCam;
        readonly RaycastHit[] lookHits = new RaycastHit[32];
        /// <summary>How far the picture is swung round to the load, 0 to 1</summary>
        public float LookK => lookK;

        void LookWake()
        {
            if (!TryGetComponent<HaulLookFirst>(out _)) gameObject.AddComponent<HaulLookFirst>().Haul = this;
            if (!TryGetComponent<HaulLookLast>(out _)) gameObject.AddComponent<HaulLookLast>().Haul = this;
        }
        // the middle of what he pulls
        bool LoadAt(out Vector3 at)
        {
            at = default;
            if (Roped) at = TheSledge.At + Vector3.up * 0.3f;
            else if (rig && rig.Dragged != null) at = rig.Dragged.Mid;
            else return false;
            return true;
        }
        /// <summary>The camera's own place back again: first thing in a frame</summary>
        internal void LookRestore()
        {
            if (!swung) return;
            swung = false;
            if (lookCam) lookCam.SetPositionAndRotation(keptAt, keptRot);
        }
        /// <summary>Before the walker reads the mouse: while he looks back the mouse does not turn the way he walks</summary>
        internal void LookFirst()
        {
            LookRestore();
            var cam = one != null && one.Valley != null ? one.Valley.Camera : null;
            bool want = cam && On && Rules.lookBack && LookKey && CursorGate.Locked && !(inv && inv.PackShown) && LoadAt(out _);
            if (want && !looking) lookYaw = cam.Yaw;
            looking = want;
            if (!looking || cam.Settings == null) return;
            // Look adds the mouse's way after this; taken off here, the sum is where he was going
            var d = Mouse.current.delta.ReadValue() * cam.Settings.mouseSens;
            cam.Yaw = lookYaw - d.x;
            cam.Pitch += d.y;
        }
        /// <summary>After the camera and the body, before the HUD puts its plates on the picture</summary>
        internal void LookLast()
        {
            var cam = one != null && one.Valley != null ? one.Valley.Camera : null;
            if (!cam || (!looking && lookK <= 0f)) return;
            if (looking) cam.Yaw = lookYaw;
            // the load let go: the picture is his again at once
            if (!LoadAt(out var load) || !On)
            {
                lookK = 0f;
                looking = false;
                return;
            }
            lookK = Mathf.MoveTowards(lookK, looking ? 1f : 0f, Time.deltaTime / Mathf.Max(0.05f, Rules.lookS));
            float k = Mathf.SmoothStep(0f, 1f, lookK);
            if (k <= 0f) return;

            lookCam = cam.transform;
            keptAt = lookCam.position;
            keptRot = lookCam.rotation;
            var me = one.Valley.Player.transform.position;
            var chest = me + Vector3.up * 1.3f;
            var way = Flat(me - load);
            way = way.sqrMagnitude > 0.04f ? way.normalized : Quaternion.Euler(0f, cam.Yaw, 0f) * Vector3.forward;
            var right = Vector3.Cross(Vector3.up, way);
            var goal = me + way * Rules.lookFront + right * Rules.lookSide + Vector3.up * Rules.lookUp;

            // round him by his right side: the angle, the distance and the height each go their own way, never through him
            var a = keptAt - me;
            var b = goal - me;
            float a0 = Mathf.Atan2(a.x, a.z) * Mathf.Rad2Deg;
            float turn = Mathf.DeltaAngle(a0, Mathf.Atan2(b.x, b.z) * Mathf.Rad2Deg);
            if (turn > 90f) turn -= 360f;
            float far = Mathf.Lerp(Flat(a).magnitude, Flat(b).magnitude, k);
            var at = me + Quaternion.Euler(0f, a0 + turn * k, 0f) * Vector3.forward * far + Vector3.up * Mathf.Lerp(a.y, b.y, k);
            at = Clear(cam, chest, at);

            var to = Vector3.Lerp(chest, load, AimAtLoad) - at;
            var end = Quaternion.LookRotation(to).eulerAngles;
            var from = keptRot.eulerAngles;
            float view = Mathf.DeltaAngle(from.y, end.y);
            if (view > 90f) view -= 360f;
            var rot = Quaternion.Euler(Mathf.LerpAngle(from.x, end.x, k), from.y + view * k, 0f);
            lookCam.SetPositionAndRotation(at, rot);
            swung = true;
        }
        // not into the ground, a wall or the snow: nearer to him if something is in the way (in at once, out slowly)
        Vector3 Clear(FollowCamera cam, Vector3 chest, Vector3 at)
        {
            var d = at - chest;
            float len = d.magnitude;
            float room = len;
            int n = Physics.SphereCastNonAlloc(chest, LookRadius, d / Mathf.Max(0.01f, len), lookHits, len, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = lookHits[i].collider;
                // a cast that starts inside something says 0 m and no point: his own body
                if (lookHits[i].distance <= 0f && lookHits[i].point == Vector3.zero) continue;
                if (c.transform.IsChildOf(one.Valley.Player.transform)) continue;
                if (cam.Clip != null && cam.Thin(c)) continue;
                if (c.attachedRigidbody && !c.attachedRigidbody.isKinematic) continue;
                room = Mathf.Min(room, lookHits[i].distance);
            }
            float share = room / Mathf.Max(0.01f, len);
            lookRoom = share < lookRoom ? share : Mathf.MoveTowards(lookRoom, share, Time.deltaTime * 2f);
            at = chest + d * lookRoom;
            if (cam.SnowTop != null) at.y = Mathf.Max(at.y, cam.SnowTop(at.x, at.z) + LookRadius + cam.SnowClear);
            return at;
        }
        void LookOff()
        {
            LookRestore();
            looking = false;
            lookK = 0f;
            lookRoom = 1f;
        }
    }

    [DefaultExecutionOrder(-31990)]
    sealed class HaulLookFirst : MonoBehaviour
    {
        public LoopHaul Haul;
        void FixedUpdate()
        {
            if (Haul) Haul.LookRestore();
        }
        void Update()
        {
            if (Haul && Haul.isActiveAndEnabled) Haul.LookFirst();
        }
    }

    // after the camera (0), the body (200) and the tools (10000), before the HUD (29000)
    [DefaultExecutionOrder(28900)]
    sealed class HaulLookLast : MonoBehaviour
    {
        public LoopHaul Haul;
        void LateUpdate()
        {
            if (Haul && Haul.isActiveAndEnabled) Haul.LookLast();
        }
    }
}
