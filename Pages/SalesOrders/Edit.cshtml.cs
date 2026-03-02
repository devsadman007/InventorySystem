using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using InventorySystem.Models;
using InventorySystem.Services.Interfaces;
using System.Text.Json;

namespace InventorySystem.Pages.SalesOrders
{
    public class EditModel : PageModel
    {
        private readonly ISalesOrderService _salesOrderService;
        private readonly IProductService _productService;

        public EditModel(ISalesOrderService salesOrderService, IProductService productService)
        {
            _salesOrderService = salesOrderService;
            _productService = productService;
        }

        [BindProperty]
        public SalesOrder SalesOrder { get; set; } = new();

        [BindProperty]
        public string ItemsJson { get; set; } = string.Empty;

        public List<Product> Products { get; set; } = new();
        public List<OrderItemDto> ExistingItems { get; set; } = new();

        // Load existing order and products
        public async Task<IActionResult> OnGetAsync(int id)
        {
            SalesOrder = await _salesOrderService.GetSalesOrderByIdAsync(id);
            if (SalesOrder == null) return NotFound();

            Products = (await _productService.GetAllProductsAsync()).ToList();

            ExistingItems = SalesOrder.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList();

            return Page();
        }

        // Handle form submission
        public async Task<IActionResult> OnPostAsync(int id)
        {
            Products = (await _productService.GetAllProductsAsync()).ToList();
            var existingOrder = await _salesOrderService.GetSalesOrderByIdAsync(id);
            if (existingOrder == null) return NotFound();

            if (string.IsNullOrEmpty(ItemsJson))
            {
                ModelState.AddModelError("", "Add at least one product.");
                return Page();
            }

            List<OrderItemDto> itemsDto;
            try
            {
                itemsDto = JsonSerializer.Deserialize<List<OrderItemDto>>(ItemsJson);
            }
            catch
            {
                ModelState.AddModelError("", "Invalid items JSON.");
                return Page();
            }

            if (itemsDto == null || itemsDto.Count == 0)
            {
                ModelState.AddModelError("", "Add at least one product.");
                return Page();
            }

            var orderItems = new List<SalesOrderItem>();
            foreach (var dto in itemsDto)
            {
                var product = await _productService.GetProductByIdAsync(dto.ProductId);
                if (product == null)
                {
                    ModelState.AddModelError("", $"Product {dto.ProductId} not found.");
                    return Page();
                }
                if (dto.Quantity > product.QuantityInStock)
                {
                    ModelState.AddModelError("", $"Insufficient stock for {product.Name}.");
                    return Page();
                }

                orderItems.Add(new SalesOrderItem
                {
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    UnitPrice = dto.UnitPrice,
                    TotalPrice = dto.Quantity * dto.UnitPrice
                });
            }

            // Update order fields
            existingOrder.CustomerName = SalesOrder.CustomerName;
            existingOrder.CustomerEmail = SalesOrder.CustomerEmail;
            existingOrder.CustomerPhone = SalesOrder.CustomerPhone;
            existingOrder.Notes = SalesOrder.Notes;
            existingOrder.OrderDate = SalesOrder.OrderDate;
            existingOrder.TotalAmount = orderItems.Sum(i => i.TotalPrice);

            // Update in DB
            var result = await _salesOrderService.UpdateSalesOrderAsync(existingOrder, orderItems);
            if (result.Success)
            {
                TempData["SuccessMessage"] = $"Order {existingOrder.OrderNumber} updated successfully!";
                return RedirectToPage("./Edit", new { id });
            }
            else
            {
                ModelState.AddModelError("", result.Message);
                return Page();
            }
        }
    }

    // DTO for JS serialization
}