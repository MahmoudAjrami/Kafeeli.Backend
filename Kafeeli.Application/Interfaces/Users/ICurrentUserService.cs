using Kafeeli.Application.Common;
using Kafeeli.Application.DTOs.Users;

namespace Kafeeli.Application.Interfaces.Users;

public interface ICurrentUserService
{
    Task<Result<CurrentUserProfileResponse>> GetCurrentUserProfileAsync(Guid userId);
}
