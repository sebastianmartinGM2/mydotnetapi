using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mydotnet.Application.Services.Interfaces;
using mydotnet.Domain.Entities;

namespace mydotnetapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController(ILogger<BrandController> logger, IBrandService brandService) : ControllerBase
    {
        private readonly ILogger<BrandController> _logger = logger;
        private readonly IBrandService _brandService = brandService;

        // GET api/brand
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Brand>>> GetAll(CancellationToken ct)
        {
            var brands = await _brandService.GetAllAsync(ct);
            return Ok(brands);
        }

        // GET api/brand/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Brand>> GetById(string id, CancellationToken ct)
        {
            var brand = await _brandService.GetByIdAsync(id, ct);
            if (brand is null) return NotFound();
            return Ok(brand);
        }

        // POST api/brand
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Brand brand, CancellationToken ct)
        {
            await _brandService.InsertAsync(brand, ct);
            _logger.LogInformation("Brand inserted with Id {Id}", brand.Id);
            return CreatedAtAction(nameof(GetById), new { id = brand.Id.ToString() }, brand);
        }

        // PUT api/brand/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(string id, [FromBody] Brand brand, CancellationToken ct)
        {
            var updated = await _brandService.UpdateAsync(id, brand, ct);
            if (!updated) return NotFound();
            _logger.LogInformation("Brand updated with Id {Id}", id);
            return NoContent();
        }

        // DELETE api/brand/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id, CancellationToken ct)
        {
            var deletedCount = await _brandService.DeleteAsync(id, ct);
            if (deletedCount == 0) return NotFound();
            _logger.LogInformation("Brand deleted with Id {Id}", id);
            return NoContent();
        }
    }
}