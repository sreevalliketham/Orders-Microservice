using AutoMapper;
using BusinessAccessLayer.DTOs;
using DataAccess_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessAccessLayer.Mappers
{
    public class ProductDTOToOrderItemResponseMappingProfile : Profile
    {
        public ProductDTOToOrderItemResponseMappingProfile()
        {
            CreateMap<ProductDTO, OrderItemResponse>().ForMember(dest => dest.ProductName,opt => opt.MapFrom(src => src.ProductName)).
                           ForMember(dest => dest.Category,opt => opt.MapFrom(src => src.Category));
        }
    }
}
