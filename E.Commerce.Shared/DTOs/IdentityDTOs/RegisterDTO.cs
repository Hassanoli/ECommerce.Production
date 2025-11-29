using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Shared.DTOs.IdentityDTOs
{
    public record RegisterDTO(string Email, string DisplayName, string UserName, string Password, [Phone] string PhoneNumber);
}
