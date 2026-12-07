using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RSproduct.Applications.DTOs;
using RSproduct.Services;

namespace RSproduct.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService service;

        public CategoryController(ICategoryService service)
        {
            this.service = service;
        }
        [HttpGet]
        public IActionResult GetCategories()
        {
            try
            {
                return Ok(service.GetCategories());
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetCategoryById(int id)
        {
            try
            {
                var result = service.GetCategoryById(id);
                if (result == null)
                    return NotFound("Category not found");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateCategory(CategoryDto dto)
        {
            try
            {
                int newId = service.CreateCategory(dto);
                return Ok(new { Id = newId, Message = "Category created successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCategory(int id, CategoryDto dto)
        {
            try
            {
                dto.Id = id;
                var result = service.UpdateCategory(dto);
                if (result == null)
                    return NotFound("Category not found");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            try
            {
                bool deleted = service.DeleteCategory(id);
                if (!deleted)
                    return NotFound("Category not found");

                return Ok("Category deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }
    }
}
