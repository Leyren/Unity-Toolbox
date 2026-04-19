using UnityEngine;

namespace Toolbox.Systems.DayNightCycle.Consumers
{
    [DisallowMultipleComponent]
    public class DayTimeSimpleComponentEnabler : DayTimeControlledBehaviour
    {
        [SerializeField]
        private Behaviour[] dayComponents;

        [SerializeField]
        private Behaviour[] nightComponents;

        #region Public API

        public override void ApplyState(DayTimeState state)
        {
            var isNightSide = state.Phase.IsNightSide();

            SetEnabled(dayComponents, !isNightSide);
            SetEnabled(nightComponents, isNightSide);
        }

        #endregion

        #region Private Methods

        private static void SetEnabled(Behaviour[] behaviours, bool enabled)
        {
            if (behaviours == null) return;

            foreach (var t in behaviours)
            {
                if (t) t.enabled = enabled;
            }
        }

        #endregion
    }
}