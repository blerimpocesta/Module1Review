namespace Module1Review;

class Program
{
    public static void Main(string[] args)
    {
        // Area of a Circle
        double radius = 4.0;
        double circleArea = CalculateCircleArea(radius);
        
        Console.WriteLine($"The area of the circle with a radius of {radius} is {circleArea}");

        static double CalculateCircleArea(double radius)
        {
            return Math.PI + Math.Pow(radius, 2);
        }

        // Area of a Triangle
        double baseLength = 12.0;
        double height = 8.0;
        double triArea = CalculateTriangleArea(baseLength, height);
        
        Console.WriteLine($"The area of the triangle is {triArea}");
        
        double CalculateTriangleArea(double baseLength, double height)
            {
            return (baseLength * height) / 2.0;
            }
        
        // Area of a Rectangle
        double length = 10.0;
        double width = 6.0;
        double rectArea = CalculateRectangleArea(length, width);
        
        Console.WriteLine($"The area of the rectangle is {rectArea}");

        double CalculateRectangleArea(double length, double width)
        {
            return length * width;
        }

        // Area of a Square
        double side = 8.0;
        double squareArea = side * side;
        
        Console.WriteLine($"The area of the square is {squareArea}");
    }
}
