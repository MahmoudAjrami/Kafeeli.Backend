using System.ComponentModel.DataAnnotations;

namespace Kafeeli.Core.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class NotBlankAttribute : ValidationAttribute
{
    public override string FormatErrorMessage(string name)
    {
        return string.IsNullOrWhiteSpace(ErrorMessage)
            ? "هذا الحقل مطلوب."
            : base.FormatErrorMessage(name);
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        return value is string text
            ? !string.IsNullOrWhiteSpace(text)
            : true;
    }
}
