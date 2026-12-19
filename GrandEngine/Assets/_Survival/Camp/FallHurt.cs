using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Move;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.Camp
{
    // FALL-1 (director 12-20, the floor that crumbles): the player's MoveBody says a drop landed (Move's fall rules give the hurt);
    // here it hurts him (health when health is on, else warmth, as a bite does), is heard (a grunt and a heavy landing) and seen
    // (the view dips and comes back). Added by LoopSfx, so the one world and the siege both have it.
    [DefaultExecutionOrder(2000)] // after the follow camera and the gun have set the view this frame
    public sealed class FallHurt : MonoBehaviour
    {
        [Tooltip("The view dips this far down at a hurting fall, m, and tips down this much, deg; back in this long, s")] public float dipM = 0.28f, dipDeg = 6f, dipS = 0.5f;
        OneRig one; MoveBody body; ColdBody cold; Camera cam; float dipT = -9f, dipK;
        public int Heard { get; private set; }
        public string LastThud { get; private set; } = ""; public string LastGrunt { get; private set; } = ""; // the gate reads what played

        // he landed on a built piece (a wall cell, a floor unit, a stair): the wood thud; else the snow one. Built = the ray down hits a
        // wall cell, or something standing 0.2 m or more over the ground's surface
        bool OnBuilt(Vector3 at)
        {
            if (!Physics.Raycast(at + Vector3.up * 0.4f, Vector3.down, out var h, 1.2f, ~0, QueryTriggerInteraction.Ignore)) return false;
            if (h.collider.GetComponentInParent<IBreakCell>() != null) return true;
            var g = one != null && one.Valley != null ? one.Valley.Ground : null;
            return g != null && h.point.y > g.SurfaceHeight(h.point.x, h.point.z) + 0.2f;
        }

        void LateUpdate()
        {
            if (!body)
            {
                if (!one) one = FindAnyObjectByType<OneRig>(); if (!one || !one.Ready || one.Valley.Player == null) return;
                body = one.Valley.Player.GetComponent<MoveBody>(); if (!body) return; body.Fell += Landed;
            }
            if (!cam) cam = one.Valley.Camera ? one.Valley.Camera.Cam : null;
            float u = (Time.time - dipT) / Mathf.Max(0.05f, dipS); if (u >= 1f || !cam || dipK <= 0f) return;
            float k = dipK * (u < 0.15f ? u / 0.15f : 1f - (u - 0.15f) / 0.85f); /* down fast, up slow */
            cam.transform.position += Vector3.down * (dipM * k); cam.transform.rotation = Quaternion.AngleAxis(dipDeg * k, cam.transform.right) * cam.transform.rotation;
        }
        void OnDestroy() { if (body) body.Fell -= Landed; }

        void Landed(float dropM, float looseM, float hurt)
        {
            if (!cold) cold = FindAnyObjectByType<ColdBody>();
            var at = body.transform.position;
            if (hurt > 0f && cold && !cold.Dying)
            {
                if (cold.Cold.healthOn) { cold.Health = Mathf.Max(0f, cold.Health - hurt); if (cold.Health <= 0f) cold.Kill("the fall killed you"); }
                else { cold.Warmth = Mathf.Max(0f, cold.Warmth - hurt); if (cold.Warmth <= 0f) cold.Kill("the fall killed you"); }
            }
            /* heard (SND-FALL-1): the thud on what he lands on (a built piece: wood, else snow), a grunt when it hurts (light under 20, hard from 20) */
            bool wood = OnBuilt(at); LastThud = wood ? "fall_land_thud_wood" : "fall_land_thud_snow"; LastGrunt = hurt <= 0f ? "" : hurt < 20f ? "fall_grunt_hurt_light" : "fall_grunt_hurt_hard";
            if (hurt > 0f) { Sfx.Play(LastThud, at, 1f, 1f); Sfx.Play(LastGrunt, at + Vector3.up * 1.5f, 1f, 1f); Heard++; dipK = Mathf.Clamp01(0.5f + hurt / 30f); dipT = Time.time; }
            else if (dropM >= 1f) { Sfx.Play(LastThud, at, 0.8f, 1f); Heard++; dipK = 0.25f; dipT = Time.time; }
            else LastThud = "";
            Debug.Log($"FALL a drop of {dropM:0.00} m onto {looseM:0.00} m of loose snow: hurt {hurt:0.0}{(cold ? $", health {cold.Health:0}, warmth {cold.Warmth:0}" : "")}");
        }
    }
}
