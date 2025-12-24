using CondERP.Common.Dtos;
using CondERP.Common.Utilities;
using CondERP.Domains.Stock.Products.Dtos;
using CondERP.Domains.Stock.Products.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace CondERP.Domains.Stock.Products.Controllers
{
  [ApiController]
  [Route("stock/[controller]")]
  public partial class ProductsController(
    IProductService productService,
    ILogger<ProductsController> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : ControllerBase
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;
    // Regex pattern to check against <ProductModel> [PublicId] value.
    [GeneratedRegex(DataAnnotationParameters.publicIdPattern, RegexOptions.Compiled)]
    private static partial Regex PublicIdPattern();

    // Http Get route for Post requests.
    [HttpGet("{productPublicId}", Name = "GetProductByPublicIdAsync")]
    [Authorize(Roles = "Administrator, ProductionManager, SaleManager, ProductionAgent, SaleAgent")]
    public async Task<IActionResult> GetProductByPublicIdAsync(string productPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(productPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", productPublicId] });

        return Ok(new ApiResponseDto<ProductGetDto> { Data = await productService.GetProductByPublicIdAsync(productPublicId, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetProductByPublicId(string) | PID: {ProductPulicId}", _typeGetter(e), productPublicId);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // Http Post, Put and Delete requests.
    [HttpPost]
    [Authorize(Roles = "Administrator, ProductionManager, SaleManager, ProductionAgent, SaleAgent")]
    public async Task<IActionResult> AddProductAsync(ProductPostDto productPostDto)
    {
      try
      {
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        ProductGetDto result = await productService.AddProductAsync(productPostDto, HttpContext.RequestAborted);

        return CreatedAtRoute(
          "GetProductByPublicIdAsync",
          new { productPublicId = result.PublicId },
          new ApiResponseDto<ProductGetDto>
          {
            Message = stringLocalizer["EntityPostSuccess", stringLocalizer["EntityTypeProduct"], result.PublicId],
            Data = result
          }
        );
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request AddProductAsync(ProductPostDto) | DTO: {@ProductPostDto}", _typeGetter(e), productPostDto);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpPut("{productPublicId}")]
    [Authorize(Roles = "Administrator, ProductionManager, ProductionAgent")]
    public async Task<IActionResult> UpdateProductByPublicIdAsync(string productPublicId, ProductPutDto productPutDto)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(productPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", productPublicId] });
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        await productService.UpdateProductByPublicIdAsync(productPublicId, productPutDto, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityPutSuccess", stringLocalizer["EntityTypeProduct"], productPublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(
          e,
          "{ExceptionType} in request UpdateProductByPublicIdAsync(string, ProductPutDto) | PID: {ProductPublicId} | DTO: {@ProductPutDto}",
          _typeGetter(e),
          productPublicId,
          productPutDto
        );
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpDelete("{productPublicId}")]
    [Authorize(Roles = "Administrator, ProductionManager")]
    public async Task<IActionResult> RemoveProductByPublicIdAsync(string productPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(productPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", productPublicId] });

        await productService.RemoveProductByPublicIdAsync(productPublicId, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityDeleteSuccess", stringLocalizer["EntityTypeProduct"], productPublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request RemoveProductByPublicIdAsync(string) | PID: {ProductPublicId}", _typeGetter(e), productPublicId);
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
    [Authorize(Roles = "Administrator, ProductionManager, SaleManager, ProductionAgent, SaleAgent")]
    public async Task<IActionResult> GetAllProductsAsync()
    {
      try
      {
        List<ProductGetDto> result = await productService.GetAllProductsAsync(HttpContext.RequestAborted);

        return result.Count == 0
          ? Ok(new ApiResponseDto<string> { Message = stringLocalizer["EmptyParameterlessQueryResult", stringLocalizer["EntityTypeProduct"]] })
          : Ok(new ApiResponseDto<List<ProductGetDto>> { Data = result });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetAllProductsAsync()", _typeGetter(e));
        return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
      }
    }
  }
}
