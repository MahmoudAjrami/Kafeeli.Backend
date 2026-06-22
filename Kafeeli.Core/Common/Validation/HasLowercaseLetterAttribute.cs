using System.ComponentModel.DataAnnotations;

namespace Kafeeli.Core.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class HasLowercaseLetterAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        return value is string text
            ? text.Any(char.IsLower)
            : true;
    }
}
