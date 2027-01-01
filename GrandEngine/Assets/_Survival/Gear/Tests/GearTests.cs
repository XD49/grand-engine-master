using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Inventory;
using GE.Survival.Items;
using GE.Survival.Kept;
using NUnit.Framework;

namespace GE.Survival.Gear.Tests
{
    // ITEM-BASE-1. Pure: no scene and no Unity call, so they also run without the editor (then with -tableDir).
    public class GearTests
    {
        internal static Table Load(string name)
        {
            // the tables of Items are asked for by name, so its assembly has to be in
            Assert.IsNotNull(typeof(Harm).Assembly.GetCustomAttributes(typeof(TablesFromAttribute), false));
            var t = TableReader.Parse(TableReader.Spec(name), File.ReadAllText(Path.Combine(TableReader.Dir, name + ".csv")), name + ".csv");
            Assert.IsFalse(t.Refused, string.Join(" | ", t.Faults));
            return t;
        }

        static GearBook Book() => new GearBook(Load);

        // the real tables, with more rows at the end of some
        static GearBook BookWith(params (string table, string rows)[] more) => new GearBook(name =>
        {
            string text = File.ReadAllText(Path.Combine(TableReader.Dir, name + ".csv")).TrimEnd();
            foreach (var m in more.Where(m => m.table == name))
                text += "\n" + m.rows;
            var t = TableReader.Parse(TableReader.Spec(name), text, name + ".csv");
            Assert.IsFalse(t.Refused, string.Join(" | ", t.Faults));
            return t;
        });

        static ulong made;
        static ThingId NewId(int maker = 0) => new ThingId(0x7f3a, KeptId.Made(maker, ++made));

        // a gun with its magazine in and its mods in their slots
        static Weapon Gun(GearBook book, string row, string magazine, params string[] mods)
        {
            var w = book.Make(row, NewId());
            Assert.IsNotNull(w, row);
            for (int i = 0; i < mods.Length; i++)
                Assert.AreEqual(Fit.Yes, w.PutMod(i, mods[i]), $"{row}: {mods[i]}");
            w.Load(magazine ?? book.PlainMagazine(w.Kind.Takes).Id, 99);
            return w;
        }

        // ---- the rows ----

        [Test]
        public void EveryRowLoadsAndNamesOnlyWhatIsThere()
        {
            var b = Book();
            Assert.IsEmpty(b.Faults);
            Assert.AreEqual(Load("weapons").Rows.Count, b.Weapons.Count);
            Assert.AreEqual(Load("magazines").Rows.Count, b.Magazines.Count);
            Assert.AreEqual(Load("mods").Rows.Count, b.Mods.Count);
            Assert.AreEqual(Load("bonuses").Rows.Count, b.Bonuses.Count);
            var harms = new[] { Harm.Bullet, Harm.Blast, Harm.Cut, Harm.Crush };
            foreach (var t in b.Types.Values)
                CollectionAssert.Contains(harms, t.Harm, t.Id);
            foreach (var m in b.Mods.Values.Where(m => m.Harm != null))
                CollectionAssert.Contains(harms, m.Harm, m.Id);
        }

        [Test]
        public void AnIdIsOneThingInAllTheTablesAndAThingHeCanCarry()
        {
            var b = Book();
            var all = b.Weapons.Keys.Concat(b.Magazines.Keys).Concat(b.Mods.Keys).Concat(b.Bonuses.Keys).ToList();
            CollectionAssert.AllItemsAreUnique(all);
            var things = Load("things");
            foreach (var id in b.Weapons.Keys.Concat(b.Magazines.Keys).Concat(b.Mods.Keys))
                Assert.IsTrue(things.Has(id), $"{id}: no row in things.csv");
            foreach (var id in b.Weapons.Keys)
                Assert.AreEqual(1, things[id].Whole("stack"), $"{id}: a weapon never stacks");
            Assert.AreEqual(6, things["magazine"].Whole("stack"), "the Lead's ruling");
        }

        [Test]
        public void TheFirstThreeGunsHaveThreeSlotsAndTheSamePower()
        {
            var b = Book();
            foreach (var (row, hit) in new[] { ("rifle", 14f), ("shotgun", 116f), ("sniper", 154f) })
            {
                var n = Gun(b, row, null).Numbers;
                Assert.AreEqual(3, b.Weapons[row].ModSlots, row);
                Assert.AreEqual(hit, n.Damage, 0.01f, row);
                Assert.AreEqual(140f, n.DamageASecond, 1.5f, row);
            }
        }

        // WEAPON-CLASSES-2: the first raid is meant for a finished build with hard magazines
        [Test]
        public void AtFirstRaidStrengthTheGunsAreLevelAgain()
        {
            var b = Book();
            var hard = new Dictionary<string, string> { ["rifle"] = "hard_magazine", ["shotgun"] = "hard_shells", ["sniper"] = "hard_clip" };
            foreach (var (gun, magazine) in hard.Select(h => (h.Key, h.Value)))
            {
                Assert.AreEqual(180f, Gun(b, gun, magazine).Numbers.DamageASecond, 3f, gun);
                // the better guns, for when they come: level too
                Assert.AreEqual(215f, Gun(b, gun + "_2", magazine).Numbers.DamageASecond, 3f, gun + "_2");
            }
            // these two are uneven on purpose: one is for the Shepherd, one for plates
            var uneven = new[] { "shotgun_double", "sniper_plate" };
            foreach (var r in Load("gun_builds").Rows)
            {
                float a = Gun(b, r.Text("weapon"), hard[r.Text("weapon")], r.List("mods").ToArray()).Numbers.DamageASecond;
                if (!uneven.Contains(r.Id))
                    Assert.That(a, Is.InRange(212f, 245f), r.Id);
                else
                    Assert.That(a, Is.InRange(178f, 260f), r.Id);
            }
        }

        // the goal: two or three mods, from one pool that says itself what it fits
        [Test]
        public void EveryBuildTakesTwoOrThreeModsAndOneOfAKind()
        {
            var b = Book();
            foreach (var r in Load("gun_builds").Rows)
            {
                var mods = r.List("mods").Select(m => b.Mods[m]).ToList();
                Assert.That(mods.Count, Is.InRange(2, 3), r.Id);
                Assert.AreEqual(mods.Count, mods.Select(m => m.Kind).Distinct().Count(), r.Id);
            }
            Assert.AreEqual(3, b.Mods.Values.Count(m => m.Fits.Count > 0), "each gun has one of its own");
        }

        [Test]
        public void EveryGunHasThreeBuilds()
        {
            foreach (var g in Load("gun_builds").Rows.GroupBy(r => r.Text("weapon")))
                Assert.AreEqual(3, g.Count(), g.Key);
            Assert.AreEqual(9, Load("gun_builds").Rows.Count);
        }

        // ---- the sums ----

        [Test]
        public void EveryBuildReachesItsStatedNumbers()
        {
            var b = Book();
            // the page cuts the fraction off
            foreach (var r in Load("gun_builds").Rows)
            {
                var bare = Gun(b, r.Text("weapon"), null).Numbers;
                var n = Gun(b, r.Text("weapon"), null, r.List("mods").ToArray()).Numbers;
                Assert.AreEqual(r.Number("shot"), n.Damage, 0.51f, $"{r.Id}: shot");
                Assert.AreEqual(r.Number("a_second"), n.FireRate, 0.051f, $"{r.Id}: shots a second");
                Assert.AreEqual(r.Number("paper"), n.DamageASecond / bare.DamageASecond, 0.0051f, $"{r.Id}: damage a second against the bare gun");
                Assert.AreEqual(r.Number("one_magazine"), n.DamageInOne, 1f, $"{r.Id}: damage in one magazine");
                Assert.AreEqual(r.Text("harm"), n.Harm, $"{r.Id}: harm");
            }
        }

        [Test]
        public void TheLadderStepsAreTheApprovedOnes()
        {
            var b = Book();
            Assert.AreEqual(14f, Gun(b, "rifle", "magazine").Numbers.Damage, 0.01f);
            Assert.AreEqual(18f, Gun(b, "rifle", "hard_magazine").Numbers.Damage, 0.01f);
            Assert.AreEqual(22.5f, Gun(b, "rifle", "hard_magazine", "tight_barrel").Numbers.Damage, 0.01f);
            Assert.AreEqual(26.9f, Gun(b, "rifle_2", "hard_magazine", "tight_barrel").Numbers.Damage, 0.05f);
            var top = Gun(b, "rifle_2", "hard_magazine", "tight_barrel", "heavy_rounds").Numbers;
            Assert.AreEqual(34.9f, top.Damage, 0.05f);
            Assert.AreEqual(8f, top.FireRate, 0.001f);
        }

        [Test]
        public void AddedThenIncreasedOnceThenEachMore()
        {
            var e = new List<Effect>
            {
                new Effect(Stat.damage, Step.more, 0.5f),
                new Effect(Stat.damage, Step.increased, 0.1f),
                new Effect(Stat.damage, Step.added, 10f),
                new Effect(Stat.damage, Step.more, -0.2f),
                new Effect(Stat.damage, Step.increased, 0.4f),
                new Effect(Stat.fire_rate, Step.more, 9f),
            };
            Assert.AreEqual((10f + 10f) * 1.5f * 1.5f * 0.8f, GearStats.Of(Stat.damage, 10f, e), 1e-4f);
            e.Add(new Effect(Stat.damage, Step.more, -3f));
            Assert.AreEqual(0f, GearStats.Of(Stat.damage, 10f, e), "never below 0");
        }

        [TestCase("damage.more:0.3", true)]
        [TestCase("damage.more", false)]
        [TestCase("damage.more:", false)]
        [TestCase("damage.more:NaN", false)]
        [TestCase("damage.most:0.3", false)]
        [TestCase("damge.more:0.3", false)]
        [TestCase("0.2:0.3", false)]
        [TestCase("damage:0.3", false)]
        public void AnEffectIsReadOrRefused(string word, bool ok) => Assert.AreEqual(ok, Effect.Read(word, out _));

        [Test]
        public void ARollStaysBetweenItsEnds()
        {
            var n = Gun(Book(), "rifle", "magazine").Numbers;
            Assert.AreEqual(12f, n.Roll(0f), 1e-4f);
            Assert.AreEqual(16f, n.Roll(1f), 1e-4f);
            Assert.AreEqual(14f, n.Roll(0.5f), 1e-4f);
        }

        [Test]
        public void AWeaponTypesModsOnlyChangeTheirOwnNumbers()
        {
            var b = Book();
            var bare = Gun(b, "rifle", null).Numbers;
            Assert.AreEqual(1, bare.ShotsAPull);
            Assert.AreEqual(0f, bare.ThroughX(1));
            var burst = Gun(b, "rifle", null, "burst_trigger").Numbers;
            Assert.AreEqual(3, burst.ShotsAPull);
            var pierce = Gun(b, "rifle", null, "pierce").Numbers;
            Assert.AreEqual(1f, pierce.ThroughX(0));
            Assert.AreEqual(0.8f, pierce.ThroughX(1), 1e-4f);
            Assert.AreEqual(0f, pierce.ThroughX(2));
            var far = Gun(b, "sniper", null, "long_barrel").Numbers;
            Assert.AreEqual(90f, far.FullM, 1e-3f);
            Assert.AreEqual(1.4f, far.RaiseX, 1e-4f);
            Assert.Less(far.SpreadDeg, Gun(b, "sniper", null).Numbers.SpreadDeg);
        }

        // ---- one pool of mods ----

        [Test]
        public void AModGoesOnlyInAWeaponItFits()
        {
            var b = Book();
            foreach (var w in b.Weapons.Values)
                foreach (var m in b.Mods.Values)
                {
                    bool fits = m.Fits.Count == 0 || m.Fits.Contains(w.Type.Id);
                    var gun = b.Make(w.Id, NewId());
                    Assert.AreEqual(fits ? Fit.Yes : Fit.NotForThisWeapon, gun.PutMod(0, m.Id), $"{m.Id} in {w.Id}");
                    Assert.AreEqual(fits ? m.Id : null, gun.Mods[0]);
                }
            Assert.AreEqual(Fit.NotForThisWeapon, b.Make("shotgun", NewId()).CanFit(0, "burst_trigger"));
            Assert.AreEqual(Fit.NotForThisWeapon, b.Make("rifle", NewId()).CanFit(0, "plate_cracker"));
        }

        [Test]
        public void OneModOfAKindAndOneInASlot()
        {
            var w = Book().Make("rifle", NewId());
            Assert.AreEqual(Fit.Yes, w.PutMod(0, "tight_barrel"));
            Assert.AreEqual(Fit.KindTaken, w.PutMod(1, "long_barrel"));
            Assert.AreEqual(Fit.SlotFull, w.PutMod(0, "heavy_rounds"));
            Assert.AreEqual(Fit.NoSuchSlot, w.PutMod(3, "heavy_rounds"));
            Assert.AreEqual(Fit.NoSuchMod, w.PutMod(1, "magazine"));
            Assert.AreEqual(Fit.NoSuchMod, w.PutMod(1, null));
            Assert.AreEqual("tight_barrel", w.TakeMod(0));
            Assert.AreEqual(Fit.Yes, w.PutMod(1, "long_barrel"));
            Assert.IsNull(w.TakeMod(0));
        }

        [Test]
        public void OneMoreWeaponMagazineOrModIsOnlyARow()
        {
            var b = BookWith(
                ("weapon_types", "pistol,Pistol,1,15,40,0.5,1,bullet"),
                ("weapons", "pistol_9,Pistol,pistol,2,10,10,4,1,pistol,2"),
                ("magazines", "nine,Nine,pistol,12,damage.added:5"),
                ("mods", "drum,Drum,well,pistol,rounds.more:1.5,,Many rounds."));
            Assert.IsEmpty(b.Faults);
            var n = Gun(b, "pistol_9", null, "drum", "tight_barrel").Numbers;
            Assert.AreEqual(15f * 1.25f, n.Damage, 1e-3f);
            Assert.AreEqual(30, n.Rounds);
        }

        [Test]
        public void ARowThatNamesNothingIsLeftOutAndTold()
        {
            var b = BookWith(
                ("weapons", "odd_1,Odd,bow,1,1,2,1,1,rifle,3\nodd_2,Odd,rifle,1,1,2,1,1,arrows,3\nodd_3,Odd,rifle,1,3,2,1,1,rifle,3"),
                ("mods", "odd_4,Odd,round,bow,,,x\nodd_5,Odd,round,,damage.most:1,,x"),
                ("bonuses", "odd_6,Odd,damage,0,1,1,\nodd_7,Odd,damage.more,2,1,1,"));
            Assert.AreEqual(7, b.Faults.Count, string.Join(" | ", b.Faults));
            Assert.AreEqual(Book().Weapons.Count, b.Weapons.Count);
            Assert.AreEqual(Book().Mods.Count, b.Mods.Count);
            Assert.IsNull(b.Make("odd_1", NewId()));
        }

        // ---- shooting and loading ----

        [Test]
        public void AReloadTakesItsMagazinesAndLosesTheRoundsLeft()
        {
            var b = Book();
            var w = Gun(b, "rifle", null);
            Assert.AreEqual(45, w.Left);
            for (int i = 0; i < 40; i++)
                Assert.AreEqual(1f, w.Shoot());
            Assert.AreEqual(1, w.Load("magazine", 3));
            Assert.AreEqual(45, w.Left, "the 5 left are lost");
            for (int i = 0; i < 40; i++)
                w.Shoot();
            w.PutMod(0, "big_magazine");
            Assert.AreEqual(2, w.Load("magazine", 3, keepLeft: true));
            Assert.AreEqual(90, w.Left, "never more than it holds");
            Assert.AreEqual(1, w.Load("magazine", 1));
            Assert.AreEqual(45, w.Left, "one magazine fills half");
            Assert.AreEqual(1, w.Load("magazine", 1, keepLeft: true));
            Assert.AreEqual(90, w.Left);
            Assert.AreEqual(0, w.Load("magazine", 0));
            Assert.AreEqual(0, w.Load("shotgun_shells", 5), "another family");
            Assert.AreEqual(0, w.Load("nothing", 5));
            Assert.AreEqual(90, w.Left);
            w.TakeMod(0);
            Assert.AreEqual(45, w.Left, "what no longer fits is gone");
        }

        [Test]
        public void TheLastShellOfATwinTriggerIsHalfAShot()
        {
            var w = Gun(Book(), "shotgun", null, "twin_trigger");
            Assert.AreEqual(2, w.Numbers.RoundsAShot);
            var text = w.Out().Replace("left=8", "left=3");
            w = Weapon.In(Book(), text);
            Assert.AreEqual(1f, w.Shoot());
            Assert.AreEqual(0.5f, w.Shoot());
            Assert.AreEqual(0f, w.Shoot());
            Assert.AreEqual(0, w.Left);
        }

        [Test]
        public void ANewGunIsEmptyAndDoesNotShoot()
        {
            var w = Book().Make("rifle", NewId());
            Assert.IsNull(w.Loaded);
            Assert.AreEqual(0f, w.Shoot());
            Assert.AreEqual(0, w.Numbers.Rounds);
        }

        // ---- ids ----

        [Test]
        public void TwoPlayersAndTheWorldNeverMakeTheSameId()
        {
            var seen = new HashSet<ThingId>();
            foreach (uint world in new uint[] { 1, 2 })
                for (int maker = 0; maker < 4; maker++)
                    for (ulong n = 1; n < 50; n++)
                        Assert.IsTrue(seen.Add(new ThingId(world, KeptId.Made(maker, n))));
            Assert.AreEqual(Players.MakerOf(2), new ThingId(1, KeptId.Made(Players.MakerOf(2), 5)).Maker);
            Assert.AreEqual(-1, new ThingId(1, 77).Maker, "grown from the seed");
        }

        [Test]
        public void AnIdComesBackExactlyFromItsText()
        {
            foreach (var id in new[] { new ThingId(uint.MaxValue, KeptId.Made(KeptId.LastMaker, KeptId.LastCounter)), new ThingId(0, 1), ThingId.None })
            {
                Assert.IsTrue(ThingId.Read(id.ToString(), out var back));
                Assert.AreEqual(id, back);
            }
            foreach (var bad in new[] { null, "", "1", "1.2.3", "x.1", "1.-2", "1." })
                Assert.IsFalse(ThingId.Read(bad, out _), bad);
        }

        // ---- save and load ----

        static GearBook WithBonuses() => BookWith(("bonuses", "sharp,Sharp,damage.increased,0.1,0.3,1,\nquick,Quick,reload.more,-0.3,-0.1,1,rifle"));

        [Test]
        public void AWeaponComesBackWithEverythingOnIt()
        {
            var b = WithBonuses();
            var w = b.Make("rifle", NewId(Players.MakerOf(1)), "rare");
            w.PutMod(2, "tight_barrel");
            w.PutMod(0, "heavy_rounds");
            w.AddBonus("sharp", 0.1234567f);
            w.AddBonus("quick", -0.2f);
            w.Load("hard_magazine", 2);
            w.Shoot();
            w.Wants = "magazine";
            w.DroppedFor = 2;
            var back = Weapon.In(b, w.Out());
            Same(w, back);
            Assert.AreEqual(w.Out(), back.Out());
            Assert.AreEqual(18f * (1f + 0.25f + 0.1234567f) * 1.3f, back.Numbers.Damage, 1e-3f, "bonus and mod are one sum");
            Assert.AreEqual(1.6f, back.Numbers.ReloadS, 1e-4f);
            StringAssert.DoesNotContain("|", w.Out(), "the thing saves part their words with it");
        }

        [Test]
        public void AnUnknownRowOrWordIsKeptThroughALoadAndASave()
        {
            var b = Book();
            var w = Gun(b, "rifle", "magazine");
            string newer = w.Out() + ";mods=,laser_sight,;charm=owl:3";
            var back = Weapon.In(b, newer);
            Assert.AreEqual(14f, back.Numbers.Damage, 1e-3f, "what is not known does nothing");
            StringAssert.Contains("mods=,laser_sight,", back.Out());
            StringAssert.Contains("charm=owl:3", back.Out());
            var gone = Weapon.In(b, w.Out().Replace("row=rifle", "row=rail_gun"));
            Assert.IsNull(gone.Numbers);
            Assert.AreEqual(0f, gone.Shoot());
            StringAssert.Contains("row=rail_gun", gone.Out());
            StringAssert.Contains("left=45", gone.Out());
        }

        [Test]
        public void TextThatIsNoWeaponGivesNone()
        {
            foreach (var bad in new[] { null, "", "rifle", "row=rifle", "id=1.2", "id=1.2;row=", "id=x;row=rifle", "id=1.2;row=rifle;left=many", "id=1.2;row=rifle;bonuses=sharp" })
                Assert.IsNull(Weapon.In(Book(), bad), bad);
        }

        // the playing pack: weapons and loose things, out as lines of text and back into a new pack
        [Test]
        public void APackWithModdedGunsComesBackTheSame()
        {
            var b = WithBonuses();
            var things = Load("things");
            var pack = NewPack(things);
            var a = Gun(b, "rifle", "hard_magazine", "fast_feed", "big_magazine", "tight_barrel");
            var c = Gun(b, "rifle", "magazine");
            var s = Gun(b, "shotgun", null, "twin_trigger");
            c.AddBonus("sharp", 0.3f);
            a.Shoot();
            foreach (var w in new[] { a, c, s })
                Assert.GreaterOrEqual(pack.Add(w.Row, w), 0);
            for (int i = 0; i < 8; i++)
                pack.Add("magazine", "magazine");
            pack.Add("tight_barrel", "tight_barrel");
            Assert.AreEqual(2, pack.Slots.Count(x => x.Id == "rifle"), "each gun has its own place");
            CollectionAssert.AreEquivalent(new[] { 6, 2 }, pack.Slots.Where(x => x.Id == "magazine").Select(x => x.Count));

            var lines = Out(pack);
            var back = In(b, things, lines);
            CollectionAssert.AreEqual(lines, Out(back));
            for (int i = 0; i < pack.Slots.Length; i++)
            {
                Assert.AreEqual(pack.Slots[i].Id, back.Slots[i].Id);
                Assert.AreEqual(pack.Slots[i].Count, back.Slots[i].Count);
                for (int k = 0; k < pack.Slots[i].Count; k++)
                    if (pack.Slots[i].Things[k] is Weapon w)
                        Same(w, (Weapon)back.Slots[i].Things[k]);
            }
            Assert.AreEqual(3, back.Slots.SelectMany(x => x.Things).OfType<Weapon>().Select(w => w.Id).Distinct().Count());
        }

        [Test]
        public void AWeaponKeepsItselfFromGroundToPackToBoxToAnotherPlayer()
        {
            var b = Book();
            var things = Load("things");
            var w = Gun(b, "rifle", "hard_magazine", "heavy_rounds");
            string was = w.Out();
            var his = NewPack(things);
            var box = NewPack(things);
            var hers = NewPack(things);
            int at = his.Add(w.Row, w);
            box.Add(w.Row, his.TakeFrom(at));
            at = hers.Add(w.Row, box.TakeFrom(0));
            Assert.AreEqual(0, his.Total + box.Total);
            Assert.AreSame(w, hers.Slots[at].Things[0]);
            Assert.AreEqual(was, w.Out());
        }

        [Test]
        public void TwoGunsOfTheSameRowShareNothing()
        {
            var b = Book();
            var one = Gun(b, "rifle", "magazine");
            var two = Gun(b, "rifle", "magazine");
            one.PutMod(0, "heavy_rounds");
            one.Shoot();
            Assert.AreEqual(45, two.Left);
            Assert.AreEqual(14f, two.Numbers.Damage, 1e-3f);
            Assert.IsNull(two.Mods[0]);
        }

        internal static Inventory.Inventory NewPack(Table things) => new Inventory.Inventory { StackOf = id => things[id].Whole("stack") };

        static List<string> Out(Inventory.Inventory pack)
        {
            var l = new List<string>();
            for (int i = 0; i < pack.Slots.Length; i++)
                foreach (var t in pack.Slots[i].Things)
                    l.Add($"{i} {pack.Slots[i].Id} {(t as Weapon)?.Out()}");
            return l;
        }

        static Inventory.Inventory In(GearBook b, Table things, List<string> lines)
        {
            var pack = NewPack(things);
            foreach (var line in lines)
            {
                var p = line.Split(' ');
                var slot = pack.Slots[int.Parse(p[0])];
                slot.Id = p[1];
                slot.Things.Add(p[2].Length > 0 ? (object)Weapon.In(b, p[2]) : p[1]);
            }
            return pack;
        }

        static void Same(Weapon a, Weapon b)
        {
            Assert.AreEqual(a.Id, b.Id);
            Assert.AreEqual(a.Row, b.Row);
            Assert.AreEqual(a.Rarity, b.Rarity);
            Assert.AreEqual(a.Loaded, b.Loaded);
            Assert.AreEqual(a.Left, b.Left);
            Assert.AreEqual(a.Wants, b.Wants);
            Assert.AreEqual(a.DroppedFor, b.DroppedFor);
            CollectionAssert.AreEqual(a.Mods, b.Mods);
            CollectionAssert.AreEqual(a.Bonuses, b.Bonuses);
            Assert.AreEqual(a.Numbers.Damage, b.Numbers.Damage);
            Assert.AreEqual(a.Numbers.Rounds, b.Numbers.Rounds);
        }
    }
}
