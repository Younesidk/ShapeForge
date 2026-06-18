using ShapeForge.Interace;

namespace ShapeForge.Shapes;

public class Rectangle : IShape
{
    public void Draw()
    {
        Console.WriteLine("Drawing a Rectangle");
    }
}