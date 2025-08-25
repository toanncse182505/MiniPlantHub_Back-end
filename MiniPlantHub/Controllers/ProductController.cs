using Microsoft.AspNetCore.Mvc;
using MiniPlantHub.Data.DTOs;
using MiniPlantHub.Services.Products;

namespace MiniPlantHub.Controllers;

    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // POST: api/Products
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var product = await _productService.CreateProductAsync(productDto); // Trả về object
                return Ok(product); // Trả về object thay vì CreatedAtAction
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi tạo sản phẩm: {ex.Message}");
            }
        }

        // GET: api/Products/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                return Ok(product);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi lấy sản phẩm: {ex.Message}");
            }
        }

        // GET: api/Products
        [HttpGet]
        public async Task<IActionResult> GetProducts(
            [FromQuery] int? categoryId = null,
            [FromQuery] bool? isFeatured = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] string search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string orderBy = "CreatedDate",
            [FromQuery] bool descending = true)
        {
            try
            {
                var result = await _productService.GetProductsAsync(
                    categoryId, isFeatured, minPrice, maxPrice, search, 
                    page, pageSize, orderBy, descending);
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi lấy danh sách sản phẩm: {ex.Message}");
            }
        }

        // PUT: api/Products/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var product = await _productService.UpdateProductAsync(id, productDto);
                return Ok(product);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi cập nhật sản phẩm: {ex.Message}");
            }
        }

        // DELETE: api/Products/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var result = await _productService.DeleteProductAsync(id);
                if (!result)
                {
                    return NotFound($"Product với ID {id} không tồn tại.");
                }
                return Ok(new { message = "Sản phẩm đã được xóa thành công." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi xóa sản phẩm: {ex.Message}");
            }
        }

        // GET: api/Products/{id}/attributes
        [HttpGet("{id}/attributes")]
        public async Task<IActionResult> GetProductAttributes(int id)
        {
            try
            {
                var attributes = await _productService.GetProductAttributesAsync(id);
                return Ok(attributes);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi lấy thuộc tính sản phẩm: {ex.Message}");
            }
        }

        // GET: api/Products/{id}/images
        [HttpGet("{id}/images")]
        public async Task<IActionResult> GetProductImages(int id)
        {
            try
            {
                var images = await _productService.GetProductImagesAsync(id);
                return Ok(images);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi khi lấy hình ảnh sản phẩm: {ex.Message}");
            }
        }
    }