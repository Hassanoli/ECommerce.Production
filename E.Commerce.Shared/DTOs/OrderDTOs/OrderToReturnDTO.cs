namespace E.Commerce.Shared.DTOs.OrderDTOs
{
    public class OrderToReturnDTO
    {
        public int Id { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public ICollection<OrderItemDTO> Items { get; set; } = new List<OrderItemDTO>();
        public AddressDTO Address { get; set; } = null!;
        public string DeliveryMethod { get; set; } = string.Empty;
        public string OrderStatus { get; set; } = string.Empty;
        public DateTimeOffset OrderDate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
    }
}
