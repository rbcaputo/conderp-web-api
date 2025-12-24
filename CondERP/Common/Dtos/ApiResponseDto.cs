namespace CondERP.Common.Dtos
{
  public class ApiResponseDto<T>
  {
    public string? Message { get; set; }
    public T? Data { get; set; }
  }
}
