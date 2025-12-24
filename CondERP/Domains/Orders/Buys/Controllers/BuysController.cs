using CondERP.Common.Dtos;
using CondERP.Common.Utilities;
using CondERP.Domains.Orders.Buys.Dtos;
using CondERP.Domains.Orders.Buys.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace CondERP.Domains.Orders.Buys.Controllers
{
  [ApiController]
  [Route("orders/[controller]")]
  public partial class BuysController
  (
    IBuyService buyService,
    ILogger<BuysController> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : ControllerBase
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;
    // Regex pattern to check against input value.
    [GeneratedRegex(DataAnnotationParameters.publicIdPattern, RegexOptions.Compiled)]
    private static partial Regex PublicIdPattern();

    // Http Get route for Post requests.
    [HttpGet("{buyPublicId}", Name = "GetBuyByPublicIdAsync")]
    [Authorize(Roles = "Administrator, BuyManager, BuyAgent")]
    public async Task<IActionResult> GetBuyByPublicIdAsync(string buyPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(buyPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", buyPublicId] });

        return Ok(new ApiResponseDto<BuyGetDto> { Data = await buyService.GetBuyByPublicIdAsync(buyPublicId, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetBuyByPublicIdAsync(string) | PID: {BuyPublicId}", _typeGetter(e), buyPublicId);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // Http Post, Put and Delete requests.
    [HttpPost]
    [Authorize(Roles = "Administrator, BuyManager, BuyAgent")]
    public async Task<IActionResult> AddBuyAsync(BuyPostDto buyPostDto)
    {
      try
      {
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        BuyGetDto result = await buyService.AddBuyAsync(buyPostDto, HttpContext.RequestAborted);

        return CreatedAtRoute(
          "GetBuyByPublicIdAsync",
          new { buyPublicId = result.PublicId },
          new ApiResponseDto<BuyGetDto>
          {
            Message = stringLocalizer["EntityPostSuccess", stringLocalizer["EntityTypeBuy"], result.PublicId],
            Data = result
          }
        );
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request AddBuyAsync(BuyOrderPostDto) | DTO: {@BuyPostDto}", _typeGetter(e), buyPostDto);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpPut("{buyPublicId}")]
    [Authorize(Roles = "Administrator, BuyManager, BuyAgent")]
    public async Task<IActionResult> UpdateBuyByPublicIdAsync(string buyPublicId, BuyPutDto buyPutDto)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(buyPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = string.Format(stringLocalizer["InvalidQueryKey"], buyPublicId) });
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        await buyService.UpdateBuyByPublicIdAsync(buyPublicId, buyPutDto, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityPutSuccess", stringLocalizer["EntityTypeBuy"], buyPublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request UpdateBuyByPublicIdAsync(string, BuyPutDto) | PID: {BuyPublicId} | DTO: {@BuyPutDto}", _typeGetter(e), buyPublicId, buyPutDto);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpDelete("{buyPublicId}")]
    [Authorize(Roles = "Administrator, BuyManager")]
    public async Task<IActionResult> RemoveBuyByPublicIdAsync(string buyPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(buyPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = string.Format(stringLocalizer["InvalidQueryKey"], buyPublicId) });

        await buyService.RemoveBuyByPublicIdAsync(buyPublicId, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityDeleteSuccess", stringLocalizer["EntityTypeBuy"], buyPublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request RemoveBuyByPublicIdAsync(string) | PID: {BuyPublicId}", _typeGetter(e), buyPublicId);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // Http Get requests.
    // List result.
    [HttpGet]
    [Authorize(Roles = "Administrator, BuyManager, BuyAgent")]
    public async Task<IActionResult> GetAllBuysAsync()
    {
      try
      {
        List<BuyGetDto> result = await buyService.GetAllBuysAsync(HttpContext.RequestAborted);

        return result.Count == 0
          ? Ok(new ApiResponseDto<string> { Message = stringLocalizer["EmptyParameterlessQueryResult", stringLocalizer["EntityTypeBuy"]] })
          : Ok(new ApiResponseDto<List<BuyGetDto>> { Data = result });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetAllBuysAsync()", _typeGetter(e));
        return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
      }
    }
  }
}
