using System.Collections.Generic;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.FireScene.Tests
{
    // ROOF-FLAKES-1: no flake is drawn under a roof; with the map off the picture is the old one
    public sealed class RoofFlakesTests
    {
        readonly List<Object> made = new List<Object>(); RoofMap map;
        [TearDown] public void Away() { map?.Close(); map = null; Shader.SetGlobalVector("_GE_RoofM", Vector4.zero); foreach (var g in made) if (g) Object.DestroyImmediate(g); made.Clear(); Physics.SyncTransforms(); }
        GameObject Slab(Vector3 at, Vector3 size, bool body = false) { var g = new GameObject("slab"); made.Add(g); g.AddComponent<BoxCollider>().size = size; if (body) g.AddComponent<Rigidbody>().isKinematic = true; g.transform.position = at; Physics.SyncTransforms(); return g; }
        static GroundData Flat() { var g = new GroundData(Vector2.zero, 201, 201, 0.5f); for (int j = 0; j < 201; j++) for (int i = 0; i < 201; i++) g.SetGenerated(i, j, 0f, 0.3f, GroundKind.FrozenSoil); return g; }
        void Fill(GroundData g, Vector3 eye) { for (int k = 0; k < 2 * RoofMap.N * RoofMap.N / RoofMap.Looks + 2; k++) map.Tick(g, eye); }

        [Test] public void TheMapKnowsTheTopAndForgetsWhatIsGone()
        {
            var g = Flat(); var eye = new Vector3(50f, 2f, 50f); var s = Slab(new Vector3(50f, 3f, 50f), new Vector3(6f, 0.2f, 6f)); Slab(new Vector3(60f, 2f, 50f), new Vector3(2f, 2f, 2f), true); map = new RoofMap(new SnowOverhead(null)); Fill(g, eye);
            Assert.AreEqual(3.1f, map.TopAt(50.1f, 50.1f), 0.01f); Assert.AreEqual(RoofMap.None, map.TopAt(56f, 50f), "beside it"); Assert.AreEqual(RoofMap.None, map.TopAt(60f, 50f), "a body is no roof"); Assert.AreEqual(144, map.Under, 2);
            map.Tick(g, eye + new Vector3(9f, 0f, 0f)); Assert.AreEqual(3.1f, map.TopAt(50.1f, 50.1f), 0.01f, "the camera moved: the roof stays over its place"); map.Tick(g, eye + new Vector3(60f, 0f, 0f)); Assert.AreEqual(RoofMap.None, map.TopAt(50.1f, 50.1f), "out of the map");
            Fill(g, eye); Assert.AreEqual(144, map.Under, 2); Object.DestroyImmediate(s); Physics.SyncTransforms(); Fill(g, eye); Assert.AreEqual(0, map.Under, "the roof gone");
        }

        // flakes in a row across a slab at 3 m, low (1.5 m) and high (4.5 m), drawn by the game's own shader and read back
        [Test] public void NoFlakeIsDrawnUnderTheSlab()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("no graphics");
            var g = Flat(); Slab(new Vector3(50f, 3f, 50f), new Vector3(6f, 0.2f, 6f)); map = new RoofMap(new SnowOverhead(null)); Fill(g, new Vector3(50f, 2f, 50f));
            var before = Draw(0f); map.Show(); var with = Draw(0f); var smoke = Draw(1f); map.Close(); var after = Draw(0f); var smokeOff = Draw(1f);
            int low = 0, high = 0, beside = 0; for (int i = 0; i < 12; i++) { float x = 44.5f + i; bool in_ = Mathf.Abs(x - 50f) < 2.6f; if (in_) { Assert.Greater(before[i, 0], 0.3f, "no flake drawn at all: the case proves nothing"); Assert.Less(with[i, 0], 0.01f, $"a flake under the roof at {x}"); low++; } else if (Mathf.Abs(x - 50f) > 3.4f) { Assert.AreEqual(before[i, 0], with[i, 0], 1e-4f, $"beside it at {x}"); beside++; } Assert.AreEqual(before[i, 1], with[i, 1], 1e-4f, $"over it at {x}"); high++; }
            for (int i = 0; i < 12; i++) for (int j = 0; j < 2; j++) { Assert.AreEqual(before[i, j], after[i, j], 0f, "off: the old picture"); Assert.AreEqual(smokeOff[i, j], smoke[i, j], 0f, "smoke is left alone"); }
            Debug.Log($"ROOF-FLAKES: {low} flakes under the slab gone, {beside} beside it and {high} over it as before");
        }
        float[,] Draw(float mode)
        {
            var sh = Shader.Find("GE/Survival/LitAir"); Assert.IsTrue(sh); var m = new Material(sh); made.Add(m); m.SetTexture("_MainTex", Texture2D.whiteTexture); m.SetFloat("_Mode", mode); m.SetFloat("_Sky", 1f); m.SetFloat("_Lift", 1f); m.SetColor("_SkyColor", Color.white); m.SetFloat("_Hard", 1f);
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var c = new List<Color>(); var t = new List<int>(); const float r = 0.2f;
            for (int i = 0; i < 12; i++) for (int j = 0; j < 2; j++) { var p = new Vector3(44.5f + i, j == 0 ? 1.5f : 4.5f, 50.1f); int b = v.Count; foreach (var q in new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) }) { v.Add(p + new Vector3(q.x, q.y, 0f) * r); uv.Add(q * 0.5f + Vector2.one * 0.5f); c.Add(Color.white); } t.AddRange(new[] { b, b + 1, b + 2, b, b + 2, b + 3 }); }
            var mesh = new Mesh(); made.Add(mesh); mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetColors(c); mesh.SetTriangles(t, 0);
            var rt = new RenderTexture(480, 240, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear); made.Add(rt); var cb = new CommandBuffer(); var eye = new Vector3(50f, 3f, 40f);
            cb.SetRenderTarget(rt); cb.ClearRenderTarget(true, true, Color.clear); cb.SetViewProjectionMatrices(Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.Translate(-eye), Matrix4x4.Ortho(-6f, 6f, -3f, 3f, 0.1f, 50f)); cb.DrawMesh(mesh, Matrix4x4.identity, m, 0, 0); Graphics.ExecuteCommandBuffer(cb); cb.Release();
            var old = RenderTexture.active; RenderTexture.active = rt; var tx = new Texture2D(480, 240, TextureFormat.RGBAFloat, false, true); made.Add(tx); tx.ReadPixels(new Rect(0, 0, 480, 240), 0, 0); tx.Apply(); RenderTexture.active = old;
            var o = new float[12, 2]; for (int i = 0; i < 12; i++) for (int j = 0; j < 2; j++) o[i, j] = tx.GetPixel(Mathf.RoundToInt((0.5f + i) * 40f), Mathf.RoundToInt((j == 0 ? 1.5f : 4.5f) * 40f)).a; return o;
        }
    }
}
