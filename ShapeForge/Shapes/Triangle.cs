using ShapeForge.Interace;

namespace ShapeForge.Shapes;

public class Triangle : IShape
{
    public void Draw()
    {
        Console.WriteLine("Drawing a Triangle");
    }
}