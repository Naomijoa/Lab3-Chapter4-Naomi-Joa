namespace MyRootLib;

public class Root
{
    public static int Add(int a, int b)
    {
        return a + b;
    }

    public static int Sub(int a, int b)
    {
        return a - b;
    }

    public static int Mul(int a, int b)
    {
        return a * b;
    }

    public static int Div(int a, int b)
    {
        return (int)Math.Pow(a, 2);
       // return a / b;
    }
}
