using UnityEngine;

namespace Toolbox.Systems.DayNightCycle.Consumers
{
    public abstract class DayTimeControlledBehaviour : MonoBehaviour, IDayTimeControlled
    {
        public abstract void ApplyState(DayTimeState state);
    }
}