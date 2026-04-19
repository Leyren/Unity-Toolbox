using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Toolbox.Colliders.RegionSampler
{
    /// <summary>
    ///     Helper class to sample points from a list of 2D colliders. This can be used for example for spawning mechanics.
    ///     Works for any type of colliders, but:
    ///     1. It uses bounding boxes for area calculations, so weighing is slightly inaccurate for anything that's not a Box
    ///     Collider
    ///     2. It performs picking by random sampling (pick a random point within the bounding box, check if it's in the
    ///     region,
    ///     if not, try again). Be aware for performance (obviously when using BoxColliders, this will always succeed first try
    ///     (since collider = bounding box area))
    /// </summary>
    public static class RegionSampler2D
    {
        #region Public API

        public static bool TrySamplePoint(IReadOnlyList<Collider2D> regions, out Vector2 point, int maxAttempts = 10)
        {
            point = default;

            if (regions == null || regions.Count == 0) return false;

            var totalArea = regions.Where(IsValidForSampling).Sum(GetBoundingBoxArea);
            if (totalArea <= 0f) return false;

            // Area based randomization, approximated on bounding box
            // This serves to provide weighing based on region size (so bigger regions get picked more)
            // Works best under the assumption of regions being as much box-shaped as possible
            var randomArea = Random.value * totalArea;
            var accumulatedArea = 0f;

            foreach (var region in regions)
            {
                if (!IsValidForSampling(region)) continue;

                accumulatedArea += GetBoundingBoxArea(region);

                if (!(randomArea <= accumulatedArea)) continue;
                point = SamplePoint(region, maxAttempts);
                return true;
            }

            return false;
        }

        public static bool TrySampleValidPoint(
            IReadOnlyList<Collider2D> regions,
            float validationRadius,
            LayerMask blockedLayers,
            int maxAttempts,
            out Vector2 point)
        {
            point = default;

            if (regions == null || regions.Count == 0) return false;

            for (var attempt = 0; attempt < maxAttempts; attempt++)
            {
                if (!TrySamplePoint(regions, out var candidate)) return false;

                if (IsBlocked(candidate, validationRadius, blockedLayers)) continue;
                point = candidate;
                return true;
            }

            return false;
        }

        #endregion

        #region Private Methods

        private static float GetBoundingBoxArea(Collider2D region)
        {
            var boundsSize = region.bounds.size;
            return boundsSize.x * boundsSize.y;
        }

        private static bool IsBlocked(Vector2 point, float validationRadius, LayerMask blockedLayers)
        {
            return validationRadius switch
            {
                <= 0f => Physics2D.OverlapPoint(point, blockedLayers),
                _ => Physics2D.OverlapCircle(point, validationRadius, blockedLayers)
            };
        }

        private static bool IsValidForSampling(Collider2D region)
        {
            return region && region.enabled && region.gameObject.activeInHierarchy;
        }

        private static Vector2 SamplePoint(Collider2D region, int maxAttempts)
        {
            var bounds = region.bounds;

            for (var i = 0; i < maxAttempts; i++)
            {
                var x = Random.Range(bounds.min.x, bounds.max.x);
                var y = Random.Range(bounds.min.y, bounds.max.y);
                var candidate = new Vector2(x, y);

                if (region.OverlapPoint(candidate)) return candidate;
            }

            return bounds.center;
        }

        #endregion
    }
}