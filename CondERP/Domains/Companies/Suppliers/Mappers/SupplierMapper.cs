using CondERP.Domains.Companies.Suppliers.Dtos;
using CondERP.Domains.Companies.Suppliers.Models;

namespace CondERP.Domains.Companies.Suppliers.Mappers
{
  public class SupplierMapper
  {
    public static SupplierModel MapSupplierPostDtoToModel(SupplierPostPutDto supplierPostDto)
    {
      return new()
      {
        Name = supplierPostDto.Name,
        Cnpj = supplierPostDto.Cnpj,
        Phone = supplierPostDto.Phone,
        WhatsApp = supplierPostDto.WhatsApp,
        Email = supplierPostDto.Email,
        Website = supplierPostDto.Website,
        Street = supplierPostDto.Street,
        Number = supplierPostDto.Number,
        Complement = supplierPostDto.Complement,
        District = supplierPostDto.District,
        City = supplierPostDto.City,
        State = supplierPostDto.State,
        PostalCode = supplierPostDto.PostalCode,
        Notes = supplierPostDto.Notes
      };
    }

    public static void MapSupplierPutDtoToModel(SupplierPostPutDto supplierPutDto, SupplierModel supplierModel)
    {
      supplierModel.Name = supplierPutDto.Name;
      supplierModel.Cnpj = supplierPutDto.Cnpj;
      supplierModel.Phone = supplierPutDto.Phone;
      supplierModel.WhatsApp = supplierPutDto.WhatsApp;
      supplierModel.Email = supplierPutDto.Email;
      supplierModel.Website = supplierPutDto.Website;
      supplierModel.Street = supplierPutDto.Street;
      supplierModel.Number = supplierPutDto.Number;
      supplierModel.Complement = supplierPutDto.Complement;
      supplierModel.District = supplierPutDto.District;
      supplierModel.City = supplierPutDto.City;
      supplierModel.State = supplierPutDto.State;
      supplierModel.PostalCode = supplierPutDto.PostalCode;
      supplierModel.Notes = supplierPutDto.Notes;
    }

    public static SupplierGetDto MapSupplierModelToGetDto(SupplierModel supplierModel)
    {
      return new()
      {
        PublicId = supplierModel.PublicId,
        Name = supplierModel.Name,
        Cnpj = supplierModel.Cnpj,
        Phone = supplierModel.Phone,
        WhatsApp = supplierModel.WhatsApp,
        Email = supplierModel.Email,
        Website = supplierModel.Website,
        Street = supplierModel.Street,
        Number = supplierModel.Number,
        Complement = supplierModel.Complement,
        District = supplierModel.District,
        City = supplierModel.City,
        State = supplierModel.State,
        PostalCode = supplierModel.PostalCode,
        Notes = supplierModel.Notes
      };
    }
  }
}
