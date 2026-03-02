using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using InventorySystem.Services.Interfaces;

namespace InventorySystem.Pages.Stock
{
    public class EditStockModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly IStockService _stockService;

        public EditStockModel(IProductService productService,
                              IStockService stockService)
        {
            _productService = productService;
            _stockService = stockService;
        }

        [BindProperty]
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;
        public int OldStock { get; set; }

        [BindProperty]
        public int NewStock { get; set; }

        [BindProperty]
        public string Notes { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
                return NotFound();

            ProductId = product.Id;
            ProductName = product.Name;
            OldStock = product.QuantityInStock;
            NewStock = product.QuantityInStock;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var product = await _productService.GetProductByIdAsync(ProductId);

            if (product == null)
            {
                ErrorMessage = "Product not found.";
                return Page();
            }

            if (NewStock < 0)
            {
                ErrorMessage = "Stock cannot be negative.";
                return Page();
            }

            try
            {
                int difference = NewStock - product.QuantityInStock;

                bool success = await _stockService.UpdateStockDirectAsync(
                    ProductId,
                    difference,
                    Notes
                );

                if (success)
                {
                    // RELOAD PRODUCT AFTER UPDATE
                    var updatedProduct = await _productService.GetProductByIdAsync(ProductId);

                    ProductName = updatedProduct!.Name;
                    OldStock = updatedProduct.QuantityInStock;
                    NewStock = updatedProduct.QuantityInStock;

                    SuccessMessage = "Stock updated successfully.";
                }
                else
                {
                    ErrorMessage = "Failed to update stock.";
                }

                return Page();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                return Page();
            }
        }
    }
}