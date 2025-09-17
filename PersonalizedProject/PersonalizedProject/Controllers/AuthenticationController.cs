using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalizedProject.Domain.Contracts;
using PersonalizedProject.Service;

namespace PersonalizedProject.Controllers
{

    [Route("api/")]

    public class AuthenticationController : ControllerBase
    {
        private readonly IUserServices _userServices;

        public AuthenticationController(IUserServices userServices)
        {
            _userServices = userServices;
        }

        [HttpPost("Register")]
        [AllowAnonymous]

        public async Task<IActionResult> Register([FromBody] UserRegisterRequest request)
        {
            var response = await _userServices.RegisterAsync(request);
            return Ok(response);
        }

        [HttpPost("Login")]
        [AllowAnonymous]

        public async Task<IActionResult> Login([FromBody] UserLoginRequest request)
        {
            var response = await _userServices.LoginAsync(request);
            return Ok(response);
        }
        

        [HttpPost("reset-passwordtoken")]
        [AllowAnonymous]

        public async Task<IActionResult> ResetPasswordToken(string email)
        {
            var response = await _userServices.ResetPasswordTokenAsync(email);
            return Ok(response);
        }


        [HttpPost("reset-password")]
        [AllowAnonymous]

        public async Task<IActionResult> ResetPassword(string email, string resetToken, string newPassword)
        {
            var response = await _userServices.ResetPasswordAsync(email, resetToken, newPassword);
            return Ok(response);
        }

        [HttpPost("change-password")]
        [AllowAnonymous]

        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordrequest request)
        {
            var response = await _userServices.ChangePasswordasync(request);
            return Ok(response);
        }

        [HttpGet("user/{id}")]
        [Authorize]

        public async Task<IActionResult> GetById(string id)
        {
            var response = await _userServices.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpPost("refresh-token")]
        [Authorize]

        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var response = await _userServices.RefreshTokenAsync(request);
            return Ok(response);
        }

        [HttpDelete("revoke-refresh-token")]
        [Authorize]

        public async Task<IActionResult> RevokeRefreshToken([FromBody] RefreshTokenRequest request)
        {
            var response = await _userServices.RevokeRefreshToken(request);
            if (response != null && response.Message == "Refresh token revoked successfully")
            {
                return Ok(response);
            }
            return BadRequest(response);
        }


        [HttpGet("current-user")]
        [Authorize]

        public async Task<IActionResult> GetCurrentUser()
        {
            var response = await _userServices.GetCurrentUserAsync();
            return Ok(response);
        }

        [HttpPut("user/{id}")]
        [Authorize]

        public async Task<IActionResult> Update(string id, [FromBody] UpdateUserRequest request)
        {
            var response = await _userServices.UpdateAsync(id, request);
            return Ok(response);
        }
    }

}
