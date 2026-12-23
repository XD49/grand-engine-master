using System.Collections.Generic;
using GE.Survival.AnimMix;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground
{
    // CLIMB-1: the free-climb piece of the playground, added from outside (PlaygroundHost is not touched): the climbing-gear switch (N, off at the start),
    // its label, the live settings, and a lane of five 6 m faces (55, 65, 75 with a 1 m gap, 85, 90 degrees) in the free strip between the yard and the slopes.
    public sealed class PlaygroundFreeClimb : MonoBehaviour
    {
        public const float FaceH = 6f, FootZ = -38.5f, Top = 3f;
        public struct Face { public string Name; public float Deg, X, W, Gap; public Vector3 Foot => new Vector3(X, 0f, FootZ); public Vector3 CrestAt => new Vector3(X, FaceH, FootZ + (Deg >= 89.5f ? 0f : FaceH / Mathf.Tan(Deg * Mathf.Deg2Rad))); }
        public static readonly Face[] Faces =
        {
            new Face { Name = "face 55", Deg = 55f, X = 7f, W = 4.5f }, new Face { Name = "face 65", Deg = 65f, X = 14f, W = 4.5f }, new Face { Name = "face 75 with a 1 m gap", Deg = 75f, X = 22f, W = 9f, Gap = 1f },
            new Face { Name = "face 85", Deg = 85f, X = 30.5f, W = 4.5f }, new Face { Name = "face 90", Deg = 90f, X = 37.5f, W = 4.5f },
        };
        public PlaygroundHost Host { get; private set; } public FreeClimber Climb { get; private set; }
        Font font; Material signMat; GUIStyle style, rowStyle;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { var h = FindAnyObjectByType<PlaygroundHost>(); if (h && !h.GetComponent<PlaygroundFreeClimb>()) h.gameObject.AddComponent<PlaygroundFreeClimb>().Host = h; }

        /// <summary>The playground's own health, so a fall's cost can be read: 100, less what the fall rules take; full again with the stamina (a lane key, R)</summary>
        public float Health { get; private set; } = 100f;
        /// <summary>FOOD-1: a heal or a bite from outside (minus = a hurt)</summary>
        public void AddHealth(float v) => Health = Mathf.Clamp(Health + v, 0f, 100f);
        public string HurtNote { get; private set; } = "";
        MoveBody hurtOf;
        float spentWas;
        void Hurt(float dropM, float looseM, float hurt)
        {
            Health = Mathf.Max(0f, Health - hurt);
            HurtNote = $"   (down {dropM:0.0} m: hurt {hurt:0})";
        }
        void HealthStep()
        {
            var b = Host ? Host.Body : null;
            if (!b || !Climb) return;
            if (hurtOf != b)
            {
                hurtOf = b;
                b.Fell += Hurt;
                Climb.Tumbled += Hurt;
            }
            if (b.StaminaSpent < spentWas - 0.01f)
            {
                Health = 100f;
                HurtNote = "";
            }
            spentWas = b.StaminaSpent;
        }
        void Update()
        {
            HealthStep();
            if (!Host || !Host.Ready || !Host.Climber) return;
            if (!Climb)
            {
                Lane(); Climb = gameObject.AddComponent<FreeClimber>(); var s = Resources.Load<FreeClimbSettings>("FreeClimbSettings"); if (!s) { Debug.LogError("CLIMB-1: no FreeClimbSettings"); enabled = false; return; }
                Climb.S = Instantiate(s); Climb.S.name = s.name + " (Play copy)"; Climb.Climber = Host.Climber; Climb.Cam = Host.Camera;
                Line = gameObject.AddComponent<FreeClimbLine>();
                Line.Climb = Climb;
            }
            if (!Climb.Body) Climb.Body = Host.Body;
            // the key help's box
            if (Line) Line.BottomPx = Host.ShowReadout ? 106f : 0f;
            // B24: the sliders kept from the last Play, and the jump's own
            if (!Tune && Host.Player)
            {
                var act = Host.Player.GetComponent<GE.Survival.Move.MoveAct>();
                if (act)
                {
                    Tune = gameObject.AddComponent<PlaygroundFeelTune>();
                    Tune.Begin(Climb.S, Host.Player, act, Climb);
                }
            }
            var kb = Keyboard.current; if (kb != null && Host.Input.enabled && kb.nKey.wasPressedThisFrame) Climb.Gear = !Climb.Gear;
            if (kb != null && Host.Input.enabled && kb.mKey.wasPressedThisFrame) Climb.S.slope = !Climb.S.slope; // CLIMB-2 B: the switch
            // CLIMB-1e: C goes back to the start from the wall too (the host's own C waits till no climb is on)
            if (kb != null && Host.Input.enabled && kb.cKey.wasPressedThisFrame && Climb.OnWall) { Climb.LetGo("back to the start (C)"); Host.GoTo(Host.StartPoint); }
        }

        // CLIMB-1c: the three shapes the generated land does not have, in the same strip: a sharp ridge (3 m, both sides 60 degrees), a spire that ends in a point, a wall that ends under an overhang of 115 degrees
        /* a wall to fall from: 12 m */ public static readonly Vector3 TallFoot = new Vector3(57.5f, 0f, FootZ); public const float TallH = 12f;
        public static readonly Vector3 RidgeFoot = new Vector3(0f, 0f, FootZ), SpireFoot = new Vector3(44.5f, 0f, FootZ), OverhangFoot = new Vector3(50.5f, 0f, FootZ); public const float RidgeH = 3f, SpireH = 4.6f, SpireDeg = 80f, UnderH = 3.4f;
        /// <summary>The test pieces beside the 50 rock start: the lane's x, and each piece's near and far z from the lane's foot</summary>
        public const float CornerX = 3f, StepH = 0.5f, MidH = 1.4f, HighH = 2.2f, GapM = 1f;
        public static readonly Vector2 StepZ = new Vector2(-4.6f, -3f), MidZ = new Vector2(-8f, -6f), HighZ = new Vector2(-11.5f, -9.5f), FarZ = new Vector2(-11.5f - GapM - 2f, -11.5f - GapM);
        // B16: what the director tries first is a few steps from where Play begins (to his right, going back)
        void Corner(Transform root, Material rock)
        {
            if (Host == null || Host.Course == null) return;
            int at = Host.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane);
            if (at < 0) return;
            float x = Host.Course.Lanes[at].X + CornerX;
            void Box(string name, Vector2 z, float h, string sign)
            {
                // measured from the lane's bare run-up beside it, where he walks up to it and where its sign lies
                float g = Host.Course.Data.SurfaceHeight(x - 1.5f, (z.x + z.y) * 0.5f);
                Prism(root, name, x, 2f, new[] { new Vector2(z.x, g - 0.5f), new Vector2(z.x, g + h), new Vector2(z.y, g + h), new Vector2(z.y, g - 0.5f) }, rock);
                if (sign != "") Sign(root, sign, new Vector3(x - 1.7f, g + 0.04f, (z.x + z.y) * 0.5f), 0.45f);
            }
            Box("corner step 0.5", StepZ, StepH, "0.5 m");
            Box("corner block 1.4", MidZ, MidH, "1.4 m");
            Box("corner block 2.2", HighZ, HighH, "2.2 m");
            Box("corner block 2.2, far", FarZ, HighH, $"gap {GapM:0.0} m");
        }
        void Extra(Transform root, Material rock)
        {
            Prism(root, "wall 12 m", TallFoot.x, 4.5f, new[] { new Vector2(FootZ, -0.5f), new Vector2(FootZ, TallH), new Vector2(FootZ + 3f, TallH), new Vector2(FootZ + 3f, -0.5f) }, rock);
            Sign(root, "90°  12 m", TallFoot + new Vector3(0f, 0.04f, -1.6f), 0.9f);
            float r = RidgeH / Mathf.Tan(60f * Mathf.Deg2Rad), b = 0.5f / Mathf.Tan(60f * Mathf.Deg2Rad); Prism(root, "ridge 60", RidgeFoot.x, 4.5f, new[] { new Vector2(FootZ - b, -0.5f), new Vector2(FootZ + r, RidgeH), new Vector2(FootZ + 2f * r + b, -0.5f) }, rock); Sign(root, "ridge 60°", RidgeFoot + new Vector3(0f, 0.04f, -1.6f), 0.7f);
            Prism(root, "overhang, wall", OverhangFoot.x, 4f, new[] { new Vector2(FootZ, -0.5f), new Vector2(FootZ, UnderH), new Vector2(FootZ + 3f, UnderH), new Vector2(FootZ + 3f, -0.5f) }, rock); float o = 1.6f * Mathf.Tan(25f * Mathf.Deg2Rad); Prism(root, "overhang 115", OverhangFoot.x, 4f, new[] { new Vector2(FootZ, UnderH), new Vector2(FootZ - o, UnderH + 1.6f), new Vector2(FootZ + 3f, UnderH + 1.6f), new Vector2(FootZ + 3f, UnderH) }, rock); Sign(root, "overhang 115°", OverhangFoot + new Vector3(0f, 0.04f, -1.6f), 0.7f);
            float h = SpireH / Mathf.Tan(SpireDeg * Mathf.Deg2Rad), g = h + 0.5f / Mathf.Tan(SpireDeg * Mathf.Deg2Rad); var c = new Vector3(SpireFoot.x, 0f, FootZ + h); var top = c + Vector3.up * SpireH; var q = new[] { new Vector3(-g, -0.5f, -g), new Vector3(-g, -0.5f, g), new Vector3(g, -0.5f, g), new Vector3(g, -0.5f, -g) }; var v = new List<Vector3>(); var t = new List<int>(); for (int i = 0; i < 4; i++) { t.AddRange(new[] { v.Count, v.Count + 1, v.Count + 2 }); v.Add(c + q[(i + 1) % 4]); v.Add(top); v.Add(c + q[i]); }
            t.AddRange(new[] { v.Count, v.Count + 2, v.Count + 1, v.Count, v.Count + 3, v.Count + 2 }); for (int i = 0; i < 4; i++) v.Add(c + q[i]); Solid(root, "spire", v, t, rock); Sign(root, "spire, no top", SpireFoot + new Vector3(0f, 0.04f, -1.6f), 0.7f);
        }
        void Lane()
        {
            var root = new GameObject("Free climb lane (CLIMB-1)").transform; root.SetParent(transform, false);
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); signMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "FreeClimbSign" };
            signMat.SetFloat("_AlphaClip", 1f); signMat.EnableKeyword("_ALPHATEST_ON"); signMat.SetFloat("_Cutoff", 0.4f); signMat.SetFloat("_Cull", 0f); signMat.SetColor("_BaseColor", new Color(0.08f, 0.08f, 0.1f));
            var rock = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "free climb face" }; rock.SetColor("_BaseColor", new Color(0.36f, 0.4f, 0.44f)); rock.SetFloat("_Smoothness", 0.1f);
            foreach (var f in Faces)
            {
                if (f.Gap <= 0f) Wedge(root, f.Name, f.X, f.W, f.Deg, rock);
                else { float w = (f.W - f.Gap) * 0.5f; Wedge(root, f.Name + ", left", f.X - (f.Gap + w) * 0.5f, w, f.Deg, rock); Wedge(root, f.Name + ", right", f.X + (f.Gap + w) * 0.5f, w, f.Deg, rock); }
                Sign(root, $"{f.Deg:0}°" + (f.Gap > 0f ? "  gap 1 m" : ""), new Vector3(f.X, 0.04f, FootZ - 1.6f), 0.9f);
            }
            Extra(root, rock); Corner(root, rock); Sign(root, "FREE CLIMB  (N: climbing gear)", new Vector3(22f, 0.04f, FootZ - 3.2f), 0.9f); signMat.SetTexture("_BaseMap", font.material.mainTexture); Font.textureRebuilt += Rebuilt;
        }
        void Rebuilt(Font f) { if (f == font && signMat) signMat.SetTexture("_BaseMap", f.material.mainTexture); }
        public PlaygroundFeelTune Tune { get; private set; }
        public FreeClimbLine Line { get; private set; }
        void OnDestroy() { Font.textureRebuilt -= Rebuilt; }
        static void Wedge(Transform root, string name, float x, float w, float deg, Material mat)
        {
            float run = deg >= 89.5f ? 0f : FaceH / Mathf.Tan(deg * Mathf.Deg2Rad), z0 = FootZ, z1 = FootZ + run, z2 = z1 + Top; const float b = -0.5f; float zb = z0 + b * (deg >= 89.5f ? 0f : 1f / Mathf.Tan(deg * Mathf.Deg2Rad));
            Prism(root, name, x, w, new[] { new Vector2(zb, b), new Vector2(z1, FaceH), new Vector2(z2, FaceH), new Vector2(z2, b) }, mat);
        }
        /// <summary>A solid with this side view (z, y), the front foot first, going up the front and down the back; w wide</summary>
        static void Prism(Transform root, string name, float x, float w, Vector2[] side, Material mat)
        {
            int k = side.Length; float x0 = x - w * 0.5f, x1 = x + w * 0.5f; var v = new List<Vector3>(); var t = new List<int>();
            void Quad(Vector3 p, Vector3 q, Vector3 r, Vector3 s) { int i = v.Count; v.Add(p); v.Add(q); v.Add(r); v.Add(s); t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); }
            Vector3 At(int i, float xx) => new Vector3(xx, side[i % k].y, side[i % k].x);
            for (int i = 0; i < k; i++) Quad(At(i, x0), At(i + 1, x0), At(i + 1, x1), At(i, x1));
            int a0 = v.Count; for (int i = 0; i < k; i++) v.Add(At(i, x0)); int a1 = v.Count; for (int i = 0; i < k; i++) v.Add(At(i, x1)); for (int i = 1; i < k - 1; i++) { t.AddRange(new[] { a0, a0 + i + 1, a0 + i }); t.AddRange(new[] { a1, a1 + i, a1 + i + 1 }); }
            Solid(root, name, v, t, mat);
        }
        static void Solid(Transform root, string name, List<Vector3> v, List<int> t, Material mat)
        {
            var m = new Mesh { name = name }; m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
            var go = new GameObject(name); go.transform.SetParent(root, false); go.AddComponent<MeshFilter>().sharedMesh = m; go.AddComponent<MeshRenderer>().sharedMaterial = mat; var c = go.AddComponent<MeshCollider>(); c.convex = true; c.sharedMesh = m;
        }
        void Sign(Transform root, string s, Vector3 at, float h)
        {
            var go = new GameObject("Sign " + s); go.transform.SetParent(root, false); go.transform.SetPositionAndRotation(at, Quaternion.Euler(90f, 0f, 0f)); var t = go.AddComponent<TextMesh>(); t.text = s; t.font = font; t.fontSize = 64; t.characterSize = h / 6.4f;
            t.anchor = TextAnchor.MiddleCenter; t.alignment = TextAlignment.Center; t.color = Color.white; go.GetComponent<MeshRenderer>().sharedMaterial = signMat;
        }

        // which build is open: the commit and its date, read from git when Play begins in the editor
        string build;
        public string Build()
        {
            if (build != null) return build;
            build = "build unknown";
#if UNITY_EDITOR
            try
            {
                var info = new System.Diagnostics.ProcessStartInfo("git", "log -1 --format=%h_%cd --date=format:%Y-%m-%d_%H:%M")
                {
                    WorkingDirectory = Application.dataPath,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };
                using var p = System.Diagnostics.Process.Start(info);
                string got = p.StandardOutput.ReadToEnd().Trim();
                p.WaitForExit(2000);
                var part = got.Split('_');
                if (part.Length == 3) build = $"build {part[0]}   {part[1]} {part[2]}";
            }
            catch (System.Exception) { }
#endif
            return build;
        }
        GUIStyle big;
        void TopLines()
        {
            style ??= new GUIStyle(GUI.skin.label) { fontSize = 16, richText = true, wordWrap = false };
            // with the test panel only (`): the screen he plays on has the one HUD and nothing else
            if (Host.ShowReadout)
            {
                GUI.Box(new Rect(420, 10, 330, 28), "");
                GUI.Label(new Rect(430, 12, 320, 24), $"<b>{Build()}</b>", style);
            }
            if (Time.time - Host.LaneT < 4f && Host.Course != null)
            {
                big ??= new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, wordWrap = false };
                var l = Host.Course.Lanes[Host.LaneAt];
                // under the NEW lines, or near the top when the panel is hidden
                float top = Host.ShowReadout ? 144f : 44f;
                GUI.Label(new Rect(420, top, Mathf.Max(400f, Screen.width - 420f), 40), $"{l.Name}   {l.Deg:0} degrees   ({PlaygroundCourse.GroundName(l)})", big);
            }
            if (!Host.ShowReadout) return;
            // the box is as wide as its longest line: at 690 px the first line lost its last word
            float wide = 0f;
            foreach (var s in News) wide = Mathf.Max(wide, style.CalcSize(new GUIContent(s)).x);
            GUI.Box(new Rect(420, 42, wide + 20f, 6f + 22f * News.Length), "");
            for (int i = 0; i < News.Length; i++) GUI.Label(new Rect(430, 44 + 22 * i, wide + 4f, 22), News[i], style);
        }
        static readonly string[] News =
        {
            "<b>NEW</b>  Tab: pack. 1 to 0: its bar. F takes, Q puts down (things lie to your left). ` hides this panel; while it shows, 1 to 0 jump to the slopes.",
            "<b>NEW</b>  Walk off a ledge from 1.5 m up: he climbs down. Space in its first moment: he jumps instead.",
            "<b>NEW</b>  Out of stamina he falls or tumbles, and it hurts. First he shakes. ` panel: button 'tire him'.",
            "<b>NEW</b>  To your right: 0.5 m step, 1.4 m, 2.2 m, a gap. Keys 1-6: rock slopes. N: gear. C: yard.",
        };

        void OnGUI()
        {
            if (Host && Host.Ready) TopLines();
            if (!Climb || !Host.ShowReadout) return; style ??= new GUIStyle(GUI.skin.label) { fontSize = 16, richText = true, wordWrap = false }; var b = Host.Body; var s = Climb.S;
            string line = Climb.Gear ? "<b>CLIMBING GEAR: ON</b>   (N takes it off)" : "<b>CLIMBING GEAR: OFF</b>   (N puts it on)";
            string help = Climb.Gear ? "walk into a steep face = hold on; WASD climb; Space lunge (A / D sideways, S + Space push off); Left Ctrl let go\nfrom the top: walk at the edge + Space = turn round and hold; falling: press toward the face = catch it (costs stamina)" : s.slope ? $"bare hands: {Climb.SlopeFrom:0} to {s.bareTo:0} deg is all climbing: walk into the slope = hold on, walk out at the top; W goes where you look\nLeft Ctrl stands up on the slope; Space lunge; steeper than {s.bareTo:0} needs the gear   (M: back to the crawl)" : "bare hands: the crawl, as before   (M: climbing instead of the crawl)";
            // the box is as wide as the help lines: at 740 px the second one was cut in half
            float helpW = Mathf.Max(740f, style.CalcSize(new GUIContent(help)).x);
            // B18: it stood at 312 px, over him while he climbs: at the bottom of the screen now
            float hy = Screen.height - 106f;
            GUI.Box(new Rect(10, hy, helpW + 20f, 96), "");
            GUI.Label(new Rect(20, hy + 4f, 600, 24), line, style);
            GUI.Label(new Rect(20, hy + 26f, helpW + 4f, 46), help, style);
            GUI.Label(new Rect(20, hy + 70f, helpW, 24), Climb.Able ? $"{Climb.Note}{(Line && Line.HidesOld ? "" : $"   stamina {(b ? b.Stamina : 0f):0}")}   health {Health:0}{HurtNote}" : "", style);
            if (!Climb.Able && !s.slope || Cursor.lockState == CursorLockMode.Locked) return;
            // B22 (Coder 2: the walker's CLIMB YARD box lay over 'tire him'): the live settings stand at the right edge of the screen
            GUI.BeginGroup(new Rect(Mathf.Max(640f, Screen.width - 580f), 0f, 580f, Screen.height));
            try
            {
            float y = Mathf.Max(120f, Mathf.Min(316f, hy - 846f)); GUI.Box(new Rect(10, y, 560, 838), ""); y += 6f; // the mouse is free (Esc): the live settings
            rowStyle ??= new GUIStyle(GUI.skin.label) { wordWrap = false };
            // the label had 230 px: two of them wrapped and hid their value
            void Row(string n, ref float v, float lo, float hi) { GUI.Label(new Rect(20, y, 330, 22), $"{n}: {v:0.00}", rowStyle); v = GUI.HorizontalSlider(new Rect(355, y + 6f, 200, 16), v, lo, hi); y += 22f; }
            // B18: the warning and the fall in ten seconds
            if (GUI.Button(new Rect(20, y, 260, 22), "tire him (stamina to 15)") && b) b.Stamina = Mathf.Min(b.Stamina, 15f);
            // B24: the director's three on top, kept through a Play restart like every slider here
            if (Tune && Tune.Changed > 0 && GUI.Button(new Rect(290, y, 260, 22), $"all as built ({Tune.Changed} changed)")) Tune.BackToBuilt();
            y += 26f;
            Row("warning shake (arms and body), x", ref s.warnShake, 0f, 3f);
            Row("push-off: this far out, m", ref s.pushFar, 0.3f, 2f);
            Row("over the edge into the hold, s", ref s.topTakeS, 0.15f, 0.6f);
            if (Tune)
            {
                Row("jump height, m", ref Tune.JumpHeight, PlaygroundFeelTune.JumpLeastM, PlaygroundFeelTune.JumpMostM);
                Row("jump air time, s", ref Tune.JumpAir, PlaygroundFeelTune.AirLeastS, PlaygroundFeelTune.AirMostS);
                Tune.GapCatch = GUI.Toggle(new Rect(20, y, 530, 22), Tune.GapCatch, " a jump that falls short: his hands catch the far edge");
                y += 22f;
            }
            // UI-NIGHT-1, 1A: the line beside him, two sliders to a row
            void Half(float x, string n, ref float v, float lo, float hi)
            {
                GUI.Label(new Rect(x, y, 160, 22), $"{n}: {v:0.00}", rowStyle);
                v = GUI.HorizontalSlider(new Rect(x + 165f, y + 6f, 95, 16), v, lo, hi);
            }
            s.lineOn = GUI.Toggle(new Rect(20, y, 260, 22), s.lineOn, " climb stamina: the line beside him");
            s.lineOld = GUI.Toggle(new Rect(290, y, 260, 22), s.lineOld, " the old stamina number too");
            y += 22f;
            Half(20f, "line: to the right, m", ref s.lineSide, -1.5f, 1.5f);
            Half(290f, "line: up from hips, m", ref s.lineUp, -1f, 1.2f);
            y += 22f;
            Half(20f, "line: length, m", ref s.lineLong, 0.2f, 1.8f);
            Half(290f, "line: thickness, px", ref s.lineThick, 2f, 16f);
            y += 22f;
            // B26: the fall's clips, by eye; the next fall has what is set here
            void Choice(string n, ref int v, params string[] names)
            {
                GUI.Label(new Rect(20, y, 110, 22), n, rowStyle);
                float w = 425f / names.Length;
                for (int i = 0; i < names.Length; i++)
                    if (GUI.Toggle(new Rect(130f + w * i, y, w - 4f, 22), v == i, names[i], GUI.skin.button)) v = i;
                y += 24f;
            }
            Choice("wall fall", ref s.wallFall, "A belly", "B arms out", "C hands", "D back", "E roll out");
            Choice("slope tumble", ref s.slopeTumble, "A roll", "B on his back", "C on his seat");
            // from his hands and knees and from his back only one clip begins as he lies: those are not a choice
            void Only(string n, string what)
            {
                bool was = GUI.enabled;
                GUI.enabled = false;
                GUI.Label(new Rect(20, y, 110, 22), n, rowStyle);
                GUI.Button(new Rect(130f, y, 421f, 22), what);
                GUI.enabled = was;
                y += 24f;
            }
            if (s.wallFall >= 2) Only("get up, wall", s.wallFall == 2 ? "from his hands and knees (wall fall C has one)" : s.wallFall == 3 ? "from the back (wall fall D has one)" : "out of the roll (wall fall E has one)");
            else Choice("get up, wall", ref s.getUp, "A first", "B slow", "C quick");
            if (s.slopeTumble >= 1) Only("get up, slope", s.slopeTumble == 1 ? "from the back (slope tumble B has one)" : "from his seat (slope tumble C has one)");
            else Choice("get up, slope", ref s.getUp, "A first", "B slow", "C quick");
            Row("stamina a second, moving", ref s.drainMove, 0f, 30f); Row("stamina a second, holding", ref s.drainHold, 0f, 15f); Row("stamina for a lunge", ref s.lungeCost, 0f, 50f); Row("stamina for a catch, at no speed", ref s.catchCost, 0f, 40f); Row("drain x when cold (1 = off)", ref s.coldMul, 1f, 4f); Row("drain x in a 15 m/s wind (1 = off)", ref s.windMul, 1f, 4f);
            Row("speed up", ref s.rateUp, 0.5f, 2.5f); Row("speed down", ref s.rateDown, 0.5f, 2.5f); Row("speed sideways", ref s.rateSide, 0.5f, 2.5f); Row("slide speed, m/s", ref s.slideSpeed, 0.5f, 6f); Row("loose snow refused from, m", ref s.looseSnowMax, 0f, 1f); Row("overhang refused from, deg", ref s.overhangDeg, 60f, 120f);
            s.slope = GUI.Toggle(new Rect(20, y, 420, 22), s.slope, " climbing instead of the crawl (M)"); y += 22f; if (!s.slope) return;
            float from = Climb.SlopeFrom, was = from; Row("walking ends, climbing begins, deg", ref from, 40f, 56f); if (Mathf.Abs(from - was) > 0.01f) s.slopeFrom = from; Row("bare hands hold up to, deg", ref s.bareTo, 45f, 90f); Row($"slope stamina x (= {Climb.SlopeMetreCost:0.00} a metre)", ref s.slopeCost, 0f, 5f); Row("low band: speed x", ref s.slopeRate, 0.4f, 1.6f);
            s.slopeNeedsGear = GUI.Toggle(new Rect(20, y, 260, 22), s.slopeNeedsGear, " low band needs the gear"); s.slopePacked = GUI.Toggle(new Rect(290, y, 260, 22), s.slopePacked, " packed snow holds him too"); y += 22f; s.tiredTumbles = GUI.Toggle(new Rect(20, y, 530, 22), s.tiredTumbles, " out of stamina on a slope: he goes down it and is hurt (off: he rests)"); y += 22f; s.fallClips = GUI.Toggle(new Rect(20, y, 530, 22), s.fallClips, " out of stamina: shown with the fall clips (roll, flat landing, get-up)"); y += 22f; s.tiredWarns = GUI.Toggle(new Rect(20, y, 530, 22), s.tiredWarns, " his body warns under 50 / 30 / 14 stamina (shake, hard shake, a boot slips)");
            }
            finally
            {
                GUI.EndGroup();
            }
        }
    }
}
