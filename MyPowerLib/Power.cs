namespace MyPowerLib;

public class Power
{
    // 2 numbers: a^b
    public static double MyPow(double a, double b)
    {
        return Math.Pow(a, b);
    }

    // 3 numbers: (a^b)^c
    public static double MyPow(double a, double b, double c)
    {
        return Math.Pow(Math.Pow(a, b), c);
    }
}
