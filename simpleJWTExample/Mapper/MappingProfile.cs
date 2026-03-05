using AutoMapper;
using simpleJWTExample.DataAccess.Entities;
using simpleJWTExample.Models.DTOs;

namespace simpleJWTExample.Mapper
{
    public class MappingProfile:Profile
    {
        public MappingProfile() 
        {
            CreateMap<Register, User>()
                .ForMember(dest => dest.PasswordHash,
                opt => opt.MapFrom(src => src.Password)).ReverseMap();
            CreateMap<Login,User>()
                .ForMember(dest=>dest.PasswordHash,
                opt=>opt.MapFrom(src => src.Password)   ).ReverseMap();

           
        }
    }
}
