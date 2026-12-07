using RSproduct.Applications.DTOs;

namespace RSproduct.Services
{
    public interface ICategoryService
    {
        List<CategoryDto> GetCategories();
        CategoryDto? GetCategoryById(int id);
        int CreateCategory(CategoryDto dto);
        CategoryDto? UpdateCategory(CategoryDto dto);
        bool DeleteCategory(int id);
    }
}
