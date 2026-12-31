using System.Collections.Generic;
using GE.Survival.Inventory.Make;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Inventory.Tests
{
    // PACK-WINDOW-1 step 4: the one window's places fit the approved picture and come from the slot rows; the mouse moves go through the
    // one move rule and lose or double nothing (each test counts every thing once at the end, as MovesTests).
    public sealed class OneWindowTests
    {
        const float BarTop = 953f;
        static MakeBook B => MakeBookTests.Book();

        static List<Rect> AllPlaces(OneWindowLook l, int gear)
        {
            var r = new List<Rect>(); for (int g = 0; g < gear; g++) r.Add(l.Gear(g)); for (int k = 0; k < l.PackSlots; k++) r.Add(l.Pack(k)); return r;
        }
        static bool Inside(Rect outer, Rect r) => r.xMin >= outer.xMin - 0.01f && r.xMax <= outer.xMax + 0.01f && r.yMin >= outer.yMin - 0.01f && r.yMax <= outer.yMax + 0.01f;

        [Test] public void TheWindowIsTheApprovedSizeAndEndsAboveTheBar()
        {
            var l = new OneWindowLook(B.Slots, 10, 30, BarTop);
            Assert.That(l.Window.width, Is.EqualTo(1140f * 1.5f).Within(0.01f), "1140 of 1280 wide, as approved");
            Assert.That(l.Window.yMax, Is.LessThan(BarTop), "the bar of 10 stays at the bottom of the screen, never inside the window");
            Assert.That(l.Left.width, Is.EqualTo(318f * 1.5f).Within(0.01f), "the equipment side, about 318 of 1140");
        }

        [Test] public void EveryPlaceIsInItsOwnSideAndNoneOverlap()
        {
            var b = B; var l = new OneWindowLook(b.Slots, 10, 30, BarTop);
            for (int g = 0; g < b.Slots.Count; g++) { Assert.That(Inside(l.Left, l.Gear(g)), $"{b.Slots[g].Name} on the equipment side"); Assert.That(l.Gear(g).Overlaps(l.Avatar), Is.False, $"{b.Slots[g].Name} off the avatar"); }
            for (int k = 0; k < 30; k++) Assert.That(Inside(l.Middle, l.Pack(k)), $"pack place {k} in the middle");
            Assert.That(l.Pack(5).y, Is.EqualTo(l.Pack(0).y), "six to a row"); Assert.That(l.Pack(6).y, Is.GreaterThan(l.Pack(0).y)); Assert.That(l.Pack(29).y, Is.EqualTo(l.Pack(24).y), "five rows");
            var all = AllPlaces(l, b.Slots.Count);
            for (int i = 0; i < all.Count; i++) for (int j = i + 1; j < all.Count; j++) Assert.That(all[i].Overlaps(all[j]), Is.False, $"places {i} and {j} overlap");
            Assert.That(l.Weight.yMin, Is.GreaterThanOrEqualTo(l.Pack(29).yMax), "the weight line under the pack");
            Assert.That(l.Info.yMin, Is.GreaterThanOrEqualTo(l.Weight.yMax)); Assert.That(l.Help.yMin, Is.GreaterThanOrEqualTo(l.Info.yMax - 0.01f), "then the box, then one line of key help");
        }

        [Test] public void TheSlotsComeFromTheRowsSoALongerListIsATableChange()
        {
            var b = B; var more = new List<GearSlot>(b.Slots) { new GearSlot { Id = "extra", Name = "EXTRA", Side = "left", Order = 9 }, new GearSlot { Id = "extra_2", Name = "EXTRA 2", Side = "under", Order = 9 } };
            var l = new OneWindowLook(more, 10, 30, BarTop);
            var all = AllPlaces(l, more.Count);
            for (int i = 0; i < all.Count; i++) { Assert.That(Inside(l.Window, all[i]), $"place {i} in the window"); for (int j = i + 1; j < all.Count; j++) Assert.That(all[i].Overlaps(all[j]), Is.False, $"places {i} and {j} overlap"); }
            Assert.That(l.Gear(more.Count - 2).y, Is.GreaterThan(l.Gear(0).y), "a sixth left slot goes under the fifth");
        }

        [Test] public void TheGearPlacesAndWhatEachTakesComeFromTheRows()
        {
            var b = B; var v = new Inventory(10, 30); OneWindowView.Gear(v, b);
            Assert.That(v.Gear.Length, Is.EqualTo(b.Slots.Count));
            int Slot(string id) => v.Size + b.Slots.FindIndex(s => s.Id == id);
            Assert.That(v.Takes(Slot("device_1"), "head_lamp"), Is.True); Assert.That(v.Takes(Slot("device_2"), "head_lamp"), Is.False, "holds_today empty: nothing yet");
            Assert.That(v.Takes(Slot("weapon_1"), "rifle"), Is.True); Assert.That(v.Takes(Slot("head"), "stick"), Is.False);
            Assert.That(v.Takes(12, "stick"), Is.True, "the pack's own rule is kept");
            OneWindowView.Gear(v, b); Assert.That(v.Gear.Length, Is.EqualTo(b.Slots.Count), "twice is once");
        }

        // ---- the mouse, on a 1920 x 1080 screen ----
        sealed class Rig
        {
            public Inventory V; public OneWindowView W; public GameObject Go; public readonly List<object> Dropped = new List<object>(); public readonly List<string> Said = new List<string>();
            public Rig(bool bar = false)
            {
                V = new Inventory(10, 30) { StackOf = id => id == "stick" ? 5 : 10 };
                Go = new GameObject("one window test", typeof(RectTransform)); W = Go.AddComponent<OneWindowView>();
                W.ScreenPx = () => new Vector2(1920f, 1080f);
                W.BeginWith(V, null, (RectTransform)Go.transform, BarTop, B);
                W.DropOut = (p, n) => Dropped.AddRange(Moves.Take(V, p, n, out _)); W.Refused += Said.Add;
                if (bar)
                {
                    // the bar is a view of its own and reads the real screen: the window reads the same one here
                    var g = new GameObject("bar", typeof(RectTransform)); g.transform.SetParent(Go.transform, false);
                    var b = g.AddComponent<InventoryView>(); b.BarTop = BarTop; b.Begin(V, null, (RectTransform)g.transform); W.Bar = b; W.ScreenPx = () => new Vector2(Screen.width, Screen.height);
                }
                W.Show(true);
            }
            public Vector2 Mouse(int place) { var r = W.PlaceRect(place); return new Vector2(r.center.x, W.ScreenPx().y - r.center.y); }
            public void Drag(int a, int b) { W.Tick(new OneWindowView.Pointer { At = Mouse(a), LeftDown = true }); W.Tick(new OneWindowView.Pointer { At = Mouse(b), LeftUp = true }); }
            public void DragOut(int a) { W.Tick(new OneWindowView.Pointer { At = Mouse(a), LeftDown = true }); W.Tick(new OneWindowView.Pointer { At = new Vector2(30f, 540f), LeftUp = true }); }
            public void Click(int a, bool right = false, bool shift = false, bool ctrl = false) => W.Tick(new OneWindowView.Pointer { At = Mouse(a), LeftDown = !right, RightDown = right, Shift = shift, Ctrl = ctrl });
            public int Gear(string id) => V.Size + W.Book.Slots.FindIndex(s => s.Id == id);
            public object[] Fill(string id, int n, int place) { var l = new object[n]; for (int i = 0; i < n; i++) { l[i] = $"{id}@{place}.{i}"; var s = Moves.At(V, place); s.Id = id; s.Things.Add(l[i]); } return l; }
            public void Once(IEnumerable<object> expect)
            {
                var seen = new HashSet<object>(); for (int p = 0; p < Moves.Places(V); p++) foreach (var t in Moves.At(V, p).Things) Assert.That(seen.Add(t), $"{t} twice");
                foreach (var t in Dropped) Assert.That(seen.Add(t), $"{t} in the pack and dropped");
                foreach (var t in expect) Assert.That(seen.Contains(t), $"{t} lost");
            }
        }
        static void Gone(Rig r) => Object.DestroyImmediate(r.Go);

        // PLAY-FIX-5 (the director 12-31: "click to pickup and click again to drop on the cell"; "Clicking out side the window drops it")
        static void Up(Rig r, Vector2 at) => r.W.Tick(new OneWindowView.Pointer { At = at, LeftUp = true });
        static void Down(Rig r, Vector2 at, bool right = false) => r.W.Tick(new OneWindowView.Pointer { At = at, LeftDown = !right, RightDown = right });
        static void Pick(Rig r, int place) { Down(r, r.Mouse(place)); Up(r, r.Mouse(place)); }
        static Vector2 Gap(Rig r)
        {   // a point on the window's frame that is no place: there the thing stays on the cursor
            for (float x = 0f; x < 1920f; x += 4f) for (float y = 0f; y < 1080f; y += 4f) if (r.W.At(new Vector2(x, y)) == OneWindowView.OnWindow) return new Vector2(x, 1080f - y);
            Assert.Fail("no gap found"); return default;
        }

        [Test] public void AClickPicksUpAndASecondClickPutsDownSwappingOrJoining()
        {
            var r = new Rig(); try
            {
                var a = r.Fill("stick", 2, 10); var c = r.Fill("cobble", 3, 11); var d = r.Fill("stick", 2, 12);
                Pick(r, 10); Assert.That(r.W.OnCursor, "a click: on the cursor"); Assert.That(r.V.Slots[10].Count, Is.EqualTo(2), "nothing moved yet");
                Down(r, r.Mouse(11)); Up(r, r.Mouse(11)); Assert.That(r.W.OnCursor, Is.False);
                Assert.That(r.V.Slots[11].Things[0], Is.SameAs(a[0]), "swapped: the sticks where the cobbles were"); Assert.That(r.V.Slots[10].Things[0], Is.SameAs(c[0]));
                Pick(r, 12); Down(r, r.Mouse(11)); Up(r, r.Mouse(11)); Assert.That(r.V.Slots[11].Count, Is.EqualTo(4), "the same kind joins"); Assert.That(r.V.Slots[12].Empty);
                r.Once(new List<object>(a) { c[0], c[1], c[2], d[0], d[1] }); Assert.That(r.Dropped, Is.Empty);
            } finally { Gone(r); }
        }

        [Test] public void AThingOnTheCursorGoesBackOnRightClickOnShuttingAndStaysOverAGap()
        {
            var r = new Rig(); try
            {
                var a = r.Fill("stick", 3, 10);
                Pick(r, 10); Down(r, Gap(r)); Up(r, Gap(r)); Assert.That(r.W.OnCursor, "a click between places keeps it on the cursor");
                Down(r, r.Mouse(14), right: true); Assert.That(r.W.OnCursor, Is.False, "right click: back"); Assert.That(r.V.Slots[10].Count, Is.EqualTo(3)); Assert.That(r.V.Slots[14].Empty);
                Pick(r, 10); r.W.Show(false); Assert.That(r.W.OnCursor, Is.False, "shut: back"); r.W.Show(true); Assert.That(r.W.Holding, Is.False);
                Down(r, r.Mouse(15)); Up(r, r.Mouse(15)); Assert.That(r.V.Slots[10].Count, Is.EqualTo(3), "after a shut the next click is a new one"); Assert.That(r.V.Slots[15].Empty);
                Pick(r, 10); Down(r, r.Mouse(10)); Up(r, r.Mouse(10)); Assert.That(r.W.OnCursor, Is.False, "clicked on its own place: back"); Assert.That(r.V.Slots[10].Count, Is.EqualTo(3));
                r.Once(a); Assert.That(r.Dropped, Is.Empty);
            } finally { Gone(r); }
        }

        [Test] public void AClickOutsideTheWindowDropsWhatIsOnTheCursorAndTheDragStillWorks()
        {
            var r = new Rig(); try
            {
                var a = r.Fill("stick", 4, 10); var c = r.Fill("cobble", 2, 11);
                Pick(r, 10); Down(r, new Vector2(30f, 540f)); Up(r, new Vector2(30f, 540f)); Assert.That(r.Dropped.Count, Is.EqualTo(4), "the whole stack at his feet"); Assert.That(r.V.Slots[10].Empty); Assert.That(r.W.OnCursor, Is.False);
                r.Drag(11, 16); Assert.That(r.V.Slots[16].Count, Is.EqualTo(2), "hold and drag: still a way"); Assert.That(r.W.OnCursor, Is.False);
                Pick(r, 16); Down(r, r.Mouse(r.Gear("weapon_1"))); Assert.That(r.Said, Is.Not.Empty, "a cobble is no weapon: refused with words"); Assert.That(r.V.Slots[16].Count, Is.EqualTo(2), "and it is back in its place");
                r.Once(new List<object>(a) { c[0], c[1] });
            } finally { Gone(r); }
        }

        [Test] public void ADragMovesAStackAndADragOutDropsItAtHisFeet()
        {
            var r = new Rig(); try
            {
                var a = r.Fill("stick", 4, 10); var c = r.Fill("cobble", 3, 11);
                r.Drag(10, 15); Assert.That(r.V.Slots[15].Count, Is.EqualTo(4)); Assert.That(r.V.Slots[10].Empty);
                r.Drag(15, r.Gear("weapon_1")); Assert.That(r.V.Slots[15].Count, Is.EqualTo(4), "a stick is not a weapon: refused, nothing moved"); Assert.That(r.Said, Is.Not.Empty);
                r.DragOut(11); Assert.That(r.Dropped.Count, Is.EqualTo(3)); Assert.That(r.V.Slots[11].Empty);
                r.Once(new List<object>(a) { c[0], c[1], c[2] });
            } finally { Gone(r); }
        }

        [Test] public void RightClickSplitsShiftGoesToTheBarAndCtrlDropsTheStack()
        {
            var r = new Rig(); try
            {
                var a = r.Fill("stick", 4, 12); var c = r.Fill("cobble", 5, 13);
                r.Click(12, right: true); Assert.That(r.V.Slots[12].Count + r.V.Slots[10].Count, Is.EqualTo(4)); Assert.That(r.V.Slots[12].Count, Is.EqualTo(2), "half stays");
                r.Click(12, shift: true); Assert.That(r.V.Slots[12].Empty); Assert.That(r.V.Slots[0].Count, Is.EqualTo(2), "to the bar");
                r.Click(13, ctrl: true); Assert.That(r.Dropped.Count, Is.EqualTo(5)); Assert.That(r.V.Slots[13].Empty);
                r.Once(new List<object>(a) { c[0], c[1], c[2], c[3], c[4] });
            } finally { Gone(r); }
        }

        [Test] public void RightClickWearsGearAndTheOldPieceGoesBackToThePack()
        {
            var r = new Rig(); try
            {
                var l1 = r.Fill("head_lamp", 1, 10); var l2 = r.Fill("head_lamp", 1, 11); int dev = r.Gear("device_1");
                r.Click(10, right: true); Assert.That(Moves.At(r.V, dev).Things[0], Is.SameAs(l1[0])); Assert.That(r.V.Slots[10].Empty);
                r.Click(11, right: true); Assert.That(Moves.At(r.V, dev).Things[0], Is.SameAs(l2[0]), "the new one worn");
                bool back = false; for (int i = 10; i < 40; i++) if (r.V.Slots[i].Things.Contains(l1[0])) back = true; Assert.That(back, "the old one in the pack");
                r.Click(dev, right: true); Assert.That(Moves.At(r.V, dev).Empty, "right click on a worn piece takes it off, into the pack");
                var st = r.Fill("stick", 1, 12); r.Drag(12, dev); Assert.That(r.Said, Is.Not.Empty, "a stick is not worn there"); Assert.That(r.V.Slots[12].Count, Is.EqualTo(1));
                r.Once(new[] { l1[0], l2[0], st[0] });
            } finally { Gone(r); }
        }

        // PACK-FLASH-1 (the director 12-31): a machine's hit flashes the open window red; it stays open, the drag goes on, no square is covered
        [Test] public void AHitMidDragFlashesRedAndKeepsTheWindowAndTheDrag()
        {
            var r = new Rig(); try
            {
                var a = r.Fill("stick", 3, 12);
                r.W.Tick(new OneWindowView.Pointer { At = new Vector2(r.W.PlaceRect(12).center.x, 1080f - r.W.PlaceRect(12).center.y), LeftDown = true });
                r.W.Flash(); r.W.Draw();
                Assert.That(r.W.Open, "the window stays open"); Assert.That(r.W.Holding, "the grab is kept"); Assert.That(r.W.Flashes, Is.EqualTo(1));
                Assert.That(r.W.FlashLeft(Time.unscaledTime), Is.EqualTo(1f).Within(1e-4f), "full red just after the hit");
                Assert.That(r.W.FlashLeft(Time.unscaledTime + PackFlashSettings.Live.seconds + 0.01f), Is.EqualTo(0f), "gone after pack.hurt_flash_s");
                Assert.That(r.W.FlashBandOrder, Is.EqualTo(0), "behind every panel and square");
                Assert.That(r.W.FlashBandColour.a, Is.EqualTo(Mathf.Clamp01(PackFlashSettings.Live.strength)).Within(1e-4f), "as strong as pack.hurt_flash");
                r.W.Tick(new OneWindowView.Pointer { At = new Vector2(r.W.PlaceRect(20).center.x, 1080f - r.W.PlaceRect(20).center.y), LeftUp = true });
                Assert.That(r.V.Slots[20].Count, Is.EqualTo(3), "the drag lands after the hit"); Assert.That(r.V.Slots[12].Count, Is.EqualTo(0));
                r.Once(a);
            } finally { Gone(r); }
        }

        // PLAY-FIX-3 (the director 12-31): he sets the order of the bar himself, and it stays
        [Test] public void TheBarIsSetByTheMouseAndANewThingMovesNothing()
        {
            var r = new Rig(true); try
            {
                var all = new List<object>(); for (int i = 0; i < 8; i++) all.AddRange(r.Fill("thing" + i, 2, i)); all.AddRange(r.Fill("hammer", 1, 8)); all.AddRange(r.Fill("axe", 1, 9));
                r.Drag(8, 0); Assert.That(r.V.Slots[0].Id, Is.EqualTo("hammer")); Assert.That(r.V.Slots[8].Id, Is.EqualTo("thing0"), "the two change places"); Assert.That(r.V.Slots[8].Count, Is.EqualTo(2));
                r.Drag(9, 13); Assert.That(r.V.Slots[9].Empty); Assert.That(r.V.Slots[13].Id, Is.EqualTo("axe"), "out of the bar, onto the pack place he chose");
                r.Drag(13, 1); Assert.That(r.V.Slots[1].Id, Is.EqualTo("axe")); Assert.That(r.V.Slots[13].Id, Is.EqualTo("thing1"), "what was on 2 goes where the axe came from");
                Assert.That(r.V.Add("berry", "berry"), Is.EqualTo(9), "a new thing takes the empty place"); all.Add("berry");
                var want = new[] { "hammer", "axe", "thing2", "thing3", "thing4", "thing5", "thing6", "thing7", "thing0", "berry" }; for (int i = 0; i < 10; i++) Assert.That(r.V.Slots[i].Id, Is.EqualTo(want[i]), $"place {i + 1}");
                r.Once(all);
            } finally { Gone(r); }
        }

        [Test] public void APieceInTheHandGoesBackBeforeItsPlaceIsDragged()
        {
            var r = new Rig(true); try
            {
                var a = r.Fill("stick", 1, 4); var hand = r.V.TakeFrom(4); r.V.Out(4, "stick"); r.V.Selected = 4;
                r.W.Moving = (x, y) => { if (hand != null && (x == r.V.Selected || y == r.V.Selected)) { r.V.PutBack("stick", hand); hand = null; } };
                r.W.Tick(new OneWindowView.Pointer { At = r.Mouse(4), LeftDown = true });
                Assert.That(r.W.Holding, "its place looked empty; now it can be dragged"); Assert.That(r.V.Dragging, "the hand waits");
                r.W.Tick(new OneWindowView.Pointer { At = r.Mouse(12), LeftUp = true });
                Assert.That(r.V.Slots[12].Count, Is.EqualTo(1)); Assert.That(r.V.Dragging, Is.False); r.Once(a);
            } finally { Gone(r); }
        }

        [Test] public void ClosingTheWindowMidDragMovesNothingAndAFullPackRefuses()
        {
            var r = new Rig(); try
            {
                var a = r.Fill("stick", 3, 12);
                r.W.Tick(new OneWindowView.Pointer { At = new Vector2(r.W.PlaceRect(12).center.x, 1080f - r.W.PlaceRect(12).center.y), LeftDown = true });
                r.W.Show(false); r.W.Show(true); r.W.Tick(new OneWindowView.Pointer { At = new Vector2(30f, 540f), LeftUp = true });
                Assert.That(r.Dropped, Is.Empty); Assert.That(r.V.Slots[12].Count, Is.EqualTo(3), "closing forgot the grab");
                var all = new List<object>(a); for (int i = 0; i < 40; i++) if (i != 12) all.AddRange(r.Fill("x" + i, 1, i));
                r.Click(12, shift: true); Assert.That(r.V.Slots[12].Count, Is.EqualTo(3), "a full bar takes nothing from a full pack"); Assert.That(r.Said, Is.Not.Empty);
                r.Click(12, right: true); Assert.That(r.V.Slots[12].Count, Is.EqualTo(3), "nowhere to split into"); Assert.That(r.W.Said, Is.Not.Empty, "the no is said in the help line");
                r.Once(all);
            } finally { Gone(r); }
        }
    }
}
