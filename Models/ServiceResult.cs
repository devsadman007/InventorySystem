namespace InventorySystem.Models
{
    public class ServiceResult
    {
        public bool Success { get; set; } = false;  // Indicates if operation succeeded
        public string Message { get; set; } = "";   // Optional error or info message
        public object? Data { get; set; }           // Optional extra data
        public SalesOrder? Order { get; set; }      // Optional SalesOrder reference
    }
}
