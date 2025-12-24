using CondERP.Authentication.Dtos;
using CondERP.Authentication.Services;
using CondERP.Common.Dtos;
using CondERP.Common.Utilities;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace CondERP.Authentication.Controllers
{
  [ApiController]
  [Route("[controller]")]
  public class AuthenticationController(
    IAuthenticationService authenticationService,
    ILogger<AuthenticationController> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : ControllerBase
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> UserLoginAsync(UserLoginDto userLoginDto)
    {
      try
      {
        return Ok(new ApiResponseDto<AuthenticationResultDto> { Data = await authenticationService.UserLoginAsync(userLoginDto, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request UserLoginAsync(UserLoginDto) | DTO: {@UserLoginDto}", _typeGetter(e), userLoginDto);
        return e switch
        {
          InvalidUsernameException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          InvalidPasswordException => Unauthorized(new ApiResponseDto<string> { Message = e.Message }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] })
        };
      }
    }
  }
}
