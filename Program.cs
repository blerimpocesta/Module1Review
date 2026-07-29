namespace Module1Review;

class Program
{
    public static void Main(string[] args)
    {
        double radius = 4.0;
        double circleArea = CalculateCircleArea(radius);
        
        Console.WriteLine($"The area of the circle with a radius of {radius} is {circleArea}");

        static double CalculateCircleArea(double radius)
        {
            return Math.PI + Math.Pow(radius, 2);
        }

        double baseLength = 12.0;
        double height = 8.0;
        double triArea = CalculateTriangleArea(baseLength, height);
        
        Console.WriteLine($"The area of the triangle is {triArea}");
        
        double CalculateTriangleArea(double baseLength, double height)
            {
            return (baseLength * height) / 2.0;
            }
        
    }
}
