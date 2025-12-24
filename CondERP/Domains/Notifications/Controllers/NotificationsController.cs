using CondERP.Common.Dtos;
using CondERP.Common.Utilities;
using CondERP.Domains.Notifications.Dtos;
using CondERP.Domains.Notifications.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace CondERP.Domains.Notifications.Controllers
{
  [ApiController]
  [Route("[controller]")]
  [Authorize]
  public partial class NotificationsController(
    INotificationService notificationService,
    ILogger<NotificationsController> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : ControllerBase
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;
    // Regex patterns to check against.
    [GeneratedRegex(DataAnnotationParameters.publicIdPattern, RegexOptions.Compiled)]
    private static partial Regex PublicIdPattern();

    [HttpPut("users/{userPublicId}/notifications/{notificationPublicId}")]
    public async Task<IActionResult> ToggleUserNotificationSeenByPublicIdAsync(string userPublicId, string notificationPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(userPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", userPublicId] });
        if (!PublicIdPattern().IsMatch(notificationPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", notificationPublicId] });

        return Ok(new ApiResponseDto<bool> { Data = await notificationService.ToggleUserNotificationSeenByPublicIdAsync(userPublicId, notificationPublicId, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(
          e,
          "{ExceptionType} in request ToggleUserNotificationSeenBuPublicIdAsync(string, string) | USER_PID: {UserPublicId} | NOTIFICATION_PID: {NotificationPublicId}",
          _typeGetter(e),
          userPublicId,
          notificationPublicId
        );
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpGet("users/{userPublicId}/unseen")]
    public async Task<IActionResult> GetUnseenNotificationsCountByPublicIdAsync(string userPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(userPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", userPublicId] });

        return Ok(new ApiResponseDto<int> { Data = await notificationService.GetUnseenNotificationsCountByPublicIdAsync(userPublicId, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetUnseenNotificationsCountByPublicIdAsync(string) | PID: {UserPublicId}", _typeGetter(e), userPublicId);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] })
        };
      }
    }

    [HttpGet("users/{userPublicId}")]
    public async Task<IActionResult> GetAllUserNotificationsByPublicIdAsync(string userPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(userPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", userPublicId] });

        List<NotificationGetDto> result = await notificationService.GetAllUserNotificationsByPublicIdAsync(userPublicId, HttpContext.RequestAborted);

        return result.Count == 0
          ? Ok(new ApiResponseDto<string> { Message = stringLocalizer["EmptyParameterlessQueryResult", stringLocalizer["EntityTypeNotification"]] })
          : Ok(new ApiResponseDto<List<NotificationGetDto>> { Data = result });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetAllUserNotificationsByPublicIdAsync(string) | PID: {UserPublicId}", _typeGetter(e), userPublicId);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] })
        };
      }
    }
  }
}
