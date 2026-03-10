using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Shared.DTOs.IdentityDTOs
{
    public record UserInfoDTO(
        string Email,
        string DisplayName,
        string UserName,
        string? PhoneNumber);
}
