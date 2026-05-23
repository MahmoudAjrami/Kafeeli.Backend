using Kafeeli.Application.Common;
using Kafeeli.Application.DTOs.Sponsors;

namespace Kafeeli.Application.Interfaces.Sponsors;

public interface ISponsorService
{
    Task<Result<SponsorProfileResponse>> GetCurrentSponsorProfileAsync(Guid userId);

    Task<Result<SponsorProfileResponse>> UpdateCurrentSponsorProfileAsync(
        Guid userId,
        UpdateSponsorProfileRequest request);
}
