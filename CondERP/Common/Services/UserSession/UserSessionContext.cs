using CondERP.Resources.Languages;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace CondERP.Common.Services.UserSession
{
  public class UserSessionContext(IHttpContextAccessor httpContextAccessor, IStringLocalizer<Language> stringLocalizer) : IUserSessionContext
  {
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IStringLocalizer _stringLocalizer = stringLocalizer;

    public string GetSessionUserName() =>
      _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value
        ?? throw new InvalidDataException(_stringLocalizer["InvalidTokenClaimValue", "Name"]);

    public string GetSessionUserRole() =>
      _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Role)?.Value
        ?? throw new InvalidDataException(_stringLocalizer["InvalidTokenClaimValue", "Role"]);
  }
}
