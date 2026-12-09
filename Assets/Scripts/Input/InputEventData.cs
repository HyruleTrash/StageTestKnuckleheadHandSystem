using System;

namespace Input
{
    [Serializable]
    public class InputEventData
    {
        public string senderId; // was needed in old input management, now there for extra but un needed security
        public string inputName;
        public float inputStartTime; // currently unused but might be useful later
        public InputType inputType;
    }
}