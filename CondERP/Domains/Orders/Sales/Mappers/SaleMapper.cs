using CondERP.Domains.Companies.Customers.Mappers;
using CondERP.Domains.Companies.Customers.Models;
using CondERP.Domains.Orders.Sales.Dtos;
using CondERP.Domains.Orders.Sales.Models;
using CondERP.Domains.Stock.Products.Mappers;
using CondERP.Domains.Stock.Products.Models;

namespace CondERP.Domains.Orders.Sales.Mappers
{
  public static class SaleMapper
  {
    public static SaleModel MapSalePostDtoToModelAsync(SalePostDto salePostDto, string name, CustomerModel customerModel, ProductModel productModel)
    {
      return new()
      {
        Name = name,
        CustomerPublicId = salePostDto.CustomerPublicId,
        Customer = customerModel,
        ProductPublicId = salePostDto.ProductPublicId,
        Product = productModel,
        Amount = salePostDto.Amount,
        Price = salePostDto.Price,
        OpenDate = DateOnly.FromDateTime(DateTime.UtcNow),
        Status = OrderStatus.Open,
        Notes = salePostDto.Notes
      };
    }

    public static void MapSalePutDtoToModel(SalePutDto salePutDto, SaleModel saleModel)
    {
      saleModel.Status = salePutDto.Status;
      saleModel.Amount = salePutDto.Amount;
      saleModel.Price = salePutDto.Price;
      saleModel.CloseDate = salePutDto.Status == OrderStatus.Open
        ? null
        : DateOnly.FromDateTime(DateTime.UtcNow);
      saleModel.Notes = salePutDto.Notes;
    }

    public static SaleGetDto MapSaleModelToGetDto(SaleModel saleModel)
    {
      return new()
      {
        PublicId = saleModel.PublicId,
        Name = saleModel.Name,
        Customer = saleModel.Customer == null
          ? null
          : CustomerMapper.MapCustomerModelToGetDto(saleModel.Customer),
        Product = saleModel.Product == null
          ? null
          : ProductMapper.MapProductModelToGetDto(saleModel.Product),
        Amount = saleModel.Amount,
        Price = saleModel.Price,
        OpenDate = saleModel.OpenDate,
        Status = saleModel.Status,
        CloseDate = saleModel.CloseDate,
        Notes = saleModel.Notes
      };
    }
  }
}
