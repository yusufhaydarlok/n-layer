using Microsoft.AspNetCore.Mvc;
using n_layer_api.Controllers.Abstractions;
using n_layer_core.Contracts.Products.Requests;
using n_layer_core.Interfaces.Services;
using static n_layer_core.Contracts.Products.Requests.ProductRequests;

namespace n_layer_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : CustomBaseController
    {
        private readonly IProductService _service;

        public ProductsController(IProductService productService)
        {
            _service = productService;
        }

        [HttpGet("with-category")]
        public async Task<IActionResult> GetProductsWithCategory()
        {
            return CreateActionResult(await _service.GetAllProductsWithCategoryAsync());
        }

        [HttpGet]
        public async Task<IActionResult> All()
        {
            return CreateActionResult(await _service.GetAllProductsAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            return CreateActionResult(await _service.GetProductByIdAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] CreateProductRequest request)
        {
            return CreateActionResult(await _service.CreateProductAsync(request));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request)
        {
            return CreateActionResult(await _service.UpdateProductAsync(id, request));
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Remove(int id)
        {
            return CreateActionResult(await _service.DeleteProductAsync(id));
        }
    }
}
