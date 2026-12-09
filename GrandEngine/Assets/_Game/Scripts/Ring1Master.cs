using UnityEngine;

namespace GrandEngine
{
    // CHAR-2: the ring 1 player wears the masked Master (CHAR-1's MasterBody) instead of the yellow capsule (knob master_body_on,
    // default 1; 0 = the capsule). View only: it reads what the Engineer and the sim already did this frame and plays it.
    //   move speed and turning -> idle / walk / run; gun out (aim or fire held in a fight) -> the aim layer; a shot -> Fire;
    //   hp drops -> Hit; down -> Fall (the body stays where it fell); the wake -> Revive; right mouse mining -> Chop, again each
    //   time the swing ends; hold-E repair / relight -> Dig while held; walking over a dropped sack -> Lift.
    public class Ring1Master : MonoBehaviour
    {
        public static bool Wanted => Knobs.Get("master_body_on", 1f) > 0f;
        public GrandEngine.MasterBody.MasterBody Body;
        Engineer en; Transform oldBody, host; GameObject pick; // ART-IN-1: Art's pick, out while mining
        Vector3 last; bool hasLast; float lastHp; bool wasDown; int seenShots, seenPicks; float chopNext;

        public static Ring1Master Attach(Engineer en, Transform oldBody)
        {
            var kit = MasterKitLink.Load();
            if (!kit || !kit.model) { Debug.LogWarning("CHAR-2: no MasterKit (Resources/Master/MasterKitLink); the capsule stays"); return null; }
            var h = new GameObject("Master").transform;
            h.SetParent(en.transform, false); h.rotation = Quaternion.Euler(0f, oldBody.eulerAngles.y, 0f);
            var m = en.gameObject.AddComponent<Ring1Master>();
            m.en = en; m.oldBody = oldBody; m.host = h;
            m.Body = GrandEngine.MasterBody.MasterBody.Attach(h.gameObject, kit);
            foreach (var r in oldBody.GetComponentsInChildren<Renderer>(true)) r.enabled = false; // hide the capsule, helmet, visor, pack
            m.lastHp = en.hp; m.seenShots = Fight.ShotsShown; m.seenPicks = Sack.Picks;
            if (m.Body.Gun) m.pick = BaseArt.MakePick(m.Body.Gun.parent, h); // the gun's parent is the right hand bone
            return m;
        }

        // ART-IN-1 (Lead): the pick shows in the right hand only while mining, only once you own one (a Pick in the pack), never when down
        public static bool ShowPick(bool mining, bool down, int picksOwned) => mining && !down && picksOwned > 0;
        void LateUpdate() // after Engineer.Update moved and turned the old body
        {
            if (!Body) return;
            float dt = Time.deltaTime;
            var p = transform.position;
            host.rotation = Quaternion.Euler(0f, oldBody.eulerAngles.y, 0f);
            bool down = en.Dead;
            if (down && !wasDown) Body.Fall();
            if (!down && wasDown) { Body.Revive(); hasLast = false; }
            wasDown = down;
            if (!down && en.hp < lastHp - 0.01f) Body.Hit();
            lastHp = en.hp;

            float speed = 0f;
            if (hasLast && dt > 0f) { var v = p - last; v.y = 0f; speed = v.magnitude / dt; if (speed > 15f) speed = 0f; } // a wake teleport is no run
            last = p; hasLast = true;

            bool aiming = Fight.On && (Fight.Aiming || In.LeftHeld || Knobs.GetI("cam_gun_out_aim_pose", 1) == 1); // FUN-1c: gun out = aim pose
            Body.AimPoint = p + Vector3.up * 1.4f + Quaternion.Euler(0f, Fight.Yaw, 0f) * Vector3.forward * 20f;
            Body.SetMove(speed, 0f, aiming);
            if (Fight.ShotsShown != seenShots) { seenShots = Fight.ShotsShown; Body.Fire(); }
            if (Sack.Picks != seenPicks) { seenPicks = Sack.Picks; if (!down) Body.Lift(); }

            bool mining = en.MineFrame >= Time.frameCount - 1;
            if (mining && Time.time >= chopNext && Body.Kit.chop) { Body.Chop(); chopNext = Time.time + Mathf.Max(0.3f, Body.Kit.chop.length - Knobs.Get("master_blend_s", 0.2f)); }
            if (!mining) chopNext = 0f;
            bool pickOut = ShowPick(mining, down, en.CountOf(OreType.Pick));
            if (pick && pick.activeSelf != pickOut) pick.SetActive(pickOut);
            Body.Dig(!down && en.FixFrame >= Time.frameCount - 1);
            Body.Tick(dt);
            if (pick && pickOut && Body.Gun) Body.Gun.gameObject.SetActive(false); // ART-IN-1: the pick and the pistol never share the hand
        }
    }
}
