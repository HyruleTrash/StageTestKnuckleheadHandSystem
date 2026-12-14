using System;
using UnityEngine;

namespace Input
{
    public interface IRotationSource
    {
        Quaternion CurrentRotation { get; }
        event Action<Quaternion> RotationChanged;
    }
}