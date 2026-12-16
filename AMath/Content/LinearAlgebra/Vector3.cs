namespace ATypes.Math
{
    public struct Vector3
    {
        private readonly Single _x;
        private readonly Single _y;
        private readonly Single _z;

        public Single x => _x;
        public Single y => _y;
        public Single z => _z;

        public static readonly Vector3 Zero = new Vector3(0, 0, 0);
        public static readonly Vector3 One = new Vector3(1, 1, 1);

        public Single Magnitude
        {
            get { return Calculus.Sqrt(_x * _x + _y * _y + _z * _z); }
        }

        public Single SqrMagnitude
        {
            get { return _x * _x + _y * _y + _z * _z; }
        }

        public Vector3(Single x, Single y, Single z)
        {
            _x = x;
            _y = y;
            _z = z;
        }

        public static Single Distance(Vector3 v1, Vector3 v2)
        {
            Single dx = (v1._x - v2._x);
            Single dy = (v1._y - v2._y);
            Single dz = (v1._z - v2._z);

            return Calculus.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        public Vector3 Normalize()
        {
            var length = Magnitude;

            if (length == 0)
                return Zero;

            return new Vector3(_x / length, _y / length, _z / length);
        }

        public override bool Equals(Object obj)
        {
            if (!(obj is Vector3 other))
                return false;

            return _x == other._x && _y == other._y && _z == other._z;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;

                hash = hash * 23 + _x.GetHashCode();
                hash = hash * 23 + _y.GetHashCode();
                hash = hash * 23 + _z.GetHashCode();
                return hash;
            }
        }

        public static Boolean operator ==(Vector3 v1, Vector3 v2) => v1.Equals(v2);

        public static Boolean operator !=(Vector3 v1, Vector3 v2) => !v1.Equals(v2);

        public static Vector3 operator +(Vector3 v1, Vector3 v2)
        {
            return new Vector3(v1._x + v2._x, v1._y + v2._y, v1._z + v2._z);
        }

        public static Vector3 operator -(Vector3 v1, Vector3 v2)
        {
            return new Vector3(v1._x - v2._x, v1._y - v2._y, v1._z - v2._z);
        }

        public static Vector3 operator *(Vector3 vector, Single scalar)
        {
            return new Vector3(vector._x * scalar, vector._y * scalar, vector._z * scalar);
        }

        public static Vector3 operator /(Vector3 vector, Single scalar)
        {
            if (scalar == 0)
                return Zero;

            return new Vector3(vector._x / scalar, vector._y / scalar, vector._z / scalar);
        }

        public static implicit operator Vector3(Single[] arr) => new Vector3(arr[0], arr[1], arr[2]);

        public static implicit operator Single[](Vector3 vector) => new Single[] { vector._x, vector._y, vector._z };

        public override string ToString() => $"({_x}; {_y}; {_z})";
    }
}