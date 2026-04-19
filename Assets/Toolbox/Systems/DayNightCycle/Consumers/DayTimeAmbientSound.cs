using UnityEngine;

namespace Toolbox.Systems.DayNightCycle.Consumers
{
    public class DayTimeAmbientSound : DayTimeControlledBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField]
        private AudioSource daySource;

        [SerializeField]
        private AudioSource nightSource;

        [Header("Settings")]
        [SerializeField]
        private AnimationCurve blendCurve = AnimationCurve.Linear(0, 0, 1, 1);

        private float _currentBlend;
        private float _dayBaseVolume;
        private float _nightBaseVolume;

        #region Public API

        public override void ApplyState(DayTimeState state)
        {
            SetBlend(state.DayBlend);
        }

        public void SetBlend(float normalizedTime)
        {
            var evaluated = blendCurve.Evaluate(normalizedTime);
            _currentBlend = Mathf.Clamp01(evaluated);

            ApplyVolumes();
        }

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            if (!daySource || !nightSource)
            {
                Debug.LogError("DayNightAmbientSound requires both AudioSources to be assigned.", this);
                return;
            }

            _dayBaseVolume = daySource.volume;
            _nightBaseVolume = nightSource.volume;

            if (!daySource.isPlaying) daySource.Play();
            if (!nightSource.isPlaying) nightSource.Play();
        }

        #endregion

        #region Private Methods

        private void ApplyVolumes()
        {
            if (!daySource || !nightSource) return;
            daySource.volume = _dayBaseVolume * _currentBlend;
            nightSource.volume = _nightBaseVolume * (1f - _currentBlend);
        }

        #endregion
    }
}