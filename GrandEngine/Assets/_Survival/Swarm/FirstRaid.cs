using GE.Survival.Loop.GunPlay;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.Swarm
{
    // FIRST-RAID-1 (director 12-20, via the Lead): prove one fun first, the rifle against the first raid.
    // In Survival_SiegePlay only, on by default: the rifle in the hands, generous ammo, an easier raid
    // (body health 20 = two rifle shots, 40 alive at most, one breaker arriving late, a 120 s thaw, 12 hunt / 3 bite tickets).
    // The switch on the Alt+T panel ("first raid") puts the scene's full setup back as it was; nothing is deleted.
    // Every number stays on the Alt+T sliders: these are only start values (balance is the director's).
    public sealed class FirstRaid : MonoBehaviour
    {
        public const string SceneName = "Survival_SiegePlay";
        public static FirstRaid I { get; private set; }
        public static bool InScene => I != null;
        public bool On { get; private set; }

        [Tooltip("The first raid's start values")]
        public float hp = 20f, thawS = 120f, breakerFrom = 0.75f; public int maxAlive = 40, breakersMax = 1, huntTickets = 12, biteTickets = 3, rifleSpare = 12;

        // the full setup, read from the scene before the first raid touches it
        bool saved; float hp0, thaw0, brFrom0; int alive0, br0, hunt0, bite0, spareMax0;
        LoopGun gun; bool gunDone;

        // TWO-PLAYS (12-23): Play starts without a domain reload: a static lives into the next Play.
        // The first raid's own switches in LoopGun too (its other statics are the gun's owner's)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { I = null; LoopGun.RifleOnly = false; LoopGun.HeavyShot = true; LoopGun.GateHold = false; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { SceneManager.sceneLoaded -= Loaded; SceneManager.sceneLoaded += Loaded; Loaded(SceneManager.GetActiveScene(), LoadSceneMode.Single); }
        static void Loaded(Scene s, LoadSceneMode m)
        {
            if (s.name != SceneName || I != null) return;
            var go = new GameObject("first raid (FIRST-RAID-1)"); SceneManager.MoveGameObjectToScene(go, s); go.AddComponent<FirstRaid>();
        }
        void Awake() { I = this; On = true; }
        void OnDestroy() { if (I == this) I = null; }

        void Update()
        {
            var rig = SwarmRig.I; if (!rig || SwarmSleeper.All.Count == 0) return;
            var life = rig.GetComponent<SwarmLife>(); if (!life) return;
            if (!saved)
            {
                saved = true; var S = SwarmSleeper.All[0].settings;
                hp0 = rig.settings.hp; thaw0 = S.thawS; brFrom0 = S.breakerFrom; alive0 = S.maxAlive; br0 = S.breakersMax; hunt0 = life.settings.huntTickets; bite0 = life.settings.biteTickets;
                if (On) Apply(true);
            }
            if (!gun) gun = FindAnyObjectByType<LoopGun>();
            if (gun && gun.Ready && !gunDone) { gunDone = true; spareMax0 = gun.rifleSpareMax; if (On) Arm(true); }
        }

        public void Set(bool on)
        {
            if (on == On) return; On = on;
            if (saved) Apply(on); if (gunDone) Arm(on);
            Debug.Log($"FIRST-RAID {(on ? "on" : "off: the full setup")}");
        }

        void Apply(bool on)
        {
            var rig = SwarmRig.I; var life = rig ? rig.GetComponent<SwarmLife>() : null; if (!rig || !life) return;
            rig.settings.hp = on ? hp : hp0; life.settings.huntTickets = on ? huntTickets : hunt0; life.settings.biteTickets = on ? biteTickets : bite0;
            foreach (var s in SwarmSleeper.All)
            {
                var S = s.settings; S.thawS = on ? thawS : thaw0; S.maxAlive = on ? maxAlive : alive0; S.breakersMax = on ? breakersMax : br0; S.breakerFrom = on ? breakerFrom : brFrom0;
            }
        }

        // the rifle in the hands, generous spare magazines (the other frames and the mods panel are kept off by LoopGun.RifleOnly)
        void Arm(bool on)
        {
            if (!gun) return;
            LoopGun.RifleOnly = on;
            gun.rifleSpareMax = on ? Mathf.Max(spareMax0, rifleSpare) : spareMax0;
            if (on) { gun.SetFrame(GunFrame.Rifle, true); gun.TopUpRifle(rifleSpare); }
        }
    }
}
