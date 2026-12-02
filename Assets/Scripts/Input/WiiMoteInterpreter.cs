using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using WiimoteApi;

namespace Input
{
    public class WiiMoteInterpreter : MonoBehaviour
    {
        public UnityEvent onWiiRemoteUpdate;
        public UnityEvent onPoseReset;

        public Quaternion rotation = Quaternion.identity;
        public bool isCalibratingBias { get; private set; }

        [Header("Gyro Settings")]
        [SerializeField] private float gyroSensitivity = 1.0f;
        [SerializeField] private float gyroDeadzone = 1.5f;
        [SerializeField] private float biasSampleDuration = 0.5f;

        [Header("Axis Signs (Flip if an axis moves backwards)")]
        [SerializeField] private float pitchSign = -1f;
        [SerializeField] private float yawSign = -1f;
        [SerializeField] private float rollSign = 1f;

        private Wiimote wiimote;
        private bool motionPlusReady = false;

        private Vector3 gyroBias = Vector3.zero; // (pitch, yaw, roll) deg/sec at rest
        private bool prevHomePressed = false;
        private bool prevPlusPressed = false;

        private float lastUpdate;
        private const float UpdateInterval = 0.015f;
        private float lastScan = -10f;
        private const float ScanInterval = 0.5f;

        private void Start() => CheckForWiimotes();

        private void CheckForWiimotes()
        {
            if (this.wiimote != null) return;
            if (Time.time - this.lastScan < ScanInterval) return;
            this.lastScan = Time.time;

            WiimoteManager.Debug_Messages = false;
            WiimoteManager.FindWiimotes();

            if (WiimoteManager.Wiimotes.Count == 0) return;

            this.wiimote = WiimoteManager.Wiimotes[0];
            this.wiimote.SendPlayerLED(true, false, false, false);
            this.wiimote.Accel.CalibrateAccel(AccelCalibrationStep.A_BUTTON_UP);

            StartCoroutine(InitializeMotionPlus());
        }

        private IEnumerator InitializeMotionPlus()
        {
            this.wiimote.RequestIdentifyWiiMotionPlus();
            yield return new WaitForSeconds(0.25f);

            this.wiimote.ActivateWiiMotionPlus();
            yield return new WaitForSeconds(0.25f);

            this.wiimote.SendDataReportMode(InputDataType.REPORT_BUTTONS_ACCEL_EXT16);

            this.motionPlusReady = true;
            ResetPose();
        }

        /// <summary>
        /// Snaps tracked rotation back to neutral (identity) relative to the target's parent/reference frame.
        /// </summary>
        public void ResetPose()
        {
            this.rotation = Quaternion.identity;
            this.onPoseReset?.Invoke();
        }

        /// <summary>
        /// Hold the Wiimote still while this runs to measure and subtract resting gyro drift.
        /// </summary>
        public IEnumerator CalibrateGyroBias()
        {
            if (this.isCalibratingBias || this.wiimote == null || this.wiimote.MotionPlus == null)
                yield break;

            this.isCalibratingBias = true;
            Vector3 sum = Vector3.zero;
            int samples = 0;
            float elapsed = 0f;

            while (elapsed < this.biasSampleDuration)
            {
                MotionPlusData mp = this.wiimote.MotionPlus;
                if (mp != null)
                {
                    sum += new Vector3(mp.PitchSpeed, mp.YawSpeed, mp.RollSpeed);
                    samples++;
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            if (samples > 0)
            {
                this.gyroBias = sum / samples;
            }

            ResetPose();
            this.isCalibratingBias = false;
        }

        private void Update()
        {
            if (this.wiimote == null)
            {
                CheckForWiimotes();
                return;
            }

            int ret;
            do
            {
                ret = this.wiimote.ReadWiimoteData();
            } while (ret > 0);

            if (!this.motionPlusReady) return;

            // Edge-triggered reset on HOME
            bool homePressed = this.wiimote.Button.home;
            if (homePressed && !this.prevHomePressed)
            {
                ResetPose();
            }
            this.prevHomePressed = homePressed;

            // Edge-triggered bias calibration on PLUS
            bool plusPressed = this.wiimote.Button.plus;
            if (plusPressed && !this.prevPlusPressed && !this.isCalibratingBias)
            {
                StartCoroutine(CalibrateGyroBias());
            }
            this.prevPlusPressed = plusPressed;

            float dt = Time.time - this.lastUpdate;
            if (dt < UpdateInterval) return;
            this.lastUpdate = Time.time;

            MotionPlusData mp = this.wiimote.MotionPlus;
            if (mp != null && !this.isCalibratingBias)
            {
                float pitchRate = ApplyDeadzone((mp.PitchSpeed - this.gyroBias.x) * this.pitchSign);
                float yawRate   = ApplyDeadzone((mp.YawSpeed   - this.gyroBias.y) * this.yawSign);
                float rollRate  = ApplyDeadzone((mp.RollSpeed  - this.gyroBias.z) * this.rollSign);

                Vector3 angularDelta = new Vector3(
                    pitchRate * this.gyroSensitivity * dt,
                    yawRate   * this.gyroSensitivity * dt,
                    rollRate  * this.gyroSensitivity * dt
                );

                // Local-space rotation integration
                this.rotation = Quaternion.Normalize(this.rotation * Quaternion.Euler(angularDelta));
            }

            this.onWiiRemoteUpdate?.Invoke();
        }

        private float ApplyDeadzone(float value)
        {
            return Mathf.Abs(value) < this.gyroDeadzone ? 0f : value;
        }

        private void OnApplicationQuit()
        {
            if (this.wiimote == null) return;
            WiimoteManager.Cleanup(this.wiimote);
            this.wiimote = null;
        }
    }
}