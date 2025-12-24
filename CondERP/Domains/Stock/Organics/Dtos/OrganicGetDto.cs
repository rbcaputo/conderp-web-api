using CondERP.Domains.Companies.Suppliers.Dtos;
using CondERP.Resources.Types;

namespace CondERP.Domains.Stock.Organics.Dtos
{
  public class OrganicGetDto
  {
    public string PublicId { get; set; } = string.Empty;

    public string? StorageCode { get; set; }

    public OrganicType OrganicType { get; set; }

    public OrganicSubtype OrganicSubtype { get; set; }

    public string? Origin { get; set; }

    public double Amount { get; set; }

    public DateOnly? ReceiptDate { get; set; }

    public SupplierGetDto? Supplier { get; set; }

    public DateOnly? ProcessDate { get; set; }

    public OrganicGetDto? Organic { get; set; }

    public string? Notes { get; set; }
  }
}
