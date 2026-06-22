using System.ComponentModel.DataAnnotations;

namespace Kafeeli.Core.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class AllowedIntValuesAttribute : ValidationAttribute
{
    private readonly HashSet<int> _allowedValues;

    public AllowedIntValuesAttribute(params int[] allowedValues)
    {
        _allowedValues = allowedValues.ToHashSet();
    }

    public override string FormatErrorMessage(string name)
    {
        return string.IsNullOrWhiteSpace(ErrorMessage)
            ? "القيمة المحددة غير مسموحة."
            : base.FormatErrorMessage(name);
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        try
        {
            var intValue = Convert.ToInt32(value);

            if (intValue == 0)
            {
                return true;
            }

            return _allowedValues.Contains(intValue);
        }
        catch (Exception)
        {
            return false;
        }
    }
}
