using AutoMapper;
using AspnetCoreMvcFull.DTOs.Category;
using AspnetCoreMvcFull.DTOs.Product;
using AspnetCoreMvcFull.DTOs.Order;
using AspnetCoreMvcFull.DTOs.Coupon;
using AspnetCoreMvcFull.Models;

namespace AspnetCoreMvcFull.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // ── Product (existing) ───────────────────────────────────────────────
        CreateMap<Product, ProductResponseDto>();
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();

        // ── Category (new) ───────────────────────────────────────────────────
        // Model → ResponseDto  (reading from DB, expose all fields including Id)
        CreateMap<Category, CategoryResponseDto>();
        // CreateDto → Model    (writing to DB, Id/timestamps set by service)
        CreateMap<CreateCategoryDto, Category>();
        // UpdateDto → existing Model  (merge: copies only DTO fields, preserves Id/CreatedAt)
        CreateMap<UpdateCategoryDto, Category>();

        CreateMap<Order,OrderResponseDto>();
        CreateMap<CreateOrderDto,  Order>().ForMember(dest => dest.Items,opt  => opt.MapFrom(src => src.Items));
        CreateMap<OrderItemDto,OrderItem>().ForMember(dest => dest.Total,opt  => opt.Ignore()); // calculated in service
        CreateMap<UpdateOrderDto, Order>().ForMember(dest => dest.ShippingAddress,opt  => opt.MapFrom(src => src.ShippingAddress));
        CreateMap<AddressOrderDto, Address>();

        // ── Coupon ───────────────────────────────────────────────────────────
        CreateMap<Coupon, CouponResponseDto>();
        CreateMap<CreateCouponDto, Coupon>();
        // UpdateCouponDto → Coupon  (maps into existing object so UsedCount / CreatedAt are preserved)
        CreateMap<UpdateCouponDto, Coupon>();
    
    }
}