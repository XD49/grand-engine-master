using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using UnityEngine;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // the moods of its neck, in order: nobody there (searching), it finds him (curious), he shoots it (angry), it calms down, it loses him (searching). Env MOOD_FILM=1 writes the frames of two clips and which mood each frame shows
    static partial class RoomGate
    {
        static IEnumerator Sixteen()
        {
            var H = Q.LampHead; WalkFilm eyes = null, side = null; var marks = new List<string>(); string had = ""; float free = 9f, bend = 0f, worst = 0f, fast = 0f, tiltL = 0f, tiltR = 0f, high = 0f, low = 99f, settled = 0f; var lastLook = Vector3.forward; Func<Vector3> wide = () => By(-9.5f, 3.4f, 8.5f), mid = () => By(0f, 4.7f, 1f);
            float Off() { var l = F.Crane.Swing.Looks; return Vector3.Angle(l, R.Me + Vector3.up * 1.1f - F.Crane.PlaceOf("shepherd_lamp")); }
            void Clear() { free = 9f; bend = worst = fast = tiltL = tiltR = high = settled = 0f; low = 99f; lastLook = F.Crane.Swing.Looks; }
            void Roll()
            {
                KeepOn(); Fit(); H = Q.LampHead; if (eyes != null) { var c = Camera.main.transform; eyes.Tick(c.position, c.position + c.forward * 10f); side.Tick(wide(), mid()); string m = Q.LampUp > 0.2f ? Q.Mood.Kind.ToString() : "-"; if (m != had) { had = m; marks.Add(eyes.Frames + " " + m); } }
                free = Mathf.Min(free, F.Crane.Swing.Free()); for (int q = 1; q < LampHead.Joints; q++) bend = Mathf.Max(bend, Vector3.Angle(H.Way[q - 1], H.Way[q])); tiltL = Mathf.Min(tiltL, H.Tilt); tiltR = Mathf.Max(tiltR, H.Tilt); float y = F.Crane.PlaceOf("shepherd_lamp").y - Q.At.y; high = Mathf.Max(high, y); low = Mathf.Min(low, y); fast = Mathf.Max(fast, Vector3.Angle(lastLook, F.Crane.Swing.Looks) / Mathf.Max(0.005f, Time.deltaTime)); lastLook = F.Crane.Swing.Looks;
            }
            IEnumerator Go(float s, Func<bool> stop = null) { float t = Time.time + s; while (Time.time < t && !(stop != null && stop())) { Aim(Q.At + Vector3.up * 3.6f); Roll(); yield return null; } }
            IEnumerator Both(string name) { if (eyes != null) yield break; yield return Pic(name + "_his_view"); yield return Look(name, wide(), mid()); lastLook = F.Crane.Swing.Looks; yield return null; lastLook = F.Crane.Swing.Looks; }
            string Say(string m) => $"{m}: the lamp {low:0.0} to {high:0.0} m high, leans {tiltL:0} to {tiltR:0} degrees, turns {fast:0} degrees/s at most, a joint bends {bend:0} at most, {free * 100f:0} cm from the iron at the least";
            void Sound() { Check(free > -0.05f && bend < N.lampJointDeg + 1f, "it never goes into its own iron nor past a stop"); }
            bool film = Environment.GetEnvironmentVariable("MOOD_FILM") == "1";
            foreach (bool filmed in film ? new[] { false, true } : new[] { false })
            {
                R.GateHidden = true; yield return Fresh(-R.Forward * 14f, filmed ? "the clip of its moods" : "the moods of its neck"); Front(filmed ? 8.5f : 12f); Q.Path.Stand(99f); yield return Keep(() => Q.State == ShepherdState.Looks && Q.LampUp > 0.95f, 6f); Check(Q.LampUp > 0.95f, "it stands and looks: its neck is up"); if (filmed) { eyes = new WalkFilm(Path.Combine(outDir, "mood_eyes")) { Soft = 1000f, Fov = Camera.main.fieldOfView }; side = new WalkFilm(Path.Combine(outDir, "mood_side")) { Fov = 38f }; had = ""; tight = true; }
                // nobody there
                Clear(); int s0 = Q.Mood.Spots; yield return Go(5f, () => filmed ? false : Q.Mood.Stares && Q.Mood.S > 2.5f); yield return Both("g_1_searching_a"); yield return Go(filmed ? 11f : 9f, () => !filmed && Q.Mood.Spots >= s0 + 2 && Q.Mood.Stares); yield return Both("g_1_searching_b"); Check(Q.Mood.Kind == LampMood.Searching && Q.LampOn == -1 && Q.Mood.Spots > s0, $"nobody there: it is searching, {Q.Mood.Spots - s0} spots"); Debug.Log("ROOMGATE " + Say("searching")); Sound();
                // it finds him
                R.GateHidden = false; Clear(); yield return Go(20f, () => Q.Mood.Kind == LampMood.Curious); Check(Q.Mood.Kind == LampMood.Curious && Q.Mood.Who == 0, "it finds him: it is curious about him"); yield return Go(3f, () => H.Tilt > N.lampCuriousTiltDeg * 0.9f); yield return Both("g_2_curious_one_way"); yield return Go(4f, () => H.Tilt < -N.lampCuriousTiltDeg * 0.7f); yield return Both("g_2_curious_other_way"); worst = Off(); Check(worst < 8f, $"and its eye is on him ({worst:0.0} degrees off)"); yield return Go(9f, () => Q.Mood.Kind == LampMood.Watch && Q.State == ShepherdState.Stands); Check(Q.Mood.Kind == LampMood.Watch, "after a while it just watches him"); Debug.Log("ROOMGATE " + Say("curious")); Sound(); yield return Go(2f); yield return Both("g_3_watch");
                // he shoots it: three rounds in the body
                Clear(); LoopGun.GateAim = true; yield return Go(0.5f); for (float t = Time.time + 6f; Time.time < t && Q.Mood.Kind != LampMood.Angry;) { bool on = Aim(F.Crane.PlaceOf("shepherd_core")); LoopGun.GateTrigger = on && !R.Gun.Reloading && Mathf.Repeat(Time.time, 0.5f) < 0.2f; if (R.Gun.InMag < 3) R.Gun.GateFill(); Roll(); yield return null; } LoopGun.GateTrigger = LoopGun.GateAim = false; Check(Q.Mood.Kind == LampMood.Angry && Q.Mood.Who == 0, "a round in it: it is angry at him"); yield return Go(N.lampAngryRearS * 0.95f); yield return Both("g_4_angry_rears"); yield return Go(2f); yield return Both("g_4_angry_stares"); worst = Off(); Check(worst < 8f, $"and stares at him ({worst:0.0} degrees off)"); Check(high - low > 1f, $"it rears and comes low ({high:0.0} m, then {low:0.0} m)"); yield return Go(12f, () => Q.Mood.Kind != LampMood.Angry); Check(Q.Mood.Kind == LampMood.Watch, "and calms down to a watch"); Debug.Log("ROOMGATE " + Say("angry")); Sound(); yield return Go(3f);
                // it loses him
                R.GateHidden = true; Clear(); yield return Go(20f, () => Q.Mood.Kind == LampMood.Searching); Check(Q.Mood.Kind == LampMood.Searching, "it loses him: it is searching"); yield return Go(10f); Debug.Log("ROOMGATE " + Say("lost him")); Sound(); yield return Both("g_5_lost");
                if (filmed) { Debug.Log($"ROOMGATE the clip: {eyes.Frames} frames"); marks.Add(eyes.Frames + " end"); File.WriteAllLines(Path.Combine(outDir, "moods.txt"), marks); eyes.End(); side.End(); tight = false; }
            }
            R.GateHidden = false;
        }
    }
}
