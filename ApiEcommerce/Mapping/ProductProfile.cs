using ApiEcommerce.Models;
using ApiEcommerce.Models.Dtos;
using Mapster;

namespace ApiEcommerce.Mapping;

public static class ProductProfile
{
    public static void RegisterMappings()
    {
        TypeAdapterConfig<Product, ProductDto>.NewConfig()
            .Map(dest => dest.CategoryName, src => src.category.Name)
            .TwoWays();
        TypeAdapterConfig<Product, CreateProductDto>.NewConfig().TwoWays();
        TypeAdapterConfig<Product, UpdateProductDto>.NewConfig().TwoWays();
    }

}
