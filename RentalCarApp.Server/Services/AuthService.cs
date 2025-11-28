using Azure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RentalCarApp.Server.Data;
using RentalCarApp.Server.Entities;
using RentalCarApp.Server.Exceptions;
using RentalCarApp.Server.Interfaces;
using RentalCarApp.Server.Models.Enums;
using RentalCarApp.Server.Utils;
using Shared.Models;
using Shared.Models.Request;
using Shared.Models.Requests;
using Shared.Models.Response;
using Shared.Models.Responses;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace RentalCarApp.Server.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly int _accessTokenExpiryMinutes;
        private readonly int _refreshTokenExpiryDays;
        private const string RefreshTokenCookieName = "refreshToken";

        private readonly DataHandle dataHandle;
        public AuthService(
            AppDbContext context,
            IConfiguration configuration,
            ILogger<AuthService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;

            _accessTokenExpiryMinutes = int.Parse(_configuration["Jwt:AccessTokenExpiryMinutes"] ?? "15");
            _refreshTokenExpiryDays = int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"] ?? "7");
            dataHandle = new DataHandle();
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.UserProfiles)
                .FirstOrDefaultAsync(u => u.username == request.Username && u.status == UserStatus.Active);

            if (user == null || !VerifyPassword(request.Password, user.password_hash))
            {
                throw new AuthenticationException("Invalid username or password");
            }
            try
            {
                var accessToken = GenerateAccessToken(user);
                var refreshToken = await GenerateRefreshTokenAsync(user.Id);

                SetRefreshTokenCookie(refreshToken.token, refreshToken.expires_at);

                _logger.LogInformation("User {Username} logged in successfully", user.username);

                return new LoginResponse
                {
                    AccessToken = accessToken,
                    User = new UserInfo
                    {
                        Id = user.Id,
                        Username = user.username,
                        Email = user.email,
                        FullName = user.UserProfiles.full_name,
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user {Username}", request.Username);
                throw new AuthenticationException("Error during login");
            }
        }

        public async Task<string> RegisterAsync(RegisterRequest request)
        {
            bool IsValidateException = false;
            List<ErrorResponse> errors = new List<ErrorResponse>();
            if (await _context.Users.AnyAsync(u => u.username == request.Username))
            {
                IsValidateException = true;
                errors.Add(new ErrorResponse()
                {
                    ErrorCode = ErrorCodes.USERNAME_EXISTED,
                    Message = "Username has been existed!"
                });
            }

            if (await _context.Users.AnyAsync(u => u.email == request.Email))
            {
                IsValidateException = true;
                errors.Add(new ErrorResponse()
                {
                    ErrorCode = ErrorCodes.EMAIL_EXISTED,
                    Message = "Email has been assigned!"
                });
            }

            if (IsValidateException)
            {
                throw new ValidationException("Validation failed!", errors);
            }
            try
            {
                var user = new Users
                {
                    username = request.Username,
                    email = request.Email,
                    password_hash = HashPassword(request.Password),
                    role = (UserRole)request.Role,
                    created_at = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return "Register successful!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for username {Username}", request.Username);
                throw new UnknownException("An error occurred during registration");
            }
        }

        public async Task<LoginResponse> RefreshTokenAsync()
        {
            string? token = GetRefreshTokenFromCookie();

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ValidationException("Refresh token not found in cookie");
            }

            var refreshToken = await _context.RefreshTokens
                .Include(rt => rt.user)
                .Include(u => u.user.UserProfiles)
                .FirstOrDefaultAsync(rt => rt.token == GetRefreshTokenFromCookie());

            if (refreshToken == null)
            {
                throw new ValidationException("Refresh token not existed!");
            }

            if (!refreshToken.is_active)
            {
                throw new ValidationException("Refresh token expired!");
            }
            try
            {
                var newAccessToken = GenerateAccessToken(refreshToken.user);
                var newRefreshToken = await GenerateRefreshTokenAsync(refreshToken.user_id);

                refreshToken.is_revoked = true;
                refreshToken.revoked_at = DateTime.UtcNow;
                refreshToken.replace_by_token = newRefreshToken.token;

                await _context.SaveChangesAsync();

                SetRefreshTokenCookie(newRefreshToken.token, newRefreshToken.expires_at);
                _logger.LogInformation("Tokens refreshed for user {Username}", refreshToken.user.username);

                return new LoginResponse
                {
                    AccessToken = newAccessToken,
                    User = new UserInfo
                    {
                        Id = refreshToken.user.Id,
                        Username = refreshToken.user.username,
                        Email = refreshToken.user.email,
                        FullName = refreshToken.user.UserProfiles.full_name
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token refresh");
                throw new UnknownException("Error during token refresh");
            }
        }

        private async Task<RefreshTokens> GenerateRefreshTokenAsync(int userId)
        {
            var refreshToken = new RefreshTokens
            {
                user_id = userId,
                token = GenerateSecureRandomToken(),
                created_at = DateTime.UtcNow,
                expires_at = DateTime.UtcNow.AddDays(_refreshTokenExpiryDays),
                is_revoked = false
            };

            _context.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();
            return refreshToken;
        }

        private string GenerateSecureRandomToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        private string GenerateAccessToken(Users user)
        {
            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.username),
            new Claim(ClaimTypes.Email, user.email),
            new Claim("FullName", user.UserProfiles.full_name),
            new Claim(ClaimTypes.Role, user.role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_accessTokenExpiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        //Logout
        public async Task<bool> RevokeTokenAsync()
        {
            var token = GetRefreshTokenFromCookie();

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ValidationException("No refresh token found in cookie");
            }

            try
            {
                var refreshToken = await _context.RefreshTokens
                    .FirstOrDefaultAsync(rt => rt.token == token);

                if (refreshToken == null || !refreshToken.is_active)
                {
                    return false;
                }

                refreshToken.is_revoked = true;
                refreshToken.revoked_at = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                DeleteRefreshTokenCookie();

                _logger.LogInformation("Refresh token revoked for user {UserId}", refreshToken.user_id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error revoking token");
                return false;
            }
        }

        private string HashPassword(string password)
        {
            using var hmac = new HMACSHA512();
            var salt = hmac.Key;
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

            var hashBytes = new byte[salt.Length + hash.Length];
            Array.Copy(salt, 0, hashBytes, 0, salt.Length);
            Array.Copy(hash, 0, hashBytes, salt.Length, hash.Length);

            return Convert.ToBase64String(hashBytes);
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            var hashBytes = Convert.FromBase64String(storedHash);

            var salt = new byte[128];
            Array.Copy(hashBytes, 0, salt, 0, 128);

            using var hmac = new HMACSHA512(salt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

            for (int i = 0; i < computedHash.Length; i++)
            {
                if (hashBytes[i + 128] != computedHash[i])
                    return false;
            }

            return true;
        }

        public async Task<UserProfileResponse?> GetUserByUsername(ClaimsPrincipal userPrincipal)
        {
            var username = userPrincipal.Identity?.Name;
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ValidationException("Invalid token or username missing in the token");
            }
            var user = await _context.Users
                .Include(u => u.UserProfiles)
                .FirstOrDefaultAsync(u => u.username == username) ?? throw new NotFoundException("Cannot find user");
            var response = new UserProfileResponse();
            dataHandle.MapProperties(user, response);
            if (user.UserProfiles != null) dataHandle.MapProperties(user.UserProfiles, response);
            if (response == null) throw new UnknownException("Error mapping object");
            return response;
        }

        #region Refresh Cookie

        private void SetRefreshTokenCookie(string token, DateTime expires)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = expires
            };

            _httpContextAccessor.HttpContext?.Response.Cookies.Append(
                RefreshTokenCookieName,
                token,
                cookieOptions
            );
        }

        private string? GetRefreshTokenFromCookie()
        {
            if (_httpContextAccessor.HttpContext?.Request.Cookies
                    .TryGetValue(RefreshTokenCookieName, out var token) == true)
            {
                return token;
            }

            return null;
        }


        private void DeleteRefreshTokenCookie()
        {
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete(RefreshTokenCookieName);
        }

        #endregion
    }
}
