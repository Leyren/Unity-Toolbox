using System;
using UnityEngine;

namespace Toolbox.Animations.Objects
{
    [Serializable]
    public class AbstractObjectAnimation : MonoBehaviour
    {
        [SerializeField]
        internal AnimationCurve curve;

        [SerializeField]
        internal bool playOnAwake;

        [SerializeField]
        internal bool loop;
    }
}