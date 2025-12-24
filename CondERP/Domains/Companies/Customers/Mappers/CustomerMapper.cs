using CondERP.Domains.Companies.Customers.Dtos;
using CondERP.Domains.Companies.Customers.Models;

namespace CondERP.Domains.Companies.Customers.Mappers
{
  public static class CustomerMapper
  {
    public static CustomerModel MapCustomerPostDtoToModel(CustomerPostPutDto customerPostDto)
    {
      return new()
      {
        Name = customerPostDto.Name,
        Cnpj = customerPostDto.Cnpj,
        Phone = customerPostDto.Phone,
        WhatsApp = customerPostDto.WhatsApp,
        Email = customerPostDto.Email,
        Website = customerPostDto.Website,
        Street = customerPostDto.Street,
        Number = customerPostDto.Number,
        Complement = customerPostDto.Complement,
        District = customerPostDto.District,
        City = customerPostDto.City,
        State = customerPostDto.State,
        PostalCode = customerPostDto.PostalCode,
        Notes = customerPostDto.Notes
      };
    }

    public static void MapCustomerPutDtoToModel(CustomerPostPutDto customerPutDto, CustomerModel customerModel)
    {
      customerModel.Name = customerPutDto.Name;
      customerModel.Cnpj = customerPutDto.Cnpj;
      customerModel.Phone = customerPutDto.Phone;
      customerModel.WhatsApp = customerPutDto.WhatsApp;
      customerModel.Email = customerPutDto.Email;
      customerModel.Website = customerPutDto.Website;
      customerModel.Street = customerPutDto.Street;
      customerModel.Number = customerPutDto.Number;
      customerModel.Complement = customerPutDto.Complement;
      customerModel.District = customerPutDto.District;
      customerModel.City = customerPutDto.City;
      customerModel.State = customerPutDto.State;
      customerModel.PostalCode = customerPutDto.PostalCode;
      customerModel.Notes = customerPutDto.Notes;
    }

    public static CustomerGetDto MapCustomerModelToGetDto(CustomerModel customerModel)
    {
      return new()
      {
        PublicId = customerModel.PublicId,
        Name = customerModel.Name,
        Cnpj = customerModel.Cnpj,
        Phone = customerModel.Phone,
        WhatsApp = customerModel.WhatsApp,
        Email = customerModel.Email,
        Website = customerModel.Website,
        Street = customerModel.Street,
        Number = customerModel.Number,
        Complement = customerModel.Complement,
        District = customerModel.District,
        City = customerModel.City,
        State = customerModel.State,
        PostalCode = customerModel.PostalCode,
        Notes = customerModel.Notes
      };
    }
  }
}
