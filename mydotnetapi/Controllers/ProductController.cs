using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mydotnet.Application.Services.Interfaces;
using mydotnet.Domain.Entities;

namespace mydotnetapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(ILogger<ProductController> logger, IProductService productService) : ControllerBase
    {
        private readonly ILogger<ProductController> _logger = logger;
        private readonly IProductService _productService = productService;

        // GET api/product
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Product>>> GetAll(CancellationToken ct)
        {
            var products = await _productService.GetAllAsync(ct);
            return Ok(products);
        }

        // GET api/product/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetById(string id, CancellationToken ct)
        {
            var product = await _productService.GetByIdAsync(id, ct);
            if (product is null) return NotFound();
            return Ok(product);
        }

        // POST api/product
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Product product, CancellationToken ct)
        {
            await _productService.InsertAsync(product, ct);
            _logger.LogInformation("Product inserted with Id {Id}", product.Id);
            return CreatedAtAction(nameof(GetById), new { id = product.Id.ToString() }, product);
        }

        // PUT api/product/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(string id, [FromBody] Product product, CancellationToken ct)
        {
            var updated = await _productService.UpdateAsync(id, product, ct);
            if (!updated) return NotFound();
            _logger.LogInformation("Product updated with Id {Id}", id);
            return NoContent();
        }

        // DELETE api/product/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id, CancellationToken ct)
        {
            var deletedCount = await _productService.DeleteAsync(id, ct);
            if (deletedCount == 0) return NotFound();
            _logger.LogInformation("Product deleted with Id {Id}", id);
            return NoContent();
        }
    }
}
