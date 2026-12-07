using AutoMapper;
using RSproduct.Applications.DTOs;
using RSproduct.Domain.Enities;
using RSproduct.Repository;

namespace RSproduct.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository repository;
        private readonly IMapper mapper;

        public CategoryService(ICategoryRepository repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }
        public int CreateCategory(CategoryDto dto)
        {
            var category = mapper.Map<Category>(dto);
            category.Id = 0;
            return repository.CreateCategory(category);
        }

        public bool DeleteCategory(int id)
        {
            return repository.DeleteCategory(id);
        }

        public List<CategoryDto> GetCategories()
        {
            var categories = repository.GetCategories();
            return mapper.Map<List<CategoryDto>>(categories);
        }

        public CategoryDto? GetCategoryById(int id)
        {
            var category = repository.GetCategoryById(id);
            if (category == null)
                return null;

            return mapper.Map<CategoryDto>(category);
        }

        public CategoryDto? UpdateCategory(CategoryDto dto)
        {

            var category = repository.GetCategoryById(dto.Id);
            if (category == null)
                return null;

            category.Name = dto.Name;
            var updated = repository.UpdateCategory(category);
            return mapper.Map<CategoryDto>(updated);
        }
    }
}
