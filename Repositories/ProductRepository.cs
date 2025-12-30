using ProductDemoApp.Data;
using ProductDemoApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ProductDemoApp.Repositories
{
    // Handles all DB operations for Product (Spring: JpaRepository)
    public class ProductRepository
    {
        private readonly ApplicationDbContext _db;
        public ProductRepository(ApplicationDbContext db) => _db = db;

        // Get all products
        public async Task<List<Product>> GetAllAsync() => await _db.Products.ToListAsync();

        // Get single product by ID
        public async Task<Product> GetByIdAsync(int id) => await _db.Products.FindAsync(id);

        // Add new product
        public async Task AddAsync(Product product)
        {
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
        }

        // Update product
        public async Task UpdateAsync(Product product)
        {
            _db.Products.Update(product);
            await _db.SaveChangesAsync();
        }

        // Delete product
        public async Task DeleteAsync(int id)
        {
            var prod = await _db.Products.FindAsync(id);
            if (prod != null)
            {
                _db.Products.Remove(prod);
                await _db.SaveChangesAsync();
            }
        }
    }
}