using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Util class that keeps track of velocity of a game object (without rigidbody)
/// Does this over multiple frames, then averaging the velocity
/// </summary>
public class VelocityTracker : MonoBehaviour
{
    private struct VelocitySample
    {
        public Vector3 velocity;
        public float timestamp;
    }
    
    [SerializeField] private float maxHistoryInSeconds = 0.1f;
    [SerializeField] private float minDeltaTime = 0.0001f;

    public Vector3 Velocity => AverageVelocity();
    public Vector3 MovementDirection => this.Velocity.sqrMagnitude > 0f ? this.Velocity.normalized : Vector3.zero;
    public float Speed => this.Velocity.magnitude;
    
    private readonly List<VelocitySample> velocityHistory = new();
    private Vector3 previousPosition;
    private Vector3 storedVelocity;
    private int lastFrame;
    

    private void Start() => this.previousPosition = this.transform.position;

    private void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= this.minDeltaTime) return;
        
        Vector3 currentPosition = this.transform.position;
        Vector3 velocity = (currentPosition - this.previousPosition) / dt;
        this.previousPosition = currentPosition;
        
        this.velocityHistory.Add(new VelocitySample
        {
            velocity = velocity,
            timestamp = Time.time
        });
        
        PruneExpiredHistory(Time.time);
        this.lastFrame = -1;
    }

    /// <summary>
    /// Remove velocity that isn't relevant anymore
    /// </summary>
    /// <param name="now"></param>
    private void PruneExpiredHistory(float now)
    {
        float cutoff = now - Mathf.Max(0.01f, this.maxHistoryInSeconds);
        int removeCount = 0;

        while (removeCount < this.velocityHistory.Count && this.velocityHistory[removeCount].timestamp < cutoff)
            removeCount++;

        if (removeCount > 0) this.velocityHistory.RemoveRange(0, removeCount);
    }

    private Vector3 AverageVelocity()
    {
        if (this.lastFrame == Time.frameCount) return this.storedVelocity;
        PruneExpiredHistory(Time.time);
        
        if (this.velocityHistory.Count == 0)
        {
            this.storedVelocity = Vector3.zero;
            this.lastFrame = Time.frameCount;
            return this.storedVelocity;
        }
        
        Vector3 velocitySum = Vector3.zero;
        for (int i = 0; i < this.velocityHistory.Count; i++) 
            velocitySum += this.velocityHistory[i].velocity;

        this.storedVelocity = velocitySum / this.velocityHistory.Count;
        this.lastFrame = Time.frameCount;
        return this.storedVelocity;
    }
}