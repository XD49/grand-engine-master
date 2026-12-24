using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    // VEH-2 (the director, 12-24): a running engine draws machines like a fire. It is one more giver in the list of heat they read (HeatSources); nothing in the machines knows about vehicles.
    //   Running, it warms up and is noticed from further and further, to its full distance. Off, it cools and is noticed less and less, until nothing is left.
    [RequireComponent(typeof(VehicleBody))]
    public sealed class VehicleEngine : MonoBehaviour, IHeatGiver, IHeatSource
    {
        VehicleBody body;
        public bool On { get; private set; }
        /// <summary>0 cold .. 1 at full heat</summary>
        public float Heat { get; private set; }
        /// <summary>Machines notice it from this far now, m</summary>
        public float NoticeM => body && body.S != null ? (VehicleModules.Has(body.S, VehicleModules.Heater) ? body.S.noticeHeaterM : body.S.noticeM) * Heat : 0f;

        void Awake() { body = GetComponent<VehicleBody>(); body.EngineOn = false; }
        void OnEnable() => HeatSources.Add(this);
        void OnDisable() => HeatSources.Remove(this);

        public void Switch(bool on)
        {
            On = on;
            body.EngineOn = on;
        }
        void Update()
        {
            if (body.S == null) return;
            float s = On ? body.S.warmS : body.S.coolS;
            Heat = s <= 0.01f ? (On ? 1f : 0f) : Mathf.MoveTowards(Heat, On ? 1f : 0f, Time.deltaTime / s);
        }
        void IHeatGiver.HotNow(List<IHeatSource> into) { if (NoticeM > 0.5f) into.Add(this); }
        Vector3 IHeatSource.HotPlace(Vector3 from) => body.Hull ? body.Hull.ClosestPoint(from) : transform.position;
    }
}
