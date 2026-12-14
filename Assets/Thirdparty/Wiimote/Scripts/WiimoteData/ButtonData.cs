namespace Wiimote.Scripts.WiimoteData
{
    public class ButtonData : WiimoteData
    {
        /// Button: D-Pad Left
        public bool d_left { get { return this._d_left; } }
        private bool _d_left;
        /// Button: D-Pad Right
        public bool d_right { get { return this._d_right; } }
        private bool _d_right;
        /// Button: D-Pad Up
        public bool d_up { get { return this._d_up; } }
        private bool _d_up;
        /// Button: D-Pad Down
        public bool d_down { get { return this._d_down; } }
        private bool _d_down;
        /// Button: A
        public bool a { get { return this._a; } }
        private bool _a;
        /// Button: B
        public bool b { get { return this._b; } }
        private bool _b;
        /// Button: 1 (one)
        public bool one { get { return this._one; } }
        private bool _one;
        /// Button: 2 (two)
        public bool two { get { return this._two; } }
        private bool _two;
        /// Button: + (plus)
        public bool plus { get { return this._plus; } }
        private bool _plus;
        /// Button: - (minus)
        public bool minus { get { return this._minus; } }
        private bool _minus;
        /// Button: Home
        public bool home { get { return this._home; } }
        private bool _home;

        public ButtonData(Wiimote Owner) : base(Owner) { }

        public override bool InterpretData(byte[] data)
        {
            if (data == null || data.Length != 2) return false;

            this._d_left = (data[0] & 0x01) == 0x01;
            this._d_right = (data[0] & 0x02) == 0x02;
            this._d_down = (data[0] & 0x04) == 0x04;
            this._d_up = (data[0] & 0x08) == 0x08;
            this._plus = (data[0] & 0x10) == 0x10;

            this._two = (data[1] & 0x01) == 0x01;
            this._one = (data[1] & 0x02) == 0x02;
            this._b = (data[1] & 0x04) == 0x04;
            this._a = (data[1] & 0x08) == 0x08;
            this._minus = (data[1] & 0x10) == 0x10;

            this._home = (data[1] & 0x80) == 0x80;

            return true;
        }
    }
}