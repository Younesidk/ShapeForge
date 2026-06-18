using ShapeForge.Interace;
using ShapeForge.Shapes;

namespace ShapeForge;

public class ShapeFactory
{
    public static IShape Create(string shapeType) => shapeType.ToLower() switch
    {
        "circle" => new Circle(),
        "rectangle" => new Rectangle(),
        "triangle" => new Triangle(),
        "pentagon" => new Pentagon(),
        _ => throw new ArgumentException($"Unknown Shape : {shapeType}")
    };
}