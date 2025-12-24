using CondERP.Common.Dtos;
using CondERP.Common.Utilities;
using CondERP.Domains.Companies.Customers.Dtos;
using CondERP.Domains.Companies.Customers.Services;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace CondERP.Domains.Companies.Customers.Controllers
{
  [ApiController]
  [Route("companies/[controller]")]
  public partial class CustomersController(
    ICustomerService customerService,
    ILogger<CustomersController> logger,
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
    [HttpGet("{customerPublicId}", Name = "GetCustomerByPublicIdAsync")]
    [Authorize(Roles = "Administrator, SaleManager, SaleAgent")]
    public async Task<IActionResult> GetCustomerByPublicIdAsync(string customerPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(customerPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", customerPublicId] });

        return Ok(new ApiResponseDto<CustomerGetDto> { Data = await customerService.GetCustomerByPublicIdAsync(customerPublicId, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetCustomerByPublicIdAsync(string) | PID: {CustomerPublicId}", _typeGetter(e), customerPublicId);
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
    public async Task<IActionResult> AddCustomerAsync(CustomerPostPutDto customerPostDto)
    {
      try
      {
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        CustomerGetDto result = await customerService.AddCustomerAsync(customerPostDto, HttpContext.RequestAborted);

        return CreatedAtRoute(
          "GetCustomerByPublicIdAsync",
          new { customerPublicId = result.PublicId },
          new ApiResponseDto<CustomerGetDto>
          {
            Message = stringLocalizer["EntityPostSuccess", stringLocalizer["EntityTypeCustomer"], result.PublicId],
            Data = result
          }
        );
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request AddCustomerAsync(CustomerPostPutDto) | DTO: {@CustomerPostDto}", _typeGetter(e), customerPostDto);
        switch (e)
        {
          case DbUpdateException:
            // If <DbUpdateException> inner exception is <SqlException> 2601: UniqueConstraintViolation, get the existing <CustomerGetDto> by [Cnpj] async and return BadRequest action result with message.
            if (e.InnerException is SqlException sqlException && sqlException.Number == 2601)
            {
              CustomerGetDto customerGetDto = await customerService.GetCustomerByCnpjAsync(customerPostDto.Cnpj, HttpContext.RequestAborted);

              return BadRequest(new ApiResponseDto<string>
              {
                Message = stringLocalizer["DuplicateEntityException", stringLocalizer["EntityTypeCustomer"], stringLocalizer["PropertyNameCnpj"], customerPostDto.Cnpj, customerGetDto.PublicId]
              });
            }

            return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
          default:
            return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
        }
      }
    }

    [HttpPut("{customerPublicId}")]
    [Authorize(Roles = "Administrator, SaleManager, SaleAgent")]
    public async Task<IActionResult> UpdateCustomerByPublicIdAsync(string customerPublicId, CustomerPostPutDto customerPutDto)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(customerPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", customerPublicId] });
        if (!ModelState.IsValid)
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidModelState"] });

        await customerService.UpdateCustomerByPublicIdAsync(customerPublicId, customerPutDto, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityPutSuccess", stringLocalizer["EntityTypeCustomer"], customerPublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request UpdateCustomerByPublicIdAsync(string, CustomerPostPutDto) | PID: {CustomerPublicId} | DTO: {@CustomerPutDto}", _typeGetter(e), customerPublicId, customerPutDto);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    [HttpDelete("{customerPublicId}")]
    [Authorize(Roles = "Administrator, SaleManager")]
    public async Task<IActionResult> RemoveCustomerByPublicIdAsync(string customerPublicId)
    {
      try
      {
        if (!PublicIdPattern().IsMatch(customerPublicId.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = string.Format(stringLocalizer["InvalidQueryKey"], customerPublicId) });

        await customerService.RemoveCustomerByPublicIdAsync(customerPublicId, HttpContext.RequestAborted);

        return Ok(new ApiResponseDto<string> { Message = stringLocalizer["EntityDeleteSuccess", stringLocalizer["EntityTypeCustomer"], customerPublicId] });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request RemoveCustomerByPublicIdAsync(string) | PID: {CustomerPublicId}", _typeGetter(e), customerPublicId);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          DbUpdateException => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // Http Get requests.
    // Sigle result.
    [HttpGet("cnpj/{customerCnpj}")]
    [Authorize(Roles = "Administrator, SaleManager, SaleAgent")]
    public async Task<IActionResult> GetCustomerByCnpjAsync(string customerCnpj)
    {
      try
      {
        if (!CnpjPattern().IsMatch(customerCnpj.Trim()))
          return BadRequest(new ApiResponseDto<string> { Message = stringLocalizer["InvalidQueryKey", customerCnpj] });

        return Ok(new ApiResponseDto<CustomerGetDto> { Data = await customerService.GetCustomerByCnpjAsync(customerCnpj, HttpContext.RequestAborted) });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetCustomerByCnpjAsync(string) | CNPJ: {CustomerCnpj}", _typeGetter(e), customerCnpj);
        return e switch
        {
          DataNotFoundException => NotFound(new ApiResponseDto<string> { Message = e.Message }),
          _ => StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] }),
        };
      }
    }

    // List result.
    [HttpGet]
    [Authorize(Roles = "Administrator, SaleManager, SaleAgent")]
    public async Task<IActionResult> GetAllCustomersAsync()
    {
      try
      {
        List<CustomerGetDto> result = await customerService.GetAllCustomersAsync(HttpContext.RequestAborted);

        return result.Count == 0
          ? Ok(new ApiResponseDto<string> { Message = stringLocalizer["EmptyParameterlessQueryResult", stringLocalizer["EntityTypeCustomer"]] })
          : Ok(new ApiResponseDto<List<CustomerGetDto>> { Data = result });
      }
      catch (Exception e)
      {
        logger.LogError(e, "{ExceptionType} in request GetAllCustomersAsync()", _typeGetter(e));
        return StatusCode(500, new ApiResponseDto<string> { Message = stringLocalizer["UnexpectedException"] });
      }
    }
  }
}
