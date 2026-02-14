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

            var DeliveryMethod = await unitOfWork
                .GetRepository<DeliveryMethod, int>()
                .GetByIdAsync(Basket.DeliveryMethodId.Value)
                ?? throw new DeliveryMethodNotFoundException(Basket.DeliveryMethodId.Value);

            Basket.ShippingPrice = DeliveryMethod.Price;

            #endregion


            #region Calculate Basket Amount

            var BasketAmount =
                (long)(Basket.Items.Sum(item => item.Quantity * item.Price)
                + DeliveryMethod.Price) * 100;

            #endregion


            #region Create Or Update PaymentIntent

            var PaymentServices = new PaymentIntentService();

            // Create Intent 
            if (Basket.PaymnetIntentId is null)
            {
                var Options = new PaymentIntentCreateOptions()
                {
                    Amount = BasketAmount,
                    Currency = "USD",
                    PaymentMethodTypes = ["card"]
                };

                var PaymnetIntent = await PaymentServices.CreateAsync(Options);

                Basket.PaymnetIntentId = PaymnetIntent.Id;
                Basket.clientSecert = PaymnetIntent.ClientSecret;
            }
            else
            {
                var Options = new PaymentIntentUpdateOptions()
                {
                    Amount = BasketAmount
                };

                await PaymentServices.UpdateAsync(Basket.PaymnetIntentId, Options);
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
