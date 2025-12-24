using CondERP.Domains.Companies.Suppliers.Mappers;
using CondERP.Domains.Companies.Suppliers.Models;
using CondERP.Domains.Stock.Packaging.Dtos;
using CondERP.Domains.Stock.Packaging.Models;

namespace CondERP.Domains.Stock.Packaging.Mappers
{
  public static class PackagingMapper
  {
    public static PackagingModel MapPackagingPostDtoToModelAsync(PackagingPostDto packagingPostDto, SupplierModel supplierModel)
    {
      return new()
      {
        StorageCode = packagingPostDto.StorageCode,
        PackagingType = packagingPostDto.PackagingType,
        Amount = packagingPostDto.Amount,
        ReceiptDate = DateOnly.FromDateTime(DateTime.UtcNow),
        SupplierPublicId = packagingPostDto.SupplierPublicId,
        Supplier = supplierModel,
        Notes = packagingPostDto.Notes
      };
    }

    public static void MapPackagingPutDtoToModel(PackagingPutDto packagingPutDto, PackagingModel packagingModel)
    {
      packagingModel.StorageCode = packagingPutDto.StorageCode;
      packagingModel.Amount = packagingPutDto.Amount;
      packagingModel.Notes = packagingPutDto.Notes;
    }

    public static PackagingGetDto MapPackagingModelToGetDto(PackagingModel packagingModel)
    {
      return new()
      {
        PublicId = packagingModel.PublicId,
        StorageCode = packagingModel.StorageCode,
        PackagingType = packagingModel.PackagingType,
        Amount = packagingModel.Amount,
        ReceiptDate = packagingModel.ReceiptDate,
        Supplier = packagingModel.Supplier == null
          ? null
          : SupplierMapper.MapSupplierModelToGetDto(packagingModel.Supplier),
        Notes = packagingModel.Notes
      };
    }
  }
}
