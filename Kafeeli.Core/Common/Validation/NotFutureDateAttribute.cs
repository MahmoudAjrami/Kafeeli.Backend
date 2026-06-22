using System.ComponentModel.DataAnnotations;

namespace Kafeeli.Core.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class NotFutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        return value is DateTime date
            ? date.Date <= DateTime.UtcNow.Date
            : true;
    }
}
