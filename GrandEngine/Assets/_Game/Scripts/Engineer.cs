using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The small engineer. WASD to walk; hold E to do the nearest hand job:
    // pick up spilled ore > feed the engine > empty a drill > mine a deposit.
    public class Engineer : MonoBehaviour
    {
        public static Engineer I;
        public readonly List<OreType> carry = new List<OreType>();
        readonly List<GameObject> stack = new List<GameObject>();
        CharacterController cc;
        Transform body, backpack;
        float actT, mineProgress, vy;
        public string Hint { get; private set; } = "";
        public float MineProgress => mineProgress;
        public bool Full => carry.Count >= GameState.Carry;

        public static Engineer Make(Vector3 pos)
        {
            var root = new GameObject("Engineer");
            root.layer = Layers.Player;
            root.transform.position = pos;
            var e = root.AddComponent<Engineer>();
            I = e;
            e.cc = root.AddComponent<CharacterController>();
            e.cc.height = 1.8f;
            e.cc.radius = 0.35f;
            e.cc.center = new Vector3(0, 0.9f, 0);
            e.cc.stepOffset = 0.35f;
            e.body = new GameObject("Body").transform;
            e.body.SetParent(root.transform, false);
            Prim.Shape(PrimitiveType.Capsule, "Torso", e.body, new Vector3(0.7f, 0.8f, 0.7f), new Vector3(0, 0.8f, 0), new Color(0.95f, 0.7f, 0.15f));
            Prim.Shape(PrimitiveType.Sphere, "Helmet", e.body, Vector3.one * 0.5f, new Vector3(0, 1.62f, 0), new Color(0.92f, 0.92f, 0.9f));
            Prim.Shape(PrimitiveType.Cube, "Visor", e.body, new Vector3(0.36f, 0.14f, 0.12f), new Vector3(0, 1.62f, 0.22f), new Color(0.25f, 0.8f, 0.85f));
            e.backpack = Prim.Shape(PrimitiveType.Cube, "Pack", e.body, new Vector3(0.5f, 0.5f, 0.25f), new Vector3(0, 1.0f, -0.38f), new Color(0.3f, 0.32f, 0.35f)).transform;
            return e;
        }

        void Update()
        {
            Move();
            Act();
            if (In.Down(K.Build)) Build();
        }

        void Move()
        {
            var m = In.Move();
            float yaw = IsoCamera.I ? IsoCamera.I.Yaw : 45f;
            var fwd = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
            var right = Quaternion.Euler(0, yaw, 0) * Vector3.right;
            var dir = fwd * m.y + right * m.x;
            float slow = 1f - 0.03f * carry.Count; // a heavy stack slows you a little
            vy = cc.isGrounded ? -1f : vy - 20f * Time.deltaTime;
            cc.Move((dir * Tune.MoveSpeed * Mathf.Max(0.6f, slow) + Vector3.up * vy) * Time.deltaTime);
            if (dir.sqrMagnitude > 0.01f)
                body.rotation = Quaternion.Slerp(body.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-14f * Time.deltaTime));
            // bob while walking
            body.localPosition = new Vector3(0, dir.sqrMagnitude > 0.01f ? Mathf.Abs(Mathf.Sin(Time.time * 11f)) * 0.06f : 0, 0);
        }

        void Act()
        {
            var p = transform.position;
            var eng = EngineCore.I;
            var loose = Full ? null : OreItem.Nearest(p, 1.6f);
            bool atEngine = eng && eng.InReach(p);
            var dep = Deposit.Nearest(p, 2.2f);
            var drill = dep ? dep.drill : null;

            // Hint for the HUD
            if (loose) Hint = "Hold E: pick up spilled ore";
            else if (atEngine && carry.Count > 0) Hint = eng.Count >= GameState.Capacity ? "Engine is full" : "Hold E: feed the engine";
            else if (atEngine && eng.CanIgnite) Hint = "F: ignite the engine";
            else if (drill && drill.belt == null && drill.buffer.Count > 0 && !Full) Hint = $"Hold E: empty drill ({drill.buffer.Count})";
            else if (dep && drill == null && GameState.DrillKits > 0) Hint = "B: place drill" + (Full ? "" : "   Hold E: mine");
            else if (drill && drill.belt == null && GameState.BeltKits > 0) Hint = "B: lay belt to the engine";
            else if (dep && drill == null) Hint = Full ? "Stack full: carry it to the engine" : "Hold E: mine ore";
            else if (Full) Hint = "Stack full: carry it to the engine";
            else Hint = "";

            if (!In.Held(K.Interact)) { mineProgress = 0; actT = 0; return; }
            actT += Time.deltaTime;

            if (loose)
            {
                if (actT >= Tune.PickupInterval) { actT = 0; Add(loose.type); Destroy(loose.gameObject); }
                return;
            }
            if (atEngine && carry.Count > 0)
            {
                if (actT >= Tune.HandFeedInterval)
                {
                    actT = 0;
                    var t = carry[carry.Count - 1];
                    if (eng.Accept(t, p, fromBelt: false)) RemoveTop();
                }
                return;
            }
            if (drill && drill.belt == null && drill.buffer.Count > 0 && !Full)
            {
                if (actT >= Tune.PickupInterval) { actT = 0; Add(drill.buffer.Dequeue()); }
                return;
            }
            if (dep && drill == null && !Full)
            {
                mineProgress += Time.deltaTime / GameState.MineTime;
                body.localPosition = new Vector3(0, -Mathf.Abs(Mathf.Sin(Time.time * 14f)) * 0.12f, 0); // pick swing
                if (mineProgress >= 1f)
                {
                    mineProgress = 0;
                    Add(Ore.Roll(dep.richness));
                    IsoCamera.Kick(0.08f);
                }
            }
        }

        void Build()
        {
            var dep = Deposit.Nearest(transform.position, 2.2f);
            if (!dep) return;
            if (dep.drill == null && GameState.DrillKits > 0) { GameState.DrillKits--; Drill.Place(dep); return; }
            if (dep.drill != null && dep.drill.belt == null && GameState.BeltKits > 0) { GameState.BeltKits--; Belt.Lay(dep.drill, EngineCore.I); }
        }

        void Add(OreType t)
        {
            carry.Add(t);
            var c = Prim.Shape(PrimitiveType.Cube, "Carried", backpack, new Vector3(0.6f, 0.6f, 1.2f) * 0.9f, Vector3.zero, Ore.Color(t));
            int i = stack.Count;
            c.transform.localPosition = new Vector3((i % 2 == 0 ? -0.3f : 0.3f), 0.6f + 0.55f * (i / 2), 0f);
            stack.Add(c);
        }

        void RemoveTop()
        {
            carry.RemoveAt(carry.Count - 1);
            Destroy(stack[stack.Count - 1]);
            stack.RemoveAt(stack.Count - 1);
        }
    }
}
