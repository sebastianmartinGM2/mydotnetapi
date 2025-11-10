using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mydotnet.Application.Services.Interfaces;
using mydotnet.Domain.Entities;

namespace mydotnetapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController(ILogger<CategoryController> logger, ICategoryService categoryService) : ControllerBase
    {
        private readonly ILogger<CategoryController> _logger = logger;
        private readonly ICategoryService _categoryService = categoryService;

        // GET api/category
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Category>>> GetAll(CancellationToken ct)
        {
            var categories = await _categoryService.GetAllAsync(ct);
            return Ok(categories);
        }

        // GET api/category/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetById(string id, CancellationToken ct)
        {
            var category = await _categoryService.GetByIdAsync(id, ct);
            if (category is null) return NotFound();
            return Ok(category);
        }

        // POST api/category
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Category category, CancellationToken ct)
        {
            await _categoryService.InsertAsync(category, ct);
            _logger.LogInformation("Category inserted with Id {Id}", category.Id);
            return CreatedAtAction(nameof(GetById), new { id = category.Id.ToString() }, category);
        }

        // PUT api/category/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(string id, [FromBody] Category category, CancellationToken ct)
        {
            var updated = await _categoryService.UpdateAsync(id, category, ct);
            if (!updated) return NotFound();
            _logger.LogInformation("Category updated with Id {Id}", id);
            return NoContent();
        }

        // DELETE api/category/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id, CancellationToken ct)
        {
            var deletedCount = await _categoryService.DeleteAsync(id, ct);
            if (deletedCount == 0) return NotFound();
            _logger.LogInformation("Category deleted with Id {Id}", id);
            return NoContent();
        }
    }
}
