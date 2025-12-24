using CondERP.Common.Dtos;
using CondERP.Common.Utilities;
using CondERP.Domains.Companies.Suppliers.Dtos;
using CondERP.Domains.Companies.Suppliers.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace CondERP.Domains.Companies.Suppliers.Controllers
{
  [ApiController]
  [Route("companies/[controller]")]
  public partial class SuppliersController(
    ISupplierService supplierService,
    ILogger<SuppliersController> logger,
    IStringLocalizer<Language> stringLocalizer
  ) : ControllerBase
  {
    // Exception type getter delegate.
    private readonly Func<Exception, string> _typeGetter = CommonUtilities.GetExceptionType;
    // Regex patterns to check against.
    [GeneratedRegex(DataAnnotationParameters.publicIdPattern, RegexOptions.Compiled)]
    private static partial Regex PublicIdPattern();
    [GeneratedRegex(DataAnnotationParameters.cnpjPattern, RegexOptions.Compiled)]
    private static partial Regex CnpjPattern();

    // Http Get route for Post requests.
    [HttpGet("{supplierPublicId}", Name = "GetSupplierByPublicIdAsync")]
    [Authorize(Roles = "Administrator, BuyManager, BuyAgent")]
    public async Task<IActionResult> GetSupplierByPublicIdAsync(string supplierPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(supplierPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", supplierPublicId] });

        return Ok(new ApiResponseDto<SupplierGetDto> { Data = await supplierService.GetSupplierByPublicIdAsync(supplierPublicId, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetSupplierByPublicIdAsync(string) | PID: {SupplierPublicId}", _typeGetter(e), supplierPublicId);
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
    public async Task<IActionResult> AddSupplierAsync(SupplierPostPutDto supplierPostDto)
    {
      try
      {
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        SupplierGetDto result = await supplierService.AddSupplierAsync(supplierPostDto, HttpContext.RequestAborted);

        return CreatedAtRoute(
          "GetSupplierByPublicIdAsync",
          new { supplierPublicId = result.PublicId },
          new ApiResponseDto<SupplierGetDto>
          {
            Message = string.Format(stringLocalizer["EntityPostSuccess"], stringLocalizer["EntityTypeSupplier"], result.PublicId),
            Data = result
          }
        );
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request AddSupplierAsync(SupplierPostPutDto) | DTO: {@SupplierPostDto}", _typeGetter(e), supplierPostDto);
        switch (e)
        {
          case DbUpdateException:
            // If <DbUpdateException> inner exception is <SqlException> 2601: UniqueConstraintViolation, get the existing <SupplierGetDto> by [Cnpj] async and return BadRequest action result with message.
            if (e.InnerException is SqlException sqlException && sqlException.Number == 2601)
            {
              SupplierGetDto supplierGetDto = await supplierService.GetSupplierByCnpjAsync(supplierPostDto.Cnpj, HttpContext.RequestAborted);
              
              return BadRequest(new ApiResponseDto<string>
              {
                Message = string.Format(stringLocalizer["DuplicateEntityException"], stringLocalizer["EntityTypeSupplier"], stringLocalizer["PropertyNameCnpj"], supplierPostDto.Cnpj, supplierGetDto.PublicId)
              });
            }

            return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
          default:
            return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
        }
      }
    }

    [HttpPut("{supplierPublicId}")]
    [Authorize(Roles = "Administrator, BuyManager, BuyAgent")]
    public async Task<IActionResult> UpdateSupplierByPublicIdAsync(string supplierPublicId, SupplierPostPutDto supplierPutDto)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(supplierPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", supplierPublicId] });
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        await supplierService.UpdateSupplierByPublicIdAsync(supplierPublicId, supplierPutDto, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = string.Format(stringLocalizer["EntityPutSuccess"], stringLocalizer["EntityTypeSupplier"], supplierPublicId) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request UpdateSupplierByPublicIdAsync(string, SupplierPostPutDto) | PID: {SupplierPublicId} | DTO: {@SupplierPutDto}", _typeGetter(e), supplierPublicId, supplierPutDto);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpDelete("{supplierPublicId}")]
    [Authorize(Roles = "Administrator, BuyManager")]
    public async Task<IActionResult> RemoveSupplierByPublicIdAsync(string supplierPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(supplierPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", supplierPublicId] });

        await supplierService.RemoveSupplierByPublicIdAsync(supplierPublicId, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = string.Format(stringLocalizer["EntityDeleteSuccess"], stringLocalizer["EntityTypeSupplier"], supplierPublicId) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request RemoveSupplierByPublicIdAsync(string) | PID: {SupplierPublicId}", _typeGetter(e), supplierPublicId);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // Http Get requests.
    // Single result.
    [HttpGet("cnpj/{supplierCnpj}")]
    [Authorize(Roles = "Administrator, BuyManager, BuyAgent")]
    public async Task<IActionResult> GetSupplierByCnpjAsync(string supplierCnpj)
    {
      try
      {
        if (!CnpjPattern().IsMatch(supplierCnpj.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", supplierCnpj] });

        return Ok(new ApiResponseDto<SupplierGetDto> { Data = await supplierService.GetSupplierByCnpjAsync(supplierCnpj, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetSupplierByCnpjAsync(string) | CNPJ: {SupplierCnpj}", _typeGetter(e), supplierCnpj);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // List result.
    [HttpGet]
    [Authorize(Roles = "Administrator, BuyManager, BuyAgent")]
    public async Task<IActionResult> GetAllSuppliersAsync()
    {
      try
      {
        List<SupplierGetDto> result = await supplierService.GetAllSuppliersAsync(HttpContext.RequestAborted);

        return result.Count == 0
          ? Ok(new ApiResponseDto<string> { Message = stringLocalizer["EmptyParameterlessQueryResult", stringLocalizer["EntityTypeSupplier"]] })
          : Ok(new ApiResponseDto<List<SupplierGetDto>> { Data = result });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetAllSuppliersAsync()", _typeGetter(e));
        return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
      }
    }
  }
}
