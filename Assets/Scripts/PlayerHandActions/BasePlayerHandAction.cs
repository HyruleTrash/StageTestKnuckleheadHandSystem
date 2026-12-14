using Equipment;
using Input;
using UnityEngine;

namespace PlayerHandActions
{
    /// <summary>
    /// Base class for input connection, on base player hand
    /// Used for actions that cannot be connected by an input handler alone
    /// </summary>
    [RequireComponent(typeof(EquipmentInventory), typeof(ConsumableInputHandler))]
    public class BasePlayerHandAction : MonoBehaviour
    {
        [SerializeField]
        protected EquipmentInventory equipmentInventory;
        [SerializeField]
        protected ConsumableInputHandler consumableInputHandler;
    }
}