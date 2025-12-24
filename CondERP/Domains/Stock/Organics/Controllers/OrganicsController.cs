using CondERP.Common.Dtos;
using CondERP.Common.Utilities;
using CondERP.Domains.Stock.Organics.Dtos;
using CondERP.Domains.Stock.Organics.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace CondERP.Domains.Stock.Organics.Controllers
{
  [ApiController]
  [Route("stock/[controller]")]
  public partial class OrganicsController(
    IOrganicService organicService,
    ILogger<OrganicsController> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : ControllerBase
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;
    // Regex pattern to check against <OrganicModel> [PublicId] value.
    [GeneratedRegex(DataAnnotationParameters.publicIdPattern, RegexOptions.Compiled)]
    private static partial Regex PublicIdPattern();

    // Http Get route for Post requests.
    [HttpGet("{organicPublicId}", Name = "GetOrganicByPublicIdAsync")]
    [Authorize(Roles = "Administrator, ProductionManager, ProductionAgent")]
    public async Task<IActionResult> GetOrganicByPublicIdAsync(string organicPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(organicPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", organicPublicId] });

        return Ok(new ApiResponseDto<OrganicGetDto> { Data = await organicService.GetOrganicByPublicIdAsync(organicPublicId, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetOrganicByPublicIdAsync(string) | PID: {OrganicPublicId}", _typeGetter(e), organicPublicId);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // Http Post, Put and Delete requests.
    [HttpPost]
    [Authorize(Roles = "Administrator, ProductionManager, ProductionAgent")]
    public async Task<IActionResult> AddOrganicAsync(OrganicPostDto organicPostDto)
    {
      try
      {
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        OrganicGetDto result = await organicService.AddOrganicAsync(organicPostDto, HttpContext.RequestAborted);

        return CreatedAtRoute(
          "GetOrganicByPublicIdAsync",
          new { organicPublicId = result.PublicId },
          new ApiResponseDto<OrganicGetDto>
          {
            Message = stringLocalizer["EntityPostSuccess", stringLocalizer["EntityTypeOrganic"], result.PublicId],
            Data = result
          }
        );
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request AddOrganicAsync(OrganicPostDto) | DTO: {@OrganicPostDto}", _typeGetter(e), organicPostDto);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpPut("{organicPublicId}")]
    [Authorize(Roles = "Administrator, ProductionManager, ProductionAgent")]
    public async Task<IActionResult> UpdateOrganicByPublicIdAsync(string organicPublicId, OrganicPutDto organicPutDto)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(organicPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", organicPublicId] });
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        await organicService.UpdateOrganicByPublicIdAsync(organicPublicId, organicPutDto, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = string.Format(stringLocalizer["EntityPutSuccess"], stringLocalizer["EntityTypeOrganic"], organicPublicId) });
      }
      catch (Exception e)
      {
        logger.LogError(
          e,
          "{ExceptionType} in request UpdateOrganicByPublicIdAsync(string, OrganicPutDto) | PID: {OrganicPublicId} | DTO: {@OrganicPutDto}",
          _typeGetter(e),
          organicPublicId,
          organicPutDto
        );
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpDelete("publicId/{organicPublicId}")]
    [Authorize(Roles = "Administrator, ProductionManager")]
    public async Task<IActionResult> RemoveOrganicByPublicIdAsync(string organicPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(organicPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", organicPublicId] });

        await organicService.RemoveOrganicByPublicIdAsync(organicPublicId, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = string.Format(stringLocalizer["EntityDeleteSuccess"], stringLocalizer["EntityTypeOrganic"], organicPublicId) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request RemoveOrganicByPublicIdAsync(string) | PID: {OrganicPublicId}", _typeGetter(e), organicPublicId);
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
    public async Task<IActionResult> GetAllOrganicsAsync()
    {
      try
      {
        List<OrganicGetDto> result = await organicService.GetAllOrganicsAsync(HttpContext.RequestAborted);

        return result.Count == 0
          ? Ok(new ApiResponseDto<string> { Message = stringLocalizer["EmptyParameterlessQueryResult", stringLocalizer["EntityTypeOrganic"]] })
          : Ok(new ApiResponseDto<List<OrganicGetDto>> { Data = result });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetAllOrganicsAsync()", _typeGetter(e));
        return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
      }
    }
  }
}
