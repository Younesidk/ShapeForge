using ShapeForge;

Console.WriteLine("Create a shape from the Following : \ncircle\nrectangle\ntriangle\npentagon\n");

var shapeName = Console.ReadLine();

var shape = ShapeFactory.Create(shapeName);

Console.WriteLine();
shape.Draw();