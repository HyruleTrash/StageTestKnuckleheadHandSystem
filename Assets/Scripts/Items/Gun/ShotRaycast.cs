using System;
using UnityEngine;

namespace Items.Gun
{
    public class ShotRaycast : MonoBehaviour
    {
        [SerializeField] private LayerMask hitLayer;
        [SerializeField] private float range;
        [SerializeField] private Vector3 startPos;
        [SerializeField] private Vector3 shotDirection = Vector3.forward;
        [SerializeField] private GameObject decalPrefab;

        private void OnValidate() => this.shotDirection = this.shotDirection.normalized;

        public void DoRaycast(float damage)
        {
            Debug.Log("Casting ray");
            if (!Physics.Raycast(GetStartPos(), GetShotDirection(), out RaycastHit hit, this.range, this.hitLayer)) return;
            Debug.Log("HIT");
            // TODO: damage is currently not used, but it could check for a IDamageable component and pass it on
            Instantiate(this.decalPrefab, hit.point, Quaternion.LookRotation(hit.normal)); // TODO: this could use a object pool
        }
        
        private Vector3 GetStartPos() => this.transform.rotation * this.startPos + this.transform.position;
        private Vector3 GetShotDirection() => this.transform.rotation * this.shotDirection;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(GetStartPos(), GetShotDirection() * this.range);
        }
    }
}