using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RSproduct.Applications.DTOs;
using RSproduct.Services;

namespace RSproduct.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService service;

        public ProductController(IProductService service)
        {
            this.service = service;
        }
        [HttpGet]
        public IActionResult GetProducts()
        {
            try
            {
                return Ok(service.GetProducts());
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            try
            {
                var result = service.GetProductById(id);
                if (result == null)
                    return NotFound("Product not found");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateProduct(ProductDto dto)
        {
            try
            {
                int newId = service.CreateProduct(dto);
                return Ok(new { Id = newId, Message = "Product created successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, ProductDto dto)
        {
            try
            {
                dto.Id = id;
                var result = service.UpdateProduct(dto);
                if (result == null)
                    return NotFound("Product not found");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            try
            {
                bool deleted = service.DeleteProduct(id);
                if (!deleted)
                    return NotFound("Product not found");

                return Ok("Product deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }
    }
}
