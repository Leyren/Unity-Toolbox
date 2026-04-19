using UnityEngine;
using UnityEngine.Rendering;

namespace Toolbox.Systems.DayNightCycle
{
    [DisallowMultipleComponent]
    public class DayTimeVolumeDriver : MonoBehaviour
    {
        [SerializeField]
        private DayTimeClock cycleClock;

        [SerializeField]
        private Volume nightVolume;

        [SerializeField]
        private bool updateContinuously = true;

        public float CurrentNightWeight => nightVolume ? nightVolume.weight : 0f;

        #region Public API

        public void ApplyCurrentState()
        {
            if (!cycleClock || !nightVolume) return;

            nightVolume.weight = cycleClock.NightBlend;
        }

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            ApplyCurrentState();
        }

        private void Update()
        {
            if (!updateContinuously) return;

            ApplyCurrentState();
        }

        private void OnValidate()
        {
            if (!Application.isPlaying && nightVolume && cycleClock) ApplyCurrentState();
        }

        #endregion
    }
}