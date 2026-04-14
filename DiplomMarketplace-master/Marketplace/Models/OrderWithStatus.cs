namespace Marketplace.Models
{
    public class OrderWithStatus
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? StatusDate { get; set; }
        public List<PresentCard> Products { get; set; } = new();
        public List<int> Quantities { get; set; } = new();
        public List<string> ItemStatuses { get; set; } = new();
        public List<bool> CanCancelItems { get; set; } = new();
    }
}
