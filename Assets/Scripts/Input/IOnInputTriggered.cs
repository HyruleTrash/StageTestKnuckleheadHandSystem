using UnityEngine.Events;

namespace Input
{
    public interface IOnInputTriggered
    {
        UnityEvent<InputEventData> OnInputTriggered { get; set; }
    }
}