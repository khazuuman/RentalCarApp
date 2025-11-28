
using Shared.Models.Requests;
using Shared.Models.Response;

namespace RentalCarApp.Client.Interfaces
{
    public interface IAuthService
    {
        Task<ResponseBase<LoginResponse>> LoginAsync(LoginRequest request);
        Task<ResponseBase<string>> RegisterAsync(RegisterRequest request);
        Task<ResponseBase<LoginResponse>> RefreshTokenAsync();
        Task<ResponseBase<bool>> RevokeAsync();
    }
}
