using System.ComponentModel.DataAnnotations;

namespace Kafeeli.Core.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class NotBeforeDateAttribute : ValidationAttribute
{
    private readonly DateTime _minimumDate;

    public NotBeforeDateAttribute(int year, int month, int day)
    {
        _minimumDate = new DateTime(year, month, day);
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        return value is DateTime date
            ? date.Date >= _minimumDate.Date
            : true;
    }
}
