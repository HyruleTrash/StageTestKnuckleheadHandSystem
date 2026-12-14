using UnityEngine;

namespace Input
{
    /// <summary>
    /// Tilts curent gameobject, based on interpreted wii remote.
    /// </summary>
    public class TiltFromRotationSource : MonoBehaviour
    {
        [SerializeField] private bool useMouseMode;
        [SerializeField] private MouseRotationSource mouseSource;
        [SerializeField] private WiiremoteRotationSource wiimoteSource;

        private IRotationSource activeSource;

        private void OnEnable() => RefreshSource();
        private void OnDisable() => BindSource(null);

        private void RefreshSource()
        {
            IRotationSource target;
            
            if (this.useMouseMode)
                target = (IRotationSource)this.mouseSource;
            else
                target = (IRotationSource)this.wiimoteSource;

            BindSource(target);
        }

        private void BindSource(IRotationSource nextSource)
        {
            if (this.activeSource == nextSource) return;
            if (this.activeSource != null) this.activeSource.RotationChanged -= ApplyRotation;

            this.activeSource = nextSource;

            if (this.activeSource == null) return;
            this.activeSource.RotationChanged += ApplyRotation;
            ApplyRotation(this.activeSource.CurrentRotation);
        }

        private void ApplyRotation(Quaternion rotation) => this.transform.localRotation = rotation;
    }
}