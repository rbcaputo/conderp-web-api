namespace CondERP.Resources.Exceptions
{
  public class InvalidPasswordException(string? message = null, Exception? exception = null) : Exception(message, exception)
  {
    public override string Message =>
      base.Message;
  }
}
