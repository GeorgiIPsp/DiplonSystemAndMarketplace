namespace Marketplace.Models
{
    public class OrderStatusHistory
    {
        public string StatusName { get; set; } = string.Empty;
        public DateTime? DataEdit { get; set; }
        public string? Comment { get; set; }
    }
}
