using System;
using System.Threading.Tasks;
using Genovation.Assessment.Api.Exceptions;
using Genovation.Assessment.Api.Models;
using Genovation.Assessment.Application.Dtos;
using Genovation.Assessment.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Genovation.Assessment.Api.Controllers
{
    /// <summary>
    /// Products API Controller
    /// Role-Based Access:
    /// - GET (Read): Authenticated users (Admin or User)
    /// - POST/PUT/DELETE (Create/Update/Delete): Admin only
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Produces("application/json")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _svc;

        public ProductsController(IProductService svc) => _svc = svc;

        /// <summary>
        /// Get all products - Accessible by any authenticated user (Admin or User)
        /// </summary>
        /// <returns>List of all products</returns>
        /// <response code="200">Returns the list of products</response>
        /// <response code="401">Unauthorized - Invalid or missing token</response>
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProductDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll()
        {
            var products = await _svc.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<ProductDto>>.SuccessResponse(products, "Products retrieved successfully"));
        }

        /// <summary>
        /// Get product by ID - Accessible by any authenticated user (Admin or User)
        /// </summary>
        /// <param name="id">Product ID</param>
        /// <returns>Product details</returns>
        /// <response code="200">Returns the product</response>
        /// <response code="404">Product not found</response>
        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Admin,User")]
        [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get(Guid id)
        {
            var product = await _svc.GetAsync(id);
            if (product == null)
            {
                throw new NotFoundException("Product", id);
            }
            return Ok(ApiResponse<ProductDto>.SuccessResponse(product, "Product retrieved successfully"));
        }

        /// <summary>
        /// Create product - Admin only
        /// </summary>
        /// <param name="dto">Product creation data</param>
        /// <returns>Created product</returns>
        /// <response code="201">Product created successfully</response>
        /// <response code="400">Invalid product data</response>
        /// <response code="403">Forbidden - Admin role required</response>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse<ProductDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new BadRequestException("Product name is required");
            }

            if (dto.Price < 0)
            {
                throw new BadRequestException("Price cannot be negative");
            }

            var created = await _svc.CreateAsync(dto);
            var response = ApiResponse<ProductDto>.SuccessResponse(created, "Product created successfully");
            return CreatedAtAction(nameof(Get), new { id = created.Id }, response);
        }

        /// <summary>
        /// Update product - Admin only
        /// </summary>
        /// <param name="id">Product ID</param>
        /// <param name="dto">Product update data</param>
        /// <response code="200">Product updated successfully</response>
        /// <response code="404">Product not found</response>
        /// <response code="403">Forbidden - Admin role required</response>
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Update(Guid id, UpdateProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                throw new BadRequestException("Product name is required");
            }

            if (dto.Price < 0)
            {
                throw new BadRequestException("Price cannot be negative");
            }

            var ok = await _svc.UpdateAsync(id, dto);
            if (!ok)
            {
                throw new NotFoundException("Product", id);
            }
            return Ok(ApiResponse.SuccessResponse("Product updated successfully"));
        }

        /// <summary>
        /// Delete product - Admin only
        /// </summary>
        /// <param name="id">Product ID</param>
        /// <response code="200">Product deleted successfully</response>
        /// <response code="404">Product not found</response>
        /// <response code="403">Forbidden - Admin role required</response>
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var ok = await _svc.DeleteAsync(id);
            if (!ok)
            {
                throw new NotFoundException("Product", id);
            }
            return Ok(ApiResponse.SuccessResponse("Product deleted successfully"));
        }
    }
}
