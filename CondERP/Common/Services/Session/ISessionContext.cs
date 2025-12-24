namespace CondERP.Common.Services.Session
{
  public interface ISessionContext
  {
    public string GetSessionPublicId();
    public string GetSessionEmail();
    public string GetSessionName();
    public string GetSessionRole();
  }
}
