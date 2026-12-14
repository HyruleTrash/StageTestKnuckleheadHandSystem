using Equipment.ItemUtil;
using Input;
using UnityEngine;

namespace Equipment
{
    /// <summary>
    /// Enables and disables flashlight, light, and relevant meshes
    /// </summary>
    public class Flashlight : PlayerUsable
    {
        [SerializeField] private bool state;
        public bool State => this.state;

        [SerializeField] private Component[] componentsOnState;
        [SerializeField] private Component[] componentsOffState;
        
        protected override InputType PreferredInputTypeUseItem { get; set; } = InputType.Pressed;
        protected override InputType PreferredInputTypeUseItemAlt { get; set; } = InputType.None;

        private void Start()
        {
            // Disable all and set the correct current state
            DisableComponentArray(this.componentsOffState);
            DisableComponentArray(this.componentsOnState);
            SetState(this.state);
        }
        
        protected override void OnUseItem(InputEventData inputEventData) => ToggleState();
        private void ToggleState()
        {
            this.state = !this.state;
            SetState(this.state);
        }

        private void SetState(bool desiredState)
        {
            if (desiredState)
            {
                EnableComponentArray(this.componentsOnState);
                DisableComponentArray(this.componentsOffState);
            }
            else
            {
                EnableComponentArray(this.componentsOffState);
                DisableComponentArray(this.componentsOnState);
            }
        }

        private static void DisableComponentArray(Component[] components) => ComponentArraySetState(components, false);
        private static void EnableComponentArray(Component[] components) => ComponentArraySetState(components, true);

        private static void ComponentArraySetState(Component[] components, bool b)
        {
            foreach (Component component in components) component.gameObject.SetActive(b);
        }
    }
}