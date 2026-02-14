public class Utils
{
    public static float MapValue(float value, float oldMax, float newMax)
    {
        if (oldMax == 0) return 0; // avoid division by zero
        return (value / oldMax) * newMax;
    }
}