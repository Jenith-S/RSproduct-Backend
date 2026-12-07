using RSproduct.Applications.DTOs;

namespace RSproduct.Services
{
    public interface IProductService
    {
        List<ProductDto> GetProducts();
        ProductDto? GetProductById(int id);
        int CreateProduct(ProductDto dto);
        ProductDto? UpdateProduct(ProductDto dto);
        bool DeleteProduct(int id);
    }
}
