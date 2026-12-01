namespace DistributionSystem.Domain.Entities;

/// <summary>
/// Product snapshots submitted through the public guest order form.
/// Snapshots preserve the exact description, item code and UOM selected at submission time.
/// </summary>
public class GuestQuickRequestItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid QuickRequestId { get; set; }
    public QuickRequest? QuickRequest { get; set; }
    public Guid? ProductId { get; set; }
    public Product? Product { get; set; }
    public string ItemDescription { get; set; } = string.Empty;
    public string ItemCode { get; set; } = string.Empty;
    public string? UOM { get; set; }
    public string? TaxCode { get; set; }
    public decimal? AllIncPrice { get; set; }
    public int Quantity { get; set; }
    public int LineNumber { get; set; }
}
