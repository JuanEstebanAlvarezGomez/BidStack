using AutoMapper;
using BidStack.API.DTOs.Request;
using BidStack.API.DTOs.Response;
using BidStack.Domain.Entities;

namespace BidStack.API.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // user mappings
        CreateMap<UserRequestDTO, User>();
        CreateMap<User, UserResponseDTO>();
        
        // product mappings
        CreateMap<ProductRequestDTO, Product>();
        CreateMap<Product, ProductResponseDTO>();  
    }
}
