using UnityEngine;

/// <summary>
/// A simple respawn box, any RB that enters it, is teleported to the set SpawnPoint
/// </summary>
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
        GameObject obj = GetFirstParentWithType(other.gameObject, out Rigidbody rb) ?? other.gameObject;
        rb.linearVelocity = Vector3.zero;
        obj.transform.position = this.SpawnPoint;
    }

    /// <summary>
    /// Walks through parents to find component. TODO: move this to a util class
    /// </summary>
    /// <param name="obj">GameObject to start search at</param>
    /// <param name="foundComp">first component found</param>
    /// <typeparam name="T">component to look for</typeparam>
    /// <returns>GameObject that holds the component</returns>
    private static GameObject GetFirstParentWithType<T>(GameObject obj, out T foundComp) where T : Component
    {
        GameObject currentObj = obj;
        while (true)
        {
            foundComp = currentObj.GetComponent<T>();
            if (foundComp) return currentObj;
            if (!currentObj.transform.parent) return null;
            currentObj = currentObj.transform.parent.gameObject;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(this.SpawnPoint, 0.1f);
    }
}
