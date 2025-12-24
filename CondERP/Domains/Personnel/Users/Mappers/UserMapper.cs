using CondERP.Domains.Personnel.Users.Dtos;
using CondERP.Domains.Personnel.Users.Models;

namespace CondERP.Domains.Personnel.Users.Mappers
{
  public static class UserMapper
  {
    public static UserModel MapUserPostDtoToModel(UserPostDto userPostDto)
    {
      return new()
      {
        Name = userPostDto.Name,
        Cpf = userPostDto.Cpf,
        Phone = userPostDto.Phone,
        WhatsApp = userPostDto.WhatsApp,
        Email = userPostDto.Email,
        Street = userPostDto.Street,
        Number = userPostDto.Number,
        Complement = userPostDto.Complement,
        District = userPostDto.District,
        City = userPostDto.City,
        State = userPostDto.State,
        PostalCode = userPostDto.PostalCode,
        UserType = userPostDto.UserType
      };
    }

    public static void MapUserPutDtoToModel(UserPutDto userPutDto, UserModel userModel)
    {
      userModel.Name = userPutDto.Name;
      userModel.Cpf = userPutDto.Cpf;
      userModel.Phone = userPutDto.Phone;
      userModel.WhatsApp = userPutDto.WhatsApp;
      userModel.Email = userPutDto.Email;
      userModel.Street = userPutDto.Street;
      userModel.Number = userPutDto.Number;
      userModel.Complement = userPutDto.Complement;
      userModel.District = userPutDto.District;
      userModel.City = userPutDto.City;
      userModel.State = userPutDto.State;
      userModel.PostalCode = userPutDto.PostalCode;
      userModel.UserType = userPutDto.UserType;
    }

    public static UserGetDto MapUserModelToGetDto(UserModel userModel)
    {
      return new()
      {
        PublicId = userModel.PublicId,
        Name = userModel.Name,
        Cpf = userModel.Cpf,
        Phone = userModel.Phone,
        WhatsApp = userModel.WhatsApp,
        Email = userModel.Email,
        Street = userModel.Street,
        Number = userModel.Number,
        Complement = userModel.Complement,
        District = userModel.District,
        City = userModel.City,
        State = userModel.State,
        PostalCode = userModel.PostalCode,
        UserType = userModel.UserType
      };
    }
  }
}
