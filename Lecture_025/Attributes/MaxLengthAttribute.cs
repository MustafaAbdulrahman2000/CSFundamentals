namespace Lecture_025;

[AttributeUsage(AttributeTargets.Property)]
public class MaxLengthAttribute: Attribute
{
    public int Length { get; private set; }
    public string? Error => $"Too Long Input, The maximum length is {Length}";

    public MaxLengthAttribute(int length)
    {
        Length = length;
    }

    public bool IsValid(object obj)
    {
        var value = (string)obj;

        return (value.Length <= Length);
    }
}
