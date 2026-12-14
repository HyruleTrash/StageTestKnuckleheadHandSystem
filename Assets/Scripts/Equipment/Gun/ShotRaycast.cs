using UnityEngine;
using Random = UnityEngine.Random;

namespace Equipment.Gun
{
    /// <summary>
    /// Util component, for casting a bullet shot ray
    /// Can do single ray,and cone cast ray
    /// </summary>
    public class ShotRaycast : MonoBehaviour
    {
        [SerializeField] private LayerMask hitLayer;
        [SerializeField] private Vector3 startPos;
        [SerializeField] private Vector3 shotDirection = Vector3.forward;
        [SerializeField] private GameObject decalPrefab;

        private ShotData lastShot;
        private Vector3 lastStartPos;
        private Vector3 lastShotDirection;

        private void OnValidate()
        {
            if (Application.isPlaying) return;
            this.shotDirection = this.shotDirection.normalized;
        }

        public void InitiateRaycasts(ShotData shot)
        {
            if (shot == null || shot.damage.Length == 0) return;
            
            this.lastShot = shot;
            this.lastStartPos = GetStartPos();
            this.lastShotDirection = GetShotDirection();

            if (shot.damage.Length == 1)
                DoRaycast(this.lastStartPos, this.lastShotDirection, shot.range, shot.damage[0]);
            else
            {
                Vector3[] directions = GetConeDirections(shot.shotFrame, shot.coneRadius, shot.damage.Length, this.lastShotDirection);
                for (int i = 0; i < directions.Length; i++) 
                    DoRaycast(this.lastStartPos, directions[i], shot.range, shot.damage[i]);
            }
        }

        private Vector3[] GetConeDirections(float seed, float shotConeRadius, int shotRayAmount, Vector3 shotDirection)
        {
            Vector3[] result = new Vector3[shotRayAmount];
            
            result[result.Length - 1] = shotDirection; // make sure there's always one straight ahead
            int amountToGenerate = shotRayAmount - 1;
            
            if (amountToGenerate <= 0) return result;

            Quaternion coneRotation = Quaternion.LookRotation(shotDirection);
            
            Random.InitState((int)(seed * 100)); // times 100 to get a few possible decimals, since seed was based on frame time stamp
            for (int i = 0; i < amountToGenerate; i++)
            {
                float radius = Mathf.Sqrt(Random.value) * shotConeRadius;
                float angleRad = Random.Range(0f, Mathf.PI * 2f);

                float yaw = Mathf.Cos(angleRad) * radius;
                float pitch = Mathf.Sin(angleRad) * radius;
                
                Vector3 localSpreadDir = Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
                result[i] = (coneRotation * localSpreadDir).normalized;
            }
            
            return result;
        }

        private void DoRaycast(Vector3 startPos, Vector3 shotDirection, float distance, float damage)
        {
            if (!Physics.Raycast(startPos, shotDirection, out RaycastHit hit, distance, this.hitLayer)) return;
            
            // TODO: damage is currently not used, but it could check for a IDamageable component and pass it on
            Instantiate(this.decalPrefab, hit.point, Quaternion.LookRotation(hit.normal)); // TODO: this could use a object pool
        }
        
        private Vector3 GetStartPos() => this.transform.rotation * this.startPos + this.transform.position;
        private Vector3 GetShotDirection() => this.transform.rotation * this.shotDirection;

        private void OnDrawGizmosSelected()
        {
            if (this.lastShot == null || this.lastShot.damage.Length == 0) return;
            
            Gizmos.color = Color.red;
            if (this.lastShot.damage.Length == 1)
                Gizmos.DrawRay(this.lastStartPos, this.lastShotDirection * this.lastShot.range);
            else
            {
                Vector3[] directions = GetConeDirections(this.lastShot.shotFrame, this.lastShot.coneRadius, this.lastShot.damage.Length, this.lastShotDirection);
                foreach (Vector3 direction in directions) 
                    Gizmos.DrawRay(this.lastStartPos, direction * this.lastShot.range);
            }
            
        }
    }
}