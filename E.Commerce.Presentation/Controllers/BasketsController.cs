using E.Commerce.Services.Abstraction;
using E.Commerce.Shared.DTOs.BaasketDTOs;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Presentation.Controllers
{
    public class BasketsController : ApiBaseController
    {
        private readonly IBasketService _basketService;

        public BasketsController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        // Get : BaseUrl/api/basket?id
        [HttpGet]
        public async Task<ActionResult<BasketDTO>> GetBasket(string id)
        {
            var Basket = await _basketService.GetBasketAsync(id);
            return Ok(Basket);
        }
        // Get : BaseUrl/api/Baskets
        [HttpPost]
        public async Task<ActionResult<object>> CreateOrUpdateBasket(BasketDTO basket)
        {
            BasketDTO? existing = null;
            try
            {
                existing = await _basketService.GetBasketAsync(basket.Id);
            }
            catch
            {
                existing = null;
            }

            var resultBasket = await _basketService.CreateOrUpdateBasketAsync(basket);
            var isNew = existing is null;

            return Ok(new
            {
                isNew,
                basket = resultBasket
            });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBasket(string id)
        {
            var result = await _basketService.DeleteBasketAsync(id);

            if (result)
                return Ok(new { message = "Basket deleted successfully" });

            return NotFound(new { message = "Failed to delete basket or basket not found" });
        }
    }
}
