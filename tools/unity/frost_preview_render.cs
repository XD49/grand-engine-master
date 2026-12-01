using UnityEditor;
using UnityEngine;
var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Art/Shaders/Frost/M_FrostGround_v01.mat");
const float Y = -5000f;
var plane = GameObject.CreatePrimitive(PrimitiveType.Plane); plane.hideFlags = HideFlags.HideAndDontSave;
Object.DestroyImmediate(plane.GetComponent<Collider>());
plane.transform.position = new Vector3(0, Y, 0); plane.transform.localScale = new Vector3(24, 1, 24);
plane.layer = 0; plane.GetComponent<Renderer>().sharedMaterial = mat;
var eng = GameObject.CreatePrimitive(PrimitiveType.Cube); eng.hideFlags = HideFlags.HideAndDontSave; eng.layer = 0;
eng.transform.position = new Vector3(0, Y + 4, 0); eng.transform.localScale = new Vector3(47, 8, 47);
var cgo = new GameObject("FrostPrevCam") { hideFlags = HideFlags.HideAndDontSave }; var cam = cgo.AddComponent<Camera>();
cam.cullingMask = 1; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.2f, 0.2f, 0.22f);
cam.farClipPlane = 2000; var rt = new RenderTexture(900, 900, 24); cam.targetTexture = rt;
string outDir = @"C:\Users\User\AppData\Local\Temp\claude\8e4063593a6fe97b\9d623275-5f44-4a76-a5a1-2fb5e4a54ee9\scratchpad\";
void Shot(string name, Vector4 R, float warmth, float build, bool top)
{
    Shader.SetGlobalVector("_HeatR", R); Shader.SetGlobalVector("_HeatCentre", Vector4.zero);
    Shader.SetGlobalFloat("_HeatWarmth", warmth); Shader.SetGlobalFloat("_HeatBuild", build);
    if (top) { cam.orthographic = true; cam.orthographicSize = 100; cam.transform.SetPositionAndRotation(new Vector3(0, Y + 300, -10), Quaternion.Euler(90, 0, 0)); }
    else { cam.orthographic = false; cam.fieldOfView = 40; cam.transform.position = new Vector3(8, Y + 22, -30); cam.transform.LookAt(new Vector3(0, Y, -70)); }
    cam.Render(); RenderTexture.active = rt; var t = new Texture2D(900, 900, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 900, 900), 0, 0); t.Apply();
    System.IO.File.WriteAllBytes(outDir + name + ".png", t.EncodeToPNG()); RenderTexture.active = null; Object.DestroyImmediate(t);
}
try
{
    Shot("fg_s0_top", new Vector4(0, 0, 50, 0), 0, 0, true);
    Shot("fg_s2_SE_build_top", new Vector4(0, 80, 80, 0), 0, 1, true);
    Shot("fg_s4_warm_top", new Vector4(0, 0, 110, 0), 1, 0, true);
    Shot("fg_s0_eye", new Vector4(0, 0, 50, 0), 0, 0, false);
    Shot("fg_s0_eye_build", new Vector4(0, 0, 50, 0), 0, 1, false);
}
finally
{
    Shader.SetGlobalVector("_HeatR", Vector4.zero); Shader.SetGlobalFloat("_HeatBuild", 0); Shader.SetGlobalFloat("_HeatWarmth", 0);
    cam.targetTexture = null; Object.DestroyImmediate(rt); Object.DestroyImmediate(cgo); Object.DestroyImmediate(plane); Object.DestroyImmediate(eng);
}
return "ok";
