using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Input
{
    /// <summary>
    /// A simple util script that lets you easily connect a held input action to another component
    /// </summary>
    public class SimpleBaseInputHeldHandler : BaseInputHandler
    {
        [Header("Output"), Space]
        [SerializeField] protected UnityEvent onActionTriggered;

        private void Update()
        {
            if (!this.actionReference.action.IsPressed()) return;
            this.onActionTriggered?.Invoke();
        }
    }
}