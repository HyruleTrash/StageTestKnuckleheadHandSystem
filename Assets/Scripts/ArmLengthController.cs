using System;
using UnityEngine;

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
        Vector3 localHandPos = this.hand.transform.localPosition;
        localHandPos.z = Mathf.Lerp(localHandPos.z, this.armLength, Time.deltaTime * this.lerpSpeed);
        this.hand.transform.localPosition = localHandPos;
        
        Vector3 localArmPos = this.arm.transform.localPosition;
        localArmPos.z = Mathf.Lerp(localArmPos.z, this.armLength / 2, Time.deltaTime * this.lerpSpeed);
        this.arm.transform.localPosition = localArmPos;
        
        Vector3 localArmScale = this.arm.transform.localScale;
        localArmScale.x = Mathf.Abs(localHandPos.z);
        this.arm.transform.localScale = localArmScale;
    }
}
