using System;
using Equipment;
using Input;
using UnityEngine;

namespace PlayerHandActions
{
    /// <summary>
    /// Project was made to replicate VR, but only uses one controller
    /// This manager allows the player to switch between a left and right hand
    /// Enabling and disabling the corresponding hand and arm
    /// </summary>
    public class HandManager : MonoBehaviour
    {
        [SerializeField]
        private WiiremoteInterpreter wiiremoteInterpreter;
    
        /// <summary>
        /// Represents an entire hand and arm
        /// </summary>
        [Serializable]
        private class Hand
        {
            public bool active;
            public TiltFromRotationSource shoulder;
            public GameObject hand;
            public GameObject arm;
            public EquipmentInventory inventory;
            public BaseInputHandler[] playerHandInputs;
            [Header("Temp visual")]
            public GameObject handTempVisual;
            public GameObject armTempVisual;
        }
    
        public static HandManager Instance;

#if UNITY_EDITOR
        [Header("Debug parameters"), SerializeField]
        private GameObject leftShoulder;
        [SerializeField]
        private GameObject rightShoulder;
        [SerializeField]
        private bool genHands;
#endif
    
        [Header("Hands"), SerializeField]
        private Hand leftHand;
        [SerializeField]
        private Hand rightHand;
    
        private Hand currentHand;

        public TiltFromRotationSource CurrentShoulder => this.currentHand.shoulder;
        public GameObject TempVisualHand => this.currentHand.handTempVisual;
        public GameObject TempVisualArm => this.currentHand.armTempVisual;

        private void OnValidate()
        {
            if (Application.isPlaying) return;
            if (this.leftHand.active && this.rightHand.active)
                this.leftHand.active = false;
#if UNITY_EDITOR
            if (this.genHands)
                DebugGenHands();
#endif
        }

#if UNITY_EDITOR
        private void DebugGenHands()
        {
            this.genHands = false;
            Hand GenHand(GameObject shoulder)
            {
                Hand result = new()
                {
                    shoulder = shoulder.GetComponentInChildren<TiltFromRotationSource>(),
                    inventory = shoulder.GetComponentInChildren<EquipmentInventory>(),
                    playerHandInputs = shoulder.GetComponentsInChildren<BaseInputHandler>()
                };

                return result;
            }
        
            this.leftHand = GenHand(this.leftShoulder);
            this.rightHand = GenHand(this.rightShoulder);
            this.rightHand.active = true;
        }
#endif

        private void Start()
        {
            Instance = this;
            void SetInitialState(Hand hand)
            {
                if (hand.active)
                    ActivateHand(hand);
                else
                    DeActivateHand(hand);
                hand.handTempVisual.SetActive(false);
                hand.armTempVisual.SetActive(false);
            }
            SetInitialState(this.leftHand);
            SetInitialState(this.rightHand);

            this.currentHand = this.leftHand.active ? this.leftHand : this.rightHand;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void SwitchHand()
        {
            if (this.leftHand.active)
            {
                ActivateHand(this.rightHand);
                DeActivateHand(this.leftHand);
            }
            else if (this.rightHand.active)
            {
                ActivateHand(this.leftHand);
                DeActivateHand(this.rightHand);
            }

            this.currentHand = this.leftHand.active ? this.leftHand : this.rightHand;
            this.wiiremoteInterpreter.ResetWiiRemotePose();
        }

        /// <summary>
        /// Activates the given hand, allowing movement based on gyro, and allows player input listening
        /// </summary>
        /// <param name="hand"></param>
        private static void ActivateHand(Hand hand)
        {
            hand.active = true;
            hand.shoulder.enabled = true;
            hand.inventory.enabled = true;
            Array.ForEach(hand.playerHandInputs, input => input.EnableHandler());
        }
        
        /// <summary>
        /// Deactivates the given hand, freezing movement based on gyro, and stops player input listening
        /// </summary>
        /// <param name="hand"></param>
        private static void DeActivateHand(Hand hand)
        {
            hand.active = false;
            hand.shoulder.enabled = false;
            hand.inventory.enabled = false;
            Array.ForEach(hand.playerHandInputs, input => input.DisableHandler());
        }

        /// <summary>
        /// Creates a temporary visual, making it seem like the current player hand is frozen
        /// </summary>
        public void FreezeHand()
        {
            this.currentHand.hand.SetActive(false);
            this.currentHand.arm.SetActive(false);

            CopyTransform(this.currentHand.handTempVisual.transform, this.currentHand.hand.transform);
            CopyTransform(this.currentHand.armTempVisual.transform, this.currentHand.arm.transform);

            this.currentHand.handTempVisual.SetActive(true);
            this.currentHand.armTempVisual.SetActive(true);
        }

        /// <summary>
        /// Makes temporary visual invisible and makes the real arm and hand visible again
        /// </summary>
        public void UnFreezeHand()
        {
            this.currentHand.handTempVisual.SetActive(false);
            this.currentHand.armTempVisual.SetActive(false);

            this.currentHand.hand.SetActive(true);
            this.currentHand.arm.SetActive(true);
        }
    
        /// <summary>
        /// Util function for copying over a transform TODO move this to a separate util class
        /// </summary>
        /// <param name="target"></param>
        /// <param name="source"></param>
        public static void CopyTransform(Transform target, Transform source)
        {
            target.SetPositionAndRotation(source.position, source.rotation);

            if (!target.parent)
                target.localScale = source.lossyScale;
            else
            {
                Transform originalParent = target.parent;
                target.SetParent(null, worldPositionStays: true);
                target.localScale = source.lossyScale;
                target.SetParent(originalParent, worldPositionStays: true);
            }
        }
    }
}
