namespace Lecture_025;

[AttributeUsage(AttributeTargets.Property)]
public class RequiredAttribute: Attribute
{
    public string? Error => $"This member is required, please enter some value";

    public bool IsValid(object obj)
    {
        var value = (string)obj;

        return !string.IsNullOrEmpty(value);
    }
}
