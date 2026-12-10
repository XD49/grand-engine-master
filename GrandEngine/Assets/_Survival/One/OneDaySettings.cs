using UnityEngine;

namespace GE.Survival.One
{
    // Survival_One's day and night: the clock (lengths, start, temperatures) and the light rows. Tune in the Inspector while playing.
    [CreateAssetMenu(menuName = "Survival/One Day Settings", fileName = "OneDaySettings")]
    public sealed class OneDaySettings : ScriptableObject
    {
        public DayClockSettings clock = new DayClockSettings();
        public DayLookSettings look = new DayLookSettings();
        [Tooltip("The CLEAR weather's own look (key 8): blue sky, moving sun, orange first/last light, stars")] public ClearLookSettings clear = new ClearLookSettings();
    }
}
