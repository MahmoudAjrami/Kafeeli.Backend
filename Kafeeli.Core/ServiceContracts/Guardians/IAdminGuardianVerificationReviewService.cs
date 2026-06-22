using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Guardians;

namespace Kafeeli.Core.ServiceContracts.Guardians;

public interface IAdminGuardianVerificationReviewService
{
    Task<Result<GuardianVerificationStatusResponse>> ApproveGuardianVerificationAsync(
        Guid adminUserId,
        Guid guardianId);

    Task<Result<GuardianVerificationStatusResponse>> RejectGuardianVerificationAsync(
        Guid adminUserId,
        Guid guardianId,
        string rejectionReason);

    Task<Result<GuardianVerificationStatusResponse>> RecalculateGuardianVerificationStatusAsync(Guid guardianId);
}
