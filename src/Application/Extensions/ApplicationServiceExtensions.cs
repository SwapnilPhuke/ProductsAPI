using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProductsAPI.Application.Interfaces;
using ProductsAPI.Application.Mapping;
using ProductsAPI.Application.Services;
using System.Reflection;

namespace ProductsAPI.Application.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile).Assembly);
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IItemService, ItemService>();

        return services;
    }
}
