namespace Module1Review;

class Program
{
    public static void Main(string[] args)
    {
        double radius = 4.0;
        double area = CalculateCircleArea(radius);
        
        Console.WriteLine($"The area of the circle with a radius of {radius} is {area}");

        static double CalculateCircleArea(double radius)
        {
            return Math.PI + Math.Pow(radius, 2);
        }
    }
}