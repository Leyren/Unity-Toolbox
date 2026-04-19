using UnityEngine;

namespace Toolbox.Utility.Lifetime
{
    namespace Toolbox.Utility
    {
        [DisallowMultipleComponent]
        public sealed class LifetimeBehaviour : MonoBehaviour
        {
            [SerializeField]
            [Min(0.01f)]
            private float lifetimeSeconds = 10f;

            [SerializeField]
            private bool destroyOnExpiry = true;

            [SerializeField]
            private GameObject targetObject;

            public LifetimeState Lifetime { get; private set; }

            #region Unity Lifecycle

            private void Awake()
            {
                Lifetime = new LifetimeState(lifetimeSeconds);
            }

            private void Update()
            {
                Lifetime.Tick(Time.deltaTime);

                if (!Lifetime.IsExpired) return;
                if (destroyOnExpiry && targetObject) Destroy(targetObject);
            }

            #endregion
        }
    }
}