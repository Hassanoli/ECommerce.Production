using E.Commerce.Domain.Entities.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services.Specifications
{
    public class OrderWithPaymentIntentIdSpecifications : BaseSpecifications<Order,int>
    {
        public OrderWithPaymentIntentIdSpecifications(string IntentId): base(O => O.PaymentIntentId == IntentId)
        {
            
        }
    }
}
