namespace Module1Review;

class Program
{
    public static void Main(string[] args)
    {
        // Area of a Circle
        
        Console.WriteLine("Enter the radius of the circle: ");
        
        string input = Console.ReadLine();

        if (double.TryParse(input, out double radius))
        {
            double circleArea = CalculateCircleArea(radius);
            Console.WriteLine($"The area of the circle is {circleArea:F2}");
        }

        static double CalculateCircleArea(double radius)
        {
            return Math.PI * Math.Pow(radius, 2);
        }

        // Area of a Triangle
        
        Console.WriteLine("\nEnter the base of the triangle: ");
        string baseInput = Console.ReadLine();
        
        Console.WriteLine("Enter the height of the triangle: ");
        string heightInput = Console.ReadLine();

        if (double.TryParse(baseInput, out double baseLength) && double.TryParse(heightInput, out double height))
        {
            double triArea = CalculateTriangleArea(baseLength, height);


            Console.WriteLine($"The area of the triangle is {triArea:F2}");
        }

        double CalculateTriangleArea(double baseLength, double height)
            {
            return (baseLength * height) / 2.0;
            }
        
        // Area of a Rectangle
        
        Console.WriteLine("\nEnter the length of the rectangle: ");
        string lengthInput = Console.ReadLine();
        
        Console.WriteLine("Enter the width of the rectangle: ");
        string widthInput = Console.ReadLine();

        if (double.TryParse(lengthInput, out double length) && double.TryParse(widthInput, out double width))
        {
            double rectArea = CalculateRectangleArea(length, width);

            Console.WriteLine($"The area of the rectangle is {rectArea:F2}");
        }

        double CalculateRectangleArea(double length, double width)
        {
            return length * width;
        }

        // Area of a Square
        
        Console.WriteLine("\nEnter the side length of the square: ");
        string sideInput = Console.ReadLine();
        
        if (double.TryParse(sideInput, out double side))
        {
        double squareArea = CalculateSquareArea(side);
        Console.WriteLine($"The area of the square is {squareArea:F2}");
        }
        
        double CalculateSquareArea(double side)
            {
            return side * side;
            }
    }
}
