using System;
using UnityEngine;

namespace Items.ItemUtil.MetaData
{
    [RequireComponent(typeof(Collider))]
    public class ItemMetaDataListener : MonoBehaviour
    {
        [Serializable]
        private struct ItemMetaData
        {
            public bool checkName;
            public string name;
            
            public bool checkType;
            public ItemType type;
        }
        
        [SerializeField]
        private ItemMetaData metaDataToListenFor;
        
        [SerializeField]
        private Collider trigger;
        
        private Action<GameObject> OnCorrectItemInTrigger;

        private void OnValidate()
        {
            if (this.trigger) return;
            this.trigger = GetComponent<Collider>();
            this.trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out Items.ItemUtil.MetaData.ItemMetadata metaData)) return;
            bool correctName = !this.metaDataToListenFor.checkName || this.metaDataToListenFor.name == metaData.name;
            bool correctType = !this.metaDataToListenFor.checkType || this.metaDataToListenFor.type == metaData.type;

            if (correctName && correctType) 
                this.OnCorrectItemInTrigger.Invoke(other.gameObject);
        }

        public void SetType(ItemType newType)
        {
            this.metaDataToListenFor.type = newType;
            this.metaDataToListenFor.checkType = true;
        }
        
        public void SetName(string newName)
        {
            this.metaDataToListenFor.name = newName;
            this.metaDataToListenFor.checkName = true;
        }
        
        public void AddListener(Action<GameObject> callback) => this.OnCorrectItemInTrigger += callback;
        public void RemoveListener(Action<GameObject> callback) => this.OnCorrectItemInTrigger -= callback;
    }
}