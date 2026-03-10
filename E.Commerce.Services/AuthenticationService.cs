using E.Commerce.Domain.Entities.IdentityModule;
using E.Commerce.Services.Abstraction;
using E.Commerce.Shared.CommonResult;
using E.Commerce.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace E.Commerce.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        #region Fields

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        #endregion

        #region Constructor

        public AuthenticationService(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        #endregion

        #region Email Operations

        public async Task<bool> CheckEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user != null;
        }

        #endregion

        #region User Retrieval

        public async Task<Result<UserDTO>> GetUserByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Error.NotFound("User.NotFound",$"No User With Email {email} was Found");
            return new UserDTO (user.Email!, user.DisplayName, await CreateTokenAsync(user));
        }

        public async Task<Result<IEnumerable<UserInfoDTO>>> GetAllUsersAsync()
        {
            var users = await _userManager.Users
                .Select(u => new UserInfoDTO(
                    u.Email!,
                    u.DisplayName,
                    u.UserName!,
                    u.PhoneNumber))
                .ToListAsync();

            return users;
        }

        public async Task<Result> DeleteUserByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Result.Fail(
                    Error.NotFound("User.NotFound", $"No User With Email {email} was Found")
                );

            var identityResult = await _userManager.DeleteAsync(user);

            if (!identityResult.Succeeded)
            {
                var errors = identityResult.Errors
                    .Select(e => Error.Validation(e.Code, e.Description))
                    .ToList();

                return Result.Fail(errors);
            }

            return Result.Ok();
        }

        #endregion

        #region Login

        public async Task<Result<UserDTO>> LoignAsync(LoginDTO loginDTO)
        {
            var user = await _userManager.FindByEmailAsync(loginDTO.Email);

            if (user is null)
                return Error.InvalidCredentials("User.InvalidCrendentials");

            var isPasswordValid =
                await _userManager.CheckPasswordAsync(user, loginDTO.Password);

            if (!isPasswordValid)
                return Error.InvalidCredentials("User.InvalidCrendentials");

            var token = await CreateTokenAsync(user);

            return new UserDTO(
                user.Email!,
                user.DisplayName,
                token
            );
        }

        #endregion

        #region Registration

        public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO)
        {
            var user = new ApplicationUser
            {
                Email = registerDTO.Email,
                DisplayName = registerDTO.DisplayName,
                PhoneNumber = registerDTO.PhoneNumber,
                UserName = registerDTO.UserName
            };

            var identityResult =
                await _userManager.CreateAsync(user, registerDTO.Password);

            if (!identityResult.Succeeded)
            {
                return identityResult.Errors
                    .Select(e => Error.Validation(e.Code, e.Description))
                    .ToList();
            }

            var token = await CreateTokenAsync(user);

            return new UserDTO(
                user.Email!,
                user.DisplayName,
                token
            );
        }

        #endregion

        #region JWT Token

        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            #region Claims

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Name, user.UserName!)
            };

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            #endregion

            #region Signing Credentials

            var securityKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        _configuration["JWTOptions:SecuirtyKey"]!
                    ));

            var signingCredentials =
                new SigningCredentials(
                    securityKey,
                    SecurityAlgorithms.HmacSha256
                );

            #endregion

            #region Token Creation

            var token = new JwtSecurityToken(
                issuer: _configuration["JWTOptions:Issuer"],
                audience: _configuration["JWTOptions:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: signingCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);

            #endregion
        }

        #endregion
    }
}
