using CondERP.Domains.Stock.Organics.Mappers;
using CondERP.Domains.Stock.Organics.Models;
using CondERP.Domains.Stock.Packaging.Mappers;
using CondERP.Domains.Stock.Packaging.Models;
using CondERP.Domains.Stock.Products.Dtos;
using CondERP.Domains.Stock.Products.Models;

namespace CondERP.Domains.Stock.Products.Mappers
{
  public static class ProductMapper
  {
    public static ProductModel MapProductPostDtoToModel(ProductPostDto productPostDto, OrganicModel organicModel, PackagingModel packagingModel)
    {
      return new()
      {
        StorageCode = productPostDto.StorageCode,
        ProductType = productPostDto.ProductType,
        Amount = productPostDto.Amount,
        PackingDate = DateOnly.FromDateTime(DateTime.UtcNow),
        ExpirationDate = productPostDto.ExpirationDate,
        Barcode = productPostDto.Barcode,
        OrganicPublicId = productPostDto.OrganicPublicId,
        Organic = organicModel,
        PackagingPublicId = productPostDto.PackagingPublicId,
        Packaging = packagingModel,
        Notes = productPostDto.Notes
      };
    }

    public static void MapProductPutDtoToModel(ProductPutDto productPutDto, ProductModel productModel)
    {
      productModel.StorageCode = productPutDto.StorageCode;
      productModel.Amount = productPutDto.Amount;
      productModel.ExpirationDate = productPutDto.ExpirationDate;
      productModel.Barcode = productPutDto.Barcode;
      productModel.Notes = productPutDto.Notes;
    }

    public static ProductGetDto MapProductModelToGetDto(ProductModel productModel)
    {
      return new()
      {
        PublicId = productModel.PublicId,
        StorageCode = productModel.StorageCode,
        ProductType = productModel.ProductType,
        ProductSubtype = productModel.Organic?.OrganicSubtype,
        Amount = productModel.Amount,
        PackingDate = productModel.PackingDate,
        ExpirationDate = productModel.ExpirationDate,
        Barcode = productModel.Barcode,
        Organic = productModel.Organic == null
          ? null
          : OrganicMapper.MapOrganicModelToGetDto(productModel.Organic),
        Packaging = productModel.Packaging == null
          ? null
          : PackagingMapper.MapPackagingModelToGetDto(productModel.Packaging),
        Notes = productModel.Notes
      };
    }
  }
}
