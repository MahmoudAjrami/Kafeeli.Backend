using System.ComponentModel.DataAnnotations;
using Kafeeli.Core.Common.Validation;

namespace Kafeeli.Core.DTOs.GuardianDocuments;

public class RejectGuardianDocumentRequest
{
    [NotBlank(ErrorMessage = "Rejection reason is required.")]
    [MaxLength(500, ErrorMessage = "Rejection reason must not exceed 500 characters.")]
    public string RejectionReason { get; set; } = string.Empty;
}
