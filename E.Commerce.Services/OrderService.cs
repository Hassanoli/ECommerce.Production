using AutoMapper;
using E.Commerce.Domain.Contracts;
using E.Commerce.Domain.Entities.OrderModule;
using E.Commerce.Domain.Entities.ProductModule;
using E.Commerce.Services.Abstraction;
using E.Commerce.Services.Specifications;
using E.Commerce.Shared.CommonResult;
using E.Commerce.Shared.DTOs.OrderDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace E.Commerce.Services
{
    public class OrderService : IOrderService
    {
        #region Fields

        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IBasketRepository basketRepository;

        #endregion

        #region Constructor

        public OrderService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IBasketRepository basketRepository)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.basketRepository = basketRepository;
        }

        #endregion

        #region Create Order

        public async Task<Result<OrderToReturnDTO>> CreateOrderAsync(
            OrderDTO orderDTO,
            string email)
        {
            var orderAddress = mapper.Map<OrderAddress>(orderDTO.Address);

            var basket = await basketRepository.GetBasketAsync(orderDTO.BasketId);
            if (basket == null)
                return Error.NotFound(
                    "Basket.NotFound",
                    $"Basket With Id {orderDTO.BasketId} Is Not Found");

            var paymentIntentId = basket.PaymnetIntentId ?? Guid.NewGuid().ToString();

            var orderRepo = unitOfWork.GetRepository<Order, int>();

            if (!string.IsNullOrEmpty(basket.PaymnetIntentId))
            {
                var spec = new OrderWithPaymentIntentIdSpecifications(basket.PaymnetIntentId);
                var existingOrder = await orderRepo.GetByIdAsync(spec);
                if (existingOrder is not null)
                    orderRepo.Remove(existingOrder);
            }


            List<OrderItem> orderItems = new();

            foreach (var item in basket.Items)
            {
                var product = await unitOfWork
                    .GetRepository<Product, int>()
                    .GetByIdAsync(item.Id);

                if (product == null)
                    return Error.NotFound(
                        "Product.NotFound",
                        $"Product With Id {item.Id} Is Not Found");

                orderItems.Add(CreateOrderItem(item, product));
            }

            var deliveryMethod = await unitOfWork
                .GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(orderDTO.DeliveryMethodId);

            if (deliveryMethod == null)
                return Error.NotFound(
                    "DeliveryMethod.NotFound",
                    $"DeliveryMethod With Id {orderDTO.DeliveryMethodId} Is Not Found");

            basket.DeliveryMethodId = orderDTO.DeliveryMethodId;
            basket.ShippingPrice = deliveryMethod.Price;
            await basketRepository.CreateOrUpdateBasketAsync(basket);

            var subTotal = orderItems.Sum(i => i.Price * i.Quantity);

            var order = new Order
            {
                Address = orderAddress,
                DeliveryMethod = deliveryMethod,
                SubTotal = subTotal,
                Items = orderItems,
                UserEmail = email,
                PaymentIntentId = paymentIntentId
            };

            await orderRepo.AddAsync(order);

            var result = await unitOfWork.SaveChangesAsync() > 0;
            if (!result)
                return Error.Failure(
                    "Order.Failure",
                    "Failed To Create Order");

            return mapper.Map<OrderToReturnDTO>(order);
        }

        #endregion

        #region Get Orders For User

        public async Task<IReadOnlyList<OrderToReturnDTO>> GetOrdersForUserAsync(string email)
        {
            var spec = new OrdersWithItemsAndDeliverySpecification(email);

            var orders = await unitOfWork
                .GetRepository<Order, int>()
                .GetAllAsync(spec);

            if (orders == null || !orders.Any())
                return [];

            return mapper.Map<IReadOnlyList<OrderToReturnDTO>>(orders);
        }




        #endregion

        #region Get Order By Id

        public async Task<Result<OrderToReturnDTO>> GetOrderByIdAsync(
            int orderId,
            string email)
        {
            var spec =
                new OrdersWithItemsAndDeliverySpecification(orderId, email);

            var order = await unitOfWork
                .GetRepository<Order, int>()
                .GetByIdAsync(spec);

            if (order == null)
                return Error.NotFound(
                    "Order.NotFound",
                    $"Order With Id {orderId} Is Not Found");

            return mapper.Map<OrderToReturnDTO>(order);
        }

        #endregion

        #region Get Delivery Methods

        public async Task<Result<IReadOnlyList<DeliveryMethod>>> GetDeliveryMethodsAsync()
        {
            var deliveryMethods = await unitOfWork
                .GetRepository<DeliveryMethod, int>()
                .GetAllAsync();

            if (deliveryMethods == null || !deliveryMethods.Any())
                return Error.NotFound(
                    "DeliveryMethods.NotFound",
                    "No Delivery Methods Found");

            return deliveryMethods.ToList();
        }

        #endregion

        #region Private Helpers

        private static OrderItem CreateOrderItem(
            Domain.Entities.BasketModule.BasketItem item,
            Product product)
        {
            return new OrderItem
            {
                ProductItemOrdered = new ProductItemOrdered
                {
                    ProductId = product.Id,
                    PictureUrl = product.PictureUrl,
                    ProductName = product.Name
                },
                Price = product.Price,
                Quantity = item.Quantity
            };
        }

        #endregion
    }
}
