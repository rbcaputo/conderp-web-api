using CondERP.Domains.Companies.Suppliers.Dtos;
using CondERP.Resources.Types;

namespace CondERP.Domains.Orders.Buys.Dtos
{
  public class BuyGetDto
  {
    public string PublicId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public BuyType BuyType { get; set; }

    public int BuySubtype { get; set; }

    public OrganicSubtype? OrganicSubtype { get; set; }

    public double Amount { get; set; }

    public DateOnly OpenDate { get; set; }

    public OrderStatus Status { get; set; }

    public DateOnly? CloseDate { get; set; }

    public SupplierGetDto? Supplier { get; set; }

    public decimal? Price { get; set; }

    public string? Notes { get; set; }
  }
}
