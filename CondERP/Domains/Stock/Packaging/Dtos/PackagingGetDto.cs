using CondERP.Domains.Companies.Suppliers.Dtos;
using CondERP.Resources.Types;

namespace CondERP.Domains.Stock.Packaging.Dtos
{
  public class PackagingGetDto
  {
    public string PublicId { get; set; } = string.Empty;

    public string? StorageCode { get; set; }

    public PackagingType PackagingType { get; set; }

    public double Amount { get; set; }

    public DateOnly ReceiptDate { get; set; }

    public SupplierGetDto? Supplier { get; set; }

    public string? Notes { get; set; }
  }
}
