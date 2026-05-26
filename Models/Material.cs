namespace ShippingAPI.Models;

public class Material
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;  // pcs, kg, m, liter

    public ICollection<POItem> POItems { get; set; } = new List<POItem>();
}
