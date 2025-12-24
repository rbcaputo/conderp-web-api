using CondERP.Domains.Companies.Customers.Dtos;
using CondERP.Domains.Stock.Products.Dtos;

namespace CondERP.Domains.Orders.Sales.Dtos
{
  public class SaleGetDto
  {
    public string PublicId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public CustomerGetDto? Customer { get; set; }

    public ProductGetDto? Product { get; set; }

    public double Amount { get; set; }

    public decimal Price { get; set; }

    public DateOnly OpenDate { get; set; }

    public OrderStatus Status { get; set; }

    public DateOnly? CloseDate { get; set; }

    public string? Notes { get; set; }
  }
}
