namespace AMath.Math
{
    public static class MathUtils
    {
        public static Single Clamp(Single value, Single min, Single max)
        {
            if (value > max) return max;
            if (value < min) return min;

            return value;
        }

        public static Single Lerp(Single a, Single b, Single t)
        {
            return a + (b - a) * Clamp(t, 0f, 1f);
        }

        public static Single SmoothStep(Single t)
        {
            t = Clamp(t, 0f, 1f);

            return t * t * (3f - 2f * t);
        }
    }
}