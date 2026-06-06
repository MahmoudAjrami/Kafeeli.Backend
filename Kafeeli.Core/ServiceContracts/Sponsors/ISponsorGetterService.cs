using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Sponsors;

namespace Kafeeli.Core.ServiceContracts.Sponsors;

public interface ISponsorGetterService
{
    // Loads the sponsor profile connected to the authenticated user's UserId.
    Task<Result<SponsorProfileResponse>> GetCurrentSponsorProfileAsync(Guid userId);
}
