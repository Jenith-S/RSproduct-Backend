using AutoMapper;
using RSproduct.Applications.DTOs;
using RSproduct.Domain.Enities;
using RSproduct.Repository;

namespace RSproduct.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository repository;
        private readonly IMapper mapper;

        public ProductService(IProductRepository repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }
        public int CreateProduct(ProductDto dto)
        {
            var product = mapper.Map<Product>(dto);
            product.Id = 0;
            return repository.CreateProduct(product);
        }

        public bool DeleteProduct(int id)
        {
            return repository.DeleteProduct(id);
        }

        public ProductDto? GetProductById(int id)
        {
            var product = repository.GetProductById(id);
            if (product == null)
            {
                return null;
            }
            return mapper.Map<ProductDto>(product);
        }

        public List<ProductDto> GetProducts()
        {
            var products = repository.GetProducts();
            return mapper.Map<List<ProductDto>>(products);
        }

        public ProductDto? UpdateProduct(ProductDto dto)
        {
            var product = repository.GetProductById(dto.Id);
            if (product == null)
                return null;

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.CategoryId = dto.CategoryId;

            var updated = repository.UpdateProduct(product);
            return mapper.Map<ProductDto>(updated);
        }
    }
}
