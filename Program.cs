namespace RectangleStruct
{
    internal class TestRectangle
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Default Rectangle:");
            RectangleOperations defaultRectOps = new RectangleOperations();
            defaultRectOps.PrintAreasAndPerimeters();

            Console.WriteLine("\nCustom Rectangle (length=3, width=4):");
            RectangleOperations customRectOps = new RectangleOperations(3, 4);
            customRectOps.PrintAreasAndPerimeters();

            Console.WriteLine("\nScaling Custom Rectangle by 1.5:");
            customRectOps.ScaleDimensions(1.5);
            customRectOps.PrintAreasAndPerimeters();

            Console.WriteLine("\nIs the Custom Rectangle a square? " + customRectOps.IsSquare());
            
        }
    }
    struct Rectangle
    {
        public double length;
        public double width;
    public Rectangle(double length, double width)           
        {
        length = length;
        width = width;
        }

        public double GetArea(Rectangle rect)
        {
            return rect.length * rect.width;
        }
        public double GetPerimeter(Rectangle rect)
        {
            return 2 * (rect.length + rect.width);
        }
    }

    public class RectangleOperations
    {
        private Rectangle rectangle;
        public RectangleOperations()
        {
            rectangle.length = 1;
            rectangle.width = 1;
        }

        public RectangleOperations(double length, double width)
        {
            rectangle.length = length * 2;
            rectangle.width = width * 2;
        }

         public void ScaleDimensions(double scale)
        {
           rectangle.width *= scale;
            rectangle.length *= scale;
        }

        public bool IsSquare()
        {
            return rectangle.length == rectangle.width;
        }

        public void PrintAreasAndPerimeters()
        {
            Console.WriteLine("Area: " + rectangle.GetArea(rectangle));
            Console.WriteLine("Perimeter: " + rectangle.GetPerimeter(rectangle));
        }
    }
}
