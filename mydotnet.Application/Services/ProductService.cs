using mydotnet.Application.Services.Interfaces;
using mydotnet.Repository.Repositories.Interfaces;
using mydotnet.Domain.Entities;

namespace mydotnet.Application.Services
{
    public class ProductService(IMongoRepository<Product> productRepo, IMongoRepository<Category> categoryRepo, IMongoRepository<Brand> brandRepo) : IProductService
    {
        private readonly IMongoRepository<Product> _productRepo = productRepo;
        private readonly IMongoRepository<Category> _categoryRepo = categoryRepo;
        private readonly IMongoRepository<Brand> _brandRepo = brandRepo;

        public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
        {
            var products = await _productRepo.FindAsync(_ => true, ct);
            if (products.Count == 0) return products;

            var categoryIds = products.Select(p => p.CategoryId).Distinct().ToHashSet();
            var brandIds = products.Select(p => p.BrandId).Distinct().ToHashSet();

            var categories = await _categoryRepo.FindAsync(c => categoryIds.Contains(c.Id), ct);
            var brands = await _brandRepo.FindAsync(b => brandIds.Contains(b.Id), ct);

            var categoryMap = categories.ToDictionary(c => c.Id, c => c);
            var brandMap = brands.ToDictionary(b => b.Id, b => b);

            foreach (var p in products)
            {
                if (categoryMap.TryGetValue(p.CategoryId, out var cat)) p.Category = cat;
                if (brandMap.TryGetValue(p.BrandId, out var br)) p.Brand = br;
            }
            return products;
        }

        public async Task<Product?> GetByIdAsync(string id, CancellationToken ct = default)
        {
            var product = await _productRepo.GetByIdAsync(id, ct);
            if (product is null) return null;

            var categoryTask = _categoryRepo.GetByIdAsync(product.CategoryId.ToString(), ct);
            var brandTask = _brandRepo.GetByIdAsync(product.BrandId.ToString(), ct);
            await Task.WhenAll(categoryTask, brandTask);
            product.Category = categoryTask.Result;
            product.Brand = brandTask.Result;
            return product;
        }

        public async Task InsertAsync(Product entity, CancellationToken ct = default)
        {
            await _productRepo.InsertAsync(entity, ct);
        }

        public async Task<bool> UpdateAsync(string id, Product entity, CancellationToken ct = default)
        {
            return await _productRepo.UpdateAsync(id, entity, ct);
        }

        public async Task<long> DeleteAsync(string id, CancellationToken ct = default)
        {
            return await _productRepo.DeleteAsync(id, ct);
        }
    }
}
