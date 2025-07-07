namespace Kawa.ProductService.Api.Models
{
    public class ProductMessage
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? Action { get; set; }
        public string? Content { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
