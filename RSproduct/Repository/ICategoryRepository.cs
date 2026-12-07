using RSproduct.Domain.Enities;

namespace RSproduct.Repository
{
    public interface ICategoryRepository
    {
        List<Category> GetCategories();
        Category? GetCategoryById(int id);
        int CreateCategory(Category category);
        Category UpdateCategory(Category category);
        bool DeleteCategory(int id);
    }
}
