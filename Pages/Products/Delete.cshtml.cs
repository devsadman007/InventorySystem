using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using InventorySystem.Models;
using InventorySystem.Services.Interfaces;

namespace InventorySystem.Pages.Products
{
    public class DeleteModel : PageModel
    {
        private readonly IProductService _productService;

        public DeleteModel(IProductService productService)
        {
            _productService = productService;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _productService.GetProductByIdAsync(id.Value);
            if (product == null)
            {
                return NotFound();
            }

            Product = product;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Product == null || Product.Id == 0)
                return NotFound();

            var existingProduct = await _productService.GetProductByIdAsync(Product.Id);

            if (existingProduct == null)
                return NotFound();

            await _productService.DeleteProductAsync(Product.Id);

            TempData["SuccessMessage"] = "Product Deleted successfully!";
            return RedirectToPage("./Index");
        }
    }
}
