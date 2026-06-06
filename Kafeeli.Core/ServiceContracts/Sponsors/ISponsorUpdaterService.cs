using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Sponsors;

namespace Kafeeli.Core.ServiceContracts.Sponsors;

public interface ISponsorUpdaterService
{
    // Updates sponsor-only profile fields for the authenticated user.
    Task<Result<SponsorProfileResponse>> UpdateCurrentSponsorProfileAsync(
        Guid userId,
        UpdateSponsorProfileRequest request);
}
