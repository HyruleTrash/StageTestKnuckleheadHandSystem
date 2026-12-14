using Wiimote.Scripts.Internal;

namespace Wiimote.Scripts.WiimoteData
{
    public class StatusData : WiimoteData
    {
        /// Size: 4.  An array of what Player LEDs are on as reported by
        /// the Wii Remote.  This is only updated when the Wii Remote sends status reports.
        public ReadOnlyArray<bool> led { get { return this._led_readonly; } }
        private ReadOnlyArray<bool> _led_readonly;
        private bool[] _led;

        /// \brief True if the Wii Remote's batteries are low, as reported by the Wii Remote.
        ///        This is only updated when the Wii Remote sends status reports.
        /// \sa battery_level
        public bool battery_low { get { return this._battery_low; } }
        private bool _battery_low;

        /// True if an extension controller is connected, as reported by the Wii Remote.
        /// This is only updated when the Wii Remote sends status reports.
        public bool ext_connected { get { return this._ext_connected; } }
        private bool _ext_connected;

        /// True if the speaker is currently enabled, as reported by the Wii Remote.
        /// This is only updated when the Wii Remote sends status reports.
        public bool speaker_enabled { get { return this._speaker_enabled; } }
        private bool _speaker_enabled;

        /// True if IR is currently enabled, as reported by the Wii Remote.
        /// This is only updated when the Wii Remote sends status reports.
        public bool ir_enabled { get { return this._ir_enabled; } }
        private bool _ir_enabled;

        /// \brief The current battery level, as reported by the Wii Remote.
        ///        This is only updated when the Wii Remote sends status reports.
        /// \sa battery_low
        public byte battery_level { get { return this._battery_level; } }
        private byte _battery_level;

        public StatusData(Wiimote Owner)
            : base(Owner)
        {
            this._led = new bool[4];
            this._led_readonly = new ReadOnlyArray<bool>(this._led);
        }

        public override bool InterpretData(byte[] data)
        {
            if (data == null || data.Length != 2) return false;

            byte flags = data[0];
            this._battery_low = (flags & 0x01) == 0x01;
            this._ext_connected = (flags & 0x02) == 0x02;
            this._speaker_enabled = (flags & 0x04) == 0x04;
            this._ir_enabled = (flags & 0x08) == 0x08;
            this._led[0] = (flags & 0x10) == 0x10;
            this._led[1] = (flags & 0x20) == 0x20;
            this._led[2] = (flags & 0x40) == 0x40;
            this._led[3] = (flags & 0x80) == 0x80;

            this._battery_level = data[1];

            return true;
        }
    }
}