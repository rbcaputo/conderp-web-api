using CondERP.Data;
using CondERP.Domains.Personnel.Users.Models;
using CondERP.Resources.Exceptions;
using CondERP.Resources.Languages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace CondERP.Domains.Personnel.Users.Services
{
  public class UserGetterService(DataContext dataContext, IStringLocalizer<Language> stringLocalizer) : IUserGetterService
  {
    private readonly DataContext _dataContext = dataContext;
    private readonly IStringLocalizer _stringLocalizer = stringLocalizer;

    public async Task<UserModel> GetUserModelByPublicIdAsync(string userPublicId, CancellationToken cancellationToken)
    {
      // Retrieve <UserModel> from database if found, otherwise throw exception.
      return await _dataContext.Users.SingleOrDefaultAsync(u => EF.Functions.Like(u.PublicId, userPublicId), cancellationToken)
        ?? throw new DataNotFoundException(_stringLocalizer["DataNotFoundException", _stringLocalizer["EntityTypeUser"], userPublicId]);
    }
  }
}
