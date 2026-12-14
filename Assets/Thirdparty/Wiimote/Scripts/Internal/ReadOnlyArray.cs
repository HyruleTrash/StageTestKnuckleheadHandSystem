namespace Wiimote.Scripts.Internal
{
    /// A simple, immutable, read only array.  This is used for basic
    /// data encapsulation in many of the WiimoteData subclasses.
    public class ReadOnlyArray<T>
    {
        private T[] _data;

        public int Length
        {
            get { return this._data.Length; }
        }

        public ReadOnlyArray(T[] data)
        {
            this._data = data;
        }

        public T this[int x]
        {
            get
            {
                return this._data[x];
            }
        }
    }

    /// A simple, immutable, read only matrix (2-D array).  This is used for basic
    /// data encapsulation in many of the WiimoteData subclasses.
    public class ReadOnlyMatrix<T>
    {
        private T[,] _data;

        public ReadOnlyMatrix(T[,] data)
        {
            this._data = data;
        }

        public T this[int x, int y]
        {
            get
            {
                return this._data[x, y];
            }
        }

        /// Returns the length of this array in the given dimension.
        public int GetLength(int dim) {
            return this._data.GetLength(dim);
        }
    }
}