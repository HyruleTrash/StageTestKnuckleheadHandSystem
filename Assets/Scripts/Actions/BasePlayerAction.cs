using Input;
using UnityEngine;

namespace Actions
{
    [RequireComponent(typeof(EquipmentInventory), typeof(PlayerInputHandler))]
    public class BasePlayerAction : MonoBehaviour
    {
        [SerializeField]
        protected EquipmentInventory equipmentInventory;
        [SerializeField]
        protected PlayerInputHandler playerInputHandler;
    }
}