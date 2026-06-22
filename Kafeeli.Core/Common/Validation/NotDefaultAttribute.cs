using System.ComponentModel.DataAnnotations;

namespace Kafeeli.Core.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class NotDefaultAttribute : ValidationAttribute
{
    public override string FormatErrorMessage(string name)
    {
        return string.IsNullOrWhiteSpace(ErrorMessage)
            ? "قيمة هذا الحقل غير صحيحة."
            : base.FormatErrorMessage(name);
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        var type = value.GetType();
        var defaultValue = type.IsValueType ? Activator.CreateInstance(type) : null;

        return !Equals(value, defaultValue);
    }
}
