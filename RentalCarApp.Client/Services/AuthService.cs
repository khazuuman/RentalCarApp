using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using RentalCarApp.Client.Authentications;
using RentalCarApp.Client.Interfaces;
using Shared.Models.Requests;
using Shared.Models.Response;
using System.Net.Http;
using System.Net.Http.Json;

namespace RentalCarApp.Client.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AuthService> _logger;
        private readonly AuthenticationStateProvider _authStateProvider;

        public AuthService(HttpClient httpClient, ILogger<AuthService> logger,
            AuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _logger = logger;
            _authStateProvider = authStateProvider;
        }

        public async Task<ResponseBase<LoginResponse>> LoginAsync(LoginRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("auth/login", request);
                var result = await response.Content.ReadFromJsonAsync<ResponseBase<LoginResponse>>();
                if (result?.Success == true && result.Data?.AccessToken != null)
                {
                    await ((CustomAuthStateProvider)_authStateProvider).MarkUserAsAuthenticated(result.Data.AccessToken);
                    _logger.LogInformation("User logged in successfully");
                }
                return result ?? new ResponseBase<LoginResponse>
                {
                    Success = false,
                    Message = "Invalid response from server",
                    StatusCode = (int)response.StatusCode
                };
            }
            catch (Exception ex)
            {
                return new ResponseBase<LoginResponse>
                {
                    Success = false,
                    Message = ex.Message,
                    StatusCode = 500
                };
            }
        }

        public async Task<ResponseBase<string>> RegisterAsync(RegisterRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("auth/register", request);
                var result = await response.Content.ReadFromJsonAsync<ResponseBase<string>>();

                return result ?? new ResponseBase<string>
                {
                    Success = false,
                    Message = "Invalid response from server",
                    StatusCode = (int)response.StatusCode
                };
            }
            catch (Exception ex)
            {
                return new ResponseBase<string>
                {
                    Success = false,
                    Message = ex.Message,
                    StatusCode = 500
                };
            }
        }

        public async Task<ResponseBase<LoginResponse>> RefreshTokenAsync()
        {
            try
            {
                var response = await _httpClient.PostAsync("auth/refresh", null);
                var result = await response.Content.ReadFromJsonAsync<ResponseBase<LoginResponse>>();
                if (result?.Success == true && result.Data?.AccessToken != null)
                {
                    await ((CustomAuthStateProvider)_authStateProvider).MarkUserAsAuthenticated(result.Data.AccessToken);
                    _logger.LogInformation("User logged in successfully");
                }
                return result ?? new ResponseBase<LoginResponse>
                {
                    Success = false,
                    Message = "Fail to refresh token",
                    StatusCode = (int)response.StatusCode
                };
            }
            catch (Exception ex)
            {
                return new ResponseBase<LoginResponse>
                {
                    Success = false,
                    Message = ex.Message,
                    StatusCode = 500
                };
            }
        }

        public async Task<ResponseBase<bool>> RevokeAsync()
        {
            try
            {
                var response = await _httpClient.PostAsync("auth/revoke", null);
                var result = await response.Content.ReadFromJsonAsync<ResponseBase<bool>>();
                return result ?? new ResponseBase<bool>
                {
                    Success = false,
                    Message = "Error during logout",
                    StatusCode = (int)response.StatusCode
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return new ResponseBase<bool>
                {
                    Success = false,
                    Message = "Error during logout",
                    StatusCode = 500
                };
            }
            finally
            {
                await ((CustomAuthStateProvider)_authStateProvider).MarkUserAsLoggedOut();
            }
        }
    }
}
