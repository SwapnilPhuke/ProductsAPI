using AutoMapper;
using ProductsAPI.Application.DTOs.Items;
using ProductsAPI.Application.DTOs.Products;
using ProductsAPI.Domain.Entities;

namespace ProductsAPI.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Product mappings
        CreateMap<Product, ProductDto>();
        CreateMap<Item, ItemSummaryDto>();
        CreateMap<CreateProductDto, Product>()
            .ForMember(d => d.CreatedOn, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.Items, opt => opt.Ignore());
        CreateMap<UpdateProductDto, Product>()
            .ForMember(d => d.ModifiedOn, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.Items, opt => opt.Ignore());

        // Item mappings
        CreateMap<Item, ItemDto>()
            .ForMember(d => d.ProductName,
                opt => opt.MapFrom(s => s.Product != null ? s.Product.ProductName : null));
        CreateMap<CreateItemDto, Item>();
        CreateMap<UpdateItemDto, Item>();
    }
}
