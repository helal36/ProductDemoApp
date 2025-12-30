using Microsoft.AspNetCore.Mvc;
using ProductDemoApp.Models;
using ProductDemoApp.Services;
using System.Threading.Tasks;

namespace ProductDemoApp.Controllers
{
    // Handles HTTP requests for /Products
    public class ProductsController : Controller
    {
        private readonly ProductService _service;
        public ProductsController(ProductService service) => _service = service;

        // Show all products
        public async Task<IActionResult> Index()
        {
            var products = await _service.GetAllAsync();
            return View(products); // Pass to view
        }

        // Show create form
        public IActionResult Create() => View();

        // Process create form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product p)
        {
            if (!ModelState.IsValid) return View(p);
            await _service.AddAsync(p);
            return RedirectToAction(nameof(Index));
        }

        // Show edit form
        public async Task<IActionResult> Edit(int id)
        {
            var prod = await _service.GetByIdAsync(id);
            if (prod == null) return NotFound();
            return View(prod);
        }

        // Process edit form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product p)
        {
            if (id != p.Id) return NotFound();
            if (!ModelState.IsValid) return View(p);
            await _service.UpdateAsync(p);
            return RedirectToAction(nameof(Index));
        }

        // Show details
        public async Task<IActionResult> Details(int id)
        {
            var prod = await _service.GetByIdAsync(id);
            if (prod == null) return NotFound();
            return View(prod);
        }

        // Show delete confirmation
        public async Task<IActionResult> Delete(int id)
        {
            var prod = await _service.GetByIdAsync(id);
            if (prod == null) return NotFound();
            return View(prod);
        }

        // Execute delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
