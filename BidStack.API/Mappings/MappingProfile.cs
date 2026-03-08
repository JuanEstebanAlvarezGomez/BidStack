using AutoMapper;
using BidStack.API.DTOs.Request;
using BidStack.API.DTOs.Response;
using BidStack.Domain.Entities;

namespace BidStack.API.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Team mappings
        CreateMap<UserRequestDTO, User>();
        CreateMap<User, UserResponseDTO>();
    }
}
