using CondERP.Common.Dtos;
using CondERP.Common.Utilities;
using CondERP.Domains.Orders.Production.Dtos;
using CondERP.Domains.Orders.Production.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace CondERP.Domains.Orders.Production.Controllers
{
  [ApiController]
  [Route("orders/[controller]")]
  public partial class ProductionsController(
    IProductionService productionService,
    ILogger<ProductionsController> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : ControllerBase
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;
    // Regex pattern to check against <ProductionModel> [PublicId] value.
    [GeneratedRegex(DataAnnotationParameters.publicIdPattern, RegexOptions.Compiled)]
    private static partial Regex PublicIdPattern();

    // Http Get route for Post requests.
    [HttpGet("{productionPublicId}", Name = "GetProductionByPublicIdAsync")]
    [Authorize(Roles = "Administrator, ProductionManager, ProductionAgent")]
    public async Task<IActionResult> GetProductionByPublicIdAsync(string productionPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(productionPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", productionPublicId] });

        return Ok(new ApiResponseDto<ProductionGetDto> { Data = await productionService.GetProductionByPublicIdAsync(productionPublicId, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetProductionByPublicIdAsync(string) | PID: {ProductionPublicId}", _typeGetter(e), productionPublicId);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // Http Post, Put and Delete requests.
    [HttpPost]
    [Authorize(Roles = "Administrator, ProductionManager, ProductionAgent")]
    public async Task<IActionResult> AddProductionAsync(ProductionPostDto productionPostDto)
    {
      try
      {
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        ProductionGetDto result = await productionService.AddProductionAsync(productionPostDto, HttpContext.RequestAborted);

        return CreatedAtRoute(
          "GetProductionByPublicIdAsync",
          new { productionPublicId = result.PublicId },
          new ApiResponseDto<ProductionGetDto>
          {
            Message = stringLocalizer["EntityPostSuccess", stringLocalizer["EntityTypeProduction"], result.PublicId],
            Data = result
          }
        );
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request AddProductAsync(ProductionOrderPostDto) | DTO: {@ProductionPostDto}", _typeGetter(e), productionPostDto);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpPut("{productionPublicId}")]
    [Authorize(Roles = "Administrator, ProductionManager, ProductionAgent")]
    public async Task<IActionResult> UpdateProductionByPublicIdAsync(string productionPublicId, ProductionPutDto productionPutDto)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(productionPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", productionPublicId] });
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        await productionService.UpdateProductionByPublicIdAsync(productionPublicId, productionPutDto, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityPutSuccess", stringLocalizer["EntityTypeProductionOrder"], productionPublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(
          e,
          "{ExceptionType} in request UpdateProductionByPublicIdAsync(string, ProductionPutDto) | PID: {ProductionPublicId}, DTO :{@ProductionPutDto}",
          _typeGetter(e),
          productionPublicId,
          productionPutDto
        );
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpDelete("{productionPublicId}")]
    [Authorize(Roles = "Administrator, ProductionManager")]
    public async Task<IActionResult> RemoveProductionByPublicIdAsync(string productionPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(productionPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = string.Format(stringLocalizer["InvalidQueryKey"], productionPublicId) });

        await productionService.RemoveProductionByPublicIdAsync(productionPublicId, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityDeleteSuccess", stringLocalizer["EntityTypeProduction"], productionPublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request RemoveProductionByPublicIdAsync(string) | PID: {ProductionPublicId}", _typeGetter(e), productionPublicId);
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
    [Authorize(Roles = "Administrator, ProductionManager, ProductionAgent")]
    public async Task<IActionResult> GetAllProductionsAsync()
    {
      try
      {
        List<ProductionGetDto> result = await productionService.GetAllProductionsAsync(HttpContext.RequestAborted);

        return result.Count == 0
          ? Ok(new ApiResponseDto<string> { Message = stringLocalizer["EmptyParameterlessQueryResult", stringLocalizer["EntityTypeProduction"]] })
          : Ok(new ApiResponseDto<List<ProductionGetDto>> { Data = result });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetAllProductionsAsync()", _typeGetter(e));
        return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
      }
    }
  }
}
