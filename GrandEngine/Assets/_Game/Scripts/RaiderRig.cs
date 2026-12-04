using UnityEngine;

namespace GrandEngine
{
    // Office brief 12 item 4 (option a): Art's stage-0 Siphon and Glowplug rigs on the raider views. View-only: the Gleaner's
    // collider, sim, speed, timings and spawns are untouched (world rules 1, 2, 4). The code shapes stay as they are with their
    // renderers off; the model goes under the Gleaner's body (so the body's lunge, squash and leap arc still move it).
    // One bone per part, one Legacy take per clip: Run (walk, speed from the ground speed, frozen when standing), Attack (the
    // Siphon's wind-up / the Glowplug's tell + pounce), Hit (a flinch), Death (on a corpse that outlives the Gleaner).
    // Knob fight_raider_rigs 0 = the code shapes. The Knocker is not touched (it has its own model).
    public class RaiderRig : MonoBehaviour
    {
        Animation anim; string pre; Transform model;
        string state = ""; float busyT; Vector3 lastP;
        public Transform Tip { get; private set; }   // the Glowplug's lance tip (the tell glow)
        static GameObject siphonSrc, glowSrc; static bool tried;

        static GameObject Src(bool hunter)
        {
            if (!tried) { tried = true; siphonSrc = Resources.Load<GameObject>("Creatures/PH_Siphon_s0_v02"); glowSrc = Resources.Load<GameObject>("Creatures/PH_Glowplug_s0_v02"); }
            return hunter ? glowSrc : siphonSrc;
        }

        // Called from Gleaner.Make before the tank and the sack are added (they stay code shapes and visible).
        public static RaiderRig Attach(GameObject go, Transform body, bool hunter, Material lantern)
        {
            if (Knobs.Get("fight_raider_rigs", 1f) < 1f) return null;
            var src = Src(hunter); if (!src) return null;
            foreach (var r in body.GetComponentsInChildren<Renderer>(true)) r.enabled = false; // the code shapes
            var m = Instantiate(src, body, false); m.name = "Rig";
            m.transform.localPosition = Vector3.zero;
            m.transform.localRotation = src.transform.localRotation; m.transform.localScale = src.transform.localScale; // the FBX root's axis turn
            foreach (var c in m.GetComponentsInChildren<Collider>(true)) Destroy(c);
            var rig = go.AddComponent<RaiderRig>();
            rig.model = m.transform; rig.pre = hunter ? "Glowplug_" : "Siphon_"; rig.lastP = go.transform.position;
            foreach (var t in m.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "Sack_Mesh") t.gameObject.SetActive(false);              // the code sack shows the load
                if (t.name == "Lantern_Mesh" && lantern) t.GetComponent<Renderer>().sharedMaterial = lantern;
                if (t.name == "Tip_Mesh") rig.Tip = t;
            }
            rig.anim = m.GetComponent<Animation>();
            if (rig.anim)
            {
                foreach (AnimationState s in rig.anim)
                {
                    s.wrapMode = s.name.EndsWith("Run") ? WrapMode.Loop : s.name.EndsWith("Death") ? WrapMode.ClampForever : WrapMode.Once;
                    if (s.name.EndsWith("Hit")) s.layer = 1; // the flinch plays over the run
                    if (s.name.EndsWith(rig.pre + "Run")) rig.runN = s.name; else if (s.name.EndsWith(rig.pre + "Attack")) rig.atkN = s.name;
                    else if (s.name.EndsWith(rig.pre + "Hit")) rig.hitN = s.name; else if (s.name.EndsWith(rig.pre + "Death")) rig.deathN = s.name;
                }
                rig.Play("Run", 0f);
            }
            return rig;
        }

        string runN, atkN, hitN, deathN; // the take names, found once (an Animation enumerator allocates)
        string Clip(string c) => c == "Run" ? runN : c == "Attack" ? atkN : c == "Hit" ? hitN : c == "Death" ? deathN : null;

        void Play(string c, float speed, bool restart = false)
        {
            var n = Clip(c); if (n == null) return;
            anim[n].speed = speed;
            if (restart) anim[n].time = 0f;
            if (c == "Hit") anim.Play(n, PlayMode.StopSameLayer); else anim.CrossFade(n, 0.1f);
            if (c != "Hit") state = c;
        }

        // The Siphon's wind-up / bite, the Glowplug's tell (tellS = how long until the clip's tell frame should land).
        public void Attack(float tellS, float tellClipS)
        {
            var n = Clip("Attack"); if (n == null) return;
            float sp = tellS > 0.01f ? Mathf.Clamp(tellClipS / tellS, 0.3f, 3f) : 1f;
            Play("Attack", sp, true); busyT = anim[n].length / sp;
        }

        public void Hit() { if (state != "Attack") Play("Hit", 1f, true); }

        // The Gleaner is going: the model stays on the ground for the death clip, then goes.
        public void Corpse()
        {
            if (!model || !anim) return;
            var n = Clip("Death"); if (n == null) return;
            // the takes key the FBX root too (at 0, turned 270 on X): a holder where the body was keeps the corpse in place
            var body = model.parent;
            var holder = new GameObject("RaiderCorpse").transform;
            holder.SetPositionAndRotation(body.position, body.rotation);
            model.SetParent(holder, false);
            Destroy(holder.gameObject, anim[n].length + Knobs.Get("fight_raider_corpse_s", 0.8f));
            foreach (var r in model.GetComponentsInChildren<Renderer>()) r.enabled = true;
            anim[n].speed = 1f; anim.Play(n, PlayMode.StopAll);
            model = null;
        }

        void LateUpdate()
        {
            if (!anim || !model) return;
            float dt = Time.deltaTime; if (dt <= 0f) return;
            var d = transform.position - lastP; d.y = 0f; float v = d.magnitude / dt; lastP = transform.position;
            if (busyT > 0f) { busyT -= dt; return; }
            // run: feet keep up with the ground (the takes are in place); standing freezes the run pose
            float clipMs = Knobs.Get(pre == "Glowplug_" ? "fight_glowplug_run_clip_ms" : "fight_siphon_run_clip_ms", pre == "Glowplug_" ? 6f : 4f);
            float sp = v > 0.3f ? Mathf.Clamp(v / clipMs, 0.4f, 3f) : 0f;
            if (runN == null) return;
            if (state != "Run") Play("Run", sp); else anim[runN].speed = sp;
        }
    }
}
