using Microsoft.AspNetCore.Identity;
using PersonalizedProject.Domain.Contracts;

namespace PersonalizedProject.Service
{
    public interface IUserServices
    {
        Task<UserResponse> RegisterAsync(UserRegisterRequest request);
        Task<CurrentUserResponse> GetCurrentUserAsync();
        Task<UserResponse> GetByIdAsync(string id);
        Task<string> ResetPasswordTokenAsync(string email);
        Task<IdentityResult> ResetPasswordAsync(string email, string resetToken, string newPassword);
        Task<IdentityResult> ChangePasswordasync(ChangePasswordrequest request);
        Task<UserResponse> UpdateAsync(string id, UpdateUserRequest request);
        Task DeleteAsync(string id);
        Task<RevokeRefreshTokenRequest> RevokeRefreshToken(RefreshTokenRequest refreshTokenRemoveRequest);
        Task<CurrentUserResponse> RefreshTokenAsync(RefreshTokenRequest request);
        Task<UserResponse> LoginAsync(UserLoginRequest request);
    }


}
