using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class RespawnBox : MonoBehaviour
{
    [SerializeField] private BoxCollider trigger;
    [SerializeField] private Vector3 spawnPoint;
    public Vector3 SpawnPoint => this.transform.rotation * this.spawnPoint + this.transform.position;

    private void OnValidate()
    {
        if (Application.isPlaying) return;
        if (this.trigger) return;
        this.trigger = GetComponent<BoxCollider>();
        this.trigger.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        GameObject obj = GetFirstParentWithType<Rigidbody>(other.gameObject) ?? other.gameObject;
        obj.transform.position = this.SpawnPoint;
    }

    private static GameObject GetFirstParentWithType<T>(GameObject obj) where T : Component
    {
        GameObject currentObj = obj;
        while (true)
        {
            T comp = currentObj.GetComponent<T>();
            if (comp) return currentObj;
            if (currentObj.transform.parent == null) return null;
            currentObj = currentObj.transform.parent.gameObject;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(this.SpawnPoint, 0.1f);
    }
}
