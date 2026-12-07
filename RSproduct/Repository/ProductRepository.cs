using Microsoft.EntityFrameworkCore;
using RSproduct.Domain.Enities;
using RSproduct.Infrastructure;

namespace RSproduct.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext dbcontext;

        public ProductRepository(AppDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public int CreateProduct(Product product)
        {
            dbcontext.Products.Add(product);
            dbcontext.SaveChanges();
            return product.Id;
        }

        public bool DeleteProduct(int id)
        {
            var product = dbcontext.Products.Find(id);
            if (product == null)
                return false;

            dbcontext.Products.Remove(product);
            dbcontext.SaveChanges();
            return true;
        }

        public Product? GetProductById(int id)
        {
            return dbcontext.Products.Find(id);
        }

        public List<Product> GetProducts()
        {
            return dbcontext.Products.ToList();
        }

        public Product UpdateProduct(Product product)
        {
            dbcontext.Products.Update(product);
            dbcontext.SaveChanges();
            return product;
        }
    }
}
