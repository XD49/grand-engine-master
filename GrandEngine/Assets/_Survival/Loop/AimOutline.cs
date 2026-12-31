using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.AimOutlineSheetRows))]
[assembly: TablesFrom(typeof(GE.Survival.Loop.AimOutlineTables))]

namespace GE.Survival.Loop
{
    // LOOK-AT-1 (the director, 31 Dec): a faint outline on the one thing the key will act on. It only draws what WillAct was told this frame and
    // picks nothing. Behind look.aim_outline, OFF: this object does not exist and nothing is told.
    // How: the thing's own meshes go into a small depth picture (what the world hides is left out), then a line is drawn round that shape,
    // never over something that stands in front of it. With nothing told, no pass runs.
    public sealed class AimOutlineSettings
    {
        public static readonly AimOutlineSettings Live = new AimOutlineSettings();
        /// <summary>which line of Tables/aim_looks.csv is drawn: 1 is its first</summary>
        public float look = 1f;
    }

    static class AimOutlineSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("look.aim_outline", () => WillAct.SwitchOn, v => WillAct.SwitchOn = v);
            SheetRows.Where<AimOutlineSettings>(() => new[] { AimOutlineSettings.Live });
            SheetRows.H<AimOutlineSettings>("look.aim_look", s => s.look, (s, v) => s.look = v);
        }
    }

    static class AimOutlineTables
    {
        static void Tables() => TableReader.Define(new TableSpec("aim_looks").Number("red", 0f, 1f).Number("green", 0f, 1f).Number("blue", 0f, 1f)
            .Number("width_px", 0.5f, 8f).Number("strength", 0f, 1f).OptionalText("note", 200));
    }

    public sealed class AimOutline : MonoBehaviour
    {
        public static AimOutline I { get; private set; }
        /// <summary>What was drawn last, and in which frame (the check reads it)</summary>
        public object Drawn { get; private set; }
        public int DrawnFrame { get; private set; } = -1;

        Material mat;
        Mesh rod;
        LinePass pass;
        Transform root;
        readonly List<Renderer> parts = new List<Renderer>();
        readonly List<int> subs = new List<int>();

        public static void Begin(GameObject on)
        {
            if (WillAct.SwitchOn && !on.GetComponent<AimOutline>()) on.AddComponent<AimOutline>();
        }

        void Awake()
        {
            I = this;
            var sh = Resources.Load<Shader>("AimOutline");
            if (!sh) return;
            mat = new Material(sh) { name = "aim outline" };
            pass = new LinePass { renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing };
            pass.ConfigureInput(ScriptableRenderPassInput.Depth);
            var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rod = c.GetComponent<MeshFilter>().sharedMesh;
            Destroy(c);
        }

        void OnEnable() => RenderPipelineManager.beginCameraRendering += BeginCamera;
        void OnDisable() => RenderPipelineManager.beginCameraRendering -= BeginCamera;

        void OnDestroy()
        {
            if (mat) Destroy(mat);
            if (I == this) I = null;
        }

        void BeginCamera(ScriptableRenderContext ctx, Camera cam)
        {
            if (!mat || cam.cameraType != CameraType.Game || WillAct.Said.Count == 0) return;
            if (!Pick(out var thing)) return;
            var data = cam.GetUniversalAdditionalCameraData();
            if (data == null || data.scriptableRenderer == null || data.renderType != CameraRenderType.Base || !Look(cam)) return;
            pass.Wood = !thing.Root;
            if (thing.Root)
            {
                if (DrawnFrame < Time.frameCount - 1) root = null; // looked away and back: what it is made of may have changed
                PartsOf(thing.Root);
                if (parts.Count == 0) return;
            }
            else pass.Rod = Matrix4x4.TRS((thing.A + thing.B) * 0.5f, Quaternion.FromToRotation(Vector3.up, thing.B - thing.A),
                new Vector3(thing.R * 2f, Vector3.Distance(thing.A, thing.B) * 0.5f, thing.R * 2f));
            pass.Mat = mat;
            pass.RodMesh = rod;
            pass.Parts = parts;
            pass.Subs = subs;
            pass.VP = GL.GetGPUProjectionMatrix(cam.projectionMatrix, true) * cam.worldToCameraMatrix;
            data.scriptableRenderer.EnqueuePass(pass);
            Drawn = thing.What;
            DrawnFrame = Time.frameCount;
        }

        // F's thing before the axe's: the axe has its own ring on the wood. Two for one key is a fault, and the check says so
        static bool Pick(out WillAct.Thing thing)
        {
            thing = default;
            bool any = false;
            foreach (var t in WillAct.Said)
            {
                if (any && t.On != WillAct.Key.F) continue;
                thing = t;
                any = true;
                if (t.On == WillAct.Key.F) break;
            }
            return any;
        }
        bool Look(Camera cam)
        {
            var rows = TableReader.Get("aim_looks").Rows;
            if (rows.Count == 0) return false;
            var r = rows[Mathf.Clamp(Mathf.RoundToInt(AimOutlineSettings.Live.look) - 1, 0, rows.Count - 1)];
            mat.SetVector("_Line", new Vector4(r.Number("red"), r.Number("green"), r.Number("blue"), r.Number("strength")));
            mat.SetFloat("_Wide", Mathf.Max(1f, r.Number("width_px") * cam.pixelHeight / 1080f)); // the width is for a picture 1080 high
            return true;
        }

        // asked once when he looks at another thing, not every frame
        void PartsOf(Transform t)
        {
            if (t == root) return;
            root = t;
            parts.Clear();
            subs.Clear();
            foreach (var r in t.GetComponentsInChildren<Renderer>())
            {
                var mesh = r is SkinnedMeshRenderer skin ? skin.sharedMesh : r is MeshRenderer && r.TryGetComponent<MeshFilter>(out var f) ? f.sharedMesh : null;
                if (!mesh) continue;
                parts.Add(r);
                subs.Add(mesh.subMeshCount);
            }
        }

        sealed class LinePass : ScriptableRenderPass
        {
            public Material Mat;
            public Mesh RodMesh;
            public bool Wood;
            public Matrix4x4 Rod, VP;
            public List<Renderer> Parts;
            public List<int> Subs;

            sealed class Data
            {
                public LinePass P;
                public TextureHandle Depth, Shape;
            }
            static readonly int VpId = Shader.PropertyToID("_VP"), DepthId = Shader.PropertyToID("_World"), ShapeId = Shader.PropertyToID("_Shape");
            readonly MaterialPropertyBlock block = new MaterialPropertyBlock();

            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
            {
                var res = frame.Get<UniversalResourceData>();
                if (!Mat || !res.cameraDepthTexture.IsValid()) return;
                var size = frame.Get<UniversalCameraData>().cameraTargetDescriptor;
                var shape = graph.CreateTexture(new TextureDesc(size.width, size.height)
                {
                    name = "aimed thing", format = UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat, clearBuffer = true, clearColor = new Color(1e6f, 0f, 0f, 0f),
                });
                using (var b = graph.AddRasterRenderPass<Data>("LOOK-AT-1 the thing's shape", out var d))
                {
                    d.P = this;
                    d.Depth = res.cameraDepthTexture;
                    b.UseTexture(d.Depth);
                    b.SetRenderAttachment(shape, 0);
                    b.AllowGlobalStateModification(true);
                    b.SetRenderFunc((Data x, RasterGraphContext c) =>
                    {
                        c.cmd.SetGlobalMatrix(VpId, x.P.VP);
                        c.cmd.SetGlobalTexture(DepthId, x.Depth);
                        if (x.P.Wood) c.cmd.DrawMesh(x.P.RodMesh, x.P.Rod, x.P.Mat, 0, 0);
                        else for (int i = 0; i < x.P.Parts.Count; i++)
                        {
                            var r = x.P.Parts[i];
                            if (!r || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                            for (int k = 0; k < x.P.Subs[i]; k++) c.cmd.DrawRenderer(r, x.P.Mat, k, 0);
                        }
                    });
                }
                using (var b = graph.AddRasterRenderPass<Data>("LOOK-AT-1 the line", out var d))
                {
                    d.P = this;
                    d.Depth = res.cameraDepthTexture;
                    d.Shape = shape;
                    b.UseTexture(d.Depth);
                    b.UseTexture(d.Shape);
                    b.SetRenderAttachment(res.activeColorTexture, 0);
                    b.SetRenderFunc((Data x, RasterGraphContext c) =>
                    {
                        x.P.block.SetTexture(DepthId, x.Depth);
                        x.P.block.SetTexture(ShapeId, x.Shape);
                        c.cmd.DrawProcedural(Matrix4x4.identity, x.P.Mat, 1, MeshTopology.Triangles, 3, 1, x.P.block);
                    });
                }
            }
        }
    }
}
