using E.Commerce.Domain.Entities.OrderModule;
using E.Commerce.Services.Abstraction;
using E.Commerce.Shared.DTOs.OrderDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E.Commerce.Presentation.Controllers
{
    [Authorize]
    public class OrdersController : ApiBaseController
    {
        #region Fields

        private readonly IOrderService orderService;

        #endregion

        #region Constructor

        public OrdersController(IOrderService orderService)
        {
            this.orderService = orderService;
        }

        #endregion

        #region Create Order

        [HttpPost]
        public async Task<ActionResult<OrderToReturnDTO>> CreateOrder(OrderDTO orderDTO)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (email is null)
                return Unauthorized();

            var result = await orderService.CreateOrderAsync(orderDTO, email);

            return HandleResult(result);
        }

        #endregion

        #region Get Orders For User

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDTO>>> GetOrdersForUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (email is null)
                return Unauthorized();

            var orders = await orderService.GetOrdersForUserAsync(email);

            return Ok(orders);
        }

        #endregion

        #region Get Order By Id

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderToReturnDTO>> GetOrderById(int id)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            if (email is null)
                return Unauthorized();

            var result = await orderService.GetOrderByIdAsync(id, email);

            return HandleResult(result);
        }

        #endregion

        #region Get Delivery Methods

        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethod>>> GetDeliveryMethods()
        {
            var deliveryMethods = await orderService.GetDeliveryMethodsAsync();

            return Ok(deliveryMethods);
        }

        #endregion
    }
}
