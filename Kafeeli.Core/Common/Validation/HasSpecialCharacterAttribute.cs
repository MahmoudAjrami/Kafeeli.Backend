using System.ComponentModel.DataAnnotations;

namespace Kafeeli.Core.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class HasSpecialCharacterAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        return value is string text
            ? text.Any(character => !char.IsLetterOrDigit(character))
            : true;
    }
}
