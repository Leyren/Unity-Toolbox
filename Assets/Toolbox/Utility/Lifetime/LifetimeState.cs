using System;
using UnityEngine;

namespace Toolbox.Utility.Lifetime
{
    [Serializable]
    public sealed class LifetimeState
    {
        public LifetimeState(float lifetimeSeconds)
        {
            TotalLifetimeSeconds = Mathf.Max(0.01f, lifetimeSeconds);
            AgeSeconds = 0f;
            IsExpired = false;
        }

        public float TotalLifetimeSeconds { get; private set; }

        public float AgeSeconds { get; private set; }
        public float RemainingSeconds => Mathf.Max(0f, TotalLifetimeSeconds - AgeSeconds);

        public float AgeNormalized =>
            TotalLifetimeSeconds > 0f ? Mathf.Clamp01(AgeSeconds / TotalLifetimeSeconds) : 1f;

        public float RemainingNormalized => 1f - AgeNormalized;

        public bool IsExpired { get; private set; }

        public bool IsFrozen { get; set; }

        #region Public API

        public void Reset(float lifetimeSeconds)
        {
            TotalLifetimeSeconds = Mathf.Max(0.01f, lifetimeSeconds);
            Restart();
        }

        public void Restart()
        {
            AgeSeconds = 0f;
            IsExpired = false;
        }

        public void Tick(float deltaTimeSeconds)
        {
            if (IsExpired || IsFrozen) return;

            AgeSeconds += Mathf.Max(0f, deltaTimeSeconds);
            if (AgeSeconds < TotalLifetimeSeconds) return;

            AgeSeconds = TotalLifetimeSeconds;
            IsExpired = true;
        }

        #endregion
    }
}