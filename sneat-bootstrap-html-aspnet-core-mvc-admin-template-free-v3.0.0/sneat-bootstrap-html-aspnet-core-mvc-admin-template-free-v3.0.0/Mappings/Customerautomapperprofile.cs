using AspnetCoreMvcFull.DTOs.Customer;
using AspnetCoreMvcFull.Models;
using AutoMapper;

namespace AspnetCoreMvcFull.Mappings;

public class CustomerAutoMapperProfile : Profile
{
    public CustomerAutoMapperProfile()
    {
        // Customer Model → CustomerResponseDto
        // (PasswordHash automatically ignore hoga kyunki ResponseDto mein field hi nahi hai)
        CreateMap<Customer, CustomerResponseDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id));

        // Address Model → AddressDto (nested object ka mapping)
        CreateMap<Address, AddressDto>().ReverseMap();

        // CreateCustomerDto → Customer
        // Password field ignore karo — service khud hash karke set karti hai
        CreateMap<Createcustomerdto, Customer>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

        // UpdateCustomerDto → Customer
        // PasswordHash ko preserve karo — update mein password nahi badlega
        CreateMap<UpdateCustomerDto, Customer>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt,    opt => opt.Ignore())
            .ForMember(dest => dest.Id,           opt => opt.Ignore());
    }
}