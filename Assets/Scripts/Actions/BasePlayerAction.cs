using Input;
using UnityEngine;

namespace Actions
{
    [RequireComponent(typeof(EquipmentInventory), typeof(ConsumableInputHandler))]
    public class BasePlayerAction : MonoBehaviour
    {
        [SerializeField]
        protected EquipmentInventory equipmentInventory;
        [SerializeField]
        protected ConsumableInputHandler consumableInputHandler;
    }
}