using UnityEngine;

namespace Toolbox.Camera
{
    /// <summary>
    ///     A camera that follows a certain target, while respecting the given bounds (imagine: a Top-Down game with a fixed
    ///     map size, making sure the camera does not go beyond the map area).
    ///     Also works for multiple colliders combined (will consider the overlapping bounding box as bounds then)
    /// </summary>
    public sealed class BoundedCameraFollow : MonoBehaviour
    {
        [SerializeField]
        private Transform target;

        [SerializeField]
        private UnityEngine.Camera targetCamera;

        [SerializeField]
        private BoxCollider2D[] bounds;

        #region Unity Lifecycle

        private void LateUpdate()
        {
            if (!targetCamera || !target) return;

            var cameraPosition = targetCamera.transform.position;
            var targetPosition = target.position;

            var clampedX = targetPosition.x;
            var clampedY = targetPosition.y;

            if (TryGetCombinedBounds(out var combinedBounds))
            {
                var verticalExtent = targetCamera.orthographicSize;
                var horizontalExtent = verticalExtent * targetCamera.aspect;

                var minX = combinedBounds.min.x + horizontalExtent;
                var maxX = combinedBounds.max.x - horizontalExtent;
                var minY = combinedBounds.min.y + verticalExtent;
                var maxY = combinedBounds.max.y - verticalExtent;

                clampedX = minX > maxX
                    ? combinedBounds.center.x
                    : Mathf.Clamp(targetPosition.x, minX, maxX);

                clampedY = minY > maxY
                    ? combinedBounds.center.y
                    : Mathf.Clamp(targetPosition.y, minY, maxY);
            }

            targetCamera.transform.position = new Vector3(
                clampedX,
                clampedY,
                cameraPosition.z);
        }

        #endregion

        #region Private Methods

        private bool TryGetCombinedBounds(out Bounds combinedBounds)
        {
            combinedBounds = default;

            var hasBounds = false;

            foreach (var bound in bounds)
            {
                var worldBounds = bound.bounds;

                if (!hasBounds)
                {
                    combinedBounds = worldBounds;
                    hasBounds = true;
                }
                else
                {
                    combinedBounds.Encapsulate(worldBounds.min);
                    combinedBounds.Encapsulate(worldBounds.max);
                }
            }

            return hasBounds;
        }

        #endregion
    }
}