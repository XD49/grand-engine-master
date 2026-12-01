using UnityEditor;
using UnityEngine;
const string D = "Assets/_Game/Art/Shaders/Frost";
foreach (var f in new[] { "T_WarmGround_v01.png", "T_FrostCrust_v01.png", "T_FrostNoise_v01.png", "Heat.hlsl", "FrostGround.shader", "M_FrostGround_v01.mat" })
    AssetDatabase.ImportAsset(D + "/" + f, ImportAssetOptions.ForceSynchronousImport);
var sh = AssetDatabase.LoadAssetAtPath<Shader>(D + "/FrostGround.shader");
var mat = AssetDatabase.LoadAssetAtPath<Material>(D + "/M_FrostGround_v01.mat");
var sb = new System.Text.StringBuilder();
sb.AppendLine("shader " + (sh ? sh.name : "NULL") + " supported " + (sh && sh.isSupported) + " err " + (sh && ShaderUtil.ShaderHasError(sh)));
if (sh) foreach (var m in ShaderUtil.GetShaderMessages(sh)) sb.AppendLine(m.severity + " " + m.message + " line " + m.line + " " + m.file);
sb.AppendLine("mat " + (mat ? mat.shader.name + " warm " + mat.GetTexture("_WarmTex") : "NULL"));
return sb.ToString();
