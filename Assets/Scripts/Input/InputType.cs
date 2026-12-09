using System;

namespace Input
{
    [Serializable]
    public enum InputType
    {
        None,
        Pressed,
        Released,
        Held,
    }
}