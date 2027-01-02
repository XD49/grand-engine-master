using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Rig;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SUIT-IN-1 (Coder 5): the suit, the head cover and the goggles on his body, checked and photographed in the crash world.
    // -cw31 -cw38 -cwSuit -cwSeed 1 -cwSuitOut <folder>, with body.suit,1 or 0 in the -mySwitches file.
    // FORCED and said in the lines: noon, calm, no machines, the flat place, the rifle given, the turned head, the second body.
    public static partial class CwProbe
    {
        static bool CwSuit => Arg("-cwSuit");

        // the poses of one body, in metres from the spot between his feet, in his own axes (Unity's: right, up, ahead); tools/anim/game_pose/make_pose_blend.py reads it
        sealed class PoseLog
        {
            [Serializable] public class Part { public string name; public Vector3[] at; public int[] tris; }
            [Serializable] public class Pose { public string name; public List<Matrix4x4> bones = new List<Matrix4x4>(), parts = new List<Matrix4x4>(); }
            [Serializable] public class Sheet { public List<string> bones = new List<string>(); public List<Matrix4x4> rest = new List<Matrix4x4>(); public List<Part> parts = new List<Part>(); public List<Pose> poses = new List<Pose>(); }
            public readonly Sheet Out = new Sheet(); readonly List<Transform> bones = new List<Transform>(), parts = new List<Transform>(); readonly Transform root;

            public PoseLog(MixBody mix, GameObject made, Transform gun)
            {
                root = mix.transform; var rest = new Dictionary<string, Transform>(); foreach (var t in made.GetComponentsInChildren<Transform>(true)) rest[t.name] = t;
                foreach (var t in root.GetComponentsInChildren<Transform>()) if (t.name.StartsWith("mixamorig:") && rest.TryGetValue(t.name, out var o) && !Out.bones.Contains(t.name)) { bones.Add(t); Out.bones.Add(t.name); Out.rest.Add(made.transform.worldToLocalMatrix * o.localToWorldMatrix); }
                foreach (var f in gun.GetComponentsInChildren<MeshFilter>()) { var r = f.GetComponent<MeshRenderer>(); if (!r || !r.enabled || !f.sharedMesh) continue; parts.Add(f.transform); Out.parts.Add(new Part { name = f.name, at = f.sharedMesh.vertices, tris = f.sharedMesh.triangles }); }
            }
            public void Take(string name) { var p = new Pose { name = name }; foreach (var b in bones) p.bones.Add(root.worldToLocalMatrix * b.localToWorldMatrix); foreach (var g in parts) p.parts.Add(root.worldToLocalMatrix * g.localToWorldMatrix); Out.poses.Add(p); }
        }

        static IEnumerator SuitRun()
        {
            bool on = BodyLookSettings.Live.on; Say($"=== SUIT, seed {T.Seed}, body.suit {(on ? "ON" : "OFF")} ===");
            { float tw = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null; }
            string dir = ArgAfter("-cwSuitOut"); Directory.CreateDirectory(dir); string Pic(string n) => Path.Combine(dir, $"{(on ? "on" : "off")}_{n}.png");
            CrashWatchPatrol.ProbeHold = true; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true; O.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); Time.captureFramerate = 30; In5.Begin(); yield return SnowGo(2f);
            var who = Players.Local; var mix = who ? who.GetComponentInChildren<MixBody>() : null; var pat = CrashWatchPatrol.I; var fc = T.Camera; var r = CrashWatchRig.I; var room = new TightRoom { Name = "the walking place", File = "suit", Nx = 9, Nz = 14 };
            bool ok = mix && mix.Anim && pat && TightFind(room, r.WakeAt, r.HullFireAt, new List<Vector3>()); Check22(ok, "his body and a flat free place"); if (!ok) { In5.End(); yield break; }
            var grey = mix.transform.Find("Mannequin_v03") ? mix.transform.Find("Mannequin_v03").GetComponent<SkinnedMeshRenderer>() : mix.GetComponentInChildren<SkinnedMeshRenderer>(); var look = mix.GetComponent<BodyLook>();
            Say("  FORCED: noon, calm, no machines, set down on a flat place, 30 frames a second");
            Transform B(HumanBodyBones b) => mix.Anim.GetBoneTransform(b);

            // turn 180: his face to the sun, for the pictures from the front
            IEnumerator Set(float x, float z, float turn = 0f) { T.Player.Teleport(room.At(x, z) + Vector3.up * 0.3f, room.Yaw + turn); fc.Yaw = room.Yaw + turn; fc.Pitch = 10f; fc.ResetClip(); yield return SnowGo(2f); }
            // the game's lens, moved round him: deg 0 = from behind, 180 = his face
            void Round(string name, float deg, float dist, float up, float lookUp)
            {
                var cam = Cam(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; var at = mix.transform.position + Vector3.up * lookUp; var d = Quaternion.Euler(0f, mix.transform.eulerAngles.y + deg, 0f) * Vector3.back;
                var p = at + d * dist + Vector3.up * (up - lookUp); cam.transform.SetPositionAndRotation(p, Quaternion.LookRotation(at - p)); LookShot(1920, 1080, Pic(name)); cam.transform.SetPositionAndRotation(p0, r0);
            }
            float far = 0f;
            var myBag = UnityEngine.Object.FindAnyObjectByType<LoopInventory>(); var myGear = WearRule.ByHand && myBag && myBag.Worn != null ? myBag.Worn.Gear : null;
            // by his own click where things are worn by hand (one put on any other way is taken off again at once)
            void WearLamp() { if (myGear == null) { HeadLamp.I.Wear(); return; } int at = Array.FindIndex(myBag.Inv.Slots, q => q.Id == HeadLamp.ThingId); if (at < 0) at = myGear.IntoPack(HeadLamp.ThingId, HeadLamp.ThingId); myGear.Act(at, out _); }
            void LampOff() { if (myGear == null) HeadLamp.I.TakeOff(); else myGear.Act(myBag.Inv.Size + myGear.PlaceOf(HeadLamp.ThingId), out _); }
            if (HeadLamp.I) { WearLamp(); Say($"  FORCED: gear.head_lamp is on and he is given a head light, worn {(myGear == null ? "at once" : "by his click")}"); }
            if (on && look && HeadLamp.I)
            {
                var seat = look.Seat; var hl = HeadLamp.I; yield return null; yield return null; Check22(seat != null && seat.OldDrawn == 0 && look.Drawn().Contains(PlayerLook.HeadLight), "the new head light is drawn, and nothing of the stand-in");
                if (seat != null)
                {
                    var s = look.Hangs(PlayerLook.HeadLight); var head = B(HumanBodyBones.Head);
                    Vector3 Mid() { var m = new Mesh(); s.BakeMesh(m, true); var v = m.vertices; var d = m.GetSubMesh(1); var c = Vector3.zero; for (int i = d.firstVertex; i < d.firstVertex + d.vertexCount; i++) c += s.transform.TransformPoint(v[i]) / d.vertexCount; UnityEngine.Object.Destroy(m); return c; }
                    void LensAt(string when) { float gap = Vector3.Distance(Mid(), hl.Lens.position) * 1000f; Check22(gap < 5f, $"{when}: the light starts {gap:0.0} mm from the middle of the lens"); }
                    yield return Set(4f, 8f, 180f); LensAt("standing"); Color Lit() => s.sharedMaterials[1].GetColor("_EmissionColor"); Check22(s.sharedMaterials.Length == 2 && Lit().maxColorComponent == 0f, "switched off, the lens is dark");
                    Round("lamp_front34", 185f, 0.9f, 1.62f, 1.5f); Round("lamp_front34b", 220f, 0.9f, 1.62f, 1.5f); Round("lamp_side", 90f, 0.8f, 1.6f, 1.5f); Round("lamp_behind", 15f, 0.9f, 1.75f, 1.5f);
                    { var h0 = head.rotation; head.rotation = Quaternion.AngleAxis(50f, Vector3.up) * h0; LensAt("FORCED, his head turned 50 degrees"); Round("lamp_turned", 185f, 0.9f, 1.62f, 1.5f); head.rotation = h0; }
                    look.Look.Eyes = ""; yield return null; yield return null; Round("lamp_no_goggles", 185f, 0.9f, 1.62f, 1.5f); look.Look.Head = ""; yield return null; yield return null; Check22(look.Drawn().Contains(PlayerLook.HeadLight), "on a bare head too"); Round("lamp_bare_head", 220f, 0.9f, 1.62f, 1.5f); look.Look.Head = PlayerLook.Knit; look.Look.Eyes = PlayerLook.Band;
                    O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 1f)); Say("  FORCED: one o'clock at night, one power cell granted, the lamp switched on"); CellPower.DebugCells++; hl.Click(); yield return Set(4f, 2f); yield return null;
                    Check22(hl.On && Lit().maxColorComponent > 1f, $"lit, the lens glows ({Lit().maxColorComponent:0.0})"); LookShot(1920, 1080, Pic("lamp_night_game")); yield return Set(4f, 8f, 180f); hl.FaceEye(mix.transform.position + Vector3.up * 1.62f + mix.transform.forward * 1.2f); Round("lamp_night_front", 200f, 1.2f, 1.62f, 1.45f);
                    hl.Click(); O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); yield return null; yield return null; yield return null; Check22(Lit().maxColorComponent == 0f, "and dark again when it is off"); yield return SnowGo(1f);
                    LampOff(); yield return null; yield return null; Check22(!look.Drawn().Contains(PlayerLook.HeadLight), "taken off, it is not drawn"); WearLamp(); yield return null; yield return null; Check22(look.Drawn().Contains(PlayerLook.HeadLight), "worn again, it is");
                }
            }
            if (on && look)
            {
                // his bare feet on a hard floor: FORCED, a flat grey slab laid over the snow, in daylight
                var slab = GameObject.CreatePrimitive(PrimitiveType.Cube); slab.name = "SUIT probe slab"; slab.transform.localScale = new Vector3(4f, 1f, 4f); slab.transform.SetPositionAndRotation(room.At(4f, 8f) + Vector3.up * 0.2f, Quaternion.Euler(0f, room.Yaw, 0f)); var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); mat.SetColor("_BaseColor", new Color(0.35f, 0.35f, 0.36f)); slab.GetComponent<Renderer>().sharedMaterial = mat; Physics.SyncTransforms(); Say("  FORCED: a flat grey slab laid over the snow as a hard floor");
                {
                    T.Player.Teleport(slab.transform.position + Vector3.up * 0.6f, room.Yaw + 180f); fc.Yaw = room.Yaw + 180f; fc.ResetClip(); yield return SnowGo(2f); var s = look.Hangs("FEET.BARE_01"); var m = new Mesh(); s.BakeMesh(m, true); float deep = 99f; string under = ""; int sunk = 0, n = 0; foreach (var v in m.vertices) { var w = s.transform.TransformPoint(v); if (!Physics.Raycast(w + Vector3.up * 0.4f, Vector3.down, out var h, 1f, ~0, QueryTriggerInteraction.Ignore) || h.collider.gameObject != slab) continue; n++; float g = w.y - h.point.y; if (g < -0.005f) sunk++; if (g < deep) { deep = g; under = h.collider.name; } } UnityEngine.Object.Destroy(m);
                    Say($"  standing on it, the lowest point of his feet is {-deep * 100f:0.0} cm inside the floor ({under}); {sunk} of {n} points are more than half a cm inside");
                    foreach (var (nm, deg) in new[] { ("a", 90f), ("b", 150f), ("c", 210f), ("d", 270f) }) Round("feet_hard_" + nm, deg, 0.9f, 0.45f, 0.08f); LookShot(1920, 1080, Pic("feet_hard_game")); float soles = 99f; foreach (var q in mix.Settings.body ? mix.GetComponentsInChildren<SkinnedMeshRenderer>(true) : null) if (Array.IndexOf(new[] { "FEET.BARE_01" }, q.name) < 0 && !q.enabled) { var g2 = new Mesh(); q.BakeMesh(g2, true); foreach (var v in g2.vertices) soles = Mathf.Min(soles, q.transform.TransformPoint(v).y); UnityEngine.Object.Destroy(g2); } Say($"  the hidden grey body's own soles are {(slab.transform.position.y + 0.5f - soles) * 100f:0.0} cm inside the same floor"); UnityEngine.Object.Destroy(slab); UnityEngine.Object.Destroy(mat); yield return SnowGo(0.5f);
                }
            }

            yield return Set(4f, 1f); far = Vector3.Distance(Cam().transform.position, mix.transform.position + Vector3.up * 1.4f); LookShot(1920, 1080, Pic("behind_stand")); Round("back_far", 20f, far, 1.9f, 1.15f); yield return Set(4f, 8f, 180f); Round("front34", 185f, far, 1.9f, 1.15f); Round("front34_close", 185f, 1.5f, 1.55f, 1.35f); Round("back_close", 20f, 1.5f, 1.7f, 1.35f); Round("feet_close", 130f, 1.3f, 0.6f, 0.15f);
            Say($"  the game's camera stands {far:0.0} m from him; the pictures 'front' are its own lens put before him");

            if (!on)
            {
                Check22(!look && grey && grey.enabled, $"off: the grey mannequin is drawn and there is no BodyLook"); int n = mix.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length, made = mix.Settings.body.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length; Check22(n == made, $"off: {n} skinned meshes on him, as many as his body is made with ({made})");
                In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, true); yield return SnowGo(1.3f); LookShot(1920, 1080, Pic("behind_run")); In5.Hold(Key.LeftShift, false); In5.Hold(Key.W, false); In5.End(); Time.captureFramerate = 0; yield break;
            }

            Check22(look, "on: his body has the look"); if (!look) { In5.End(); yield break; }
            string Drawn() => look.Drawn().Replace(" " + PlayerLook.HeadLight, ""); // the head light has its own checks above
            Check22(look.GreyDrawn == 0, $"no mesh of the grey mannequin is drawn ({look.GreyDrawn})");
            const string body = "BODY.UNDERSUIT_01 HANDS.BARE_01 FEET.BARE_01 "; Check22(Drawn() == body + PlayerLook.Knit + " " + PlayerLook.Band, $"drawn: {Drawn()}");
            Check22(look.PlayerId == who.Id, $"the look is player {look.PlayerId}'s");
            // each piece moves with the grey body: a vertex hung on one bone keeps its place to that bone
            {
                float low(SkinnedMeshRenderer s) { var m = new Mesh(); s.BakeMesh(m, true); float y = 99f; foreach (var v in m.vertices) y = Mathf.Min(y, s.transform.TransformPoint(v).y); UnityEngine.Object.Destroy(m); return y; }
                float gy = low(grey), fy = low(look.Hangs("FEET.BARE_01")); Say($"  standing, the lowest point of his bare feet is {(gy - fy) * 100f:0.0} cm under the grey body's soles");
                foreach (var id in new[] { "BODY.UNDERSUIT_01", "HANDS.BARE_01", "FEET.BARE_01", PlayerLook.Knit, PlayerLook.Band })
                {
                    var s = look.Hangs(id); var m = new Mesh(); s.BakeMesh(m, true); m.RecalculateBounds(); var c = s.transform.TransformPoint(m.bounds.center); UnityEngine.Object.Destroy(m); bool bones = true; foreach (var t in s.bones) bones &= t && t.IsChildOf(mix.transform);
                    Check22(bones && Vector3.Distance(c, mix.transform.position + Vector3.up * 0.9f) < 1.2f && m.bounds.size.magnitude < 3f, $"{id} hangs on his own bones, {m.bounds.size:F2} m big, in place");
                }
            }
            { var s = look.Hangs("BODY.UNDERSUIT_01"); Check22(s.sharedMesh.subMeshCount == 2 && s.sharedMaterials.Length == 2 && s.sharedMaterials[1] && s.sharedMaterials[1].name == "PL_ShoulderPad", $"the suit is drawn in two parts, the second with the shoulder pad's material ({(s.sharedMaterials.Length > 1 && s.sharedMaterials[1] ? s.sharedMaterials[1].name : "none")})"); }
            int painted = look.Painted; for (int i = 0; i < 60; i++) yield return null; Check22(painted == 2 && look.Painted == painted, $"his colours were laid {painted} times (the suit and the head cover) and not again in 60 frames");

            // ---- running, from behind: four moments of it ----
            yield return Set(4f, 0.5f); In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, true); yield return SnowGo(1.2f);
            for (int i = 0; i < 4; i++) { LookShot(1920, 1080, Pic($"behind_run{i}")); if (i == 1) Round("side_run", 70f, 2.4f, 1.3f, 1f); yield return SnowGo(0.13f); }
            In5.Hold(Key.LeftShift, false); In5.Hold(Key.W, false); yield return SnowGo(0.5f);

            // ---- the head turned: FORCED on the bones for the picture ----
            yield return Set(4f, 2f);
            yield return Set(4f, 8f, 180f);
            foreach (var (name, yaw, nod) in new[] { ("turn", 55f, 0f), ("turn_nod", 55f, 20f), ("down", 0f, 35f) })
            {
                var n = B(HumanBodyBones.Neck); var h = B(HumanBodyBones.Head); var n0 = n.rotation; var h0 = h.rotation; var q = Quaternion.AngleAxis(yaw * 0.5f, Vector3.up) * Quaternion.AngleAxis(nod * 0.5f, mix.transform.right);
                n.rotation = q * n0; h.rotation = q * q * h0; Round("head_" + name, 185f, 1.3f, 1.65f, 1.5f); Round("head_" + name + "_back", 20f, 1.3f, 1.8f, 1.5f); if (name == "turn") Round("head_turn_far", 185f, far, 1.9f, 1.15f); yield return SnowGo(0.2f);
            }

            // ---- two different colours on one man, and two men ----
            var me = look.Look; me.SuitTint = new Vector3(0.22f, 0.27f, 0.33f); me.CapTint = new Vector3(0.86f, 0.30f, 0.05f); yield return null; yield return null;
            Check22(look.Painted == painted + 1 || look.Painted == painted + 2, $"a new colour is laid once ({look.Painted - painted})"); yield return Set(4f, 2f); LookShot(1920, 1080, Pic("two_tints_behind")); yield return Set(4f, 8f, 180f); Round("two_tints_front", 185f, far, 1.9f, 1.15f); Round("two_tints_close", 185f, 1.5f, 1.55f, 1.35f);
            me.SuitTint = null; me.CapTint = null; yield return null; yield return null;
            {
                var go = UnityEngine.Object.Instantiate(mix.Settings.body); go.name = "SUIT probe: a second body"; go.transform.SetPositionAndRotation(mix.transform.position + mix.transform.right * 1.1f, mix.transform.rotation); var an = go.GetComponent<Animator>(); if (an) an.enabled = false;
                var his = Players.PartsOf(1).Of<PlayerLook>(); his.SuitTint = new Vector3(0.12f, 0.30f, 0.66f); his.CapTint = new Vector3(0.82f, 0.10f, 0.07f); var two = BodyLook.Begin(1, go);
                var from = new Dictionary<string, Transform>(); foreach (var t in mix.GetComponentsInChildren<Transform>()) from[t.name] = t; foreach (var t in go.GetComponentsInChildren<Transform>()) if (t != go.transform && from.TryGetValue(t.name, out var f) && f != mix.transform) { t.localPosition = f.localPosition; t.localRotation = f.localRotation; }
                yield return null; Color32 At(BodyLook l) { var tex = (Texture2D)l.Hangs("BODY.UNDERSUIT_01").sharedMaterial.GetTexture("_BaseMap"); return tex.GetPixels32(5)[10]; }
                Check22(two && look.Look.SuitTint == null && !At(two).Equals(At(look)), $"two players, two suits: player 0 {(two ? At(look) : default)}, player 1 {(two ? At(two) : default)}; the first one's colour did not change"); LookShot(1920, 1080, Pic("two_players")); Round("two_players_front", 190f, far, 1.9f, 1.15f);
                UnityEngine.Object.Destroy(go); his.SuitTint = null; his.CapTint = null;
            }

            // ---- bare head, and no goggles ----
            me.Eyes = ""; yield return null; yield return null; Check22(Drawn() == body + PlayerLook.Knit, $"no goggles: {Drawn()}"); Round("no_goggles", 185f, 1.5f, 1.55f, 1.35f);
            me.Eyes = PlayerLook.Band; me.Head = ""; yield return null; yield return null; Check22(Drawn() == body + "HEAD.BARE", $"the head cover off: {Drawn()}"); Round("bare_head", 185f, 1.5f, 1.55f, 1.35f);
            me.Head = PlayerLook.Knit; yield return null; yield return null; Check22(Drawn() == body + PlayerLook.Knit + " " + PlayerLook.Band, "and on again");

            // ---- the gloves: worn by his own click in the HANDS place, the switch gear.worn_by_hand ----
            {
                var bag = UnityEngine.Object.FindAnyObjectByType<LoopInventory>(); var gear = bag && bag.Worn != null ? bag.Worn.Gear : null; if (gear == null) Say("  gear.worn_by_hand is off: nothing can be worn by hand, he stays bare-handed");
                else
                {
                    Check22(me.Hands == "" && me.Feet == "", "he starts bare-handed and barefoot"); int at = gear.IntoPack("gloves", "gloves"); yield return null; yield return null; Check22(at >= 0 && me.Hands == "", "FORCED: gloves put in his pack; they are not worn by that");
                    bool did = gear.Act(at, out var said); yield return null; yield return null; Check22(did && gear.Wears("gloves") && me.Hands == "HANDS.GLOVES.KNIT_01" && Drawn() == body.Replace("HANDS.BARE_01", "HANDS.GLOVES.KNIT_01") + PlayerLook.Knit + " " + PlayerLook.Band, $"his click wears them (\"{said}\"), the bare hands are hidden: {Drawn()}"); Check22(Players.PartsOf(1).Of<PlayerLook>().Hands == "", "player 1 still has bare hands");
                    int g = bag.Inv.Size + gear.PlaceOf("gloves"); did = gear.Act(g, out said); yield return null; yield return null; Check22(did && me.Hands == "" && Drawn().Contains("HANDS.BARE_01") && !Drawn().Contains("HANDS.GLOVES.KNIT_01"), $"and takes them off (\"{said}\"): {Drawn()}");
                }
            }

            // ---- the rifle ----
            var inv = UnityEngine.Object.FindAnyObjectByType<LoopInventory>(); if (inv) inv.Inv.Selected = -1; T.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, 0f); yield return SnowGo(0.6f); Check22(pat.TakeRifle(), "FORCED: set down at the lying rifle, the game's own TakeRifle"); yield return SnowGo(2f);
            if (WearRule.ByHand && inv && inv.Worn?.Gear != null) { int at = System.Array.FindIndex(inv.Inv.Slots, s => s.Id == "rifle"); Check22(at >= 0 && inv.Worn.Gear.Act(at, out _), "nothing is worn by itself: the rifle came into his pack, and his click puts it on"); yield return SnowGo(2f); }
            yield return Set(4f, 2f); Check22(!mix.RifleStowed, "the rifle is in his hands"); LookShot(1920, 1080, Pic("rifle_behind")); yield return Set(4f, 8f, 180f); Round("rifle_front34", 185f, far, 1.9f, 1.15f); Round("rifle_front_close", 185f, 1.6f, 1.5f, 1.25f); Round("rifle_side", 70f, 2f, 1.5f, 1.1f);
            void Four(string pose) { Round(pose + "_front34", 218f, 1.8f, 1.6f, 1.3f); Round(pose + "_beside", 90f, 1.8f, 1.6f, 1.3f); Round(pose + "_beside_left", 270f, 1.8f, 1.6f, 1.3f); Round(pose + "_behind", 15f, 1.8f, 1.7f, 1.3f); }
            Four("stand");
            GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return SnowGo(1.2f); LookShot(1920, 1080, Pic("rifle_aim")); Round("rifle_aim_front", 185f, 1.8f, 1.5f, 1.25f); Four("aim"); GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; yield return SnowGo(0.5f);
            if (on && HeadLamp.I)
            {
                var hl = HeadLamp.I; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 1f)); if (!hl.On) hl.Click(); yield return SnowGo(1f); Check22(hl.On, "FORCED: one o'clock at night, the rifle in his hands, the lamp lit");
                void Night(string pose) { hl.FaceEye(mix.transform.position + Vector3.up * 1.6f + Quaternion.Euler(0f, 38f, 0f) * mix.transform.forward * 1.8f); Round(pose + "_night_front34", 218f, 1.8f, 1.6f, 1.3f); Round(pose + "_night_beside", 90f, 1.8f, 1.6f, 1.3f); LookShot(1920, 1080, Pic(pose + "_night_game")); }
                Night("stand"); GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return SnowGo(1.2f); Night("aim"); GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; yield return SnowGo(0.5f);
                hl.Click(); O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); yield return SnowGo(1f);
            }

            // ---- his rifle poses for Art (-cwPoseOut <file>): every bone and the rifle as the game has them after its hand holds, seen from his feet ----
            if (ArgAfter("-cwPoseOut") is string poseOut && poseOut != "")
            {
                yield return Set(4f, 1f); var log = new PoseLog(mix, mix.Settings.body, UnityEngine.Object.FindAnyObjectByType<GE.Survival.Loop.GunPlay.LoopGun>().Held);
                GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return SnowGo(1.5f); log.Take("aim_idle"); GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; yield return SnowGo(1f); log.Take("stand_idle");
                In5.Hold(Key.W, true); yield return SnowGo(1.2f); for (int i = 0; i < 8; i++) { log.Take("jog_" + i); yield return SnowGo(0.1f); }
                In5.Hold(Key.LeftShift, true); yield return SnowGo(1.2f); for (int i = 0; i < 8; i++) { log.Take("run_" + i); yield return SnowGo(0.1f); }
                In5.Hold(Key.LeftShift, false); In5.Hold(Key.W, false); yield return SnowGo(0.5f); File.WriteAllText(poseOut, JsonUtility.ToJson(log.Out)); Check22(log.Out.parts.Count > 0, $"{log.Out.poses.Count} poses written for Art, {log.Out.bones.Count} bones, the rifle in {log.Out.parts.Count} parts");
            }

            // ---- the camera's close-up fade (cam.tight's rule 9), FORCED to begin far off so that it is seen: his colour stays in it ----
            yield return Set(4f, 2f);
            {
                var s = look.Hangs("BODY.UNDERSUIT_01"); var own = s.sharedMaterial.GetTexture("_BaseMap"); bool tight = FollowCamera.TightOn; float from = fc.Clip.himFadeFromM, gone = fc.Clip.himGoneM; FollowCamera.TightOn = true; fc.Clip.himFadeFromM = far * 1.5f; fc.Clip.himGoneM = far * 0.5f;
                yield return SnowGo(1f); var m = s.sharedMaterial; Check22(m.name.Contains("dither") && m.GetTexture("_BaseMap") == own && Mathf.Abs(m.GetFloat("_Smoothness") - 0.276f) < 0.001f, $"FORCED fade, {fc.HimFaded * 100f:0} % gone: {m.name}, his own colour map, smoothness {m.GetFloat("_Smoothness"):0.000}"); Check22(look.GreyDrawn == 0, "no grey mesh comes back in it"); LookShot(1920, 1080, Pic("fade"));
                FollowCamera.TightOn = tight; fc.Clip.himFadeFromM = from; fc.Clip.himGoneM = gone; yield return SnowGo(1.5f); Check22(s.sharedMaterial.GetTexture("_BaseMap") == own && !s.sharedMaterial.name.Contains("dither"), "after it he has his own material again");
            }
            In5.End(); Time.captureFramerate = 0;
        }
    }
}
