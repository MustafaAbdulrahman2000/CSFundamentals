using System.Reflection;

namespace Lecture_025;

public class Validator
{
    public ValidationResult ApplyValidation(object obj)
    {
        var result = new ValidationResult();

        var type = obj.GetType();
        var properties = type.GetProperties();

        foreach (var property in properties)
        {
            var propertyWithRequiredAttribute = property.GetCustomAttribute<RequiredAttribute>();
            var propertyWithMaxLengthAttribute = property.GetCustomAttribute<MaxLengthAttribute>();

            var value = property.GetValue(obj);

            if (propertyWithRequiredAttribute is not null)
            {    
                if (!propertyWithRequiredAttribute.IsValid(value!))
                {
                    result.ErrorMessages!.Add(propertyWithRequiredAttribute.Error!);
                }
            }

            if (propertyWithMaxLengthAttribute is not null)
            {
                if (!propertyWithMaxLengthAttribute.IsValid(value!))
                {
                    result.ErrorMessages!.Add(propertyWithMaxLengthAttribute.Error!);
                }
            }
        }

        if (result.ErrorMessages!.Count == 0)
            result.IsValid = true;

        return result;
    }

    public IEnumerable<string> GetValidationErrors(object obj)
    {
        return ApplyValidation(obj).ErrorMessages!;
    }

    public bool IsObjectValid(object obj)
    {
        return ApplyValidation(obj).IsValid;
    }
}
