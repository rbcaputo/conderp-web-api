using CondERP.Domains.Companies.Suppliers.Mappers;
using CondERP.Domains.Companies.Suppliers.Models;
using CondERP.Domains.Orders.Buys.Dtos;
using CondERP.Domains.Orders.Buys.Models;

namespace CondERP.Domains.Orders.Buys.Mappers
{
  public static class BuyMapper
  {
    public static BuyModel MapBuyPostDtoToModel(BuyPostDto buyPostDto, string sessionUserName)
    {
      return new()
      {
        Name = sessionUserName,
        BuyType = buyPostDto.BuyType,
        BuySubtype = buyPostDto.BuySubtype,
        OrganicSubtype = buyPostDto.OrganicSubtype,
        Amount = buyPostDto.Amount,
        OpenDate = DateOnly.FromDateTime(DateTime.UtcNow),
        Status = OrderStatus.Open,
        Notes = buyPostDto.Notes
      };
    }

    public static void MapBuyPutDtoToModel(BuyPutDto buyPutDto, BuyModel buyModel, SupplierModel? supplierModel = null)
    {
      try
      {

        buyModel.Status = buyPutDto.Status;
        buyModel.CloseDate = buyPutDto.Status == OrderStatus.Open
          ? null
          : DateOnly.FromDateTime(DateTime.UtcNow);
        buyModel.Price = buyPutDto.Price;
        buyModel.SupplierPublicId = buyPutDto.SupplierPublicId;
        buyModel.Supplier = supplierModel;
        buyModel.Notes = buyPutDto.Notes;

      }
      catch
      {
        throw;
      }
    }

    public static BuyGetDto MapBuyModelToGetDto(BuyModel buyModel)
    {
      return new()
      {
        PublicId = buyModel.PublicId,
        Name = buyModel.Name,
        BuyType = buyModel.BuyType,
        BuySubtype = buyModel.BuySubtype,
        OrganicSubtype = buyModel.OrganicSubtype,
        Amount = buyModel.Amount,
        OpenDate = buyModel.OpenDate,
        Status = buyModel.Status,
        CloseDate = buyModel.CloseDate,
        Supplier = buyModel.Supplier == null
          ? null
          // Map {buyModel} [Supplier] value to <SupplierGetDto>.
          : SupplierMapper.MapSupplierModelToGetDto(buyModel.Supplier),
        Price = buyModel.Price,
        Notes = buyModel.Notes
      };
    }
  }
}
