namespace Toolbox.Systems.DayNightCycle
{
    public enum DayTimePhase
    {
        Sunset,
        Night,
        Sunrise,
        Day
    }

    public static class DayNightPhaseExtensions
    {
        #region Public API

        public static bool IsDaySide(this DayTimePhase phase)
        {
            return phase is DayTimePhase.Day or DayTimePhase.Sunrise;
        }

        public static bool IsNightSide(this DayTimePhase phase)
        {
            return phase is DayTimePhase.Night or DayTimePhase.Sunset;
        }

        #endregion
    }
}