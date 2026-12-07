using Microsoft.EntityFrameworkCore;
using RSproduct.Domain.Enities;
using RSproduct.Infrastructure;

namespace RSproduct.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext dbcontext;

        public CategoryRepository(AppDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        public int CreateCategory(Category category)
        {
            dbcontext.Categories.Add(category);
            dbcontext.SaveChanges();
            return category.Id;
        }

        public bool DeleteCategory(int id)
        {
            var category = dbcontext.Categories.Find(id);
            if (category == null)
            {
                return false;

            }
            dbcontext.Categories.Remove(category);
            dbcontext.SaveChanges();
            return true;
        }

        public List<Category> GetCategories()
        {
            return dbcontext.Categories.ToList();
        }

        public Category? GetCategoryById(int id)
        {
            return dbcontext.Categories.Find(id);
        }

        public Category UpdateCategory(Category category)
        {
            dbcontext.Categories.Update(category);
            dbcontext.SaveChanges();
            return category;
        }
    }
}
