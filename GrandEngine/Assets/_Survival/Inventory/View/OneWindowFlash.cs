using UnityEngine;
using UnityEngine.UI;
using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;

[assembly: SheetRowsFrom(typeof(GE.Survival.Inventory.PackFlashSheetRows))]

namespace GE.Survival.Inventory
{
    // PACK-FLASH-1 (the director, 12-31: "Keep the pack open and flash red. Sometimes we might need stuffs while fighting"): a machine
    // hurting him with the window open keeps it open and flashes it red. The red is on the darker world behind the window and on a band
    // just outside its edge, so it never covers a square; it touches no grab, so a drag goes on. Strength and seconds are rows of
    // numbers.csv (pack.hurt_flash, pack.hurt_flash_s). play.one_window only: the game calls Flash from the one window's own frame.
    public sealed class PackFlashSettings
    {
        public static readonly PackFlashSettings Live = new PackFlashSettings();
        public float strength = 0.35f, seconds = 0.4f;
    }
    static class PackFlashSheetRows
    {
        static void Rows()
        {
            Where<PackFlashSettings>(Live);
            H<PackFlashSettings>("pack.hurt_flash", s => s.strength, (s, v) => s.strength = v);
            H<PackFlashSettings>("pack.hurt_flash_s", s => s.seconds, (s, v) => s.seconds = v);
        }
        static System.Collections.Generic.IEnumerable<PackFlashSettings> Live() { yield return PackFlashSettings.Live; }
    }

    public sealed partial class OneWindowView
    {
        const float FlashBandPx = 10f;
        static readonly Color dimColour = new Color(0f, 0f, 0f, 0.45f);
        float flashAt = float.NegativeInfinity; Image flashBand;
        /// <summary>A machine hurt him: the window flashes red for a moment (it stays open, the grab is kept)</summary>
        public void Flash() { flashAt = Time.unscaledTime; Flashes++; }
        public int Flashes { get; private set; }
        /// <summary>For the checks: the band's colour now and its place among the window's children (0: behind every panel)</summary>
        public Color FlashBandColour => flashBand ? flashBand.color : Color.clear;
        public int FlashBandOrder => flashBand ? flashBand.transform.GetSiblingIndex() : -1;
        /// <summary>How much of the flash is left, 1 just hurt to 0 gone (it fades over pack.hurt_flash_s)</summary>
        public float FlashLeft(float now) { float s = PackFlashSettings.Live.seconds; return s <= 0f ? 0f : Mathf.Clamp01(1f - (now - flashAt) / s); }
        void MakeFlash()
        {
            var w = Look.Window; flashBand = Box(win, "hurt flash (PACK-FLASH-1)", Color.clear);
            Put(flashBand.rectTransform, new Rect(w.x - FlashBandPx, w.y - FlashBandPx, w.width + 2f * FlashBandPx, w.height + 2f * FlashBandPx));
            flashBand.transform.SetAsFirstSibling(); // behind the panels: only its rim outside the window shows
        }
        void Flashing()
        {
            if (!flashBand) return;
            float k = FlashLeft(Time.unscaledTime) * Mathf.Clamp01(PackFlashSettings.Live.strength);
            flashBand.color = new Color(red.r, red.g, red.b, k);
            dim.GetComponent<Image>().color = Color.Lerp(dimColour, new Color(red.r, red.g * 0.4f, red.b * 0.4f, dimColour.a), k);
        }
    }
}
