using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R3: hand mining and the sack (mechanics sheet section 4, Valheim). Behind ring1_on.
    //   Hold to mine: ring1_mine_s (3) seconds for one ore off the field or the coal seam (HandMine.Rate; the rhythm rules are off).
    //   The sack: mined ore (iron, copper, coal, stone) rides in the player's carry, ring1_sack_cap (10) at most in all.
    //   Drop(player, at): the whole sack is left at a world point (Coder 2's death code calls it, R2). Walking within
    //   ring1_sack_pick_m picks it up again, as much as fits. Plain sim data; Sim.Step calls Step. The view draws a sack with a flag.
    public static class Sack
    {
        public static bool On => Ring1.On;
        public static int Cap => Mathf.Max(1, Knobs.GetI("ring1_sack_cap", 10));
        public static float MineS => Mathf.Max(0.1f, Knobs.Get("ring1_mine_s", 3f));
        public static float PickM => Knobs.Get("ring1_sack_pick_m", 1.5f);

        public static bool IsSackOre(OreType t) => t == OreType.Iron || t == OreType.Copper || t == OreType.Coal || t == OreType.Stone;
        public static int Count(Engineer en) { if (!en) return 0; int n = 0; foreach (var t in en.carry) if (IsSackOre(t)) n++; return n; }
        public static int Room(Engineer en) => Mathf.Max(0, Cap - Count(en));

        // ---- dropped sacks ----
        public sealed class Dropped { public Vector3 pos; public readonly List<OreType> ore = new List<OreType>(); public int version; }
        public static readonly List<Dropped> Drops = new List<Dropped>();
        public static int Version; // moves when a sack is dropped, emptied or gone (the view redraws)

        public static void Reset() { Drops.Clear(); Version++; Ring1Take.Reset(); }

        // the death drop: every sack ore leaves the player's carry and lies at `at`. Returns the sack (null if it was empty).
        public static Dropped Drop(int player, Vector3 at, bool pockets = false) // HARD-1: pockets = everything you carry goes too
        {
            var en = Cmds.Who(player);
            if (!en) return null;
            var d = new Dropped { pos = Ground.Snap(new Vector3(at.x, 0f, at.z)) }; /* TERR-1: on the ground (0 on the flat game) */
            for (int i = en.carry.Count - 1; i >= 0; i--) if ((pockets || IsSackOre(en.carry[i])) && !Start1.KeepOnDown(en.carry[i])) { d.ore.Add(en.carry[i]); en.RemoveAt(i); } // START-1b: the axe and pick stay
            if (d.ore.Count == 0) return null;
            Drops.Add(d); Version++;
            Telemetry.Log("sack_drop", "player", player, "n", d.ore.Count, "x", Mathf.Round(at.x), "z", Mathf.Round(at.z));
            return d;
        }

        // FUN-1: n of a kind left lying at a point (a raider's kill scrap); picked up by walking over it like a dropped sack
        public static Dropped Leave(Vector3 at, OreType kind, int n)
        {
            if (n <= 0) return null;
            var d = new Dropped { pos = Ground.Snap(new Vector3(at.x, 0f, at.z)) }; /* TERR-1: on the ground (0 on the flat game) */ for (int i = 0; i < n; i++) d.ore.Add(kind);
            Drops.Add(d); Version++; Telemetry.Log("drop_leave", "kind", kind.ToString(), "n", n); return d;
        }

        // walking over a dropped sack takes back what fits (a live player only)
        public static void Step()
        {
            if (!On) return;
            var en = Cmds.Who(0);
            if (!en || en.Dead) { Ring1Take.Reset(); return; }
            Ring1Take.Step(en); // TUNE-1: the E ask ends when you walk off or nothing is left to move
            Ring1Make.StepPile(en); // R12: the scrap pile
            Start1.Step(en, Sim.Dt); // START-1: a made stove / bunk is set down
            Hopper.StepSack(en, Sim.Dt); // R10: stand by the hopper to empty the sack
            Stove.StepSack(en, Sim.Dt); // R5, R11: standing by a burner or the home heat source feeds it sack coal
            Sledge.Step(en, Sim.Dt); // R4: the sledge trails, fills from the sack, tips at the hopper
            if (Drops.Count == 0 || !Ring1Take.Go(Ring1Take.What.Drop)) return; // TUNE-1: walking over is not enough under ring1_auto_take 0
            var me = en.transform.position; float r2 = PickM * PickM;
            for (int i = Drops.Count - 1; i >= 0; i--)
            {
                var d = Drops[i]; var v = d.pos - me; v.y = 0f;
                if (v.sqrMagnitude > r2) continue;
                int took = 0; var kind = OreType.Iron;
                for (int j = d.ore.Count - 1; j >= 0; j--) // HARD-1: pocket items come back whatever the sack holds
                { var t = d.ore[j]; if (Inv1.On ? Inv1.Room(t, en) <= 0 : IsSackOre(t) && Room(en) <= 0) continue; en.Add(t); d.ore.RemoveAt(j); took++; kind = t; } // INV-1: under the knob every item needs a slot
                if (took == 0) continue;
                Telemetry.Log("sack_pick", "n", took, "left", d.ore.Count);
                if (d.ore.Count == 0) Drops.RemoveAt(i);
                Version++; Picks++; PickedUp?.Invoke(took, d.pos, kind);
            }
        }
        public static event System.Action<int, Vector3, OreType> PickedUp; // the view: a sound. FEEL-1b: a real event, with where it lay and what it was (the last kind taken)
        public static void RaisePicked(int n, Vector3 at, OreType kind) => PickedUp?.Invoke(n, at, kind);
        public static void PickedClear() => PickedUp = null; // tests
        public static int Picks; // CHAR-2: counts sack pick-ups (the body lifts)
    }

    // the view: dropped sacks with a small flag, the sack count on screen (7/10), chips off each strike
    public class SackView : MonoBehaviour
    {
        readonly List<GameObject> shown = new List<GameObject>();
        int seen = -1;
        GUIStyle style;
        static float warnAt = -99f; static int warnLeft;

        static void OnPicked(int n, Vector3 at, OreType kind) => Sfx.Klink(1f, false);
        public static SackView Make(Transform parent)
        {
            var g = new GameObject("SackView"); g.transform.SetParent(parent, false);
            Sack.PickedUp -= OnPicked; Sack.PickedUp += OnPicked; // FEEL-1b: an event now
            Hopper.Emptied = () => Sfx.Klink(0.8f, true); // R10
            WarmthMeter.Warned = (id, left) => { if (id != 0) return; warnAt = Time.time; warnLeft = left; if (left <= WarmthMeter.Warn2) Sfx.Cough(); else Sfx.Klink(0.6f, false); }; // R2
            return g.AddComponent<SackView>();
        }

        void LateUpdate()
        {
            if (seen == Sack.Version) return;
            seen = Sack.Version;
            foreach (var o in shown) if (o) Prim.Kill(o);
            shown.Clear();
            foreach (var d in Sack.Drops)
            {
                var root = new GameObject("DroppedSack"); root.transform.SetParent(transform, false); root.transform.position = d.pos;
                if (d.ore.TrueForAll(t => t == OreType.Scrap)) // FUN-1: kill scrap is a little heap of rusty plates, not a sack with a flag
                {
                    root.name = "DroppedScrap"; var rust = Ore.Color(OreType.Scrap);
                    for (int i = 0; i < Mathf.Min(4, d.ore.Count + 1); i++) { float a = i * 2.1f; var b = Prim.Box("ScrapBit", root.transform, new Vector3(0.45f, 0.06f, 0.3f), new Vector3(Mathf.Cos(a) * 0.2f, 0.03f + 0.06f * i, Mathf.Sin(a) * 0.2f), i % 2 == 0 ? rust : rust * 1.5f, false); b.transform.localRotation = Quaternion.Euler(8f * i, a * 40f, 6f);
                        float glow = Knobs.Get("ring1_kill_scrap_glow", 1.5f); // FUN-1b: the top plate still glows from the kill, so the heap reads among the dark pieces at dusk
                        if (glow > 0f && i == Mathf.Min(4, d.ore.Count + 1) - 1 && b.GetComponent<Renderer>() is Renderer rr) { var m = rr.material; m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", new Color(1f, 0.42f, 0.12f) * glow); } }
                    shown.Add(root); continue;
                }
                Prim.Shape(PrimitiveType.Sphere, "Sack", root.transform, new Vector3(0.7f, 0.5f, 0.6f), new Vector3(0f, 0.25f, 0f), new Color(0.45f, 0.36f, 0.22f));
                Prim.Box("FlagPole", root.transform, new Vector3(0.05f, 1.6f, 0.05f), new Vector3(0.3f, 0f, 0f), new Color(0.2f, 0.2f, 0.2f), false);
                Prim.Box("Flag", root.transform, new Vector3(0.4f, 0.25f, 0.02f), new Vector3(0.5f, 1.3f, 0f), new Color(0.9f, 0.2f, 0.15f), false);
                shown.Add(root);
            }
        }

        void OnGUI()
        {
            if (!Sack.On || !Engineer.I) return;
            if (style == null) style = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
            int n = Sack.Count(Engineer.I);
            style.normal.textColor = n >= Sack.Cap ? new Color(1f, 0.55f, 0.3f) : Color.white;
            // PLAY-0b: the group sits above the fight plate (clips, 960..1048 of 1080) so nothing overlaps; health beside warmth, same style, no number
            float s = Screen.height / 1080f;
            var r = new Rect(24f * s, 852f * s, 200f, 30f);
            if (Inv1.On) { Hud.SackRow(24f * s, 852f * s, s); WarmBar(new Rect(24f * s, 900f * s, 220f, 14f)); HealthBar(new Rect(24f * s + 232f, 900f * s, 220f, 14f)); return; } // INV-1: slots, not a sentence
            if (HudLean.On) { LeanGroup(n, s); return; } // UI-TRIM-1
            GUI.Label(new Rect(r.x + 1, r.y + 1, r.width, r.height), "SACK " + n + "/" + Sack.Cap, new GUIStyle(style) { normal = { textColor = Color.black } });
            GUI.Label(r, "SACK " + n + "/" + Sack.Cap, style);
            WarmBar(new Rect(24f * s, 900f * s, 220f, 14f));
            HealthBar(new Rect(24f * s + 232f, 900f * s, 220f, 14f));
            Ring1Pace.Bar(new Rect(24f * s, 900f * s + 18f, 452f, 5f)); // PLAY-2 item 4: stamina, only while not full
        }

        // UI-TRIM-1 items 1, 2, 10: a flake left of the warmth bar, a cross left of the health bar; the sack is an icon + the count,
        // only when it holds something (orange at full), never in a fight
        void LeanGroup(int n, float s)
        {
            float ic = 16f, x = 24f * s;
            if (n > 0 && !HudLean.Fighting)
            {
                var c = n >= Sack.Cap ? new Color(1f, 0.55f, 0.3f) : new Color(0.92f, 0.88f, 0.8f);
                HudLean.SackIcon(new Rect(x, 852f * s + 2f, 24f, 26f), c);
                style.normal.textColor = Color.black; GUI.Label(new Rect(x + 31f, 852f * s + 1f, 80f, 30f), n.ToString(), style);
                style.normal.textColor = c; GUI.Label(new Rect(x + 30f, 852f * s, 80f, 30f), n.ToString(), style);
            }
            style.normal.textColor = Color.white;
            HudLean.Flake(new Rect(x, 900f * s - 1f, ic, ic), new Color(0.6f, 0.85f, 1f));
            WarmBar(new Rect(x + ic + 6f, 900f * s, 220f, 14f));
            float hx = x + ic + 6f + 232f + 14f;
            HudLean.Cross(new Rect(hx, 900f * s - 1f, ic, ic), new Color(0.9f, 0.88f, 0.8f));
            HealthBar(new Rect(hx + ic + 6f, 900f * s, 220f, 14f));
            Ring1Pace.Bar(new Rect(x + ic + 6f, 900f * s + 18f, hx + ic + 6f + 220f - (x + ic + 6f), 5f));
        }

        // PLAY-0b: the health bar (bone; brass under half, red and blinking under a quarter), beside the warmth bar
        void HealthBar(Rect r)
        {
            var p = Players.Get(0); float f = p.Dead ? 0f : Mathf.Clamp01(p.hp / Fight.DiverHp);
            bool blink = f < 0.25f && Mathf.Repeat(Time.time, 0.6f) < 0.3f;
            var c = f < 0.25f ? new Color(1f, 0.25f, 0.2f) : f < 0.5f ? new Color(0.85f, 0.65f, 0.3f) : new Color(0.9f, 0.88f, 0.8f);
            var old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.6f); GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = blink ? c * 0.5f : c; GUI.DrawTexture(new Rect(r.x + 2, r.y + 2, (r.width - 4) * f, r.height - 4), Texture2D.whiteTexture);
            GUI.color = old;
        }

        // R2: the one warmth bar (frost blue; orange under the first warning, red and blinking under the second, then empty)
        void WarmBar(Rect r)
        {
            var p = Players.Get(0); float max = WarmthMeter.Max(0), v = p.warm < 0f ? max : p.warm, f = Mathf.Clamp01(v / max);
            bool blink = v <= WarmthMeter.Warn2 && Mathf.Repeat(Time.time, 0.6f) < 0.3f;
            var c = v <= WarmthMeter.Warn2 ? new Color(1f, 0.25f, 0.2f) : v <= WarmthMeter.Warn1 ? new Color(1f, 0.6f, 0.2f) : new Color(0.6f, 0.85f, 1f);
            var old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.6f); GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = blink ? c * 0.5f : c; GUI.DrawTexture(new Rect(r.x + 2, r.y + 2, (r.width - 4) * f, r.height - 4), Texture2D.whiteTexture);
            GUI.color = old;
            if (Time.time - warnAt < 3f) GUI.Label(new Rect(r.xMax + 8f, r.y - 8f, 120f, 30f), warnLeft + " s", style);
        }

        // F1 feedback (hand mining): chips fly off each strike, in the ore's colour (coal: black)
        public static void Chips(Vector2Int tile, OreType t)
        {
            var c = Ore.Color(t);
            for (int i = 0; i < 5; i++)
            {
                var g = Prim.Shape(PrimitiveType.Cube, "Chip", null, Vector3.one * 0.1f, Grid.ToWorld(tile) + Vector3.up * 0.15f, c);
                var rb = g.AddComponent<Rigidbody>(); // no collider: the third-person camera would pull in round them
                rb.linearVelocity = new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(2f, 3.5f), Random.Range(-1.5f, 1.5f));
                Object.Destroy(g, 0.8f);
            }
        }
    }
}
