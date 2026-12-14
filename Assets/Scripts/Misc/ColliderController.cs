using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Lets you collect all colliders of a specific object
/// And perform util functions on them
/// </summary>
public class ColliderController : MonoBehaviour
{
    [Header("Debug"), SerializeField] private GameObject tempRef;
    [SerializeField] private bool shouldRetrieveColliders;
    public Collider[] Colliders { get => this.colliders; private set => this.colliders = value; }
    [Header("Data"), SerializeField] private Collider[] colliders;

    private readonly Dictionary<string, Collider[]> ignoredColliders = new();
    
    private void OnValidate()
    {
        if (Application.isPlaying) return;
        if (!this.shouldRetrieveColliders) return;
        this.shouldRetrieveColliders = false;

        this.tempRef ??= this.gameObject;
        this.colliders = this.tempRef.GetComponentsInChildren<Collider>()
            .Concat(this.tempRef.GetComponents<Collider>())
            .ToArray();
    }

    public void EnableAll() => Array.ForEach(this.colliders, c => c.enabled = true);
    public void DisableAll() => Array.ForEach(this.colliders, c => c.enabled = false);

    /// <summary>
    /// Make a collection of colliders ignore this controllers collection
    /// </summary>
    /// <param name="name">Key used to unignore later</param>
    /// <param name="otherColliders"></param>
    public void Ignore(string name, Collider[] otherColliders)
    {
        if (!this.ignoredColliders.TryAdd(name, otherColliders)) return;
        foreach (Collider collider in this.colliders)
            foreach (Collider other in otherColliders) 
                Physics.IgnoreCollision(collider, other, true);
    }

    public void UnIgnore(string name)
    {
        if (!this.ignoredColliders.TryGetValue(name, out Collider[] otherColliders)) return;
        foreach (Collider collider in this.colliders)
        foreach (Collider other in otherColliders) 
            Physics.IgnoreCollision(collider, other, false);
        this.ignoredColliders.Remove(name);
    }
}