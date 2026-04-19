using System;
using JetBrains.Annotations;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Toolbox.DataStructures
{
    public sealed class Path : MonoBehaviour
    {
        #region Serialized Fields

        [SerializeField]
        private Transform[] points = Array.Empty<Transform>();

        [SerializeField]
        private bool isClosed;

        #endregion

        #region Properties

        /// <summary>
        ///     A path is considered valid if it has at least 1 segment (meaning at least 2 points)
        /// </summary>
        public bool IsValid => GetSegmentCount() > 0;

        /// <summary>
        ///     Denotes if this is a closed or an open path
        /// </summary>
        public bool IsClosed => isClosed;

        /// <summary>
        ///     The amount of points making up the path
        /// </summary>
        public int PointCount => points?.Length ?? 0;

        #endregion

        #region Public API

        public PathClosestPoint GetClosestPoint(Vector3 point)
        {
            var worldPoints = GetWorldPoints();
            if (worldPoints.Length == 0) return PathClosestPoint.Invalid(point);

            var bestDistanceSqr = float.PositiveInfinity;
            var bestIndex = -1;
            var bestPoint = Vector3.zero;

            for (var i = 0; i < worldPoints.Length; i++)
            {
                var distanceSqr = (worldPoints[i] - point).sqrMagnitude;
                if (distanceSqr >= bestDistanceSqr) continue;

                bestDistanceSqr = distanceSqr;
                bestIndex = i;
                bestPoint = worldPoints[i];
            }

            return new PathClosestPoint(bestPoint, bestIndex, true);
        }

        /// <summary>
        ///     The amount of segments this path contains
        /// </summary>
        public int GetSegmentCount()
        {
            if (points == null || points.Length < 2) return 0;

            return IsClosed ? points.Length : points.Length - 1;
        }

        public float GetTotalDistance()
        {
            var worldPoints = GetWorldPoints();
            var segmentCount = GetSegmentCount();

            if (segmentCount == 0) return 0f;

            var totalDistance = 0f;
            for (var i = 0; i < segmentCount; i++)
            {
                var nextIndex = GetNextPointIndex(i);
                totalDistance += Vector3.Distance(worldPoints[i], worldPoints[nextIndex]);
            }

            return totalDistance;
        }

        public Vector3[] GetWorldPoints()
        {
            return points.Length == 0 ? Array.Empty<Vector3>() : Array.ConvertAll(points, p => p.position);
        }

        public PathProjection ProjectPointOntoPath(Vector3 point)
        {
            var worldPoints = GetWorldPoints();
            var segmentCount = GetSegmentCount();

            if (worldPoints.Length == 0) return PathProjection.Invalid(point);

            if (segmentCount == 0) return PathProjection.Invalid(worldPoints[0]);

            var bestDistSqr = float.PositiveInfinity;
            var bestMatch = default(PathProjection);

            for (var i = 0; i < segmentCount; i++)
            {
                var endIndex = GetNextPointIndex(i);

                var projected = ProjectPointOntoSegment(worldPoints[i], worldPoints[endIndex], point);
                var distSqr = (projected - point).sqrMagnitude;

                if (distSqr < bestDistSqr)
                {
                    bestDistSqr = distSqr;
                    bestMatch = new PathProjection(projected, i, endIndex, true);
                }
            }

            return bestMatch;
        }

        #endregion

        #region Private Methods

        private void AppendPoint(Transform point)
        {
            if (points == null || points.Length == 0)
            {
                points = new[] { point };
                return;
            }

            var newPoints = new Transform[points.Length + 1];
            Array.Copy(points, newPoints, points.Length);
            newPoints[^1] = point;
            points = newPoints;
        }

        private int GetNextPointIndex(int index)
        {
            return IsClosed ? (index + 1) % points.Length : index + 1;
        }

        private static Vector3 ProjectPointOntoSegment(Vector3 start, Vector3 end, Vector3 point)
        {
            var segment = end - start;
            var segmentLengthSqr = segment.sqrMagnitude;

            if (segmentLengthSqr <= 0.0001f) return start;

            var t = Vector3.Dot(point - start, segment) / segmentLengthSqr;
            t = Mathf.Clamp01(t);

            return start + segment * t;
        }

        #endregion

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            var worldPoints = GetWorldPoints();
            if (worldPoints.Length == 0) return;

            Gizmos.color = Color.yellowNice;
            foreach (var point in worldPoints)
            {
                Gizmos.DrawSphere(point, 0.08f);
            }

            if (worldPoints.Length < 2) return;

            Gizmos.color = Color.cyan;
            var segmentCount = GetSegmentCount();
            for (var i = 0; i < segmentCount; i++)
            {
                var endIndex = GetNextPointIndex(i);
                Gizmos.DrawLine(worldPoints[i], worldPoints[endIndex]);
            }
        }

        [UsedImplicitly]
        private void AddPathPoint()
        {
            var nextIndex = points?.Length ?? 0;

            var go = new GameObject($"Path-{nextIndex}");
            var pointTransform = go.transform;

            Undo.RegisterCreatedObjectUndo(go, "Create Path Point");

            pointTransform.SetParent(transform);

            if (points is { Length: > 0 } && points[^1] != null)
                pointTransform.position = points[^1].position + Vector3.right * 0.5f;
            else
                pointTransform.localPosition = Vector3.zero;

            Undo.RecordObject(this, "Append Path Point");

            AppendPoint(pointTransform);

            EditorUtility.SetDirty(this);
        }

        [UsedImplicitly]
        private void CollectPointsFromChildren()
        {
            Undo.RecordObject(this, "Collect Path Points From Children");

            var childCount = transform.childCount;
            var collectedPoints = new Transform[childCount];

            for (var i = 0; i < childCount; i++)
            {
                collectedPoints[i] = transform.GetChild(i);
            }

            points = collectedPoints;

            EditorUtility.SetDirty(this);
        }
#endif
    }

    public readonly struct PathProjection
    {
        public PathProjection(Vector3 point, int startIndex, int endIndex, bool isValid)
        {
            Point = point;
            StartIndex = startIndex;
            EndIndex = endIndex;
            IsValid = isValid;
        }

        public static PathProjection Invalid(Vector3 point)
        {
            return new PathProjection(point, -1, -1, false);
        }

        public Vector3 Point { get; }
        public int StartIndex { get; }
        public int EndIndex { get; }
        public bool IsValid { get; }
    }

    public readonly struct PathClosestPoint
    {
        public PathClosestPoint(Vector3 point, int index, bool isValid)
        {
            Point = point;
            Index = index;
            IsValid = isValid;
        }

        public static PathClosestPoint Invalid(Vector3 point)
        {
            return new PathClosestPoint(point, -1, false);
        }

        public Vector3 Point { get; }
        public int Index { get; }
        public bool IsValid { get; }
    }
}