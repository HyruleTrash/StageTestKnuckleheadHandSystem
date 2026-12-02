using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using WiimoteApi;

namespace Input
{
    /// <summary>
    /// hooks into a fork of https://github.com/Flafla2/Unity-Wiimote/tree/master
    /// to read motion controls of a thirdparty nintendo-wii remote
    /// </summary>
    public class WiiremoteInterpreter : MonoBehaviour
    {
        [Header("Events")]
        public UnityEvent onGyroUpdated;
        public UnityEvent onWiiRemotePoseReset;
        
        [SubHeader("D-Pad")]
        public UnityEvent onDPadUpPressed;
        public UnityEvent onDPadDownPressed;
        public UnityEvent onDPadLeftPressed;
        public UnityEvent onDPadRightPressed;

        [SubHeader("Face & System Buttons")]
        public UnityEvent onAButtonPressed;
        public UnityEvent onBTriggerPressed;
        public UnityEvent onMinusButtonPressed;
        public UnityEvent onHomeButtonPressed;
        public UnityEvent onPlusButtonPressed;
        public UnityEvent onOneButtonPressed;
        public UnityEvent onTwoButtonPressed;

        public Quaternion QyroRotation { get; private set; } = Quaternion.identity;

        [Header("Gyro Settings")]
        [SerializeField] private float gyroSensitivity = 1.0f;
        [SerializeField] private float gyroDeadzone = 1.5f;
        [SerializeField] private float biasSampleDuration = 0.5f;

        [Header("Axis signs/directions")]
        [SerializeField] private float pitchSign = -1f;
        [SerializeField] private float yawSign = -1f;
        [SerializeField] private float rollSign = 1f;
        
        private Wiimote wiimote;
        private bool motionPlusReady;

        private bool IsCalibratingBias { get; set; }
        private Vector3 gyroBias = Vector3.zero;
        
        // buttons
        private bool isHomeButtonHeld;
        private bool isPlusButtonHeld;

        // for packet reading
        private float lastUpdate;
        private const float UpdateInterval = 0.015f;
        
        // for connection checking
        private float lastScan = -10f;
        private const float ScanInterval = 0.5f;

        private void Start() => CheckForWiimote();

        private void CheckForWiimote()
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
            ResetWiiRemotePose();
        }

        private void Update()
        {
            if (this.wiimote == null)
            {
                CheckForWiimote();
                return;
            }

            // retrieve packets over bluetooth
            int ret;
            do
            {
                ret = this.wiimote.ReadWiimoteData();
            } while (ret > 0);

            if (!this.motionPlusReady) return;

            UpdateButtons();
            UpdateGyroRotation();
        }

        /// <summary>
        /// since the wii remote works on a different hrtz then the program, only read the data every interval frame
        /// updates QyroRotation based on found wiiremote data, and limited to deadzone
        /// </summary>
        private void UpdateGyroRotation()
        {
            float dt = Time.time - this.lastUpdate;
            if (dt < UpdateInterval) return;
            this.lastUpdate = Time.time;

            MotionPlusData mp = this.wiimote.MotionPlus;
            if (mp != null && !this.IsCalibratingBias)
            {
                float pitchRate = ApplyDeadzone((mp.PitchSpeed - this.gyroBias.x) * this.pitchSign);
                float yawRate   = ApplyDeadzone((mp.YawSpeed   - this.gyroBias.y) * this.yawSign);
                float rollRate  = ApplyDeadzone((mp.RollSpeed  - this.gyroBias.z) * this.rollSign);

                Vector3 angularDelta = new Vector3(
                    pitchRate * this.gyroSensitivity * dt,
                    yawRate   * this.gyroSensitivity * dt,
                    rollRate  * this.gyroSensitivity * dt
                );

                this.QyroRotation = Quaternion.Normalize(this.QyroRotation * Quaternion.Euler(angularDelta));
            }
            
            this.onGyroUpdated?.Invoke();
        }

        private void UpdateButtons()
        {
            bool homePressed = this.wiimote.Button.home;
            if (homePressed && !this.isHomeButtonHeld) this.onHomeButtonPressed?.Invoke();
            this.isHomeButtonHeld = homePressed;

            bool plusPressed = this.wiimote.Button.plus;
            if (plusPressed && !this.isPlusButtonHeld) this.onPlusButtonPressed?.Invoke();
            this.isPlusButtonHeld = plusPressed;
        }

        private void OnApplicationQuit()
        {
            if (this.wiimote == null) return;
            WiimoteManager.Cleanup(this.wiimote);
            this.wiimote = null;
        }

        private float ApplyDeadzone(float value) => Mathf.Abs(value) < this.gyroDeadzone ? 0f : value;
        
        public void ResetWiiRemotePose()
        {
            this.QyroRotation = Quaternion.identity;
            this.onWiiRemotePoseReset?.Invoke();
        }

        public void StartCalibrationGyroBias()
        {
            if (this.IsCalibratingBias) return;
            StartCoroutine(CalibrateGyroBias());
        }

        private IEnumerator CalibrateGyroBias()
        {
            if (this.IsCalibratingBias || this.wiimote?.MotionPlus == null)
                yield break;

            this.IsCalibratingBias = true;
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

            if (samples > 0) this.gyroBias = sum / samples;

            ResetWiiRemotePose();
            this.IsCalibratingBias = false;
        }
    }
}