using UnityEngine;

namespace GrandEngine
{
    // Drives one relic arm modelled in Blender (straight 4, vertical bores). No armature: it moves plain
    // transforms found by name, as in "reports/Relic engine - rigging guide.md":
    //   Crank (pivot on its axis), Pin_1..4 (children of the crank), Piston_1..4 (pivot on the wrist pin),
    //   Rod_1..4 (pivot on the big end), Flame_1..4 (empty at the stack lip, fire mesh as its child).
    // Everything is measured from the pose the model was exported in, so no axis conventions are assumed:
    // the crank axis is the line through Pin_1 and Pin_4 (they point the same way on a straight 4).
    public class RelicRig : MonoBehaviour
    {
        public float Rev;              // 0..1; taken from the engine when UseEngine and an engine exists
        public bool UseEngine = true;
        public int Tier;               // fire tier 0..4 (bigger, bluer flames)
        public float IdleDegPerSec = 100f, TopDegPerSec = 1000f;
        public float Angle { get; private set; }

        // A 4-stroke fires each cylinder every second turn; straight-4 order 1-3-4-2.
        static readonly float[] FirePhase = { 0f, 540f, 180f, 360f };

        Transform crank;
        readonly Transform[] pins = new Transform[4], pistons = new Transform[4], rods = new Transform[4], flames = new Transform[4];
        readonly Vector3[] foot = new Vector3[4], bore = new Vector3[4], rodRestDir = new Vector3[4], flameRest = new Vector3[4];
        readonly Quaternion[] rodRest = new Quaternion[4];
        readonly float[] len = new float[4], pulse = new float[4];
        readonly Material[] flameMats = new Material[4];
        Quaternion crankRest;
        Vector3 axis;
        bool ready;

        public bool Init()
        {
            if (ready) return true;
            crank = Find("Crank");
            if (crank == null) { Debug.LogWarning("RelicRig: no Crank under " + name); return false; }
            for (int i = 0; i < 4; i++)
            {
                string n = (i + 1).ToString();
                pins[i] = Find("Pin_" + n); pistons[i] = Find("Piston_" + n); rods[i] = Find("Rod_" + n); flames[i] = Find("Flame_" + n);
                if (pins[i] == null || pistons[i] == null) { Debug.LogWarning("RelicRig: missing Pin_/Piston_" + n); return false; }
            }
            crankRest = crank.rotation;
            axis = (pins[3].position - pins[0].position).normalized;
            Vector3 c0 = crank.position;
            for (int i = 0; i < 4; i++)
            {
                Vector3 wp = pistons[i].position, pin = pins[i].position;
                foot[i] = c0 + axis * Vector3.Dot(wp - c0, axis);
                bore[i] = (wp - foot[i]).normalized;
                len[i] = Vector3.Distance(wp, pin);
                if (rods[i] != null) { rodRestDir[i] = (wp - pin).normalized; rodRest[i] = rods[i].rotation; }
                if (flames[i] != null)
                {
                    flameRest[i] = flames[i].localScale;
                    var r = flames[i].GetComponentInChildren<Renderer>();
                    if (r != null) { flameMats[i] = Prim.Emissive(new Color(1f, 0.5f, 0.15f)); r.sharedMaterial = flameMats[i]; }
                }
            }
            // Placeholder steel until the real 128 px textures go in; flames get their own glow above.
            var steel = Prim.Mat(new Color(0.42f, 0.43f, 0.47f), 0.35f, 0.6f);
            foreach (var r in GetComponentsInChildren<Renderer>())
                if (!r.name.StartsWith("FlameMesh")) r.sharedMaterial = steel;
            ready = true;
            Step(0f);
            return true;
        }

        public Transform Part(string n) => Find(n);
        // Turns the crank on by a set angle (used to start the four arms out of step).
        public void Phase(float deg) { if (!Init()) return; Angle += deg; Step(0f); }
        public bool Turning = true;   // false: the crank winds down and stops (engine not running)
        public bool Running = true;   // with the engine: true = follow the needle (Rev); false = follow the carried heat H (heat carry-over)
        public float H;
        float speed;

        Transform Find(string n)
        {
            foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == n) return t;
            return null;
        }

        void LateUpdate() // after EngineCore's Update, so the pistons use this frame's needle (piston fix A)
        {
            if (UseEngine && EngineCore.I != null) { Rev = EngineCore.I.Rev; Tier = EngineCore.I.FireTier; Running = EngineCore.I.Running; H = EngineCore.I.H; Turning = Running || H > 0f; }
            Step(Time.deltaTime);
        }

        public void Step(float dt)
        {
            if (!Init()) return;
            float before = Angle;
            float want;
            if (UseEngine)
            {
                // Piston fix A (director 2026-12-03): even with the needle (piston_*_tps, like the Mechanic Lab), following it at
                // piston_follow both ways; stopping still winds down slowly.
                // Heat carry-over step 1: after the ship they follow the heat H (FCamCut.HeatSpin) down to a stop at cold.
                if (Turning && Running) { want = FCamCut.NeedleSpin(Rev) * Mathf.Rad2Deg; speed = Mathf.Lerp(speed, want, FCamCut.Follow(dt)); }
                else if (Turning) { want = FCamCut.HeatSpin(H) * Mathf.Rad2Deg; speed = Mathf.Lerp(speed, want, FCamCut.HeatFollow(dt)); }
                else { want = 0f; speed = Mathf.MoveTowards(speed, 0f, 150f * dt); }
            }
            else speed = want = Turning ? Mathf.Lerp(IdleDegPerSec, TopDegPerSec, Rev * Rev) : 0f; // the preview follows the key directly
            Angle += speed * dt;
            crank.rotation = Quaternion.AngleAxis(Angle, axis) * crankRest;
            for (int i = 0; i < 4; i++)
            {
                Vector3 pin = pins[i].position, p = pin - foot[i];
                float along = Vector3.Dot(p, bore[i]);
                float off = (p - bore[i] * along).magnitude;
                Vector3 wp = foot[i] + bore[i] * (along + Mathf.Sqrt(Mathf.Max(0f, len[i] * len[i] - off * off)));
                pistons[i].position = wp;
                if (rods[i] != null)
                {
                    rods[i].position = pin;
                    rods[i].rotation = Quaternion.FromToRotation(rodRestDir[i], (wp - pin).normalized) * rodRest[i];
                }
                if (flames[i] == null) continue;
                // Fire when this cylinder's firing point passes during the step.
                if (speed > 1f && Mathf.Floor((Angle - FirePhase[i]) / 720f) > Mathf.Floor((before - FirePhase[i]) / 720f)) pulse[i] = 1f;
                pulse[i] = Mathf.Max(0f, pulse[i] - dt * 5f);
                float size = pulse[i] * (0.35f + 0.65f * Rev) * (1f + 0.25f * Tier);
                flames[i].localScale = flameRest[i] * Mathf.Max(0.001f, size);
                if (flameMats[i] != null)
                {
                    var hot = Color.Lerp(new Color(1f, 0.45f, 0.1f), new Color(0.45f, 0.7f, 1f), Tier / 4f);
                    flameMats[i].SetColor("_EmissionColor", hot * (1.5f + 4f * pulse[i]));
                }
            }
        }
    }
}
