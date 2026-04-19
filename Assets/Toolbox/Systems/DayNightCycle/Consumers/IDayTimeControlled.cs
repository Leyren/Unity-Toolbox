namespace Toolbox.Systems.DayNightCycle.Consumers
{
    public interface IDayTimeControlled
    {
        #region Public API

        void ApplyState(DayTimeState state);

        #endregion
    }
}