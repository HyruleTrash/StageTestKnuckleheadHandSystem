using Input;
using UnityEngine;

namespace Actions
{
    [RequireComponent(typeof(EquipmentInventory), typeof(PlayerBaseInputHandler))]
    public class BasePlayerAction : MonoBehaviour
    {
        [SerializeField]
        protected EquipmentInventory equipmentInventory;
        [SerializeField]
        protected PlayerBaseInputHandler playerBaseInputHandler;
    }
}