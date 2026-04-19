namespace Toolbox.Systems.DayNightCycle
{
    public sealed class DayTimeState
    {
        #region Properties

        public DayTimePhase Phase { get; }

        public float TimeOfDayPercent { get; }

        public float NightBlend { get; }

        public float DayBlend => 1f - NightBlend;

        #endregion

        #region Construction

        public DayTimeState(DayTimePhase phase, float timeOfDayPercent, float nightBlend)
        {
            Phase = phase;
            TimeOfDayPercent = timeOfDayPercent;
            NightBlend = nightBlend;
        }

        #endregion

        #region Public API

        public override string ToString()
        {
            return $"DayNightState(Phase={Phase}, Time={TimeOfDayPercent:0.000}, NightBlend={NightBlend:0.000})";
        }

        #endregion
    }
}