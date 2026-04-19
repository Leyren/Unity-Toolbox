using UnityEngine;

namespace Toolbox.Animations.Objects
{
    /// <summary>
    ///     Animate the object it is assigned to, by a scale animation that starts from zero, overshoots a bit, and settles
    ///     back to the original scale.
    /// </summary>
    public sealed class PopScale : AbstractObjectAnimation
    {
        [SerializeField]
        [Min(0.01f)]
        private float duration = 0.3f;

        [SerializeField]
        private bool playOnEnable = true;

        private float _elapsed;
        private bool _isPlaying;
        private Vector3 _targetScale;

        #region Public API

        public void Play()
        {
            if (_targetScale == Vector3.zero) _targetScale = transform.localScale;

            _elapsed = 0f;
            _isPlaying = true;
            transform.localScale = Vector3.zero;
        }

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            _targetScale = transform.localScale;

            if (playOnAwake) Play();
        }

        private void Update()
        {
            if (!_isPlaying) return;

            _elapsed += Time.deltaTime;
            var normalizedTime = Mathf.Clamp01(_elapsed / duration);
            var scaleFactor = curve.Evaluate(normalizedTime);

            transform.localScale = _targetScale * scaleFactor;

            if (normalizedTime < 1f) return;

            if (loop)
            {
                _elapsed = 0f;
                return;
            }

            transform.localScale = _targetScale;
            _isPlaying = false;
        }

        private void OnEnable()
        {
            if (!playOnAwake && playOnEnable) Play();
        }

        private void OnDisable()
        {
            _isPlaying = false;
        }

        private void OnValidate()
        {
            if (curve == null || curve.length == 0)
            {
                curve = new AnimationCurve(
                    new Keyframe(0f, 0f, 0f, 4.5f),
                    new Keyframe(0.7f, 1.12f, 0.8f, 0.8f),
                    new Keyframe(1f, 1f, 0f, 0f)
                );
            }

            duration = Mathf.Max(0.01f, duration);
        }

        #endregion
    }
}