using CondERP.Common.Dtos;
using CondERP.Common.Utilities;
using CondERP.Domains.Orders.Sales.Dtos;
using CondERP.Domains.Orders.Sales.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace CondERP.Domains.Orders.Sales.Controllers
{
  [ApiController]
  [Route("orders/[controller]")]
  public partial class SalesController(
    ISaleService saleService,
    ILogger<SalesController> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : ControllerBase
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;
    //
    [GeneratedRegex(DataAnnotationParameters.publicIdPattern, RegexOptions.Compiled)]
    private static partial Regex PublicIdPattern();

    // Http Get route for Post requests.
    [HttpGet("{salePublicId}", Name = "GetSaleByPublicIdAsync")]
    [Authorize(Roles = "Administrator, SaleManager, SaleAgent")]
    public async Task<IActionResult> GetSaleByPublicIdAsync(string salePublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(salePublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", salePublicId] });

        return Ok(new ApiResponseDto<SaleGetDto> { Data = await saleService.GetSaleByPublicIdAsync(salePublicId, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetSaleByPublicIdAsync(string) | PID: {CustomerPublicId}", _typeGetter(e), salePublicId);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // Http Post, Put and Delete requests.
    [HttpPost]
    [Authorize(Roles = "Administrator, SaleManager, SaleAgent")]
    public async Task<IActionResult> AddSaleAsync(SalePostDto salePostDto)
    {
      try
      {
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        SaleGetDto result = await saleService.AddSaleAsync(salePostDto, HttpContext.RequestAborted);

        return CreatedAtRoute(
          "GetSaleByPublicIdAsync",
          new { salePublicId = result.PublicId },
          new ApiResponseDto<SaleGetDto>
          {
            Message = stringLocalizer["EntityPostSuccess", stringLocalizer["EntityTypeSale"], result.PublicId],
            Data = result
          }
        );
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request AddSaleAsync(SalePostPutDto) | DTO: {@SalePostDto}", _typeGetter(e), salePostDto);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpPut("{salePublicId}")]
    [Authorize(Roles = "Administrator, SaleManager, SaleAgent")]
    public async Task<IActionResult> UpdateSaleByPublicIdAsync(string salePublicId, SalePutDto salePutDto)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(salePublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", salePublicId] });
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InavlidModelState"] });

        await saleService.UpdateSaleByPublicIdAsync(salePublicId, salePutDto, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityPutSuccess", stringLocalizer["EntityTypeSale"], salePublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(
          e,
          "{ExceptionType} in request UpdateSaleByPublicIdAsync(string, SalePutDto) | PID: {SalePublicId} | DTO: {@SalePutDto}",
          _typeGetter(e),
          salePublicId,
          salePutDto
        );
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpDelete("publicId/{salePublicId}")]
    [Authorize(Roles = "Administrator, SaleManager")]
    public async Task<IActionResult> RemoveSaleByPublicId(string salePublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(salePublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", salePublicId] });
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        await saleService.RemoveSaleByPublicIdAsync(salePublicId, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityDeleteSuccess", stringLocalizer["EntityTypeSale"], salePublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request RemoveSaleByPublicIdAsync(string) | PID: {SalePublicId}", _typeGetter(e), salePublicId);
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
    [Authorize(Roles = "Administrator, SaleManager, SaleAgent")]
    public async Task<IActionResult> GetAllSalesAsync()
    {
      try
      {
        List<SaleGetDto> result = await saleService.GetAllSalesAsync(HttpContext.RequestAborted);

        return result.Count == 0
          ? Ok(new ApiResponseDto<string> { Message = stringLocalizer["EmptyParameterlessQueryResult", stringLocalizer["EntityTypeSale"]] })
          : Ok(new ApiResponseDto<List<SaleGetDto>> { Data = result });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetAllSalesAsync()", _typeGetter(e));
        return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
      }
    }
  }
}
