using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch
{
    // WORLD-CW-18 (Lead 12-23): the wreck can be searched. Dead crew, lockers and kit bags at the Level Designer's places: aim at one
    // within reach and hold F (the frozen soldier's 1.5 s). What each holds comes from ONE table, CrashWatchSettings.finds (the ammo
    // cases are rows of the same table; a case is a tap of F and is laid by the patrol). The things only enter the pack: what a coat,
    // a tin, a flare or a blanket DOES is not decided and not built. Art's grey models (CrashField v01_grey, approved).
    [DefaultExecutionOrder(-490)] // before the Loop's inventory reads F
    public sealed class CrashWatchSearch : MonoBehaviour
    {
        public static CrashWatchSearch I { get; private set; }
        CrashWatchRig r; CrashWatchSettings S => r.S;
        OneRig one; WoodFireRig fire; LoopInventory inv;
        public sealed class Spot { public CrashWatchSettings.Find Row; public Transform Root; public Vector3 At; public bool Searched; public Renderer[] Look; public readonly List<(string word, int n)> Left = new List<(string, int)>(); public string Got = ""; public float MovedM; }
        public readonly List<Spot> Spots = new List<Spot>();
        public Spot Aimed { get; private set; }
        public float HoldT { get; private set; }
        public int Searches { get; private set; }
        public int MarkersHidden { get; private set; }
        public string LastSaid { get; private set; } = "";
        public string Note { get; private set; } = "";
        Material mat, done; System.Func<bool> fPrev; bool fHooked; int tookFrame = -1; bool needUp, laid; float beganAt;

        public static void Lay(CrashWatchRig rig)
        {
            var s = rig.GetComponent<CrashWatchSearch>();
            bool want = rig.S && rig.S.searchOn && !CrashWatchPatrol.ProbeOff && rig.CrashLaid;
            if (!want) { if (s) Destroy(s); return; }
            if (!s) s = rig.gameObject.AddComponent<CrashWatchSearch>();
            s.r = rig; s.Begin();
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        float G(float x, float z) => r.T.Ground != null && r.T.Ground.Contains(x, z) ? r.T.Ground.SurfaceHeight(x, z) : r.T.Gen.Height(x, z);

        public static string ModelOf(CrashWatchSettings.FindModel m) => m == CrashWatchSettings.FindModel.CrewSlumped ? "CF_Crewman_Slumped" : m == CrashWatchSettings.FindModel.CrewSide ? "CF_Crewman_Side"
            : m == CrashWatchSettings.FindModel.LockerStanding ? "CF_Locker_Standing" : m == CrashWatchSettings.FindModel.LockerDown ? "CF_Locker_Down" : m == CrashWatchSettings.FindModel.KitBag ? "CF_KitBag" : "CF_AmmoCase_Closed";
        public static string WordOf(CrashWatchSettings.FindModel m) => m == CrashWatchSettings.FindModel.CrewSlumped || m == CrashWatchSettings.FindModel.CrewSide ? "a dead crewman"
            : m == CrashWatchSettings.FindModel.LockerStanding || m == CrashWatchSettings.FindModel.LockerDown ? "a locker" : m == CrashWatchSettings.FindModel.KitBag ? "a kit bag" : "an ammo case";
        // "coat", "matches x2, cloth": the table's own words
        public static List<(string word, int n)> Parse(string holds)
        {
            var list = new List<(string, int)>(); if (string.IsNullOrWhiteSpace(holds)) return list;
            foreach (var raw in holds.Split(','))
            {
                string w = raw.Trim().ToLowerInvariant(); if (w.Length == 0) continue; int n = 1; int x = w.LastIndexOf(" x");
                if (x > 0 && int.TryParse(w.Substring(x + 2), out int k)) { n = Mathf.Max(1, k); w = w.Substring(0, x).Trim(); }
                list.Add((w, n));
            }
            return list;
        }
        // gives what fits; what does not fit stays in the list. Words the game knows: magazine (the rifle's spare), matches, cloth (the
        // frozen soldier's cloth scrap). Any other word enters the pack under its own name and does nothing yet
        public static string Give(List<(string word, int n)> left, LoopInventory inv, LoopGun gun, out int got)
        {
            got = 0; var said = new List<string>();
            for (int i = 0; i < left.Count; i++)
            {
                var (w, n) = left[i]; int g = 0;
                if (w == "magazine" || w == "magazines") { if (gun) g = gun.TopUpRifle(n); }
                else if (inv && inv.Inv != null)
                {
                    string id = w == "matches" || w == "match" ? LoopInventory.Match : w == "cloth" ? "scrap" : w;
                    for (int k = 0; k < n; k++) { if (inv.Inv.Add(id, id) < 0) break; g++; }
                }
                if (g > 0) { said.Add(w == "magazine" || w == "magazines" ? $"{g} rifle magazine{(g == 1 ? "" : "s")}" : g > 1 ? $"{w} x{g}" : w); got += g; }
                left[i] = (w, n - g);
            }
            left.RemoveAll(x => x.n <= 0);
            return string.Join(", ", said);
        }

        void Begin()
        {
            Clear(); I = this; one = FindAnyObjectByType<OneRig>(); fire = FindAnyObjectByType<WoodFireRig>(); inv = FindAnyObjectByType<LoopInventory>();
            if (!fHooked) { fHooked = true; fPrev = LoopInventory.FClaimed; LoopInventory.FClaimed = () => (fPrev != null && fPrev()) || Aimed != null || tookFrame == Time.frameCount; }
            laid = false; beganAt = Time.time;
        }
        // laid once the hull night is (its fire, his place and the pile must be known), or after a short wait
        public bool Laid => laid;
        void LaySpots()
        {
            laid = true;
            if (!r.LdOk || S.finds == null) { Note = "the plan's points are missing: nothing to search laid"; return; }
            var sh = Shader.Find("Universal Render Pipeline/Lit");
            if (!mat) mat = new Material(sh) { name = "Crash find (grey-box)", color = new Color(0.36f, 0.37f, 0.38f) };
            if (!done) done = new Material(sh) { name = "Crash find, searched (grey-box)", color = new Color(0.17f, 0.175f, 0.18f) };
            foreach (var row in S.finds)
            {
                if (row == null || row.model == CrashWatchSettings.FindModel.AmmoCase) continue; // the cases: the patrol lays them (a tap of F)
                var src = Resources.Load<GameObject>("CrashWatch/" + ModelOf(row.model)); if (!src) { Debug.LogError("CW-18: model missing: " + ModelOf(row.model)); continue; }
                var p = r.Ld(row.at); var p0 = p;
                // never on a fire, on his place in the hull or on the pile: aside by the least that clears them
                float Near(Vector3 q)
                {
                    float m = 1e9f; for (int i = 0; i < r.FirePoints.Count; i++) m = Mathf.Min(m, Flat(r.FirePoints[i] - q).magnitude);
                    if (r.HullNightLaid) { m = Mathf.Min(m, Flat(r.HullFireAt - q).magnitude, Flat(r.HullBodyAt - q).magnitude, Flat(r.PileAt - q).magnitude); }
                    foreach (var o in Spots) m = Mathf.Min(m, Flat(o.At - q).magnitude + 0.8f);
                    // never inside a wreck part (a wing root, an engine, a crate)
                    float qy = G(q.x, q.z); if (Physics.Raycast(new Vector3(q.x, qy + 1.5f, q.z), Vector3.down, out var qh, 1.6f, ~0, QueryTriggerInteraction.Ignore) && qh.point.y > qy) qy = qh.point.y;
                    if (Physics.CheckCapsule(new Vector3(q.x, qy + 0.45f, q.z), new Vector3(q.x, qy + 0.9f, q.z), 0.3f, ~0, QueryTriggerInteraction.Ignore)) return 0f;
                    return m;
                }
                if (Near(p) < S.findClearM) { bool ok = false; for (float m = 0.5f; m <= 4f && !ok; m += 0.5f) for (int a = 0; a < 12 && !ok; a++) { var q = p0 + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * m; if (Near(q) >= S.findClearM) { p = q; ok = true; } } }
                float y = G(p.x, p.z);
                // inside the hull it lies on the floor, not under it
                if (Physics.Raycast(new Vector3(p.x, y + 1.5f, p.z), Vector3.down, out var hit, 1.6f, ~0, QueryTriggerInteraction.Ignore) && hit.point.y > y) y = hit.point.y;
                var root = new GameObject($"Find: {row.name}").transform; root.SetPositionAndRotation(new Vector3(p.x, y, p.z), Quaternion.Euler(0f, (row.at.x * 53f + row.at.y * 17f) % 360f, 0f));
                var go = Instantiate(src, root, false); go.name = ModelOf(row.model); foreach (var col in go.GetComponentsInChildren<Collider>(true)) Destroy(col);
                var sp = new Spot { Row = row, Root = root, At = root.position + Vector3.up * 0.35f, Look = go.GetComponentsInChildren<Renderer>(true), MovedM = Flat(p - p0).magnitude };
                foreach (var mr in sp.Look) mr.sharedMaterial = mat;
                sp.Left.AddRange(Parse(row.holds)); Spots.Add(sp);
            }
            // the model's own orange markers where a real prop now lies are put away (no double)
            MarkersHidden = 0;
            if (r.CrashRoot) foreach (var t in r.CrashRoot.GetComponentsInChildren<Transform>(true))
            {
                var mr = t.GetComponent<Renderer>(); if (!mr || !mr.enabled) continue;
                // the stand-in crew and lockers: the real grey props lie at the plan's places now
                if (t.name.StartsWith("MRK_Crew_") || t.name.EndsWith("Locker")) { mr.enabled = false; MarkersHidden++; }
            }
            Debug.Log($"CW-18 search: {Spots.Count} places to search laid; {MarkersHidden} of the model's markers put away");
        }
        void Clear() { foreach (var s in Spots) if (s.Root) Destroy(s.Root.gameObject); Spots.Clear(); Aimed = null; HoldT = 0f; Searches = 0; }
        void OnDestroy() { if (fHooked) { LoopInventory.FClaimed = fPrev; fHooked = false; } Clear(); if (I == this) I = null; }

        public Spot InAim()
        {
            if (!one || one.Valley == null || !one.Valley.Player) return null;
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; if (!cam) return null;
            var me = one.Valley.Player.transform.position; Spot best = null; float ba = S.searchAimDeg;
            foreach (var s in Spots)
            {
                if (s.Searched || Flat(s.At - me).magnitude > S.searchReachM || Mathf.Abs(s.At.y - me.y) > 2.2f) continue;
                float a = Vector3.Angle(cam.transform.forward, s.At - cam.transform.position); if (a < ba) { ba = a; best = s; }
            }
            return best;
        }
        public string Search(Spot s)
        {
            if (s == null || s.Searched) return "";
            tookFrame = Time.frameCount; HoldT = 0f; needUp = true;
            bool empty = s.Left.Count == 0; string got = Give(s.Left, inv, CrashWatchPatrol.I ? CrashWatchPatrol.I.Gun : null, out int n);
            if (got.Length > 0) s.Got = s.Got.Length > 0 ? s.Got + ", " + got : got;
            if (s.Left.Count == 0) { s.Searched = true; Searches++; foreach (var mr in s.Look) if (mr) mr.sharedMaterial = done; } // seen: it goes dark, searched
            Sfx.Play("pickup_rustle", s.At, 1f, 0.8f);
            LastSaid = empty ? $"{WordOf(s.Row.model)}: nothing" : s.Left.Count == 0 ? $"found: {got}" : n > 0 ? $"found: {got} (no room for the rest)" : "no room in the pack";
            if (fire) fire.Say(LastSaid, 4f);
            return got;
        }

        void Update()
        {
            if (!r || !r.CrashLaid || one == null) return;
            if (!laid) { if (S.hullNight && !r.HullNightLaid && Time.time - beganAt < 40f) return; LaySpots(); }
            var best = InAim(); if (best != Aimed) HoldT = 0f; Aimed = best;
            var kb = Keyboard.current; bool hold = kb != null && kb.fKey.isPressed;
            if (!hold) needUp = false;
            if (Aimed == null || !hold || needUp) { HoldT = 0f; return; }
            HoldT += Time.deltaTime; if (HoldT >= S.searchHoldS) Search(Aimed);
        }
        // HUD-1 step 2: for the one HUD
        public string SearchWord => Aimed == null ? "" : HoldT > 0f ? "searching" : $"{WordOf(Aimed.Row.model)}: hold to search";
        public float SearchShare => Aimed == null ? -1f : Mathf.Clamp01(HoldT / Mathf.Max(0.1f, S.searchHoldS));
        void OnGUI()
        {
            if (Aimed == null || GE.Survival.Core.OldHud.Off) return;
            var st = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerCenter, fontSize = 15 }; st.normal.textColor = new Color(1f, 1f, 1f, 0.8f);
            GUI.Label(new Rect(0f, Screen.height * 0.5f + 40f, Screen.width, 24f), HoldT > 0f ? "searching..." : $"{WordOf(Aimed.Row.model)}: hold F to search", st);
            if (HoldT > 0f) { float w = 120f, k = Mathf.Clamp01(HoldT / Mathf.Max(0.1f, S.searchHoldS)); var bar = new Rect((Screen.width - w) * 0.5f, Screen.height * 0.5f + 68f, w, 4f); GUI.color = new Color(1f, 1f, 1f, 0.25f); GUI.DrawTexture(bar, Texture2D.whiteTexture); GUI.color = new Color(1f, 1f, 1f, 0.85f); GUI.DrawTexture(new Rect(bar.x, bar.y, w * k, 4f), Texture2D.whiteTexture); GUI.color = Color.white; }
        }
    }
}
