using E.Commerce.Shared.CommonResult;
using E.Commerce.Shared.DTOs.IdentityDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services.Abstraction
{
    public interface IAuthenticationService
    {
        // Login
        // email , Password => Token , DisplayName , Email
        Task<Result<UserDTO>> LoignAsync(LoginDTO loginDTO);

        // Register
        //Email,Password , UserName , DisplayName ,PhoneNumber  => Token , DisplayName , Email
        Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO);

        Task<bool> CheckEmailAsync(string Email);

        Task<Result<UserDTO>> GetUserByEmailAsync(string Email);

        Task<Result<IEnumerable<UserInfoDTO>>> GetAllUsersAsync();

        Task<Result> DeleteUserByEmailAsync(string email);
    }
}
