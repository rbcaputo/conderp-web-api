using CondERP.Common.Dtos;
using CondERP.Common.Utilities;
using CondERP.Domains.Stock.Packaging.Dtos;
using CondERP.Domains.Stock.Packaging.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace CondERP.Domains.Stock.Packaging.Controllers
{
  [ApiController]
  [Route("stock/[controller]")]
  public partial class PackagingsController(
    IPackagingService packagingService,
    ILogger<PackagingsController> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : ControllerBase
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;
    // Regex pattern to check against <PackageModel> [PublicId] value.
    [GeneratedRegex(DataAnnotationParameters.publicIdPattern, RegexOptions.Compiled)]
    private static partial Regex PublicIdPattern();

    // Http Get route for Post requests.
    [HttpGet("{packagingPublicId}", Name = "GetPackagingByPublicIdAsync")]
    [Authorize(Roles = "Administrator, ProductionManager, ProductionAgent")]
    public async Task<IActionResult> GetPackagingByPublicIdAsync(string packagingPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(packagingPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", packagingPublicId] });

        return Ok(new ApiResponseDto<PackagingGetDto> { Data = await packagingService.GetPackagingByPublicIdAsync(packagingPublicId, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetPackagingByPublicId(string) | PID: {PackagingPulicId}", _typeGetter(e), packagingPublicId);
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
    public async Task<IActionResult> AddPackagingAsync(PackagingPostDto packagingPostDto)
    {
      try
      {
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        PackagingGetDto result = await packagingService.AddPackagingAsync(packagingPostDto, HttpContext.RequestAborted);

        return CreatedAtRoute(
          "GetPackageByPublicIdAsync",
          new { packagingPublicId = result.PublicId },
          new ApiResponseDto<PackagingGetDto>
          {
            Message = stringLocalizer["EntityPostSuccess", stringLocalizer["EntityTypePackaging"], result.PublicId],
            Data = result
          }
        );
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request AddPackagingAsync(PackagePostDto) | DTO: {@PackagingPostDto}", _typeGetter(e), packagingPostDto);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpPut("{packagingPublicId}")]
    [Authorize(Roles = "Administrator, ProductionManager, ProductionAgent")]
    public async Task<IActionResult> UpdatePackagingByPublicIdAsync(string packagingPublicId, PackagingPutDto packagingPutDto)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(packagingPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", packagingPublicId] });
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        await packagingService.UpdatePackagingByPublicIdAsync(packagingPublicId, packagingPutDto, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityPutSuccess", stringLocalizer["EntityTypePackaging"], packagingPublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(
          e,
          "{ExceptionType} in request UpdatePackagingByPublicIdAsync(string, PackagingPutDto) | PID: {PackagingPublicId} | DTO: {@PackagingPutDto}",
          _typeGetter(e),
          packagingPublicId,
          packagingPutDto
        );
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpDelete("{packagingPublicId}")]
    [Authorize(Roles = "Administrator, ProductionManager")]
    public async Task<IActionResult> RemovePackagingByPublicIdAsync(string packagingPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(packagingPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", packagingPublicId] });

        await packagingService.RemovePackagingByPublicIdAsync(packagingPublicId, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityDeleteSuccess", stringLocalizer["EntityTypePackaging"], packagingPublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request RemovePackagingByPublicIdAsync(string) | PID: {PackagingPublicId}", _typeGetter(e), packagingPublicId);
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
    public async Task<IActionResult> GetAllPackagingsAsync()
    {
      try
      {
        List<PackagingGetDto> result = await packagingService.GetAllPackagingsAsync(HttpContext.RequestAborted);

        return result.Count == 0
          ? Ok(new ApiResponseDto<string> { Message = stringLocalizer["EmptyParameterlessQueryResult", stringLocalizer["EntityTypePackaging"]] })
          : Ok(new ApiResponseDto<List<PackagingGetDto>> { Data = result });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetAllPackagingsAsync()", _typeGetter(e));
        return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
      }
    }
  }
}
