using GE.Survival.Loop;

namespace GE.Survival.Camp
{
    // WORN-BY-HAND-1: what is worn for warmth (wear.csv, does = warm). The made clothes keep their own number of the sheet; any other piece
    // gives its row's degrees, or the dead man's coat's where the row has none yet
    sealed class WarmWear : IWearEffect
    {
        string coat = FrozenDead.CoatId;
        public string Does => "warm";
        public string Works => FrozenDead.ClothesOn ? FrozenDead.ClothesId : FrozenDead.CoatC > 0f ? coat : null;
        public void On(WornGear who, WearRow row, GearThing t)
        {
            var f = FrozenDead.I;
            if (!f) return;
            f.SetClothes(row.Id == FrozenDead.ClothesId);
            if (FrozenDead.ClothesOn) return;
            coat = row.Id;
            FrozenDead.CoatC = row.WarmC > 0f ? row.WarmC : FrozenDead.CoatWarmC();
        }
        public void Off(WornGear who, WearRow row, GearThing t) { if (FrozenDead.I) FrozenDead.I.SetClothes(false); }
        public void Sync(WornGear who, WearRow row, GearThing t) { }
    }
}
