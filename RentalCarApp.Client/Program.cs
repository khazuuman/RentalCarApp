using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RentalCarApp.Client;
using RentalCarApp.Client.Authentications;
using RentalCarApp.Client.Interfaces;
using RentalCarApp.Client.Services;
using RentalCarApp.Client.ViewModels;
using Toolbelt.Blazor.Extensions.DependencyInjection;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddBlazoredLocalStorage();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddHttpClientInterceptor();
builder.Services.AddScoped<HttpInterceptorService>();

builder.Services.AddScoped(sp =>
{
    var cookieHandler = sp.GetRequiredService<CookieHandler>();
    var httpClient = new HttpClient(cookieHandler)
    {
        BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7048/api/")
    };
    httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
    return httpClient.EnableIntercept(sp);
});

// Register services
builder.Services.AddScoped<IAuthService, AuthService>();

// Register Authentication
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(provider =>
    provider.GetRequiredService<CustomAuthStateProvider>());
builder.Services.AddAuthorizationCore();

builder.Services.AddTransient<CookieHandler>();

builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<AuthViewModel>();

await builder.Build().RunAsync();
