using CondERP.Domains.Personnel.Users.Models;
using CondERP.Resources.Types;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CondERP.Data
{
  public static class DataSeeder
  {
    public static async Task SeedDefaultAdministratorUserAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
      using IServiceScope scope = serviceProvider.CreateScope();
      DataContext dataContext = scope.ServiceProvider.GetRequiredService<DataContext>();

      await dataContext.Database.MigrateAsync(cancellationToken);

      if (!dataContext.Users.Any(u => u.Email == "admin@domain.com"))
      {
        UserModel defaultAdministratorUser = new()
        {
          Name = "Administrador Sistema",
          Cpf = "73023499080",
          Email = "admin@domain.com",
          Street = "Avenida Paulista",
          Number = "1000",
          District = "Bela Vista",
          City = "São Paulo",
          State = "SP",
          PostalCode = "1310100",
          UserType = UserType.Administrator
        };
        defaultAdministratorUser.PasswordHash = new PasswordHasher<UserModel>().HashPassword(defaultAdministratorUser, "sadmin2025!");

        await dataContext.Users.AddAsync(defaultAdministratorUser, cancellationToken);
        await dataContext.SaveChangesAsync(cancellationToken);
      }
    }
  }
}
