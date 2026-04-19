using System.Collections.Generic;
using Sirenix.OdinInspector;
using Toolbox.Systems.DayNightCycle.Consumers;
using UnityEngine;

namespace Toolbox.Systems.DayNightCycle
{
    [DisallowMultipleComponent]
    public class DayTimeController : MonoBehaviour
    {
        [SerializeField] [Required]
        private DayTimeClock cycleClock;

        [SerializeField]
        [ListDrawerSettings(DraggableItems = true, ShowFoldout = true)]
        private DayTimeControlledBehaviour[] assignedBehaviours;

        private readonly List<IDayTimeControlled> _controlledObjects = new();

        private float _lastAppliedTimeOfDayPercent = -1f;

        #region Public API

        public void Register(IDayTimeControlled controlled)
        {
            if (_controlledObjects.Contains(controlled)) return;
            _controlledObjects.Add(controlled);
        }

        public void Unregister(IDayTimeControlled controlled)
        {
            _controlledObjects.Remove(controlled);
        }

        #endregion

        #region Unity Lifecycle

        private void Start()
        {
            foreach (var behaviour in assignedBehaviours)
            {
                Register(behaviour);
            }
        }

        private void Update()
        {
            var state = cycleClock.CurrentState;
            if (Mathf.Approximately(_lastAppliedTimeOfDayPercent, state.TimeOfDayPercent)) return;

            _lastAppliedTimeOfDayPercent = state.TimeOfDayPercent;
            ApplyStateToAll(state);
        }

        #endregion

        #region Private Methods

        private void ApplyStateToAll(DayTimeState state)
        {
            for (var i = _controlledObjects.Count - 1; i >= 0; i--)
            {
                var controlled = _controlledObjects[i];
                if (controlled == null)
                {
                    _controlledObjects.RemoveAt(i);
                    continue;
                }

                controlled.ApplyState(state);
            }
        }

        #endregion
    }
}