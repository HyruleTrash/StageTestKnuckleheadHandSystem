using System;
using UnityEngine;

/// <summary>
/// Manages prefabs to spawn per level
/// </summary>
public class LevelManager : MonoBehaviour
{
    /// <summary>
    /// Holds a prefab reference and desired transform
    /// </summary>
    [Serializable]
    private class Prefab
    {
        public GameObject prefab;
        public Vector3 position;
        public Quaternion rotation;
    }
    
    /// <summary>
    /// Represents a single state, of a level, and thus what should be spawned in
    /// </summary>
    [Serializable]
    private class Level
    {
        public Prefab[] prefabs;
        private GameObject[] instances;

        private void EnablePrefabs()
        {
            for (int i = 0; i < this.instances.Length; i++)
            {
                GameObject instance = this.instances[i];
                Prefab prefab = this.prefabs[i];
                instance.SetActive(true);
                instance.transform.position = prefab.position;
                instance.transform.rotation = prefab.rotation;
            }
        }
        private void DisablePrefabs() => Array.ForEach(this.instances, instance => instance.SetActive(false));

        public void Enable()
        {
            if (this.instances == null || this.instances.Length == 0) InstantiatePrefabs();
            EnablePrefabs();
        }
        public void Disable() => DisablePrefabs();

        private void InstantiatePrefabs()
        {
            this.instances = new GameObject[this.prefabs.Length];
            for (int i = 0; i < this.prefabs.Length; i++)
            {
                Prefab prefab = this.prefabs[i];
                GameObject instance = Instantiate(prefab.prefab, prefab.position, prefab.rotation);
                this.instances[i] = instance;
            }
        }
    }
    
    [SerializeField] private Level[] levels;
    [SerializeField] private int currentLevel;

    private void Start() => this.levels[this.currentLevel].Enable();

    public void NextLevel()
    {
        this.levels[this.currentLevel].Disable();
        
        this.currentLevel++;
        if (this.currentLevel >= this.levels.Length) 
            this.currentLevel = 0;
        
        this.levels[this.currentLevel].Enable();
    }

    public void PreviousLevel()
    {
        this.levels[this.currentLevel].Disable();
        
        this.currentLevel--;
        if (this.currentLevel < 0)
            this.currentLevel = this.levels.Length - 1;
        
        this.levels[this.currentLevel].Enable();
    }
}
