using CondERP.Common.Dtos;
using CondERP.Common.Utilities;
using CondERP.Domains.Personnel.Users.Dtos;
using CondERP.Domains.Personnel.Users.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace CondERP.Domains.Users.Controllers
{
  [ApiController]
  [Route("personnel/[controller]")]
  [Authorize]
  public partial class UsersController(
    IUserService userService,
    ILogger<UsersController> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : ControllerBase
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;
    // Regex patterns to check against.
    [GeneratedRegex(DataAnnotationParameters.publicIdPattern, RegexOptions.Compiled)]
    private static partial Regex PublicIdPattern();
    [GeneratedRegex(DataAnnotationParameters.cnpjPattern, RegexOptions.Compiled)]
    private static partial Regex CpfPattern();

    // Http Get route for Post requests.
    [HttpGet("{userPublicId}", Name = "GetUserByPublicIdAsync")]
    public async Task<IActionResult> GetUserByPublicIdAsync(string userPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(userPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", userPublicId] });

        return Ok(new ApiResponseDto<UserGetDto> { Data = await userService.GetUserByPublicIdAsync(userPublicId, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetUserByPublicIdAsync(string) | PID: {UserPublicId}", _typeGetter(e), userPublicId);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // Http Post, Put and Delete requests.
    [HttpPost]
    public async Task<IActionResult> AddUserAsync(UserPostDto userPostDto)
    {
      try
      {
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        UserGetDto result = await userService.AddUserAsync(userPostDto, HttpContext.RequestAborted);

        return CreatedAtRoute(
          "GetUserByPublicIdAsync",
          new { userPublicId = result.PublicId },
          new ApiResponseDto<UserGetDto>
          {
            Message = stringLocalizer["EntityPostSuccess", stringLocalizer["EntityTypeUser"], result.PublicId],
            Data = result
          }
        );
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request AddUserAsync(UserPostDto) | DTO: {@UserPostDto}", _typeGetter(e), userPostDto);
        switch (e)
        {
          case DbUpdateException:
            // If <DbUpdateException> inner exception is <SqlException> 2601: UniqueConstraintViolation, get the existing <UserGetDto> by [Cpf] async and return BadRequest action result with message.
            if (e.InnerException is SqlException sqlException && sqlException.Number == 2601)
            {
              UserGetDto userGetDto = await userService.GetUserByCpfAsync(userPostDto.Cpf, HttpContext.RequestAborted);

              return BadRequest(new ApiResponseDto<string>
              {
                Message = stringLocalizer["DuplicateEntityException", stringLocalizer["EntityTypeUser"], stringLocalizer["PropertyNameCpf"], userPostDto.Cpf, userGetDto.PublicId]
              });
            }

            return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
          default:
            return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
        }
      }
    }

    [HttpPut("{userPublicId}")]
    public async Task<IActionResult> UpdateUserByPublicIdAsync(string userPublicId, UserPutDto userPutDto)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(userPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", userPublicId] });
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        await userService.UpdateUserByPublicIdAsync(userPublicId, userPutDto, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityPutSuccess", stringLocalizer["EntityTypeUser"], userPublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(
          e,
          "{ExceptionType} in request UpdateUserByPublicIdAsync(string, UserPostPutDto) | PID: {UserPublicId} | DTO: {@UserPutDto}",
          _typeGetter(e),
          userPublicId,
          userPutDto
        );
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] })
        };
      }
    }

    [HttpDelete("{userPublicId}")]
    public async Task<IActionResult> RemoveUserByPublicIdAsync(string userPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(userPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", userPublicId] });

        await userService.RemoveUserByPublicIdAsync(userPublicId, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityDeleteSuccess", stringLocalizer["EntityTypeUser"], userPublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request RemoveUserByPublicIdAsync(string) | PID: {UserPublicId}", _typeGetter(e), userPublicId);
        return e switch
        {
          InvalidOperationException => BadRequest(new ApiResponseDto<string> { Message= e.Message }),
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // Http Get requests.
    // Sigle result.
    [HttpGet("cpf/{userCpf}")]
    public async Task<IActionResult> GetUserByCpfAsync(string userCpf)
    {
      try
      {
        if (!CpfPattern().IsMatch(userCpf.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", userCpf] });

        return Ok(new ApiResponseDto<UserGetDto> { Data = await userService.GetUserByCpfAsync(userCpf, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetUserByCpfAsync(string) | CPF: {UserCpf}", _typeGetter(e), userCpf);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // List result.
    [HttpGet]
    public async Task<IActionResult> GetAllUsersAsync()
    {
      try
      {
        List<UserGetDto> result = await userService.GetAllUsersAsync(HttpContext.RequestAborted);

        return result.Count == 0
          ? Ok(new ApiResponseDto<string> { Message = stringLocalizer["EmptyParameterlessQueryResult", stringLocalizer["EntityTypeUser"]] })
          : Ok(new ApiResponseDto<List<UserGetDto>> { Data = result });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetAllUsersAsync()", _typeGetter(e));
        return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
      }
    }
  }
}
