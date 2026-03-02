using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using InventorySystem.Services.Interfaces;

namespace InventorySystem.Pages.Stock
{
    public class AddStockModel : PageModel
    {
        private readonly IStockService _stockService;
        private readonly IProductService _productService;

        public AddStockModel(IStockService stockService, IProductService productService)
        {
            _stockService = stockService;
            _productService = productService;
        }

        [BindProperty]
        public int ProductId { get; set; }

        [BindProperty]
        public int Quantity { get; set; }

        [BindProperty]
        public string? Notes { get; set; }

        public List<ProductSelectItem> ProductSelectList { get; set; } = new();
        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public class ProductSelectItem
        {
            public string Value { get; set; } = string.Empty;
            public string Text { get; set; } = string.Empty;
            public int CurrentStock { get; set; }
            public int MinimumLevel { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadProductsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadProductsAsync();
                ErrorMessage = "Please fill in all required fields correctly.";
                return Page();
            }

            if (ProductId <= 0)
            {
                await LoadProductsAsync();
                ErrorMessage = "Please select a product.";
                return Page();
            }

            if (Quantity <= 0)
            {
                await LoadProductsAsync();
                ErrorMessage = "Quantity must be greater than zero.";
                return Page();
            }

            var product = await _productService.GetProductByIdAsync(ProductId);
            if (product == null)
            {
                await LoadProductsAsync();
                ErrorMessage = "Selected product does not exist.";
                return Page();
            }

            try
            {
                bool success = await _stockService.AddStockAsync(ProductId, Quantity, Notes ?? string.Empty);

                if (success)
                {
                    SuccessMessage = $"Stock added successfully to {product.Name}";
                    // reload products to update stock display
                    await LoadProductsAsync();
                    return Page();
                }
                else
                {
                    await LoadProductsAsync();
                    ErrorMessage = "Failed to add stock. Please try again.";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                await LoadProductsAsync();
                ErrorMessage = $"An error occurred: {ex.Message}";
                return Page();
            }
        }

        private async Task LoadProductsAsync()
        {
            var products = await _productService.GetAllProductsAsync();
            ProductSelectList = products.Select(p => new ProductSelectItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Name} (SKU: {p.SKU})",
                CurrentStock = p.QuantityInStock,
                MinimumLevel = p.MinimumStockLevel
            }).ToList();
        }
    }
}