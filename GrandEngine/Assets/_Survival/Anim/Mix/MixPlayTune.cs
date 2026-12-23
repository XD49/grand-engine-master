using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // ANIM-1 bench: the live slider panel (backquote; the cursor is free while it is open), as WALK-PLAY's. Sliders change Play
    // copies only. Save writes the preset json (read at the next Play); Reset puts the asset values back.
    public sealed class MixPlayTune : MonoBehaviour
    {
        public sealed class Slider { public string Group, Name, Fmt; public float Min, Max, Game; public System.Func<float> Get; public System.Action<float> Set; }
        public readonly List<Slider> All = new List<Slider>();
        public bool Open; public MixPlayHost Host; public string Said = "";
        public static string PresetPath => System.IO.Path.Combine(Application.dataPath, "_Survival/Anim/Mix/Settings/MixPlay_preset.json");
        Vector2 scroll; bool built;

        void Add(string g, string n, float min, float max, System.Func<float> get, System.Action<float> set, string fmt = "0.00")
            => All.Add(new Slider { Group = g, Name = n, Min = min, Max = max, Get = get, Set = set, Fmt = fmt, Game = get() });

        public void Build(MixSettings x, MoveSettings m, WalkerSettings w, CameraSettings c)
        {
            var sp = m.player; var cl = m.climb; var gs = m.ground;
            Add("stride", "slowest playback", 0.2f, 1f, () => x.minRate, v => x.minRate = v);
            Add("stride", "fastest playback", 1f, 2.2f, () => x.maxRate, v => x.maxRate = v);
            Add("stride", "walk clip kept up to playback", 1f, 1.6f, () => x.walkStretch, v => x.walkStretch = v);
            Add("stride", "direction follows in, s", 0.01f, 0.5f, () => x.dirSmoothS, v => x.dirSmoothS = v);
            Add("stride", "gait follows in, s", 0.01f, 0.6f, () => x.gaitSmoothS, v => x.gaitSmoothS = v);
            Add("stride", "cross-fade, s", 0.02f, 0.5f, () => x.fadeS, v => x.fadeS = v);
            Add("facing", "body turns to the aim, deg/s", 90f, 1080f, () => x.faceDegS, v => x.faceDegS = v, "0");
            Add("facing", "standing: turn step at, deg", 20f, 120f, () => x.turnAtDeg, v => x.turnAtDeg = v, "0");
            Add("facing", "standing twisted over, deg: square up", 5f, 60f, () => x.settleDeg, v => x.settleDeg = v, "0");
            Add("facing", "turn step: share of its clip", 0.2f, 1f, () => x.turnShare, v => x.turnShare = v);
            Add("facing", "standing twist into the spine, share", 0f, 1f, () => x.twistShare, v => x.twistShare = v);
            Add("aim", "pitch share: spine", 0f, 1f, () => x.pitchSpine, v => x.pitchSpine = v);
            Add("aim", "pitch share: chest", 0f, 1f, () => x.pitchChest, v => x.pitchChest = v);
            Add("aim", "pitch share: upper chest", 0f, 1f, () => x.pitchUpper, v => x.pitchUpper = v);
            Add("aim", "pitch followed when not aiming, share", 0f, 1f, () => x.pitchRelaxed, v => x.pitchRelaxed = v);
            Add("aim", "aiming pose on the upper body while moving", 0f, 1f, () => x.aimLayer, v => x.aimLayer = v);
            Add("aim", "not aiming: torso follows the camera, share", 0f, 1f, () => x.twistRelaxed, v => x.twistRelaxed = v);
            Add("facing", "spine twist limit against the hips, deg", 20f, 120f, () => x.twistMax, v => x.twistMax = v, "0");
            Add("left hand", "palm up under the handguard (0 old, 1 on)", 0f, 1f, () => x.leftSocket ? 1f : 0f, v => x.leftSocket = v > 0.5f, "0");
            Add("left hand", "socket along the rifle, m", 0.18f, 0.40f, () => x.leftAlong, v => x.leftAlong = v, "0.000");
            Add("left hand", "first knuckle past the middle, far side, m", -0.02f, 0.06f, () => x.leftAcross, v => x.leftAcross = v, "0.000");
            Add("left hand", "knuckle under the handguard, m", 0f, 0.04f, () => x.leftGap, v => x.leftGap = v, "0.000");
            Add("left hand", "fingers turned toward the muzzle, deg", -20f, 80f, () => x.leftFingerYaw, v => x.leftFingerYaw = v, "0");
            Add("left hand", "palm roll about the rifle, deg", -40f, 40f, () => x.leftRoll, v => x.leftRoll = v, "0");
            Add("left hand", "cup under the handguard (0: ANIM-1d's place)", 0f, 1f, () => x.leftCup ? 1f : 0f, v => x.leftCup = v > 0.5f, "0");
            Add("left hand", "cup: fold joint outside the far face, m", -0.01f, 0.04f, () => x.cupFoldOut, v => x.cupFoldOut = v, "0.000");
            Add("left hand", "cup: palm bones under the bottom face, m", 0f, 0.04f, () => x.cupUnder, v => x.cupUnder = v, "0.000");
            Add("left hand", "cup: handguard turned across the hand, deg", -20f, 60f, () => x.cupYaw, v => x.cupYaw = v, "0");
            Add("left hand", "cup: thumb closed onto the near face, share", 0f, 1f, () => x.cupThumb, v => x.cupThumb = v);
            Add("left hand", "cup: thumb's end joints also turned onto the face", 0f, 1f, () => x.cupThumbJoints, v => x.cupThumbJoints = v > 0.5f ? 1f : 0f, "0");
            Add("left hand", "cup: fingers stood up the far face, share", 0f, 1f, () => x.cupFingerUp, v => x.cupFingerUp = v, "0.00");
            Add("left hand", "cup: fingers leaned in, deg", -10f, 20f, () => x.cupFingerIn, v => x.cupFingerIn = v, "0");
            Add("left hand", "cup: thumb tip off the near face, m", 0f, 0.05f, () => x.cupThumbOff, v => x.cupThumbOff = v, "0.000");
            Add("left hand", "elbow swung under the gun, share", 0f, 1f, () => x.elbowDown, v => x.elbowDown = v);
            Add("aim", "aim in / out, s", 0.02f, 0.6f, () => x.aimS, v => x.aimS = v);
            Add("aim", "aiming: spine turn onto the aim, deg", -40f, 40f, () => x.aimYawFix, v => x.aimYawFix = v, "0.0");
            Add("rifle", "raised for a wall in front of the muzzle (0 off, 1 on)", 0f, 1f, () => x.nearRaise ? 1f : 0f, v => x.nearRaise = v > 0.5f, "0");
            Add("rifle", "... stays this far off the wall, m", 0f, 0.3f, () => x.nearGapM, v => x.nearGapM = v);
            Add("rifle", "... comes up in, s", 0.02f, 0.4f, () => x.nearUpS, v => x.nearUpS = v);
            Add("rifle", "left hand held on the fore-end", 0f, 1f, () => x.leftHand, v => x.leftHand = v);
            Add("rifle", "finger poses (0 = the clip's open hand)", 0f, 1f, () => x.handPose, v => x.handPose = v);
            Add("rifle", "fingers close / open in, s", 0.02f, 0.6f, () => x.gripS, v => x.gripS = v);
            Add("rifle", "left hand lower under the fore-end, m", -0.03f, 0.06f, () => x.leftDown, v => x.leftDown = v, "0.000");
            Add("rifle", "thumbs set on the bones (Art's angles)", 0f, 1f, () => x.thumbDirect, v => x.thumbDirect = v);
            Add("rifle", "left thumb up the side of the fore-end", 0f, 1f, () => x.leftThumbUp, v => x.leftThumbUp = v);
            Add("aim", "not aiming: spine turn so the rifle points along the view, share", 0f, 1.5f, () => x.restYawShare, v => x.restYawShare = v);
            Add("feet", "foot lock (0 off, 1 on)", 0f, 1f, () => x.lockFeet ? 1f : 0f, v => x.lockFeet = v > 0.5f, "0");
            Add("feet", "lock: toe counts as down within, m", 0.01f, 0.1f, () => x.plantBand, v => x.plantBand = v, "0.000");
            Add("feet", "lock: toe slower than this share of the body", 0.1f, 1f, () => x.plantSpeedShare, v => x.plantSpeedShare = v);
            Add("feet", "lock: release when pulled this far, m", 0.05f, 0.5f, () => x.lockReleaseDist, v => x.lockReleaseDist = v);
            Add("feet", "lock: blend back to the clip in, s", 0.02f, 0.4f, () => x.lockBlendOut, v => x.lockBlendOut = v);
            Add("feet", "lock: crouch rule this many times wider", 1f, 4f, () => x.crouchLockLoose, v => x.crouchLockLoose = v);
            Add("feet", "feet on their own ground (0 off, 1 on)", 0f, 1f, () => x.groundFeet ? 1f : 0f, v => x.groundFeet = v > 0.5f, "0");
            Add("feet", "hips drop at most, m", 0f, 0.4f, () => x.maxHipDrop, v => x.maxHipDrop = v);
            Add("feet", "foot tilts to the slope, share", 0f, 1f, () => x.footTilt, v => x.footTilt = v);
            Add("climb", "rifle flat under the right palm (0: usual grip)", 0f, 1f, () => x.climbFlat ? 1f : 0f, v => x.climbFlat = v > 0.5f, "0");
            Add("climb", "barrel turned from the fingers, deg", -180f, 180f, () => x.climbBarrelDeg, v => x.climbBarrelDeg = v, "0");
            Add("climb", "pistol grip to the thumb's side (0: other side)", 0f, 1f, () => x.climbGripToThumb ? 1f : 0f, v => x.climbGripToThumb = v > 0.5f, "0");
            Add("climb", "rifle shifted along the barrel, m", -0.3f, 0.3f, () => x.climbAlong, v => x.climbAlong = v);
            Add("climb", "rifle shifted across, m", -0.1f, 0.1f, () => x.climbAcross, v => x.climbAcross = v);
            Add("climb", "hand raised onto the rifle (0: offsets alone)", 0f, 1f, () => x.climbHandLift ? 1f : 0f, v => x.climbHandLift = v > 0.5f, "0");
            Add("climb", "surface-aware (0: the flat offset alone)", 0f, 1f, () => x.climbSurface ? 1f : 0f, v => x.climbSurface = v > 0.5f, "0");
            Add("climb", "turns flat from this far off the surface, m", 0.2f, 0.9f, () => x.climbFar, v => x.climbFar = v);
            Add("climb", "fully flat within this of the surface, m", 0.05f, 0.6f, () => x.climbNear, v => x.climbNear = v);
            Add("climb", "pushed out of the surface", 0f, 1f, () => x.climbPushOut ? 1f : 0f, v => x.climbPushOut = v > 0.5f, "0");
            Add("roll", "forward clip: 0 auto (running dive), 1 dive, 2 running dive, 3 stand to roll, 4 sprint roll", 0f, 4f, () => x.rollForward, v => x.rollForward = Mathf.Round(v), "0");
            Add("roll", "timing: 1 the clip's own, 0 the game's dive", 0f, 1f, () => x.rollOwnTiming ? 1f : 0f, v => x.rollOwnTiming = v > 0.5f, "0");
            Add("roll", "playback (own timing)", 0.6f, 2.0f, () => x.rollRate, v => x.rollRate = v);
            Add("roll", "travels during this share of the clip", 0.3f, 0.95f, () => x.rollTravelShare, v => x.rollTravelShare = v);
            Add("roll", "left hand kept on the fore-end", 0f, 1f, () => x.rollLeftHand, v => x.rollLeftHand = v);
            Add("roll", "side clips: 0 same roll every direction, 1 Roll Left / mirror", 0f, 1f, () => x.rollSideClips, v => x.rollSideClips = Mathf.Round(v), "0");
            Add("roll", "turn to the dodge direction, s", 0f, 0.5f, () => x.rollTurnInS, v => x.rollTurnInS = v, "0.00");
            Add("roll", "turn back to the aim after, s", 0f, 1f, () => x.rollTurnBackS, v => x.rollTurnBackS = v, "0.00");
            Add("bench", "crouch speed, m/s", 0.8f, 2.2f, () => x.crouchSpeed, v => x.crouchSpeed = v);
            Add("bench", "hop height, m", 0f, 1f, () => x.hopM, v => x.hopM = v);
            Add("bench", "hop time, s", 0.3f, 1.2f, () => x.hopS, v => x.hopS = v);
            Add("bench", "body follows steps in, s", 0.005f, 0.3f, () => x.ySmoothS, v => x.ySmoothS = v, "0.000");
            Add("game move", "walk speed, m/s (x speed mul)", 0.5f, 4f, () => sp.walkSpeed, v => sp.walkSpeed = v);
            Add("game move", "run speed (Shift), m/s (x speed mul)", 1f, 6f, () => sp.sprintSpeed, v => sp.sprintSpeed = v);
            Add("game move", "speed mul (player)", 0.5f, 2f, () => cl.walkSpeedMul, v => cl.walkSpeedMul = v);
            Add("game move", "to full speed, firm, s", 0.02f, 1.5f, () => gs.accelTime, v => gs.accelTime = v);
            Add("game move", "walker turn rate, deg/s", 60f, 1080f, () => w.turnSpeedDeg, v => w.turnSpeedDeg = v, "0");
            Add("camera", "field of view, deg", 50f, 90f, () => c.fov, v => c.fov = v, "0");
            built = true;
            Said = Load() ? "preset read: " + PresetPath.Replace(Application.dataPath, "Assets") : "asset values (no preset saved)";
        }

        [System.Serializable] sealed class Preset { public List<string> names = new(); public List<float> values = new(); }
        public void Save()
        {
            var p = new Preset(); foreach (var s in All) { p.names.Add(s.Name); p.values.Add(s.Get()); }
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(PresetPath));
            System.IO.File.WriteAllText(PresetPath, JsonUtility.ToJson(p, true));
            Said = "saved " + System.DateTime.Now.ToString("HH:mm:ss");
        }
        bool Load()
        {
            if (!System.IO.File.Exists(PresetPath)) return false;
            var p = JsonUtility.FromJson<Preset>(System.IO.File.ReadAllText(PresetPath)); if (p == null) return false;
            for (int i = 0; i < p.names.Count && i < p.values.Count; i++) foreach (var s in All) if (s.Name == p.names[i]) s.Set(p.values[i]);
            return true;
        }
        public void ResetAll() { foreach (var s in All) s.Set(s.Game); Said = "asset values back (not saved)"; }
        public int Changed { get { int n = 0; foreach (var s in All) if (Mathf.Abs(s.Get() - s.Game) > 1e-4f) n++; return n; } }

        void OnGUI()
        {
            if (!built || !Open || Host == null) return;
            float w = 560f, h = Mathf.Min(Screen.height - 20f, 900f), x = Screen.width - w - 10f;
            GUI.color = Color.white; GUI.Box(new Rect(x, 10, w, h), GUIContent.none); GUI.Box(new Rect(x, 10, w, h), GUIContent.none);
            GUILayout.BeginArea(new Rect(x + 8, 16, w - 16, h - 12));
            GUILayout.Label($"<b>ANIM-1 sliders</b>   ` closes   {Changed} changed   {Said}", Rich);
            GUILayout.Label(Host.Readout(), Rich);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Save preset", GUILayout.Width(120))) Save();
            if (GUILayout.Button("Reset", GUILayout.Width(120))) ResetAll();
            GUILayout.EndHorizontal();
            scroll = GUILayout.BeginScrollView(scroll);
            string group = null;
            foreach (var s in All)
            {
                if (s.Group != group) { group = s.Group; GUILayout.Label($"<b>{group}</b>", Rich); }
                float v = s.Get(); bool diff = Mathf.Abs(v - s.Game) > 1e-4f;
                GUILayout.BeginHorizontal();
                GUILayout.Label((diff ? "<color=#ffd060>" : "") + s.Name + (diff ? "</color>" : ""), Rich, GUILayout.Width(250));
                float nv = GUILayout.HorizontalSlider(v, s.Min, s.Max, GUILayout.Width(150));
                GUILayout.Label(v.ToString(s.Fmt) + (diff ? $"  <color=#9a9a9a>was {s.Game.ToString(s.Fmt)}</color>" : ""), Rich, GUILayout.Width(120));
                GUILayout.EndHorizontal();
                if (!Mathf.Approximately(nv, v)) s.Set(nv);
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
        static GUIStyle rich; static GUIStyle Rich => rich ??= new GUIStyle(GUI.skin.label) { richText = true, wordWrap = true };
    }
}
