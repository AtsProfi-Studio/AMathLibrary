namespace AMath.Math.Core
{
    public struct Matrix4x4
    {
        private readonly Single[,] _values;

        public Single this[Int32 row, Int32 col]
        {
            get => _values[row, col];
            set => _values[row, col] = value;
        }

        public Matrix4x4(Single[,] values)
        {
            if (values.GetLength(0) != 4 || values.GetLength(1) != 4)
                throw new ArgumentException("Matrix must be 4x4", nameof(values));

            _values = new Single[4, 4];

            Array.Copy(values, _values, values.Length);
        }

        public static Matrix4x4 operator +(Matrix4x4 m1, Matrix4x4 m2)
        {
            Matrix4x4 result = new Matrix4x4();

            for (Int32 row = 0; row < 4; row++)
            {
                for (Int32 col = 0; col < 4; col++)
                {
                    result[row, col] = m1[row, col] + m2[row, col];
                }
            }

            return result;
        }

        public static Matrix4x4 operator -(Matrix4x4 m1, Matrix4x4 m2)
        {
            Matrix4x4 result = new Matrix4x4();

            for (Int32 row = 0; row < 4; row++)
            {
                for (Int32 col = 0; col < 4; col++)
                {
                    result[row, col] = m1[row, col] - m2[row, col];
                }
            }

            return result;
        }
    }
}