using CondERP.Domains.Stock.Organics.Dtos;
using CondERP.Domains.Stock.Products.Dtos;
using CondERP.Resources.Types;

namespace CondERP.Domains.Orders.Production.Dtos
{
  public class ProductionGetDto
  {
    public string PublicId { get; set; } = string.Empty;

    public OrderStatus Status { get; set; }
    
    public DateOnly OpenDate { get; set; }

    public DateOnly? CloseDate { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public ProductionType ProductionType { get; set; }
    
    public double Amount { get; set; }

    public string? StorageCode { get; set; }

    public OrganicGetDto? Organic { get; set; }

    // In case <ProductionPostDto> [ProductionType] value is "Organic".
    public OrganicGetDto? ProcessedOrganic { get; set; }

    // In case <ProductionPostDto> [ProductionType] value is "Product".
    public ProductGetDto? ProcessedProduct { get; set; }

    public string? Notes { get; set; }
  }
}
