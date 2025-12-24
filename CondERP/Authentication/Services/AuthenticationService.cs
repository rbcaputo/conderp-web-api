using CondERP.Authentication.Dtos;
using CondERP.Common.Utilities;
using CondERP.Data;
using CondERP.Domains.Personnel.Users.Models;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CondERP.Authentication.Services
{
  public class AuthenticationService(
    DataContext dataContext,
    IPasswordHasher<UserModel> passwordHasher,
    IConfiguration configuration,
    ILogger<AuthenticationService> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : IAuthenticationService
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;

    public async Task<AuthenticationResultDto> UserLoginAsync(UserLoginDto userLoginDto, CancellationToken cancellationToken)
    {
      try
      {
        // Retrieve <UserModel> from database if found, otherwise throw exception.
        UserModel userModel = await dataContext.Users
          .SingleOrDefaultAsync(u => EF.Functions.Like(u.Email, $"{userLoginDto.Username}%"), cancellationToken)
            ?? throw new InvalidUsernameException(stringLocalizer["InvalidUsernameException", userLoginDto.Username]);

        // Verify {userLoginDto} password legitimacy.
        if (passwordHasher.VerifyHashedPassword(userModel, userModel.PasswordHash, userLoginDto.Password) == PasswordVerificationResult.Failed)
          throw new InvalidPasswordException(stringLocalizer["InvalidPasswordException"]);

        return new AuthenticationResultDto { Token = GenerateJwtToken(userModel) };
      }
      catch (Exception e)
      {
        // Log exception and re-throw to controller layer.
        logger.LogError(e, "{ExceptionType} in method UserLoginAsync(UserLoginDto) | DTO: {@UserLoginDto}", _typeGetter(e), userLoginDto);
        throw;
      }
    }

    // Helper methods.
    private string GenerateJwtToken(UserModel userModel)
    {
      return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
        issuer: configuration["Jwt:Issuer"],
        audience: configuration["Jwt:Audience"],
        claims:
        [
          new Claim(ClaimTypes.NameIdentifier, userModel.PublicId),
          new Claim(ClaimTypes.Email, userModel.Email),
          new Claim(ClaimTypes.Name, userModel.Name),
          new Claim(ClaimTypes.Role, userModel.UserType.ToString())
        ],
        expires: DateTime.UtcNow.AddMinutes(60),
        signingCredentials: new(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)), SecurityAlgorithms.HmacSha256)
      ));
    }
  }
}
