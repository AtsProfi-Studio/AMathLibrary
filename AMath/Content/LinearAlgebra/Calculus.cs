namespace ATypes.Math
{
    public class Calculus
    {
        public static double Sqrt(double x)
        {
            if (x == 0)
                return 0;

            if (x < 0 && 2 % 2 == 0)
                throw new ArgumentException("Negative number, even degree.");

            double xk = x / 2;
            double prevX = 0;

            while (prevX != xk)
            {
                prevX = xk;
                xk = ((2 - 1) * xk + x / Pow(xk, 2 - 1)) / 2;
            }

            return xk;
        }

        public static float Sqrt(float x)
        {
            if (x == 0)
                return 0;

            if (x < 0 && 2 % 2 == 0)
                throw new ArgumentException("Negative number, even degree.");

            float xk = x / 2;
            float prevX = 0;

            while (prevX != xk)
            {
                prevX = xk;
                xk = ((2 - 1) * xk + x / Pow(xk, 2 - 1)) / 2;
            }

            return xk;
        }

        public static double Pow(double x, double n)
        {
            if (n == 0)
                return 1;

            double result = 1;

            while (n > 0)
            {
                if (n % 2 == 1)
                    result *= x;

                x *= x;
                n /= 2;
            }

            return result;
        }

        public static float Pow(float x, float n)
        {
            if (n == 0)
                return 1;

            float result = 1;

            while (n > 0)
            {
                if (n % 2 == 1)
                    result *= x;

                x *= x;
                n /= 2;
            }

            return result;
        }

        public static double Abs(double x)
        {
            return x < 0 ? -x : x;
        }
    }
}