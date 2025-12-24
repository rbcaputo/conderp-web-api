namespace CondERP.Common.Services.UserSession
{
  public interface IUserSessionContext
  {
    public string GetSessionUserName();
    public string GetSessionUserRole();
  }
}
