using AutoMapper;
using E.Commerce.Domain.Entities.OrderModule;
using E.Commerce.Shared.DTOs.OrderDTOs;

namespace E.Commerce.Services.MappingProfiles
{
    public class OrderProfile : Profile
    {
        #region Constructor

        public OrderProfile()
        {
            CreateMappings();
        }

        #endregion

        #region Mapping Configuration

        private void CreateMappings()
        {
          
            CreateMap<AddressDTO, OrderAddress>().ReverseMap();

            
            CreateMap<OrderItem, OrderItemDTO>()
                .ForMember(dest => dest.ProductName,
                    o => o.MapFrom(src => src.ProductItemOrdered.ProductName))
                .ForMember(dest => dest.PictureUrl,
                    o => o.MapFrom<OrderItemPictureUrlResolver>())
                .ForMember(dest => dest.Price,
                    o => o.MapFrom(src => src.Price))
                .ForMember(dest => dest.Quantity,
                    o => o.MapFrom(src => src.Quantity));

          
            CreateMap<Order, OrderToReturnDTO>()
                .ForMember(dest => dest.DeliveryMethod,
                    o => o.MapFrom(src => src.DeliveryMethod.ShortName))
                .ForMember(dest => dest.OrderStatus,
                    o => o.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.Total,
                    o => o.MapFrom(src => src.GetTotal()))
                .ForMember(dest => dest.Items,
                    o => o.MapFrom(src => src.Items))
                .ForMember(dest => dest.Address,
                    o => o.MapFrom(src => src.Address));
        }



        #endregion
    }
}
