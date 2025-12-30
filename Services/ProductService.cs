using ProductDemoApp.Models;
using ProductDemoApp.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductDemoApp.Services
{
    // Business logic layer (Spring: @Service)
    public class ProductService
    {
        private readonly ProductRepository _repo;
        public ProductService(ProductRepository repo) => _repo = repo;

        // Get all products
        public Task<List<Product>> GetAllAsync() => _repo.GetAllAsync();

        // Get single product
        public Task<Product> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        // Add product
        public Task AddAsync(Product p) => _repo.AddAsync(p);

        // Update product
        public Task UpdateAsync(Product p) => _repo.UpdateAsync(p);

        // Delete product
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
