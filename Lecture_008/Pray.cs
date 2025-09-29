namespace Lecture_008;

public class Pray
{
    public string? prayName;
    public int prayPreOptionalPartsNumber;
    public int prayPostOptionalPartsNumber;

    public void GetPraysWith4Parts(int mandatory)
    {
        Console.WriteLine("This is Asr pray.");
    }
    public void GetPraysWith4Parts(int mandatory, int preOptional, int postOptional)
    {
        Console.WriteLine("This is Dhuhr pray.");
    }
    public void GetPraysWith4Parts(int mandatory, int postOptional)
    {
        Console.WriteLine("This is Isa pray.");
    }


}
