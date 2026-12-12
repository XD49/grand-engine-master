using GE.Survival.Anim;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // COLD-1 (director 12-13): the grey mannequin (body A, Humanoid, ANIM-1's clips and feet) is the player's body in Survival_Cold1.
    // The mover decides, the body follows (AnimRig as a guest: the scene's own mover, keys and snow). HandAim turns the head, then
    // holds the flashlight in the right hand along the crosshair's aim; past ~70 deg standing still the body turns in place
    // (eased). The flashlight (LookTest, Ctrl+J) shines from the hand (LookTest.HandLamp).
    public sealed class ColdMannequin : MonoBehaviour
    {
        [SerializeField] AnimSettings anim;
        public void EditorSet(AnimSettings s) { anim = s; }
        [Tooltip("The body by its name in AnimSettings' list")] public string body = "A";
        [Tooltip("Off: the capsule as before")] public bool On = true;
        public HandAim.HandAimSettings aim = new HandAim.HandAimSettings();
        public AnimRig Rig { get; private set; }
        public HandAim Hand { get; private set; }
        OneRig one;

        void Start()
        {
            one = FindAnyObjectByType<OneRig>();
            if (!On || !anim || !one) { if (On) Debug.LogWarning("ColdMannequin: anim settings or OneRig missing"); return; }
            Rig = gameObject.AddComponent<AnimRig>(); Rig.Guest = true; Rig.GuestBody = body; Rig.EditorSet(anim, one.Valley);
            LookTest.HandLamp = () => Hand && Hand.HasLamp && LookTest.I && LookTest.I.Flashlight ? Hand.Lamp : (Pose?)null;
        }
        void OnDestroy() { LookTest.HandLamp = null; }

        void Update()
        {
            if (!Rig || !Rig.Body) return;
            if (!Hand || Hand.gameObject != Rig.Body.gameObject) { Hand = Rig.Body.gameObject.AddComponent<HandAim>(); Hand.Settings = aim; }
            var v = one.Valley; var cam = v.Camera ? v.Camera.Cam : null; if (!cam) return;
            var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Hand.Aim = FakeBounce.Hit(ray.origin, ray.direction, 60f, out var hit) && Vector3.Distance(ray.origin, hit) > 1.5f ? hit : ray.origin + ray.direction * 30f; Hand.HasAim = true;
            // the body's turn, standing still only (walking, the mover faces the way it goes)
            var pl = v.Player; if (pl && pl.Speed < 0.3f && Mathf.Abs(Hand.TurnRate) > 0.01f) pl.transform.rotation = Quaternion.AngleAxis(Hand.TurnRate * Time.deltaTime, Vector3.up) * pl.transform.rotation;
        }
    }
}
