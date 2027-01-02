using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GE.Survival.Loop.EditorTools
{
    // BUILD-1: a build leaves out every shader no asset points at, and every keyword set no material in it uses. The game makes most of its
    // materials in code (Shader.Find, then EnableKeyword), so both were lost: 4,963 exceptions in half a minute (reports/watchbeam/build-1).
    // The list is a folder of materials, Loop/Resources/BuildKeep: a Resources folder always goes into a build, and each material carries one
    // shader with one keyword set the code uses. NOT "Always Included Shaders": that keeps every keyword set there is, for URP Lit a huge number.
    // Shaders that already lie in a Resources folder keep themselves and stand in no row here.
    // look.asset beside them: URP builds only the picture effects some volume profile in the project uses, and the game makes its own in code
    // (Core/SurvivalLook.cs). Bloom at normal quality stood in no profile, so a build had no bloom and said nothing.
    // A new shader name or keyword in the game's code without a row stops the build with its name.
    public sealed class BuildKeep : IPreprocessBuildWithReport
    {
        const string Dir = "Assets/_Survival/Loop/Resources/BuildKeep";
        const string Lit = "Universal Render Pipeline/Lit", Unlit = "Universal Render Pipeline/Unlit", PUnlit = "Universal Render Pipeline/Particles/Unlit", PSimple = "Universal Render Pipeline/Particles/Simple Lit";
        const string See = "_SURFACE_TYPE_TRANSPARENT", Clip = "_ALPHATEST_ON", Glow = "_EMISSION";
        public static readonly (string file, string shader, string[] keys, bool instanced)[] Rows =
        {
            ("lit", Lit, new string[0], false), ("lit_many", Lit, new string[0], true),
            ("lit_glow", Lit, new[] { Glow }, false), ("lit_glow_many", Lit, new[] { Glow }, true), // the wood, the boulders, the machines
            ("lit_see", Lit, new[] { See }, false), ("lit_clip", Lit, new[] { Clip }, false),
            ("unlit", Unlit, new string[0], false), ("unlit_see", Unlit, new[] { See }, false), ("unlit_clip", Unlit, new[] { Clip }, false),
            ("puff", PUnlit, new string[0], false), ("puff_see", PUnlit, new[] { See }, false), ("puff_dark", PUnlit, new[] { See, "_ALPHAMODULATE_ON" }, false),
            ("flake_see", PSimple, new[] { See, "_FADING_ON" }, false), ("steam_see", PSimple, new[] { See }, false), // the snow; the supply box's steam
            ("veil", "GE/ParticleVeil", new string[0], false), ("veil_see", "GE/ParticleVeil", new[] { See }, false),
            ("ghost", "GE/Survival/Ghost", new string[0], false),
            ("glow_ring", "GE/SwarmGlowRing", new string[0], true), // the enemies' blue ring: drawn instanced by a material made in code
            ("wall_plate", "GE/Survival/WallPlate", new string[0], false), // JOINT-16: the hull's skins (CrashPieces.MatFor); no keyword of its own, _UseUV is a float
            ("ground", "GE/Survival/GroundVertexLit", new string[0], false), // the ground (ForestLook.cs names it; SurvivalGround.mat holds it too, not instanced)
            ("forest_ground", "GE/Survival/Look/ForestGround", new[] { "_GES_LIGHT" }, false), // SnowLook.cs sets _GES_LIGHT for all; only this shader reads it (multi_compile_fragment: on and off both built)
            ("sprite", "Sprites/Default", new string[0], false), ("lines", "Hidden/Internal-Colored", new string[0], false),
        };

        [MenuItem("GE/Build/Make the shader list again")]
        public static void Make()
        {
            Directory.CreateDirectory(Dir); AssetDatabase.Refresh();
            foreach (var (file, shader, keys, instanced) in Rows)
            {
                var sh = Shader.Find(shader); if (!sh) { Debug.LogError("BUILDKEEP no shader " + shader); continue; }
                string path = $"{Dir}/{file}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path); bool born = !m; if (born) m = new Material(sh); m.shader = sh;
                // the properties go with the keywords, or the importer takes the keywords off again
                void F(string p, float v) { if (m.HasProperty(p)) m.SetFloat(p, v); }
                F("_Surface", keys.Contains(See) ? 1f : 0f); F("_BlendModePreserveSpecular", 0f); F("_AlphaClip", keys.Contains(Clip) ? 1f : 0f); F("_Blend", keys.Contains("_ALPHAMODULATE_ON") ? 3f : 0f); F("_CameraFadingEnabled", keys.Contains("_FADING_ON") ? 1f : 0f);
                if (keys.Contains(Glow)) { m.SetColor("_EmissionColor", Color.white); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; } else m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
                m.shaderKeywords = keys; m.enableInstancing = instanced; if (born) AssetDatabase.CreateAsset(m, path); else EditorUtility.SetDirty(m);
            }
            if (!AssetDatabase.LoadAssetAtPath<VolumeProfile>(Look))
            {
                var p = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(p, Look); var b = p.Add<Bloom>(true); b.highQualityFiltering.Override(false); b.intensity.Override(0.2f); var t = p.Add<Tonemapping>(true); t.mode.Override(TonemappingMode.ACES);
                foreach (var c in p.components) { c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy; AssetDatabase.AddObjectToAsset(c, p); } EditorUtility.SetDirty(p);
            }
            AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        }
        const string Look = Dir + "/look.asset";

        /// <summary>what a build would lose; empty = nothing</summary>
        public static List<string> Missing()
        {
            var bad = new List<string>(); var inRes = new HashSet<string>(); var kept = new HashSet<string>(); var keptKeys = new HashSet<string>();
            foreach (var g in AssetDatabase.FindAssets("t:Shader", new[] { "Assets" })) { var p = AssetDatabase.GUIDToAssetPath(g); var s = AssetDatabase.LoadAssetAtPath<Shader>(p); if (s && p.Contains("/Resources/")) inRes.Add(s.name); }
            foreach (var (file, shader, keys, instanced) in Rows)
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>($"{Dir}/{file}.mat"); if (!m) { bad.Add($"{Dir}/{file}.mat is not there (GE > Build > Make the shader list again)"); continue; }
                if (m.shader.name != shader || m.enableInstancing != instanced || !new HashSet<string>(m.enabledKeywords.Select(k => k.name)).SetEquals(keys)) bad.Add($"{file}.mat carries {m.shader.name} [{string.Join(" ", m.enabledKeywords.Select(k => k.name))}], instanced {m.enableInstancing}: not its row");
                kept.Add(shader); foreach (var k in keys) keptKeys.Add(k);
            }
            var look = AssetDatabase.LoadAssetAtPath<VolumeProfile>(Look); if (!look || !look.TryGet<Bloom>(out var lb) || lb.highQualityFiltering.value || !look.TryGet<Tonemapping>(out var lt)) bad.Add(Look + " does not carry the game's bloom and tone curve");
            foreach (var f in Directory.GetFiles("Assets/_Survival", "*.cs", SearchOption.AllDirectories))
            {
                var q = f.Replace('\\', '/'); if (q.Contains("/Editor/") || q.Contains("/Tests/") || q.Contains("/BuildWalk/")) continue; var text = File.ReadAllText(f);
                // every shader name in quotes, not only those straight inside Shader.Find: some are handed over in a variable
                foreach (Match m in Regex.Matches(text, "\"((?:Universal Render Pipeline|GE|Hidden|Sprites|Particles|Unlit|Legacy Shaders)/[^\"{}]+)\"|Shader\\.Find\\(\\s*\"([^\"]+)\""))
                {
                    var n = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value; if (!Shader.Find(n)) continue; // a menu's name or the like, not a shader
                    if (!inRes.Contains(n) && !kept.Contains(n)) bad.Add($"the shader '{n}' ({q}) has no row");
                }
                foreach (Match m in Regex.Matches(text, "EnableKeyword\\(\\s*\"([^\"]+)\"")) { var k = m.Groups[1].Value; if (!k.StartsWith("WB_") && !keptKeys.Contains(k)) bad.Add($"the keyword '{k}' ({q}) is in no row"); } // WB_: my own beam shader builds all of its sets
            }
            var ed = SleeperStart.Switches.Select(s => s.type + "." + s.field); var bl = BuildStart.Switches.Select(s => s.type + "." + s.field); foreach (var x in ed.Except(bl)) bad.Add($"the switch {x} is thrown by the editor's Play and not by a build (Loop/BuildStart.cs)");
            return bad.Distinct().ToList();
        }
        public int callbackOrder => 0;
        public void OnPreprocessBuild(BuildReport r) { if (Environment.GetEnvironmentVariable("GE_BUILD_OLD") == "1") return; var bad = Missing(); if (bad.Count > 0) throw new BuildFailedException("BUILDKEEP: this build would lose\n  " + string.Join("\n  ", bad)); Debug.Log($"BUILDKEEP: every shader asked for by name is kept ({Rows.Length} rows)"); }

        public static void MakeAndQuit()
        {
            Make(); var bad = Missing(); foreach (var b in bad) Debug.Log("BUILDKEEP missing: " + b);
            Debug.Log($"BUILDKEEP {bad.Count} missing; wood variants {UnityEditor.Rendering.EditorGraphicsSettings.batchRendererGroupShaderStrippingMode}"); EditorApplication.Exit(bad.Count == 0 ? 0 : 1);
        }

        /// <summary>The game as a player gets it: the project's own scene list, not a development build. Env GE_BUILD_OUT = the exe;
        /// GE_BUILD_DEFINE = one more define (GE_BUILDWALK: the walking tester inside); GE_BUILD_STRICT = 1: a missing keyword set is an error in the log</summary>
        public static void Build()
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(); var def = Environment.GetEnvironmentVariable("GE_BUILD_DEFINE"); bool strict0 = PlayerSettings.strictShaderVariantMatching;
            var o = new BuildPlayerOptions { scenes = scenes, locationPathName = Environment.GetEnvironmentVariable("GE_BUILD_OUT"), target = BuildTarget.StandaloneWindows64, targetGroup = BuildTargetGroup.Standalone, options = BuildOptions.None, extraScriptingDefines = string.IsNullOrEmpty(def) ? new string[0] : new[] { def } };
            BuildReport r; try { if (Environment.GetEnvironmentVariable("GE_BUILD_STRICT") == "1") PlayerSettings.strictShaderVariantMatching = true; r = BuildPipeline.BuildPlayer(o); } finally { PlayerSettings.strictShaderVariantMatching = strict0; AssetDatabase.SaveAssets(); }
            Debug.Log($"BUILDGAME {r.summary.result}, {r.summary.totalErrors} errors, {r.summary.totalSize / 1048576} MB, {r.summary.totalTime.TotalSeconds:0} s, scenes: {string.Join(", ", scenes)}, define '{def}'"); EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
