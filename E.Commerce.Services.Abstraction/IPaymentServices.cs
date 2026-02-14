using E.Commerce.Shared.DTOs.BaasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services.Abstraction
{
    public interface IPaymentServices
    {
        Task<BasketDTO> CreateOrUpdatePaymentIntent(string basketId);
    }
}
