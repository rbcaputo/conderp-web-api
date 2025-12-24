using CondERP.Domains.Orders.Production.Dtos;
using CondERP.Domains.Orders.Production.Models;
using CondERP.Domains.Stock.Organics.Mappers;
using CondERP.Domains.Stock.Organics.Models;
using CondERP.Domains.Stock.Packaging.Models;
using CondERP.Domains.Stock.Products.Mappers;

namespace CondERP.Domains.Orders.Production.Mappers
{
  public static class ProductionMapper
  {
    public static ProductionModel MapProductionPostDtoToModelAsync(ProductionPostDto productionPostDto, string name, OrganicModel organicModel, PackagingModel? packagingModel)
    {
      return new()
      {
        Name = name,
        ProductionType = productionPostDto.ProductionType,
        StorageCode = productionPostDto.StorageCode,
        Amount = productionPostDto.Amount,
        OpenDate = DateOnly.FromDateTime(DateTime.UtcNow),
        Status = OrderStatus.Open,
        OrganicPublicId = productionPostDto.OrganicPublicId,
        Organic = organicModel,
        ProductType = productionPostDto.ProductType,
        PackagingPublicId = productionPostDto.PackagingPublicId,
        Packaging = packagingModel,
        Notes = productionPostDto.Notes
      };
    }

    public static void MapProductionPutDtoToModel(ProductionPutDto productionPutDto, ProductionModel productionModel)
    {
      productionModel.Status = productionPutDto.Status;
      productionModel.StorageCode = productionPutDto.StorageCode;
      productionModel.Notes = productionPutDto.Notes;
    }

    public static ProductionGetDto MapProductionModelToGetDto(ProductionModel productionModel)
    {
      return new()
      {
        PublicId = productionModel.PublicId,
        Status = productionModel.Status,
        OpenDate = productionModel.OpenDate,
        CloseDate = productionModel.CloseDate,
        Name = productionModel.Name,
        ProductionType = productionModel.ProductionType,
        Amount = productionModel.Amount,
        StorageCode = productionModel.StorageCode,
        Organic = productionModel.Organic == null
          ? null
          : OrganicMapper.MapOrganicModelToGetDto(productionModel.Organic),
        ProcessedOrganic = productionModel.ProcessedOrganic == null
          ? null
          : OrganicMapper.MapOrganicModelToGetDto(productionModel.ProcessedOrganic),
        ProcessedProduct = productionModel.ProcessedProduct == null
          ? null
          : ProductMapper.MapProductModelToGetDto(productionModel.ProcessedProduct),
        Notes = productionModel.Notes
      };
    }
  }
}