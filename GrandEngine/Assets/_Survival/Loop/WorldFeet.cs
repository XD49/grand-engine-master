using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Loop
{
    // FOOT-PRINTS-1 (director 12-25: "this character's feet doesnt effect the snow yet"): the one player's feet press their prints.
    // The scene says "the feet make the track" (NightScene, HARD-1 C10), which stops the body pressing its own trench (MoveBody.FootPrintsOnly);
    // the feet that then pressed were the old body's (ColdMannequin.PressFoot), and the one player switches that body off. Nothing pressed:
    // no print was drawn, and the walk read no trail (MoveBody.LooseUnder reads a trail only where the fine layer was pressed).
    // This is the old body's rule on the new body's feet: a foot that lands presses a sole print down to where he stands, with the shallow
    // drag trace to the print before. Every size is read from the old body's own component in the scene (the same numbers, unchanged).
    [DefaultExecutionOrder(2100)] // after the body (200) and the one player (2000): the feet are where they are drawn
    public sealed class WorldFeet : MonoBehaviour
    {
        public static WorldFeet I { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; }
        /// <summary>Prints pressed / trace pieces pressed / feet that landed (gates)</summary>
        public int Prints { get; private set; } public int TracePresses { get; private set; } public int Lands { get; private set; }
        public string LastWhy { get; private set; } = "-";
        public Vector3 LastPrint => lastPrint;

        // the old body's numbers (ColdMannequin's fields and the scene's least loose snow); read from its component, these only if there is none
        float heelShare = 0.45f, tipShare = 0.55f, widthShare = 0.42f, runLonger = 1.3f, traceDepthShare = 0.2f, traceMaxM = 0.1f, traceWidthShare = 0.3f, rimM = 0.08f, minLooseM = 0.02f;
        bool dragTrace = true, read;
        // a foot has landed: the toe is the low one and slow against the ground (the old body's two numbers: AnimSettings.feet)
        const float LowBandM = 0.06f; // the two speeds are the new body's own (MixSettings.plantSpeedShare, plantSpeedMin: the same numbers the old body has)

        struct Foot { public Transform Ankle, Toe; public Vector3 Prev; public bool Have, Down; public float Speed; }
        Foot l, r; MixBody bones; Vector3 lastPrint; bool hasLast; MoveBody body;

        void ReadOld()
        {
            read = true;
            foreach (var m in FindObjectsByType<ColdMannequin>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                heelShare = m.heelShare; tipShare = m.tipShare; widthShare = m.widthShare; runLonger = m.runLonger; dragTrace = m.dragTrace;
                traceDepthShare = m.traceDepthShare; traceMaxM = m.traceMaxM; traceWidthShare = m.traceWidthShare; rimM = m.rimM;
                break;
            }
            var ns = FindAnyObjectByType<NightScene>(); if (ns && ns.Settings) minLooseM = ns.Settings.printMinLooseM;
        }

        void Awake() { I = this; }

        void LateUpdate()
        {
            var wp = WorldPlayer.I; var rig = wp ? wp.Rig : null; var mix = rig ? rig.Mix : null; if (!mix || !mix.Anim) return;
            if (!read) ReadOld();
            if (bones != mix)
            {
                bones = mix; var an = mix.Anim;
                l = new Foot { Ankle = an.GetBoneTransform(HumanBodyBones.LeftFoot), Toe = an.GetBoneTransform(HumanBodyBones.LeftToes) };
                r = new Foot { Ankle = an.GetBoneTransform(HumanBodyBones.RightFoot), Toe = an.GetBoneTransform(HumanBodyBones.RightToes) };
                if (!l.Toe) l.Toe = l.Ankle; if (!r.Toe) r.Toe = r.Ankle;
            }
            if (!l.Ankle || !r.Ankle) return;
            var w = rig.Player; if (!body || body.gameObject != w.gameObject) body = w.GetComponent<MoveBody>();
            // SNOW-PLATE (Lead 12-25): prints stop where he can no longer stand, whatever the move rules' number becomes (bare hands, climbing gear); 0 = the limit is off
            if (body && body.Prints && body.Settings && body.Prints.SteepDeg > 0f) { float top = Mathf.Max(body.Settings.slope.walkCapDeg, body.Settings.climb.handsToDeg); if (top > 0f) body.Prints.SteepDeg = top; }
            float dt = Time.deltaTime; if (dt <= 0f) return;
            bool onFeet = w.Grounded && !w.Swimming && !mix.Climbing && !mix.ClimbExiting && !(rig.Free && rig.Free.OnWall) && !mix.Dead;
            float low = Mathf.Min(l.Toe.position.y, r.Toe.position.y);
            Step(ref l, w, onFeet, low, dt); Step(ref r, w, onFeet, low, dt);
        }

        void Step(ref Foot k, Walker w, bool onFeet, float low, float dt)
        {
            var toe = k.Toe.position; var v = k.Have ? toe - k.Prev : Vector3.zero; v.y = 0f; k.Speed = v.magnitude / dt; bool had = k.Have; k.Prev = toe; k.Have = true;
            if (v.sqrMagnitude > 9f) { k.Down = false; return; } // he was put somewhere else
            var ms = bones.Settings; float go = w.Speed, slow = Mathf.Max(ms.plantSpeedMin, ms.plantSpeedShare * go);
            bool moving = onFeet && go > 0.05f && had, lowNow = toe.y - low < LowBandM;
            if (!k.Down && moving && lowNow && k.Speed < slow) { k.Down = true; Lands++; Press(k.Ankle.position, toe); }
            else if (k.Down && (!moving || !lowNow || k.Speed > slow * 2.5f)) k.Down = false;
        }

        // the old body's print (ColdMannequin.PressFoot), on the body that walks now
        void Press(Vector3 ankle, Vector3 toe)
        {
            if (!body || !body.FootPrintsOnly) { LastWhy = "the scene does not ask the feet for the track"; return; }
            var sp = body.Prints; if (!sp || sp.Data == null) { LastWhy = "no fine layer"; return; }
            var w = body.GetComponent<Walker>();
            var along = toe - ankle; along.y = 0f; float len = along.magnitude;
            if (len < 0.03f) { along = w.transform.forward; along.y = 0f; along.Normalize(); len = 0.12f; } else along /= len;
            var heel = ankle - along * len * heelShare; var tip = toe + along * len * tipShare * (body.Sprinting ? runLonger : 1f);
            var centre = (heel + tip) * 0.5f; var h = tip - heel; h.y = 0f;
            float sole = w.SupportHeight(centre.x, centre.z);
            if (sp.UntouchedTop(centre.x, centre.z) - sole <= minLooseM) { LastWhy = "less loose snow than a print needs"; hasLast = false; return; }
            if (dragTrace) Trace(sp, w, centre, len * traceWidthShare);
            if (sp.PressSole(centre, along, h.magnitude * 0.5f, len * widthShare, sole, rimM) > 0) Prints++;
            else LastWhy = $"nothing pressed (sole {sole - sp.Data.SurfaceHeight(centre.x, centre.z):+0.00;-0.00} m under the surface)";
        }

        // the boot drags between steps: a shallow trace from the last print to this one (ColdMannequin.DragTrace)
        void Trace(SnowPrints sp, Walker w, Vector3 centre, float halfWidth)
        {
            var d = centre - lastPrint; d.y = 0f; float dist = d.magnitude;
            bool join = hasLast && dist > 0.1f && dist < 1.4f; lastPrint = centre; hasLast = true; if (!join) return;
            var dir = d / dist; int n = Mathf.CeilToInt(dist / 0.15f); float half = dist / n * 0.5f + 0.02f;
            for (int k = 0; k < n; k++)
            {
                var m = centre - d + d * ((k + 0.5f) / n);
                float top = sp.UntouchedTop(m.x, m.z), loose = Mathf.Max(0f, top - w.SupportHeight(m.x, m.z)), depth = Mathf.Min(traceMaxM, loose * traceDepthShare);
                if (depth > 0.005f && sp.PressBox(m, dir, half, halfWidth, top - depth) > 0) TracePresses++;
            }
        }
    }
}
