using UnityEngine;

namespace PlayerHandActions
{
    /// <summary>
    /// Controls the length of a player arm, automatically animates it using lerp
    /// </summary>
    public class ArmLengthController : MonoBehaviour
    {
        [SerializeField, Header("Objects")]
        private GameObject hand;
        [SerializeField]
        private GameObject arm;
    
        [SerializeField, Header("Settings")]
        private float armLength = 4.67f;
        [SerializeField]
        private float stepSize = 0.1f;
        [SerializeField]
        private float lerpSpeed = 1f;
    
        public void IncreaseArmLength() => this.armLength += this.stepSize;
        public void DecreaseArmLength() => this.armLength -= this.stepSize;

        private void Update()
        {
            // lerp hand pos based on length
            Vector3 localHandPos = this.hand.transform.localPosition;
            localHandPos.z = Mathf.Lerp(localHandPos.z, this.armLength, Time.deltaTime * this.lerpSpeed);
            this.hand.transform.localPosition = localHandPos;
        
            // place arm at half the length
            Vector3 localArmPos = this.arm.transform.localPosition;
            localArmPos.z = Mathf.Lerp(localArmPos.z, this.armLength / 2, Time.deltaTime * this.lerpSpeed);
            this.arm.transform.localPosition = localArmPos;
        
            // scale the arm to fit hand pos
            Vector3 localArmScale = this.arm.transform.localScale;
            localArmScale.x = Mathf.Abs(localHandPos.z);
            this.arm.transform.localScale = localArmScale;
        }
    }
}
