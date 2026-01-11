using E.Commerce.Domain.Entities.OrderModule;
using E.Commerce.Shared.CommonResult;
using E.Commerce.Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services.Abstraction
{
    public interface IOrderService
    {
        // Create Order
        // OrderDTO , Email => OrderToReturnDTO

       Task<Result<OrderToReturnDTO>> CreateOrderAsync(OrderDTO orderDTO, string email);

        Task<IReadOnlyList<OrderToReturnDTO>> GetOrdersForUserAsync(string email);


        Task<Result<OrderToReturnDTO>> GetOrderByIdAsync(int orderId, string email);

        Task<Result<IReadOnlyList<DeliveryMethod>>> GetDeliveryMethodsAsync();


    }
}
