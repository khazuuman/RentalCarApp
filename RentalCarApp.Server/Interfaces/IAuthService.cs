using Shared.Models.Request;
using Shared.Models.Requests;
using Shared.Models.Response;
using System.Security.Claims;

namespace RentalCarApp.Server.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<string> RegisterAsync(RegisterRequest request);
        Task<LoginResponse> RefreshTokenAsync();
        Task<UserProfileResponse?> GetUserByUsername(ClaimsPrincipal userPrincipal);
        Task<bool> RevokeTokenAsync();
    }
}
