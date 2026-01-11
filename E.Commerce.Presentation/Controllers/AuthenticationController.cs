using E.Commerce.Services.Abstraction;
using E.Commerce.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        public async Task<ActionResult<bool>> CheckEmail(
            string email)
        {
            var result =
                await _authenticationService.CheckEmailAsync(email);

            return Ok(result);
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
