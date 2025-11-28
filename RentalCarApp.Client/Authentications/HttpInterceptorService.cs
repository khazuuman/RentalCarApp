using RentalCarApp.Client.Interfaces;
using Toolbelt.Blazor;

namespace RentalCarApp.Client.Authentications
{
    public class HttpInterceptorService
    {
        private readonly HttpClientInterceptor _interceptor;
        private readonly IAuthService _authService;
        private readonly ILogger<HttpInterceptorService> _logger;
        private readonly CustomAuthStateProvider _customAuthStateProvider;

        public HttpInterceptorService(
            HttpClientInterceptor interceptor,
            IAuthService authService,
            ILogger<HttpInterceptorService> logger,
            CustomAuthStateProvider customAuthStateProvider)
        {
            _interceptor = interceptor;
            _authService = authService;
            _logger = logger;
            _customAuthStateProvider = customAuthStateProvider;
        }

        public void RegisterEvent() =>
            _interceptor.BeforeSendAsync += InterceptBeforeHttpAsync;

        public void DisposeEvent() =>
            _interceptor.BeforeSendAsync -= InterceptBeforeHttpAsync;

        private async Task InterceptBeforeHttpAsync(
            object sender,
            HttpClientInterceptorEventArgs e)
        {
            var absPath = e.Request.RequestUri?.AbsolutePath ?? "";

            if (absPath.Contains("auth/login") ||
                absPath.Contains("auth/register") ||
                absPath.Contains("auth/refresh"))
            {
                return;
            }

            if (!e.Request.Headers.Contains("Authorization"))
            {
                return;
            }

            try
            {
                var isExpired = await _customAuthStateProvider.IsAccessTokenExpiredOrNearExpiredAsync();
                if (isExpired)
                {
                    var result = await _authService.RefreshTokenAsync();

                    if (result.Success && result.Data?.AccessToken != null)
                    {
                        e.Request.Headers.Remove("Authorization");
                        e.Request.Headers.Add("Authorization", $"Bearer {result.Data.AccessToken}");
                    }
                }              
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error intercepting HTTP request");
            }
        }
    }
}
