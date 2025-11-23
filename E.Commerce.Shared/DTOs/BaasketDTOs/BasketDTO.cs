using E.Commerce.Shared.DTOs.BasketDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Shared.DTOs.BaasketDTOs
{
  public record BasketDTO(string Id , ICollection<BasketItemDTO> Items);
}
