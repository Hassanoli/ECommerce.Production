using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Shared.DTOs.IdentityDTOs
{
    public record LoginDTO([EmailAddress] string Email, string Password);


}
