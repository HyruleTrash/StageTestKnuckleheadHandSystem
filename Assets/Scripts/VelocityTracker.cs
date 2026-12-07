using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Util class that keeps track of velocity of a game object (without rigidbody)
/// </summary>
public class VelocityTracker : MonoBehaviour
{
    private Vector3 previousPosition;

    public Vector3 Velocity => AverageVelocity();
    public Vector3 MovementDirection => this.Velocity.sqrMagnitude > 0f ? this.Velocity.normalized : Vector3.zero;
    public float Speed => this.Velocity.magnitude;
    
    private Vector3 storedVelocity;
    private float lastFrameTime;
    
    private readonly List<Vector3> velocityHistory = new();
    [SerializeField] private int maxVelocityFrameHistory = 5;

    private void Start() => this.previousPosition = this.transform.position;

    private void Update()
    {
        Vector3 currentPosition = this.transform.position;
        Vector3 velocity = Time.deltaTime > 0f ? (currentPosition - this.previousPosition) / Time.deltaTime : Vector3.zero;
        
        int capacity = Mathf.Max(1, this.maxVelocityFrameHistory);
        while (this.velocityHistory.Count >= capacity) 
            this.velocityHistory.RemoveAt(0);
        
        this.velocityHistory.Add(velocity);
        this.previousPosition = currentPosition;
    }
    
    private Vector3 AverageVelocity()
    {
        if (Mathf.Approximately(this.lastFrameTime, Time.time)) return this.storedVelocity;
        
        this.lastFrameTime = Time.time;
        Vector3 result = Vector3.zero;
            
        Vector3 total = this.velocityHistory.Aggregate(Vector3.zero, (current, vel) => current + vel);
        if (total.sqrMagnitude > 0f) result = total / this.velocityHistory.Count;

        this.storedVelocity = result;
        return result;
    }
}