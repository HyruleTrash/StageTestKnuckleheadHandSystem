using System;

namespace Input
{
    /// <summary>
    /// Represents the player pressing a button
    /// </summary>
    [Serializable]
    public class InputEventData
    {
        public string inputName;
        public InputType inputType;
    }
}