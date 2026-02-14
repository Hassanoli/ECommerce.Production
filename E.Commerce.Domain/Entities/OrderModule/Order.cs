using System;
using System.Collections.Generic;

namespace E.Commerce.Domain.Entities.OrderModule
{
    public class Order : BaseEntity<int>
    {
        #region Properties

        public string UserEmail { get; set; } = default!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public OrderAddress Address { get; set; } = default!;
        public DeliveryMethod DeliveryMethod { get; set; } = default!;
        public ICollection<OrderItem> Items { get; set; } = [];
        public decimal SubTotal { get; set; }



        #endregion

        #region Business Logic

        public decimal GetTotal()
            => SubTotal + DeliveryMethod.Price;
        public string PaymentIntentId { get; set; } = default!;

        #endregion
    }
}
