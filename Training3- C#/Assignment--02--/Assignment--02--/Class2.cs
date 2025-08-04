namespace GeometryShapes;

    public interface IDisplayable
    {
        void DisplayInfo();
    }

    public abstract class Shape : IDisplayable
    {
        public abstract double GetArea();
        public abstract double GetPerimeter();

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Area: {GetArea()}");
            Console.WriteLine($"Perimeter: {GetPerimeter()}");
        }
    }

    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override double GetPerimeter()
        {
            return 2 * Math.PI * Radius;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Shape: Circle");
            base.DisplayInfo();
        }
    }

    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return Width * Height;
        }

        public override double GetPerimeter()
        {
            return 2 * (Width + Height);
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Shape: Rectangle");
            base.DisplayInfo();
        }
    }

    public class Triangle : Shape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Triangle(double a, double b, double c)
        {
            SideA = a;
            SideB = b;
            SideC = c;
        }

        public override double GetArea()
        {
            double s = GetPerimeter() / 2;
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC)); // Heron's formula
        }

        public override double GetPerimeter()
        {
            return SideA + SideB + SideC;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Shape: Triangle");
            base.DisplayInfo();
        }
    }

    public class Cube : Shape
    {
        public double Side { get; set; }

        public Cube(double side)
        {
            Side = side;
        }

        public override double GetArea()
        {
            return 6 * Side * Side; 
        }

        public override double GetPerimeter()
        {
            return 12 * Side; 
        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Shape: Cube (3D)");
            Console.WriteLine($"Surface Area: {GetArea()}");
            Console.WriteLine($"Total Edge Length: {GetPerimeter()}");
        }
    }
