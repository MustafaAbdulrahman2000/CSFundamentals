namespace Lecture_012;

public delegate void RectDelegate(decimal width, decimal hight);
public class RectangleHelper
{
    public void GetArea(decimal width, decimal hight)
    {
        var result = width * hight;
        Console.WriteLine($"- Area : {width} * {hight} = {result}.");
    }

    public void GetPerimeter(decimal width, decimal hight)
    {
        var result = 2 * (width + hight);
        Console.WriteLine($"- Perimeter : 2 * ({width} + {hight}) = {result}.");
    }
}
