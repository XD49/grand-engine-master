using System.Collections.Generic;
using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch
{
    // ONE-WORLD-1 (director 12-25, by the Lead): the first gun is the rifle of today, LYING IN THE HULL to be picked up with its first magazine;
    // no gun in his hands at the start. The spare magazines live in the PACK as a stacking item ("magazine"), no separate cap:
    //   the gun's own spare counter (LoopGun.RifleMags) is only a mirror of the pack's count, set by me each frame;
    //   a reload takes one from the pack; no magazine in the pack = no reload;
    //   an ammo case and a sleeper's box give pack items; a tap of F (or standing at the box) tops the pack up to spareMagsMax (6) and stops;
    //   holding F takes more, as far as the pack has room (switch HoldFTakesMore, ON); "no room in the pack" when it is full.
    // Two live numbers: CrashWatchSettings.spareMagsMax (the top-up, 6) and magStack (how many lie in one place of the pack, 6).
    public sealed partial class CrashWatchPatrol
    {
        public const string MagId = "magazine";
        public static bool RifleInHull = true;      // live switch, ON
        public static bool HoldFTakesMore = true;   // live switch, ON
        public static bool ProbeRifleInHand;        // a gate's: FORCED, the rifle in his hands at the start as before
        public const float RifleReachM = 1.6f, HoldAfterS = 0.5f, HoldBeatS = 0.4f;
        public bool HasRifle { get; private set; } public bool RifleLies => rifleLie; public Vector3 RifleAt { get; private set; } public float RifleTakenAtS { get; private set; } = -1f;
        public int PackMags => inv && inv.Inv != null ? inv.Inv.CountOf(MagId) : 0;
        public int MagsUsed { get; private set; } public int MagsNoRoom { get; private set; }
        Transform rifleBody; /* the rifle alone, without its plate, beam and glow */ Transform rifleLie; int mirror = -1; GE.Survival.Inventory.Inventory stackOn; float fDownT = -1f, holdBeatT = -9f;

        // the new body draws its own rifle and keeps it on his back when it is not in his hands (Loop/WorldPlayer): hidden till he takes the one in the hull
        Renderer[] bodyRifle; public bool BodyRifleShown { get; private set; } = true;
        Transform BodyRifleT() { var wp = WorldPlayer.I; var mix = wp && wp.Rig ? wp.Rig.Mix : null; return mix ? mix.Rifle : null; }
        void BodyRifle(bool show)
        {
            var t = BodyRifleT(); if (!t) return; if (bodyRifle == null || bodyRifle.Length == 0 || !bodyRifle[0]) { var l = new System.Collections.Generic.List<Renderer>(t.GetComponentsInChildren<Renderer>(true)); var h = Gun ? Gun.Held : null; if (h && h != t) l.AddRange(h.GetComponentsInChildren<Renderer>(true)); bodyRifle = l.ToArray(); }
            // 12-25: forceRenderingOff, not enabled: the body's own code turns its rifle's renderers on again (the Lead's still showed it on his back)
            foreach (var rd in bodyRifle) if (rd) { if (show && !rd.enabled) rd.enabled = true; if (rd.forceRenderingOff == show) rd.forceRenderingOff = !show; } BodyRifleShown = show;
        }
        // what is really drawn of a rifle on his body, read from the renderers themselves (a gate's)
        public int BodyRifleDrawn() { int n = 0; var t = BodyRifleT(); if (t) foreach (var rd in t.GetComponentsInChildren<Renderer>(true)) if (rd.enabled && rd.gameObject.activeInHierarchy && !rd.forceRenderingOff) n++; var h = Gun ? Gun.Held : null; if (h && h != t) foreach (var rd in h.GetComponentsInChildren<Renderer>(true)) if (rd.enabled && rd.gameObject.activeInHierarchy && !rd.forceRenderingOff) n++; return n; }
        public float RifleLieLongM { get; private set; } public bool RifleOnWayIn { get; private set; } public bool RifleOutside { get; private set; } public float RifleMouthM { get; private set; } public Vector3 RifleSeenFrom { get; private set; }
        // the pack drew the word "magazine" (the office 12-25): a stand-in picture, drawn here, until Art's. Only where the HUD's own look has none.
        readonly Dictionary<GE.Survival.Inventory.InventoryView, System.Func<string, Texture>> iconOn = new Dictionary<GE.Survival.Inventory.InventoryView, System.Func<string, Texture>>(); float iconNext; static Texture2D magPic;
        public int IconHooks { get; private set; }
        void IconHook()
        {
            if (Time.unscaledTime < iconNext) return; iconNext = Time.unscaledTime + 0.5f;
            foreach (var v in FindObjectsByType<GE.Survival.Inventory.InventoryView>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (iconOn.TryGetValue(v, out var mine) && v.IconOf == mine) continue; var prev = v.IconOf;
                System.Func<string, Texture> f = id => { var t = prev != null ? prev(id) : null; return t || id != MagId ? t : MagPicture(); };
                v.IconOf = f; iconOn[v] = f; IconHooks++;
            }
        }
        public static Texture2D MagPicture()
        {
            if (magPic) return magPic; const int N = 64; magPic = new Texture2D(N, N, TextureFormat.RGBA32, false) { name = "magazine (stand-in picture)", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color32[N * N]; Color32 steel = new Color32(150, 153, 146, 255), dark = new Color32(52, 55, 56, 255), lip = new Color32(196, 172, 110, 255);
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                // a box magazine, bent a little forward: 20 px wide, 48 px tall, the round's brass at its top
                float v = y - 8f, bend = 0.0045f * (v - 24f) * (v - 24f), u = x - (22f + bend); Color32 c = new Color32(0, 0, 0, 0);
                if (v >= 0f && v < 48f && u >= 0f && u < 20f)
                {
                    bool edge = u < 2f || u >= 18f || v < 2f || v >= 46f, rib = v > 8f && v < 40f && ((int)v % 8) == 0 && u > 4f && u < 16f;
                    c = edge || rib ? dark : steel; if (v >= 44f && v < 46f && u >= 3f && u < 17f) c = lip;
                }
                px[y * N + x] = c;
            }
            magPic.SetPixels32(px); magPic.Apply(false, false); return magPic;
        }
        void StackHook()
        {
            if (!inv || inv.Inv == null || stackOn == inv.Inv) return; stackOn = inv.Inv; var prev = stackOn.StackOf; var set = S;
            stackOn.StackOf = id => id == MagId ? Mathf.Max(1, set.magStack) : prev(id);
        }
        /// <summary>magazines into the pack, one by one, up to `to` in the pack (-1: as far as it has room). Returns how many went in</summary>
        public int AddMags(int n, int to = -1)
        {
            if (!inv || inv.Inv == null) return 0; StackHook(); int g = 0;
            for (int k = 0; k < n; k++)
            {
                if (to >= 0 && inv.Inv.CountOf(MagId) >= to) break;
                if (CrashWatchSearch.PackTakes != null && !CrashWatchSearch.PackTakes(inv.Inv, MagId)) { MagsNoRoom++; break; }
                if (inv.Inv.Add(MagId, MagId) < 0) { MagsNoRoom++; break; }
                g++;
            }
            if (g > 0 && Gun) { mirror = -1; MirrorMags(); }
            return g;
        }
        // the gun's counter follows the pack. It fell since my last look: a reload took one (or a gate handed them over): out of the pack. It rose: someone topped the gun up the old way: into the pack
        void MirrorMags()
        {
            IconHook(); DropNameTick(); if (!Gun || !inv || inv.Inv == null) return; StackHook();
            if (mirror >= 0 && Gun.RifleMags < mirror) { int used = mirror - Gun.RifleMags; for (int k = 0; k < used; k++) if (inv.Inv.Remove(MagId)) MagsUsed++; }
            else if (mirror >= 0 && Gun.RifleMags > mirror) { int more = Gun.RifleMags - mirror; mirror = -1; for (int k = 0; k < more; k++) if (inv.Inv.Add(MagId, MagId) < 0) break; }
            Gun.rifleSpareMax = 999; Gun.HandOverRifle(); Gun.TopUpRifle(inv.Inv.CountOf(MagId)); mirror = Gun.RifleMags;
        }

        // the rifle outside at the hull's mouth (first it lay on the hull floor, a step from his place)
        public static Color RiflePale = new Color(0.66f, 0.67f, 0.63f); public static float RifleGlowIntensity = 0.25f, RifleGlowRangeM = 1.2f; static Material rifleMat; public bool RifleLiesFree { get; private set; }
        /// <summary>the drop beam's colour is the rifle's rarity colour (Tables/rarities.csv; the director 12-30: the first rifle is a normal one, so white; it was the ammo boxes' teal)</summary>
        public static Color DropBeam { get { var st = CrashWatchRig.I ? CrashWatchRig.I.S : null; int k = st != null ? Mathf.Clamp(Mathf.RoundToInt(st.dropRifleRarity), 0, 3) : 0; return GE.Survival.Items.Rarities.Colour(k == 0 ? "normal" : k == 1 ? "rare" : k == 2 ? "special" : "unique", out var c) ? c : new Color(0.88f, 0.9f, 0.92f); } }
        LineRenderer dropEdge; // white on white day fog: a soft dark edge behind the beam, as wide as BeamEdgeW beams (drop.beam_edge, 0 = none)
        public static readonly Color EdgeDark = new Color(0.05f, 0.07f, 0.1f); public const float BeamEdgeW = 4f;
        public const float BeamW0 = 0.28f, BeamW1 = 0.06f, BeamPulseS = 2.6f, BeamWakeM = 14f; LineRenderer dropGlow; Transform dropFoot; Material dropFootMat; float beamTopA; bool beamRaised; public const float DropBeamM = 3.2f; public bool RifleFireLit { get; private set; } Transform dropName; LineRenderer dropBeam;
        /// <summary>a fire's light reaches this spot (the hull fire first, then the crash's own fires): within 9 m of it and no part of the wreck or a bank on the straight line between</summary>
        public bool FireReaches(Vector3 q) { var fires = new List<Vector3> { r.HullFireAt }; fires.AddRange(r.ModelFires); foreach (var f in fires) { var a = f + Vector3.up * 0.6f; var b = q + Vector3.up * 0.2f; var d = b - a; if (d.magnitude > 9f) continue; bool cut = false; foreach (var h in Physics.RaycastAll(a, d.normalized, d.magnitude, ~0, QueryTriggerInteraction.Ignore)) if (h.collider.name == "PLUG_snow" || CrashWatchRig.WalkBank(h.collider) || r.WalkHit(h.collider)) { cut = true; break; } if (!cut) { RifleLitBy = f == r.HullFireAt ? "the hull fire" : "a crash fire"; RifleLitM = d.magnitude; return true; } } return false; }
        public string RifleLitBy = ""; public float RifleLitM;
        /// <summary>the Lead 12-25: the beam must be seen from where he wakes. On seed 1 a ridge of ground hid all 3.2 m of it. As the black lifts the beam is raised until its top 2 m stand in a clear line from his camera (never lowered, 24 m at most); a raised beam keeps some light at its top</summary>
        public float DropBeamTopM { get; private set; } = DropBeamM;
        public void BeamSeenFrom(Vector3 eye, string when)
        {
            if (!dropBeam) return; var b = dropBeam.GetPosition(0); b.y -= 0.12f; float h = DropBeamM; bool clear = false;
            for (; h <= 24f; h += 0.5f) { if (!Physics.Linecast(eye, b + Vector3.up * (h - 2f), ~0, QueryTriggerInteraction.Ignore)) { clear = true; break; } }
            if (!clear) h = 24f; h = Mathf.Max(h, BeamWakeM); DropBeamTopM = h; // the Lead 12-26: seeds 2 and 3 showed a small tip in the hull fire's glow; as the black lifts the beam always stands BeamWakeM high, well over that glow
            if (h > DropBeamM) { dropBeam.SetPosition(1, b + Vector3.up * h); beamTopA = 0.85f; beamRaised = true; }
            Debug.Log($"CW rifle beam: {when}, his camera {(b - eye).magnitude:0.0} m from the rifle: the beam stands {h:0.0} m high ({(h > DropBeamM ? "raised from " + DropBeamM.ToString("0.0") + " m over the ground between" : "as laid")}; its top 2 m in a clear line from his camera: {clear})");
        }
        /// <summary>how much wider than at 8 m the drop beam is drawn from dm metres off. It stops widening at capM (drop.beam_grow_cap_m; 0 = no cap): uncapped it was 19 m wide with a 68 m glow at 540 m, a lighthouse</summary>
        public static float BeamGrow(float dm, float capM) => Mathf.Max(1f, (capM > 0f ? Mathf.Min(dm, capM) : dm) / 8f);
        void DropNameTick() { if (!dropName) return; var cam = Camera.main; if (!cam) return; if (dropBeam) { float dm = (dropBeam.GetPosition(0) - cam.transform.position).magnitude, k = BeamGrow(dm, S.dropBeamGrowCapM); dropBeam.startWidth = BeamW0 * k; dropBeam.endWidth = (beamRaised ? BeamW0 * 0.7f : BeamW1) * k; /* raised over a ridge, only its top is seen from where he wakes: the top stays wide and bright (seed 2: a thin pale tip beside the fire) */ float pu = 0.72f + 0.28f * Mathf.Sin(Time.time * 2f * Mathf.PI / BeamPulseS); /* a slow pulse: the light breathes between 0.44 and 1 */ var c0 = DropBeam; c0.a = 0.9f * pu; var c1 = DropBeam; c1.a = beamTopA * pu; dropBeam.startColor = c0; dropBeam.endColor = c1; float edAll = r ? r.S.dropBeamEdge : 0f, light = one != null && one.Clock != null ? GE.Survival.One.DayClock.Daylight(one.Clock.S, one.Clock.T) : 0f, soft = edAll > 0f ? 1f - 0.9f * light : 1f; /* the white glow is the night's, the dark edge the day's: together they cancelled each other on white fog */ if (dropGlow) { dropGlow.startWidth = BeamW0 * 3.6f * k; dropGlow.endWidth = (beamRaised ? BeamW0 * 0.7f : BeamW1) * 3.6f * k; var g0 = DropBeam; g0.a = 0.3f * pu * soft; var g1 = DropBeam; g1.a = beamTopA * 0.3f * pu * soft; dropGlow.startColor = g0; dropGlow.endColor = g1; dropGlow.SetPosition(1, dropBeam.GetPosition(1)); } if (dropEdge) { float ed = edAll * light; dropEdge.enabled = ed > 0f; dropEdge.startWidth = dropBeam.startWidth * BeamEdgeW; dropEdge.endWidth = dropBeam.endWidth * BeamEdgeW; var e0 = EdgeDark; e0.a = ed; var e1 = EdgeDark; e1.a = ed * beamTopA; dropEdge.startColor = e0; dropEdge.endColor = e1; dropEdge.SetPosition(0, dropBeam.GetPosition(0)); dropEdge.SetPosition(1, dropBeam.GetPosition(1)); } if (dropFoot) { dropFoot.rotation = cam.transform.rotation; dropFoot.localScale = Vector3.one * 1.5f * k; var f0 = DropBeam; f0.a = 0.55f * pu; dropFootMat.color = f0; } } /* the Lead 12-25: the beam must be seen from the wake spot (19 to 35 m). Past 8 m it widens with the distance, so it keeps the width on the screen it has at 8 m; nearer it is as accepted */ if (dropBeam) { var b0 = dropBeam.GetPosition(0); var rt = Flat(cam.transform.right).normalized; float dm2 = (b0 - cam.transform.position).magnitude, k2 = BeamGrow(dm2, S.dropBeamGrowCapM); dropName.position = new Vector3(b0.x, b0.y + 0.63f, b0.z) + rt * (BeamW0 * 3.6f * k2 * 0.5f + 0.42f); /* the office 12-26: the beam ran through the word and hid its F. The word stands beside the beam's glow, on his right */ } dropName.rotation = Quaternion.LookRotation(dropName.position - cam.transform.position, Vector3.up); }
        void LayRifle()
        {
            var body = r.HullBodyAt; var away = Flat(body - r.HullFireAt); away = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward; Vector3 best = body + away * 0.9f; float bestD = -1f;
            for (int k = 0; k < 12; k++)
            {
                var q = body + Quaternion.Euler(0f, k * 30f, 0f) * away * 0.9f; float y = r.StandY(q.x, q.z); if (Mathf.Abs(y - body.y) > 0.4f || !r.StandFree(q.x, y, q.z, 1.0f, out _)) continue;
                float d = Flat(q - r.HullFireAt).magnitude; if (d > bestD) { bestD = d; best = new Vector3(q.x, y, q.z); }
            }
            if (bestD < 0f) best.y = body.y;
            var root = new GameObject("Rifle (lying in the hull)").transform; root.position = best + Vector3.up * 0.06f; root.rotation = Quaternion.Euler(0f, Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg + 70f, 90f);
            var held = BodyRifleT(); if (!held) held = Gun.Held;
            if (held)
            {
                var copy = Instantiate(held.gameObject, root, false); copy.name = "rifle (a copy of the one he holds)"; rifleBody = copy.transform; copy.SetActive(true); copy.transform.localPosition = Vector3.zero; copy.transform.localRotation = Quaternion.identity; copy.transform.localScale = held.lossyScale;
                foreach (var mb in copy.GetComponentsInChildren<MonoBehaviour>(true)) Destroy(mb); foreach (var col in copy.GetComponentsInChildren<Collider>(true)) Destroy(col); foreach (var rd in copy.GetComponentsInChildren<Renderer>(true)) rd.enabled = true;
                // 12-25, the Lead's gate: pale, like the magazines, so its shape reads against the dark floor from his place
                if (!rifleMat) { var sh = Shader.Find("Universal Render Pipeline/Lit"); rifleMat = new Material(sh) { name = "Rifle lying (pale steel, as the magazines)", color = RiflePale }; rifleMat.SetFloat("_Smoothness", 0.25f); }
                foreach (var rd in copy.GetComponentsInChildren<Renderer>(true)) { var ms = rd.sharedMaterials; for (int k = 0; k < ms.Length; k++) ms[k] = rifleMat; rd.sharedMaterials = ms; rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
                Transform ba = null, sk = null; foreach (var t in copy.GetComponentsInChildren<Transform>(true)) { if (t.name == "barrel") ba = t; else if (t.name == "stock") sk = t; }
                Vector3 Lon() { if (!ba || !sk) return Vector3.zero; var rdB = ba.GetComponent<Renderer>(); var rdS = sk.GetComponent<Renderer>(); return Flat((rdB ? rdB.bounds.center : ba.position) - (rdS ? rdS.bounds.center : sk.position)); }
                Bounds Box() { var bb = new Bounds(root.position, Vector3.zero); bool any = false; foreach (var rd in copy.GetComponentsInChildren<Renderer>()) { if (!any) { bb = rd.bounds; any = true; } else bb.Encapsulate(rd.bounds); } return bb; }
                // its length along `along`, its middle over `at`, its lowest point on the floor
                void Put(Vector3 at, Vector3 along) { var lon = Lon(); if (lon.sqrMagnitude > 0.0001f && along.sqrMagnitude > 0.0001f) root.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(lon, along, Vector3.up), Vector3.up) * root.rotation; Physics.SyncTransforms(); var bb = Box(); root.position += new Vector3(at.x - bb.center.x, at.y + 0.02f - bb.min.y, at.z - bb.center.z); }
                var want = Flat(best - body); if (want.sqrMagnitude < 0.01f) want = away; want.Normalize();
                { var l0 = Lon(); if (l0.sqrMagnitude > 0.0001f) root.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(l0, want, Vector3.up), Vector3.up) * root.rotation; var b0 = Box(); RifleLieLongM = Mathf.Max(b0.size.x, b0.size.z); }
                // a place where the whole of it lies free: no seat, wall or rack within its length (12-25: the muzzle lay against a seat). Nearest his place first, the line away from the fire first.
                bool Fits(Vector3 at, Vector3 along) => RifleFits(at, along); // the floor itself is a part of the hull: the standing test (0.3 m round, from 0.15 m up) at its middle and both ends
                bool found = false; Vector3 at1 = body + want * 0.6f, along1 = want; at1.y = r.StandY(at1.x, at1.z);
                // 12-25, the Lead's gate (from his hull place his camera sees it in 0 of 12 directions: the rack and the wall stand between): first choice is ON HIS WAY IN,
                // on the walked way from the wood pile to his hull place, 1.2 to 3 m before his place, so it lies before his feet as he comes in
                // 12-25, the Lead (the honest still showed walls and his back, no floor: inside the hull his camera cannot show it): OUTSIDE, on the open ground at the hull's mouth,
                // on his way in from where he wakes, 1 to 2 m before the first step that is inside (steel under him or over him), open sky over it, 1.5 m of free ground wide, not by a closed gap
                { var way = r.WayOnFoot(r.SpawnAt, body); int tried = 0, mouth = -1; bool Inside(Vector3 q) => RifleInside(q);
                  if (way != null && way.Count > 3) { for (int k = 0; k < way.Count; k++) if (Inside(way[k])) { mouth = k; break; } if (mouth < 0) mouth = way.Count - 1;
                    for (int need = 1; need >= 0 && !found; need--) /* first only where the hull fire's light reaches it (the Lead 12-25), then anywhere */
                    foreach (var (lo, hi) in new[] { (1f, 2f), (2f, 3.5f), (0.5f, 1f), (3.5f, 6f) }) { float run = 0f; for (int k = mouth; k > 0 && !found; k--) { run += Flat(way[k] - way[k - 1]).magnitude; if (run < lo) continue; if (run > hi) break; var q = way[k - 1]; var dir = Flat(way[k] - way[k - 1]); if (dir.sqrMagnitude < 0.0001f || Inside(q) || !r.BodyFree(q.x, q.y, q.z, 1.8f, 0.75f, out _)) continue; if (need == 1 && !FireReaches(q)) continue; bool byPlug = false; foreach (var pg in r.PlugAt) if (Flat(pg - q).sqrMagnitude < 1.5f * 1.5f) { byPlug = true; break; } if (byPlug) continue; dir.Normalize();
                        foreach (var along in new[] { Vector3.Cross(Vector3.up, dir), dir }) { tried++; if (!Fits(q, along)) continue; at1 = q; along1 = along; found = true; RifleOnWayIn = true; RifleOutside = true; RifleMouthM = run; RifleFireLit = need == 1; float back = 0f; RifleSeenFrom = way[0]; for (int j = k - 1; j > 0; j--) { back += Flat(way[j] - way[j - 1]).magnitude; if (back >= 3f) { RifleSeenFrom = way[j - 1]; break; } } break; } } if (found) break; } }
                  Debug.Log($"CW rifle: the way in from where he wakes: {(way == null ? "none found" : way.Count + " points, the first inside the hull is point " + mouth)}; {tried} lies tried; outside at the hull's mouth: {found}"); }
                if (!found)
                { var way = r.WayOnFoot(r.PileAt, body); int tried = 0; if (way != null && way.Count > 3) { float run = 0f; for (int k = way.Count - 1; k > 0 && !found; k--) { run += Flat(way[k] - way[k - 1]).magnitude; if (run < 1.2f) continue; if (run > 3f) break; var q = way[k - 1]; var dir = Flat(way[k] - way[k - 1]); if (dir.sqrMagnitude < 0.0001f || Flat(q - r.HullFireAt).magnitude < 0.9f) continue; dir.Normalize();
                        foreach (var along in new[] { Vector3.Cross(Vector3.up, dir), dir }) { tried++; if (!Fits(q, along)) continue; at1 = q; along1 = along; found = true; RifleOnWayIn = true; float back = 0f; RifleSeenFrom = way[0]; for (int j = k - 1; j > 0; j--) { back += Flat(way[j] - way[j - 1]).magnitude; if (back >= 2.5f) { RifleSeenFrom = way[j - 1]; break; } } break; } } }
                  Debug.Log($"CW rifle: the way in from the pile at ({r.PileAt.x:0.0}, {r.PileAt.z:0.0}): {(way == null ? "none found" : way.Count + " points")}; {tried} lies tried, on the way in: {found}"); }
                if (!found) foreach (float dist in new[] { 0.6f, 0.8f, 1.0f, 1.2f }) { for (int k = 0; k < 12 && !found; k++) { var dir = Quaternion.Euler(0f, (k % 2 == 0 ? 1 : -1) * ((k + 1) / 2) * 30f, 0f) * want; var q = body + dir * dist; float y = r.StandY(q.x, q.z); if (Mathf.Abs(y - body.y) > 0.4f || Flat(q - r.HullFireAt).magnitude < 0.9f) continue; q.y = y;
                        foreach (var along in new[] { dir, Vector3.Cross(Vector3.up, dir) }) if (Fits(q, along)) { at1 = q; along1 = along; found = true; break; } } if (found) break; }
                RifleLiesFree = found; best = at1; Put(best, along1); rifleAlong = along1;
                // the Lead 12-25: on something dark and flat, so its outline shows: a torn plate under it (stand-in), the pale rifle on top
                { var pl = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(pl.GetComponent<Collider>()); pl.name = "torn plate under the rifle (stand-in, dark)"; var sh = Shader.Find("Universal Render Pipeline/Lit"); var pm = new Material(sh) { name = "Rifle plate (dark steel)", color = new Color(0.035f, 0.04f, 0.045f) }; pm.SetFloat("_Smoothness", 0.1f); pl.GetComponent<Renderer>().sharedMaterial = pm;
                  var al = along1.sqrMagnitude > 0.001f ? along1.normalized : Vector3.forward; pl.transform.position = new Vector3(best.x, best.y + 0.025f, best.z); pl.transform.rotation = Quaternion.LookRotation(al, Vector3.up) * Quaternion.Euler(0f, 7f, 0f); pl.transform.localScale = new Vector3(0.62f, 0.05f, RifleLieLongM + 0.45f); pl.transform.SetParent(root, true); copy.transform.position += Vector3.up * 0.045f; }
            }
            // the Lead 12-25 (a teal glow with no shape failed "every action answers"): the ground-drop look, a thin beam of the item's colour standing on it and its name over it. No light of its own: the hull fire lights it.
            { var bm = new GameObject("drop beam (stand-in)"); bm.transform.SetParent(root, true); var lr = bm.AddComponent<LineRenderer>(); dropBeam = lr; lr.useWorldSpace = true; lr.positionCount = 2; lr.SetPosition(0, best + Vector3.up * 0.12f); lr.SetPosition(1, best + Vector3.up * DropBeamM); lr.startWidth = BeamW0; lr.endWidth = BeamW1; lr.numCapVertices = 2; beamTopA = 0f; beamRaised = false;
              lr.sharedMaterial = new Material(Shader.Find("Sprites/Default")) { name = "drop beam", renderQueue = 3900 /* drawn after the fire's flames and glow, so their orange does not wash the teal (seed 2) */ }; var c0 = DropBeam; c0.a = 0.85f; var c1 = DropBeam; c1.a = 0f; lr.startColor = c0; lr.endColor = c1; lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; lr.receiveShadows = false;
              // the Lead 12-26: a soft glow round the beam and at its foot, on the beam's own shader (Sprites/Default, no keyword, no emission): a second, wider and fainter line with a soft edge, and a soft round sprite at the foot that faces him
              { var sm = new Material(lr.sharedMaterial) { name = "drop beam glow (soft across)" }; var tx = new Texture2D(2, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "soft across" }; for (int y = 0; y < 32; y++) { float v = Mathf.Abs((y + 0.5f) / 32f - 0.5f) * 2f, al = Mathf.Pow(1f - v, 2f); for (int x = 0; x < 2; x++) tx.SetPixel(x, y, new Color(1f, 1f, 1f, al)); } tx.Apply(); sm.mainTexture = tx;
                var gg = new GameObject("drop beam glow (stand-in)"); gg.transform.SetParent(root, true); var gl = gg.AddComponent<LineRenderer>(); dropGlow = gl; gl.useWorldSpace = true; gl.positionCount = 2; gl.SetPosition(0, lr.GetPosition(0)); gl.SetPosition(1, lr.GetPosition(1)); gl.textureMode = LineTextureMode.Stretch; gl.sharedMaterial = sm; gl.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; gl.receiveShadows = false; gl.sortingOrder = -1;
                { var eg = new GameObject("drop beam edge (stand-in)"); eg.transform.SetParent(root, true); var el = eg.AddComponent<LineRenderer>(); dropEdge = el; el.useWorldSpace = true; el.positionCount = 2; el.SetPosition(0, lr.GetPosition(0)); el.SetPosition(1, lr.GetPosition(1)); el.textureMode = LineTextureMode.Stretch; el.sharedMaterial = sm; el.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; el.receiveShadows = false; el.sortingOrder = -3; el.enabled = false; }
                var fm = new Material(lr.sharedMaterial) { name = "drop beam foot (soft round)" }; var ft = new Texture2D(64, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "soft round" }; for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { float d = new Vector2((x + 0.5f) / 32f - 1f, (y + 0.5f) / 32f - 1f).magnitude; ft.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Pow(Mathf.Clamp01(1f - d), 2f))); } ft.Apply(); fm.mainTexture = ft; dropFootMat = fm;
                var fq = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(fq.GetComponent<Collider>()); fq.name = "drop beam foot glow (stand-in)"; fq.transform.SetParent(root, true); fq.transform.position = best + Vector3.up * 0.3f; var fr = fq.GetComponent<Renderer>(); fr.sharedMaterial = fm; fr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; fr.receiveShadows = false; fr.sortingOrder = -2; dropFoot = fq.transform; }
              var nm = new GameObject("drop name (stand-in)"); nm.transform.SetParent(root, true); nm.transform.position = best + Vector3.up * 0.75f; var tm = nm.AddComponent<TextMesh>(); tm.text = "RIFLE"; tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center; tm.fontSize = 48; tm.characterSize = 0.035f; tm.color = DropBeam; var fnt = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); if (fnt) { tm.font = fnt; nm.GetComponent<MeshRenderer>().sharedMaterial = fnt.material; } dropName = nm.transform; }
            rifleLie = root; RifleAt = best;
            Debug.Log($"CW rifle: lying {(RifleOutside ? "outside at the hull's mouth" : "in the hull (no free place outside was found)")}{(RifleFireLit ? $", in the light of {RifleLitBy} {RifleLitM:0.0} m off" : ", NOT in a fire's light (no free place within 9 m of a fire with a clear line was found)")}, on a dark plate, a drop beam and its name over it, at ({best.x:0.0}, {best.y:0.0}, {best.z:0.0}), {Flat(best - body).magnitude:0.0} m from his hull place, {Flat(best - r.HullFireAt).magnitude:0.0} m from the hull fire; his hands are empty; {Gun.InMag} rounds in its magazine");
        }
        // PACK-SAVE-1: the rifle as the save had it: in his hands with so many rounds in it and spare magazines in the gun, or lying where this world laid it
        public void RifleFromSave(bool has, int inMag, int spare)
        {
            if (has && !HasRifle) { HasRifle = true; RifleTakenAtS = Time.time - WokeAt; if (rifleLie) Destroy(rifleLie.gameObject); rifleLie = null; BodyRifle(true); }
            else if (!has && HasRifle && RifleInHull) { HasRifle = false; LayRifle(); RifleAway(); }
            if (!has || !Gun) return;
            Gun.Frames[3].Mag = Mathf.Clamp(inMag, 0, Gun.Frames[3].MagSize); Gun.HandOverRifle();
            Gun.TopUpRifle(spare, spare); mirror = Gun.RifleMags; // the spare magazines are the pack's (its own block brings them): the counter is set and my mirror with it, so my next look sees no rise and gives nothing twice
        }
        public bool RifleInReach()
        {
            if (!rifleLie || HasRifle || !one || one.Valley == null || !one.Valley.Player) return false; var me = one.Valley.Player.transform.position;
            return Flat(RifleAt - me).magnitude <= RifleReachM && Mathf.Abs(RifleAt.y - me.y) < 2.2f;
        }
        public bool TakeRifle()
        {
            if (!RifleInReach()) return false; if (TakeRifleToPack()) return true; GE.Survival.Core.WillAct.Did(GE.Survival.Core.WillAct.Key.F, this, rifleLie); tookFrame = Time.frameCount; HasRifle = true; RifleTakenAtS = Time.time - WokeAt; if (rifleLie) Destroy(rifleLie.gameObject); rifleLie = null;
            int spare = AddMags(S.startSpareMags); CrashWatchSheet.RifleGiven(Gun, spare); BodyRifle(true);
            if (LoopModes.Active ? LoopModes.WeaponOut : inv.Inv.Selected < 0 && !Carrying()) { Gun.enabled = true; Gun.SetFrame(GunFrame.Rifle, true); }
            Say($"took the rifle: {Gun.InMag} rounds in it{(spare > 0 ? $", {spare} magazine{(spare == 1 ? "" : "s")} into the pack" : S.startSpareMags > 0 ? "; no room in the pack for its spare magazine" : "")}");
            GE.Survival.Core.Sfx.Play("pickup_rustle", RifleAt, 1f, 0.9f); GE.Survival.Core.Sfx.Play("reload_end", RifleAt, 0.5f, 0.9f);
            Debug.Log($"CW rifle: picked up {RifleTakenAtS:0} s after waking; {Gun.InMag} in the magazine, {PackMags} magazines in the pack");
            return true;
        }
        // F held on at a case or a box: one more magazine each beat, as far as the pack has room
        SleeperBox BoxInReach() { SleeperBox box = null; foreach (var b in Boxes) if (b.In && b.Rifle > 0) box = b; return box; }
        void HoldFTick()
        {
            WornRifleTick(); // WORN-BY-HAND-1
            if (GE.Survival.Core.FPick.Down(this)) fDownT = Time.time; if (!GE.Survival.Core.FPick.Held(this) || LoopInventory.CoreOwnsF) { fDownT = -1f; return; }
            if (!HoldFTakesMore || fDownT < 0f || Time.time - fDownT < HoldAfterS || Time.time - holdBeatT < HoldBeatS) return;
            bool pick = GE.Survival.Core.FPick.On; object won = pick ? Picked : null; // LOOK-AT-1: with the arbiter the case or the box is the one he pressed on
            var c = pick ? won as Case : CaseInReach(); if (pick && !CaseNear(c)) c = null; SleeperBox box = pick ? won as SleeperBox : c == null ? BoxInReach() : null; if (pick && box != null && !(box.In && box.Rifle > 0)) box = null;
            if (c != null)
            {
                int at = c.Left.FindIndex(x => x.word == "magazine" || x.word == "magazines"); if (at < 0) return; GE.Survival.Core.WillAct.Did(GE.Survival.Core.WillAct.Key.F, this, c); holdBeatT = Time.time; tookFrame = Time.frameCount;
                if (AddMags(1) <= 0) { Say("no room in the pack"); fDownT = -1f; return; }
                var (w, n) = c.Left[at]; if (n <= 1) c.Left.RemoveAt(at); else c.Left[at] = (w, n - 1); c.Mags = Mathf.Max(0, c.Mags - 1);
                Say($"took 1 magazine ({PackMags} in the pack)"); GE.Survival.Core.Sfx.Play("reload_end", c.At, 0.55f);
                if (c.Empty) { if (c.Closed) c.Closed.SetActive(false); if (c.Open) c.Open.SetActive(true); }
            }
            else if (box != null)
            {
                GE.Survival.Core.WillAct.Did(GE.Survival.Core.WillAct.Key.F, this, box); box.ByF++; holdBeatT = Time.time; tookFrame = Time.frameCount; if (AddMags(1) <= 0) { Say("no room in the pack"); fDownT = -1f; return; }
                box.Rifle--; BoxBeats++; Say($"from the box: a rifle magazine ({PackMags} in the pack); it has {box.Rifle} left"); GE.Survival.Core.Sfx.Play("reload_end", box.Root.position + Vector3.up * 0.4f, 0.55f);
                if (box.Rifle == 0) { if (box.Closed) box.Closed.SetActive(false); if (box.Open) box.Open.SetActive(true); }
            }
        }
    }
}
