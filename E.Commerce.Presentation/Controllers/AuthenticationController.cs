using E.Commerce.Services.Abstraction;
using E.Commerce.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;

namespace E.Commerce.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ApiBaseController
    {
        #region Fields

        private readonly IAuthenticationService _authenticationService;

        #endregion

        #region Get All Users

        [Authorize]
        [HttpGet("Users")]
        public async Task<ActionResult<IEnumerable<UserInfoDTO>>> GetAllUsers()
        {
            var result = await _authenticationService.GetAllUsersAsync();
            return HandleResult(result);
        }

        #endregion

        #region Delete User
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpDelete("Users")]
        public async Task<IActionResult> DeleteUser([FromQuery] string email)
        {
            var result = await _authenticationService.DeleteUserByEmailAsync(email);

            if (result.IsSuccess)
                return Ok(new { message = "User Deleted Successfully" });

            return HandleResult(result);
        }

        #endregion

        #region Constructor

        public AuthenticationController(
            IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        #endregion

        #region Login

        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<ActionResult<UserDTO>> Login(
            LoginDTO loginDTO)
        {
            var result =
                await _authenticationService.LoignAsync(loginDTO);

            return HandleResult(result);
        }

        #endregion

        #region Register

        [HttpPost("Register")]
        [AllowAnonymous]
        public async Task<ActionResult<UserDTO>> Register(
            RegisterDTO registerDTO)
        {
            var result =
                await _authenticationService.RegisterAsync(registerDTO);

            return HandleResult(result);
        }

        #endregion

        #region Email Validation

        [HttpGet("emailExists")]
        [AllowAnonymous]
        public async Task<IActionResult> CheckEmail(string email)
        {
            var exists = await _authenticationService.CheckEmailAsync(email);

            if (exists)
                return Ok(new { message = "Email already exists" });

            return Ok(new { message = "Email is available" });
        }

        #endregion

        #region Current User

        [Authorize]
        [HttpGet("CurrentUser")]
        public async Task<ActionResult<UserDTO>> GetCurrentUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var result = await _authenticationService.GetUserByEmailAsync(email!);
            return HandleResult(result);
        }

        #endregion
    }
}
