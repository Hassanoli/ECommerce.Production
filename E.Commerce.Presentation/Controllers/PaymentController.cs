using E.Commerce.Domain.Contracts;
using E.Commerce.Services.Abstraction;
using E.Commerce.Shared.DTOs.BaasketDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E.Commerce.WebApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentServices _paymentServices;
        private readonly IBasketRepository _basketRepository;

        public PaymentController(
            IPaymentServices paymentServices,
            IBasketRepository basketRepository)
        {
            _paymentServices = paymentServices;
            _basketRepository = basketRepository;
        }

        // 1️⃣ Create / Update PaymentIntent
        [HttpPost("{basketId}")]
        public async Task<ActionResult<BasketDTO>> CreateOrUpdatePaymentIntent(string basketId)
        {
            var basket = await _paymentServices.CreateOrUpdatePaymentIntent(basketId);
            return Ok(basket);
        }

        // 2️⃣ Get Payment Info
        [HttpGet("{basketId}")]
        public async Task<IActionResult> GetPaymentInfo(string basketId)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId);
            if (basket == null)
                return NotFound();

            return Ok(new
            {
                basket.Id,
                basket.PaymnetIntentId,
                basket.clientSecert,
                basket.ShippingPrice
            });
        }

        // 3️⃣ Check If Payment Exists
        [HttpGet("exists/{basketId}")]
        public async Task<IActionResult> PaymentExists(string basketId)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId);
            if (basket == null)
                return NotFound();

            return Ok(new
            {
                hasPaymentIntent = !string.IsNullOrEmpty(basket.PaymnetIntentId)
            });
        }
    }
}
