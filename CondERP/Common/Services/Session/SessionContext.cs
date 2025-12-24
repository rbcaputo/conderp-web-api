using CondERP.Resources.Languages;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace CondERP.Common.Services.Session
{
  public class SessionContext(IHttpContextAccessor httpContextAccessor, IStringLocalizer<Language> stringLocalizer) : ISessionContext
  {
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IStringLocalizer _stringLocalizer = stringLocalizer;

    public string GetSessionPublicId() =>
      _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
        ?? throw new InvalidDataException(_stringLocalizer["InvalidTokenClaimValue", "NameIdentifier"]);

    public string GetSessionEmail() =>
      _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value
        ?? throw new InvalidDataException(_stringLocalizer["InvalidTokenClaimValue", "Email"]);

    public string GetSessionName() =>
      _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value
        ?? throw new InvalidDataException(_stringLocalizer["InvalidTokenClaimValue", "Name"]);

    public string GetSessionRole() =>
      _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.Role)?.Value
        ?? throw new InvalidDataException(_stringLocalizer["InvalidTokenClaimValue", "Role"]);
  }
}
