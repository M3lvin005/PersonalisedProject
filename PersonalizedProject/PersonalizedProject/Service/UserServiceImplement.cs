 using PersonalizedProject.Domain.Contracts;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PersonalizedProject.Domain.Entity;
using System.Security.Cryptography;
using System.Text;

namespace PersonalizedProject.Service
{
    public class UserServiceImplement : IUserServices
        {
            private readonly ITokenService _tokenService;
            private readonly ICurrentUserService _currentUserService;
            private readonly UserManager<ApplicationUser> _userManager;
            private readonly IMapper _mapper;
            private readonly ILogger<UserServiceImplement> _logger;

            public UserServiceImplement(
                ITokenService tokenService,
                ICurrentUserService currentUserService,
                UserManager<ApplicationUser> userManager,
                IMapper mapper,
                ILogger<UserServiceImplement> logger)
            {
                _tokenService = tokenService;
                _currentUserService = currentUserService;
                _userManager = userManager;
                _mapper = mapper;
                _logger = logger;
            }

            public async Task<UserResponse> RegisterAsync(UserRegisterRequest request)
            {
                _logger.LogInformation("Registering user with email: {Email}", request.Email);

                var existingUser = await _userManager.FindByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    _logger.LogError("Email {Email} already exists", request.Email);
                    throw new ArgumentException($"Email {request.Email} already exists");
                }

                var newUser = _mapper.Map<ApplicationUser>(request);

                newUser.UserName = GenerateUserName(request.FirstName, request.LastName);

                var result = await _userManager.CreateAsync(newUser, request.Password);

                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError("Failed to create new user: {Errors}", errors);
                    throw new Exception($"Failed to create new user: {errors}");
                }

                _logger.LogInformation("User created successfully with Id: {UserId}", newUser.Id);

                await _tokenService.GenerateToken(newUser);
                newUser.CreatedAt = DateTime.Now;
                newUser.UpdatedAt = DateTime.Now;
                return _mapper.Map<UserResponse>(newUser);
            }

            private string GenerateUserName(string firstName, string lastName)
            {
                var baseUsername = $"{firstName}{lastName}".ToLower();
                var username = baseUsername;
                var count = 1;

                while (_userManager.Users.Any(u => u.UserName == username))
                {
                    username = $"{baseUsername}{count}";
                    count++;
                }

                return username;
            }

            public async Task<UserResponse> LoginAsync(UserLoginRequest request)
            {
                if (request == null)
                {
                    _logger.LogError("Login request is null");
                    throw new ArgumentException(nameof(request));
                }

                var user = await _userManager.FindByEmailAsync(request.Email);
                if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
                {
                    _logger.LogError("Invalid login attempt for {Email}", request.Email);
                    throw new UnauthorizedAccessException("Incorrect username or password");
                }

                var token = await _tokenService.GenerateToken(user);
                var refreshToken = _tokenService.GenerateRefreshToken();

                using var sha256 = SHA256.Create();
                var refreshTokenHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(refreshToken));
                user.RefreshToken = Convert.ToBase64String(refreshTokenHash);
                user.RefreshTokenExpiryTime = DateTime.Now.AddDays(1);
                user.CreatedAt = DateTime.Now;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError("Failed to update user during login: {Errors}", errors);
                    throw new Exception($"Failed to update user: {errors}");
                }

                var userResponse = _mapper.Map<UserResponse>(user);
                userResponse.AccesssToken = token;
                userResponse.RefreshToken = refreshToken;

                return userResponse;
            }

            public async Task<CurrentUserResponse> GetCurrentUserAsync()
            {
                var user = await _userManager.FindByIdAsync(_currentUserService.GetUserId());
                if (user == null)
                {
                    _logger.LogError("Current user not found");
                    throw new KeyNotFoundException("User not found");
                }

                return _mapper.Map<CurrentUserResponse>(user);
            }

            public async Task<CurrentUserResponse> RefreshTokenAsync(RefreshTokenRequest request)
            {
                _logger.LogInformation("Refreshing access token");

                using var sha256 = SHA256.Create();
                var refreshTokenHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(request.RefreshToken));
                var hashedRefreshToken = Convert.ToBase64String(refreshTokenHash);

                var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == hashedRefreshToken);
                if (user == null)
                {
                    _logger.LogError("Invalid refresh token");
                    throw new UnauthorizedAccessException("Invalid refresh token");
                }

                if (user.RefreshTokenExpiryTime < DateTime.Now)
                {
                    _logger.LogError("Refresh token expired for user {UserId}", user.Id);
                    throw new UnauthorizedAccessException("Refresh token expired");
                }

                var newAccessToken = await _tokenService.GenerateToken(user);
                _logger.LogInformation("New access token generated for user {UserId}", user.Id);

                var currentUserResponse = _mapper.Map<CurrentUserResponse>(user);
                currentUserResponse.AccessToken = newAccessToken;
                return currentUserResponse;
            }

            public async Task<RevokeRefreshTokenRequest> RevokeRefreshToken(RefreshTokenRequest request)
            {
                _logger.LogInformation("Revoking refresh token");

                try
                {
                    using var sha256 = SHA256.Create();
                    var refreshTokenHash = sha256.ComputeHash(Encoding.UTF8.GetBytes(request.RefreshToken));
                    var hashedRefreshToken = Convert.ToBase64String(refreshTokenHash);

                    var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == hashedRefreshToken);
                    if (user == null)
                    {
                        _logger.LogError("Invalid refresh token on revoke");
                        throw new UnauthorizedAccessException("Invalid refresh token");
                    }

                    if (user.RefreshTokenExpiryTime < DateTime.Now)
                    {
                        _logger.LogError("Refresh token expired for revoke, user {UserId}", user.Id);
                        throw new UnauthorizedAccessException("Refresh token expired");
                    }

                    user.RefreshToken = null;
                    user.RefreshTokenExpiryTime = null;

                    var result = await _userManager.UpdateAsync(user);
                    if (!result.Succeeded)
                    {
                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                        _logger.LogError("Failed to revoke refresh token for user {UserId}: {Errors}", user.Id, errors);
                        return new RevokeRefreshTokenRequest { Message = "Failed to revoke refresh token" };
                    }

                    _logger.LogInformation("Refresh token revoked for user {UserId}", user.Id);
                    return new RevokeRefreshTokenRequest { Message = "Refresh token revoked successfully" };
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception while revoking refresh token");
                    throw;
                }
            }

            public async Task<UserResponse> GetByIdAsync(string id)
            {
                _logger.LogInformation("Fetching user by Id {UserId}", id);

                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    _logger.LogError("User not found by Id {UserId}", id);
                    throw new KeyNotFoundException($"User with Id {id} not found");
                }

                return _mapper.Map<UserResponse>(user);
            }

            public async Task<UserResponse> UpdateAsync(string id, UpdateUserRequest request)
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    _logger.LogError("User not found for update, Id {UserId}", id);
                    throw new KeyNotFoundException("User not found");
                }

                user.UpdatedAt = DateTime.Now;
                user.FirstName = request.FirstName;
                user.LastName = request.LastName;
                user.Email = request.Email;
                user.Gender = request.Gender;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError("Failed to update user {UserId}: {Errors}", id, errors);
                    throw new Exception($"Failed to update user: {errors}");
                }
                return _mapper.Map<UserResponse>(user);
            }

            public async Task DeleteAsync(string id)
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    _logger.LogError("User not found for deletion, Id {UserId}", id);
                    throw new KeyNotFoundException("User not found");
                }

                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError("Failed to delete user {UserId}: {Errors}", id, errors);
                    throw new Exception($"Failed to delete user: {errors}");
                }

                _logger.LogInformation("User {UserId} deleted successfully", id);
            }

            public async Task<string> ResetPasswordTokenAsync(string email)
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    _logger.LogError("Email is null or empty");
                    throw new Exception("Email cannot be empty.");
                }
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    _logger.LogError("User not found for update, Id {email}", email);
                    throw new KeyNotFoundException("User not found");
                }
                
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                return token;

            }

            public async Task<IdentityResult> ResetPasswordAsync(string email, string token, string newPassword)
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    _logger.LogError("Email is null or empty");
                    throw new Exception("Invalid input");
                }

                if (string.IsNullOrWhiteSpace(token))
                {
                    _logger.LogError("Token is null or empty");
                    throw new Exception("Token is null or empty");
                }

                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    _logger.LogError("Newpassword is null or empty");
                    throw new Exception("newpassword is null or empty");
                }

                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    _logger.LogError("User not found for email {email}", email);
                    throw new KeyNotFoundException("User not found");
                }
                var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
                return result;
            }

            public async Task<IdentityResult> ChangePasswordasync(ChangePasswordrequest request)
            {
                if (string.IsNullOrWhiteSpace(request.UserId))
                {
                    _logger.LogError("userid field is null or empty");
                    throw new Exception("userId field is null or empty");
                }
                if (string.IsNullOrWhiteSpace(request.CurrentPassword))
                {
                    _logger.LogError("curretpassword is null or empty");
                    throw new Exception("currentpassword is null or empty");
                }
                if (string.IsNullOrWhiteSpace(request.NewPassword))
                {
                    _logger.LogError("newpassword is null or empty");
                    throw new Exception("newpassword is null or empty");
                }

                var user = await _userManager.FindByIdAsync(request.UserId);
                if (user == null)
                {
                    _logger.LogError("User not found for update, Id {UserId}", request.UserId);
                    throw new KeyNotFoundException("User not found");
                }

                var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);


                return result;

            }
        }
    }

