using CondERP.Domains.Stock.Organics.Dtos;
using CondERP.Domains.Stock.Packaging.Dtos;
using CondERP.Resources.Types;

namespace CondERP.Domains.Stock.Products.Dtos
{
  public class ProductGetDto
  {
    public string PublicId { get; set; } = string.Empty;

    public string? StorageCode { get; set; }

    public ProductType ProductType { get; set; }

    public OrganicSubtype? ProductSubtype { get; set; }

    public double Amount { get; set; }

    public DateOnly PackingDate { get; set; }

    public DateOnly? ExpirationDate { get; set; }

    public string? Barcode { get; set; }

    public OrganicGetDto? Organic { get; set; }

    public PackagingGetDto? Packaging { get; set; }

    public string? Notes { get; set; }
  }
}
