using System;
using Input;
using UnityEngine;

/// <summary>
/// Since I'm working with a wii remote, a single controller
/// This manager lets you switch between two hands
/// </summary>
public class HandManager : MonoBehaviour
{
    [SerializeField]
    private WiiremoteInterpreter wiiremoteInterpreter;
    
    [Serializable]
    private class Hand
    {
        public bool active;
        public WiiremoteTiltGameObject shoulder;
        public EquipmentInventory inventory;
        public BaseInputHandler[] playerHandInputs;
    }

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
                shoulder = shoulder.GetComponentInChildren<WiiremoteTiltGameObject>(),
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
        void SetInitialState(Hand hand)
        {
            if (hand.active)
                ActivateHand(hand);
            else
                DeActivateHand(hand);
        }
        SetInitialState(this.leftHand);
        SetInitialState(this.rightHand);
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

        this.wiiremoteInterpreter.ResetWiiRemotePose();
    }

    private static void DeActivateHand(Hand hand)
    {
        hand.active = false;
        hand.shoulder.enabled = false;
        hand.inventory.enabled = false;
        Array.ForEach(hand.playerHandInputs, input => input.DisableHandler());
    }

    private static void ActivateHand(Hand hand)
    {
        hand.active = true;
        hand.shoulder.enabled = true;
        hand.inventory.enabled = true;
        Array.ForEach(hand.playerHandInputs, input => input.EnableHandler());
    }
}
