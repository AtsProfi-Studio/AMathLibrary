namespace ATypes.Math
{
    public struct Vector
    {
        public Single x => _x;
        public Single y => _y;

        private readonly Single _x;
        private readonly Single _y;

        public static readonly Vector Zero = new Vector(0, 0);
        public static readonly Vector One = new Vector(1, 1);

        public Single Length
        {
            get { return Calculus.Sqrt(_x * _x + _y * _y); }
        }

        public Vector(Single x, Single y)
        {
            _x = x;
            _y = y;
        }

        public Single Magnitude => (Single)Calculus.Sqrt(_x * _x + _y * _y);
        public Single SqrMagnitude => _x * _x + _y * _y;

        public Vector Normalized() => Magnitude != 0 ? new Vector(_x / Magnitude, _y / Magnitude) : Zero;

        public static Single Distance(Vector v1, Vector v2) => (v1 - v2).Magnitude;
        public static Single Dot(Vector v1, Vector v2) => v1._x * v2._x + v1._y * v2._y;

        public static Vector operator +(Vector v1, Vector v2) => new Vector(v1._x + v2._x, v1._y + v2._y);
        public static Vector operator -(Vector v1, Vector v2) => new Vector(v1._x - v2._x, v1._y - v2._y);
        public static Vector operator *(Vector vector, Int32 scalar) => new Vector(vector._x * scalar, vector._y * scalar);
        public static Vector operator /(Vector vector, Int32 scalar) => new Vector(vector._x / scalar, vector._y / scalar);

        public static implicit operator Vector(Single[] arr) => new Vector(arr[0], arr[1]);
        public static implicit operator Single[](Vector vector) => new Single[2] { vector._x, vector._y };

        public override string ToString() => $"({_x}; {_y})";
    }
}