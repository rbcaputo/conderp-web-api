using CondERP.Domains.Personnel.Users.Models;

namespace CondERP.Domains.Personnel.Users.Services
{
  public interface IUserGetterService
  {
    public Task<UserModel> GetUserModelByPublicIdAsync(string userPublicId, CancellationToken cancellationToken);
  }
}
