using System;
using Equipment.ItemUtil;
using Input;
using PlayerHandActions;
using UnityEngine;

namespace Equipment
{
    /// <summary>
    /// Snaps temp visual player hand to door handle
    /// And handles door opening and locking
    /// TODO: split this up into multiple components
    /// </summary>
    public class DoorHandle : BaseEquipable
    {
        [Header("Door handle specific")]
        [SerializeField] private Transform doorHandleBone;
        [SerializeField] private Rigidbody doorBody;
        [Space]
        [SerializeField] private float handleMaxAngle = 45f;
        [SerializeField] private float handleTurnSpeed = 12f;
        [SerializeField] private float hingePushForce = 15f;
        
        private TiltFromRotationSource shoulder;
        
        private GameObject handVisual;
        private Quaternion initialHandRelativeRotation;
        private Vector3 initialHandleToHandOffset;
        
        private GameObject armVisual;
        
        private Vector3 originalEquipAngle;
        private Quaternion initialHandleLocalRotation;
        
        [SerializeField] private float closedRotationTolerance = 1.5f;
        [SerializeField] private Quaternion doorLocalRotationClosed;
        [SerializeField] private bool isDoorLocked;

        private void Start()
        {
            SetLockState(this.isDoorLocked);
            
            if (this.doorHandleBone) 
                this.initialHandleLocalRotation = this.doorHandleBone.localRotation;
        }

        private void SetLockState(bool newState)
        {
            this.isDoorLocked = newState;
            this.doorBody.constraints = newState ? RigidbodyConstraints.FreezePosition : RigidbodyConstraints.None;
        }

        public override bool Equip(EquipmentInventory parent)
        {
            base.Equip(parent);
            this.shoulder = HandManager.Instance.CurrentShoulder;
            HandManager.Instance.FreezeHand();
            this.handVisual = HandManager.Instance.TempVisualHand;
            this.armVisual = HandManager.Instance.TempVisualArm;

            if (this.shoulder) 
                this.originalEquipAngle = this.shoulder.transform.rotation.eulerAngles;

            if (!this.handVisual || !this.doorHandleBone) return true;
            this.initialHandRelativeRotation = Quaternion.Inverse(this.doorHandleBone.rotation) * this.handVisual.transform.rotation;
            this.initialHandleToHandOffset = this.doorHandleBone.InverseTransformPoint(this.handVisual.transform.position);
            return true;
        }

        public override void UnEquip()
        {
            base.UnEquip();
            this.shoulder = null;
            HandManager.Instance.UnFreezeHand();

            if (this.doorHandleBone) 
                this.doorHandleBone.localRotation = this.initialHandleLocalRotation;
        }

        protected override void WhileEquipped()
        {
            if (!this.shoulder) return;

            // taking originalEquipAngle as a baseline, compare it to current shoulder euler angles
            Vector3 currentAngle = this.shoulder.transform.rotation.eulerAngles;
            Vector3 deltaAngle = new(
                Mathf.DeltaAngle(this.originalEquipAngle.x, currentAngle.x),
                Mathf.DeltaAngle(this.originalEquipAngle.y, currentAngle.y),
                Mathf.DeltaAngle(this.originalEquipAngle.z, currentAngle.z)
            );

            // resulting z rotation does door handle, needs to negative for some odd reason
            if (this.doorHandleBone) 
                UpdateDoorHandleRotation(deltaAngle);
            
            // resulting x rotation does forces on the door hinge
            if (this.doorBody) 
                ApplyPushPhysicsToDoor(deltaAngle);
            
            if (this.armVisual && this.handVisual) 
                UpdateArmVisualPositionAndRotation();
        }

        private void UpdateArmVisualPositionAndRotation()
        {
            Vector3 startPos = this.shoulder.transform.position;
            Vector3 endPos = this.handVisual.transform.position;
            Vector3 span = endPos - startPos;
            float length = span.magnitude;

            this.armVisual.transform.position = (startPos + endPos) * 0.5f;

            if (length > Mathf.Epsilon) 
                this.armVisual.transform.rotation = Quaternion.FromToRotation(Vector3.right, span / length);

            Vector3 armScale = this.armVisual.transform.localScale;
            armScale.x = length;
            this.armVisual.transform.localScale = armScale;
        }

        private void ApplyPushPhysicsToDoor(Vector3 deltaAngle)
        {
            float hingeInput = deltaAngle.x / 90f;
            hingeInput = Mathf.Clamp(hingeInput, -1f, 1f);
            
            Vector3 forceOrigin = this.doorHandleBone ? this.doorHandleBone.position : this.doorBody.worldCenterOfMass;
            Vector3 force = this.doorBody.transform.forward * (hingeInput * this.hingePushForce);
            this.doorBody.AddForceAtPosition(force, forceOrigin, ForceMode.Force);
        }

        private void UpdateDoorHandleRotation(Vector3 deltaAngle)
        {
            float targetHandleAngle = Mathf.Clamp(deltaAngle.z, -this.handleMaxAngle, this.handleMaxAngle);
            if (MathF.Abs(targetHandleAngle) >= this.handleMaxAngle) SetLockState(false);
                
            Quaternion targetLocalRot = this.initialHandleLocalRotation * Quaternion.Euler(0f, -targetHandleAngle, 0f);
            this.doorHandleBone.localRotation = Quaternion.Lerp(
                this.doorHandleBone.localRotation,
                targetLocalRot,
                Time.deltaTime * this.handleTurnSpeed
            );

            if (this.handVisual) RotateHandWithDoor();
        }

        private void RotateHandWithDoor()
        {
            float speed = Time.deltaTime * this.handleTurnSpeed;

            Quaternion desiredHandRot = this.doorHandleBone.rotation * this.initialHandRelativeRotation;
            this.handVisual.transform.rotation = Quaternion.Slerp(
                this.handVisual.transform.rotation,
                desiredHandRot,
                speed
            );

            Vector3 desiredHandPos = this.doorHandleBone.TransformPoint(this.initialHandleToHandOffset);
            this.handVisual.transform.position = Vector3.Lerp(
                this.handVisual.transform.position,
                desiredHandPos,
                speed
            );
        }

        protected override void Update()
        {
            base.Update();
            if (!this.isDoorLocked && IsDoorAndHandleClosed()) SetLockState(true);
        }
        
        private bool IsDoorAndHandleClosed()
        {
            float doorAngle = Quaternion.Angle(
                this.doorBody.transform.localRotation,
                this.doorLocalRotationClosed);

            float handleAngle = Quaternion.Angle(
                this.doorHandleBone.localRotation,
                this.initialHandleLocalRotation);

            return doorAngle <= this.closedRotationTolerance
                   && handleAngle <= this.closedRotationTolerance;
        }
    }
}