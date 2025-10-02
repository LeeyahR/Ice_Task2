using Ice_Task2.Models;
using Ice_Task2.Service;
using Microsoft.AspNetCore.Mvc;

namespace Ice_Task2.Controllers
{
    public class ProductsController : Controller
    {
        private readonly TableStorageService _tableService;

        public ProductsController()
        {
            _tableService = new TableStorageService();
        }

        public async Task<IActionResult> IndexAsync()
        {
            var products = await _tableService.GetProductsByCategoryAsync("gear-surf-surfboards");
            return View(products);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            product.PartitionKey = "gear-surf-surfboards";
            product.RowKey = Guid.NewGuid().ToString();

            await _tableService.AddOrUpdateProductAsync(product);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(string partitionKey, string rowKey)
        {
            var product = await _tableService.GetProductAsync(partitionKey, rowKey);
            return View(product);
        }

        
    }
}
