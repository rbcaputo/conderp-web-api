using CondERP.Authentication.Dtos;

namespace CondERP.Authentication.Services
{
  public interface IAuthenticationService
  {
    public Task<AuthenticationResultDto> UserLoginAsync(UserLoginDto userLoginDto, CancellationToken cancellationToken);
  }
}
