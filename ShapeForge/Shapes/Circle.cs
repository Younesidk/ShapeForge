using ShapeForge.Interace;

namespace ShapeForge.Shapes;

public class Circle : IShape
{
    public void Draw()
    {
        Console.WriteLine("Drawing a Circle");
    }
}