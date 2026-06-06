using Kafeeli.Core.Common;
using Kafeeli.Core.DTOs.Users;

namespace Kafeeli.Core.ServiceContracts.Users;

public interface ICurrentUserGetterService
{
    // Loads the current user's fresh profile from the database using the UserId from the JWT.
    Task<Result<CurrentUserProfileResponse>> GetCurrentUserProfileAsync(Guid userId);
}
