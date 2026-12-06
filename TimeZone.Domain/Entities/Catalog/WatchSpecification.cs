using TimeZone.Domain.Enums;

namespace TimeZone.Domain.Entities.Catalog;

public class WatchSpecification
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string MovementType { get; set; } = string.Empty;
    public string? CaseMaterial { get; set; }
    public string? StrapMaterial { get; set; }
    public string? DialColor { get; set; }
    public decimal? CaseDiameterMm { get; set; }
    public string? WaterResistance { get; set; }
    public string? GlassType { get; set; }
    public Gender? Gender { get; set; }
}