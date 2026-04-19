using UnityEngine;

namespace Toolbox.Systems.DayNightCycle
{
    [DisallowMultipleComponent]
    public class DayTimeClock : MonoBehaviour
    {
        [SerializeField] [Min(0.01f)]
        private float dayLengthSeconds = 120f;

        [SerializeField] [Min(0.01f)]
        private float nightLengthSeconds = 90f;

        [SerializeField] [Range(0f, 1f)]
        private float startTimeOfDayPercent;

        [SerializeField]
        private bool autoAdvance = true;

        [SerializeField] [Range(0f, 1f)]
        private float sunriseStartPercent = 0.20f;

        [SerializeField] [Range(0f, 1f)]
        private float dayStartPercent = 0.30f;

        [SerializeField] [Range(0f, 1f)]
        private float sunsetStartPercent = 0.70f;

        [SerializeField] [Range(0f, 1f)]
        private float nightStartPercent = 0.80f;

        public float TotalCycleLengthSeconds => dayLengthSeconds + nightLengthSeconds;

        public float DayLengthSeconds => dayLengthSeconds;

        public float NightLengthSeconds => nightLengthSeconds;

        public float TimeOfDaySeconds { get; private set; }

        public float TimeOfDayPercent
        {
            get
            {
                var totalCycleLengthSeconds = TotalCycleLengthSeconds;
                return TimeOfDaySeconds / totalCycleLengthSeconds;
            }
        }

        public float SunriseStartPercent => sunriseStartPercent;

        public float DayStartPercent => dayStartPercent;

        public float SunsetStartPercent => sunsetStartPercent;

        public float NightStartPercent => nightStartPercent;

        public DayTimePhase CurrentPhase => EvaluatePhase(TimeOfDayPercent);

        public float NightBlend => EvaluateNightBlend(TimeOfDayPercent);

        public DayTimeState CurrentState => EvaluateState(TimeOfDayPercent);

        #region Public API

        public void Advance(float deltaSeconds)
        {
            var totalCycleLengthSeconds = TotalCycleLengthSeconds;
            TimeOfDaySeconds = Mathf.Repeat(TimeOfDaySeconds + deltaSeconds, totalCycleLengthSeconds);
        }

        public float EvaluateNightBlend(float timeOfDayPercent)
        {
            var wrappedPercent = Mathf.Repeat(timeOfDayPercent, 1f);

            if (wrappedPercent < sunriseStartPercent) return 1f;

            if (wrappedPercent < dayStartPercent)
                return 1f - Mathf.InverseLerp(sunriseStartPercent, dayStartPercent, wrappedPercent);

            if (wrappedPercent < sunsetStartPercent) return 0f;

            return wrappedPercent < nightStartPercent
                ? Mathf.InverseLerp(sunsetStartPercent, nightStartPercent, wrappedPercent)
                : 1f;
        }

        public DayTimePhase EvaluatePhase(float timeOfDayPercent)
        {
            var wrappedPercent = Mathf.Repeat(timeOfDayPercent, 1f);

            if (wrappedPercent < sunriseStartPercent) return DayTimePhase.Night;

            if (wrappedPercent < dayStartPercent) return DayTimePhase.Sunrise;

            if (wrappedPercent < sunsetStartPercent) return DayTimePhase.Day;

            return wrappedPercent < nightStartPercent ? DayTimePhase.Sunset : DayTimePhase.Night;
        }

        public DayTimeState EvaluateState(float timeOfDayPercent)
        {
            var wrappedPercent = Mathf.Repeat(timeOfDayPercent, 1f);
            var phase = EvaluatePhase(wrappedPercent);
            var nightBlend = EvaluateNightBlend(wrappedPercent);
            return new DayTimeState(phase, wrappedPercent, nightBlend);
        }

        public void SetTimeOfDayPercent(float percent)
        {
            var wrappedPercent = Mathf.Repeat(percent, 1f);
            TimeOfDaySeconds = wrappedPercent * TotalCycleLengthSeconds;
        }

        public void SetTimeOfDaySeconds(float absoluteSeconds)
        {
            TimeOfDaySeconds = Mathf.Repeat(absoluteSeconds, TotalCycleLengthSeconds);
        }

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            SetTimeOfDayPercent(startTimeOfDayPercent);
        }

        private void Update()
        {
            if (!autoAdvance) return;

            Advance(Time.deltaTime);
        }

        private void OnValidate()
        {
            dayLengthSeconds = Mathf.Max(0.01f, dayLengthSeconds);
            nightLengthSeconds = Mathf.Max(0.01f, nightLengthSeconds);
            startTimeOfDayPercent = Mathf.Repeat(startTimeOfDayPercent, 1f);

            sunriseStartPercent = Mathf.Clamp01(sunriseStartPercent);
            dayStartPercent = Mathf.Clamp01(dayStartPercent);
            sunsetStartPercent = Mathf.Clamp01(sunsetStartPercent);
            nightStartPercent = Mathf.Clamp01(nightStartPercent);

            if (dayStartPercent < sunriseStartPercent) dayStartPercent = sunriseStartPercent;

            if (sunsetStartPercent < dayStartPercent) sunsetStartPercent = dayStartPercent;

            if (nightStartPercent < sunsetStartPercent) nightStartPercent = sunsetStartPercent;

            if (!Application.isPlaying) TimeOfDaySeconds = startTimeOfDayPercent * TotalCycleLengthSeconds;
        }

        #endregion
    }
}