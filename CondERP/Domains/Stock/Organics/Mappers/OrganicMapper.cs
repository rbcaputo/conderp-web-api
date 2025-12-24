using CondERP.Domains.Companies.Suppliers.Mappers;
using CondERP.Domains.Companies.Suppliers.Models;
using CondERP.Domains.Stock.Organics.Dtos;
using CondERP.Domains.Stock.Organics.Models;

namespace CondERP.Domains.Stock.Organics.Mappers
{
  public static class OrganicMapper
  {
    public static OrganicModel MapOrganicPostDtoToModel(OrganicPostDto organicPostDto, SupplierModel? supplierModel = null, OrganicModel? organicModel = null)
    {
      return new()
      {
        StorageCode = organicPostDto.StorageCode,
        OrganicType = organicPostDto.OrganicType,
        OrganicSubtype = organicPostDto.OrganicSubtype,
        Origin = organicPostDto.Origin,
        Amount = organicPostDto.Amount,
        ReceiptDate = organicPostDto.SupplierPublicId == null
          ? null
          : DateOnly.FromDateTime(DateTime.UtcNow),
        SupplierPublicId = organicPostDto.SupplierPublicId,
        Supplier = supplierModel,
        ProcessDate = organicPostDto.OrganicPublicId == null
          ? null
          : DateOnly.FromDateTime(DateTime.UtcNow),
        OrganicPublicId = organicPostDto.OrganicPublicId,
        Organic = organicModel,
        Notes = organicPostDto.Notes
      };
    }

    public static void MapOrganicPutDtoToModel(OrganicPutDto organicPutDto, OrganicModel organicModel)
    {
      organicModel.StorageCode = organicPutDto.StorageCode;
      organicModel.Amount = organicPutDto.Amount;
      organicModel.Notes = organicPutDto.Notes;
    }

    public static OrganicGetDto MapOrganicModelToGetDto(OrganicModel organicModel)
    {
      return new()
      {
        PublicId = organicModel.PublicId,
        StorageCode = organicModel.StorageCode,
        OrganicType = organicModel.OrganicType,
        OrganicSubtype = organicModel.OrganicSubtype,
        Origin = organicModel.Origin,
        Amount = organicModel.Amount,
        ReceiptDate = organicModel.ReceiptDate,
        Supplier = organicModel.Supplier == null
          ? null
          // Map {organicModel} [Supplier] value to <SupplierGetDto>.
          : SupplierMapper.MapSupplierModelToGetDto(organicModel.Supplier),
        ProcessDate = organicModel.ProcessDate,
        Organic = organicModel.Organic == null
          ? null
          // Map {organicModel} [Organic] value to <OrganicGetDto>.
          : MapOrganicModelToGetDto(organicModel.Organic),
        Notes = organicModel.Notes
      };
    }
  }
}
