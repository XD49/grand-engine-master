using UnityEngine;

namespace GrandEngine
{
    // PF-3 (director's third play): what the mouse (build view) or the crosshair (third person) points at is the whole building as
    // seen, not only its base tiles. A ray is marched from above the tallest building down to the ground; it stops in the first
    // building whose footprint column it passes through below that building's top (its view's height, Pick.Top). Open, pick up
    // and turn use it; placing still uses the ground tile.
    public static class Pick
    {
        public const float Step = 0.05f;
        static float MaxTop => 6f;

        // how tall a building stands as seen (its view's meshes; a plain belt: BeltDraw.Top), else aim_building_top_m (tests without views)
        public static float Top(Building b)
        {
            if (BeltDraw.Draws(b)) return BeltDraw.Top; // PF-3 review: plain belts are drawn flat with no view; at 1.6 m a tilted mouse picked the belt in front
            var v = b != null ? Views.Get(b.id) : null;
            return v ? v.Top : Knobs.Get("aim_building_top_m", 1.6f);
        }

        // the first building the ray passes through (null = none), and the ground point and tile where it meets y = 0.
        // from / to: march only between these distances along the ray (third person starts just short of the player).
        public static Building Along(Ray ray, out Vector3 ground, float from = -1f, float to = -1f)
        {
            ground = Vector3.zero;
            var d = ray.direction;
            if (d.y > -1e-4f) return null; // looking up: no ground
            float tGround = -ray.origin.y / d.y;
            ground = ray.origin + d * tGround;
            float tTop = ray.origin.y > MaxTop ? (MaxTop - ray.origin.y) / d.y : 0f;
            float t0 = from >= 0f ? Mathf.Max(from, tTop) : tTop, t1 = to >= 0f ? Mathf.Min(to, tGround) : tGround;
            for (float t = t0; t <= t1; t += Step)
            {
                var q = ray.origin + d * t;
                var b = Grid.At(Grid.ToTile(q));
                if (b != null && q.y <= Top(b)) return b;
            }
            return null;
        }

        // the build view: the building under the mouse (whole, as seen) and the ground tile
        public static Building UnderMouse(out Vector2Int tile, out bool hasGround)
        {
            tile = default; hasGround = false;
            if (In.FakeMouseWorld.HasValue) { hasGround = true; tile = Grid.ToTile(In.FakeMouseWorld.Value); return Grid.At(tile); } // tests
            var cam = Camera.main; if (!cam) return null;
            var ray = cam.ScreenPointToRay(In.Mouse);
            var b = Along(ray, out var g);
            if (ray.direction.y < -1e-4f) { hasGround = true; tile = Grid.ToTile(g); }
            return b;
        }
    }
}
