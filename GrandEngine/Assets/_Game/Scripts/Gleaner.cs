using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v8 slice 2: Gleaners, scavengers from the Dark. They come for your winnings: spills, then chests,
    // then drill buffers, then the engine's bar tray. They walk straight (no pathfinding) and bite whatever blocks them.
    // Brutes are big and slow and smash anything in their path. Breach Gleaners go for the seal and for you.
    // Killing one rolls: it drops its loot plus a bonus (odds in Fight).
    public class Gleaner : MonoBehaviour
    {
        public static readonly List<Gleaner> All = new List<Gleaner>();
        public bool brute, breach, fleeing, biter, raider;
        public bool stray; // retune 2: with stray_biters 0, a stray never goes for the Driver (it wants buffers and spills)
        bool Calm => stray && Knobs.GetI("stray_biters", 0) == 0;
        public Vector3? guardAt; // the herald Knocker: holds this spot by the first nest, goes for the Driver who comes close // raider: part of a raid (the raid report counts these) // biter (Build A item 8): goes for the Driver from any range
        public float chargeT; // a Knocker that is hit charges the Driver
        public const float ChargeTime = 3f, ChargeKnock = 9f;
        public static float ChargeHit => Knobs.Get("knocker_charge_hit", 12f);
        public int side;
        public float hp;
        public readonly List<OreType> loot = new List<OreType>();
        Vector3 home;
        Component target; Vector3 tpos; bool targetEngine, targetPlayer;
        float thinkT, actT, flashT, age, lunge;
        bool viaHole; // wall v3: heading for the raid's break-in hole
        public Building chewTile; // wall v3 gather: the wave's breach tile
        int engineBites;
        Transform body, sack;
        Renderer[] rends; Material[] mats;
        static Material white, lantern, bruteEye;

        public int Cap => brute ? 12 : Knobs.GetI("siphon_carry", 8);
        public float MaxHp => brute ? 12f : 3f;
        float Speed => brute ? (chargeT > 0 ? 4.8f : 2.4f) : fleeing && loot.Count > 0 ? 3.4f : 5f;

        public static int CountBreach() { int n = 0; foreach (var g in All) if (g && g.breach && !g.fleeing) n++; return n; }

        public static Gleaner Make(Vector3 at, int side, bool brute, bool breach)
        {
            if (!white) { white = Prim.Emissive(Color.white); white.SetColor("_EmissionColor", Color.white * 2f); }
            if (!lantern) { lantern = Prim.Emissive(new Color(1f, 0.6f, 0.2f)); lantern.SetColor("_EmissionColor", new Color(1f, 0.55f, 0.15f) * 4f); }
            if (!bruteEye) { bruteEye = Prim.Emissive(new Color(1f, 0.2f, 0.15f)); bruteEye.SetColor("_EmissionColor", new Color(1f, 0.15f, 0.1f) * 5f); }
            var go = new GameObject(brute ? "Knocker" : "Siphon"); // rename batch 1 (class stays Gleaner)
            go.transform.position = new Vector3(at.x, 0, at.z);
            var g = go.AddComponent<Gleaner>();
            g.brute = brute; g.breach = breach; g.side = side; g.home = go.transform.position; g.hp = g.MaxHp;
            g.body = new GameObject("Body").transform; g.body.SetParent(go.transform, false);
            var dark = new Color(0.13f, 0.11f, 0.15f);
            if (brute)
            {
                var col = go.AddComponent<BoxCollider>(); col.size = new Vector3(1.6f, 2f, 1.4f); col.center = new Vector3(0, 1f, 0);
                Prim.Shape(PrimitiveType.Cube, "Hulk", g.body, new Vector3(1.5f, 1.4f, 1.2f), new Vector3(0, 1.15f, 0), new Color(0.24f, 0.13f, 0.13f));
                Prim.Shape(PrimitiveType.Cube, "ArmL", g.body, new Vector3(0.45f, 1.3f, 0.45f), new Vector3(-0.95f, 0.75f, 0.25f), new Color(0.2f, 0.11f, 0.11f));
                Prim.Shape(PrimitiveType.Cube, "ArmR", g.body, new Vector3(0.45f, 1.3f, 0.45f), new Vector3(0.95f, 0.75f, 0.25f), new Color(0.2f, 0.11f, 0.11f));
                Prim.Shape(PrimitiveType.Cube, "Legs", g.body, new Vector3(1.1f, 0.5f, 0.8f), new Vector3(0, 0.25f, 0), dark);
                var eye = Prim.Shape(PrimitiveType.Cube, "Eyes", g.body, new Vector3(0.9f, 0.15f, 0.1f), new Vector3(0, 1.55f, 0.62f), Color.white);
                eye.GetComponent<Renderer>().sharedMaterial = bruteEye;
            }
            else
            {
                var col = go.AddComponent<CapsuleCollider>(); col.radius = 0.45f; col.height = 1.3f; col.center = new Vector3(0, 0.65f, 0);
                Prim.Shape(PrimitiveType.Capsule, "Body", g.body, new Vector3(0.7f, 0.42f, 0.95f), new Vector3(0, 0.55f, 0), dark).transform.localRotation = Quaternion.Euler(90, 0, 0);
                for (int i = 0; i < 4; i++)
                    Prim.Shape(PrimitiveType.Cube, "Leg", g.body, new Vector3(0.08f, 0.45f, 0.08f), new Vector3(i < 2 ? -0.32f : 0.32f, 0.22f, i % 2 == 0 ? -0.25f : 0.25f), dark);
                Prim.Shape(PrimitiveType.Cube, "Stalk", g.body, new Vector3(0.05f, 0.45f, 0.05f), new Vector3(0, 1f, 0.3f), dark);
                var l = Prim.Shape(PrimitiveType.Sphere, "Lantern", g.body, Vector3.one * 0.26f, new Vector3(0, 1.28f, 0.34f), Color.white);
                l.GetComponent<Renderer>().sharedMaterial = lantern;
            }
            g.sack = Prim.Shape(PrimitiveType.Cube, "Sack", g.body, Vector3.one * 0.34f, new Vector3(0, brute ? 2.05f : 0.95f, -0.35f), Color.white).transform;
            g.sack.gameObject.SetActive(false);
            g.rends = g.body.GetComponentsInChildren<Renderer>(true);
            g.mats = new Material[g.rends.Length];
            for (int i = 0; i < g.rends.Length; i++) g.mats[i] = g.rends[i].sharedMaterial;
            All.Add(g);
            return g;
        }

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0) return;
            age += dt;
            if (flashT > 0 && (flashT -= dt) <= 0) Unflash();
            lunge = Mathf.MoveTowards(lunge, 0, dt * 4f);
            body.localPosition = new Vector3(0, 0, lunge * 0.5f);
            var en = Engineer.I; var p = transform.position;
            bool playerOk = en && !en.Dead;
            float pd = playerOk ? Flat(en.transform.position - p).magnitude : 999f;
            actT -= dt;
            // a charging Knocker rushes the Driver; the first contact hits hard and shoves
            if (chargeT > 0)
            {
                chargeT -= dt;
                if (!playerOk) chargeT = 0;
                else if (pd < 1.8f)
                {
                    chargeT = 0; actT = 1.4f; lunge = 1f; Sfx.Bite();
                    en.Hurt(ChargeHit); en.Knock(Flat(en.transform.position - p).normalized * ChargeKnock);
                    Telemetry.Log("knocker_charge_hit");
                }
                else { MoveTo(en.transform.position, dt, true); return; }
            }
            // bite the Diver when close
            if (playerOk && pd < (brute ? 2.3f : 1.5f) && !Calm)
            {
                Face(en.transform.position);
                if (actT <= 0) { actT = brute ? 1.4f : 1f; en.Hurt(brute ? 15f : 5f); lunge = 1f; Sfx.Bite(); }
                return;
            }
            if (guardAt.HasValue && !fleeing)
            {
                if (playerOk && pd < 18f) { MoveTo(en.transform.position, dt); return; }
                if (Flat(guardAt.Value - p).magnitude > 1.5f) MoveTo(guardAt.Value, dt);
                return;
            }
            if (fleeing)
            {
                MoveTo(home, dt);
                if (Flat(home - transform.position).magnitude < 1.2f) Escape();
                return;
            }
            if (!breach && age > 150f) { fleeing = true; return; } // a raid doesn't hang around forever
            thinkT -= dt;
            if (thinkT <= 0) { thinkT = 0.8f; Think(en, pd); }
            if (fleeing) return;
            if (targetPlayer && playerOk) tpos = en.transform.position;
            float reach = targetEngine ? 0.6f : targetPlayer ? 1.2f : TargetReach();
            if (Flat(tpos - p).magnitude > reach) { MoveTo(tpos, dt); return; }
            Face(tpos);
            if (targetPlayer) return;
            if (targetEngine) { if (actT <= 0) { actT = breach ? 1.5f : 1f; BiteEngine(); } return; }
            if (actT <= 0)
            {
                actT = 0.25f;
                if (!TakeOne()) { thinkT = 0; target = null; if (loot.Count > 0) fleeing = true; }
                else if (loot.Count >= Cap) fleeing = true;
            }
        }

        void Think(Engineer en, float pd)
        {
            targetPlayer = false; targetEngine = false; target = null;
            bool playerOk = en && !en.Dead;
            if (breach)
            {
                if (playerOk && pd < 14f) { targetPlayer = true; return; }
                targetEngine = true; tpos = Fight.WallPoint(side, transform.position); return;
            }
            if (loot.Count >= Cap) { fleeing = true; return; }
            if (biter && playerOk) { targetPlayer = true; return; }
            if (!brute && !Calm && loot.Count == 0 && playerOk && pd < 5f) { targetPlayer = true; return; }
            var p = transform.position;
            float bd = float.MaxValue;
            foreach (var pl in Spill.All) { if (!pl || pl.ore.Count == 0) continue; float d = Flat(pl.transform.position - p).sqrMagnitude; if (d < bd) { bd = d; target = pl; tpos = pl.transform.position; } }
            if (target) return;
            foreach (var c in Chest.All) { if (!c || c.wrecked || c.items.Count == 0) continue; float d = Flat(c.Centre - p).sqrMagnitude; if (d < bd) { bd = d; target = c; tpos = c.Centre; } }
            if (target) return;
            foreach (var b in Grid.all) { if (!(b is Drill dr) || dr.wrecked || dr.buffer.Count == 0) continue; float d = Flat(dr.Centre - p).sqrMagnitude; if (d < bd) { bd = d; target = dr; tpos = dr.Centre; } }
            if (target) return;
            // nothing lying around: go for the engine's winnings at the nearest open side
            int best = -1; float bs = float.MaxValue;
            for (int s = 0; s < 4; s++) { if (!Fight.Open[s]) continue; float d = Flat(Fight.WallPoint(s, p) - p).sqrMagnitude; if (d < bs) { bs = d; best = s; } }
            if (best < 0) { fleeing = true; return; }
            targetEngine = true; tpos = Fight.WallPoint(best, p);
        }

        float TargetReach()
        {
            if (target is Drill d) return d.size.x * 0.5f + 0.9f;
            if (target is Chest) return 1.2f;
            return 0.9f;
        }

        bool TakeOne()
        {
            if (target is Spill pl) { if (!pl || pl.ore.Count == 0) return false; loot.Add(pl.TakeOne()); }
            else if (target is Chest c) { if (!c || c.wrecked || c.items.Count == 0) return false; loot.Add(c.TakeAt(c.items.Count - 1)); }
            else if (target is Drill d) { if (!d || d.wrecked || d.buffer.Count == 0) return false; loot.Add(d.buffer.Dequeue()); }
            else return false;
            lunge = 0.6f;
            ShowSack();
            return true;
        }

        void BiteEngine()
        {
            var eng = EngineCore.I;
            if (!eng) return;
            Fight.Bites++;
            if (!breach)
                for (int k = 0; k < 2 && eng.output.Count > 0 && loot.Count < Cap; k++) { loot.Add(eng.output[eng.output.Count - 1]); eng.output.RemoveAt(eng.output.Count - 1); }
            Fight.Crack(Fight.BiteCrack);
            lunge = 1f; Sfx.Bite();
            ShowSack();
            engineBites++;
            if (!breach && (loot.Count >= Cap || engineBites >= 4)) fleeing = true;
        }

        // Walk straight at dest. A building in the way gets bitten (Gleaners only bite tall things; Brutes smash all).
        void MoveTo(Vector3 dest, float dt, bool rush = false)
        {
            var p = transform.position;
            // Wall v3: once a raider meets a wall and the raid has a hole within 30 m, it crowds through that hole.
            var hole = Fight.Hole;
            if (viaHole && (hole == null || Flat(hole.Centre - p).sqrMagnitude < 0.5f)) viaHole = false;
            if (viaHole) dest = hole.Centre;
            var dir = Flat(dest - p);
            if (dir.sqrMagnitude < 0.0001f) return;
            dir.Normalize();
            var ahead = Grid.At(Grid.ToTile(p + dir * 0.75f));
            if (ahead is Wall && !ahead.wrecked && hole != null && !rush)
            {
                if (!viaHole && Flat(hole.Centre - p).sqrMagnitude < 900f) { viaHole = true; dest = hole.Centre; }
                if (viaHole && WallStep(p, hole.Centre, out var step)) { dir = step; ahead = null; }
            }
            else if (ahead is Wall && !ahead.wrecked && hole == null && !rush)
            {
                // Wall v3 gather: chew the wave's tile, or one being chewed nearby, together; full -> the tile beside it.
                var t = PickChew(p, ahead);
                if (t != ahead)
                {
                    var to = Flat(t.Centre - p);
                    if (Grid.At(Grid.ToTile(p + to.normalized * 0.75f)) == t || to.sqrMagnitude < 1.7f) ahead = t; // at it: bite it
                    else if (WallStep(p, t.Centre, out var step)) { dir = step; ahead = null; }
                }
            }
            if (ahead != null && !ahead.wrecked && (Component)ahead != target && Blocks(ahead) && (!rush || ahead is EngineCore)) // a charge goes past buildings
            {
                if (ahead is EngineCore)
                {
                    // slide along the engine wall toward the destination
                    var a = Fight.Across(Fight.SideOfPos(p));
                    dir = a * Mathf.Sign(Vector3.Dot(dest - p, a) + 0.001f);
                }
                else
                {
                    Face(ahead.Centre);
                    if (actT <= 0) { actT = 1f; if (ahead is Wall) Fight.Chewed(ahead, this); ahead.Damage(brute ? 5f : 1f); lunge = 1f; Sfx.Bite(); }
                    return;
                }
            }
            transform.position = p + dir * Speed * dt;
            body.rotation = Quaternion.Slerp(body.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-10f * dt));
            if (!brute) body.localPosition += Vector3.up * Mathf.Abs(Mathf.Sin(age * 18f)) * 0.06f;
        }

        Building PickChew(Vector3 p, Building ahead)
        {
            Building t = null;
            if (chewTile && !chewTile.wrecked && Flat(chewTile.Centre - p).sqrMagnitude < 40f * 40f) t = chewTile;
            if (!t) t = Fight.ChewedNear(p, Knobs.Get("wall_gather_m", 6f));
            if (!t) return ahead;
            int max = Knobs.GetI("wall_chew_max", 6);
            if (Fight.ChewCount(t, this) < max) return t;
            if (Flat(t.Centre - p).sqrMagnitude > 9f) return t; // queue: walk up to within 3 m first
            Building best = null; int bn = int.MaxValue; // full: the standing wall tile beside it with the fewest chewers
            foreach (var d in Grid.Dirs)
            {
                var b = Grid.At(t.origin + d);
                if (!(b is Wall) || b.wrecked) continue;
                int n = Fight.ChewCount(b, this); if (n < bn) { bn = n; best = b; }
            }
            if (best) chewTile = best;
            return best ? best : t;
        }

        // A step toward the hole that isn't into a standing wall: straight, else along one axis (walking the wall's face).
        bool WallStep(Vector3 p, Vector3 to, out Vector3 dir)
        {
            var d = Flat(to - p);
            var ax = new Vector3(Mathf.Sign(d.x), 0, 0); var az = new Vector3(0, 0, Mathf.Sign(d.z));
            var first = Mathf.Abs(d.x) > Mathf.Abs(d.z) ? ax : az; var second = first == ax ? az : ax;
            foreach (var c in new[] { d.normalized, first, second })
            {
                if (c.sqrMagnitude < 0.5f) continue;
                var b = Grid.At(Grid.ToTile(p + c * 0.75f));
                if (b == null || b.wrecked || !Blocks(b)) { dir = c; return true; }
            }
            dir = d; return false;
        }

        bool Blocks(Building b)
        {
            if (b is EngineCore || brute) return true;
            return b is Wall || b is Chest || b is Drill || b is Assembler || b is Lab || b is Smelter || b is Forge || b is Rack;
        }

        void Face(Vector3 at) { var d = Flat(at - transform.position); if (d.sqrMagnitude > 0.01f) body.rotation = Quaternion.LookRotation(d); }

        void ShowSack()
        {
            sack.gameObject.SetActive(loot.Count > 0);
            if (loot.Count > 0) { sack.GetComponent<Renderer>().sharedMaterial = Prim.Mat(Ore.Color(loot[0])); sack.localScale = Vector3.one * (0.25f + 0.04f * loot.Count); }
        }

        public void Hit(float dmg, Vector3 dir)
        {
            hp -= dmg;
            flashT = 0.07f;
            for (int i = 0; i < rends.Length; i++) if (rends[i]) rends[i].sharedMaterial = white;
            if (!brute) transform.position += Flat(dir).normalized * 0.12f;
            else if (chargeT <= 0 && !fleeing && hp > 0) { chargeT = ChargeTime; Telemetry.Log("knocker_charge"); }
            if (hp <= 0) Kill(false);
        }
        void Unflash() { for (int i = 0; i < rends.Length; i++) if (rends[i]) rends[i].sharedMaterial = mats[i]; }

        public void Retreat() { breach = false; fleeing = true; }

        // Dead: the loot drops, plus the drop roll.
        public void Kill(bool strike)
        {
            if (!this || !gameObject) return;
            var p = transform.position;
            var drop = new List<OreType>(loot);
            var t = loot.Count > 0 && Ore.Raw(loot[0]) ? loot[0] : Random.value < 0.5f ? OreType.Iron : OreType.Copper;
            float r = Random.value;
            float mini = brute ? Fight.BruteDropHoard : Fight.DropHoard, plus = brute ? Fight.BruteDropPlus : Fight.DropPlus;
            if (r < mini)
            {
                for (int k = 0; k < (brute ? 12 : 6); k++) drop.Add(t);
                SurgeColumn.Make(p, Ore.Color(t)); Sfx.Surge(false);
                EngineCore.I?.Flash?.Invoke($"A {(brute ? "Knocker" : "Siphon")}'s hoard!   (1 in {Mathf.RoundToInt(1f / mini)})", new Color(1f, 0.85f, 0.3f));
            }
            else if (r < mini + plus) for (int k = 0; k < (brute ? 4 : 2); k++) drop.Add(t);
            if (drop.Count > 0) Spill.MakeMixed(p, drop);
            Fight.Kills++; if (raider) { Fight.LastKillAt = p; Fight.RaidKills++; }
            Sfx.Squeal(brute);
            for (int i = 0; i < (brute ? 10 : 5); i++)
            {
                var c = Prim.Shape(PrimitiveType.Cube, "Gib", null, Vector3.one * (brute ? 0.3f : 0.18f), p + Vector3.up * 0.7f, new Color(0.15f, 0.12f, 0.16f), true);
                c.layer = Layers.Debris;
                var rb = c.AddComponent<Rigidbody>(); rb.linearVelocity = Random.insideUnitSphere * 4f + Vector3.up * 4f;
                Destroy(c, 1.5f);
            }
            Telemetry.Log("gleaner_kill", "brute", brute, "breach", breach, "loot", loot.Count, "dropped", drop.Count, "strike", strike);
            All.Remove(this);
            Destroy(gameObject);
        }

        void Escape()
        {
            Fight.Stolen += loot.Count;
            if (raider) Fight.Escaped++;
            if (loot.Count > 0) Telemetry.Log("gleaner_escape", "stolen", loot.Count);
            All.Remove(this);
            Destroy(gameObject);
        }

        void OnDestroy() { All.Remove(this); }
    }
}
