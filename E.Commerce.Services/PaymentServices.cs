using AutoMapper;
using E.Commerce.Domain.Contracts;
using E.Commerce.Domain.Entities.BasketModule;
using E.Commerce.Domain.Entities.OrderModule;
using E.Commerce.Domain.Entities.ProductModule;
using E.Commerce.Services.Abstraction;
using E.Commerce.Services.Exceptions;
using E.Commerce.Shared.DTOs.BaasketDTOs;
using Microsoft.Extensions.Configuration;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services
{
    public class PaymentServices(
        IConfiguration configuration,
        IMapper mapper,
        IBasketRepository basketRepository,
        IUnitOfWork unitOfWork) : IPaymentServices
    {

        #region Public Methods

        public async Task<BasketDTO> CreateOrUpdatePaymentIntent(string basketId)
        {

            #region Configure Stripe

            // Configire Stripe : Install-Package Stripe.net
            StripeConfiguration.ApiKey = configuration["StripeSettings:SecretKey"];

            #endregion


            #region Get Basket

            // GetBasket By BasketId
            var Basket = await basketRepository.GetBasketAsync(basketId)
                ?? throw new BasketNotFoundException(basketId);

            #endregion


            #region Update Product Prices

            // Get Amount - Get Product Price + DileveryMethod Cost
            var ProductRepo = unitOfWork.GetRepository<Domain.Entities.ProductModule.Product, int>();

            foreach (var item in Basket.Items)
            {
                var Product = await ProductRepo.GetByIdAsync(item.Id)
                    ?? throw new ProductNotFoundException(item.Id);

                item.Price = Product.Price;
            }

            #endregion


            #region Get Delivery Method

            decimal shippingPrice = 0m;
            var deliveryMethodRepo = unitOfWork.GetRepository<DeliveryMethod, int>();

            DeliveryMethod? deliveryMethod = null;
            if (Basket.DeliveryMethodId.HasValue)
            {
                deliveryMethod = await deliveryMethodRepo
                    .GetByIdAsync(Basket.DeliveryMethodId.Value)
                    ?? throw new DeliveryMethodNotFoundException(Basket.DeliveryMethodId.Value);

                shippingPrice = deliveryMethod.Price;
            }

            Basket.ShippingPrice = shippingPrice;

            #endregion


            #region Calculate Basket Amount

            var basketAmount =
                (long)(Basket.Items.Sum(item => item.Quantity * item.Price)
                + shippingPrice) * 100;

            #endregion


            #region Create Or Update PaymentIntent

            var paymentIntentService = new PaymentIntentService();

            if (Basket.PaymnetIntentId is null)
            {
                var options = new PaymentIntentCreateOptions()
                {
                    Amount = basketAmount,
                    Currency = "USD",
                    PaymentMethodTypes = ["card"]
                };

                var paymentIntent = await paymentIntentService.CreateAsync(options);

                Basket.PaymnetIntentId = paymentIntent.Id;
                Basket.clientSecert = paymentIntent.ClientSecret;
            }
            else
            {
                var options = new PaymentIntentUpdateOptions()
                {
                    Amount = basketAmount
                };

                try
                {
                    await paymentIntentService.UpdateAsync(Basket.PaymnetIntentId, options);
                }
                catch (StripeException ex) when (ex.Message.Contains("No such payment_intent"))
                {
                    var createOptions = new PaymentIntentCreateOptions()
                    {
                        Amount = basketAmount,
                        Currency = "USD",
                        PaymentMethodTypes = ["card"]
                    };

                    var paymentIntent = await paymentIntentService.CreateAsync(createOptions);

                    Basket.PaymnetIntentId = paymentIntent.Id;
                    Basket.clientSecert = paymentIntent.ClientSecret;
                }
            }

            #endregion


            #region Save Basket

            await basketRepository.CreateOrUpdateBasketAsync(Basket);

            #endregion


            #region Return DTO

            return mapper.Map<CustomerBasket, BasketDTO>(Basket);

            #endregion

        }

        #endregion
    }
}
