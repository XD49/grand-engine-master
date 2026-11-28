using UnityEngine;

namespace GrandEngine
{
    // B toggles build mode. 1-5 picks belt / sorter / smelter / forge / drill, Q rotates.
    // Left-drag lays belts by hand (direction follows the drag); right-click picks a building back up.
    // Outside build mode, left-click a sorter to change its filter.
    public class Builder : MonoBehaviour
    {
        public static Builder I;
        public bool on;
        public BKind sel = BKind.Belt;
        public int dir;
        public string Status = "";
        Transform ghost, arrow;
        Material okMat, badMat;
        Vector2Int? last;
        BeltTile lastBelt;

        public static Builder Make()
        {
            var b = new GameObject("Builder").AddComponent<Builder>();
            I = b;
            b.okMat = Prim.Emissive(new Color(0.2f, 0.6f, 0.3f));
            b.okMat.SetColor("_EmissionColor", new Color(0.3f, 1f, 0.45f) * 0.8f);
            b.badMat = Prim.Emissive(new Color(0.6f, 0.2f, 0.2f));
            b.badMat.SetColor("_EmissionColor", new Color(1f, 0.25f, 0.2f) * 0.8f);
            b.ghost = new GameObject("Ghost").transform;
            var box = Prim.Box("GhostBox", b.ghost, new Vector3(0.95f, 0.3f, 0.95f), new Vector3(0, 0, 0), Color.white, false);
            box.name = "GhostBox";
            b.arrow = Prim.Box("GhostArrow", b.ghost, new Vector3(0.25f, 0.35f, 0.25f), new Vector3(0, 0, 0.4f), Color.white, false).transform;
            b.ghost.gameObject.SetActive(false);
            return b;
        }

        static readonly K[] Hot = { K.N1, K.N2, K.N3, K.N4, K.N5 };

        void Update()
        {
            var eng = Engineer.I;
            if (Shift.I && Shift.I.Modal) { ghost.gameObject.SetActive(false); return; }
            if (In.Down(K.Build)) { on = !on; last = null; }
            for (int i = 0; i < Hot.Length; i++) if (In.Down(Hot[i])) { sel = (BKind)i; on = true; }
            if (In.Down(K.Rotate)) dir = (dir + 1) % 4;

            bool overUi = Hud.OverUI(In.Mouse);
            bool hasGround = In.MouseGround(out var mp);
            var tile = Grid.ToTile(mp);

            if (!on)
            {
                ghost.gameObject.SetActive(false);
                if (hasGround && !overUi && In.LeftDown && Grid.At(tile) is Sorter s) s.Click();
                return;
            }
            if (!hasGround || overUi || eng == null || eng.Dead) { ghost.gameObject.SetActive(false); return; }

            // Drills snap onto a deposit's 2x2
            var dep = Grid.DepositAt(tile);
            var origin = sel == BKind.Drill && dep ? dep.origin : tile;
            string why = Check(sel, origin, dep, eng.transform.position);
            Status = why ?? "";
            ShowGhost(origin, why == null);

            if (In.RightHeld) { Remove(tile); last = null; return; }

            if (In.LeftHeld)
            {
                if (sel == BKind.Belt)
                {
                    if (last == null) { TryPlace(tile, eng.transform.position); last = tile; }
                    else
                    {
                        // walk from the last tile to the mouse one step at a time, turning the previous belt
                        int guard = 0;
                        while (last.Value != tile && guard++ < 40)
                        {
                            var d = tile - last.Value;
                            var step = Mathf.Abs(d.x) >= Mathf.Abs(d.y) ? new Vector2Int((int)Mathf.Sign(d.x), 0) : new Vector2Int(0, (int)Mathf.Sign(d.y));
                            int nd = System.Array.IndexOf(Grid.Dirs, step);
                            dir = nd;
                            if (lastBelt && lastBelt.origin == last.Value && lastBelt.kind == BKind.Belt) Turn(lastBelt, nd);
                            last = last.Value + step;
                            TryPlace(last.Value, eng.transform.position);
                        }
                    }
                }
                else if (In.LeftDown) TryPlace(origin, eng.transform.position);
            }
            else { last = null; lastBelt = null; }
        }

        static void Turn(BeltTile b, int d)
        {
            b.dir = d;
            b.transform.rotation = Grid.Rot(d);
        }

        string Check(BKind k, Vector2Int origin, Deposit dep, Vector3 from)
        {
            if (GameState.Stock[(int)k] <= 0) return $"No {GameState.BNames[(int)k].Replace(" x10", "")} in stock: buy in the shop (TAB)";
            var c = Grid.ToWorld(origin) - from; c.y = 0;
            if (c.magnitude > Tune.Reach) return "Too far: walk closer";
            if (k == BKind.Drill)
            {
                if (dep == null) return "Drills go on an ore deposit";
                if (dep.drill != null) return "Deposit already has a drill";
                if (dep.Empty) return "This vein is dry";
                return null;
            }
            return Grid.Free(origin) ? null : "Tile is taken";
        }

        void TryPlace(Vector2Int t, Vector3 from)
        {
            var dep = Grid.DepositAt(t);
            var origin = sel == BKind.Drill && dep ? dep.origin : t;
            if (Check(sel, origin, dep, from) != null) return;
            GameState.Stock[(int)sel]--;
            switch (sel)
            {
                case BKind.Belt: lastBelt = BeltTile.Make<BeltTile>(BKind.Belt, origin, dir, new Color(1f, 0.85f, 0.3f)); break;
                case BKind.Sorter: Sorter.MakeSorter(origin, dir); break;
                case BKind.Smelter: Smelter.Make(origin, dir); break;
                case BKind.Forge: Forge.Make(origin, dir); break;
                case BKind.Drill: Drill.Place(dep); break;
            }
        }

        void Remove(Vector2Int t)
        {
            var b = Grid.At(t);
            if (b == null || b is EngineCore) return;
            var c = b.Centre - Engineer.I.transform.position; c.y = 0;
            if (c.magnitude > Tune.Reach) return;
            if (!b.wrecked) GameState.Stock[(int)b.kind]++; // wrecks are scrap
            if (b is Drill d) d.deposit.drill = null;
            Grid.Unregister(b);
            Destroy(b.gameObject);
        }

        void ShowGhost(Vector2Int origin, bool ok)
        {
            ghost.gameObject.SetActive(true);
            var size = sel == BKind.Drill ? 2 : 1;
            ghost.position = Grid.ToWorld(origin) + new Vector3((size - 1) * 0.5f, 0.02f, (size - 1) * 0.5f);
            ghost.rotation = Grid.Rot(dir);
            ghost.localScale = new Vector3(size, 1, size);
            arrow.gameObject.SetActive(sel != BKind.Drill);
            foreach (var r in ghost.GetComponentsInChildren<Renderer>()) r.sharedMaterial = ok ? okMat : badMat;
        }
    }
}
