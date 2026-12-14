namespace Wiimote.Scripts.Internal {
    public class RegisterReadData
    {
        public RegisterReadData(int Offset, int Size, ReadResponder Responder)
        {
            this._Offset = Offset;
            this._Size = Size;
            this._Buffer = new byte[Size];
            this._ExpectedOffset = Offset;
            this._Responder = Responder;
        }

        public int ExpectedOffset
        {
            get { return this._ExpectedOffset; }
        }
        private int _ExpectedOffset;

        public byte[] Buffer
        {
            get { return this._Buffer; }
        }
        private byte[] _Buffer;

        public int Offset
        {
            get { return this._Offset; }
        }
        private int _Offset;

        public int Size
        {
            get { return this._Size; }
        }
        private int _Size;

        private ReadResponder _Responder;

        public bool AppendData(byte[] data)
        {
            int start = this._ExpectedOffset - this._Offset;
            int end = start + data.Length;

            if (end > this._Buffer.Length)
                return false;

            for (int x = start; x < end; x++)
            {
                this._Buffer[x] = data[x - start];
            }

            this._ExpectedOffset += data.Length;

            if (this._ExpectedOffset >= this._Offset + this._Size) this._Responder(this._Buffer);

            return true;
        }
    }
}
