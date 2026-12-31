using GE.Survival.Camp;
using GE.Survival.Loop;
using UnityEngine;

namespace GE.Survival.Hud
{
    // HEATER-2: while Camp/WindShelter goes over the felt heat, what he carries on his body goes to its OnHim: the wind takes a fire's
    // warmth, not the heater's. It stands here because this assembly knows both sides. With gear.heater_2 off the wind takes its share as before.
    // Late in the frame, so it sees what WindShelter did in this one
    [DefaultExecutionOrder(100)]
    sealed class HotOnHim : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Make() => DontDestroyOnLoad(new GameObject("Hot things in the wind", typeof(HotOnHim)));

        WindShelter wind;
        bool given;

        void Update()
        {
            wind = WindShelter.I;
            bool over = wind && wind.isActiveAndEnabled && wind.settings && wind.settings.wind != null && wind.settings.wind.on;
            LoopHot.ByWind = over;
            bool give = over && LoopHot.I;
            if (give == given) return;
            given = give;
            WindShelter.OnHim = give ? Warm : null;
        }

        // his own chest only (AtHim); KeepNow is the share WindShelter has just given this same chest
        float Warm(Vector3 chest)
        {
            if (!LoopHot.I || !wind) return 0f;
            float c = LoopHot.I.AtHim(chest);
            return HotCarry.Two ? c : c * wind.KeepNow;
        }

        void OnDestroy()
        {
            WindShelter.OnHim = null;
            LoopHot.ByWind = false;
        }
    }
}
