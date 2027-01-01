using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace GE.Survival.AnimMix.EditorTools
{
    // ANIM-1: everything made from the FBX files, in one pass (menu Survival/ANIM-1 build, or -executeMethod ...MixImport.BuildAndQuit):
    //   1 the body as Humanoid (its own avatar), the 49 clips as Humanoid on that avatar, loop flags and root settings per clip
    //   2 each clip's ground speed, measured from its own stance foot (the clips play in place; the walker moves the body)
    //   3 the Animator controller (states and blend trees; MixBody cross-fades between them), the upper-body mask
    //   4 the prefab (grey), the rifle's place in the hands from the aiming pose, MixSettings.asset
    public static class MixImport
    {
        public const string Root = "Assets/_Survival/Art/Characters/Mannequin_v03/";
        public const string BodyFbx = Root + "Mannequin_v03_zoned.fbx", ClipRigFbx = Root + "Mannequin_v03.fbx", ClipDir = Root + "Clips/", HandDir = Root + "HandPoses/";
        public const string Out = "Assets/_Survival/Anim/Mix/";
        public const string Controller = Out + "Mannequin_v03.controller", Mask = Out + "Mannequin_v03_UpperBody.mask", MaskL = Out + "Mannequin_v03_HandL.mask", MaskR = Out + "Mannequin_v03_HandR.mask", Prefab = Out + "Mannequin_v03.prefab", SettingsPath = Out + "Settings/MixSettings.asset";
        const string Grey = "Assets/_Survival/Anim/Bodies/Mannequin/Mannequin_Grey_mat.mat";
        const string Report = "../reports/anim/anim1/";
        static readonly StringBuilder log = new StringBuilder();
        static void Log(string s) { log.AppendLine(s); Debug.Log("ANIM1 " + s); }

        [MenuItem("Survival/ANIM-1 build (import, controller, prefab)")]
        public static void Build()
        {
            log.Clear(); Directory.CreateDirectory(Report);
            var avatar = ImportBody();
            var rig = ClipRig();
            var clips = ImportClips(rig);
            var table = Measure(clips);
            var hands = ImportHands(rig);
            var mask = MakeMask();
            var ctl = MakeController(clips, mask, hands);
            var prefab = MakePrefab(ctl);
            var set = AssetDatabase.LoadAssetAtPath<MixSettings>(SettingsPath);
            if (!set) { Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(SettingsPath))); set = ScriptableObject.CreateInstance<MixSettings>(); AssetDatabase.CreateAsset(set, SettingsPath); }
            set.body = prefab; set.clips = table;
            { float lo = float.MaxValue; foreach (var c in table) if (c.name.StartsWith("walk crouching")) lo = Mathf.Min(lo, c.Speed); if (lo < 100f) { set.crouchNatural = lo; /* WALK-UNARMED-1 (Lead): a rebuild does not move his crouch speed (crouchSpeed is the director's); it wrote the clips' own speed over it */ Log($"crouch: the clips' own speed, slowest of the 8 directions: {lo:0.00} m/s; his crouch speed stays {set.crouchSpeed:0.00} m/s"); } }
            {   // ANIM-2: the hands state's clips and their own speeds
                float Sp(string n, float def) { if (!clips.TryGetValue(n, out var c)) return def; var t = table.FirstOrDefault(x => x.name == n); float v = t != null && t.Speed > 0.05f ? t.Speed : c.averageSpeed.magnitude; Log($"hands: '{n}' {c.length:0.00} s, {v:0.00} m/s"); return v > 0.05f ? v : def; }
                set.handsClips = clips.ContainsKey("crawl run") && clips.ContainsKey("crawl") && clips.ContainsKey("crawl back"); set.plainClips = clips.ContainsKey("idle plain") && clips.ContainsKey("walk plain forward") && clips.ContainsKey("run plain forward");
                set.handsRunSpeed = Sp("crawl run", set.handsRunSpeed); set.handsCrawlSpeed = Sp("crawl", set.handsCrawlSpeed); set.handsBackSpeed = Sp("crawl back", set.handsBackSpeed);
            }
            HandsStance(set, clips);
            Calibrate(set, clips, hands); Climbs(set, clips);
            EditorUtility.SetDirty(set); AssetDatabase.SaveAssets();
            Gaits(set);
            File.WriteAllText(Report + "anim1_import.txt", log.ToString());
        }
        // ANIM-2 prep (Lead): do the other Mixamo sets import as Humanoid on our avatar? Reads every FBX under Anim/Mix/_ImportCheck
        // (a throw-away copy, not committed), imports it like a clip, and writes reports/anim/anim1/anim2_import_check.txt.
        public static void ImportCheckAndQuit()
        {
            int code = 0;
            try
            {
                const string dir = "Assets/_Survival/Anim/Mix/_ImportCheck"; var rig = ClipRig(); var sb = new StringBuilder(); var errs = new List<string>();
                void OnLog(string m, string st, LogType t) { if (t == LogType.Error || t == LogType.Exception || (t == LogType.Warning && (m.Contains("Avatar") || m.Contains("Humanoid") || m.Contains("Rig")))) errs.Add($"{t}: {m.Split('\n')[0]}"); }
                Application.logMessageReceived += OnLog;
                int ok = 0, bad = 0, noTake = 0; var files = Directory.GetFiles(dir, "*.fbx", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')).OrderBy(p => p).ToArray(); string set = "";
                foreach (var path in files)
                {
                    string s2 = Path.GetFileName(Path.GetDirectoryName(path)); if (s2 != set) { set = s2; sb.AppendLine(); sb.AppendLine("== " + set); }
                    errs.Clear(); string name = Path.GetFileNameWithoutExtension(path);
                    var mi = (ModelImporter)AssetImporter.GetAtPath(path); if (mi == null) { sb.AppendLine($"  BROKEN  {name}: no importer"); bad++; continue; }
                    mi.animationType = ModelImporterAnimationType.Human; mi.importAnimation = true; mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.avatarSetup = ModelImporterAvatarSetup.CopyFromOther; mi.sourceAvatar = rig;
                    mi.clipAnimations = new ModelImporterClipAnimation[0]; mi.SaveAndReimport();
                    mi = (ModelImporter)AssetImporter.GetAtPath(path); var def = mi.defaultClipAnimations;
                    if (def.Length == 0) { sb.AppendLine($"  no take {name} (a character file, or empty){(errs.Count > 0 ? "; " + string.Join(" | ", errs.Distinct().Take(2)) : "")}"); noTake++; continue; }
                    var c = def.OrderByDescending(x => x.lastFrame - x.firstFrame).First(); c.name = name; mi.clipAnimations = new[] { c }; mi.SaveAndReimport();
                    var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(a => !a.name.StartsWith("__preview__"));
                    bool human = clip && clip.isHumanMotion; bool fine = human && errs.Count == 0;
                    if (fine) ok++; else bad++;
                    sb.AppendLine($"  {(fine ? "ok    " : "BROKEN")}  {name,-44} {(clip ? $"{clip.length:0.00} s" : "no clip")}  {(human ? "Humanoid" : "NOT Humanoid")}{(errs.Count > 0 ? "  " + string.Join(" | ", errs.Distinct().Take(3)) : "")}");
                }
                Application.logMessageReceived -= OnLog;
                string head = $"ANIM-2 import check (not wired): {files.Length} FBX under {dir}, imported as Humanoid with the clip rig's avatar (Mannequin_v03.fbx, as the rifle set): {ok} ok, {bad} broken, {noTake} without an animation take";
                File.WriteAllText("../reports/anim/anim1/anim2_import_check.txt", head + "\n" + sb); Debug.Log("ANIM1 " + head);
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }
        public static void ClimbDumpAndQuit()
        {
            var sb = new StringBuilder();
            using (var s = new Sampler())
            {
                var a = s.Anim; Transform B(HumanBodyBones b) => a.GetBoneTransform(b);
                var hips = B(HumanBodyBones.Hips); var hl = B(HumanBodyBones.LeftHand); var hr = B(HumanBodyBones.RightHand); var tl = B(HumanBodyBones.LeftToes); var tr = B(HumanBodyBones.RightToes); var head = B(HumanBodyBones.Head); var kl = B(HumanBodyBones.LeftLowerLeg); var kr = B(HumanBodyBones.RightLowerLeg);
                foreach (var path in Directory.GetFiles(ClipDir, "climb*.fbx").Select(p => p.Replace((char)92, (char)47)).OrderBy(p => p))
                {
                    var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__")); if (!clip) continue;
                    sb.AppendLine($"== {clip.name}  {clip.length:0.00} s  loop {clip.isLooping}  (x right, y up, z forward; m)");
                    sb.AppendLine("   t    hips y    z  | head y    z  | handL x   y     z  | handR x   y     z  | toeL y    z  | toeR y    z  | kneeL z kneeR z");
                    int n = Mathf.Max(8, Mathf.RoundToInt(clip.length * 10f));
                    for (int i = 0; i <= n; i++)
                    {
                        float t = clip.length * i / n; s.Pose(clip, t);
                        sb.AppendLine($" {t:0.00}  {hips.position.y,6:0.00} {hips.position.z,6:0.00} | {head.position.y,5:0.00} {head.position.z,6:0.00} | {hl.position.x,5:0.00} {hl.position.y,5:0.00} {hl.position.z,6:0.00} | {hr.position.x,5:0.00} {hr.position.y,5:0.00} {hr.position.z,6:0.00} | {tl.position.y,5:0.00} {tl.position.z,6:0.00} | {tr.position.y,5:0.00} {tr.position.z,6:0.00} | {kl.position.z,6:0.00} {kr.position.z,6:0.00} | hips x {hips.position.x,5:0.00} yaw {Mathf.Atan2(hips.forward.x, hips.forward.z) * Mathf.Rad2Deg,4:0} toeL x {tl.position.x,5:0.00} toeR x {tr.position.x,5:0.00}");
                    }
                }
            }
            File.WriteAllText("../reports/anim/anim1/anim1e_climb_tracks.txt", sb.ToString()); EditorApplication.Exit(0);
        }
        // ANIM-1i: how steady is each walk / crouch clip's planted foot? Per clip: the planted foot's speed back under the body along the
        // clip's way, over the frames it is planted (within 4 cm of its lowest), as median and spread; and the clip's own root travel.
        public static void StanceStudyAndQuit()
        {
            var sb = new System.Text.StringBuilder(); var drift = new System.Text.StringBuilder(); var clips = ImportClips(ClipRig());
            sb.AppendLine("planted foot speed along the clip's way, m/s at playback 1 (in place). 'even' = share of planted frames within 15% of the median.");
            sb.AppendLine("clip                              planted  median   mean   10%..90%        sideways  root travel  even");
            using (var s = new Sampler())
            {
                var toeL = s.Anim.GetBoneTransform(HumanBodyBones.LeftToes); var toeR = s.Anim.GetBoneTransform(HumanBodyBones.RightToes);
                foreach (var kv in clips.OrderBy(k => k.Key))
                {
                    if (!kv.Key.StartsWith("walk")) continue;
                    var clip = kv.Value; const int N = 240; var L = new Vector3[N + 1]; var R = new Vector3[N + 1];
                    for (int i = 0; i <= N; i++) { s.Pose(clip, clip.length * i / N); L[i] = toeL.position; R[i] = toeR.position; }
                    float min = float.MaxValue; for (int i = 0; i <= N; i++) min = Mathf.Min(min, Mathf.Min(L[i].y, R[i].y));
                    var rm = clip.averageSpeed * s.Anim.humanScale; rm.y = 0f; var way = rm.normalized; var side = Vector3.Cross(Vector3.up, way); float dt = clip.length / N;
                    var along = new List<float>(); float lat = 0f;
                    for (int i = 0; i < N; i++)
                    {
                        bool left = L[i].y < R[i].y, left2 = L[i + 1].y < R[i + 1].y; if (left != left2) continue;
                        var a = left ? L[i] : R[i]; var b = left ? L[i + 1] : R[i + 1]; if (a.y > min + 0.04f || b.y > min + 0.04f) continue;
                        var v = (b - a) / dt; along.Add(-Vector3.Dot(v, way)); lat += Vector3.Dot(v, side);
                    }
                    if (along.Count == 0) continue; along.Sort(); float med = along[along.Count / 2], mean = along.Average(); int even = along.Count(x => Mathf.Abs(x / med - 1f) <= 0.15f);
                    {   // ANIM-1l: a foot held still on the ground while the clip plays at the rate that matches the body's speed: how far is the clip's toe from the held one when the stance ends (the snap at let-go), and at worst inside the stance. By the two ways of matching the rate: to the median planted speed (as now), to the mean (net travel)
                        string Drift(float refV)
                        {
                            var ends = new List<float>(); float worstIn = 0f; int i0 = -1; bool wasLeft = false; Vector3 cum = Vector3.zero;
                            for (int i = 0; i < N; i++)
                            {
                                bool left = L[i].y < R[i].y, left2 = L[i + 1].y < R[i + 1].y; var a = left ? L[i] : R[i]; var b = left ? L[i + 1] : R[i + 1];
                                bool on = left == left2 && a.y <= min + 0.04f && b.y <= min + 0.04f;
                                if (on && (i0 < 0 || left != wasLeft)) { if (i0 >= 0 && i - i0 > 6) ends.Add(cum.magnitude); i0 = i; wasLeft = left; cum = Vector3.zero; }
                                if (!on) { if (i0 >= 0 && i - i0 > 6) ends.Add(cum.magnitude); i0 = -1; continue; }
                                var d = b - a; d.y = 0f; cum += d + way * refV * dt; worstIn = Mathf.Max(worstIn, cum.magnitude);
                            }
                            if (i0 >= 0 && N - i0 > 6) ends.Add(cum.magnitude);
                            return ends.Count == 0 ? "   -" : $"{ends.Average() * 100f,4:0} cm (worst {ends.Max() * 100f,3:0}, inside a stance {worstIn * 100f,3:0}), {ends.Count} stances";
                        }
                        drift.AppendLine($"{kv.Key,-32}  rate by median: {Drift(med)}   |  rate by mean: {Drift(mean)}");
                    }
                    sb.AppendLine($"{kv.Key,-32}  {along.Count * 100 / N,5}%  {med,6:0.00}  {mean,6:0.00}   {along[along.Count / 10]:0.00}..{along[along.Count * 9 / 10]:0.00}   {lat / along.Count,+8:+0.00;-0.00}  {rm.magnitude,10:0.00}  {even * 100 / along.Count,5}%");
                }
            }
            sb.AppendLine(); sb.AppendLine("drift of a held foot from the clip's toe at the end of each stance (= the snap at let-go a perfect lock would give), cm; clip ends cut a stance in two"); sb.Append(drift);
            File.WriteAllText("../reports/anim/anim1/anim1i_stance.txt", sb.ToString()); EditorApplication.Exit(0);
        }
        // ANIM-2d: when is each hand and foot down in the three crawl loops? A limb is in stance while it is low (within 5 cm of its lowest) and goes back under the body (against the clip's way) at a third
        // of the clip's speed or more; the longest such run of the loop is its stance window. MixBody holds the limb where it came down for that window.
        static void HandsStance(MixSettings set, Dictionary<string, AnimationClip> clips)
        {
            set.handsStance.Clear(); string[] limb = { "left hand", "right hand", "left toe", "right toe" };
            using (var s = new Sampler())
            {
                var A = s.Anim; var t = new[] { A.GetBoneTransform(HumanBodyBones.LeftHand), A.GetBoneTransform(HumanBodyBones.RightHand), A.GetBoneTransform(HumanBodyBones.LeftToes) ?? A.GetBoneTransform(HumanBodyBones.LeftFoot), A.GetBoneTransform(HumanBodyBones.RightToes) ?? A.GetBoneTransform(HumanBodyBones.RightFoot) };
                foreach (var name in new[] { "crawl run", "crawl", "crawl back" })
                {
                    if (!clips.TryGetValue(name, out var clip)) { Log($"hands stance: '{name}' is not in the set"); continue; }
                    const int N = 120; var P = new Vector3[4][]; for (int k = 0; k < 4; k++) P[k] = new Vector3[N];
                    for (int i = 0; i < N; i++) { s.Pose(clip, clip.length * i / N); for (int k = 0; k < 4; k++) P[k][i] = t[k].position; }
                    float sp = name == "crawl run" ? set.handsRunSpeed : name == "crawl" ? set.handsCrawlSpeed : set.handsBackSpeed, way = 1f, dt = clip.length / N;
                    { int fwd = 0, back = 0; for (int k = 0; k < 4; k++) for (int i = 0; i < N; i++) { float vz = (P[k][(i + 1) % N].z - P[k][i].z) / dt; if (vz > 0.05f) fwd++; else if (vz < -0.05f) back++; } way = fwd > back ? -1f : 1f; } // a limb is down for the longer part of the loop: the way the limbs go for most of it is the stance (this also reads which way the clip travels)
                    if (System.Environment.GetEnvironmentVariable("ANIM2D_DUMP") == "1") { var hp = A.GetBoneTransform(HumanBodyBones.Hips); var d = new StringBuilder(); for (int i = 0; i < N; i += 4) { s.Pose(clip, clip.length * i / N); d.Append($"\n   {i / (float)N:0.00}: hips z {hp.position.z * 100f:0} | LH z {P[0][i].z * 100f:0} y {P[0][i].y * 100f:0} | RH z {P[1][i].z * 100f:0} y {P[1][i].y * 100f:0} | LT z {P[2][i].z * 100f:0} y {P[2][i].y * 100f:0} | RT z {P[3][i].z * 100f:0} y {P[3][i].y * 100f:0}"); } Log($"dump '{name}' (cm):{d}"); }
                    var row = new MixSettings.HandsStance { clip = name }; var sb = new StringBuilder(); var speeds = new List<float>();
                    for (int k = 0; k < 4; k++)
                    {
                        float min = float.MaxValue; for (int i = 0; i < N; i++) min = Mathf.Min(min, P[k][i].y);
                        float peak = 0f; for (int i = 0; i < N; i++) { float vz = (P[k][(i + 1) % N].z - P[k][i].z) / dt * way; if (P[k][i].y < min + 0.06f) peak = Mathf.Max(peak, -vz); }
                        var on = new bool[N]; for (int i = 0; i < N; i++) { float vz = (P[k][(i + 1) % N].z - P[k][i].z) / dt * way; on[i] = P[k][i].y < min + 0.06f && P[k][(i + 1) % N].y < min + 0.06f && vz < -Mathf.Min(0.3f * peak, 0.08f); }
                        for (int i = 0; i < N; i++) if (!on[i] && on[(i + N - 1) % N] && (on[(i + 1) % N] || on[(i + 2) % N])) on[i] = true; // a gap of a frame or two is still stance
                        int best = 0, at = 0; for (int i = 0; i < N; i++) { if (!on[i] || on[(i + N - 1) % N]) continue; int len = 0; while (len < N && on[(i + len) % N]) len++; if (len > best) { best = len; at = i; } }
                        if (best == 0 && on[0]) { best = N; at = 0; }
                        float travel = 0f; for (int i = 0; i < best; i++) travel += Mathf.Abs(P[k][(at + i + 1) % N].z - P[k][(at + i) % N].z);
                        row.win[k] = new Vector2(at / (float)N, best / (float)N); row.low[k] = min; if (best > 0) speeds.Add(travel / (best * dt));
                        float ymax = float.MinValue, zmin = float.MaxValue, zmax = float.MinValue; for (int i = 0; i < N; i++) { ymax = Mathf.Max(ymax, P[k][i].y); zmin = Mathf.Min(zmin, P[k][i].z); zmax = Mathf.Max(zmax, P[k][i].z); }
                        sb.Append($"{(k > 0 ? "; " : "")}{limb[k]} down from {row.win[k].x:0.00} for {row.win[k].y:0.00} of the loop ({best * dt:0.00} s, {travel * 100f:0} cm back under him), {min * 100f:0} to {ymax * 100f:0} cm over the ground, {(zmax - zmin) * 100f:0} cm fore and aft");
                    }
                    speeds.Sort(); row.speed = speeds.Count > 0 ? speeds[speeds.Count / 2] : sp; set.handsStance.Add(row); Log($"hands stance '{name}' ({clip.length:0.00} s; settings speed {sp:0.00} m/s, its limbs go {(way > 0f ? "back" : "forward")} at {row.speed:0.00} m/s while down): {sb}");
                }
            }
        }
        // -executeMethod GE.Survival.AnimMix.EditorTools.MixImport.HandsStanceAndQuit: only this reading, from the clips as they are imported (no rebuild) -> MixSettings.asset, reports/anim/anim2/anim2d_stance.txt
        public static void HandsStanceAndQuit()
        {
            int code = 0;
            try
            {
                log.Clear(); var set = AssetDatabase.LoadAssetAtPath<MixSettings>(SettingsPath); var clips = new Dictionary<string, AnimationClip>();
                foreach (var name in new[] { "crawl run", "crawl", "crawl back" }) { var c = AssetDatabase.LoadAllAssetsAtPath(ClipDir + name + ".fbx").OfType<AnimationClip>().FirstOrDefault(x => !x.name.StartsWith("__preview__")); if (c) clips[name] = c; }
                HandsStance(set, clips); set.handsRateMin = 0.1f; EditorUtility.SetDirty(set); AssetDatabase.SaveAssets();
                Directory.CreateDirectory("../reports/anim/anim2"); File.WriteAllText("../reports/anim/anim2/anim2d_stance.txt", log.ToString());
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }
        public static void BuildAndQuit() { int code = 0; try { Build(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }

        // ---------------- 1 import ----------------
        static Avatar ImportBody()
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(BodyFbx); if (!mi) throw new System.Exception("no body fbx at " + BodyFbx);
            mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.importAnimation = false; mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.optimizeGameObjects = false;
            mi.SaveAndReimport();
            var avatar = AssetDatabase.LoadAllAssetsAtPath(BodyFbx).OfType<Avatar>().FirstOrDefault();
            if (!avatar || !avatar.isValid || !avatar.isHuman) throw new System.Exception("the body did not make a valid Humanoid avatar");
            mi = (ModelImporter)AssetImporter.GetAtPath(BodyFbx);
            var human = mi.humanDescription.human; var model = AssetDatabase.LoadAssetAtPath<GameObject>(BodyFbx);
            var smrs = model.GetComponentsInChildren<SkinnedMeshRenderer>(true); var smr = smrs.FirstOrDefault();
            var skin = new HashSet<Transform>(smrs.SelectMany(r => r.bones).Where(b => b)); int rig = model.GetComponentsInChildren<Transform>(true).Count(t => t.name.StartsWith("mixamorig:"));
            Log($"body: {BodyFbx}: Humanoid avatar valid, {human.Length} bones mapped; {rig} rig bones, {skin.Count} of them carry skin; {smrs.Length} skinned zone meshes ({string.Join(", ", smrs.Select(r => r.name.Replace("Body_", "")))}), {smrs.Sum(r => r.sharedMesh.triangles.Length / 3)} tris");
            Log("  why Humanoid: the clips and the body are the same Mixamo skeleton either way, but Humanoid gives in-place playback from the clip's own root (no hip drift), named bones for the IK and the aim (HumanBodyBones), a body-part mask for the upper-body aim layer, and the zone mesh or a later body with other proportions can take the same clips.");
            Log("  bone map: " + string.Join(", ", human.Select(h => h.humanName + "=" + h.boneName.Replace("mixamorig:", ""))));
            var fingers = human.Where(h => h.humanName.Contains("Thumb") || h.humanName.Contains("Index") || h.humanName.Contains("Middle") || h.humanName.Contains("Ring") || h.humanName.Contains("Little")).ToList();
            Log($"  fingers: {fingers.Count} mapped: " + string.Join(", ", fingers.Select(h => h.humanName + "=" + h.boneName.Replace("mixamorig:", ""))));
            var mapped = new HashSet<string>(human.Select(h => h.boneName));
            if (smr) Log("  skin bones not in the Humanoid map (they hold their bind pose): " + string.Join(", ", skin.Where(b => !mapped.Contains(b.name)).Select(b => b.name.Replace("mixamorig:", ""))));
            return avatar;
        }

        // the Mixamo clips' own rig (Mixamo's T-pose file: Hips at the top). The zoned body from Blender has an 'Armature' node above
        // the Hips, and Unity will not copy an avatar across a different parent chain; so the 49 clips copy THIS avatar, and play
        // on the zoned body by Humanoid retargeting (same bones, same lengths: humanScale is the same). Its mesh is not used.
        static Avatar ClipRig()
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(ClipRigFbx); if (!mi) throw new System.Exception("no clip rig fbx at " + ClipRigFbx);
            mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.importAnimation = false; mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.optimizeGameObjects = false; mi.SaveAndReimport();
            var avatar = AssetDatabase.LoadAllAssetsAtPath(ClipRigFbx).OfType<Avatar>().FirstOrDefault();
            if (!avatar || !avatar.isValid || !avatar.isHuman) throw new System.Exception("the clip rig did not make a valid Humanoid avatar");
            Log($"clip rig: {ClipRigFbx} (Mixamo's own T-pose file): the 49 clips copy its avatar; the zoned body has an 'Armature' node above the Hips, so its avatar cannot be copied onto the Mixamo files. The clips reach the zoned body by Humanoid retargeting.");
            return avatar;
        }

        static bool Loops(string n) => n.StartsWith("idle") || n.StartsWith("walk") || n.StartsWith("run") || n.StartsWith("sprint") || n == "jump loop" || n.StartsWith("climb wall") || n.StartsWith("crawl");
        static bool Climb(string n) => n.StartsWith("climb"); // the climbs keep their whole path in the pose (the code holds the body where the climb began)
        static bool Turn(string n) => n.Contains("turn") && !Turned(n);
        static bool Turned(string n) => n == "climb freehang drop" || n == "climb braced drop turned";
        static bool Jump(string n) => n.StartsWith("jump");

        static Dictionary<string, AnimationClip> ImportClips(Avatar avatar, string only = "*.fbx")
        {
            var res = new Dictionary<string, AnimationClip>(); int copied = 0, own = 0;
            foreach (var path in Directory.GetFiles(ClipDir, only).Select(p => p.Replace('\\', '/')).OrderBy(p => p))
            {
                string name = Path.GetFileNameWithoutExtension(path);
                for (int pass = 0; pass < 2; pass++)
                {
                    var mi = (ModelImporter)AssetImporter.GetAtPath(path);
                    mi.animationType = ModelImporterAnimationType.Human; mi.importAnimation = true; mi.materialImportMode = ModelImporterMaterialImportMode.None;
                    if (pass == 0) { mi.avatarSetup = ModelImporterAvatarSetup.CopyFromOther; mi.sourceAvatar = avatar; }
                    else mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                    var def = mi.defaultClipAnimations; if (def.Length == 0) { Log($"  {name}: NO animation take in the file"); break; }
                    var c = def.OrderByDescending(d => d.lastFrame - d.firstFrame).First();
                    c.name = name; c.loopTime = Loops(name); c.loopPose = name == "walk backward" || name == "walk crouching backward right"; /* ANIM-4: these two takes end one frame short of their start: a toe went 21 and 19 cm in one frame at every loop */
                    // root: the facing stays in the pose except in the turns (their turn is dropped: the code turns the body); the
                    // height stays in the pose (the jumps: from the feet, the code lifts the body); the travel is never in the pose,
                    // and with Apply Root Motion off it is dropped: every clip plays in place.
                    c.lockRootRotation = !Turn(name); c.keepOriginalOrientation = true;
                    c.lockRootHeightY = true; c.keepOriginalPositionY = !Jump(name); c.heightFromFeet = Jump(name);
                    c.lockRootPositionXZ = Climb(name) || name.StartsWith("act "); c.keepOriginalPositionXZ = true;
                    c.rotationOffset = Turned(name) ? 180f : 0f; /* 2c: the two drops that follow the turn-round on the edge are imported turned round in their own root, so their root stands as that clip's does: a change of clip between roots 180 degrees apart flips the pose half way (limbs 43 to 50 cm in one frame) */
                    mi.clipAnimations = new[] { c };
                    mi.SaveAndReimport();
                    var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(a => !a.name.StartsWith("__preview__"));
                    if (clip && clip.isHumanMotion) { res[name] = clip; if (pass == 0) copied++; else own++; break; }
                    if (pass == 1) Log($"  {name}: NOT a Humanoid clip after import");
                }
            }
            Log($"clips: {res.Count} of {Directory.GetFiles(ClipDir, "*.fbx").Length} imported as Humanoid ({copied} on the body's avatar, {own} on their own avatar); looping: {res.Keys.Count(Loops)}; in place (root travel dropped), turns: rotation dropped (code turns), jumps: height from the feet (code lifts)");
            return res;
        }

        // Art's one-pose hand clips (fingers and thumb only are posed): Humanoid on a T-pose avatar, never their own (their file
        // rests in the posed hand). Their files have the Hips at the top, as Mixamo's, so they copy the clip rig's avatar (the
        // zoned body's has an 'Armature' node above the Hips and is refused). They play on two layers masked to one hand's fingers.
        static Dictionary<string, AnimationClip> ImportHands(Avatar avatar)
        {
            var res = new Dictionary<string, AnimationClip>();
            if (!Directory.Exists(HandDir)) { Log("hand poses: no folder " + HandDir); return res; }
            foreach (var path in Directory.GetFiles(HandDir, "*.fbx").Select(p => p.Replace('\\', '/')).OrderBy(p => p))
            {
                string name = Path.GetFileNameWithoutExtension(path);
                var mi = (ModelImporter)AssetImporter.GetAtPath(path);
                mi.animationType = ModelImporterAnimationType.Human; mi.importAnimation = true; mi.materialImportMode = ModelImporterMaterialImportMode.None;
                mi.avatarSetup = ModelImporterAvatarSetup.CopyFromOther; mi.sourceAvatar = avatar; mi.animationCompression = ModelImporterAnimationCompression.Off;
                mi.clipAnimations = new ModelImporterClipAnimation[0]; mi.SaveAndReimport(); mi = (ModelImporter)AssetImporter.GetAtPath(path); // the takes are read from a good import
                var def = mi.defaultClipAnimations; if (def.Length == 0) { Log($"  {name}: NO animation take in the file"); continue; }
                var c = def[0]; c.name = name; c.loopTime = true; c.lockRootRotation = true; c.keepOriginalOrientation = true; c.lockRootHeightY = true; c.keepOriginalPositionY = true; c.lockRootPositionXZ = true; c.keepOriginalPositionXZ = true;
                mi.clipAnimations = new[] { c }; mi.SaveAndReimport();
                var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(a => !a.name.StartsWith("__preview__"));
                if (clip && clip.isHumanMotion) res[name] = clip; else Log($"  {name}: NOT a Humanoid clip after import");
            }
            Log($"hand poses: {res.Count} of 5 imported as Humanoid on the clip rig's avatar: " + string.Join(", ", res.Keys));
            return res;
        }
        static AvatarMask HandMask(string path, bool left)
        {
            var mask = new AvatarMask();
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++) mask.SetHumanoidBodyPartActive((AvatarMaskBodyPart)i, (AvatarMaskBodyPart)i == (left ? AvatarMaskBodyPart.LeftFingers : AvatarMaskBodyPart.RightFingers));
            AssetDatabase.DeleteAsset(path); AssetDatabase.CreateAsset(mask, path); return mask;
        }

        // ---------------- 2 measure ----------------
        sealed class Sampler : System.IDisposable
        {
            public GameObject Go; public Animator Anim; PlayableGraph graph; AnimationPlayableOutput output;
            public Sampler()
            {
                Go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(BodyFbx)); Go.hideFlags = HideFlags.HideAndDontSave;
                Go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                Anim = Go.GetComponent<Animator>(); Anim.applyRootMotion = false; Anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                graph = PlayableGraph.Create("ANIM1 sample"); graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                output = AnimationPlayableOutput.Create(graph, "out", Anim);
            }
            public void Pose(AnimationClip clip, float t)
            {
                var p = AnimationClipPlayable.Create(graph, clip); p.SetApplyFootIK(false); output.SetSourcePlayable(p);
                p.SetTime(t); p.SetTime(t); graph.Evaluate(0f); p.Destroy();
            }
            public void Dispose() { if (graph.IsValid()) graph.Destroy(); Object.DestroyImmediate(Go); }
        }

        static List<MixSettings.Clip> Measure(Dictionary<string, AnimationClip> clips)
        {
            var table = new List<MixSettings.Clip>();
            using (var s = new Sampler())
            {
                var toeL = s.Anim.GetBoneTransform(HumanBodyBones.LeftToes) ?? s.Anim.GetBoneTransform(HumanBodyBones.LeftFoot);
                var toeR = s.Anim.GetBoneTransform(HumanBodyBones.RightToes) ?? s.Anim.GetBoneTransform(HumanBodyBones.RightFoot);
                Log($"measure: humanScale {s.Anim.humanScale:0.000}; speed = how fast the stance foot goes back under the body, in place");
                foreach (var kv in clips.OrderBy(k => k.Key))
                {
                    var clip = kv.Value; const int N = 96; var L = new Vector3[N + 1]; var R = new Vector3[N + 1];
                    for (int i = 0; i <= N; i++) { s.Pose(clip, clip.length * i / N); L[i] = toeL.position; R[i] = toeR.position; }
                    float min = float.MaxValue; for (int i = 0; i <= N; i++) min = Mathf.Min(min, Mathf.Min(L[i].y, R[i].y));
                    Vector3 sum = Vector3.zero; int n = 0; float dt = clip.length / N;
                    for (int i = 0; i < N; i++)
                    {
                        bool left = L[i].y < R[i].y, left2 = L[i + 1].y < R[i + 1].y; if (left != left2) continue;
                        var a = left ? L[i] : R[i]; var b = left ? L[i + 1] : R[i + 1];
                        if (a.y > min + 0.05f || b.y > min + 0.05f) continue;
                        sum += (b - a) / dt; n++;
                    }
                    var v = n > 0 ? -sum / n : Vector3.zero;
                    // two readings: the stance foot (what the eye sees slide; the bench's signed slide agrees with it at a walk) and the
                    // clip's own root travel. The stance foot is taken where the two agree within 12%; where they do not (some runs:
                    // the flight phase leaves too few planted frames) the root's number is.
                    var rm = clip.averageSpeed * s.Anim.humanScale; rm.y = 0f;
                    if (kv.Key.StartsWith("roll")) Log($"  {kv.Key,-32} {clip.length:0.00} s  once; its own travel (dropped: the dive moves the body): {rm.magnitude * clip.length:0.00} m, going {Mathf.Atan2(rm.x, rm.z) * Mathf.Rad2Deg:+0;-0;0} deg from its front");
                    var use = kv.Key.StartsWith("roll") ? rm : rm.magnitude < 0.3f ? v : Mathf.Abs(v.magnitude / rm.magnitude - 1f) <= 0.12f ? v : rm;
                    if (kv.Key.StartsWith("walk crouching") && rm.magnitude > 0.3f)
                    {   // ANIM-1i: the crouch clips' feet switch with a scuff, which drags the mean down (and the root travel is no better):
                        // the median of the planted foot's speed along the clip's way is what the eye sees
                        var way = rm.normalized; var al = new List<float>();
                        for (int i = 0; i < N; i++)
                        {
                            bool left = L[i].y < R[i].y, left2 = L[i + 1].y < R[i + 1].y; if (left != left2) continue;
                            var a = left ? L[i] : R[i]; var b = left ? L[i + 1] : R[i + 1]; if (a.y > min + 0.04f || b.y > min + 0.04f) continue;
                            al.Add(-Vector3.Dot((b - a) / dt, way));
                        }
                        if (al.Count > 8) { al.Sort(); use = way * al[al.Count / 2]; }
                    }
                    var row = new MixSettings.Clip { name = kv.Key, vx = use.x, vz = use.z, length = clip.length };
                    table.Add(row);
                    bool loco = kv.Key.StartsWith("walk") || kv.Key.StartsWith("run") || kv.Key.StartsWith("sprint");
                    if (loco) Log($"  {kv.Key,-32} {clip.length:0.00} s  speed {row.Speed:0.00} m/s  going {Mathf.Atan2(use.x, use.z) * Mathf.Rad2Deg:+0;-0;0} deg  (stance foot {v.magnitude:0.00}, root travel {rm.magnitude:0.00} m/s)");
                    else if (!kv.Key.StartsWith("roll")) Log($"  {kv.Key,-32} {clip.length:0.00} s  {(clip.isLooping ? "loop" : "once")}");
                }
            }
            return table;
        }

        // ANIM-1e: each climb clip's surface (read off the clip's tracks, anim1e_climb_tracks.txt) and where it ends (sampled)
        static void Climbs(MixSettings set, Dictionary<string, AnimationClip> clips)
        {
            var rows = new (string n, Vector3 into, float face, float top, float bottom, float rise)[] {
                // ANIM-1j, pieces of the ways out (names in Parts): a 1.64 m ledge he hangs braced from and climbs onto; a wall he hangs from and drops; the floor he stands up on
                ("climb braced to crouch", Vector3.forward, 0.42f, 1.64f, -9f, 0f), ("climb braced drop", Vector3.forward, 0.42f, 99f, -9f, 0f), ("climb crouch to stand rifle", Vector3.forward, -99f, 0f, -9f, 0f),
                ("climb to top", Vector3.forward, 0.45f, 1.60f, -9f, 0f),   // a 1.6 m ledge: both hands on it, up and over, ends standing
                ("climb low b", Vector3.forward, 3.50f, 2.09f, -9f, 0f),  // ANIM-3 the mantle: he runs 3 m at a 2.1 m wall; from 1.75 s both hands are on its edge, he pushes up, a foot over, and stands
                ("climb hop", Vector3.forward, 0.35f, 0.98f, -9f, 0f),    // ANIM-3 the low step: a jump up on the spot (Jumping Up): crouch to 0.42 s, feet 0.98 m up at its end, in the air; the code carries him onto the top
                ("climb box", Vector3.left, 0.66f, 0.79f, -9f, 0f),        // a 0.8 m box on his left: he turns to it, both hands on top, a leg up; the clip ends there
                ("climb freehang", Vector3.forward, 0.03f, 2.39f, 2.27f, 0f), // he hangs from a 2.4 m ledge (nothing under it: his legs swing in), then up onto it
                ("climb wall up", Vector3.forward, 0.27f, 99f, -9f, 1.25f),  // a wall, hand over hand, 1.25 m a cycle
                ("climb wall down", Vector3.forward, 0.36f, 99f, -9f, -1.18f),
                // ANIM-2b, going down from height: he stands on a 2.42 m ledge 0.43 m from its edge, steps off turning round and ends hanging free from it (wrists 9 cm under the top, toes 2.17 m under it);
                // and the release: hanging free from a 2.59 m ledge he lets go at 0.25 s and lands 0.43 m lower at 0.62 s
                ("climb drop to freehang", Vector3.back, -0.43f, 2.42f, -9f, 0f), ("climb freehang drop", Vector3.back, 0.03f, 2.59f, -9f, 0f), ("climb braced drop turned", Vector3.back, 0.42f, 99f, -9f, 0f),
                ("climb down", Vector3.back, -0.40f, 0.63f, -9f, 0f) };      // he starts crouched on a 0.63 m box and steps down off its front
            set.climbs.Clear();
            using (var s = new Sampler())
            {
                var hips = s.Anim.GetBoneTransform(HumanBodyBones.Hips); var tl = s.Anim.GetBoneTransform(HumanBodyBones.LeftToes); var tr = s.Anim.GetBoneTransform(HumanBodyBones.RightToes);
                if (clips.TryGetValue("idle", out var idle)) { s.Pose(idle, 0f); set.idleToeL = tl.position; set.idleToeR = tr.position; set.idleHips = hips.position; Log($"  rifle idle's toes: left {tl.position.x:+0.00;-0.00} right, {tl.position.z:+0.00;-0.00} forward, {tl.position.y:0.00} up; right {tr.position.x:+0.00;-0.00}, {tr.position.z:+0.00;-0.00}, {tr.position.y:0.00}"); }
                foreach (var r in rows)
                {
                    if (!clips.TryGetValue(r.n, out var clip)) { Log("  climb: clip missing: " + r.n); continue; }
                    s.Pose(clip, 0f); Vector3 l0 = tl.position, r0 = tr.position, h0 = hips.position;
                    s.Pose(clip, clip.length - 0.001f); var f = hips.forward; f.y = 0f;
                    var c = new MixSettings.Climb { part = r.n == "climb braced to crouch" || r.n == "climb braced drop" || r.n == "climb braced drop turned" || r.n == "climb crouch to stand rifle" || r.n == "climb freehang drop", l0 = l0, r0 = r0, h0 = h0, name = r.n, into = r.into, face = r.face, top = r.top, bottom = r.bottom, rise = r.rise, length = clip.length, loop = clip.isLooping,
                        end = new Vector3(hips.position.x, Mathf.Min(tl.position.y, tr.position.y) - 0.01f, hips.position.z), endYaw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg };
                    if (Turned(c.name)) c.endFace = 180f;
                    if (c.name == "climb down") c.endFace = c.endYaw; // it ends stood square, turned: the others end facing the way their clip began
                    set.climbs.Add(c);
                    if (c.part) Log($"  (a piece of a way out) toes at its start: left {c.l0.x:+0.00;-0.00} right, {c.l0.z:+0.00;-0.00} forward, {c.l0.y:0.00} up; right {c.r0.x:+0.00;-0.00}, {c.r0.z:+0.00;-0.00}, {c.r0.y:0.00}");
                    Log($"  climb '{c.name}' {c.length:0.00} s{(c.loop ? $" loop, {c.rise:+0.00;-0.00} m a cycle" : "")}: ends {c.end.z:+0.00;-0.00} m forward, {c.end.x:+0.00;-0.00} m right, {c.end.y:0.00} m up, turned {c.endYaw:+0;-0} deg");
                }
            }
        }
        static void Gaits(MixSettings set)
        {
            Log("natural speed (playback 1) by gait and direction, m/s:");
            for (int g = 0; g < 4; g++) Log($"  {MixSettings.Gaits[g],-15} " + string.Join("  ", Enumerable.Range(0, 8).Select(d => $"{MixSettings.Dirs[d]} {set.Natural(g, d * 45f):0.00}")));
        }

        // ---------------- 3 controller ----------------
        static AvatarMask MakeMask()
        {
            var mask = new AvatarMask();
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++)
            {
                var p = (AvatarMaskBodyPart)i;
                mask.SetHumanoidBodyPartActive(p, p == AvatarMaskBodyPart.Body || p == AvatarMaskBodyPart.Head || p == AvatarMaskBodyPart.LeftArm || p == AvatarMaskBodyPart.RightArm || p == AvatarMaskBodyPart.LeftFingers || p == AvatarMaskBodyPart.RightFingers);
            }
            AssetDatabase.DeleteAsset(Mask); AssetDatabase.CreateAsset(mask, Mask); return mask;
        }

        // ANIM-FOOD-1: two layers under 'Hands (all fours)': one for the upper body, one for all of him; a state 'Act <kind>' for each clip 'act <kind>.fbx' there is. MixBody sets the time and the weight
        static readonly (string kind, string clip, bool whole, bool mirror)[] Acts = { ("Eat", "act eat", false, false), ("SetDown", "act set down", true, true), ("PickUp", "act pick up", true, true), ("Search", "act search low", true, false), ("SearchHigh", "act search high", true, false) }; // Mixamo's Drinking (left hand), Putting Down and Picking Up (right hand: mirrored), Opening A Lid, Rummaging
        static void ActLayers(AnimatorController ctl, AvatarMask mask, Dictionary<string, AnimationClip> clips)
        {
            for (int i = ctl.layers.Length - 1; i > 0; i--) if (ctl.layers[i].name == MixBody.ActUpper || ctl.layers[i].name == MixBody.ActWhole) ctl.RemoveLayer(i);
            int made = 0; foreach (bool whole in new[] { false, true })
            {
                ctl.AddLayer(whole ? MixBody.ActWhole : MixBody.ActUpper); var sm = ctl.layers[ctl.layers.Length - 1].stateMachine; sm.AddState("None");
                foreach (var a in Acts) if (a.whole == whole && clips.TryGetValue(a.clip, out var c)) { var st = sm.AddState("Act " + a.kind); st.motion = c; st.mirror = a.mirror; st.iKOnFeet = whole; made++; }
                var ls = ctl.layers.ToList(); var l = ls[ls.Count - 1]; l.avatarMask = whole ? null : mask; l.defaultWeight = 0f; l.blendingMode = AnimatorLayerBlendingMode.Override;
                int at = ls.FindIndex(x => x.name.StartsWith("Hands (all")); if (at >= 0) { ls.RemoveAt(ls.Count - 1); ls.Insert(at, l); } ctl.layers = ls.ToArray();
            }
            if (clips.ContainsKey(MixBody.ChopSideClip) && clips.ContainsKey(MixBody.ChopOverClip)) ChopLayers(ctl, clips, mask);
            Log($"controller: act layers with {made} of {Acts.Length} clips; layers: {string.Join(", ", ctl.layers.Select(l => l.name))}");
        }
        // AXE-MIX: the two cuts' layers under 'Hands (all fours)', on the controller there is (its other layers and its id stay): the upper body, and all of him. The states stand still: MixBody.ChopShow sets the moment
        public static void ChopLayersAndQuit()
        {
            int code = 0; try
            {
                var ctl = AssetDatabase.LoadAssetAtPath<AnimatorController>(Controller); var clips = ImportClips(ClipRig(), "act chop*.fbx"); var mask = AssetDatabase.LoadAssetAtPath<AvatarMask>(Mask);
                ChopLayers(ctl, clips, mask);
                EditorUtility.SetDirty(ctl); AssetDatabase.SaveAssets(); Debug.Log($"AXE-MIX controller layers: {string.Join(", ", ctl.layers.Select(l => l.name))}; clips {string.Join(", ", clips.Select(k => $"{k.Key} {k.Value.length:0.00} s"))}");
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code);
        }
        // the full rebuild calls it too (WALK-UNARMED-1: a rebuild without it lost the axe's cuts)
        static void ChopLayers(AnimatorController ctl, Dictionary<string, AnimationClip> clips, AvatarMask mask)
        {
            for (int i = ctl.layers.Length - 1; i > 0; i--) if (ctl.layers[i].name.StartsWith("Chop ")) ctl.RemoveLayer(i);
            foreach (var (lname, whole) in new[] { (MixBody.ChopUpper, false), (MixBody.ChopWhole, true), (MixBody.ChopSeamUpper, false), (MixBody.ChopSeamWhole, true) })
            {
                ctl.AddLayer(lname); var sm = ctl.layers[ctl.layers.Length - 1].stateMachine; sm.AddState("None");
                foreach (var (state, clip) in new[] { ("Chop Side", MixBody.ChopSideClip), ("Chop Over", MixBody.ChopOverClip) }) { var st = sm.AddState(state); st.motion = clips[clip]; st.speed = 0f; st.iKOnFeet = whole; }
                var ls = ctl.layers.ToList(); var l = ls[ls.Count - 1]; l.avatarMask = whole ? null : mask; l.defaultWeight = 0f; l.blendingMode = AnimatorLayerBlendingMode.Override;
                int at = ls.FindIndex(x => x.name.StartsWith("Hands (all")); if (at >= 0) { ls.RemoveAt(ls.Count - 1); ls.Insert(at, l); } ctl.layers = ls.ToArray();
            }
        }
        // AXE-MIX: what each candidate cut does, 30 times a second: the right hand in the body's frame (right, up, forward, m), its speed, the hands apart, the hips' height, the chest's lean forward
        public static void ChopProbeAndQuit()
        {
            int code = 0; try
            {
                var clips = ImportClips(ClipRig(), "act chop*.fbx"); var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefab)); var an = go.GetComponentInChildren<Animator>();
                Transform B(HumanBodyBones b) => an.GetBoneTransform(b); var root = an.transform; var sb = new StringBuilder();
                foreach (var kv in clips.OrderBy(k => k.Key))
                {
                    var c = kv.Value; sb.AppendLine($"CHOP {kv.Key}: {c.length:0.00} s"); Vector3 last = Vector3.zero;
                    for (float t = 0f; t <= c.length + 0.001f; t += 1f / 30f)
                    {
                        c.SampleAnimation(an.gameObject, Mathf.Min(t, c.length)); var h = root.InverseTransformPoint(B(HumanBodyBones.RightHand).position); var l = root.InverseTransformPoint(B(HumanBodyBones.LeftHand).position);
                        var hips = root.InverseTransformPoint(B(HumanBodyBones.Hips).position); var ch = B(HumanBodyBones.UpperChest) ?? B(HumanBodyBones.Chest); var up = root.InverseTransformDirection(ch.position - B(HumanBodyBones.Hips).position).normalized;
                        var fl = root.InverseTransformPoint(B(HumanBodyBones.LeftFoot).position); var fr = root.InverseTransformPoint(B(HumanBodyBones.RightFoot).position);
                        sb.AppendLine($"CHOP   {t:0.00} handR {h.x:+0.00;-0.00} {h.y:0.00} {h.z:+0.00;-0.00} speed {(t > 0f ? (h - last).magnitude * 30f : 0f):0.0} handL {l.x:+0.00;-0.00} {l.y:0.00} {l.z:+0.00;-0.00} apart {(h - l).magnitude:0.00} hips {hips.x:+0.00;-0.00} {hips.y:0.00} {hips.z:+0.00;-0.00} lean {Mathf.Asin(up.z) * Mathf.Rad2Deg:0} twist {Mathf.Atan2(B(HumanBodyBones.RightShoulder).position.z - B(HumanBodyBones.LeftShoulder).position.z, B(HumanBodyBones.RightShoulder).position.x - B(HumanBodyBones.LeftShoulder).position.x) * Mathf.Rad2Deg:0} footL {fl.x:+0.00;-0.00} {fl.y:0.00} {fl.z:+0.00;-0.00} footR {fr.x:+0.00;-0.00} {fr.y:0.00} {fr.z:+0.00;-0.00}"); last = h;
                    }
                }
                File.WriteAllText(Path.Combine(Path.GetTempPath(), "chop_probe.txt"), sb.ToString()); Debug.Log(sb.ToString());
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code);
        }
        // AXE-MIX: the bones of each candidate cut, 30 times a second, in the body's frame (right, up, forward), to draw and pick clips by eye. %TEMP%/chop_bones.txt
        public static void ChopSheetAndQuit()
        {
            int code = 0; try
            {
                var clips = ImportClips(ClipRig(), "act chop*.fbx"); var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefab)); var an = go.GetComponentInChildren<Animator>();
                var bones = new[] { HumanBodyBones.Head, HumanBodyBones.Neck, HumanBodyBones.Hips, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand,
                    HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.RightMiddleProximal, HumanBodyBones.LeftMiddleProximal, HumanBodyBones.RightIndexProximal, HumanBodyBones.RightLittleProximal, HumanBodyBones.LeftIndexProximal, HumanBodyBones.LeftLittleProximal, HumanBodyBones.Chest };
                var sb = new StringBuilder(); var inv = System.Globalization.CultureInfo.InvariantCulture;
                foreach (var kv in clips.OrderBy(k => k.Key))
                {
                    var c = kv.Value; sb.AppendLine($"CLIP {kv.Key}|{c.length.ToString("0.000", inv)}");
                    for (float t = 0f; t <= c.length + 0.001f; t += 1f / 30f)
                    {
                        c.SampleAnimation(an.gameObject, Mathf.Min(t, c.length)); sb.Append(t.ToString("0.000", inv));
                        foreach (var b in bones) { var tr = an.GetBoneTransform(b); var q = tr ? an.transform.InverseTransformPoint(tr.position) : Vector3.zero; sb.Append(' ').Append(q.x.ToString("0.000", inv)).Append(' ').Append(q.y.ToString("0.000", inv)).Append(' ').Append(q.z.ToString("0.000", inv)); }
                        foreach (var hb in new[] { HumanBodyBones.RightHand, HumanBodyBones.LeftHand }) { var tr = an.GetBoneTransform(hb); foreach (var ax in new[] { tr.right, tr.up, tr.forward }) { var q = an.transform.InverseTransformDirection(ax); sb.Append(' ').Append(q.x.ToString("0.000", inv)).Append(' ').Append(q.y.ToString("0.000", inv)).Append(' ').Append(q.z.ToString("0.000", inv)); } }
                        sb.AppendLine();
                    }
                }
                File.WriteAllText(Path.Combine(Path.GetTempPath(), "chop_bones.txt"), sb.ToString());
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code);
        }
        /// <summary>Only the two act layers, on the controller there is (its other layers and its id stay)</summary>
        public static void ActLayersAndQuit()
        {
            int code = 0; try
            {
                var ctl = AssetDatabase.LoadAssetAtPath<AnimatorController>(Controller); var clips = ImportClips(ClipRig(), "act *.fbx");
                ActLayers(ctl, AssetDatabase.LoadAssetAtPath<AvatarMask>(Mask), clips); EditorUtility.SetDirty(ctl); AssetDatabase.SaveAssets();
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code);
        }

        static AnimatorController MakeController(Dictionary<string, AnimationClip> clips, AvatarMask mask, Dictionary<string, AnimationClip> hands)
        {
            AssetDatabase.DeleteAsset(Controller);
            var ctl = AnimatorController.CreateAnimatorControllerAtPath(Controller);
            foreach (var p in new[] { "DirX", "DirY", "Gait", "Rate", "Aim", "Plain", "GripL", "GripR", "RollRate", "ClimbRate" }) ctl.AddParameter(p, AnimatorControllerParameterType.Float);
            var ps = ctl.parameters; foreach (var p in ps) if (p.name == "Rate" || p.name == "DirY" || p.name == "RollRate" || p.name == "ClimbRate") p.defaultFloat = 1f; ctl.parameters = ps;
            int missing = 0;
            AnimationClip C(string n) { if (clips.TryGetValue(n, out var c)) return c; missing++; Log("  controller: clip missing: " + n); return null; }

            AnimatorState Pair(string state, string a, string b)
            {
                var st = ctl.CreateBlendTreeInController(state, out var t, 0); t.blendType = BlendTreeType.Simple1D; t.blendParameter = "Aim"; t.useAutomaticThresholds = false;
                t.AddChild(C(a), 0f); t.AddChild(C(b), 1f); return st;
            }
            void Eight(BlendTree t, string gait)
            {
                t.blendType = BlendTreeType.SimpleDirectional2D; t.blendParameter = "DirX"; t.blendParameterY = "DirY";
                for (int d = 0; d < 8; d++) t.AddChild(C(gait + " " + MixSettings.Dirs[d]), MixSettings.DirPos(d));
            }
            // WALK-UNARMED-1: with the rifle on his back (Plain 1) he stands, walks and runs in the plain set. Each plain child starts its
            // stride where the rifle set's walk forward does (cycleOffset, from the left foot's swing), so a change of set keeps his feet in step
            bool plain = clips.ContainsKey("idle plain") && clips.ContainsKey("walk plain forward") && clips.ContainsKey("run plain forward");
            float Phase(AnimationClip c)
            {   // the part of the cycle where the left toe is highest over the right
                if (!c) return 0f; using (var sm2 = new Sampler())
                {
                    var tl = sm2.Anim.GetBoneTransform(HumanBodyBones.LeftToes); var tr = sm2.Anim.GetBoneTransform(HumanBodyBones.RightToes); float best = float.MinValue, at = 0f;
                    for (int i = 0; i < 120; i++) { sm2.Pose(c, c.length * i / 120f); float d = tl.position.y - tr.position.y; if (d > best) { best = d; at = i / 120f; } }
                    return at;
                }
            }
            void Four(BlendTree t, string gait)
            {
                t.blendType = BlendTreeType.SimpleDirectional2D; t.blendParameter = "DirX"; t.blendParameterY = "DirY"; float refP = Phase(C(gait + " forward"));
                for (int q = 0; q < 4; q++) t.AddChild(C(MixSettings.PlainName(gait == "walk" ? 0 : 1, q)), MixSettings.DirPos(q * 2));
                var ch = t.children; for (int q = 0; q < 4; q++) { float ph = Phase(ch[q].motion as AnimationClip); ch[q].cycleOffset = Mathf.Repeat(ph - refP, 1f); Log($"  plain {gait} {q}: {(ch[q].motion ? ch[q].motion.name : "MISSING")}: left foot's swing at {ph:0.00} of the cycle (rifle {gait} forward {refP:0.00}); starts {ch[q].cycleOffset:0.00} on"); } t.children = ch;
            }
            if (plain) using (var sq = new Sampler())
            {   // how square each clip stands by itself (no body code): the line through the shoulders and through the hips against the clip's own front, mean over the cycle
                Transform Bn(HumanBodyBones b) => sq.Anim.GetBoneTransform(b); Transform sl = Bn(HumanBodyBones.LeftUpperArm), sr = Bn(HumanBodyBones.RightUpperArm), pl2 = Bn(HumanBodyBones.LeftUpperLeg), pr2 = Bn(HumanBodyBones.RightUpperLeg);
                foreach (var n in new[] { "idle", "walk forward", "run forward", "idle plain", "walk plain forward", "run plain forward", "walk plain right", "walk plain left", "walk plain backward", "run plain backward", "run plain left", "run plain right" })
                {
                    if (!clips.TryGetValue(n, out var c)) continue; float a1 = 0f, b1 = 0f;
                    for (int i = 0; i < 60; i++) { sq.Pose(c, c.length * i / 60f); Vector3 u = sr.position - sl.position, w = pr2.position - pl2.position; u.y = 0f; w.y = 0f; a1 += Vector3.SignedAngle(Vector3.right, u, Vector3.up); b1 += Vector3.SignedAngle(Vector3.right, w, Vector3.up); }
                    Log($"  square check, the clip alone: {n,-20} shoulders {a1 / 60f:+0.0;-0.0} deg to the right, hips {b1 / 60f:+0.0;-0.0}");
                }
            }
            if (plain)
            {
                ctl.CreateBlendTreeInController("Idle", out var it, 0); it.blendType = BlendTreeType.Simple1D; it.blendParameter = "Plain"; it.useAutomaticThresholds = false; // the first state is the default
                var ir = it.CreateBlendTreeChild(0f); ir.name = "idle rifle"; ir.blendType = BlendTreeType.Simple1D; ir.blendParameter = "Aim"; ir.useAutomaticThresholds = false; ir.AddChild(C("idle"), 0f); ir.AddChild(C("idle aiming"), 1f);
                it.AddChild(C("idle plain"), 1f);
            }
            else Pair("Idle", "idle", "idle aiming"); // the first state is the default
            var move = ctl.CreateBlendTreeInController("Move", out var top, 0); BlendTree gaits = top;
            if (plain) { top.blendType = BlendTreeType.Simple1D; top.blendParameter = "Plain"; top.useAutomaticThresholds = false; gaits = top.CreateBlendTreeChild(0f); gaits.name = "rifle"; }
            gaits.blendType = BlendTreeType.Simple1D; gaits.blendParameter = "Gait"; gaits.useAutomaticThresholds = false;
            for (int g = 0; g < 3; g++) { var t = gaits.CreateBlendTreeChild(g); t.name = MixSettings.Gaits[g] + " 8-way"; Eight(t, MixSettings.Gaits[g]); }
            if (plain)
            {
                var pg = top.CreateBlendTreeChild(1f); pg.name = "plain"; pg.blendType = BlendTreeType.Simple1D; pg.blendParameter = "Gait"; pg.useAutomaticThresholds = false;
                for (int g = 0; g < 2; g++) { var t = pg.CreateBlendTreeChild(g); t.name = MixSettings.Gaits[g] + " plain 4-way"; Four(t, MixSettings.Gaits[g]); }
                { var t = pg.CreateBlendTreeChild(2f); t.name = "sprint 8-way (the rifle set: the plain set has no sprint)"; Eight(t, "sprint"); }
            }
            move.speedParameter = "Rate"; move.speedParameterActive = true;
            Pair("CrouchIdle", "idle crouching", "idle crouching aiming");
            var cmove = ctl.CreateBlendTreeInController("CrouchMove", out var ct, 0); Eight(ct, "walk crouching"); cmove.speedParameter = "Rate"; cmove.speedParameterActive = true;
            var sm = ctl.layers[0].stateMachine;
            void One(string state, string clip) { var st = sm.AddState(state); st.motion = C(clip); }
            void TurnPair(string state, string rifle, string bare)
            {
                if (!plain || !clips.ContainsKey(bare)) { One(state, rifle); return; }
                ctl.CreateBlendTreeInController(state, out var t, 0); t.blendType = BlendTreeType.Simple1D; t.blendParameter = "Plain"; t.useAutomaticThresholds = false; t.AddChild(C(rifle), 0f); t.AddChild(C(bare), 1f);
            }
            TurnPair("Turn L", "turn 90 left", "turn plain left"); TurnPair("Turn R", "turn 90 right", "turn plain right"); One("CrouchTurn L", "crouching turn 90 left"); One("CrouchTurn R", "crouching turn 90 right");
            // ANIM-1d: the rolls (the game's dive). Roll R is Roll Left mirrored. Their speed is RollRate.
            void RollState(string state, string clip, bool mirror) { var st = sm.AddState(state); st.motion = C(clip); st.mirror = mirror; st.speedParameter = "RollRate"; st.speedParameterActive = true; }
            RollState("Roll F1", "roll dive", false); RollState("Roll F2", "roll running dive", false); RollState("Roll F3", "roll stand", false); RollState("Roll F4", "roll sprint", false);
            RollState("Roll L", "roll left", false); RollState("Roll R", "roll left", true);
            foreach (var cn in clips.Keys.Where(Climb).OrderBy(x => x)) { var st = sm.AddState("C:" + cn); st.motion = C(cn); st.speedParameter = "ClimbRate"; st.speedParameterActive = true; } // ANIM-1j: slowed through a change of clip // ANIM-1e: the climbs, their path in the pose
            One("JumpUp", "jump up"); One("Fall", "jump loop"); One("Land", "jump down");
            string[] deaths = { "death from the front", "death from the back", "death from right", "death from front headshot", "death from back headshot", "death crouching headshot front" };
            for (int i = 0; i < deaths.Length; i++) One("Death " + i, deaths[i]);

            foreach (var cs in ctl.layers[0].stateMachine.states) cs.state.iKOnFeet = !(cs.state.name == "C:climb drop to freehang" || cs.state.name == "C:climb freehang drop" || cs.state.name == "C:climb braced drop turned"); /* 2c: his feet hang in the air in these three, and the animator's foot goals threw a toe 22 cm in the first frame of the change of clip */ // Humanoid Foot IK: the feet go where the clip's own feet went (takes out the retarget's drift)
            ctl.AddLayer("Aim (upper body)");
            var layers = ctl.layers; layers[1].avatarMask = mask; layers[1].defaultWeight = 0f; layers[1].blendingMode = AnimatorLayerBlendingMode.Override; ctl.layers = layers;
            var sm1 = ctl.layers[1].stateMachine;
            sm1.AddState("Aim").motion = C("idle aiming"); sm1.AddState("CrouchAim").motion = C("idle crouching aiming");
            // layers 3 and 4: the fingers only, one hand each: Art's relaxed pose (0) to the grip (1). The rifle clips barely curl the
            // fingers, so these override them. MixBody sets GripL / GripR and the layers' weight.
            int handLayers = 0;
            void Hand(string layer, string par, string relaxed, string grip, AvatarMask m)
            {
                if (!hands.TryGetValue(relaxed, out var a) || !hands.TryGetValue(grip, out var b)) { Log($"  controller: hand poses missing for {layer}: {relaxed}, {grip}"); return; }
                ctl.AddLayer(layer); int li = ctl.layers.Length - 1;
                var ls = ctl.layers; ls[li].avatarMask = m; ls[li].defaultWeight = 1f; ls[li].blendingMode = AnimatorLayerBlendingMode.Override; ctl.layers = ls;
                var t = new BlendTree { name = layer, blendType = BlendTreeType.Simple1D, blendParameter = par, useAutomaticThresholds = false, hideFlags = HideFlags.HideInHierarchy };
                AssetDatabase.AddObjectToAsset(t, ctl); t.AddChild(a, 0f); t.AddChild(b, 1f);
                ctl.layers[li].stateMachine.AddState("Hand").motion = t; handLayers++;
            }
            Hand("Hand L (fingers)", "GripL", "Hand_relaxed_L", "Grip_L_cup", HandMask(MaskL, true));
            Hand("Hand R (fingers)", "GripR", "Hand_relaxed_R", "Grip_R_pistolgrip", HandMask(MaskR, false));
            Log($"controller: {handLayers} hand layers (fingers and thumb of one hand each: relaxed .. grip)");
            // ANIM-2: the hands-on-the-ground state: its own whole-body layer over the others (MixBody sets its weight by the slope): crawl back (-1) .. crawl (0) .. crawl run (1) by HandsDir, rate HandsRate
            if (clips.ContainsKey("crawl run") && clips.ContainsKey("crawl") && clips.ContainsKey("crawl back"))
            {
                ctl.AddParameter("HandsDir", AnimatorControllerParameterType.Float); ctl.AddParameter("HandsRate", AnimatorControllerParameterType.Float);
                ctl.AddLayer("Hands (all fours)"); int li = ctl.layers.Length - 1; var ls = ctl.layers; ls[li].defaultWeight = 0f; ls[li].blendingMode = AnimatorLayerBlendingMode.Override; ctl.layers = ls;
                var t = new BlendTree { name = "Hands", blendType = BlendTreeType.Simple1D, blendParameter = "HandsDir", useAutomaticThresholds = false, hideFlags = HideFlags.HideInHierarchy };
                AssetDatabase.AddObjectToAsset(t, ctl); t.AddChild(C("crawl back"), -1f); t.AddChild(C("crawl"), 0f); t.AddChild(C("crawl run"), 1f);
                var st = ctl.layers[li].stateMachine.AddState("Hands"); st.motion = t; st.speedParameter = "HandsRate"; st.speedParameterActive = true; st.iKOnFeet = true;
                Log("controller: hands layer (all fours): crawl back .. crawl .. crawl run");
            }
            else Log("controller: NO hands layer: the crawl clips are not in the set (crawl run, crawl, crawl back)");
            ActLayers(ctl, mask, clips);
            EditorUtility.SetDirty(ctl); AssetDatabase.SaveAssets();
            Log($"controller: {Controller}: base layer {ctl.layers[0].stateMachine.states.Length} states (Idle, Move = walk/run/sprint 8-way by Gait, CrouchIdle, CrouchMove 8-way, 4 turns, JumpUp/Fall/Land, 6 deaths), layer 2 upper-body aim; {missing} clips missing; used {clips.Count - 0} clips");
            return ctl;
        }

        // ---------------- 4 prefab, rifle fit ----------------
        static GameObject MakePrefab(AnimatorController ctl)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(BodyFbx); var grey = AssetDatabase.LoadAssetAtPath<Material>(Grey);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(model); inst.name = "Mannequin_v03";
            var an = inst.GetComponent<Animator>(); an.runtimeAnimatorController = ctl; an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
            {
                if (grey) r.sharedMaterials = Enumerable.Repeat(grey, r.sharedMaterials.Length).ToArray();
                if (r is SkinnedMeshRenderer sk) sk.updateWhenOffscreen = true;
            }
            var prefab = PrefabUtility.SaveAsPrefabAsset(inst, Prefab); Object.DestroyImmediate(inst);
            Log($"prefab: {Prefab} (a variant of the FBX: the 15 zone meshes are its children; a garment hides a zone by turning its renderer off), grey material {(grey ? "on" : "MISSING")}");
            return prefab;
        }

        static Vector3 Palm(Animator a, bool left)
        {
            var hand = a.GetBoneTransform(left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
            Transform f = null;
            foreach (var b in left ? new[] { HumanBodyBones.LeftMiddleProximal, HumanBodyBones.LeftIndexProximal, HumanBodyBones.LeftRingProximal } : new[] { HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightIndexProximal, HumanBodyBones.RightRingProximal })
                if ((f = a.GetBoneTransform(b)) != null) break;
            if (!f) foreach (Transform ch in hand) if (!ch.name.ToLower().Contains("thumb")) { f = ch; break; }
            return f ? Vector3.Lerp(hand.position, f.position, 0.75f) : hand.position;
        }

        // the rifle's place, from the aiming pose: its line runs from the right palm to the left palm; up is the body's up
        // One hand's closed shape in the hand bone's own frame, from Art's grip pose: the middle of the hollow the fingers close round,
        // the axis they curl about, and the way from the hollow to the palm.
        static bool Hollow(Sampler s, AnimationClip grip, bool left, out Vector3 mid, out Vector3 axis, out Vector3 toPalm)
        {
            mid = axis = toPalm = Vector3.zero; if (!grip) return false;
            s.Pose(grip, 0f);
            var hand = s.Anim.GetBoneTransform(left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
            var b1 = s.Anim.GetBoneTransform(left ? HumanBodyBones.LeftIndexProximal : HumanBodyBones.RightIndexProximal); var b2 = s.Anim.GetBoneTransform(left ? HumanBodyBones.LeftIndexIntermediate : HumanBodyBones.RightIndexIntermediate); var b3 = s.Anim.GetBoneTransform(left ? HumanBodyBones.LeftIndexDistal : HumanBodyBones.RightIndexDistal);
            if (!hand || !b1 || !b2 || !b3) return false;
            Vector3 P(Vector3 w) => hand.InverseTransformPoint(w);
            Vector3 p1 = P(b1.position), p2 = P(b2.position), p3 = P(b3.position), p4 = b3.childCount > 0 ? P(b3.GetChild(0).position) : p3 + (p3 - p2) * 0.7f, q = p1 * 0.4f;
            mid = (q * 2f + p1 + p2 + p3 + p4) / 6f; axis = Vector3.Cross(p2 - p1, p3 - p2).normalized;
            toPalm = Vector3.ProjectOnPlane(q - mid, axis).normalized;
            return axis.sqrMagnitude > 0.5f && toPalm.sqrMagnitude > 0.5f;
        }
        public static readonly Vector3 GripBox = new Vector3(0f, -0.03f, -0.035f), ForeEnd = new Vector3(0f, 0.05f, 0.29f); // MixBody.BuildRifle's grip and handguard centres

        static void Calibrate(MixSettings set, Dictionary<string, AnimationClip> clips, Dictionary<string, AnimationClip> hands)
        {
            if (!clips.TryGetValue("idle aiming", out var aim)) { Log("rifle: no 'idle aiming' clip to measure from"); return; }
            using (var s = new Sampler())
            {
                s.Pose(aim, 0f);
                var hr = s.Anim.GetBoneTransform(HumanBodyBones.RightHand); var hl = s.Anim.GetBoneTransform(HumanBodyBones.LeftHand);
                Vector3 pr = Palm(s.Anim, false), pl = Palm(s.Anim, true); var axis = (pl - pr).normalized;
                var rot = Quaternion.LookRotation(axis, Vector3.up);
                set.gripPos = hr.InverseTransformPoint(pr); set.gripRot = Quaternion.Inverse(hr.rotation) * rot;
                set.leftPos = Quaternion.Inverse(rot) * (hl.position - pr); set.leftRot = Quaternion.Inverse(rot) * hl.rotation;
                set.aimYawFix = -Mathf.Atan2(axis.x, axis.z) * Mathf.Rad2Deg; // the aiming pose stands bladed: the spine turns the rifle's line onto the aim
                var head = s.Anim.GetBoneTransform(HumanBodyBones.Head);
                // ---- the fit to Art's grip poses (the poses are not changed; the rifle and the left wrist's place are) ----
                float k = set.rifleLength / 0.9f; Vector3 fwd = rot * Vector3.forward, up = rot * Vector3.up;
                Quaternion hrRot = hr.rotation, hlRot = hl.rotation; Vector3 hrPos = hr.position, hlPos = hl.position, origin = pr;
                hands.TryGetValue("Grip_R_pistolgrip", out var gr); hands.TryGetValue("Grip_L_cup", out var gl);
                if (Hollow(s, gr, false, out var midR, out var axR, out _))
                {
                    // right: the rifle keeps its line (palm to palm) and its roll; it moves so the pistol grip stands in the closed fist
                    origin = hrPos + hrRot * midR - rot * (GripBox * k); float off = Vector3.Distance(origin, pr);
                    hr.SetPositionAndRotation(hrPos, hrRot); set.gripPos = Quaternion.Inverse(hrRot) * (origin - hrPos);
                    float tilt = Vector3.Angle(hrRot * axR, up); if (tilt > 90f) tilt = 180f - tilt;
                    Log($"rifle fit, right: the rifle moved {off * 100f:0.0} cm so the pistol grip stands in the closed fist; the fingers' curl axis is {tilt:0} deg off the rifle's upright (the grip box leans 18)");
                }
                if (Hollow(s, gl, true, out var midL, out var axL, out var palmL))
                {
                    // left: the wrist's place and turn are made so the fore-end lies in the cupped hand: the curl axis along the barrel,
                    // the palm under it; along the barrel it stays where the clip had the hand
                    float z = Mathf.Clamp(Vector3.Dot(hlPos + hlRot * midL - origin, fwd), (ForeEnd.z - 0.07f) * k, (ForeEnd.z + 0.07f) * k);
                    var fore = origin + up * (ForeEnd.y * k) + fwd * z;
                    Quaternion best = hlRot; float bestA = 999f;
                    foreach (float sign in new[] { 1f, -1f })
                    {
                        var r = Quaternion.LookRotation(fwd * sign, -up) * Quaternion.Inverse(Quaternion.LookRotation(axL, palmL));
                        float a = Quaternion.Angle(r, hlRot); if (a < bestA) { bestA = a; best = r; }
                    }
                    var wrist = fore - best * midL;
                    Log($"rifle fit, left: the wrist's place moved {Vector3.Distance(wrist, hlPos) * 100f:0.0} cm and turned {bestA:0} deg from the clip's own hand, so the fore-end lies in the cupped fingers, {z * 100f:0} cm ahead of the grip hand");
                    set.leftPos = Quaternion.Inverse(rot) * (wrist - origin); set.leftRot = Quaternion.Inverse(rot) * best;
                }
                else { set.leftPos = Quaternion.Inverse(rot) * (hlPos - origin); }
                // not aiming: where the rifle points in the idle (at the ready) pose; the spine takes a share of it out
                if (clips.TryGetValue("idle", out var idle))
                {
                    s.Pose(idle, 0f); var rf = hr.rotation * set.gripRot * Vector3.forward; float yaw = Mathf.Atan2(rf.x, rf.z) * Mathf.Rad2Deg;
                    set.restYawFix = Mathf.Clamp(-yaw, -35f, 35f);
                    Log($"rifle at the ready ('idle'): points {yaw:+0;-0;0} deg from the body's front, {Mathf.Asin(Mathf.Clamp(rf.y, -1f, 1f)) * Mathf.Rad2Deg:+0;-0;0} deg up; the spine takes out {set.restYawShare * 100f:0}% of {(-set.restYawFix):+0;-0;0}");
                }
                // Art's thumb joints, read from the pose files' own bones (each file rests in its pose)
                Quaternion[] Thumb(string file, bool left)
                {
                    var go = AssetDatabase.LoadAssetAtPath<GameObject>(HandDir + file + ".fbx"); if (!go) return new Quaternion[0];
                    var all = go.GetComponentsInChildren<Transform>(true); var res = new Quaternion[3];
                    for (int i = 0; i < 3; i++) { var t = all.FirstOrDefault(x => x.name == $"mixamorig:{(left ? "Left" : "Right")}HandThumb{i + 1}"); if (!t) return new Quaternion[0]; res[i] = t.localRotation; }
                    return res;
                }
                set.thumbGripL = Thumb("Grip_L_cup", true); set.thumbRelaxL = Thumb("Hand_relaxed_L", true); set.thumbGripR = Thumb("Grip_R_pistolgrip", false); set.thumbRelaxR = Thumb("Hand_relaxed_R", false);
                Log($"thumbs: Art's joint turns read from the pose files: L {set.thumbGripL.Length}/{set.thumbRelaxL.Length}, R {set.thumbGripR.Length}/{set.thumbRelaxR.Length} (3 each = found)");
                Log($"rifle: from 'idle aiming': palms {Vector3.Distance(pr, pl):0.00} m apart; the line points {Mathf.Atan2(axis.x, axis.z) * Mathf.Rad2Deg:+0;-0;0} deg from the body's front, {Mathf.Asin(axis.y) * Mathf.Rad2Deg:+0;-0;0} deg up; right palm {pr.y:0.00} m high, head {head.position.y:0.00} m; right-hand bone scale {hr.lossyScale.x:0.###}");
            }
        }
    }
}
