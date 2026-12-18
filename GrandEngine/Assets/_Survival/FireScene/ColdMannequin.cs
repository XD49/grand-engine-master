using GE.Survival.Anim;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // COLD-1 (director 12-13): the grey mannequin (body A, Humanoid, ANIM-1's clips and feet) is the player's body in Survival_Cold1.
    // The mover decides, the body follows (AnimRig as a guest: the scene's own mover, keys and snow). HandAim turns the head, then
    // holds the flashlight in the right hand along the crosshair's aim; past ~70 deg standing still the body turns in place
    // (eased). The flashlight (LookTest, J) shines from the hand (LookTest.HandLamp).
    public sealed class ColdMannequin : MonoBehaviour
    {
        [SerializeField] AnimSettings anim;
        public void EditorSet(AnimSettings s) { anim = s; }
        [Tooltip("The body by its name in AnimSettings' list; empty = AnimSettings.defaultBody. F7 cycles the bodies in Play")] public string body = "";
        [Tooltip("Off: the capsule as before")] public bool On = true;
        public HandAim.HandAimSettings aim = new HandAim.HandAimSettings();
        public AnimRig Rig { get; private set; }
        public HandAim Hand { get; private set; }
        [System.NonSerialized] public Vector3? AimOverride; // probes: aim here instead of the crosshair
        [Header("HARD-1 C10 (director 12-13): the track is made by the feet, not a body-wide trench")]
        [Tooltip("Each landing foot presses its own print into the mover's fine snow layer (the scene turns it on: Night1)")] [System.NonSerialized] public bool FootPrints;
        [Tooltip("The print reaches behind the ankle (heel) / past the ball (toes), share of ankle-to-ball; its half width, share")] public float heelShare = 0.45f, tipShare = 0.55f, widthShare = 0.42f;
        [Tooltip("Running: the print this much longer (the foot skids in)")] public float runLonger = 1.3f;
        [Tooltip("NIGHT1-FIX-2 (5): a shallow drag trace joins each print to the one before, so a walk reads as a track")] public bool dragTrace = true;
        [Tooltip("The trace sinks this share of the loose snow's depth (deeper snow, deeper trace), capped at traceMaxM, m")] public float traceDepthShare = 0.2f, traceMaxM = 0.1f;
        [Tooltip("The trace's half width, share of ankle-to-ball")] public float traceWidthShare = 0.3f;
        public int TracePresses { get; private set; }
        Vector3 lastPrint; bool hasLastPrint;
        public int Prints { get; private set; }
        public readonly System.Collections.Generic.List<Vector3> PrintAt = new System.Collections.Generic.List<Vector3>();
        [Tooltip("HARD-1: a foot print's wall, m (the sole's rim; the body trench's is wider)")] public float rimM = 0.08f;
        public int PlantCalls { get; private set; } public string LastWhy { get; private set; } = "-";
        System.Action<Vector3, Vector3> printPress;
        OneRig one;

        void Start()
        {
            one = FindAnyObjectByType<OneRig>();
            if (!On || !anim || !one) { if (On) Debug.LogWarning("ColdMannequin: anim settings or OneRig missing"); return; }
            Rig = gameObject.AddComponent<AnimRig>(); Rig.Guest = true; Rig.GuestBody = body; if (one.FixedValley) Rig.EditorSet(anim, one.FixedValley); else Rig.SetGuestHost(anim, one.Valley); // LOOP-A: the river land too
            if (!GetComponent<ColdBodyFrost>()) gameObject.AddComponent<ColdBodyFrost>(); // COLD-1 (5): body frost, the pack tube, the edge figure
            LookTest.HandLamp = () => Hand && Hand.HasLamp && LookTest.I && LookTest.I.Flashlight ? Hand.Lamp : (Pose?)null;
        }
        void OnDestroy() { LookTest.HandLamp = null; }
        // a foot lands (BodyRig.OnPlant, only in snow deeper than 2 cm): its print, down to where the sole stands
        void PressFoot(Vector3 ankle, Vector3 toe)
        {
            PlantCalls++; var mv = one ? one.Move : null; var sp = mv ? mv.Prints : null; if (!sp || sp.Data == null || !Rig.Body) { LastWhy = "no fine layer"; return; }
            var along = toe - ankle; along.y = 0f; float len = along.magnitude;
            if (len < 0.03f) { along = one.Valley.Player.transform.forward; along.y = 0f; along.Normalize(); len = 0.12f; } else along /= len;
            bool run = mv.PlayerBody && mv.PlayerBody.Sprinting;
            var heel = ankle - along * len * heelShare; var tip = toe + along * len * tipShare * (run ? runLonger : 1f);
            var centre = (heel + tip) * 0.5f; var h = tip - heel; h.y = 0f;
            float sole = Rig.Body.SoleY(centre.x, centre.z);
            if (dragTrace) DragTrace(sp, centre, len * traceWidthShare);
            if (sp.PressSole(centre, along, h.magnitude * 0.5f, len * widthShare, sole, rimM) > 0) { Prints++; if (PrintAt.Count < 400) PrintAt.Add(centre); } else LastWhy = $"nothing pressed (sole {sole - sp.Data.SurfaceHeight(centre.x, centre.z):+0.00;-0.00} m under the surface)";
        }
        // NIGHT1-FIX-2 (5): the boot drags between steps: a shallow trace from the last print to this one, in short pieces so each
        // follows its own snow top on a slope; its depth a share of the loose snow there (deeper snow, deeper trace)
        void DragTrace(GE.Survival.Core.SnowPrints sp, Vector3 centre, float halfWidth)
        {
            var d = centre - lastPrint; d.y = 0f; float dist = d.magnitude;
            bool join = hasLastPrint && dist > 0.1f && dist < 1.4f; lastPrint = centre; hasLastPrint = true; if (!join) return;
            var dir = d / dist; int n = Mathf.CeilToInt(dist / 0.15f); float half = dist / n * 0.5f + 0.02f;
            for (int k = 0; k < n; k++)
            {
                var m = centre - d + d * ((k + 0.5f) / n);
                float top = sp.UntouchedTop(m.x, m.z), loose = Mathf.Max(0f, top - Rig.Body.SoleY(m.x, m.z)), depth = Mathf.Min(traceMaxM, loose * traceDepthShare);
                if (depth > 0.005f && sp.PressBox(m, dir, half, halfWidth, top - depth) > 0) TracePresses++;
            }
        }
        bool toolsHidden; Renderer[] toolBits; float toolsNextLook;
        static Renderer[] FindTools()
        {
            var l = new System.Collections.Generic.List<Renderer>();
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (t.name == "Pick" || t.name == "Shovel") l.AddRange(t.GetComponentsInChildren<Renderer>(true));
            return l.ToArray();
        }

        void Update()
        {
            if (!Rig || !Rig.Body) return;
            // NIGHT1-TOUCH (Lead 12-14): F7 puts the next body of AnimSettings' list on (the same mover, clips and feet)
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (GE.Survival.Core.ViewOptions.DebugOk(kb) && kb.f7Key.wasPressedThisFrame) { Rig.SetBody((Rig.BodyIndex + 1) % Rig.BodyCount); if (!Rig.Body) return; }
            if (!Hand || Hand.gameObject != Rig.Body.gameObject) { Hand = Rig.Body.gameObject.AddComponent<HandAim>(); Hand.Settings = aim; }
            if (FootPrints) { if (printPress == null) printPress = PressFoot; if (Rig.Body.Press != printPress) Rig.Body.Press = printPress; }
            var v = one.Valley; var cam = v.Camera ? v.Camera.Cam : null; if (!cam) return;
            var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            // COLD-1 torch fix: the dig rig's grey-box pick and shovel hang at the old body's right hand, where the lamp now is; lit
            // point-blank they drew a white bar at the hand. Hidden while the lamp is on (renderers only: the dig rig still owns their state)
            bool lampOn = LookTest.I && LookTest.I.Flashlight;
            bool look4 = (toolBits == null || toolBits.Length == 0) && Time.unscaledTime >= toolsNextLook;
            if (look4) { toolBits = FindTools(); toolsNextLook = Time.unscaledTime + 1f; }
            if (toolBits != null && (lampOn != toolsHidden || look4)) { toolsHidden = lampOn; foreach (var r in toolBits) if (r) r.enabled = !lampOn; }
            if (AimOverride is Vector3 ao) { Hand.Aim = ao; Hand.HasAim = true; } else
            Hand.Aim = FakeBounce.Hit(ray.origin, ray.direction, 60f, out var hit) && Vector3.Distance(ray.origin, hit) > 1.5f ? hit : ray.origin + ray.direction * 30f; Hand.HasAim = true;
            // the body's turn, standing still only (walking, the mover faces the way it goes)
            var pl = v.Player; if (pl && pl.Speed < 0.3f && Mathf.Abs(Hand.TurnRate) > 0.01f) pl.transform.rotation = Quaternion.AngleAxis(Hand.TurnRate * Time.deltaTime, Vector3.up) * pl.transform.rotation;
        }
    }
}
