using AutoMapper;
using BusinessAccessLayer.DTOs;
using DataAccess_Layer.Entities;
namespace BusinessAccessLayer.Mappers;

public class OrderToOrderResponseMappingProfile : Profile
{
  public OrderToOrderResponseMappingProfile()
  {
    CreateMap<Orders, OrderResponse>()
      .ForMember(dest => dest.OrderID, opt => opt.MapFrom(src => src.OrderID))
      .ForMember(dest => dest.UserID, opt => opt.MapFrom(src => src.UserID))
      .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.OrderDate))
      .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.OrderItems))
      .ForMember(dest => dest.TotalBill, opt => opt.MapFrom(src => src.TotalBill));
  }
}