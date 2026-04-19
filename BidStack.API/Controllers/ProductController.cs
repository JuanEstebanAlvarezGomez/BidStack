using AutoMapper;
using BidStack.API.DTOs.Request;
using BidStack.API.DTOs.Response;
using BidStack.Domain.Entities;
using BidStack.Domain.Enums;
using BidStack.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace BidStack.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ILogger<ProductController> _logger;
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductController(ILogger<ProductController> logger, IProductService productService, IMapper mapper)
        {
            _logger = logger;
            _productService = productService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResponseDTO>>> GetAll()
        {
            var products = await _productService.GetAllAsync();
            var productDtos = _mapper.Map<IEnumerable<ProductResponseDTO>>(products);
            return Ok(productDtos);
        }
        [HttpGet("{id}")]

        public async Task<ActionResult<ProductResponseDTO>> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound(new { message = $"Producto con ID {id} no encontrado" });
            var productDto = _mapper.Map<ProductResponseDTO>(product);
            return Ok(productDto);


        }
        [HttpPost]
        public async Task<ActionResult<ProductResponseDTO>> Create(ProductRequestDTO dto)
        {
            try
            {
                var product = _mapper.Map<Product>(dto);
                var createdProduct = await _productService.CreateAsync(product);
                var responseDto = _mapper.Map<ProductResponseDTO>(createdProduct);
                return CreatedAtAction(
                    nameof(GetById),
                    new { id = responseDto.Id },
                    responseDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el producto");
                return StatusCode(500, new { message = "Ocurrió un error al crear el producto" });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductResponseDTO>> Update(int id, ProductRequestDTO dto)
        {
            try
            {
                var existingProduct = await _productService.GetByIdAsync(id);
                if (existingProduct == null)
                    return NotFound(new { message = $"Producto con ID {id} no encontrado" });
                var productToUpdate = _mapper.Map(dto, existingProduct);
                await _productService.UpdateAsync(id, productToUpdate);
                var responseDto = _mapper.Map<ProductResponseDTO>(productToUpdate);
                return Ok(responseDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el producto");
                return StatusCode(500, new { message = "Ocurrió un error al actualizar el producto" });
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var existingProduct = await _productService.GetByIdAsync(id);
                if (existingProduct == null)
                    return NotFound(new { message = $"Producto con ID {id} no encontrado" });
                await _productService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el producto");
                return StatusCode(500, new { message = "Ocurrió un error al eliminar el producto" });
            }
        }
        [HttpGet("name/{name}")]
        public async Task<ActionResult<ProductResponseDTO>> GetByName(string name)
        {
            var product = await _productService.GetByProductNameAsync(name);
            if (product == null)
                return NotFound(new { message = $"Producto con nombre {name} no encontrado" });
            var productDto = _mapper.Map<ProductResponseDTO>(product);
            return Ok(productDto);
        }
        [HttpGet("category/{category}")]
        public async Task<ActionResult<IEnumerable<ProductResponseDTO>>> GetByCategory(ProductCategory category)
        {
            var products = await _productService.GetByProductCategoryAsync(category);
            if (products == null || !products.Any())
                return NotFound(new { message = $"No se encontraron productos en la categoría {category}" });
            var productDtos = _mapper.Map<IEnumerable<ProductResponseDTO>>(products);
            return Ok(productDtos);
        }
    }
   
}