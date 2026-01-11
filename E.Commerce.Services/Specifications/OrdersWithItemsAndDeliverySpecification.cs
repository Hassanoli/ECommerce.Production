using E.Commerce.Domain.Entities.OrderModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Services.Specifications
{
    public class OrdersWithItemsAndDeliverySpecification
         : BaseSpecifications<Order, int>
    {
        #region Constructor_GetOrdersForUser

        public OrdersWithItemsAndDeliverySpecification(string email)
            : base(o => o.UserEmail == email)
        {
            AddInclude(o => o.Items);
            AddInclude(o => o.DeliveryMethod);
        }

        #endregion

        #region Constructor_GetOrderByIdForUser

        public OrdersWithItemsAndDeliverySpecification(int orderId, string email)
            : base(o => o.Id == orderId && o.UserEmail == email)
        {
            AddInclude(o => o.Items);
            AddInclude(o => o.DeliveryMethod);
        }

        #endregion
    }
}
