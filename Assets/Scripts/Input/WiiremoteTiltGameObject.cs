using UnityEngine;

namespace Input
{
    /// <summary>
    /// Tilts curent gameobject, based on interpreted wii remote. (hooked in wiiremote update loop of WiiremoteInterpreter)
    /// </summary>
    public class WiiremoteTiltGameObject : MonoBehaviour
    {
        [SerializeField] private WiiremoteInterpreter interpreter;

        public void ApplyRemoteRotation()
        {
            if (!this.interpreter) return;
            this.transform.localRotation = this.interpreter.WiiMoteRotation;
        }
    }
}