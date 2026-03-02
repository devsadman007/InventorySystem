using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using InventorySystem.Models;
using InventorySystem.Services.Interfaces;
using System.Text.Json;

namespace InventorySystem.Pages.SalesOrders
{
    public class CreateModel : PageModel
    {
        private readonly ISalesOrderService _salesOrderService;
        private readonly IProductService _productService;

        public CreateModel(ISalesOrderService salesOrderService, IProductService productService)
        {
            _salesOrderService = salesOrderService;
            _productService = productService;
        }

        [BindProperty]
        public SalesOrder SalesOrder { get; set; } = new();

        [BindProperty]
        public string ItemsJson { get; set; } = string.Empty;

        public List<Product> Products { get; set; } = new();

        public async Task OnGetAsync()
        {
            Products = (await _productService.GetAllProductsAsync()).ToList();
            SalesOrder.OrderDate = DateTime.Now;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Products = (await _productService.GetAllProductsAsync()).ToList();

            if (string.IsNullOrEmpty(ItemsJson))
            {
                ModelState.AddModelError("", "Add at least one product.");
                return Page();
            }

            List<OrderItemDto> itemsDto;
            try { itemsDto = JsonSerializer.Deserialize<List<OrderItemDto>>(ItemsJson) ?? new List<OrderItemDto>(); }
            catch { ModelState.AddModelError("", "Invalid items JSON."); return Page(); }

            if (itemsDto.Count == 0) { ModelState.AddModelError("", "Add at least one product."); return Page(); }

            var orderItems = new List<SalesOrderItem>();
            foreach (var dto in itemsDto)
            {
                var product = await _productService.GetProductByIdAsync(dto.ProductId);
                if (product == null) { ModelState.AddModelError("", $"Product {dto.ProductId} not found."); return Page(); }
                if (dto.Quantity > product.QuantityInStock) { ModelState.AddModelError("", $"Insufficient stock for {product.Name}."); return Page(); }

                orderItems.Add(new SalesOrderItem
                {
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    UnitPrice = dto.UnitPrice,
                    TotalPrice = dto.Quantity * dto.UnitPrice
                });
            }

            SalesOrder.TotalAmount = orderItems.Sum(i => i.TotalPrice);
            SalesOrder.OrderNumber = $"SO-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
            SalesOrder.Status = SalesOrderStatus.Pending;

            var result = await _salesOrderService.CreateSalesOrderAsync(SalesOrder, orderItems);
            if (result.Success)
            {
                TempData["SuccessMessage"] = $"Order {result.Order?.OrderNumber} created successfully!";
                return RedirectToPage("./Create");
            }
            else
            {
                ModelState.AddModelError("", result.Message);
                return Page();
            }
        }
    }

    public class OrderItemDto { public int ProductId { get; set; } public int Quantity { get; set; } public decimal UnitPrice { get; set; } }
}