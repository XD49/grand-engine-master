using System;
using System.IO;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.One.Tests
{
    // SAVE-SAFE-1 (the Lead 1 Jan): F5 writes <file>.tmp, closes it, then swaps it in (OneSave.WriteSafe). No Unity scene: files in a folder of
    // its own under the system's temp, taken away after each test.
    public class SaveSafeTests
    {
        string dir, path;
        [SetUp] public void Make() { dir = Path.Combine(Path.GetTempPath(), "ge_savesafe_" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir); path = Path.Combine(dir, "survival_one_debug.sav"); }
        [TearDown] public void Clear() { if (Directory.Exists(dir)) Directory.Delete(dir, true); }

        static byte[] Bytes(int n, byte b) { var x = new byte[n]; for (int i = 0; i < n; i++) x[i] = (byte)(b + i * 7); return x; }
        static void Put(string p, byte[] x) => OneSave.WriteSafe(p, s => s.Write(x, 0, x.Length));

        [Test]
        public void TheFinishedFileIsTheSameBytesAsTodaysDirectWrite()
        {
            var g = new GroundData(Vector2.zero, 30, 20, 0.5f);
            for (int j = 0; j < 20; j++) for (int i = 0; i < 30; i++) g.SetGenerated(i, j, Mathf.Sin(i * 0.3f), 0.4f, GroundKind.FrozenSoil);
            g.ChangeGround(5, 5, -0.3f); g.AddSnow(10, 10, 0.25f);
            var r = new OneSave.Rest { Player = new Vector3(1f, 2f, 3f), Yaw = 45f, Weather = 2, WindDeg = 135f, TimeScale = 10f, FireLit = true, FirePos = new Vector3(4f, 0f, 6f), ClockT = 1234f, ClockPaused = true };
            string today = Path.Combine(dir, "today.sav");
            using (var f = File.Create(today)) OneSave.Write(f, g, r); // the write before SAVE-SAFE-1
            OneSave.WriteSafe(path, f => OneSave.Write(f, g, r));
            CollectionAssert.AreEqual(File.ReadAllBytes(today), File.ReadAllBytes(path));
            Assert.IsFalse(File.Exists(path + ".tmp"), "no .tmp left");
        }

        [Test]
        public void TheFirstSaveWithNoOldFile()
        {
            var a = Bytes(5000, 1); Put(path, a);
            CollectionAssert.AreEqual(a, File.ReadAllBytes(path)); Assert.IsFalse(File.Exists(path + ".tmp")); Assert.IsFalse(File.Exists(path + ".bak"));
        }

        [Test]
        public void ASecondSaveOverTheFirstKeepsTheFirstAsBak()
        {
            var a = Bytes(5000, 1); var b = Bytes(7000, 2); Put(path, a); Put(path, b);
            CollectionAssert.AreEqual(b, File.ReadAllBytes(path)); CollectionAssert.AreEqual(a, File.ReadAllBytes(path + ".bak")); Assert.IsFalse(File.Exists(path + ".tmp"));
        }

        [Test]
        public void AWriteThatThrowsHalfWayKeepsTheOldSave()
        {
            var a = Bytes(5000, 1); Put(path, a);
            Assert.Throws<IOException>(() => OneSave.WriteSafe(path, s => { s.Write(Bytes(3000, 9), 0, 3000); throw new IOException("the disk is full (made up)"); }));
            CollectionAssert.AreEqual(a, File.ReadAllBytes(path), "the old save is untouched"); Assert.IsFalse(File.Exists(path + ".bak"), "nothing was swapped");
        }

        [Test]
        public void ACutTmpLeftByACrashIsIgnored()
        {
            var a = Bytes(5000, 1); Put(path, a);
            File.WriteAllBytes(path + ".tmp", Bytes(100, 5)); // what a crash in mid-write leaves
            CollectionAssert.AreEqual(a, File.ReadAllBytes(path), "the save read is the whole old one");
            var b = Bytes(6000, 3); Put(path, b);
            CollectionAssert.AreEqual(b, File.ReadAllBytes(path), "the next save writes over the cut .tmp"); Assert.IsFalse(File.Exists(path + ".tmp"));
        }

        [Test]
        public void AReaderHoldingTheSaveOpenKeepsTheOldSaveAndItIsSaid()
        {
            var a = Bytes(5000, 1); Put(path, a);
            using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)) // a reader that holds it, as an open viewer would
                Assert.Catch<Exception>(() => Put(path, Bytes(6000, 3)), "the swap fails and goes on to the caller, which says NOT saved");
            CollectionAssert.AreEqual(a, File.ReadAllBytes(path), "the old save is untouched");
        }
    }
}
