using System.Collections;
using System.IO;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Playground;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // CLIFF-PG-1: the test wall stood in Survival_Loop, in Play only, for the game's own fog, night and rock rule. Nothing is saved in the world.
    // -executeMethod GE.Survival.Hud.EditorTools.HudGate.CliffStills ; labels: tools/climb/label_cliff.py
    public static partial class HudGate
    {
        static string CliffOut => Path.GetFullPath(Application.dataPath + "/../../reports/climb/cliffpg1/");

        public static void CliffStills()
        {
            cLine = CliffGround.Main;
            Begin("cliff_stills.txt", RunCliffStills());
        }

        // what CliffWorld leaves for the runs after it
        static float cNoon, cNight, cYaw;
        // which of the two test walls stands in the world
        static CliffLine cLine = CliffGround.Main;
        static Vector3 cFoot;
        static Quaternion cInto, cBack;
        static CliffWall cWall;
        static MeshRenderer cHill;
        static Material cSnow;

        static IEnumerator CliffWorld()
        {
            EditorSceneManager.OpenScene(AssetDatabase.FindAssets("t:Scene Survival_Loop").Select(AssetDatabase.GUIDToAssetPath).First(p => p.EndsWith("/Survival_Loop.unity")));
            yield return Play(true);
            double give = EditorApplication.timeSinceStartup + WaitS;
            while (EditorApplication.timeSinceStartup < give)
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                if (O && O.Ready && Wood && Wood.Ready && H) break;
                yield return null;
            }
            Say(O && O.Ready, "the world is there");
            yield return Wait(8);
            yield return Tap(Key.Backquote);
            TerrainOne.DebugHud = false;
            var ds = O.DaySettings.clock;
            float noon = DayClock.DayS(ds) * 0.5f;
            float night = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f;
            var ground = O.Valley.Ground;
            var camp = Wood.CampAt;

            // the flattest place for it near the camp
            var foot = camp;
            float yaw = 0f, best = float.MaxValue;
            for (float dx = -240f; dx <= 240f; dx += 40f)
                for (float dz = -240f; dz <= 240f; dz += 40f)
                    for (int k = 0; k < 8; k++)
                    {
                        var turn = Quaternion.Euler(0f, 45f * k, 0f);
                        var at = camp + new Vector3(dx, 0f, dz);
                        float sum = 0f, sq = 0f;
                        int n = 0;
                        void One(float u, float y)
                        {
                            var p = at + turn * new Vector3(u, 0f, y);
                            float g = ground.SurfaceHeight(p.x, p.z);
                            sum += g;
                            sq += g * g;
                            n++;
                        }
                        for (float u = -80f; u <= 80f; u += 10f)
                        {
                            One(u, 0f);
                            One(u, -8f);
                            One(u, 20f);
                        }
                        for (float y = -130f; y < -10f; y += 10f) One(0f, y);
                        float mean = sum / n;
                        float dev = Mathf.Sqrt(Mathf.Max(0f, sq / n - mean * mean));
                        if (dev >= best) continue;
                        best = dev;
                        foot = new Vector3(at.x, mean, at.z);
                        yaw = 45f * k;
                    }
            var into = Quaternion.Euler(0f, yaw, 0f);
            // the land is drawn at the spot only once he is there
            O.Valley.Player.Place(foot + Vector3.up * 0.2f, yaw);
            yield return Wait(6);
            Log($"   the wall stands {Vector3.Distance(foot, camp):0} m from the camp, turned {yaw:0}; the ground there is uneven by {best:0.0} m; its foot is {foot.y - ground.SurfaceHeight(camp.x, camp.z):0.0} m over the camp");
            var chunk = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Where(r => r.sharedMaterial && r.sharedMaterial.shader.name.Contains("GroundVertexLit")).OrderBy(r => (r.bounds.center - foot).sqrMagnitude).First();
            var snow = chunk.sharedMaterial;
            var kit = Resources.Load<CliffKit>("CliffKit");
            var back = Quaternion.Inverse(into);
            float At(float x, float z)
            {
                var l = back * (new Vector3(x, foot.y, z) - foot);
                return Mathf.Max(ground.SurfaceHeight(x, z), foot.y + cLine.Height(l.x, l.z));
            }
            var wall = CliffWall.Build(cLine, null, foot, yaw, kit, snow, At);
            var hill = Hill(foot, into, snow);
            Log($"   the wall: {wall.Parts.Count} pieces, missing {wall.Missing.Count}; ground material {snow.name}, {snow.shader.name}");
            Say(wall.Missing.Count == 0, "no piece missing");
            cNoon = noon;
            cNight = night;
            cYaw = yaw;
            cFoot = foot;
            cInto = into;
            cBack = back;
            cWall = wall;
            cHill = hill;
            cSnow = snow;
        }

        static IEnumerator RunCliffStills()
        {
            yield return CliffWorld();
            float noon = cNoon, night = cNight, yaw = cYaw;
            var foot = cFoot;
            var into = cInto;
            var back = cBack;
            var wall = cWall;
            var hill = cHill;
            var ground = O.Valley.Ground;
            Vector3 P(float u, float y) => foot + into * new Vector3(u, 0f, y);
            var fog = Object.FindAnyObjectByType<DayFog>();
            var a = CliffGround.Main.Hands[0];
            var shots = new (string name, WeatherKind sky, float time, float u, float from, float swap, string note)[]
            {
                ("1_day_foot", WeatherKind.Snowfall, noon, a.U + 6f, 14f, 210f, ""),
                ("2_day_120m", WeatherKind.Calm, noon, 0f, 116f, 210f, ""),
                ("4_night_foot", WeatherKind.Snowfall, night, a.U + 6f, 14f, 210f, ""),
            };
            foreach (var s in shots)
            {
                O.Clock.Set(s.time);
                O.Snow.SetWeatherNow(s.sky);
                wall.swapAt = s.swap;
                var at = P(s.u, -s.from);
                at.y = ground.SurfaceHeight(at.x, at.z);
                O.Valley.Player.Place(at, yaw);
                O.Valley.Camera.ResetView(yaw);
                yield return Wait(8);
                var cam = Camera.main;
                float dist = (back * (cam.transform.position - foot)).z;
                Log($"   {s.name}: the eye {-dist:0.0} m from the wall, {wall.FarNow} pieces far; fog share there {(fog ? fog.ShareAt(-dist) : -1f):0.00}; light {O.Clock.Light:0.00}; rock rule {Shader.GetGlobalVector("_GE_Rock")}");
                yield return Shot();
                File.WriteAllBytes($"{CliffOut}{s.name}.png", shot.EncodeToPNG());
            }

            // Art's own view (ART-CLIFF-1f, foot40_wayA): 25 m out, 40 m along the wall, eye 1.7 m up, 70 degrees wide, aimed at the way's middle
            O.Clock.Set(noon);
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            wall.swapAt = 210f;
            {
                var at = P(a.U + 40f, -25f);
                at.y = ground.SurfaceHeight(at.x, at.z);
                O.Valley.Player.Place(P(a.U + 60f, -30f), yaw);
                yield return Wait(8);
                var eye = new Vector3(at.x, Mathf.Max(at.y, foot.y) + 1.7f, at.z);
                Log($"   5_day_wayA_40m_along: the eye {eye.y - foot.y:0.0} m over the wall's foot; light {O.Clock.Light:0.00}; fog share at 25 / 47 / 100 m {(fog ? fog.ShareAt(25f) : -1f):0.00} / {(fog ? fog.ShareAt(47f) : -1f):0.00} / {(fog ? fog.ShareAt(100f) : -1f):0.00}");
                var t = Eye(eye, P(a.U, 3f) + Vector3.up * 12f, false);
                File.WriteAllBytes($"{CliffOut}5_day_wayA_40m_along.png", t.EncodeToPNG());
                Object.Destroy(t);
            }

            // does steep snow draw as grey rock? the same view of the snow alone, with the game's rock rule and without it
            O.Clock.Set(noon);
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            wall.swapAt = 0f;
            yield return Wait(4);
            var rule = Shader.GetGlobalVector("_GE_Rock");
            Say(rule.z > 0f, $"the game's rock rule is on ({rule})");
            foreach (var (name, pick) in new (string, System.Func<string, bool>)[] { ("caps", n => n.Contains("Snow_Cap")), ("end drifts", n => n.Contains("Snow_Skirt")), ("stand-in hill and banks", n => n == "hill") })
            {
                var rs = name.StartsWith("stand") ? new[] { hill } : wall.Parts.Where(p => pick(p.Name)).Select(p => p.Near).ToArray();
                foreach (var r in rs) r.gameObject.layer = 31;
                foreach (float u in name == "caps" ? new[] { -40f, 0f, 40f } : new[] { -80f, 80f })
                {
                    var eye = P(u * 0.9f, -28f) + Vector3.up * 30f;
                    var to = P(u, 4f) + Vector3.up * (name == "caps" ? 24f : 12f);
                    var on = Alone(eye, to, rule, true, out int all);
                    var off = Alone(eye, to, rule, false, out _);
                    int grey = 0;
                    for (int i = 0; i < on.Length; i++) if (off[i].grayscale - on[i].grayscale > 0.08f) grey++;
                    Log($"   grey rock on {name}, from 30 m off, u {u:0}: {100f * grey / Mathf.Max(1, all):0.0} % of what is seen of it ({all} pixels)");
                    var t = new Texture2D(960, 540, TextureFormat.RGB24, false);
                    t.SetPixels(on);
                    File.WriteAllBytes($"{CliffOut}rock_{name.Split(' ')[0]}_{u:0}.png", t.EncodeToPNG());
                }
                foreach (var r in rs) r.gameObject.layer = 0;
            }
            TerrainOne.DebugHud = true;
            yield return Play(false);
            Say(errors.Count == 0, $"errors logged: {errors.Count}{(errors.Count > 0 ? " (" + errors[0] + ")" : "")}");
        }

        /// <summary>The game's own camera moved for one picture, 1920 x 1080 and 70 degrees wide; clear = no fog and no veil</summary>
        static Texture2D Eye(Vector3 at, Vector3 to, bool clear)
        {
            var cam = Camera.main;
            var p = cam.transform.position;
            var r = cam.transform.rotation;
            float fov = cam.fieldOfView, far = cam.farClipPlane;
            bool fog = RenderSettings.fog;
            var veil = GameObject.Find("day fog veil");
            var vr = veil ? veil.GetComponent<MeshRenderer>() : null;
            bool vOn = vr && vr.enabled;
            cam.transform.position = at;
            cam.transform.LookAt(to);
            cam.fieldOfView = 2f * Mathf.Atan(Mathf.Tan(35f * Mathf.Deg2Rad) * 9f / 16f) * Mathf.Rad2Deg;
            cam.farClipPlane = Mathf.Max(far, 3000f);
            if (clear)
            {
                RenderSettings.fog = false;
                if (vr) vr.enabled = false;
            }
            var rt = RenderTexture.GetTemporary(1920, 1080, 24);
            var was = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            t.Apply();
            RenderTexture.active = null;
            cam.targetTexture = was;
            RenderTexture.ReleaseTemporary(rt);
            cam.transform.SetPositionAndRotation(p, r);
            cam.fieldOfView = fov;
            cam.farClipPlane = far;
            RenderSettings.fog = fog;
            if (vr) vr.enabled = vOn;
            return t;
        }

        static Color[] Alone(Vector3 eye, Vector3 to, Vector4 rule, bool on, out int all)
        {
            var go = new GameObject("alone");
            var cam = go.AddComponent<Camera>();
            cam.cullingMask = 1 << 31;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.magenta;
            cam.fieldOfView = 50f;
            cam.transform.position = eye;
            cam.transform.LookAt(to);
            bool fog = RenderSettings.fog;
            RenderSettings.fog = false;
            Shader.SetGlobalVector("_GE_Rock", on ? rule : Vector4.zero);
            var rt = RenderTexture.GetTemporary(960, 540, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(960, 540, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
            t.Apply();
            RenderTexture.active = null;
            cam.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);
            RenderSettings.fog = fog;
            Shader.SetGlobalVector("_GE_Rock", rule);
            var c = t.GetPixels();
            all = c.Count(q => !(q.r > 0.6f && q.g < 0.35f && q.b > 0.6f));
            Object.Destroy(t);
            Object.Destroy(go);
            return c;
        }

        // the hill behind and the end banks: the world has none here, so a mesh of the playground's own land stands in
        static MeshRenderer Hill(Vector3 foot, Quaternion into, Material snow)
        {
            const float g = 0.5f;
            int nu = 501, ny = 261;
            var v = new Vector3[nu * ny];
            var h = new float[nu * ny];
            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nu; i++)
                {
                    float u = -125f + i * g, y = -40f + j * g;
                    h[j * nu + i] = cLine.Height(u, y);
                    v[j * nu + i] = foot + into * new Vector3(u, h[j * nu + i] > 0.15f ? h[j * nu + i] : -4f, y);
                }
            var tri = new System.Collections.Generic.List<int>();
            for (int j = 0; j + 1 < ny; j++)
                for (int i = 0; i + 1 < nu; i++)
                {
                    int a = j * nu + i;
                    if (h[a] < 0.15f && h[a + 1] < 0.15f && h[a + nu] < 0.15f && h[a + nu + 1] < 0.15f) continue;
                    tri.AddRange(new[] { a, a + nu, a + 1, a + 1, a + nu, a + nu + 1 });
                }
            var m = new Mesh { name = "hill", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            m.vertices = v;
            m.uv = Enumerable.Repeat(Vector2.one, v.Length).ToArray();
            m.uv2 = new Vector2[v.Length];
            m.colors = Enumerable.Repeat(Color.white, v.Length).ToArray();
            m.triangles = tri.ToArray();
            m.RecalculateNormals();
            m.RecalculateBounds();
            var go = new GameObject("hill");
            go.AddComponent<MeshFilter>().sharedMesh = m;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = snow;
            return r;
        }
    }
}
