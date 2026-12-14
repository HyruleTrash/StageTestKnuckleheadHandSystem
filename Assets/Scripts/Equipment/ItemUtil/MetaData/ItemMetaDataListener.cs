using System;
using UnityEngine;

namespace Equipment.ItemUtil.MetaData
{
    /// <summary>
    /// Represents a trigger area, that checks if an item with certain metadata has entered it
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class ItemMetaDataListener : MonoBehaviour
    {
        [Serializable]
        private struct ItemMetaDataCheck
        {
            public bool checkName;
            public string name;
            
            public bool checkType;
            public ItemType type;
        }
        
        [SerializeField] private ItemMetaDataCheck metaDataCheckToListenFor;
        [SerializeField] private Collider trigger;
        
        private Action<GameObject> onCorrectItemInTrigger;

        private void OnValidate()
        {
            if (Application.isPlaying) return;
            if (this.trigger) return;
            this.trigger = GetComponent<Collider>();
            this.trigger.isTrigger = true;
        }

        private void OnEnable() => this.trigger.enabled = true;
        private void OnDisable() => this.trigger.enabled = false;

        private void OnTriggerEnter(Collider other)
        {
            ItemMetadata metaData;
            if (!other.TryGetComponent(out metaData))
            {
                metaData = other.GetComponentInParent<ItemMetadata>();
                if (!metaData) return;
            }

            bool correctName = !this.metaDataCheckToListenFor.checkName || this.metaDataCheckToListenFor.name == metaData.name;
            bool correctType = !this.metaDataCheckToListenFor.checkType || this.metaDataCheckToListenFor.type == metaData.type;

            if (correctName && correctType) this.onCorrectItemInTrigger.Invoke(metaData.gameObject);
        }

        public void SetType(ItemType newType)
        {
            this.metaDataCheckToListenFor.type = newType;
            this.metaDataCheckToListenFor.checkType = true;
        }
        
        public void SetName(string newName)
        {
            this.metaDataCheckToListenFor.name = newName;
            this.metaDataCheckToListenFor.checkName = true;
        }
        
        public void AddListener(Action<GameObject> callback) => this.onCorrectItemInTrigger += callback;
        public void RemoveListener(Action<GameObject> callback) => this.onCorrectItemInTrigger -= callback;
    }
}