using System;
using UnityEngine;

namespace Input
{
    /// <summary>
    /// Represents a source of rotation, such as a vr controller or wiiremote
    /// </summary>
    public interface IRotationSource
    {
        Quaternion CurrentRotation { get; }
        event Action<Quaternion> RotationChanged;
    }
}