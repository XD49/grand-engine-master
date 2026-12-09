using System;
using UnityEngine;

namespace GrandEngine.Raider4Bench
{
    // RAID-2: the one component a real enemy holds to wear the four-legged raider. The HOST owns the position: each frame it calls
    // SetMove(where it is, its heading, its speed, its turn rate, what it looks at); the rig follows (it never moves on its own).
    // Stab() starts the leg stab; OnStabHit fires when the tip lands (deal the damage there); Die() breaks it into loose pieces.
    public class Raider4Body : MonoBehaviour
    {
        public const string ModelRes = "Raider4/Raider4_s0_v04_spike"; // Resources/Raider4/Raider4_s0_v04_spike.fbx
        public const string ModelRes5 = "Raider5/Raider5_model_v01"; // RAID-5b: Art's Raider5 model, behind ring1_raider5 (ships 0)
        public static bool R5On => Knobs.GetI("ring1_raider5", 0) == 1;
        static GameObject model, model5;
        public Raider4Rig Rig { get; private set; }
        public event Action<Vector3> OnStabHit;
        public bool Dead => Rig == null || Rig.Dead;

        public static Raider4Body Attach(GameObject host)
        {
            if (R5On && !model5) { model5 = Resources.Load<GameObject>(ModelRes5); if (!model5) Debug.LogWarning("Raider4Body: no model at Resources/" + ModelRes5 + "; Raider4 instead"); }
            if (!model) model = Resources.Load<GameObject>(ModelRes);
            var use = R5On && model5 ? model5 : model;
            if (!use) { Debug.LogError("Raider4Body: no model at Resources/" + ModelRes); return null; }
            var b = host.AddComponent<Raider4Body>();
            var t = host.transform;
            b.Rig = Raider4Rig.Make(use, t.position, t.eulerAngles.y);
            b.Rig.transform.SetParent(t, true);
            b.Rig.Follow(t.position, t.eulerAngles.y);
            b.Rig.OnStabHit += p => b.OnStabHit?.Invoke(p);
            Raider4PiecesRunner.Ensure();
            return b;
        }

        public void SetMove(Vector3 worldPos, float yawDeg, float speed, float turnDps, Transform target)
        {
            if (Dead) return;
            Rig.Follow(worldPos, yawDeg); Rig.Speed = Mathf.Max(0f, speed); Rig.Turn = turnDps; Rig.Target = target;
        }

        public bool Stab() => !Dead && Rig.Stab();
        public Vector3 StabTip => Rig ? Rig.StabTip : transform.position;
        public int Die() => Dead ? 0 : Rig.Die();
        public int Shed(float keepShare) => Dead ? 0 : Rig.Shed(keepShare); // RAID-4: armour parts fall off until this share is left

        public void Tick(float dt) { if (!Dead) Rig.Step(dt); } // tests; in play LateUpdate does it
        void LateUpdate() => Tick(Time.deltaTime);
    }

    // the one place that ticks the loose pieces each frame, so they still expire after their host is gone
    public class Raider4PiecesRunner : MonoBehaviour
    {
        static Raider4PiecesRunner on;
        public static void Ensure()
        {
            if (on || !Application.isPlaying) return;
            var g = new GameObject("Raider4 pieces"); DontDestroyOnLoad(g); on = g.AddComponent<Raider4PiecesRunner>();
        }
        void Update() => Raider4Pieces.Tick(Time.deltaTime);
    }
}
