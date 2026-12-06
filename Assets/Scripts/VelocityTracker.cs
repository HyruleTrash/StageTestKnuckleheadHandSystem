using UnityEngine;

/// <summary>
/// Util class that keeps track of velocity of a game object (without rigidbody)
/// </summary>
public class VelocityTracker : MonoBehaviour
{
    private Vector3 previousPosition;

    public Vector3 Velocity { get; private set; }
    public Vector3 MovementDirection => this.Velocity.sqrMagnitude > 0f ? this.Velocity.normalized : Vector3.zero;
    public float Speed => this.Velocity.magnitude;

    private void Start() => this.previousPosition = this.transform.position;

    private void FixedUpdate()
    {
        // TODO: Player isnt consistent in its movement, when velocity/speed change is too rapid make it use a fallback
        Vector3 currentPosition = this.transform.position;
        this.Velocity = Time.deltaTime > 0f ? (currentPosition - this.previousPosition) / Time.deltaTime : Vector3.zero;
        this.previousPosition = currentPosition;
    }
}