using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // One side of the relic: the director's south arm turned to face its side, with its lever box,
    // its named pipe mouths and the parts the x-ray cut slices open.
    // Everything under `holder` is in south coordinates (the arm as modelled, outer end at -Z); the holder turns it.
    public class RelicSide
    {
        public int side;                     // grid side: 0 N, 1 E, 2 S, 3 W
        public Transform holder;
        public RelicRig rig;
        public LeverBox lever;
        public readonly List<Transform> mouths = new List<Transform>();   // Mouth_S_1..20, west to east as seen from outside
        readonly List<Renderer> cut = new List<Renderer>();
        readonly List<Material> cutNormal = new List<Material>();
        Material section;
        public bool Xray { get; private set; }

        public void SetupCut(Shader sh, Color steel)
        {
            // The cut removes the half of the cylinder row that faces the director's camera (camera at south -X).
            var n = RelicBuild.Turn(side) * Vector3.left;
            var plane = new Vector4(n.x, n.y, n.z, 0f);
            if (sh == null) return;
            section = new Material(sh) { name = "RelicSection_" + RelicBuild.Names[side] };
            section.SetColor("_BaseColor", steel);
            section.SetVector("_Plane", plane);
            foreach (var r in rig.GetComponentsInChildren<Renderer>(true))
                if (r.name == "Block" || r.name == "StackBases" || r.name.StartsWith("Stack_")) { cut.Add(r); cutNormal.Add(r.sharedMaterial); }
            // Bore liners: dark half-pipes behind each piston, so the cut shows the pistons running in their cylinders.
            var liner = new Material(sh) { name = "RelicBore_" + RelicBuild.Names[side] };
            liner.SetColor("_BaseColor", new Color(0.16f, 0.16f, 0.18f));
            liner.SetColor("_CapColor", new Color(0.2f, 0.19f, 0.2f));
            liner.SetFloat("_Gloss", 0.6f);
            liner.SetVector("_Plane", plane);
            for (int i = 1; i <= 4; i++)
            {
                var p = rig.Part("Piston_" + i);
                if (p == null) continue;
                var at = holder.InverseTransformPoint(p.position);
                var b = Prim.Shape(PrimitiveType.Cylinder, "Bore_" + i, holder, new Vector3(1.7f, 1.95f, 1.7f), new Vector3(at.x, 6.45f, at.z), Color.black);
                b.GetComponent<Renderer>().sharedMaterial = liner;
            }
        }

        public void SetXray(bool on)
        {
            if (on == Xray || section == null) return;
            Xray = on;
            for (int i = 0; i < cut.Count; i++) cut[i].sharedMaterial = on ? section : cutNormal[i];
        }
    }

    public static class RelicBuild
    {
        public static readonly string[] Names = { "N", "E", "S", "W" };          // by grid side
        // The model is the south arm; side g is it turned this far about the centre (S 0, W 90, N 180, E 270).
        public static float YawOf(int side) => 90f * ((side + 2) % 4);
        public static Quaternion Turn(int side) => Quaternion.Euler(0f, YawOf(side), 0f);
        public static readonly Color Steel = new Color(0.42f, 0.43f, 0.47f);

        // Builds the four sides (or only the south one) under `parent`. Returns them indexed by grid side.
        public static RelicSide[] Make(Transform parent, bool useEngine, bool allSides = true)
        {
            var prefab = Resources.Load<GameObject>("Relic/RelicArm_S");
            if (prefab == null) { Debug.LogError("RelicBuild: Resources/Relic/RelicArm_S not found"); return null; }
            var sh = Resources.Load<Shader>("Relic/Section");
            if (sh == null || !sh.isSupported) { Debug.LogWarning("RelicBuild: section shader missing or unsupported, x-ray off"); sh = null; }
            var sides = new RelicSide[4];
            for (int i = 0; i < (allSides ? 4 : 1); i++)
            {
                int g = (2 + i) % 4;
                var h = new GameObject("RelicSide_" + Names[g]).transform;
                h.SetParent(parent, false);
                h.localRotation = Turn(g);
                // Blender FBX lands turned 180 deg about up; keep the root's own axis-conversion rotation and turn on top.
                var arm = Object.Instantiate(prefab, h);
                arm.name = "RelicArm_" + Names[g];
                arm.transform.localPosition = Vector3.up * (0.004f * i);       // keeps the overlapping deck corners from flickering
                arm.transform.localRotation = Quaternion.Euler(0f, 180f, 0f) * prefab.transform.rotation;
                var r = arm.AddComponent<RelicRig>();
                r.UseEngine = useEngine;
                r.Init();
                r.Phase(90f * i);                                              // a quarter turn apart so they don't fire in lockstep
                var s = new RelicSide { side = g, holder = h, rig = r };
                for (int m = 1; m <= 40; m++) { var t = r.Part("Mouth_S_" + m); if (t == null) break; s.mouths.Add(t); }
                if (useEngine) { FitToFootprint(arm.transform); HeatParts(r); }   // before SetupCut, which keeps these parts' materials for the x-ray swap                  // Playtest 1 item 8: the deck edge meets the grid edge
                s.lever = LeverBox.Make(h, g);
                s.SetupCut(sh, Steel);
                sides[g] = s;
            }
            return sides;
        }

        // The Blender arm's deck stops about 1 m short of the engine's 31 x 31 footprint (EngineCore.Half), so inserters on the
        // first buildable tile reached over nothing. Scale the arm (about the engine centre) until its outer edge is the grid edge.
        // The lever box is not part of the arm, so it stays where it was and now stands on the deck edge.
        // Playtest 1 item 12: the heat glow shows on the exhaust stacks, their bases and the pipe run (the old glowing core is hidden
        // in the beam pit). They share two emissive copies of their own materials, so one call sets the glow on all four sides.
        static Material heatSteel, heatPipe;
        static void HeatParts(RelicRig rig)
        {
            foreach (var r in rig.GetComponentsInChildren<Renderer>(true))
            {
                bool stack = r.name == "StackBases" || r.name.StartsWith("Stack_"), pipe = r.name == "Pipes";
                if (!stack && !pipe || r.sharedMaterial == null) continue;
                ref Material m = ref (stack ? ref heatSteel : ref heatPipe);
                if (m == null)
                {
                    m = new Material(r.sharedMaterial) { name = stack ? "RelicHeat_Steel" : "RelicHeat_Pipe" };
                    m.EnableKeyword("_EMISSION");
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                    m.SetColor("_EmissionColor", Color.black);
                }
                r.sharedMaterial = m;
            }
        }
        public static void SetHeat(Color stacks, Color pipes)
        {
            if (heatSteel) heatSteel.SetColor("_EmissionColor", stacks);
            if (heatPipe) heatPipe.SetColor("_EmissionColor", pipes);
        }

        static void FitToFootprint(Transform arm)
        {
            float ext = 0f;
            foreach (var r in arm.GetComponentsInChildren<Renderer>())
            {
                var b = r.bounds;
                ext = Mathf.Max(ext, Mathf.Abs(b.min.x), Mathf.Abs(b.max.x), Mathf.Abs(b.min.z), Mathf.Abs(b.max.z));
            }
            if (ext > 1f && Mathf.Abs(EngineCore.Half - ext) > 0.05f) { arm.localScale *= EngineCore.Half / ext; ArmScale = EngineCore.Half / ext; }
            else ArmScale = 1f;
        }
        // C3: how much FitToFootprint scaled the arms (about the engine centre); the director's camera scales with them
        public static float ArmScale = 1f;
    }

    // The control stand at the outer end of each arm, where the player stands to run that side.
    // Throttle follows the revs; the gear lever throws over on every shift; the lamp shows the side's state.
    public class LeverBox : MonoBehaviour
    {
        public int side;
        Transform gear, throttle;
        Material lamp;
        int lastPushes = -1;
        float gearAng, throttleAng;
        // South coordinates. C3: the R = 15 number (z -15) is gone: the LD's Lever_pivot on the trays module (the Pulpit) when it
        // is in, else the deck's outer edge at today's engine size (Half - 0.5), 1.5 m east of the centre line.
        public static Vector3 Spot
        {
            get
            {
                if (Layout.TraysOn) return Layout.LeverSouth; // P2: the lever spot knobs (or the LD's Lever_pivot with lever_spot_model 1)
                return new Vector3(1.5f, 0f, -(EngineCore.Half - 0.5f));
            }
        }

        public static LeverBox Make(Transform holder, int side)
        {
            var go = new GameObject("LeverBox");
            go.transform.SetParent(holder, false);
            go.transform.localPosition = Spot;
            var lb = go.AddComponent<LeverBox>();
            lb.side = side;
            var t = go.transform;
            var dark = new Color(0.3f, 0.31f, 0.34f);
            var steel = RelicBuild.Steel;
            Prim.Box("Plinth", t, new Vector3(1.5f, 0.12f, 0.9f), Vector3.zero, dark, false);
            Prim.Box("Body", t, new Vector3(1.3f, 0.86f, 0.7f), new Vector3(0, 0.12f, 0.05f), steel, false);
            var lid = Prim.Box("Lid", t, new Vector3(1.4f, 0.1f, 0.82f), new Vector3(0, 0.98f, 0.05f), dark, false);
            lid.transform.localRotation = Quaternion.Euler(-10f, 0f, 0f);    // tips toward the player
            Prim.Box("Gate", t, new Vector3(0.12f, 0.04f, 0.6f), new Vector3(0.3f, 1.06f, 0.05f), new Color(0.12f, 0.12f, 0.13f), false);
            Prim.Box("Rail", t, new Vector3(0.1f, 0.04f, 0.5f), new Vector3(-0.3f, 1.06f, 0.05f), new Color(0.12f, 0.12f, 0.13f), false);
            lb.gear = new GameObject("GearLever").transform;
            lb.gear.SetParent(t, false); lb.gear.localPosition = new Vector3(0.3f, 1.06f, 0.05f);
            Prim.Box("Stick", lb.gear, new Vector3(0.08f, 0.85f, 0.08f), Vector3.zero, steel, false);
            Prim.Shape(PrimitiveType.Sphere, "Knob", lb.gear, Vector3.one * 0.2f, new Vector3(0, 0.9f, 0), new Color(0.15f, 0.14f, 0.14f));
            lb.throttle = new GameObject("Throttle").transform;
            lb.throttle.SetParent(t, false); lb.throttle.localPosition = new Vector3(-0.3f, 1.06f, 0.05f);
            Prim.Box("Stick", lb.throttle, new Vector3(0.07f, 0.55f, 0.07f), Vector3.zero, steel, false);
            Prim.Box("Grip", lb.throttle, new Vector3(0.36f, 0.08f, 0.08f), new Vector3(0, 0.55f, 0), new Color(0.15f, 0.14f, 0.14f), false);
            var l = Prim.Shape(PrimitiveType.Sphere, "Lamp", t, Vector3.one * 0.2f, new Vector3(0f, 0.72f, -0.32f), Color.black);
            lb.lamp = Prim.Emissive(new Color(0.2f, 0.1f, 0.05f));
            l.GetComponent<Renderer>().sharedMaterial = lb.lamp;
            return lb;
        }

        void Update()
        {
            var e = EngineCore.I;
            bool open = e == null || EngineCore.SideOpen(side);
            bool mine = e != null && e.Running && RelicView.ActiveSide == side;
            float dt = Time.deltaTime;
            // throttle: back at rest, forward with the revs while this side is being driven
            float tWant = mine ? Mathf.Lerp(-20f, 38f, e.Rev) : -20f;
            throttleAng = Mathf.Lerp(throttleAng, tWant, 1f - Mathf.Exp(-14f * dt));
            throttle.localRotation = Quaternion.Euler(throttleAng, 0f, 0f);
            // gear lever: neutral when idle; each shift throws it to the other end of the gate
            if (e != null && e.Pushes != lastPushes) lastPushes = e.Pushes;
            float gWant = e != null && e.Running ? (lastPushes % 2 == 0 ? -22f : 22f) : 0f;
            gearAng = Mathf.Lerp(gearAng, gWant, 1f - Mathf.Exp(-22f * dt));
            gear.localRotation = Quaternion.Euler(gearAng, 0f, 0f);
            // lamp: dark = side closed, amber = open and ready, hot and pulsing = this side is running
            Color c = !open ? new Color(0.05f, 0.05f, 0.05f)
                    : mine ? Color.Lerp(new Color(1f, 0.45f, 0.1f), new Color(1f, 0.85f, 0.4f), e.Rev) * (2f + 3f * e.Rev)
                    : (e != null && e.Running ? new Color(1f, 0.5f, 0.15f) * 1.2f : new Color(1f, 0.6f, 0.2f) * (0.8f + 0.4f * Mathf.Sin(Time.time * 2f)));
            lamp.SetColor("_EmissionColor", c);
        }
    }

    // F camera at the relic (GM camera mockup v2, director-locked R1 v2): the REV view, square to the section cut, with the
    // Master at the right edge; on a completed lever pull it glides to B2 for the beam. South numbers in world metres
    // (1.5x engine units, NOT x ArmScale), turned to the active side with RelicBuild.Turn. IsoCamera runs the glides.
    public static class RelicView
    {
        public static readonly Vector3 RevPos = new Vector3(-9.5f, 5.0f, -13.8f);
        public static readonly Vector3 RevFwd = new Vector3(0.996f, 0.087f, 0f);     // along +a, pitch +5 deg
        public const float RevHFov = 112.6f;           // 12 mm on a 36 mm sensor, horizontal
        public const float RevShift = 0.08f;           // lens shift up, as a share of the frame WIDTH
        public static readonly Vector3 B2Pos = new Vector3(-8.5f, 8.2f, -25.0f);
        public static readonly Vector3 B2Aim = new Vector3(0f, 12f, -8f);            // tilted up so the beam root at the Core reads
        public const float B2HFov = 104.25f;           // 14 mm
        public static int ActiveSide = -1;

        public static RelicSide[] Sides => EngineCore.I != null ? EngineCore.I.Relic : null;
        public static bool Has => Sides != null;
        // The F camera runs on the relic and on the grey box (Layout.Outline, where the relic arm is not built).
        public static bool CamOn => EngineCore.I != null && (Has || Layout.Outline);

        public static int SideAt(Vector3 p) => Mathf.Abs(p.z) >= Mathf.Abs(p.x) ? (p.z > 0 ? 0 : 2) : (p.x > 0 ? 1 : 3);
        public static Vector3 Pos(int side) => RelicBuild.Turn(side) * RevPos;
        public static Quaternion Rot(int side) => Quaternion.LookRotation(RelicBuild.Turn(side) * Fwd, Vector3.up);
        // UI revving screen v01 (Locked ui-rev-screen-v04): the REV view pitched down about 8 deg more, so the engine clears the scope band
        static Vector3 Fwd
        {
            get
            {
                float d = Knobs.GetI("rev_screen", 1) != 0 ? Knobs.Get("rev_cam_pitch_down_deg", 8f) : 0f;
                return Quaternion.AngleAxis(d, Vector3.Cross(Vector3.up, RevFwd).normalized) * RevFwd;
            }
        }
        public static Vector3 ShipPos(int side) => RelicBuild.Turn(side) * B2Pos;
        public static Quaternion ShipRot(int side) => Quaternion.LookRotation(RelicBuild.Turn(side) * (B2Aim - B2Pos), Vector3.up);
        public static float VFov(float aspect) => Camera.HorizontalToVerticalFieldOfView(RevHFov, aspect);

        // A perspective camera with a vertical lens shift (share of the frame width) through Unity's Physical Camera.
        public static void Lens(Camera cam, float hfov, float shiftW)
        {
            cam.orthographic = false;
            cam.usePhysicalProperties = true;
            cam.gateFit = Camera.GateFitMode.Horizontal;
            cam.sensorSize = new Vector2(36f, 36f / cam.aspect);
            cam.focalLength = 18f / Mathf.Tan(hfov * 0.5f * Mathf.Deg2Rad);
            cam.lensShift = new Vector2(0f, shiftW * cam.aspect);
        }
        public static void NoLens(Camera cam) { if (cam.usePhysicalProperties) { cam.lensShift = Vector2.zero; cam.usePhysicalProperties = false; } }

        // -1 turns every cut off.
        public static void Xray(RelicSide[] sides, int side)
        {
            if (sides == null) { if (Layout.Outline && EngineCore.I != null) FCamCut.Set(side); return; }
            foreach (var s in sides) if (s != null) s.SetXray(s.side == side);
        }
    }
}
