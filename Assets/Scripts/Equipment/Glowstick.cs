using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Equipment
{
    /// <summary>
    /// When a velocity threshold is reached, make glow stick materials and light, glow
    /// TODO: split functionality into multiple components
    /// </summary>
    [RequireComponent(typeof(VelocityTracker))]
    public class Glowstick : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int EmissionMapId = Shader.PropertyToID("_EmissionMap");
        
        [SerializeField] private VelocityTracker velocityTracker;
        [SerializeField] private Light glowLight;
        [SerializeField] private MeshRenderer[] emissiveRenderers = {};
        [SerializeField] private Material[] emissiveMaterials = {};
        private readonly List<Material> instancedEmissiveMaterials = new();
        
        [Header("Parameters")] 
        [SerializeField] private float minVelocity;
        [SerializeField] private float startIntensity;
        [SerializeField] private float minIntensity;
        [SerializeField] private float maxIntensity;
        [SerializeField] private float increaseIntensitySpeed;
        [SerializeField] private float decreaseIntensitySpeed;
        
        [SubHeader("Emissive Material specific")]
        [SerializeField] private Color minColor;
        [SerializeField] private Color maxColor;
        [SerializeField, ColorUsage(showAlpha: true, hdr: true)] private Color minEmissionColor;
        [SerializeField, ColorUsage(showAlpha: true, hdr: true)] private Color maxEmissionColor;

        private void OnValidate()
        {
            if (Application.isPlaying) return;
            this.velocityTracker ??= GetComponent<VelocityTracker>();

            List<Material> foundEmissiveMaterials = new();
            Array.ForEach(this.emissiveRenderers, mr =>
            {
                if (!mr) return;
                foreach (Material mat in mr.sharedMaterials)
                {
                    if (!mat) continue;
                    if (IsEmissive(mat)) foundEmissiveMaterials.Add(mat);
                }
            });

            this.emissiveMaterials = foundEmissiveMaterials.ToArray();
        }

        private void Start()
        {
            foreach (MeshRenderer mr in this.emissiveRenderers)
            {
                if (!mr) continue;

                Material[] mats = mr.sharedMaterials;
                bool modified = false;

                for (int i = 0; i < mats.Length; i++)
                {
                    if (!this.emissiveMaterials.Contains(mats[i])) continue;

                    Material newMaterial = new(mats[i]);
                    this.instancedEmissiveMaterials.Add(newMaterial);
                    mats[i] = newMaterial;
                    modified = true;
                }

                if (modified) mr.sharedMaterials = mats;
            }

            this.glowLight.intensity = this.startIntensity;
            UpdateEmissiveMaterials(this.glowLight.intensity);
        }

        private void Update()
        {
            if (this.velocityTracker.Speed >= this.minVelocity)
                IncreaseLightIntensity();
            else
                DecreaseLightIntensity();
            UpdateEmissiveMaterials(this.glowLight.intensity);
        }

        private void IncreaseLightIntensity() => 
            this.glowLight.intensity = Mathf.Lerp(this.glowLight.intensity, this.maxIntensity, this.increaseIntensitySpeed * Time.deltaTime);

        private void DecreaseLightIntensity() => 
            this.glowLight.intensity = Mathf.Lerp(this.glowLight.intensity, this.minIntensity, this.decreaseIntensitySpeed * Time.deltaTime);

        private void UpdateEmissiveMaterials(float glowLightIntensity)
        {
            float normalizedIntensity;
            if (!Mathf.Approximately(this.maxIntensity, this.minIntensity))
                normalizedIntensity = Mathf.Clamp01(Mathf.InverseLerp(this.minIntensity, this.maxIntensity, glowLightIntensity));
            else
                normalizedIntensity = 1f;

            foreach (Material material in this.instancedEmissiveMaterials) ApplyMaterialColors(material, normalizedIntensity);
        }

        private void ApplyMaterialColors(Material material, float normalizedIntensity)
        {
            if (!material) return;

            if (material.HasProperty(BaseColorId))
            {
                Color baseColor = Color.Lerp(this.minColor, this.maxColor, normalizedIntensity);
                material.SetColor(BaseColorId, baseColor);
            }

            if (material.HasProperty(EmissionColorId))
            {
                Color emissionColor = Color.Lerp(this.minEmissionColor, this.maxEmissionColor, normalizedIntensity);
                material.SetColor(EmissionColorId, emissionColor);
            }
        }

        private static bool IsEmissive(Material material)
        {
            if (!material || !material.IsKeywordEnabled("_EMISSION")) return false;

            bool hasEmissionColor = material.HasProperty(EmissionColorId) &&
                                    material.GetColor(EmissionColorId).maxColorComponent > 0f;

            bool hasEmissionMap = material.HasProperty(EmissionMapId) &&
                                  material.GetTexture(EmissionMapId);

            return hasEmissionColor || hasEmissionMap;
        }
    }
}