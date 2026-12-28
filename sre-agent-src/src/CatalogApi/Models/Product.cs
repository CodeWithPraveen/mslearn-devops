namespace CatalogApi.Models;

public class Product
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string? AvailabilityLabel => Stock <= 0 ? "Out of Stock" : null;
    public string? AvailabilityBadgeClass => Stock <= 0 ? "badge bg-secondary" : null;
}
