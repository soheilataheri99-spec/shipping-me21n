namespace ShippingAPI.Models;

public enum POStatus
{
    Draft = 0,
    Confirmed = 1,
    Shipped = 2,
    Received = 3,
    Cancelled = 4
}

public class PurchaseOrder
{
    public int Id { get; set; }
    public string PONumber { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public DateTime DueDate { get; set; }
    public POStatus Status { get; set; } = POStatus.Draft;
    public string? Notes { get; set; }

    public int VendorId { get; set; }
    public Vendor Vendor { get; set; } = null!;

    public ICollection<POItem> Items { get; set; } = new List<POItem>();

    public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
}
