using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Signals.SignalsSheetRows))]

namespace GE.Survival.Signals
{
    static class SignalsSheetRows
    {
        static void Rows()
        {
            Where<SignalSettings>(() => new[] { Signals.Set });
            H<SignalSettings>("signals.fire_every_s", s => s.fireEveryS, (s, v) => s.fireEveryS = v);
            H<SignalSettings>("signals.shot_keep_s", s => s.shotKeepS, (s, v) => s.shotKeepS = v);
            SwStatic("signals.list", () => Signals.On, v => Signals.On = v); // SIGNALS-1, off: fires and shots are found as before
            SwStatic("signals.any_fire", () => Signals.AnyFire, v => Signals.AnyFire = v); // SIGNALS-1, off: the old patrol visits the crash's fires only
        }
    }
}
