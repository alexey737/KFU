namespace lab_10;

public class QuadraticEquation
{
    public double[] FindRoots(double a, double b, double c)
    {
        double D = b * b - 4 * a * c;
        if (D <0)
            return Array.Empty<double>();
        if (D == 0)
            return new double[] { -b / (2 * a) };
        double x1 = (-b + Math.Sqrt(D)) / (2 * a);
        double x2 = (-b - Math.Sqrt(D)) / (2 * a);
        return new double[] { x1, x2 };
    }
}