using UnityEngine;

/// <summary>
/// Creates a child parent relation, by copying its parent's transform
/// However is not a full child since this component is made to be easily disabled, or have its parent changed
/// </summary>
[ExecuteInEditMode]
public class DetachedChild : MonoBehaviour
{
    [SerializeField]
    private Transform detachedParent;
    
    private Vector3 oldParentPosition;
    private Vector3 oldParentScale;
    private Quaternion oldParentRotation;
    
    [SerializeField, Header("Offsets")]
    private Vector3 offsetPosition;
    [SerializeField]
    private Vector3 offsetScale;
    [SerializeField]
    private Quaternion offsetRotation;

    private bool ShouldExecute()
    {
        if (!this.detachedParent) return false;
        
        if (this.oldParentPosition != this.detachedParent.position || 
            this.oldParentScale != this.detachedParent.localScale || 
            this.oldParentRotation != this.detachedParent.rotation)
        {
            this.oldParentPosition = this.detachedParent.position;
            this.oldParentScale = this.detachedParent.lossyScale;
            this.oldParentRotation = this.detachedParent.rotation;
            return true;
        }
        
        return false;
    }

    private void LateUpdate()
    {
        if (!ShouldExecute()) return;

        Vector3 targetPosition = this.detachedParent.position + (this.detachedParent.rotation * this.offsetPosition);
        Quaternion targetRotation = this.detachedParent.rotation * this.offsetRotation;
        this.transform.SetPositionAndRotation(targetPosition, targetRotation);

        // set scale
        Vector3 desiredLossyScale = this.detachedParent.lossyScale + this.offsetScale;
        this.transform.localScale = desiredLossyScale;

        Vector3 parentLossy = this.transform.parent.lossyScale;

        this.transform.localScale = new Vector3(
            parentLossy.x != 0f ? desiredLossyScale.x / parentLossy.x : desiredLossyScale.x,
            parentLossy.y != 0f ? desiredLossyScale.y / parentLossy.y : desiredLossyScale.y,
            parentLossy.z != 0f ? desiredLossyScale.z / parentLossy.z : desiredLossyScale.z
        );
    }

    public void SetParent(Transform parent)
    {
        this.detachedParent = parent;
        this.oldParentPosition = default;
        this.oldParentScale = default;
        this.oldParentRotation = default;
    }
}
